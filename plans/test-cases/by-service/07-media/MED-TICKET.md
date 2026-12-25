# MED-TICKET — Tạo upload ticket

- **Service / Thư mục:** `07-media` — Media Upload
- **Mã nguồn đối chiếu:** `services/media/`
- **Tổng số test case:** **100** (`Critical`: 100 · `Major`: 0 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `MED-TICKET-0001` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / request ảnh hợp lệ / provider configured [MED-TICKET-0001] | Critical | Untested |
| 2 | `MED-TICKET-0002` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / request ảnh hợp lệ / provider missing [MED-TICKET-0002] | Critical | Untested |
| 3 | `MED-TICKET-0003` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / request video hợp lệ / provider configured [MED-TICKET-0003] | Critical | Untested |
| 4 | `MED-TICKET-0004` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / request video hợp lệ / provider missing [MED-TICKET-0004] | Critical | Untested |
| 5 | `MED-TICKET-0005` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / thiếu fileName / provider configured [MED-TICKET-0005] | Critical | Untested |
| 6 | `MED-TICKET-0006` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / thiếu fileName / provider missing [MED-TICKET-0006] | Critical | Untested |
| 7 | `MED-TICKET-0007` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / kind không hợp lệ ('document') / provider configured [MED-TICKET-0007] | Critical | Untested |
| 8 | `MED-TICKET-0008` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / kind không hợp lệ ('document') / provider missing [MED-TICKET-0008] | Critical | Untested |
| 9 | `MED-TICKET-0009` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / size bằng 0 / provider configured [MED-TICKET-0009] | Critical | Untested |
| 10 | `MED-TICKET-0010` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / size bằng 0 / provider missing [MED-TICKET-0010] | Critical | Untested |
| 11 | `MED-TICKET-0011` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / size vượt 100 MiB (104857601) / provider configured [MED-TICKET-0011] | Critical | Untested |
| 12 | `MED-TICKET-0012` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / size vượt 100 MiB (104857601) / provider missing [MED-TICKET-0012] | Critical | Untested |
| 13 | `MED-TICKET-0013` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / tên file dài 256 ký tự / provider configured [MED-TICKET-0013] | Critical | Untested |
| 14 | `MED-TICKET-0014` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / tên file dài 256 ký tự / provider missing [MED-TICKET-0014] | Critical | Untested |
| 15 | `MED-TICKET-0015` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / MIME không hỗ trợ (application/pdf) / provider configured [MED-TICKET-0015] | Critical | Untested |
| 16 | `MED-TICKET-0016` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / MIME không hỗ trợ (application/pdf) / provider missing [MED-TICKET-0016] | Critical | Untested |
| 17 | `MED-TICKET-0017` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ') / provider configured [MED-TICKET-0017] | Critical | Untested |
| 18 | `MED-TICKET-0018` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ') / provider missing [MED-TICKET-0018] | Critical | Untested |
| 19 | `MED-TICKET-0019` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / request JSON sai cú pháp / provider configured [MED-TICKET-0019] | Critical | Untested |
| 20 | `MED-TICKET-0020` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / request JSON sai cú pháp / provider missing [MED-TICKET-0020] | Critical | Untested |
| 21 | `MED-TICKET-0021` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / request ảnh hợp lệ / provider configured [MED-TICKET-0021] | Critical | Untested |
| 22 | `MED-TICKET-0022` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / request ảnh hợp lệ / provider missing [MED-TICKET-0022] | Critical | Untested |
| 23 | `MED-TICKET-0023` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / request video hợp lệ / provider configured [MED-TICKET-0023] | Critical | Untested |
| 24 | `MED-TICKET-0024` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / request video hợp lệ / provider missing [MED-TICKET-0024] | Critical | Untested |
| 25 | `MED-TICKET-0025` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / thiếu fileName / provider configured [MED-TICKET-0025] | Critical | Untested |
| 26 | `MED-TICKET-0026` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / thiếu fileName / provider missing [MED-TICKET-0026] | Critical | Untested |
| 27 | `MED-TICKET-0027` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / kind không hợp lệ ('document') / provider configured [MED-TICKET-0027] | Critical | Untested |
| 28 | `MED-TICKET-0028` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / kind không hợp lệ ('document') / provider missing [MED-TICKET-0028] | Critical | Untested |
| 29 | `MED-TICKET-0029` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / size bằng 0 / provider configured [MED-TICKET-0029] | Critical | Untested |
| 30 | `MED-TICKET-0030` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / size bằng 0 / provider missing [MED-TICKET-0030] | Critical | Untested |
| 31 | `MED-TICKET-0031` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / size vượt 100 MiB (104857601) / provider configured [MED-TICKET-0031] | Critical | Untested |
| 32 | `MED-TICKET-0032` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / size vượt 100 MiB (104857601) / provider missing [MED-TICKET-0032] | Critical | Untested |
| 33 | `MED-TICKET-0033` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / tên file dài 256 ký tự / provider configured [MED-TICKET-0033] | Critical | Untested |
| 34 | `MED-TICKET-0034` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / tên file dài 256 ký tự / provider missing [MED-TICKET-0034] | Critical | Untested |
| 35 | `MED-TICKET-0035` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / MIME không hỗ trợ (application/pdf) / provider configured [MED-TICKET-0035] | Critical | Untested |
| 36 | `MED-TICKET-0036` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / MIME không hỗ trợ (application/pdf) / provider missing [MED-TICKET-0036] | Critical | Untested |
| 37 | `MED-TICKET-0037` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ') / provider configured [MED-TICKET-0037] | Critical | Untested |
| 38 | `MED-TICKET-0038` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ') / provider missing [MED-TICKET-0038] | Critical | Untested |
| 39 | `MED-TICKET-0039` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / request JSON sai cú pháp / provider configured [MED-TICKET-0039] | Critical | Untested |
| 40 | `MED-TICKET-0040` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / request JSON sai cú pháp / provider missing [MED-TICKET-0040] | Critical | Untested |
| 41 | `MED-TICKET-0041` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / request ảnh hợp lệ / provider configured [MED-TICKET-0041] | Critical | Untested |
| 42 | `MED-TICKET-0042` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / request ảnh hợp lệ / provider missing [MED-TICKET-0042] | Critical | Untested |
| 43 | `MED-TICKET-0043` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / request video hợp lệ / provider configured [MED-TICKET-0043] | Critical | Untested |
| 44 | `MED-TICKET-0044` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / request video hợp lệ / provider missing [MED-TICKET-0044] | Critical | Untested |
| 45 | `MED-TICKET-0045` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / thiếu fileName / provider configured [MED-TICKET-0045] | Critical | Untested |
| 46 | `MED-TICKET-0046` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / thiếu fileName / provider missing [MED-TICKET-0046] | Critical | Untested |
| 47 | `MED-TICKET-0047` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / kind không hợp lệ ('document') / provider configured [MED-TICKET-0047] | Critical | Untested |
| 48 | `MED-TICKET-0048` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / kind không hợp lệ ('document') / provider missing [MED-TICKET-0048] | Critical | Untested |
| 49 | `MED-TICKET-0049` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / size bằng 0 / provider configured [MED-TICKET-0049] | Critical | Untested |
| 50 | `MED-TICKET-0050` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / size bằng 0 / provider missing [MED-TICKET-0050] | Critical | Untested |
| 51 | `MED-TICKET-0051` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / size vượt 100 MiB (104857601) / provider configured [MED-TICKET-0051] | Critical | Untested |
| 52 | `MED-TICKET-0052` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / size vượt 100 MiB (104857601) / provider missing [MED-TICKET-0052] | Critical | Untested |
| 53 | `MED-TICKET-0053` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / tên file dài 256 ký tự / provider configured [MED-TICKET-0053] | Critical | Untested |
| 54 | `MED-TICKET-0054` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / tên file dài 256 ký tự / provider missing [MED-TICKET-0054] | Critical | Untested |
| 55 | `MED-TICKET-0055` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / MIME không hỗ trợ (application/pdf) / provider configured [MED-TICKET-0055] | Critical | Untested |
| 56 | `MED-TICKET-0056` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / MIME không hỗ trợ (application/pdf) / provider missing [MED-TICKET-0056] | Critical | Untested |
| 57 | `MED-TICKET-0057` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ') / provider configured [MED-TICKET-0057] | Critical | Untested |
| 58 | `MED-TICKET-0058` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ') / provider missing [MED-TICKET-0058] | Critical | Untested |
| 59 | `MED-TICKET-0059` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / request JSON sai cú pháp / provider configured [MED-TICKET-0059] | Critical | Untested |
| 60 | `MED-TICKET-0060` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / request JSON sai cú pháp / provider missing [MED-TICKET-0060] | Critical | Untested |
| 61 | `MED-TICKET-0061` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / request ảnh hợp lệ / provider configured [MED-TICKET-0061] | Critical | Untested |
| 62 | `MED-TICKET-0062` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / request ảnh hợp lệ / provider missing [MED-TICKET-0062] | Critical | Untested |
| 63 | `MED-TICKET-0063` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / request video hợp lệ / provider configured [MED-TICKET-0063] | Critical | Untested |
| 64 | `MED-TICKET-0064` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / request video hợp lệ / provider missing [MED-TICKET-0064] | Critical | Untested |
| 65 | `MED-TICKET-0065` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / thiếu fileName / provider configured [MED-TICKET-0065] | Critical | Untested |
| 66 | `MED-TICKET-0066` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / thiếu fileName / provider missing [MED-TICKET-0066] | Critical | Untested |
| 67 | `MED-TICKET-0067` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / kind không hợp lệ ('document') / provider configured [MED-TICKET-0067] | Critical | Untested |
| 68 | `MED-TICKET-0068` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / kind không hợp lệ ('document') / provider missing [MED-TICKET-0068] | Critical | Untested |
| 69 | `MED-TICKET-0069` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / size bằng 0 / provider configured [MED-TICKET-0069] | Critical | Untested |
| 70 | `MED-TICKET-0070` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / size bằng 0 / provider missing [MED-TICKET-0070] | Critical | Untested |
| 71 | `MED-TICKET-0071` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / size vượt 100 MiB (104857601) / provider configured [MED-TICKET-0071] | Critical | Untested |
| 72 | `MED-TICKET-0072` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / size vượt 100 MiB (104857601) / provider missing [MED-TICKET-0072] | Critical | Untested |
| 73 | `MED-TICKET-0073` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / tên file dài 256 ký tự / provider configured [MED-TICKET-0073] | Critical | Untested |
| 74 | `MED-TICKET-0074` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / tên file dài 256 ký tự / provider missing [MED-TICKET-0074] | Critical | Untested |
| 75 | `MED-TICKET-0075` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / MIME không hỗ trợ (application/pdf) / provider configured [MED-TICKET-0075] | Critical | Untested |
| 76 | `MED-TICKET-0076` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / MIME không hỗ trợ (application/pdf) / provider missing [MED-TICKET-0076] | Critical | Untested |
| 77 | `MED-TICKET-0077` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ') / provider configured [MED-TICKET-0077] | Critical | Untested |
| 78 | `MED-TICKET-0078` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ') / provider missing [MED-TICKET-0078] | Critical | Untested |
| 79 | `MED-TICKET-0079` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / request JSON sai cú pháp / provider configured [MED-TICKET-0079] | Critical | Untested |
| 80 | `MED-TICKET-0080` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / request JSON sai cú pháp / provider missing [MED-TICKET-0080] | Critical | Untested |
| 81 | `MED-TICKET-0081` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / request ảnh hợp lệ / provider configured [MED-TICKET-0081] | Critical | Untested |
| 82 | `MED-TICKET-0082` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / request ảnh hợp lệ / provider missing [MED-TICKET-0082] | Critical | Untested |
| 83 | `MED-TICKET-0083` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / request video hợp lệ / provider configured [MED-TICKET-0083] | Critical | Untested |
| 84 | `MED-TICKET-0084` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / request video hợp lệ / provider missing [MED-TICKET-0084] | Critical | Untested |
| 85 | `MED-TICKET-0085` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / thiếu fileName / provider configured [MED-TICKET-0085] | Critical | Untested |
| 86 | `MED-TICKET-0086` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / thiếu fileName / provider missing [MED-TICKET-0086] | Critical | Untested |
| 87 | `MED-TICKET-0087` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / kind không hợp lệ ('document') / provider configured [MED-TICKET-0087] | Critical | Untested |
| 88 | `MED-TICKET-0088` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / kind không hợp lệ ('document') / provider missing [MED-TICKET-0088] | Critical | Untested |
| 89 | `MED-TICKET-0089` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / size bằng 0 / provider configured [MED-TICKET-0089] | Critical | Untested |
| 90 | `MED-TICKET-0090` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / size bằng 0 / provider missing [MED-TICKET-0090] | Critical | Untested |
| 91 | `MED-TICKET-0091` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / size vượt 100 MiB (104857601) / provider configured [MED-TICKET-0091] | Critical | Untested |
| 92 | `MED-TICKET-0092` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / size vượt 100 MiB (104857601) / provider missing [MED-TICKET-0092] | Critical | Untested |
| 93 | `MED-TICKET-0093` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / tên file dài 256 ký tự / provider configured [MED-TICKET-0093] | Critical | Untested |
| 94 | `MED-TICKET-0094` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / tên file dài 256 ký tự / provider missing [MED-TICKET-0094] | Critical | Untested |
| 95 | `MED-TICKET-0095` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / MIME không hỗ trợ (application/pdf) / provider configured [MED-TICKET-0095] | Critical | Untested |
| 96 | `MED-TICKET-0096` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / MIME không hỗ trợ (application/pdf) / provider missing [MED-TICKET-0096] | Critical | Untested |
| 97 | `MED-TICKET-0097` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ') / provider configured [MED-TICKET-0097] | Critical | Untested |
| 98 | `MED-TICKET-0098` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ') / provider missing [MED-TICKET-0098] | Critical | Untested |
| 99 | `MED-TICKET-0099` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / request JSON sai cú pháp / provider configured [MED-TICKET-0099] | Critical | Untested |
| 100 | `MED-TICKET-0100` | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / request JSON sai cú pháp / provider missing [MED-TICKET-0100] | Critical | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. MED-TICKET-0001 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / request ảnh hợp lệ / provider configured [MED-TICKET-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0001 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / request ảnh hợp lệ / provider configured [MED-TICKET-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với chưa xác thực / request ảnh hợp lệ / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'request ảnh hợp lệ': {"fileName":"qa.webp","contentType":"image/webp","size":1024,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"fileName":"qa.webp","contentType":"image/webp","size":1024,"kind":"image"}. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 2. MED-TICKET-0002 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / request ảnh hợp lệ / provider missing [MED-TICKET-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0002 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / request ảnh hợp lệ / provider missing [MED-TICKET-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với chưa xác thực / request ảnh hợp lệ / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'request ảnh hợp lệ': {"fileName":"qa.webp","contentType":"image/webp","size":1024,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"fileName":"qa.webp","contentType":"image/webp","size":1024,"kind":"image"}. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 3. MED-TICKET-0003 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / request video hợp lệ / provider configured [MED-TICKET-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0003 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / request video hợp lệ / provider configured [MED-TICKET-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với chưa xác thực / request video hợp lệ / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'request video hợp lệ': {"fileName":"qa.mp4","contentType":"video/mp4","size":1048576,"kind":"video"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"fileName":"qa.mp4","contentType":"video/mp4","size":1048576,"kind":"video"}. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 4. MED-TICKET-0004 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / request video hợp lệ / provider missing [MED-TICKET-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0004 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / request video hợp lệ / provider missing [MED-TICKET-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với chưa xác thực / request video hợp lệ / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'request video hợp lệ': {"fileName":"qa.mp4","contentType":"video/mp4","size":1048576,"kind":"video"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"fileName":"qa.mp4","contentType":"video/mp4","size":1048576,"kind":"video"}. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 5. MED-TICKET-0005 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / thiếu fileName / provider configured [MED-TICKET-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0005 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / thiếu fileName / provider configured [MED-TICKET-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với chưa xác thực / thiếu fileName / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'thiếu fileName': {"contentType":"image/webp","size":1024,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"contentType":"image/webp","size":1024,"kind":"image"}. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 6. MED-TICKET-0006 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / thiếu fileName / provider missing [MED-TICKET-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0006 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / thiếu fileName / provider missing [MED-TICKET-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với chưa xác thực / thiếu fileName / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'thiếu fileName': {"contentType":"image/webp","size":1024,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"contentType":"image/webp","size":1024,"kind":"image"}. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 7. MED-TICKET-0007 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / kind không hợp lệ ('document') / provider configured [MED-TICKET-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0007 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / kind không hợp lệ ('document') / provider configured [MED-TICKET-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với chưa xác thực / kind không hợp lệ ('document') / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'kind không hợp lệ ('document')': {"fileName":"qa.pdf","contentType":"image/webp","size":1024,"kind":"document"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"fileName":"qa.pdf","contentType":"image/webp","size":1024,"kind":"document"}. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 8. MED-TICKET-0008 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / kind không hợp lệ ('document') / provider missing [MED-TICKET-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0008 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / kind không hợp lệ ('document') / provider missing [MED-TICKET-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với chưa xác thực / kind không hợp lệ ('document') / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'kind không hợp lệ ('document')': {"fileName":"qa.pdf","contentType":"image/webp","size":1024,"kind":"document"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"fileName":"qa.pdf","contentType":"image/webp","size":1024,"kind":"document"}. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 9. MED-TICKET-0009 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / size bằng 0 / provider configured [MED-TICKET-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0009 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / size bằng 0 / provider configured [MED-TICKET-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với chưa xác thực / size bằng 0 / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'size bằng 0': {"fileName":"qa.webp","contentType":"image/webp","size":0,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"fileName":"qa.webp","contentType":"image/webp","size":0,"kind":"image"}. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 10. MED-TICKET-0010 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / size bằng 0 / provider missing [MED-TICKET-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0010 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / size bằng 0 / provider missing [MED-TICKET-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với chưa xác thực / size bằng 0 / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'size bằng 0': {"fileName":"qa.webp","contentType":"image/webp","size":0,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"fileName":"qa.webp","contentType":"image/webp","size":0,"kind":"image"}. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 11. MED-TICKET-0011 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / size vượt 100 MiB (104857601) / provider configured [MED-TICKET-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0011 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / size vượt 100 MiB (104857601) / provider configured [MED-TICKET-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với chưa xác thực / size vượt 100 MiB (104857601) / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'size vượt 100 MiB (104857601)': {"fileName":"qa.mp4","contentType":"video/mp4","size":104857601,"kind":"video"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"fileName":"qa.mp4","contentType":"video/mp4","size":104857601,"kind":"video"}. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 12. MED-TICKET-0012 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / size vượt 100 MiB (104857601) / provider missing [MED-TICKET-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0012 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / size vượt 100 MiB (104857601) / provider missing [MED-TICKET-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với chưa xác thực / size vượt 100 MiB (104857601) / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'size vượt 100 MiB (104857601)': {"fileName":"qa.mp4","contentType":"video/mp4","size":104857601,"kind":"video"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"fileName":"qa.mp4","contentType":"video/mp4","size":104857601,"kind":"video"}. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 13. MED-TICKET-0013 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / tên file dài 256 ký tự / provider configured [MED-TICKET-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0013 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / tên file dài 256 ký tự / provider configured [MED-TICKET-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với chưa xác thực / tên file dài 256 ký tự / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'tên file dài 256 ký tự': fileName=repeat("a",256), contentType="image/webp", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: fileName=repeat("a",256), contentType="image/webp", size=1024, kind="image". Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 14. MED-TICKET-0014 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / tên file dài 256 ký tự / provider missing [MED-TICKET-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0014 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / tên file dài 256 ký tự / provider missing [MED-TICKET-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với chưa xác thực / tên file dài 256 ký tự / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'tên file dài 256 ký tự': fileName=repeat("a",256), contentType="image/webp", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: fileName=repeat("a",256), contentType="image/webp", size=1024, kind="image". Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 15. MED-TICKET-0015 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / MIME không hỗ trợ (application/pdf) / provider configured [MED-TICKET-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0015 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / MIME không hỗ trợ (application/pdf) / provider configured [MED-TICKET-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với chưa xác thực / MIME không hỗ trợ (application/pdf) / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME không hỗ trợ (application/pdf)': {"fileName":"qa.pdf","contentType":"application/pdf","size":1024,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"fileName":"qa.pdf","contentType":"application/pdf","size":1024,"kind":"image"}. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 16. MED-TICKET-0016 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / MIME không hỗ trợ (application/pdf) / provider missing [MED-TICKET-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0016 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / MIME không hỗ trợ (application/pdf) / provider missing [MED-TICKET-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với chưa xác thực / MIME không hỗ trợ (application/pdf) / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME không hỗ trợ (application/pdf)': {"fileName":"qa.pdf","contentType":"application/pdf","size":1024,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"fileName":"qa.pdf","contentType":"application/pdf","size":1024,"kind":"image"}. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 17. MED-TICKET-0017 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ') / provider configured [MED-TICKET-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0017 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ') / provider configured [MED-TICKET-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với chưa xác thực / MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ') / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ')': {"fileName":"qa.webp","contentType":" IMAGE/WEBP ","size":1024,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"fileName":"qa.webp","contentType":" IMAGE/WEBP ","size":1024,"kind":"image"}. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 18. MED-TICKET-0018 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ') / provider missing [MED-TICKET-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0018 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ') / provider missing [MED-TICKET-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với chưa xác thực / MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ') / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ')': {"fileName":"qa.webp","contentType":" IMAGE/WEBP ","size":1024,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"fileName":"qa.webp","contentType":" IMAGE/WEBP ","size":1024,"kind":"image"}. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 19. MED-TICKET-0019 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / request JSON sai cú pháp / provider configured [MED-TICKET-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0019 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / request JSON sai cú pháp / provider configured [MED-TICKET-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với chưa xác thực / request JSON sai cú pháp / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'request JSON sai cú pháp': raw body={"kind":. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: raw body={"kind":. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 20. MED-TICKET-0020 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / request JSON sai cú pháp / provider missing [MED-TICKET-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0020 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — chưa xác thực / request JSON sai cú pháp / provider missing [MED-TICKET-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với chưa xác thực / request JSON sai cú pháp / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'request JSON sai cú pháp': raw body={"kind":. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: raw body={"kind":. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 21. MED-TICKET-0021 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / request ảnh hợp lệ / provider configured [MED-TICKET-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0021 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / request ảnh hợp lệ / provider configured [MED-TICKET-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với token sai/hết hạn / request ảnh hợp lệ / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'request ảnh hợp lệ': {"fileName":"qa.webp","contentType":"image/webp","size":1024,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: {"fileName":"qa.webp","contentType":"image/webp","size":1024,"kind":"image"}. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 22. MED-TICKET-0022 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / request ảnh hợp lệ / provider missing [MED-TICKET-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0022 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / request ảnh hợp lệ / provider missing [MED-TICKET-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với token sai/hết hạn / request ảnh hợp lệ / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'request ảnh hợp lệ': {"fileName":"qa.webp","contentType":"image/webp","size":1024,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: {"fileName":"qa.webp","contentType":"image/webp","size":1024,"kind":"image"}. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 23. MED-TICKET-0023 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / request video hợp lệ / provider configured [MED-TICKET-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0023 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / request video hợp lệ / provider configured [MED-TICKET-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với token sai/hết hạn / request video hợp lệ / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'request video hợp lệ': {"fileName":"qa.mp4","contentType":"video/mp4","size":1048576,"kind":"video"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: {"fileName":"qa.mp4","contentType":"video/mp4","size":1048576,"kind":"video"}. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 24. MED-TICKET-0024 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / request video hợp lệ / provider missing [MED-TICKET-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0024 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / request video hợp lệ / provider missing [MED-TICKET-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với token sai/hết hạn / request video hợp lệ / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'request video hợp lệ': {"fileName":"qa.mp4","contentType":"video/mp4","size":1048576,"kind":"video"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: {"fileName":"qa.mp4","contentType":"video/mp4","size":1048576,"kind":"video"}. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 25. MED-TICKET-0025 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / thiếu fileName / provider configured [MED-TICKET-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0025 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / thiếu fileName / provider configured [MED-TICKET-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với token sai/hết hạn / thiếu fileName / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'thiếu fileName': {"contentType":"image/webp","size":1024,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: {"contentType":"image/webp","size":1024,"kind":"image"}. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 26. MED-TICKET-0026 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / thiếu fileName / provider missing [MED-TICKET-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0026 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / thiếu fileName / provider missing [MED-TICKET-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với token sai/hết hạn / thiếu fileName / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'thiếu fileName': {"contentType":"image/webp","size":1024,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: {"contentType":"image/webp","size":1024,"kind":"image"}. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 27. MED-TICKET-0027 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / kind không hợp lệ ('document') / provider configured [MED-TICKET-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0027 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / kind không hợp lệ ('document') / provider configured [MED-TICKET-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với token sai/hết hạn / kind không hợp lệ ('document') / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'kind không hợp lệ ('document')': {"fileName":"qa.pdf","contentType":"image/webp","size":1024,"kind":"document"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: {"fileName":"qa.pdf","contentType":"image/webp","size":1024,"kind":"document"}. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 28. MED-TICKET-0028 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / kind không hợp lệ ('document') / provider missing [MED-TICKET-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0028 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / kind không hợp lệ ('document') / provider missing [MED-TICKET-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với token sai/hết hạn / kind không hợp lệ ('document') / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'kind không hợp lệ ('document')': {"fileName":"qa.pdf","contentType":"image/webp","size":1024,"kind":"document"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: {"fileName":"qa.pdf","contentType":"image/webp","size":1024,"kind":"document"}. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 29. MED-TICKET-0029 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / size bằng 0 / provider configured [MED-TICKET-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0029 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / size bằng 0 / provider configured [MED-TICKET-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với token sai/hết hạn / size bằng 0 / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'size bằng 0': {"fileName":"qa.webp","contentType":"image/webp","size":0,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: {"fileName":"qa.webp","contentType":"image/webp","size":0,"kind":"image"}. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 30. MED-TICKET-0030 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / size bằng 0 / provider missing [MED-TICKET-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0030 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / size bằng 0 / provider missing [MED-TICKET-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với token sai/hết hạn / size bằng 0 / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'size bằng 0': {"fileName":"qa.webp","contentType":"image/webp","size":0,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: {"fileName":"qa.webp","contentType":"image/webp","size":0,"kind":"image"}. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 31. MED-TICKET-0031 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / size vượt 100 MiB (104857601) / provider configured [MED-TICKET-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0031 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / size vượt 100 MiB (104857601) / provider configured [MED-TICKET-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với token sai/hết hạn / size vượt 100 MiB (104857601) / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'size vượt 100 MiB (104857601)': {"fileName":"qa.mp4","contentType":"video/mp4","size":104857601,"kind":"video"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: {"fileName":"qa.mp4","contentType":"video/mp4","size":104857601,"kind":"video"}. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 32. MED-TICKET-0032 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / size vượt 100 MiB (104857601) / provider missing [MED-TICKET-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0032 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / size vượt 100 MiB (104857601) / provider missing [MED-TICKET-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với token sai/hết hạn / size vượt 100 MiB (104857601) / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'size vượt 100 MiB (104857601)': {"fileName":"qa.mp4","contentType":"video/mp4","size":104857601,"kind":"video"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: {"fileName":"qa.mp4","contentType":"video/mp4","size":104857601,"kind":"video"}. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 33. MED-TICKET-0033 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / tên file dài 256 ký tự / provider configured [MED-TICKET-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0033 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / tên file dài 256 ký tự / provider configured [MED-TICKET-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với token sai/hết hạn / tên file dài 256 ký tự / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'tên file dài 256 ký tự': fileName=repeat("a",256), contentType="image/webp", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: fileName=repeat("a",256), contentType="image/webp", size=1024, kind="image". Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 34. MED-TICKET-0034 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / tên file dài 256 ký tự / provider missing [MED-TICKET-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0034 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / tên file dài 256 ký tự / provider missing [MED-TICKET-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với token sai/hết hạn / tên file dài 256 ký tự / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'tên file dài 256 ký tự': fileName=repeat("a",256), contentType="image/webp", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: fileName=repeat("a",256), contentType="image/webp", size=1024, kind="image". Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 35. MED-TICKET-0035 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / MIME không hỗ trợ (application/pdf) / provider configured [MED-TICKET-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0035 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / MIME không hỗ trợ (application/pdf) / provider configured [MED-TICKET-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với token sai/hết hạn / MIME không hỗ trợ (application/pdf) / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME không hỗ trợ (application/pdf)': {"fileName":"qa.pdf","contentType":"application/pdf","size":1024,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: {"fileName":"qa.pdf","contentType":"application/pdf","size":1024,"kind":"image"}. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 36. MED-TICKET-0036 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / MIME không hỗ trợ (application/pdf) / provider missing [MED-TICKET-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0036 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / MIME không hỗ trợ (application/pdf) / provider missing [MED-TICKET-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với token sai/hết hạn / MIME không hỗ trợ (application/pdf) / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME không hỗ trợ (application/pdf)': {"fileName":"qa.pdf","contentType":"application/pdf","size":1024,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: {"fileName":"qa.pdf","contentType":"application/pdf","size":1024,"kind":"image"}. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 37. MED-TICKET-0037 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ') / provider configured [MED-TICKET-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0037 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ') / provider configured [MED-TICKET-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với token sai/hết hạn / MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ') / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ')': {"fileName":"qa.webp","contentType":" IMAGE/WEBP ","size":1024,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: {"fileName":"qa.webp","contentType":" IMAGE/WEBP ","size":1024,"kind":"image"}. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 38. MED-TICKET-0038 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ') / provider missing [MED-TICKET-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0038 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ') / provider missing [MED-TICKET-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với token sai/hết hạn / MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ') / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ')': {"fileName":"qa.webp","contentType":" IMAGE/WEBP ","size":1024,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: {"fileName":"qa.webp","contentType":" IMAGE/WEBP ","size":1024,"kind":"image"}. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 39. MED-TICKET-0039 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / request JSON sai cú pháp / provider configured [MED-TICKET-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0039 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / request JSON sai cú pháp / provider configured [MED-TICKET-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với token sai/hết hạn / request JSON sai cú pháp / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'request JSON sai cú pháp': raw body={"kind":. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: raw body={"kind":. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 40. MED-TICKET-0040 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / request JSON sai cú pháp / provider missing [MED-TICKET-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0040 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — token sai/hết hạn / request JSON sai cú pháp / provider missing [MED-TICKET-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với token sai/hết hạn / request JSON sai cú pháp / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'request JSON sai cú pháp': raw body={"kind":. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: raw body={"kind":. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 41. MED-TICKET-0041 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / request ảnh hợp lệ / provider configured [MED-TICKET-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0041 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / request ảnh hợp lệ / provider configured [MED-TICKET-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Guest (token role GUEST ngoài ContentCreators) / request ảnh hợp lệ / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Guest (token role GUEST ngoài ContentCreators)' (Bearer QA_GUEST_ROLE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'request ảnh hợp lệ': {"fileName":"qa.webp","contentType":"image/webp","size":1024,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest (token role GUEST ngoài ContentCreators); auth: Bearer QA_GUEST_ROLE. Request: {"fileName":"qa.webp","contentType":"image/webp","size":1024,"kind":"image"}. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Guest (token role GUEST ngoài ContentCreators)', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 42. MED-TICKET-0042 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / request ảnh hợp lệ / provider missing [MED-TICKET-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0042 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / request ảnh hợp lệ / provider missing [MED-TICKET-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Guest (token role GUEST ngoài ContentCreators) / request ảnh hợp lệ / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'Guest (token role GUEST ngoài ContentCreators)' (Bearer QA_GUEST_ROLE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'request ảnh hợp lệ': {"fileName":"qa.webp","contentType":"image/webp","size":1024,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest (token role GUEST ngoài ContentCreators); auth: Bearer QA_GUEST_ROLE. Request: {"fileName":"qa.webp","contentType":"image/webp","size":1024,"kind":"image"}. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Guest (token role GUEST ngoài ContentCreators)', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 43. MED-TICKET-0043 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / request video hợp lệ / provider configured [MED-TICKET-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0043 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / request video hợp lệ / provider configured [MED-TICKET-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Guest (token role GUEST ngoài ContentCreators) / request video hợp lệ / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Guest (token role GUEST ngoài ContentCreators)' (Bearer QA_GUEST_ROLE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'request video hợp lệ': {"fileName":"qa.mp4","contentType":"video/mp4","size":1048576,"kind":"video"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest (token role GUEST ngoài ContentCreators); auth: Bearer QA_GUEST_ROLE. Request: {"fileName":"qa.mp4","contentType":"video/mp4","size":1048576,"kind":"video"}. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Guest (token role GUEST ngoài ContentCreators)', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 44. MED-TICKET-0044 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / request video hợp lệ / provider missing [MED-TICKET-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0044 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / request video hợp lệ / provider missing [MED-TICKET-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Guest (token role GUEST ngoài ContentCreators) / request video hợp lệ / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'Guest (token role GUEST ngoài ContentCreators)' (Bearer QA_GUEST_ROLE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'request video hợp lệ': {"fileName":"qa.mp4","contentType":"video/mp4","size":1048576,"kind":"video"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest (token role GUEST ngoài ContentCreators); auth: Bearer QA_GUEST_ROLE. Request: {"fileName":"qa.mp4","contentType":"video/mp4","size":1048576,"kind":"video"}. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Guest (token role GUEST ngoài ContentCreators)', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 45. MED-TICKET-0045 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / thiếu fileName / provider configured [MED-TICKET-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0045 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / thiếu fileName / provider configured [MED-TICKET-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Guest (token role GUEST ngoài ContentCreators) / thiếu fileName / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Guest (token role GUEST ngoài ContentCreators)' (Bearer QA_GUEST_ROLE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'thiếu fileName': {"contentType":"image/webp","size":1024,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest (token role GUEST ngoài ContentCreators); auth: Bearer QA_GUEST_ROLE. Request: {"contentType":"image/webp","size":1024,"kind":"image"}. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Guest (token role GUEST ngoài ContentCreators)', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 46. MED-TICKET-0046 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / thiếu fileName / provider missing [MED-TICKET-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0046 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / thiếu fileName / provider missing [MED-TICKET-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Guest (token role GUEST ngoài ContentCreators) / thiếu fileName / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'Guest (token role GUEST ngoài ContentCreators)' (Bearer QA_GUEST_ROLE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'thiếu fileName': {"contentType":"image/webp","size":1024,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest (token role GUEST ngoài ContentCreators); auth: Bearer QA_GUEST_ROLE. Request: {"contentType":"image/webp","size":1024,"kind":"image"}. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Guest (token role GUEST ngoài ContentCreators)', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 47. MED-TICKET-0047 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / kind không hợp lệ ('document') / provider configured [MED-TICKET-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0047 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / kind không hợp lệ ('document') / provider configured [MED-TICKET-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Guest (token role GUEST ngoài ContentCreators) / kind không hợp lệ ('document') / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Guest (token role GUEST ngoài ContentCreators)' (Bearer QA_GUEST_ROLE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'kind không hợp lệ ('document')': {"fileName":"qa.pdf","contentType":"image/webp","size":1024,"kind":"document"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest (token role GUEST ngoài ContentCreators); auth: Bearer QA_GUEST_ROLE. Request: {"fileName":"qa.pdf","contentType":"image/webp","size":1024,"kind":"document"}. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Guest (token role GUEST ngoài ContentCreators)', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 48. MED-TICKET-0048 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / kind không hợp lệ ('document') / provider missing [MED-TICKET-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0048 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / kind không hợp lệ ('document') / provider missing [MED-TICKET-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Guest (token role GUEST ngoài ContentCreators) / kind không hợp lệ ('document') / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'Guest (token role GUEST ngoài ContentCreators)' (Bearer QA_GUEST_ROLE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'kind không hợp lệ ('document')': {"fileName":"qa.pdf","contentType":"image/webp","size":1024,"kind":"document"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest (token role GUEST ngoài ContentCreators); auth: Bearer QA_GUEST_ROLE. Request: {"fileName":"qa.pdf","contentType":"image/webp","size":1024,"kind":"document"}. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Guest (token role GUEST ngoài ContentCreators)', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 49. MED-TICKET-0049 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / size bằng 0 / provider configured [MED-TICKET-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0049 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / size bằng 0 / provider configured [MED-TICKET-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Guest (token role GUEST ngoài ContentCreators) / size bằng 0 / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Guest (token role GUEST ngoài ContentCreators)' (Bearer QA_GUEST_ROLE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'size bằng 0': {"fileName":"qa.webp","contentType":"image/webp","size":0,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest (token role GUEST ngoài ContentCreators); auth: Bearer QA_GUEST_ROLE. Request: {"fileName":"qa.webp","contentType":"image/webp","size":0,"kind":"image"}. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Guest (token role GUEST ngoài ContentCreators)', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 50. MED-TICKET-0050 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / size bằng 0 / provider missing [MED-TICKET-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0050 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / size bằng 0 / provider missing [MED-TICKET-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Guest (token role GUEST ngoài ContentCreators) / size bằng 0 / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'Guest (token role GUEST ngoài ContentCreators)' (Bearer QA_GUEST_ROLE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'size bằng 0': {"fileName":"qa.webp","contentType":"image/webp","size":0,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest (token role GUEST ngoài ContentCreators); auth: Bearer QA_GUEST_ROLE. Request: {"fileName":"qa.webp","contentType":"image/webp","size":0,"kind":"image"}. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Guest (token role GUEST ngoài ContentCreators)', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 51. MED-TICKET-0051 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / size vượt 100 MiB (104857601) / provider configured [MED-TICKET-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0051 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / size vượt 100 MiB (104857601) / provider configured [MED-TICKET-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Guest (token role GUEST ngoài ContentCreators) / size vượt 100 MiB (104857601) / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Guest (token role GUEST ngoài ContentCreators)' (Bearer QA_GUEST_ROLE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'size vượt 100 MiB (104857601)': {"fileName":"qa.mp4","contentType":"video/mp4","size":104857601,"kind":"video"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest (token role GUEST ngoài ContentCreators); auth: Bearer QA_GUEST_ROLE. Request: {"fileName":"qa.mp4","contentType":"video/mp4","size":104857601,"kind":"video"}. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Guest (token role GUEST ngoài ContentCreators)', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 52. MED-TICKET-0052 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / size vượt 100 MiB (104857601) / provider missing [MED-TICKET-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0052 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / size vượt 100 MiB (104857601) / provider missing [MED-TICKET-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Guest (token role GUEST ngoài ContentCreators) / size vượt 100 MiB (104857601) / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'Guest (token role GUEST ngoài ContentCreators)' (Bearer QA_GUEST_ROLE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'size vượt 100 MiB (104857601)': {"fileName":"qa.mp4","contentType":"video/mp4","size":104857601,"kind":"video"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest (token role GUEST ngoài ContentCreators); auth: Bearer QA_GUEST_ROLE. Request: {"fileName":"qa.mp4","contentType":"video/mp4","size":104857601,"kind":"video"}. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Guest (token role GUEST ngoài ContentCreators)', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 53. MED-TICKET-0053 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / tên file dài 256 ký tự / provider configured [MED-TICKET-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0053 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / tên file dài 256 ký tự / provider configured [MED-TICKET-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Guest (token role GUEST ngoài ContentCreators) / tên file dài 256 ký tự / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Guest (token role GUEST ngoài ContentCreators)' (Bearer QA_GUEST_ROLE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'tên file dài 256 ký tự': fileName=repeat("a",256), contentType="image/webp", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest (token role GUEST ngoài ContentCreators); auth: Bearer QA_GUEST_ROLE. Request: fileName=repeat("a",256), contentType="image/webp", size=1024, kind="image". Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Guest (token role GUEST ngoài ContentCreators)', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 54. MED-TICKET-0054 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / tên file dài 256 ký tự / provider missing [MED-TICKET-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0054 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / tên file dài 256 ký tự / provider missing [MED-TICKET-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Guest (token role GUEST ngoài ContentCreators) / tên file dài 256 ký tự / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'Guest (token role GUEST ngoài ContentCreators)' (Bearer QA_GUEST_ROLE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'tên file dài 256 ký tự': fileName=repeat("a",256), contentType="image/webp", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest (token role GUEST ngoài ContentCreators); auth: Bearer QA_GUEST_ROLE. Request: fileName=repeat("a",256), contentType="image/webp", size=1024, kind="image". Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Guest (token role GUEST ngoài ContentCreators)', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 55. MED-TICKET-0055 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / MIME không hỗ trợ (application/pdf) / provider configured [MED-TICKET-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0055 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / MIME không hỗ trợ (application/pdf) / provider configured [MED-TICKET-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Guest (token role GUEST ngoài ContentCreators) / MIME không hỗ trợ (application/pdf) / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Guest (token role GUEST ngoài ContentCreators)' (Bearer QA_GUEST_ROLE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME không hỗ trợ (application/pdf)': {"fileName":"qa.pdf","contentType":"application/pdf","size":1024,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest (token role GUEST ngoài ContentCreators); auth: Bearer QA_GUEST_ROLE. Request: {"fileName":"qa.pdf","contentType":"application/pdf","size":1024,"kind":"image"}. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Guest (token role GUEST ngoài ContentCreators)', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 56. MED-TICKET-0056 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / MIME không hỗ trợ (application/pdf) / provider missing [MED-TICKET-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0056 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / MIME không hỗ trợ (application/pdf) / provider missing [MED-TICKET-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Guest (token role GUEST ngoài ContentCreators) / MIME không hỗ trợ (application/pdf) / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'Guest (token role GUEST ngoài ContentCreators)' (Bearer QA_GUEST_ROLE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME không hỗ trợ (application/pdf)': {"fileName":"qa.pdf","contentType":"application/pdf","size":1024,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest (token role GUEST ngoài ContentCreators); auth: Bearer QA_GUEST_ROLE. Request: {"fileName":"qa.pdf","contentType":"application/pdf","size":1024,"kind":"image"}. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Guest (token role GUEST ngoài ContentCreators)', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 57. MED-TICKET-0057 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ') / provider configured [MED-TICKET-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0057 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ') / provider configured [MED-TICKET-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Guest (token role GUEST ngoài ContentCreators) / MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ') / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Guest (token role GUEST ngoài ContentCreators)' (Bearer QA_GUEST_ROLE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ')': {"fileName":"qa.webp","contentType":" IMAGE/WEBP ","size":1024,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest (token role GUEST ngoài ContentCreators); auth: Bearer QA_GUEST_ROLE. Request: {"fileName":"qa.webp","contentType":" IMAGE/WEBP ","size":1024,"kind":"image"}. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Guest (token role GUEST ngoài ContentCreators)', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 58. MED-TICKET-0058 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ') / provider missing [MED-TICKET-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0058 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ') / provider missing [MED-TICKET-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Guest (token role GUEST ngoài ContentCreators) / MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ') / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'Guest (token role GUEST ngoài ContentCreators)' (Bearer QA_GUEST_ROLE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ')': {"fileName":"qa.webp","contentType":" IMAGE/WEBP ","size":1024,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest (token role GUEST ngoài ContentCreators); auth: Bearer QA_GUEST_ROLE. Request: {"fileName":"qa.webp","contentType":" IMAGE/WEBP ","size":1024,"kind":"image"}. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Guest (token role GUEST ngoài ContentCreators)', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 59. MED-TICKET-0059 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / request JSON sai cú pháp / provider configured [MED-TICKET-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0059 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / request JSON sai cú pháp / provider configured [MED-TICKET-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Guest (token role GUEST ngoài ContentCreators) / request JSON sai cú pháp / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Guest (token role GUEST ngoài ContentCreators)' (Bearer QA_GUEST_ROLE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'request JSON sai cú pháp': raw body={"kind":. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest (token role GUEST ngoài ContentCreators); auth: Bearer QA_GUEST_ROLE. Request: raw body={"kind":. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Guest (token role GUEST ngoài ContentCreators)', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 60. MED-TICKET-0060 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / request JSON sai cú pháp / provider missing [MED-TICKET-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0060 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Guest (token role GUEST ngoài ContentCreators) / request JSON sai cú pháp / provider missing [MED-TICKET-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Guest (token role GUEST ngoài ContentCreators) / request JSON sai cú pháp / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'Guest (token role GUEST ngoài ContentCreators)' (Bearer QA_GUEST_ROLE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'request JSON sai cú pháp': raw body={"kind":. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest (token role GUEST ngoài ContentCreators); auth: Bearer QA_GUEST_ROLE. Request: raw body={"kind":. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Guest (token role GUEST ngoài ContentCreators)', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 61. MED-TICKET-0061 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / request ảnh hợp lệ / provider configured [MED-TICKET-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0061 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / request ảnh hợp lệ / provider configured [MED-TICKET-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Member còn hạn / request ảnh hợp lệ / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'request ảnh hợp lệ': {"fileName":"qa.webp","contentType":"image/webp","size":1024,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"fileName":"qa.webp","contentType":"image/webp","size":1024,"kind":"image"}. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('request ảnh hợp lệ', 'provider configured'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (ContentCreator hợp lệ nhận ticket ký sẵn hết hạn sau 15 phút, không lộ ApiSecret). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 62. MED-TICKET-0062 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / request ảnh hợp lệ / provider missing [MED-TICKET-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0062 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / request ảnh hợp lệ / provider missing [MED-TICKET-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Member còn hạn / request ảnh hợp lệ / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'request ảnh hợp lệ': {"fileName":"qa.webp","contentType":"image/webp","size":1024,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"fileName":"qa.webp","contentType":"image/webp","size":1024,"kind":"image"}. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket ('request ảnh hợp lệ') khi Cloudinary chưa cấu hình (provider missing): MediaController kiểm tra !cloudinary.IsConfigured và trả ngay HTTP 503 Service Unavailable; 0 dòng UploadTickets được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 63. MED-TICKET-0063 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / request video hợp lệ / provider configured [MED-TICKET-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0063 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / request video hợp lệ / provider configured [MED-TICKET-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Member còn hạn / request video hợp lệ / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'request video hợp lệ': {"fileName":"qa.mp4","contentType":"video/mp4","size":1048576,"kind":"video"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"fileName":"qa.mp4","contentType":"video/mp4","size":1048576,"kind":"video"}. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('request video hợp lệ', 'provider configured'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (ContentCreator hợp lệ nhận ticket ký sẵn hết hạn sau 15 phút, không lộ ApiSecret). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 64. MED-TICKET-0064 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / request video hợp lệ / provider missing [MED-TICKET-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0064 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / request video hợp lệ / provider missing [MED-TICKET-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Member còn hạn / request video hợp lệ / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'request video hợp lệ': {"fileName":"qa.mp4","contentType":"video/mp4","size":1048576,"kind":"video"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"fileName":"qa.mp4","contentType":"video/mp4","size":1048576,"kind":"video"}. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket ('request video hợp lệ') khi Cloudinary chưa cấu hình (provider missing): MediaController kiểm tra !cloudinary.IsConfigured và trả ngay HTTP 503 Service Unavailable; 0 dòng UploadTickets được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 65. MED-TICKET-0065 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / thiếu fileName / provider configured [MED-TICKET-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0065 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / thiếu fileName / provider configured [MED-TICKET-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Member còn hạn / thiếu fileName / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'thiếu fileName': {"contentType":"image/webp","size":1024,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contentType":"image/webp","size":1024,"kind":"image"}. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'thiếu fileName' (provider configured): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 66. MED-TICKET-0066 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / thiếu fileName / provider missing [MED-TICKET-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0066 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / thiếu fileName / provider missing [MED-TICKET-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Member còn hạn / thiếu fileName / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'thiếu fileName': {"contentType":"image/webp","size":1024,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contentType":"image/webp","size":1024,"kind":"image"}. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'thiếu fileName' (provider missing): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 67. MED-TICKET-0067 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / kind không hợp lệ ('document') / provider configured [MED-TICKET-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0067 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / kind không hợp lệ ('document') / provider configured [MED-TICKET-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Member còn hạn / kind không hợp lệ ('document') / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'kind không hợp lệ ('document')': {"fileName":"qa.pdf","contentType":"image/webp","size":1024,"kind":"document"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"fileName":"qa.pdf","contentType":"image/webp","size":1024,"kind":"document"}. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'kind không hợp lệ ('document')' (provider configured): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 68. MED-TICKET-0068 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / kind không hợp lệ ('document') / provider missing [MED-TICKET-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0068 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / kind không hợp lệ ('document') / provider missing [MED-TICKET-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Member còn hạn / kind không hợp lệ ('document') / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'kind không hợp lệ ('document')': {"fileName":"qa.pdf","contentType":"image/webp","size":1024,"kind":"document"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"fileName":"qa.pdf","contentType":"image/webp","size":1024,"kind":"document"}. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'kind không hợp lệ ('document')' (provider missing): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 69. MED-TICKET-0069 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / size bằng 0 / provider configured [MED-TICKET-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0069 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / size bằng 0 / provider configured [MED-TICKET-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Member còn hạn / size bằng 0 / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'size bằng 0': {"fileName":"qa.webp","contentType":"image/webp","size":0,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"fileName":"qa.webp","contentType":"image/webp","size":0,"kind":"image"}. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'size bằng 0' (provider configured): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 70. MED-TICKET-0070 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / size bằng 0 / provider missing [MED-TICKET-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0070 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / size bằng 0 / provider missing [MED-TICKET-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Member còn hạn / size bằng 0 / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'size bằng 0': {"fileName":"qa.webp","contentType":"image/webp","size":0,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"fileName":"qa.webp","contentType":"image/webp","size":0,"kind":"image"}. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'size bằng 0' (provider missing): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 71. MED-TICKET-0071 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / size vượt 100 MiB (104857601) / provider configured [MED-TICKET-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0071 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / size vượt 100 MiB (104857601) / provider configured [MED-TICKET-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Member còn hạn / size vượt 100 MiB (104857601) / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'size vượt 100 MiB (104857601)': {"fileName":"qa.mp4","contentType":"video/mp4","size":104857601,"kind":"video"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"fileName":"qa.mp4","contentType":"video/mp4","size":104857601,"kind":"video"}. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'size vượt 100 MiB (104857601)' (provider configured): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 72. MED-TICKET-0072 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / size vượt 100 MiB (104857601) / provider missing [MED-TICKET-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0072 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / size vượt 100 MiB (104857601) / provider missing [MED-TICKET-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Member còn hạn / size vượt 100 MiB (104857601) / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'size vượt 100 MiB (104857601)': {"fileName":"qa.mp4","contentType":"video/mp4","size":104857601,"kind":"video"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"fileName":"qa.mp4","contentType":"video/mp4","size":104857601,"kind":"video"}. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'size vượt 100 MiB (104857601)' (provider missing): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 73. MED-TICKET-0073 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / tên file dài 256 ký tự / provider configured [MED-TICKET-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0073 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / tên file dài 256 ký tự / provider configured [MED-TICKET-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Member còn hạn / tên file dài 256 ký tự / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'tên file dài 256 ký tự': fileName=repeat("a",256), contentType="image/webp", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName=repeat("a",256), contentType="image/webp", size=1024, kind="image". Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'tên file dài 256 ký tự' (provider configured): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 74. MED-TICKET-0074 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / tên file dài 256 ký tự / provider missing [MED-TICKET-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0074 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / tên file dài 256 ký tự / provider missing [MED-TICKET-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Member còn hạn / tên file dài 256 ký tự / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'tên file dài 256 ký tự': fileName=repeat("a",256), contentType="image/webp", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName=repeat("a",256), contentType="image/webp", size=1024, kind="image". Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'tên file dài 256 ký tự' (provider missing): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 75. MED-TICKET-0075 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / MIME không hỗ trợ (application/pdf) / provider configured [MED-TICKET-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0075 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / MIME không hỗ trợ (application/pdf) / provider configured [MED-TICKET-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Member còn hạn / MIME không hỗ trợ (application/pdf) / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME không hỗ trợ (application/pdf)': {"fileName":"qa.pdf","contentType":"application/pdf","size":1024,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"fileName":"qa.pdf","contentType":"application/pdf","size":1024,"kind":"image"}. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'MIME không hỗ trợ (application/pdf)' (provider configured): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 76. MED-TICKET-0076 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / MIME không hỗ trợ (application/pdf) / provider missing [MED-TICKET-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0076 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / MIME không hỗ trợ (application/pdf) / provider missing [MED-TICKET-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Member còn hạn / MIME không hỗ trợ (application/pdf) / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME không hỗ trợ (application/pdf)': {"fileName":"qa.pdf","contentType":"application/pdf","size":1024,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"fileName":"qa.pdf","contentType":"application/pdf","size":1024,"kind":"image"}. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket ('MIME không hỗ trợ (application/pdf)') khi Cloudinary chưa cấu hình (provider missing): MediaController kiểm tra !cloudinary.IsConfigured và trả ngay HTTP 503 Service Unavailable; 0 dòng UploadTickets được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 77. MED-TICKET-0077 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ') / provider configured [MED-TICKET-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0077 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ') / provider configured [MED-TICKET-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Member còn hạn / MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ') / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ')': {"fileName":"qa.webp","contentType":" IMAGE/WEBP ","size":1024,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"fileName":"qa.webp","contentType":" IMAGE/WEBP ","size":1024,"kind":"image"}. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ')', 'provider configured'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (ContentCreator hợp lệ nhận ticket ký sẵn hết hạn sau 15 phút, không lộ ApiSecret). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 78. MED-TICKET-0078 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ') / provider missing [MED-TICKET-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0078 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ') / provider missing [MED-TICKET-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Member còn hạn / MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ') / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ')': {"fileName":"qa.webp","contentType":" IMAGE/WEBP ","size":1024,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"fileName":"qa.webp","contentType":" IMAGE/WEBP ","size":1024,"kind":"image"}. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket ('MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ')') khi Cloudinary chưa cấu hình (provider missing): MediaController kiểm tra !cloudinary.IsConfigured và trả ngay HTTP 503 Service Unavailable; 0 dòng UploadTickets được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 79. MED-TICKET-0079 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / request JSON sai cú pháp / provider configured [MED-TICKET-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0079 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / request JSON sai cú pháp / provider configured [MED-TICKET-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Member còn hạn / request JSON sai cú pháp / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'request JSON sai cú pháp': raw body={"kind":. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: raw body={"kind":. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'request JSON sai cú pháp' (provider configured): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 80. MED-TICKET-0080 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / request JSON sai cú pháp / provider missing [MED-TICKET-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0080 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Member còn hạn / request JSON sai cú pháp / provider missing [MED-TICKET-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Member còn hạn / request JSON sai cú pháp / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'request JSON sai cú pháp': raw body={"kind":. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: raw body={"kind":. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'request JSON sai cú pháp' (provider missing): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 81. MED-TICKET-0081 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / request ảnh hợp lệ / provider configured [MED-TICKET-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0081 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / request ảnh hợp lệ / provider configured [MED-TICKET-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Chef / request ảnh hợp lệ / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Chef' (Bearer QA_CHEF) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'request ảnh hợp lệ': {"fileName":"qa.webp","contentType":"image/webp","size":1024,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Chef; auth: Bearer QA_CHEF. Request: {"fileName":"qa.webp","contentType":"image/webp","size":1024,"kind":"image"}. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Chef gọi POST /api/media/upload-ticket hợp lệ ('request ảnh hợp lệ', 'provider configured'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (ContentCreator hợp lệ nhận ticket ký sẵn hết hạn sau 15 phút, không lộ ApiSecret). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 82. MED-TICKET-0082 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / request ảnh hợp lệ / provider missing [MED-TICKET-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0082 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / request ảnh hợp lệ / provider missing [MED-TICKET-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Chef / request ảnh hợp lệ / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'Chef' (Bearer QA_CHEF) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'request ảnh hợp lệ': {"fileName":"qa.webp","contentType":"image/webp","size":1024,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Chef; auth: Bearer QA_CHEF. Request: {"fileName":"qa.webp","contentType":"image/webp","size":1024,"kind":"image"}. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Chef gọi POST /api/media/upload-ticket ('request ảnh hợp lệ') khi Cloudinary chưa cấu hình (provider missing): MediaController kiểm tra !cloudinary.IsConfigured và trả ngay HTTP 503 Service Unavailable; 0 dòng UploadTickets được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 83. MED-TICKET-0083 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / request video hợp lệ / provider configured [MED-TICKET-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0083 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / request video hợp lệ / provider configured [MED-TICKET-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Chef / request video hợp lệ / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Chef' (Bearer QA_CHEF) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'request video hợp lệ': {"fileName":"qa.mp4","contentType":"video/mp4","size":1048576,"kind":"video"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Chef; auth: Bearer QA_CHEF. Request: {"fileName":"qa.mp4","contentType":"video/mp4","size":1048576,"kind":"video"}. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Chef gọi POST /api/media/upload-ticket hợp lệ ('request video hợp lệ', 'provider configured'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (ContentCreator hợp lệ nhận ticket ký sẵn hết hạn sau 15 phút, không lộ ApiSecret). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 84. MED-TICKET-0084 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / request video hợp lệ / provider missing [MED-TICKET-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0084 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / request video hợp lệ / provider missing [MED-TICKET-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Chef / request video hợp lệ / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'Chef' (Bearer QA_CHEF) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'request video hợp lệ': {"fileName":"qa.mp4","contentType":"video/mp4","size":1048576,"kind":"video"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Chef; auth: Bearer QA_CHEF. Request: {"fileName":"qa.mp4","contentType":"video/mp4","size":1048576,"kind":"video"}. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Chef gọi POST /api/media/upload-ticket ('request video hợp lệ') khi Cloudinary chưa cấu hình (provider missing): MediaController kiểm tra !cloudinary.IsConfigured và trả ngay HTTP 503 Service Unavailable; 0 dòng UploadTickets được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 85. MED-TICKET-0085 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / thiếu fileName / provider configured [MED-TICKET-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0085 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / thiếu fileName / provider configured [MED-TICKET-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Chef / thiếu fileName / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Chef' (Bearer QA_CHEF) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'thiếu fileName': {"contentType":"image/webp","size":1024,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Chef; auth: Bearer QA_CHEF. Request: {"contentType":"image/webp","size":1024,"kind":"image"}. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Chef gọi POST /api/media/upload-ticket với 'thiếu fileName' (provider configured): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 86. MED-TICKET-0086 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / thiếu fileName / provider missing [MED-TICKET-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0086 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / thiếu fileName / provider missing [MED-TICKET-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Chef / thiếu fileName / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'Chef' (Bearer QA_CHEF) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'thiếu fileName': {"contentType":"image/webp","size":1024,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Chef; auth: Bearer QA_CHEF. Request: {"contentType":"image/webp","size":1024,"kind":"image"}. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Chef gọi POST /api/media/upload-ticket với 'thiếu fileName' (provider missing): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 87. MED-TICKET-0087 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / kind không hợp lệ ('document') / provider configured [MED-TICKET-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0087 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / kind không hợp lệ ('document') / provider configured [MED-TICKET-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Chef / kind không hợp lệ ('document') / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Chef' (Bearer QA_CHEF) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'kind không hợp lệ ('document')': {"fileName":"qa.pdf","contentType":"image/webp","size":1024,"kind":"document"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Chef; auth: Bearer QA_CHEF. Request: {"fileName":"qa.pdf","contentType":"image/webp","size":1024,"kind":"document"}. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Chef gọi POST /api/media/upload-ticket với 'kind không hợp lệ ('document')' (provider configured): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 88. MED-TICKET-0088 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / kind không hợp lệ ('document') / provider missing [MED-TICKET-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0088 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / kind không hợp lệ ('document') / provider missing [MED-TICKET-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Chef / kind không hợp lệ ('document') / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'Chef' (Bearer QA_CHEF) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'kind không hợp lệ ('document')': {"fileName":"qa.pdf","contentType":"image/webp","size":1024,"kind":"document"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Chef; auth: Bearer QA_CHEF. Request: {"fileName":"qa.pdf","contentType":"image/webp","size":1024,"kind":"document"}. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Chef gọi POST /api/media/upload-ticket với 'kind không hợp lệ ('document')' (provider missing): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 89. MED-TICKET-0089 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / size bằng 0 / provider configured [MED-TICKET-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0089 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / size bằng 0 / provider configured [MED-TICKET-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Chef / size bằng 0 / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Chef' (Bearer QA_CHEF) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'size bằng 0': {"fileName":"qa.webp","contentType":"image/webp","size":0,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Chef; auth: Bearer QA_CHEF. Request: {"fileName":"qa.webp","contentType":"image/webp","size":0,"kind":"image"}. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Chef gọi POST /api/media/upload-ticket với 'size bằng 0' (provider configured): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 90. MED-TICKET-0090 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / size bằng 0 / provider missing [MED-TICKET-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0090 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / size bằng 0 / provider missing [MED-TICKET-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Chef / size bằng 0 / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'Chef' (Bearer QA_CHEF) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'size bằng 0': {"fileName":"qa.webp","contentType":"image/webp","size":0,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Chef; auth: Bearer QA_CHEF. Request: {"fileName":"qa.webp","contentType":"image/webp","size":0,"kind":"image"}. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Chef gọi POST /api/media/upload-ticket với 'size bằng 0' (provider missing): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 91. MED-TICKET-0091 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / size vượt 100 MiB (104857601) / provider configured [MED-TICKET-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0091 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / size vượt 100 MiB (104857601) / provider configured [MED-TICKET-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Chef / size vượt 100 MiB (104857601) / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Chef' (Bearer QA_CHEF) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'size vượt 100 MiB (104857601)': {"fileName":"qa.mp4","contentType":"video/mp4","size":104857601,"kind":"video"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Chef; auth: Bearer QA_CHEF. Request: {"fileName":"qa.mp4","contentType":"video/mp4","size":104857601,"kind":"video"}. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Chef gọi POST /api/media/upload-ticket với 'size vượt 100 MiB (104857601)' (provider configured): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 92. MED-TICKET-0092 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / size vượt 100 MiB (104857601) / provider missing [MED-TICKET-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0092 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / size vượt 100 MiB (104857601) / provider missing [MED-TICKET-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Chef / size vượt 100 MiB (104857601) / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'Chef' (Bearer QA_CHEF) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'size vượt 100 MiB (104857601)': {"fileName":"qa.mp4","contentType":"video/mp4","size":104857601,"kind":"video"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Chef; auth: Bearer QA_CHEF. Request: {"fileName":"qa.mp4","contentType":"video/mp4","size":104857601,"kind":"video"}. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Chef gọi POST /api/media/upload-ticket với 'size vượt 100 MiB (104857601)' (provider missing): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 93. MED-TICKET-0093 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / tên file dài 256 ký tự / provider configured [MED-TICKET-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0093 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / tên file dài 256 ký tự / provider configured [MED-TICKET-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Chef / tên file dài 256 ký tự / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Chef' (Bearer QA_CHEF) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'tên file dài 256 ký tự': fileName=repeat("a",256), contentType="image/webp", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Chef; auth: Bearer QA_CHEF. Request: fileName=repeat("a",256), contentType="image/webp", size=1024, kind="image". Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Chef gọi POST /api/media/upload-ticket với 'tên file dài 256 ký tự' (provider configured): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 94. MED-TICKET-0094 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / tên file dài 256 ký tự / provider missing [MED-TICKET-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0094 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / tên file dài 256 ký tự / provider missing [MED-TICKET-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Chef / tên file dài 256 ký tự / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'Chef' (Bearer QA_CHEF) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'tên file dài 256 ký tự': fileName=repeat("a",256), contentType="image/webp", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Chef; auth: Bearer QA_CHEF. Request: fileName=repeat("a",256), contentType="image/webp", size=1024, kind="image". Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Chef gọi POST /api/media/upload-ticket với 'tên file dài 256 ký tự' (provider missing): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 95. MED-TICKET-0095 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / MIME không hỗ trợ (application/pdf) / provider configured [MED-TICKET-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0095 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / MIME không hỗ trợ (application/pdf) / provider configured [MED-TICKET-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Chef / MIME không hỗ trợ (application/pdf) / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Chef' (Bearer QA_CHEF) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME không hỗ trợ (application/pdf)': {"fileName":"qa.pdf","contentType":"application/pdf","size":1024,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Chef; auth: Bearer QA_CHEF. Request: {"fileName":"qa.pdf","contentType":"application/pdf","size":1024,"kind":"image"}. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Chef gọi POST /api/media/upload-ticket với 'MIME không hỗ trợ (application/pdf)' (provider configured): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 96. MED-TICKET-0096 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / MIME không hỗ trợ (application/pdf) / provider missing [MED-TICKET-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0096 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / MIME không hỗ trợ (application/pdf) / provider missing [MED-TICKET-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Chef / MIME không hỗ trợ (application/pdf) / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'Chef' (Bearer QA_CHEF) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME không hỗ trợ (application/pdf)': {"fileName":"qa.pdf","contentType":"application/pdf","size":1024,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Chef; auth: Bearer QA_CHEF. Request: {"fileName":"qa.pdf","contentType":"application/pdf","size":1024,"kind":"image"}. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Chef gọi POST /api/media/upload-ticket ('MIME không hỗ trợ (application/pdf)') khi Cloudinary chưa cấu hình (provider missing): MediaController kiểm tra !cloudinary.IsConfigured và trả ngay HTTP 503 Service Unavailable; 0 dòng UploadTickets được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 97. MED-TICKET-0097 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ') / provider configured [MED-TICKET-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0097 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ') / provider configured [MED-TICKET-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Chef / MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ') / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Chef' (Bearer QA_CHEF) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ')': {"fileName":"qa.webp","contentType":" IMAGE/WEBP ","size":1024,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Chef; auth: Bearer QA_CHEF. Request: {"fileName":"qa.webp","contentType":" IMAGE/WEBP ","size":1024,"kind":"image"}. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Chef gọi POST /api/media/upload-ticket hợp lệ ('MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ')', 'provider configured'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (ContentCreator hợp lệ nhận ticket ký sẵn hết hạn sau 15 phút, không lộ ApiSecret). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 98. MED-TICKET-0098 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ') / provider missing [MED-TICKET-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0098 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ') / provider missing [MED-TICKET-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Chef / MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ') / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'Chef' (Bearer QA_CHEF) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ')': {"fileName":"qa.webp","contentType":" IMAGE/WEBP ","size":1024,"kind":"image"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Chef; auth: Bearer QA_CHEF. Request: {"fileName":"qa.webp","contentType":" IMAGE/WEBP ","size":1024,"kind":"image"}. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Chef gọi POST /api/media/upload-ticket ('MIME có khoảng trắng & chữ hoa (' IMAGE/WEBP ')') khi Cloudinary chưa cấu hình (provider missing): MediaController kiểm tra !cloudinary.IsConfigured và trả ngay HTTP 503 Service Unavailable; 0 dòng UploadTickets được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 99. MED-TICKET-0099 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / request JSON sai cú pháp / provider configured [MED-TICKET-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0099 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / request JSON sai cú pháp / provider configured [MED-TICKET-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Chef / request JSON sai cú pháp / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary test configuration đầy đủ; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Chef' (Bearer QA_CHEF) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'request JSON sai cú pháp': raw body={"kind":. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Chef; auth: Bearer QA_CHEF. Request: raw body={"kind":. Fixture/precondition: Cloudinary test configuration đầy đủ; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Chef gọi POST /api/media/upload-ticket với 'request JSON sai cú pháp' (provider configured): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 100. MED-TICKET-0100 — Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / request JSON sai cú pháp / provider missing [MED-TICKET-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | MED-TICKET-0100 |
| 3 | **Tên kiểm thử** | Tạo upload ticket, quyền content creator và cấu hình Cloudinary [POST /api/media/upload-ticket] — Chef / request JSON sai cú pháp / provider missing [MED-TICKET-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo upload ticket, quyền content creator và cấu hình Cloudinary tại POST /api/media/upload-ticket với Chef / request JSON sai cú pháp / provider missing. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). 2) Thiết lập xác thực cho 'Chef' (Bearer QA_CHEF) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'request JSON sai cú pháp': raw body={"kind":. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider missing'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Chef; auth: Bearer QA_CHEF. Request: raw body={"kind":. Fixture/precondition: Thiếu cấu hình Cloudinary (!cloudinary.IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Chef gọi POST /api/media/upload-ticket với 'request JSON sai cú pháp' (provider missing): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider; CreateUploadTicketRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |
