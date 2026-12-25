# MED-COMPLETE — Hoàn tất upload

- **Service / Thư mục:** `07-media` — Media Upload
- **Mã nguồn đối chiếu:** `services/media/`
- **Tổng số test case:** **120** (`Critical`: 120 · `Major`: 0 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `MED-COMPLETE-0001` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / signature đúng và metadata khớp / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0001] | Critical | Untested |
| 2 | `MED-COMPLETE-0002` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / signature đúng và metadata khớp / ticket thuộc tài khoản khác [MED-COMPLETE-0002] | Critical | Untested |
| 3 | `MED-COMPLETE-0003` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / signature đúng và metadata khớp / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0003] | Critical | Untested |
| 4 | `MED-COMPLETE-0004` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / signature đúng và metadata khớp / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0004] | Critical | Untested |
| 5 | `MED-COMPLETE-0005` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / signature đúng và metadata khớp / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0005] | Critical | Untested |
| 6 | `MED-COMPLETE-0006` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / signature sai / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0006] | Critical | Untested |
| 7 | `MED-COMPLETE-0007` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / signature sai / ticket thuộc tài khoản khác [MED-COMPLETE-0007] | Critical | Untested |
| 8 | `MED-COMPLETE-0008` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / signature sai / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0008] | Critical | Untested |
| 9 | `MED-COMPLETE-0009` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / signature sai / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0009] | Critical | Untested |
| 10 | `MED-COMPLETE-0010` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / signature sai / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0010] | Critical | Untested |
| 11 | `MED-COMPLETE-0011` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / publicId không khớp ticket / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0011] | Critical | Untested |
| 12 | `MED-COMPLETE-0012` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / publicId không khớp ticket / ticket thuộc tài khoản khác [MED-COMPLETE-0012] | Critical | Untested |
| 13 | `MED-COMPLETE-0013` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / publicId không khớp ticket / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0013] | Critical | Untested |
| 14 | `MED-COMPLETE-0014` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / publicId không khớp ticket / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0014] | Critical | Untested |
| 15 | `MED-COMPLETE-0015` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / publicId không khớp ticket / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0015] | Critical | Untested |
| 16 | `MED-COMPLETE-0016` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / bytes vượt ExpectedBytes / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0016] | Critical | Untested |
| 17 | `MED-COMPLETE-0017` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / bytes vượt ExpectedBytes / ticket thuộc tài khoản khác [MED-COMPLETE-0017] | Critical | Untested |
| 18 | `MED-COMPLETE-0018` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / bytes vượt ExpectedBytes / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0018] | Critical | Untested |
| 19 | `MED-COMPLETE-0019` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / bytes vượt ExpectedBytes / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0019] | Critical | Untested |
| 20 | `MED-COMPLETE-0020` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / bytes vượt ExpectedBytes / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0020] | Critical | Untested |
| 21 | `MED-COMPLETE-0021` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / resourceType lệch loại ticket / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0021] | Critical | Untested |
| 22 | `MED-COMPLETE-0022` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / resourceType lệch loại ticket / ticket thuộc tài khoản khác [MED-COMPLETE-0022] | Critical | Untested |
| 23 | `MED-COMPLETE-0023` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / resourceType lệch loại ticket / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0023] | Critical | Untested |
| 24 | `MED-COMPLETE-0024` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / resourceType lệch loại ticket / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0024] | Critical | Untested |
| 25 | `MED-COMPLETE-0025` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / resourceType lệch loại ticket / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0025] | Critical | Untested |
| 26 | `MED-COMPLETE-0026` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / ticket GUID không tồn tại trên URL / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0026] | Critical | Untested |
| 27 | `MED-COMPLETE-0027` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / ticket GUID không tồn tại trên URL / ticket thuộc tài khoản khác [MED-COMPLETE-0027] | Critical | Untested |
| 28 | `MED-COMPLETE-0028` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / ticket GUID không tồn tại trên URL / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0028] | Critical | Untested |
| 29 | `MED-COMPLETE-0029` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / ticket GUID không tồn tại trên URL / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0029] | Critical | Untested |
| 30 | `MED-COMPLETE-0030` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / ticket GUID không tồn tại trên URL / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0030] | Critical | Untested |
| 31 | `MED-COMPLETE-0031` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / signature đúng và metadata khớp / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0031] | Critical | Untested |
| 32 | `MED-COMPLETE-0032` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / signature đúng và metadata khớp / ticket thuộc tài khoản khác [MED-COMPLETE-0032] | Critical | Untested |
| 33 | `MED-COMPLETE-0033` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / signature đúng và metadata khớp / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0033] | Critical | Untested |
| 34 | `MED-COMPLETE-0034` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / signature đúng và metadata khớp / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0034] | Critical | Untested |
| 35 | `MED-COMPLETE-0035` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / signature đúng và metadata khớp / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0035] | Critical | Untested |
| 36 | `MED-COMPLETE-0036` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / signature sai / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0036] | Critical | Untested |
| 37 | `MED-COMPLETE-0037` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / signature sai / ticket thuộc tài khoản khác [MED-COMPLETE-0037] | Critical | Untested |
| 38 | `MED-COMPLETE-0038` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / signature sai / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0038] | Critical | Untested |
| 39 | `MED-COMPLETE-0039` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / signature sai / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0039] | Critical | Untested |
| 40 | `MED-COMPLETE-0040` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / signature sai / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0040] | Critical | Untested |
| 41 | `MED-COMPLETE-0041` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / publicId không khớp ticket / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0041] | Critical | Untested |
| 42 | `MED-COMPLETE-0042` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / publicId không khớp ticket / ticket thuộc tài khoản khác [MED-COMPLETE-0042] | Critical | Untested |
| 43 | `MED-COMPLETE-0043` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / publicId không khớp ticket / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0043] | Critical | Untested |
| 44 | `MED-COMPLETE-0044` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / publicId không khớp ticket / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0044] | Critical | Untested |
| 45 | `MED-COMPLETE-0045` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / publicId không khớp ticket / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0045] | Critical | Untested |
| 46 | `MED-COMPLETE-0046` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / bytes vượt ExpectedBytes / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0046] | Critical | Untested |
| 47 | `MED-COMPLETE-0047` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / bytes vượt ExpectedBytes / ticket thuộc tài khoản khác [MED-COMPLETE-0047] | Critical | Untested |
| 48 | `MED-COMPLETE-0048` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / bytes vượt ExpectedBytes / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0048] | Critical | Untested |
| 49 | `MED-COMPLETE-0049` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / bytes vượt ExpectedBytes / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0049] | Critical | Untested |
| 50 | `MED-COMPLETE-0050` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / bytes vượt ExpectedBytes / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0050] | Critical | Untested |
| 51 | `MED-COMPLETE-0051` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / resourceType lệch loại ticket / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0051] | Critical | Untested |
| 52 | `MED-COMPLETE-0052` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / resourceType lệch loại ticket / ticket thuộc tài khoản khác [MED-COMPLETE-0052] | Critical | Untested |
| 53 | `MED-COMPLETE-0053` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / resourceType lệch loại ticket / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0053] | Critical | Untested |
| 54 | `MED-COMPLETE-0054` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / resourceType lệch loại ticket / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0054] | Critical | Untested |
| 55 | `MED-COMPLETE-0055` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / resourceType lệch loại ticket / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0055] | Critical | Untested |
| 56 | `MED-COMPLETE-0056` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / ticket GUID không tồn tại trên URL / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0056] | Critical | Untested |
| 57 | `MED-COMPLETE-0057` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / ticket GUID không tồn tại trên URL / ticket thuộc tài khoản khác [MED-COMPLETE-0057] | Critical | Untested |
| 58 | `MED-COMPLETE-0058` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / ticket GUID không tồn tại trên URL / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0058] | Critical | Untested |
| 59 | `MED-COMPLETE-0059` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / ticket GUID không tồn tại trên URL / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0059] | Critical | Untested |
| 60 | `MED-COMPLETE-0060` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / ticket GUID không tồn tại trên URL / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0060] | Critical | Untested |
| 61 | `MED-COMPLETE-0061` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / signature đúng và metadata khớp / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0061] | Critical | Untested |
| 62 | `MED-COMPLETE-0062` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / signature đúng và metadata khớp / ticket thuộc tài khoản khác [MED-COMPLETE-0062] | Critical | Untested |
| 63 | `MED-COMPLETE-0063` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / signature đúng và metadata khớp / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0063] | Critical | Untested |
| 64 | `MED-COMPLETE-0064` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / signature đúng và metadata khớp / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0064] | Critical | Untested |
| 65 | `MED-COMPLETE-0065` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / signature đúng và metadata khớp / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0065] | Critical | Untested |
| 66 | `MED-COMPLETE-0066` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / signature sai / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0066] | Critical | Untested |
| 67 | `MED-COMPLETE-0067` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / signature sai / ticket thuộc tài khoản khác [MED-COMPLETE-0067] | Critical | Untested |
| 68 | `MED-COMPLETE-0068` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / signature sai / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0068] | Critical | Untested |
| 69 | `MED-COMPLETE-0069` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / signature sai / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0069] | Critical | Untested |
| 70 | `MED-COMPLETE-0070` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / signature sai / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0070] | Critical | Untested |
| 71 | `MED-COMPLETE-0071` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / publicId không khớp ticket / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0071] | Critical | Untested |
| 72 | `MED-COMPLETE-0072` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / publicId không khớp ticket / ticket thuộc tài khoản khác [MED-COMPLETE-0072] | Critical | Untested |
| 73 | `MED-COMPLETE-0073` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / publicId không khớp ticket / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0073] | Critical | Untested |
| 74 | `MED-COMPLETE-0074` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / publicId không khớp ticket / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0074] | Critical | Untested |
| 75 | `MED-COMPLETE-0075` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / publicId không khớp ticket / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0075] | Critical | Untested |
| 76 | `MED-COMPLETE-0076` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / bytes vượt ExpectedBytes / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0076] | Critical | Untested |
| 77 | `MED-COMPLETE-0077` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / bytes vượt ExpectedBytes / ticket thuộc tài khoản khác [MED-COMPLETE-0077] | Critical | Untested |
| 78 | `MED-COMPLETE-0078` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / bytes vượt ExpectedBytes / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0078] | Critical | Untested |
| 79 | `MED-COMPLETE-0079` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / bytes vượt ExpectedBytes / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0079] | Critical | Untested |
| 80 | `MED-COMPLETE-0080` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / bytes vượt ExpectedBytes / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0080] | Critical | Untested |
| 81 | `MED-COMPLETE-0081` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / resourceType lệch loại ticket / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0081] | Critical | Untested |
| 82 | `MED-COMPLETE-0082` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / resourceType lệch loại ticket / ticket thuộc tài khoản khác [MED-COMPLETE-0082] | Critical | Untested |
| 83 | `MED-COMPLETE-0083` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / resourceType lệch loại ticket / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0083] | Critical | Untested |
| 84 | `MED-COMPLETE-0084` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / resourceType lệch loại ticket / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0084] | Critical | Untested |
| 85 | `MED-COMPLETE-0085` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / resourceType lệch loại ticket / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0085] | Critical | Untested |
| 86 | `MED-COMPLETE-0086` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / ticket GUID không tồn tại trên URL / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0086] | Critical | Untested |
| 87 | `MED-COMPLETE-0087` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / ticket GUID không tồn tại trên URL / ticket thuộc tài khoản khác [MED-COMPLETE-0087] | Critical | Untested |
| 88 | `MED-COMPLETE-0088` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / ticket GUID không tồn tại trên URL / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0088] | Critical | Untested |
| 89 | `MED-COMPLETE-0089` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / ticket GUID không tồn tại trên URL / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0089] | Critical | Untested |
| 90 | `MED-COMPLETE-0090` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / ticket GUID không tồn tại trên URL / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0090] | Critical | Untested |
| 91 | `MED-COMPLETE-0091` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / signature đúng và metadata khớp / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0091] | Critical | Untested |
| 92 | `MED-COMPLETE-0092` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / signature đúng và metadata khớp / ticket thuộc tài khoản khác [MED-COMPLETE-0092] | Critical | Untested |
| 93 | `MED-COMPLETE-0093` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / signature đúng và metadata khớp / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0093] | Critical | Untested |
| 94 | `MED-COMPLETE-0094` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / signature đúng và metadata khớp / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0094] | Critical | Untested |
| 95 | `MED-COMPLETE-0095` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / signature đúng và metadata khớp / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0095] | Critical | Untested |
| 96 | `MED-COMPLETE-0096` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / signature sai / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0096] | Critical | Untested |
| 97 | `MED-COMPLETE-0097` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / signature sai / ticket thuộc tài khoản khác [MED-COMPLETE-0097] | Critical | Untested |
| 98 | `MED-COMPLETE-0098` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / signature sai / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0098] | Critical | Untested |
| 99 | `MED-COMPLETE-0099` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / signature sai / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0099] | Critical | Untested |
| 100 | `MED-COMPLETE-0100` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / signature sai / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0100] | Critical | Untested |
| 101 | `MED-COMPLETE-0101` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / publicId không khớp ticket / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0101] | Critical | Untested |
| 102 | `MED-COMPLETE-0102` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / publicId không khớp ticket / ticket thuộc tài khoản khác [MED-COMPLETE-0102] | Critical | Untested |
| 103 | `MED-COMPLETE-0103` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / publicId không khớp ticket / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0103] | Critical | Untested |
| 104 | `MED-COMPLETE-0104` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / publicId không khớp ticket / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0104] | Critical | Untested |
| 105 | `MED-COMPLETE-0105` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / publicId không khớp ticket / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0105] | Critical | Untested |
| 106 | `MED-COMPLETE-0106` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / bytes vượt ExpectedBytes / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0106] | Critical | Untested |
| 107 | `MED-COMPLETE-0107` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / bytes vượt ExpectedBytes / ticket thuộc tài khoản khác [MED-COMPLETE-0107] | Critical | Untested |
| 108 | `MED-COMPLETE-0108` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / bytes vượt ExpectedBytes / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0108] | Critical | Untested |
| 109 | `MED-COMPLETE-0109` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / bytes vượt ExpectedBytes / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0109] | Critical | Untested |
| 110 | `MED-COMPLETE-0110` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / bytes vượt ExpectedBytes / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0110] | Critical | Untested |
| 111 | `MED-COMPLETE-0111` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / resourceType lệch loại ticket / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0111] | Critical | Untested |
| 112 | `MED-COMPLETE-0112` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / resourceType lệch loại ticket / ticket thuộc tài khoản khác [MED-COMPLETE-0112] | Critical | Untested |
| 113 | `MED-COMPLETE-0113` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / resourceType lệch loại ticket / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0113] | Critical | Untested |
| 114 | `MED-COMPLETE-0114` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / resourceType lệch loại ticket / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0114] | Critical | Untested |
| 115 | `MED-COMPLETE-0115` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / resourceType lệch loại ticket / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0115] | Critical | Untested |
| 116 | `MED-COMPLETE-0116` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / ticket GUID không tồn tại trên URL / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0116] | Critical | Untested |
| 117 | `MED-COMPLETE-0117` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / ticket GUID không tồn tại trên URL / ticket thuộc tài khoản khác [MED-COMPLETE-0117] | Critical | Untested |
| 118 | `MED-COMPLETE-0118` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / ticket GUID không tồn tại trên URL / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0118] | Critical | Untested |
| 119 | `MED-COMPLETE-0119` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / ticket GUID không tồn tại trên URL / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0119] | Critical | Untested |
| 120 | `MED-COMPLETE-0120` | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / ticket GUID không tồn tại trên URL / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0120] | Critical | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. MED-COMPLETE-0001 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / signature đúng và metadata khớp / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0001 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / signature đúng và metadata khớp / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member còn hạn / signature đúng và metadata khớp / ticket mới thuộc chủ sở hữu gốc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'signature đúng và metadata khớp': {"publicId":"qa/501","signature":"<valid-hmac>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket mới thuộc chủ sở hữu gốc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"publicId":"qa/501","signature":"<valid-hmac>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member còn hạn (đúng chủ sở hữu) gọi POST complete với chữ ký HMAC & metadata khớp trên ticket còn hạn: trả HTTP 200 OK ('Upload completed.'), lưu SecureUrl HTTPS, CompletedAtUtc và ghi đúng 1 sự kiện media.uploaded vào MediaOutboxMessages. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 2. MED-COMPLETE-0002 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / signature đúng và metadata khớp / ticket thuộc tài khoản khác [MED-COMPLETE-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0002 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / signature đúng và metadata khớp / ticket thuộc tài khoản khác [MED-COMPLETE-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member còn hạn / signature đúng và metadata khớp / ticket thuộc tài khoản khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'signature đúng và metadata khớp': {"publicId":"qa/501","signature":"<valid-hmac>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket thuộc tài khoản khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"publicId":"qa/501","signature":"<valid-hmac>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST complete ('signature đúng và metadata khớp', 'ticket thuộc tài khoản khác'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 3. MED-COMPLETE-0003 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / signature đúng và metadata khớp / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0003 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / signature đúng và metadata khớp / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member còn hạn / signature đúng và metadata khớp / ticket đã hết hạn (>15 phút). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'signature đúng và metadata khớp': {"publicId":"qa/501","signature":"<valid-hmac>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã hết hạn (>15 phút)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"publicId":"qa/501","signature":"<valid-hmac>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST complete trên ticket chưa hoàn tất nhưng đã quá 15 phút ('signature đúng và metadata khớp'): MediaController kiểm tra ticket.ExpiresAtUtc < UtcNow trước VerifyUpload -> trả HTTP 410 Gone ('Upload ticket has expired.'); không tạo Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 4. MED-COMPLETE-0004 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / signature đúng và metadata khớp / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0004 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / signature đúng và metadata khớp / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member còn hạn / signature đúng và metadata khớp / ticket đã complete trước đó (replay chuẩn). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'signature đúng và metadata khớp': {"publicId":"qa/501","signature":"<valid-hmac>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete trước đó (replay chuẩn)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"publicId":"qa/501","signature":"<valid-hmac>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi replay POST complete trên ticket đã hoàn tất với chữ ký & metadata khớp ('ticket đã complete trước đó (replay chuẩn)'): MediaController trả HTTP 200 OK lũy đẳng ('Upload already completed.') với cùng SecureUrl, KHÔNG ghi thêm MediaUploaded outbox thứ 2. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 5. MED-COMPLETE-0005 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / signature đúng và metadata khớp / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0005 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / signature đúng và metadata khớp / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member còn hạn / signature đúng và metadata khớp / ticket đã complete nhưng phát lại dữ liệu lệch. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'signature đúng và metadata khớp': {"publicId":"qa/501","signature":"<valid-hmac>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete nhưng phát lại dữ liệu lệch'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"publicId":"qa/501","signature":"<valid-hmac>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi replay POST complete trên ticket đã hoàn tất với chữ ký & metadata khớp ('ticket đã complete nhưng phát lại dữ liệu lệch'): MediaController trả HTTP 200 OK lũy đẳng ('Upload already completed.') với cùng SecureUrl, KHÔNG ghi thêm MediaUploaded outbox thứ 2. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 6. MED-COMPLETE-0006 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / signature sai / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0006 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / signature sai / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member còn hạn / signature sai / ticket mới thuộc chủ sở hữu gốc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'signature sai': {"publicId":"qa/501","signature":"invalid_sig","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket mới thuộc chủ sở hữu gốc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"publicId":"qa/501","signature":"invalid_sig","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST complete trên ticket còn hạn của mình nhưng 'signature sai': cloudinary.VerifyUpload trả false -> trả HTTP 400 Bad Request ('Upload response could not be verified.'); ticket giữ trạng thái chưa complete và 0 Outbox được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 7. MED-COMPLETE-0007 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / signature sai / ticket thuộc tài khoản khác [MED-COMPLETE-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0007 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / signature sai / ticket thuộc tài khoản khác [MED-COMPLETE-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member còn hạn / signature sai / ticket thuộc tài khoản khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'signature sai': {"publicId":"qa/501","signature":"invalid_sig","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket thuộc tài khoản khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"publicId":"qa/501","signature":"invalid_sig","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST complete ('signature sai', 'ticket thuộc tài khoản khác'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 8. MED-COMPLETE-0008 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / signature sai / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0008 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / signature sai / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member còn hạn / signature sai / ticket đã hết hạn (>15 phút). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'signature sai': {"publicId":"qa/501","signature":"invalid_sig","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã hết hạn (>15 phút)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"publicId":"qa/501","signature":"invalid_sig","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST complete trên ticket chưa hoàn tất nhưng đã quá 15 phút ('signature sai'): MediaController kiểm tra ticket.ExpiresAtUtc < UtcNow trước VerifyUpload -> trả HTTP 410 Gone ('Upload ticket has expired.'); không tạo Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 9. MED-COMPLETE-0009 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / signature sai / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0009 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / signature sai / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member còn hạn / signature sai / ticket đã complete trước đó (replay chuẩn). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'signature sai': {"publicId":"qa/501","signature":"invalid_sig","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete trước đó (replay chuẩn)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"publicId":"qa/501","signature":"invalid_sig","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST complete trên ticket đã hoàn tất nhưng 'signature sai' không khớp ('ticket đã complete trước đó (replay chuẩn)'): VerifyUpload trả false -> trả HTTP 400 Bad Request ('Upload response could not be verified.'); bản ghi hoàn tất cũ giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 10. MED-COMPLETE-0010 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / signature sai / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0010 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / signature sai / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member còn hạn / signature sai / ticket đã complete nhưng phát lại dữ liệu lệch. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'signature sai': {"publicId":"qa/501","signature":"invalid_sig","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete nhưng phát lại dữ liệu lệch'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"publicId":"qa/501","signature":"invalid_sig","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST complete trên ticket đã hoàn tất nhưng 'signature sai' không khớp ('ticket đã complete nhưng phát lại dữ liệu lệch'): VerifyUpload trả false -> trả HTTP 400 Bad Request ('Upload response could not be verified.'); bản ghi hoàn tất cũ giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 11. MED-COMPLETE-0011 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / publicId không khớp ticket / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0011 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / publicId không khớp ticket / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member còn hạn / publicId không khớp ticket / ticket mới thuộc chủ sở hữu gốc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'publicId không khớp ticket': {"publicId":"other/asset","signature":"<sig>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket mới thuộc chủ sở hữu gốc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"publicId":"other/asset","signature":"<sig>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST complete trên ticket còn hạn của mình nhưng 'publicId không khớp ticket': cloudinary.VerifyUpload trả false -> trả HTTP 400 Bad Request ('Upload response could not be verified.'); ticket giữ trạng thái chưa complete và 0 Outbox được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 12. MED-COMPLETE-0012 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / publicId không khớp ticket / ticket thuộc tài khoản khác [MED-COMPLETE-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0012 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / publicId không khớp ticket / ticket thuộc tài khoản khác [MED-COMPLETE-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member còn hạn / publicId không khớp ticket / ticket thuộc tài khoản khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'publicId không khớp ticket': {"publicId":"other/asset","signature":"<sig>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket thuộc tài khoản khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"publicId":"other/asset","signature":"<sig>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST complete ('publicId không khớp ticket', 'ticket thuộc tài khoản khác'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 13. MED-COMPLETE-0013 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / publicId không khớp ticket / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0013 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / publicId không khớp ticket / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member còn hạn / publicId không khớp ticket / ticket đã hết hạn (>15 phút). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'publicId không khớp ticket': {"publicId":"other/asset","signature":"<sig>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã hết hạn (>15 phút)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"publicId":"other/asset","signature":"<sig>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST complete trên ticket chưa hoàn tất nhưng đã quá 15 phút ('publicId không khớp ticket'): MediaController kiểm tra ticket.ExpiresAtUtc < UtcNow trước VerifyUpload -> trả HTTP 410 Gone ('Upload ticket has expired.'); không tạo Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 14. MED-COMPLETE-0014 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / publicId không khớp ticket / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0014 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / publicId không khớp ticket / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member còn hạn / publicId không khớp ticket / ticket đã complete trước đó (replay chuẩn). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'publicId không khớp ticket': {"publicId":"other/asset","signature":"<sig>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete trước đó (replay chuẩn)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"publicId":"other/asset","signature":"<sig>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST complete trên ticket đã hoàn tất nhưng 'publicId không khớp ticket' không khớp ('ticket đã complete trước đó (replay chuẩn)'): VerifyUpload trả false -> trả HTTP 400 Bad Request ('Upload response could not be verified.'); bản ghi hoàn tất cũ giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 15. MED-COMPLETE-0015 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / publicId không khớp ticket / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0015 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / publicId không khớp ticket / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member còn hạn / publicId không khớp ticket / ticket đã complete nhưng phát lại dữ liệu lệch. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'publicId không khớp ticket': {"publicId":"other/asset","signature":"<sig>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete nhưng phát lại dữ liệu lệch'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"publicId":"other/asset","signature":"<sig>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST complete trên ticket đã hoàn tất nhưng 'publicId không khớp ticket' không khớp ('ticket đã complete nhưng phát lại dữ liệu lệch'): VerifyUpload trả false -> trả HTTP 400 Bad Request ('Upload response could not be verified.'); bản ghi hoàn tất cũ giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 16. MED-COMPLETE-0016 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / bytes vượt ExpectedBytes / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0016 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / bytes vượt ExpectedBytes / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member còn hạn / bytes vượt ExpectedBytes / ticket mới thuộc chủ sở hữu gốc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'bytes vượt ExpectedBytes': {"publicId":"qa/501","signature":"<sig>","resourceType":"image","bytes":2048,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket mới thuộc chủ sở hữu gốc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"publicId":"qa/501","signature":"<sig>","resourceType":"image","bytes":2048,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST complete trên ticket còn hạn của mình nhưng 'bytes vượt ExpectedBytes': cloudinary.VerifyUpload trả false -> trả HTTP 400 Bad Request ('Upload response could not be verified.'); ticket giữ trạng thái chưa complete và 0 Outbox được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 17. MED-COMPLETE-0017 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / bytes vượt ExpectedBytes / ticket thuộc tài khoản khác [MED-COMPLETE-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0017 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / bytes vượt ExpectedBytes / ticket thuộc tài khoản khác [MED-COMPLETE-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member còn hạn / bytes vượt ExpectedBytes / ticket thuộc tài khoản khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'bytes vượt ExpectedBytes': {"publicId":"qa/501","signature":"<sig>","resourceType":"image","bytes":2048,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket thuộc tài khoản khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"publicId":"qa/501","signature":"<sig>","resourceType":"image","bytes":2048,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST complete ('bytes vượt ExpectedBytes', 'ticket thuộc tài khoản khác'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 18. MED-COMPLETE-0018 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / bytes vượt ExpectedBytes / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0018 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / bytes vượt ExpectedBytes / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member còn hạn / bytes vượt ExpectedBytes / ticket đã hết hạn (>15 phút). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'bytes vượt ExpectedBytes': {"publicId":"qa/501","signature":"<sig>","resourceType":"image","bytes":2048,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã hết hạn (>15 phút)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"publicId":"qa/501","signature":"<sig>","resourceType":"image","bytes":2048,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST complete trên ticket chưa hoàn tất nhưng đã quá 15 phút ('bytes vượt ExpectedBytes'): MediaController kiểm tra ticket.ExpiresAtUtc < UtcNow trước VerifyUpload -> trả HTTP 410 Gone ('Upload ticket has expired.'); không tạo Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 19. MED-COMPLETE-0019 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / bytes vượt ExpectedBytes / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0019 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / bytes vượt ExpectedBytes / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member còn hạn / bytes vượt ExpectedBytes / ticket đã complete trước đó (replay chuẩn). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'bytes vượt ExpectedBytes': {"publicId":"qa/501","signature":"<sig>","resourceType":"image","bytes":2048,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete trước đó (replay chuẩn)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"publicId":"qa/501","signature":"<sig>","resourceType":"image","bytes":2048,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST complete trên ticket đã hoàn tất nhưng 'bytes vượt ExpectedBytes' không khớp ('ticket đã complete trước đó (replay chuẩn)'): VerifyUpload trả false -> trả HTTP 400 Bad Request ('Upload response could not be verified.'); bản ghi hoàn tất cũ giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 20. MED-COMPLETE-0020 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / bytes vượt ExpectedBytes / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0020 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / bytes vượt ExpectedBytes / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member còn hạn / bytes vượt ExpectedBytes / ticket đã complete nhưng phát lại dữ liệu lệch. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'bytes vượt ExpectedBytes': {"publicId":"qa/501","signature":"<sig>","resourceType":"image","bytes":2048,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete nhưng phát lại dữ liệu lệch'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"publicId":"qa/501","signature":"<sig>","resourceType":"image","bytes":2048,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST complete trên ticket đã hoàn tất nhưng 'bytes vượt ExpectedBytes' không khớp ('ticket đã complete nhưng phát lại dữ liệu lệch'): VerifyUpload trả false -> trả HTTP 400 Bad Request ('Upload response could not be verified.'); bản ghi hoàn tất cũ giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 21. MED-COMPLETE-0021 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / resourceType lệch loại ticket / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0021 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / resourceType lệch loại ticket / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member còn hạn / resourceType lệch loại ticket / ticket mới thuộc chủ sở hữu gốc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'resourceType lệch loại ticket': {"publicId":"qa/501","signature":"<sig>","resourceType":"video","bytes":1024,"format":"mp4","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket mới thuộc chủ sở hữu gốc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"publicId":"qa/501","signature":"<sig>","resourceType":"video","bytes":1024,"format":"mp4","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST complete trên ticket còn hạn của mình nhưng 'resourceType lệch loại ticket': cloudinary.VerifyUpload trả false -> trả HTTP 400 Bad Request ('Upload response could not be verified.'); ticket giữ trạng thái chưa complete và 0 Outbox được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 22. MED-COMPLETE-0022 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / resourceType lệch loại ticket / ticket thuộc tài khoản khác [MED-COMPLETE-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0022 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / resourceType lệch loại ticket / ticket thuộc tài khoản khác [MED-COMPLETE-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member còn hạn / resourceType lệch loại ticket / ticket thuộc tài khoản khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'resourceType lệch loại ticket': {"publicId":"qa/501","signature":"<sig>","resourceType":"video","bytes":1024,"format":"mp4","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket thuộc tài khoản khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"publicId":"qa/501","signature":"<sig>","resourceType":"video","bytes":1024,"format":"mp4","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST complete ('resourceType lệch loại ticket', 'ticket thuộc tài khoản khác'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 23. MED-COMPLETE-0023 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / resourceType lệch loại ticket / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0023 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / resourceType lệch loại ticket / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member còn hạn / resourceType lệch loại ticket / ticket đã hết hạn (>15 phút). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'resourceType lệch loại ticket': {"publicId":"qa/501","signature":"<sig>","resourceType":"video","bytes":1024,"format":"mp4","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã hết hạn (>15 phút)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"publicId":"qa/501","signature":"<sig>","resourceType":"video","bytes":1024,"format":"mp4","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST complete trên ticket chưa hoàn tất nhưng đã quá 15 phút ('resourceType lệch loại ticket'): MediaController kiểm tra ticket.ExpiresAtUtc < UtcNow trước VerifyUpload -> trả HTTP 410 Gone ('Upload ticket has expired.'); không tạo Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 24. MED-COMPLETE-0024 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / resourceType lệch loại ticket / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0024 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / resourceType lệch loại ticket / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member còn hạn / resourceType lệch loại ticket / ticket đã complete trước đó (replay chuẩn). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'resourceType lệch loại ticket': {"publicId":"qa/501","signature":"<sig>","resourceType":"video","bytes":1024,"format":"mp4","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete trước đó (replay chuẩn)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"publicId":"qa/501","signature":"<sig>","resourceType":"video","bytes":1024,"format":"mp4","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST complete trên ticket đã hoàn tất nhưng 'resourceType lệch loại ticket' không khớp ('ticket đã complete trước đó (replay chuẩn)'): VerifyUpload trả false -> trả HTTP 400 Bad Request ('Upload response could not be verified.'); bản ghi hoàn tất cũ giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 25. MED-COMPLETE-0025 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / resourceType lệch loại ticket / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0025 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / resourceType lệch loại ticket / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member còn hạn / resourceType lệch loại ticket / ticket đã complete nhưng phát lại dữ liệu lệch. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'resourceType lệch loại ticket': {"publicId":"qa/501","signature":"<sig>","resourceType":"video","bytes":1024,"format":"mp4","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete nhưng phát lại dữ liệu lệch'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"publicId":"qa/501","signature":"<sig>","resourceType":"video","bytes":1024,"format":"mp4","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST complete trên ticket đã hoàn tất nhưng 'resourceType lệch loại ticket' không khớp ('ticket đã complete nhưng phát lại dữ liệu lệch'): VerifyUpload trả false -> trả HTTP 400 Bad Request ('Upload response could not be verified.'); bản ghi hoàn tất cũ giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 26. MED-COMPLETE-0026 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / ticket GUID không tồn tại trên URL / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0026 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / ticket GUID không tồn tại trên URL / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member còn hạn / ticket GUID không tồn tại trên URL / ticket mới thuộc chủ sở hữu gốc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'ticket GUID không tồn tại trên URL': gọi POST /api/media/upload-ticket/bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb/complete. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket mới thuộc chủ sở hữu gốc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: gọi POST /api/media/upload-ticket/bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb/complete. Fixture/precondition: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST complete ('ticket GUID không tồn tại trên URL', 'ticket mới thuộc chủ sở hữu gốc'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 27. MED-COMPLETE-0027 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / ticket GUID không tồn tại trên URL / ticket thuộc tài khoản khác [MED-COMPLETE-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0027 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / ticket GUID không tồn tại trên URL / ticket thuộc tài khoản khác [MED-COMPLETE-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member còn hạn / ticket GUID không tồn tại trên URL / ticket thuộc tài khoản khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'ticket GUID không tồn tại trên URL': gọi POST /api/media/upload-ticket/bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb/complete. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket thuộc tài khoản khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: gọi POST /api/media/upload-ticket/bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb/complete. Fixture/precondition: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST complete ('ticket GUID không tồn tại trên URL', 'ticket thuộc tài khoản khác'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 28. MED-COMPLETE-0028 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / ticket GUID không tồn tại trên URL / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0028 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / ticket GUID không tồn tại trên URL / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member còn hạn / ticket GUID không tồn tại trên URL / ticket đã hết hạn (>15 phút). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'ticket GUID không tồn tại trên URL': gọi POST /api/media/upload-ticket/bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb/complete. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã hết hạn (>15 phút)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: gọi POST /api/media/upload-ticket/bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb/complete. Fixture/precondition: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST complete ('ticket GUID không tồn tại trên URL', 'ticket đã hết hạn (>15 phút)'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 29. MED-COMPLETE-0029 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / ticket GUID không tồn tại trên URL / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0029 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / ticket GUID không tồn tại trên URL / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member còn hạn / ticket GUID không tồn tại trên URL / ticket đã complete trước đó (replay chuẩn). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'ticket GUID không tồn tại trên URL': gọi POST /api/media/upload-ticket/bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb/complete. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete trước đó (replay chuẩn)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: gọi POST /api/media/upload-ticket/bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb/complete. Fixture/precondition: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST complete ('ticket GUID không tồn tại trên URL', 'ticket đã complete trước đó (replay chuẩn)'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 30. MED-COMPLETE-0030 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / ticket GUID không tồn tại trên URL / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0030 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member còn hạn / ticket GUID không tồn tại trên URL / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member còn hạn / ticket GUID không tồn tại trên URL / ticket đã complete nhưng phát lại dữ liệu lệch. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'ticket GUID không tồn tại trên URL': gọi POST /api/media/upload-ticket/bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb/complete. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete nhưng phát lại dữ liệu lệch'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: gọi POST /api/media/upload-ticket/bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb/complete. Fixture/precondition: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST complete ('ticket GUID không tồn tại trên URL', 'ticket đã complete nhưng phát lại dữ liệu lệch'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 31. MED-COMPLETE-0031 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / signature đúng và metadata khớp / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0031 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / signature đúng và metadata khớp / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member khác chủ ticket / signature đúng và metadata khớp / ticket mới thuộc chủ sở hữu gốc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). 2) Thiết lập xác thực cho 'Member khác chủ ticket' (Bearer QA_MEMBER_OTHER) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'signature đúng và metadata khớp': {"publicId":"qa/501","signature":"<valid-hmac>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket mới thuộc chủ sở hữu gốc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member khác chủ ticket; auth: Bearer QA_MEMBER_OTHER. Request: {"publicId":"qa/501","signature":"<valid-hmac>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member khác chủ ticket gọi POST complete ('signature đúng và metadata khớp', 'ticket mới thuộc chủ sở hữu gốc'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 32. MED-COMPLETE-0032 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / signature đúng và metadata khớp / ticket thuộc tài khoản khác [MED-COMPLETE-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0032 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / signature đúng và metadata khớp / ticket thuộc tài khoản khác [MED-COMPLETE-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member khác chủ ticket / signature đúng và metadata khớp / ticket thuộc tài khoản khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. 2) Thiết lập xác thực cho 'Member khác chủ ticket' (Bearer QA_MEMBER_OTHER) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'signature đúng và metadata khớp': {"publicId":"qa/501","signature":"<valid-hmac>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket thuộc tài khoản khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member khác chủ ticket; auth: Bearer QA_MEMBER_OTHER. Request: {"publicId":"qa/501","signature":"<valid-hmac>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member khác chủ ticket gọi POST complete ('signature đúng và metadata khớp', 'ticket thuộc tài khoản khác'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 33. MED-COMPLETE-0033 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / signature đúng và metadata khớp / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0033 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / signature đúng và metadata khớp / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member khác chủ ticket / signature đúng và metadata khớp / ticket đã hết hạn (>15 phút). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. 2) Thiết lập xác thực cho 'Member khác chủ ticket' (Bearer QA_MEMBER_OTHER) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'signature đúng và metadata khớp': {"publicId":"qa/501","signature":"<valid-hmac>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã hết hạn (>15 phút)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member khác chủ ticket; auth: Bearer QA_MEMBER_OTHER. Request: {"publicId":"qa/501","signature":"<valid-hmac>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member khác chủ ticket gọi POST complete ('signature đúng và metadata khớp', 'ticket đã hết hạn (>15 phút)'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 34. MED-COMPLETE-0034 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / signature đúng và metadata khớp / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0034 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / signature đúng và metadata khớp / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member khác chủ ticket / signature đúng và metadata khớp / ticket đã complete trước đó (replay chuẩn). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. 2) Thiết lập xác thực cho 'Member khác chủ ticket' (Bearer QA_MEMBER_OTHER) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'signature đúng và metadata khớp': {"publicId":"qa/501","signature":"<valid-hmac>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete trước đó (replay chuẩn)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member khác chủ ticket; auth: Bearer QA_MEMBER_OTHER. Request: {"publicId":"qa/501","signature":"<valid-hmac>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member khác chủ ticket gọi POST complete ('signature đúng và metadata khớp', 'ticket đã complete trước đó (replay chuẩn)'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 35. MED-COMPLETE-0035 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / signature đúng và metadata khớp / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0035 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / signature đúng và metadata khớp / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member khác chủ ticket / signature đúng và metadata khớp / ticket đã complete nhưng phát lại dữ liệu lệch. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. 2) Thiết lập xác thực cho 'Member khác chủ ticket' (Bearer QA_MEMBER_OTHER) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'signature đúng và metadata khớp': {"publicId":"qa/501","signature":"<valid-hmac>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete nhưng phát lại dữ liệu lệch'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member khác chủ ticket; auth: Bearer QA_MEMBER_OTHER. Request: {"publicId":"qa/501","signature":"<valid-hmac>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member khác chủ ticket gọi POST complete ('signature đúng và metadata khớp', 'ticket đã complete nhưng phát lại dữ liệu lệch'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 36. MED-COMPLETE-0036 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / signature sai / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0036 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / signature sai / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member khác chủ ticket / signature sai / ticket mới thuộc chủ sở hữu gốc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). 2) Thiết lập xác thực cho 'Member khác chủ ticket' (Bearer QA_MEMBER_OTHER) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'signature sai': {"publicId":"qa/501","signature":"invalid_sig","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket mới thuộc chủ sở hữu gốc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member khác chủ ticket; auth: Bearer QA_MEMBER_OTHER. Request: {"publicId":"qa/501","signature":"invalid_sig","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member khác chủ ticket gọi POST complete ('signature sai', 'ticket mới thuộc chủ sở hữu gốc'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 37. MED-COMPLETE-0037 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / signature sai / ticket thuộc tài khoản khác [MED-COMPLETE-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0037 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / signature sai / ticket thuộc tài khoản khác [MED-COMPLETE-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member khác chủ ticket / signature sai / ticket thuộc tài khoản khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. 2) Thiết lập xác thực cho 'Member khác chủ ticket' (Bearer QA_MEMBER_OTHER) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'signature sai': {"publicId":"qa/501","signature":"invalid_sig","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket thuộc tài khoản khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member khác chủ ticket; auth: Bearer QA_MEMBER_OTHER. Request: {"publicId":"qa/501","signature":"invalid_sig","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member khác chủ ticket gọi POST complete ('signature sai', 'ticket thuộc tài khoản khác'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 38. MED-COMPLETE-0038 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / signature sai / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0038 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / signature sai / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member khác chủ ticket / signature sai / ticket đã hết hạn (>15 phút). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. 2) Thiết lập xác thực cho 'Member khác chủ ticket' (Bearer QA_MEMBER_OTHER) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'signature sai': {"publicId":"qa/501","signature":"invalid_sig","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã hết hạn (>15 phút)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member khác chủ ticket; auth: Bearer QA_MEMBER_OTHER. Request: {"publicId":"qa/501","signature":"invalid_sig","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member khác chủ ticket gọi POST complete ('signature sai', 'ticket đã hết hạn (>15 phút)'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 39. MED-COMPLETE-0039 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / signature sai / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0039 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / signature sai / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member khác chủ ticket / signature sai / ticket đã complete trước đó (replay chuẩn). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. 2) Thiết lập xác thực cho 'Member khác chủ ticket' (Bearer QA_MEMBER_OTHER) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'signature sai': {"publicId":"qa/501","signature":"invalid_sig","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete trước đó (replay chuẩn)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member khác chủ ticket; auth: Bearer QA_MEMBER_OTHER. Request: {"publicId":"qa/501","signature":"invalid_sig","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member khác chủ ticket gọi POST complete ('signature sai', 'ticket đã complete trước đó (replay chuẩn)'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 40. MED-COMPLETE-0040 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / signature sai / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0040 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / signature sai / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member khác chủ ticket / signature sai / ticket đã complete nhưng phát lại dữ liệu lệch. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. 2) Thiết lập xác thực cho 'Member khác chủ ticket' (Bearer QA_MEMBER_OTHER) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'signature sai': {"publicId":"qa/501","signature":"invalid_sig","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete nhưng phát lại dữ liệu lệch'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member khác chủ ticket; auth: Bearer QA_MEMBER_OTHER. Request: {"publicId":"qa/501","signature":"invalid_sig","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member khác chủ ticket gọi POST complete ('signature sai', 'ticket đã complete nhưng phát lại dữ liệu lệch'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 41. MED-COMPLETE-0041 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / publicId không khớp ticket / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0041 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / publicId không khớp ticket / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member khác chủ ticket / publicId không khớp ticket / ticket mới thuộc chủ sở hữu gốc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). 2) Thiết lập xác thực cho 'Member khác chủ ticket' (Bearer QA_MEMBER_OTHER) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'publicId không khớp ticket': {"publicId":"other/asset","signature":"<sig>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket mới thuộc chủ sở hữu gốc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member khác chủ ticket; auth: Bearer QA_MEMBER_OTHER. Request: {"publicId":"other/asset","signature":"<sig>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member khác chủ ticket gọi POST complete ('publicId không khớp ticket', 'ticket mới thuộc chủ sở hữu gốc'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 42. MED-COMPLETE-0042 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / publicId không khớp ticket / ticket thuộc tài khoản khác [MED-COMPLETE-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0042 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / publicId không khớp ticket / ticket thuộc tài khoản khác [MED-COMPLETE-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member khác chủ ticket / publicId không khớp ticket / ticket thuộc tài khoản khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. 2) Thiết lập xác thực cho 'Member khác chủ ticket' (Bearer QA_MEMBER_OTHER) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'publicId không khớp ticket': {"publicId":"other/asset","signature":"<sig>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket thuộc tài khoản khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member khác chủ ticket; auth: Bearer QA_MEMBER_OTHER. Request: {"publicId":"other/asset","signature":"<sig>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member khác chủ ticket gọi POST complete ('publicId không khớp ticket', 'ticket thuộc tài khoản khác'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 43. MED-COMPLETE-0043 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / publicId không khớp ticket / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0043 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / publicId không khớp ticket / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member khác chủ ticket / publicId không khớp ticket / ticket đã hết hạn (>15 phút). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. 2) Thiết lập xác thực cho 'Member khác chủ ticket' (Bearer QA_MEMBER_OTHER) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'publicId không khớp ticket': {"publicId":"other/asset","signature":"<sig>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã hết hạn (>15 phút)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member khác chủ ticket; auth: Bearer QA_MEMBER_OTHER. Request: {"publicId":"other/asset","signature":"<sig>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member khác chủ ticket gọi POST complete ('publicId không khớp ticket', 'ticket đã hết hạn (>15 phút)'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 44. MED-COMPLETE-0044 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / publicId không khớp ticket / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0044 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / publicId không khớp ticket / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member khác chủ ticket / publicId không khớp ticket / ticket đã complete trước đó (replay chuẩn). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. 2) Thiết lập xác thực cho 'Member khác chủ ticket' (Bearer QA_MEMBER_OTHER) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'publicId không khớp ticket': {"publicId":"other/asset","signature":"<sig>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete trước đó (replay chuẩn)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member khác chủ ticket; auth: Bearer QA_MEMBER_OTHER. Request: {"publicId":"other/asset","signature":"<sig>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member khác chủ ticket gọi POST complete ('publicId không khớp ticket', 'ticket đã complete trước đó (replay chuẩn)'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 45. MED-COMPLETE-0045 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / publicId không khớp ticket / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0045 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / publicId không khớp ticket / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member khác chủ ticket / publicId không khớp ticket / ticket đã complete nhưng phát lại dữ liệu lệch. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. 2) Thiết lập xác thực cho 'Member khác chủ ticket' (Bearer QA_MEMBER_OTHER) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'publicId không khớp ticket': {"publicId":"other/asset","signature":"<sig>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete nhưng phát lại dữ liệu lệch'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member khác chủ ticket; auth: Bearer QA_MEMBER_OTHER. Request: {"publicId":"other/asset","signature":"<sig>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member khác chủ ticket gọi POST complete ('publicId không khớp ticket', 'ticket đã complete nhưng phát lại dữ liệu lệch'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 46. MED-COMPLETE-0046 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / bytes vượt ExpectedBytes / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0046 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / bytes vượt ExpectedBytes / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member khác chủ ticket / bytes vượt ExpectedBytes / ticket mới thuộc chủ sở hữu gốc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). 2) Thiết lập xác thực cho 'Member khác chủ ticket' (Bearer QA_MEMBER_OTHER) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'bytes vượt ExpectedBytes': {"publicId":"qa/501","signature":"<sig>","resourceType":"image","bytes":2048,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket mới thuộc chủ sở hữu gốc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member khác chủ ticket; auth: Bearer QA_MEMBER_OTHER. Request: {"publicId":"qa/501","signature":"<sig>","resourceType":"image","bytes":2048,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member khác chủ ticket gọi POST complete ('bytes vượt ExpectedBytes', 'ticket mới thuộc chủ sở hữu gốc'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 47. MED-COMPLETE-0047 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / bytes vượt ExpectedBytes / ticket thuộc tài khoản khác [MED-COMPLETE-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0047 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / bytes vượt ExpectedBytes / ticket thuộc tài khoản khác [MED-COMPLETE-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member khác chủ ticket / bytes vượt ExpectedBytes / ticket thuộc tài khoản khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. 2) Thiết lập xác thực cho 'Member khác chủ ticket' (Bearer QA_MEMBER_OTHER) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'bytes vượt ExpectedBytes': {"publicId":"qa/501","signature":"<sig>","resourceType":"image","bytes":2048,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket thuộc tài khoản khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member khác chủ ticket; auth: Bearer QA_MEMBER_OTHER. Request: {"publicId":"qa/501","signature":"<sig>","resourceType":"image","bytes":2048,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member khác chủ ticket gọi POST complete ('bytes vượt ExpectedBytes', 'ticket thuộc tài khoản khác'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 48. MED-COMPLETE-0048 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / bytes vượt ExpectedBytes / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0048 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / bytes vượt ExpectedBytes / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member khác chủ ticket / bytes vượt ExpectedBytes / ticket đã hết hạn (>15 phút). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. 2) Thiết lập xác thực cho 'Member khác chủ ticket' (Bearer QA_MEMBER_OTHER) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'bytes vượt ExpectedBytes': {"publicId":"qa/501","signature":"<sig>","resourceType":"image","bytes":2048,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã hết hạn (>15 phút)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member khác chủ ticket; auth: Bearer QA_MEMBER_OTHER. Request: {"publicId":"qa/501","signature":"<sig>","resourceType":"image","bytes":2048,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member khác chủ ticket gọi POST complete ('bytes vượt ExpectedBytes', 'ticket đã hết hạn (>15 phút)'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 49. MED-COMPLETE-0049 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / bytes vượt ExpectedBytes / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0049 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / bytes vượt ExpectedBytes / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member khác chủ ticket / bytes vượt ExpectedBytes / ticket đã complete trước đó (replay chuẩn). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. 2) Thiết lập xác thực cho 'Member khác chủ ticket' (Bearer QA_MEMBER_OTHER) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'bytes vượt ExpectedBytes': {"publicId":"qa/501","signature":"<sig>","resourceType":"image","bytes":2048,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete trước đó (replay chuẩn)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member khác chủ ticket; auth: Bearer QA_MEMBER_OTHER. Request: {"publicId":"qa/501","signature":"<sig>","resourceType":"image","bytes":2048,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member khác chủ ticket gọi POST complete ('bytes vượt ExpectedBytes', 'ticket đã complete trước đó (replay chuẩn)'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 50. MED-COMPLETE-0050 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / bytes vượt ExpectedBytes / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0050 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / bytes vượt ExpectedBytes / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member khác chủ ticket / bytes vượt ExpectedBytes / ticket đã complete nhưng phát lại dữ liệu lệch. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. 2) Thiết lập xác thực cho 'Member khác chủ ticket' (Bearer QA_MEMBER_OTHER) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'bytes vượt ExpectedBytes': {"publicId":"qa/501","signature":"<sig>","resourceType":"image","bytes":2048,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete nhưng phát lại dữ liệu lệch'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member khác chủ ticket; auth: Bearer QA_MEMBER_OTHER. Request: {"publicId":"qa/501","signature":"<sig>","resourceType":"image","bytes":2048,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member khác chủ ticket gọi POST complete ('bytes vượt ExpectedBytes', 'ticket đã complete nhưng phát lại dữ liệu lệch'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 51. MED-COMPLETE-0051 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / resourceType lệch loại ticket / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0051 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / resourceType lệch loại ticket / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member khác chủ ticket / resourceType lệch loại ticket / ticket mới thuộc chủ sở hữu gốc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). 2) Thiết lập xác thực cho 'Member khác chủ ticket' (Bearer QA_MEMBER_OTHER) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'resourceType lệch loại ticket': {"publicId":"qa/501","signature":"<sig>","resourceType":"video","bytes":1024,"format":"mp4","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket mới thuộc chủ sở hữu gốc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member khác chủ ticket; auth: Bearer QA_MEMBER_OTHER. Request: {"publicId":"qa/501","signature":"<sig>","resourceType":"video","bytes":1024,"format":"mp4","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member khác chủ ticket gọi POST complete ('resourceType lệch loại ticket', 'ticket mới thuộc chủ sở hữu gốc'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 52. MED-COMPLETE-0052 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / resourceType lệch loại ticket / ticket thuộc tài khoản khác [MED-COMPLETE-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0052 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / resourceType lệch loại ticket / ticket thuộc tài khoản khác [MED-COMPLETE-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member khác chủ ticket / resourceType lệch loại ticket / ticket thuộc tài khoản khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. 2) Thiết lập xác thực cho 'Member khác chủ ticket' (Bearer QA_MEMBER_OTHER) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'resourceType lệch loại ticket': {"publicId":"qa/501","signature":"<sig>","resourceType":"video","bytes":1024,"format":"mp4","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket thuộc tài khoản khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member khác chủ ticket; auth: Bearer QA_MEMBER_OTHER. Request: {"publicId":"qa/501","signature":"<sig>","resourceType":"video","bytes":1024,"format":"mp4","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member khác chủ ticket gọi POST complete ('resourceType lệch loại ticket', 'ticket thuộc tài khoản khác'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 53. MED-COMPLETE-0053 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / resourceType lệch loại ticket / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0053 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / resourceType lệch loại ticket / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member khác chủ ticket / resourceType lệch loại ticket / ticket đã hết hạn (>15 phút). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. 2) Thiết lập xác thực cho 'Member khác chủ ticket' (Bearer QA_MEMBER_OTHER) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'resourceType lệch loại ticket': {"publicId":"qa/501","signature":"<sig>","resourceType":"video","bytes":1024,"format":"mp4","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã hết hạn (>15 phút)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member khác chủ ticket; auth: Bearer QA_MEMBER_OTHER. Request: {"publicId":"qa/501","signature":"<sig>","resourceType":"video","bytes":1024,"format":"mp4","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member khác chủ ticket gọi POST complete ('resourceType lệch loại ticket', 'ticket đã hết hạn (>15 phút)'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 54. MED-COMPLETE-0054 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / resourceType lệch loại ticket / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0054 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / resourceType lệch loại ticket / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member khác chủ ticket / resourceType lệch loại ticket / ticket đã complete trước đó (replay chuẩn). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. 2) Thiết lập xác thực cho 'Member khác chủ ticket' (Bearer QA_MEMBER_OTHER) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'resourceType lệch loại ticket': {"publicId":"qa/501","signature":"<sig>","resourceType":"video","bytes":1024,"format":"mp4","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete trước đó (replay chuẩn)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member khác chủ ticket; auth: Bearer QA_MEMBER_OTHER. Request: {"publicId":"qa/501","signature":"<sig>","resourceType":"video","bytes":1024,"format":"mp4","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member khác chủ ticket gọi POST complete ('resourceType lệch loại ticket', 'ticket đã complete trước đó (replay chuẩn)'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 55. MED-COMPLETE-0055 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / resourceType lệch loại ticket / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0055 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / resourceType lệch loại ticket / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member khác chủ ticket / resourceType lệch loại ticket / ticket đã complete nhưng phát lại dữ liệu lệch. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. 2) Thiết lập xác thực cho 'Member khác chủ ticket' (Bearer QA_MEMBER_OTHER) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'resourceType lệch loại ticket': {"publicId":"qa/501","signature":"<sig>","resourceType":"video","bytes":1024,"format":"mp4","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete nhưng phát lại dữ liệu lệch'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member khác chủ ticket; auth: Bearer QA_MEMBER_OTHER. Request: {"publicId":"qa/501","signature":"<sig>","resourceType":"video","bytes":1024,"format":"mp4","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member khác chủ ticket gọi POST complete ('resourceType lệch loại ticket', 'ticket đã complete nhưng phát lại dữ liệu lệch'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 56. MED-COMPLETE-0056 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / ticket GUID không tồn tại trên URL / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0056 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / ticket GUID không tồn tại trên URL / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member khác chủ ticket / ticket GUID không tồn tại trên URL / ticket mới thuộc chủ sở hữu gốc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). 2) Thiết lập xác thực cho 'Member khác chủ ticket' (Bearer QA_MEMBER_OTHER) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'ticket GUID không tồn tại trên URL': gọi POST /api/media/upload-ticket/bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb/complete. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket mới thuộc chủ sở hữu gốc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member khác chủ ticket; auth: Bearer QA_MEMBER_OTHER. Request: gọi POST /api/media/upload-ticket/bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb/complete. Fixture/precondition: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member khác chủ ticket gọi POST complete ('ticket GUID không tồn tại trên URL', 'ticket mới thuộc chủ sở hữu gốc'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 57. MED-COMPLETE-0057 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / ticket GUID không tồn tại trên URL / ticket thuộc tài khoản khác [MED-COMPLETE-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0057 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / ticket GUID không tồn tại trên URL / ticket thuộc tài khoản khác [MED-COMPLETE-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member khác chủ ticket / ticket GUID không tồn tại trên URL / ticket thuộc tài khoản khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. 2) Thiết lập xác thực cho 'Member khác chủ ticket' (Bearer QA_MEMBER_OTHER) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'ticket GUID không tồn tại trên URL': gọi POST /api/media/upload-ticket/bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb/complete. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket thuộc tài khoản khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member khác chủ ticket; auth: Bearer QA_MEMBER_OTHER. Request: gọi POST /api/media/upload-ticket/bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb/complete. Fixture/precondition: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member khác chủ ticket gọi POST complete ('ticket GUID không tồn tại trên URL', 'ticket thuộc tài khoản khác'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 58. MED-COMPLETE-0058 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / ticket GUID không tồn tại trên URL / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0058 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / ticket GUID không tồn tại trên URL / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member khác chủ ticket / ticket GUID không tồn tại trên URL / ticket đã hết hạn (>15 phút). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. 2) Thiết lập xác thực cho 'Member khác chủ ticket' (Bearer QA_MEMBER_OTHER) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'ticket GUID không tồn tại trên URL': gọi POST /api/media/upload-ticket/bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb/complete. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã hết hạn (>15 phút)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member khác chủ ticket; auth: Bearer QA_MEMBER_OTHER. Request: gọi POST /api/media/upload-ticket/bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb/complete. Fixture/precondition: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member khác chủ ticket gọi POST complete ('ticket GUID không tồn tại trên URL', 'ticket đã hết hạn (>15 phút)'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 59. MED-COMPLETE-0059 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / ticket GUID không tồn tại trên URL / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0059 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / ticket GUID không tồn tại trên URL / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member khác chủ ticket / ticket GUID không tồn tại trên URL / ticket đã complete trước đó (replay chuẩn). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. 2) Thiết lập xác thực cho 'Member khác chủ ticket' (Bearer QA_MEMBER_OTHER) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'ticket GUID không tồn tại trên URL': gọi POST /api/media/upload-ticket/bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb/complete. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete trước đó (replay chuẩn)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member khác chủ ticket; auth: Bearer QA_MEMBER_OTHER. Request: gọi POST /api/media/upload-ticket/bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb/complete. Fixture/precondition: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member khác chủ ticket gọi POST complete ('ticket GUID không tồn tại trên URL', 'ticket đã complete trước đó (replay chuẩn)'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 60. MED-COMPLETE-0060 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / ticket GUID không tồn tại trên URL / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0060 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Member khác chủ ticket / ticket GUID không tồn tại trên URL / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Member khác chủ ticket / ticket GUID không tồn tại trên URL / ticket đã complete nhưng phát lại dữ liệu lệch. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. 2) Thiết lập xác thực cho 'Member khác chủ ticket' (Bearer QA_MEMBER_OTHER) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'ticket GUID không tồn tại trên URL': gọi POST /api/media/upload-ticket/bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb/complete. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete nhưng phát lại dữ liệu lệch'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member khác chủ ticket; auth: Bearer QA_MEMBER_OTHER. Request: gọi POST /api/media/upload-ticket/bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb/complete. Fixture/precondition: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Member khác chủ ticket gọi POST complete ('ticket GUID không tồn tại trên URL', 'ticket đã complete nhưng phát lại dữ liệu lệch'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 61. MED-COMPLETE-0061 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / signature đúng và metadata khớp / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0061 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / signature đúng và metadata khớp / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Admin / signature đúng và metadata khớp / ticket mới thuộc chủ sở hữu gốc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'signature đúng và metadata khớp': {"publicId":"qa/501","signature":"<valid-hmac>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket mới thuộc chủ sở hữu gốc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"publicId":"qa/501","signature":"<valid-hmac>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Admin (đúng chủ sở hữu) gọi POST complete với chữ ký HMAC & metadata khớp trên ticket còn hạn: trả HTTP 200 OK ('Upload completed.'), lưu SecureUrl HTTPS, CompletedAtUtc và ghi đúng 1 sự kiện media.uploaded vào MediaOutboxMessages. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 62. MED-COMPLETE-0062 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / signature đúng và metadata khớp / ticket thuộc tài khoản khác [MED-COMPLETE-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0062 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / signature đúng và metadata khớp / ticket thuộc tài khoản khác [MED-COMPLETE-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Admin / signature đúng và metadata khớp / ticket thuộc tài khoản khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'signature đúng và metadata khớp': {"publicId":"qa/501","signature":"<valid-hmac>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket thuộc tài khoản khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"publicId":"qa/501","signature":"<valid-hmac>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Admin gọi POST complete ('signature đúng và metadata khớp', 'ticket thuộc tài khoản khác'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 63. MED-COMPLETE-0063 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / signature đúng và metadata khớp / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0063 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / signature đúng và metadata khớp / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Admin / signature đúng và metadata khớp / ticket đã hết hạn (>15 phút). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'signature đúng và metadata khớp': {"publicId":"qa/501","signature":"<valid-hmac>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã hết hạn (>15 phút)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"publicId":"qa/501","signature":"<valid-hmac>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Admin gọi POST complete trên ticket chưa hoàn tất nhưng đã quá 15 phút ('signature đúng và metadata khớp'): MediaController kiểm tra ticket.ExpiresAtUtc < UtcNow trước VerifyUpload -> trả HTTP 410 Gone ('Upload ticket has expired.'); không tạo Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 64. MED-COMPLETE-0064 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / signature đúng và metadata khớp / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0064 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / signature đúng và metadata khớp / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Admin / signature đúng và metadata khớp / ticket đã complete trước đó (replay chuẩn). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'signature đúng và metadata khớp': {"publicId":"qa/501","signature":"<valid-hmac>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete trước đó (replay chuẩn)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"publicId":"qa/501","signature":"<valid-hmac>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Admin gọi replay POST complete trên ticket đã hoàn tất với chữ ký & metadata khớp ('ticket đã complete trước đó (replay chuẩn)'): MediaController trả HTTP 200 OK lũy đẳng ('Upload already completed.') với cùng SecureUrl, KHÔNG ghi thêm MediaUploaded outbox thứ 2. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 65. MED-COMPLETE-0065 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / signature đúng và metadata khớp / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0065 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / signature đúng và metadata khớp / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Admin / signature đúng và metadata khớp / ticket đã complete nhưng phát lại dữ liệu lệch. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'signature đúng và metadata khớp': {"publicId":"qa/501","signature":"<valid-hmac>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete nhưng phát lại dữ liệu lệch'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"publicId":"qa/501","signature":"<valid-hmac>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Admin gọi replay POST complete trên ticket đã hoàn tất với chữ ký & metadata khớp ('ticket đã complete nhưng phát lại dữ liệu lệch'): MediaController trả HTTP 200 OK lũy đẳng ('Upload already completed.') với cùng SecureUrl, KHÔNG ghi thêm MediaUploaded outbox thứ 2. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 66. MED-COMPLETE-0066 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / signature sai / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0066 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / signature sai / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Admin / signature sai / ticket mới thuộc chủ sở hữu gốc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'signature sai': {"publicId":"qa/501","signature":"invalid_sig","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket mới thuộc chủ sở hữu gốc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"publicId":"qa/501","signature":"invalid_sig","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Admin gọi POST complete trên ticket còn hạn của mình nhưng 'signature sai': cloudinary.VerifyUpload trả false -> trả HTTP 400 Bad Request ('Upload response could not be verified.'); ticket giữ trạng thái chưa complete và 0 Outbox được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 67. MED-COMPLETE-0067 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / signature sai / ticket thuộc tài khoản khác [MED-COMPLETE-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0067 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / signature sai / ticket thuộc tài khoản khác [MED-COMPLETE-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Admin / signature sai / ticket thuộc tài khoản khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'signature sai': {"publicId":"qa/501","signature":"invalid_sig","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket thuộc tài khoản khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"publicId":"qa/501","signature":"invalid_sig","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Admin gọi POST complete ('signature sai', 'ticket thuộc tài khoản khác'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 68. MED-COMPLETE-0068 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / signature sai / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0068 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / signature sai / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Admin / signature sai / ticket đã hết hạn (>15 phút). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'signature sai': {"publicId":"qa/501","signature":"invalid_sig","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã hết hạn (>15 phút)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"publicId":"qa/501","signature":"invalid_sig","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Admin gọi POST complete trên ticket chưa hoàn tất nhưng đã quá 15 phút ('signature sai'): MediaController kiểm tra ticket.ExpiresAtUtc < UtcNow trước VerifyUpload -> trả HTTP 410 Gone ('Upload ticket has expired.'); không tạo Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 69. MED-COMPLETE-0069 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / signature sai / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0069 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / signature sai / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Admin / signature sai / ticket đã complete trước đó (replay chuẩn). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'signature sai': {"publicId":"qa/501","signature":"invalid_sig","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete trước đó (replay chuẩn)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"publicId":"qa/501","signature":"invalid_sig","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Admin gọi POST complete trên ticket đã hoàn tất nhưng 'signature sai' không khớp ('ticket đã complete trước đó (replay chuẩn)'): VerifyUpload trả false -> trả HTTP 400 Bad Request ('Upload response could not be verified.'); bản ghi hoàn tất cũ giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 70. MED-COMPLETE-0070 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / signature sai / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0070 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / signature sai / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Admin / signature sai / ticket đã complete nhưng phát lại dữ liệu lệch. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'signature sai': {"publicId":"qa/501","signature":"invalid_sig","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete nhưng phát lại dữ liệu lệch'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"publicId":"qa/501","signature":"invalid_sig","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Admin gọi POST complete trên ticket đã hoàn tất nhưng 'signature sai' không khớp ('ticket đã complete nhưng phát lại dữ liệu lệch'): VerifyUpload trả false -> trả HTTP 400 Bad Request ('Upload response could not be verified.'); bản ghi hoàn tất cũ giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 71. MED-COMPLETE-0071 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / publicId không khớp ticket / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0071 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / publicId không khớp ticket / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Admin / publicId không khớp ticket / ticket mới thuộc chủ sở hữu gốc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'publicId không khớp ticket': {"publicId":"other/asset","signature":"<sig>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket mới thuộc chủ sở hữu gốc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"publicId":"other/asset","signature":"<sig>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Admin gọi POST complete trên ticket còn hạn của mình nhưng 'publicId không khớp ticket': cloudinary.VerifyUpload trả false -> trả HTTP 400 Bad Request ('Upload response could not be verified.'); ticket giữ trạng thái chưa complete và 0 Outbox được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 72. MED-COMPLETE-0072 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / publicId không khớp ticket / ticket thuộc tài khoản khác [MED-COMPLETE-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0072 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / publicId không khớp ticket / ticket thuộc tài khoản khác [MED-COMPLETE-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Admin / publicId không khớp ticket / ticket thuộc tài khoản khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'publicId không khớp ticket': {"publicId":"other/asset","signature":"<sig>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket thuộc tài khoản khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"publicId":"other/asset","signature":"<sig>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Admin gọi POST complete ('publicId không khớp ticket', 'ticket thuộc tài khoản khác'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 73. MED-COMPLETE-0073 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / publicId không khớp ticket / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0073 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / publicId không khớp ticket / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Admin / publicId không khớp ticket / ticket đã hết hạn (>15 phút). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'publicId không khớp ticket': {"publicId":"other/asset","signature":"<sig>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã hết hạn (>15 phút)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"publicId":"other/asset","signature":"<sig>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Admin gọi POST complete trên ticket chưa hoàn tất nhưng đã quá 15 phút ('publicId không khớp ticket'): MediaController kiểm tra ticket.ExpiresAtUtc < UtcNow trước VerifyUpload -> trả HTTP 410 Gone ('Upload ticket has expired.'); không tạo Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 74. MED-COMPLETE-0074 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / publicId không khớp ticket / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0074 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / publicId không khớp ticket / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Admin / publicId không khớp ticket / ticket đã complete trước đó (replay chuẩn). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'publicId không khớp ticket': {"publicId":"other/asset","signature":"<sig>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete trước đó (replay chuẩn)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"publicId":"other/asset","signature":"<sig>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Admin gọi POST complete trên ticket đã hoàn tất nhưng 'publicId không khớp ticket' không khớp ('ticket đã complete trước đó (replay chuẩn)'): VerifyUpload trả false -> trả HTTP 400 Bad Request ('Upload response could not be verified.'); bản ghi hoàn tất cũ giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 75. MED-COMPLETE-0075 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / publicId không khớp ticket / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0075 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / publicId không khớp ticket / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Admin / publicId không khớp ticket / ticket đã complete nhưng phát lại dữ liệu lệch. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'publicId không khớp ticket': {"publicId":"other/asset","signature":"<sig>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete nhưng phát lại dữ liệu lệch'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"publicId":"other/asset","signature":"<sig>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Admin gọi POST complete trên ticket đã hoàn tất nhưng 'publicId không khớp ticket' không khớp ('ticket đã complete nhưng phát lại dữ liệu lệch'): VerifyUpload trả false -> trả HTTP 400 Bad Request ('Upload response could not be verified.'); bản ghi hoàn tất cũ giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 76. MED-COMPLETE-0076 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / bytes vượt ExpectedBytes / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0076 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / bytes vượt ExpectedBytes / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Admin / bytes vượt ExpectedBytes / ticket mới thuộc chủ sở hữu gốc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'bytes vượt ExpectedBytes': {"publicId":"qa/501","signature":"<sig>","resourceType":"image","bytes":2048,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket mới thuộc chủ sở hữu gốc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"publicId":"qa/501","signature":"<sig>","resourceType":"image","bytes":2048,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Admin gọi POST complete trên ticket còn hạn của mình nhưng 'bytes vượt ExpectedBytes': cloudinary.VerifyUpload trả false -> trả HTTP 400 Bad Request ('Upload response could not be verified.'); ticket giữ trạng thái chưa complete và 0 Outbox được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 77. MED-COMPLETE-0077 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / bytes vượt ExpectedBytes / ticket thuộc tài khoản khác [MED-COMPLETE-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0077 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / bytes vượt ExpectedBytes / ticket thuộc tài khoản khác [MED-COMPLETE-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Admin / bytes vượt ExpectedBytes / ticket thuộc tài khoản khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'bytes vượt ExpectedBytes': {"publicId":"qa/501","signature":"<sig>","resourceType":"image","bytes":2048,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket thuộc tài khoản khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"publicId":"qa/501","signature":"<sig>","resourceType":"image","bytes":2048,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Admin gọi POST complete ('bytes vượt ExpectedBytes', 'ticket thuộc tài khoản khác'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 78. MED-COMPLETE-0078 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / bytes vượt ExpectedBytes / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0078 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / bytes vượt ExpectedBytes / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Admin / bytes vượt ExpectedBytes / ticket đã hết hạn (>15 phút). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'bytes vượt ExpectedBytes': {"publicId":"qa/501","signature":"<sig>","resourceType":"image","bytes":2048,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã hết hạn (>15 phút)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"publicId":"qa/501","signature":"<sig>","resourceType":"image","bytes":2048,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Admin gọi POST complete trên ticket chưa hoàn tất nhưng đã quá 15 phút ('bytes vượt ExpectedBytes'): MediaController kiểm tra ticket.ExpiresAtUtc < UtcNow trước VerifyUpload -> trả HTTP 410 Gone ('Upload ticket has expired.'); không tạo Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 79. MED-COMPLETE-0079 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / bytes vượt ExpectedBytes / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0079 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / bytes vượt ExpectedBytes / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Admin / bytes vượt ExpectedBytes / ticket đã complete trước đó (replay chuẩn). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'bytes vượt ExpectedBytes': {"publicId":"qa/501","signature":"<sig>","resourceType":"image","bytes":2048,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete trước đó (replay chuẩn)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"publicId":"qa/501","signature":"<sig>","resourceType":"image","bytes":2048,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Admin gọi POST complete trên ticket đã hoàn tất nhưng 'bytes vượt ExpectedBytes' không khớp ('ticket đã complete trước đó (replay chuẩn)'): VerifyUpload trả false -> trả HTTP 400 Bad Request ('Upload response could not be verified.'); bản ghi hoàn tất cũ giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 80. MED-COMPLETE-0080 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / bytes vượt ExpectedBytes / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0080 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / bytes vượt ExpectedBytes / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Admin / bytes vượt ExpectedBytes / ticket đã complete nhưng phát lại dữ liệu lệch. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'bytes vượt ExpectedBytes': {"publicId":"qa/501","signature":"<sig>","resourceType":"image","bytes":2048,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete nhưng phát lại dữ liệu lệch'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"publicId":"qa/501","signature":"<sig>","resourceType":"image","bytes":2048,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Admin gọi POST complete trên ticket đã hoàn tất nhưng 'bytes vượt ExpectedBytes' không khớp ('ticket đã complete nhưng phát lại dữ liệu lệch'): VerifyUpload trả false -> trả HTTP 400 Bad Request ('Upload response could not be verified.'); bản ghi hoàn tất cũ giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 81. MED-COMPLETE-0081 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / resourceType lệch loại ticket / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0081 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / resourceType lệch loại ticket / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Admin / resourceType lệch loại ticket / ticket mới thuộc chủ sở hữu gốc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'resourceType lệch loại ticket': {"publicId":"qa/501","signature":"<sig>","resourceType":"video","bytes":1024,"format":"mp4","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket mới thuộc chủ sở hữu gốc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"publicId":"qa/501","signature":"<sig>","resourceType":"video","bytes":1024,"format":"mp4","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Admin gọi POST complete trên ticket còn hạn của mình nhưng 'resourceType lệch loại ticket': cloudinary.VerifyUpload trả false -> trả HTTP 400 Bad Request ('Upload response could not be verified.'); ticket giữ trạng thái chưa complete và 0 Outbox được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 82. MED-COMPLETE-0082 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / resourceType lệch loại ticket / ticket thuộc tài khoản khác [MED-COMPLETE-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0082 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / resourceType lệch loại ticket / ticket thuộc tài khoản khác [MED-COMPLETE-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Admin / resourceType lệch loại ticket / ticket thuộc tài khoản khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'resourceType lệch loại ticket': {"publicId":"qa/501","signature":"<sig>","resourceType":"video","bytes":1024,"format":"mp4","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket thuộc tài khoản khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"publicId":"qa/501","signature":"<sig>","resourceType":"video","bytes":1024,"format":"mp4","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Admin gọi POST complete ('resourceType lệch loại ticket', 'ticket thuộc tài khoản khác'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 83. MED-COMPLETE-0083 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / resourceType lệch loại ticket / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0083 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / resourceType lệch loại ticket / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Admin / resourceType lệch loại ticket / ticket đã hết hạn (>15 phút). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'resourceType lệch loại ticket': {"publicId":"qa/501","signature":"<sig>","resourceType":"video","bytes":1024,"format":"mp4","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã hết hạn (>15 phút)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"publicId":"qa/501","signature":"<sig>","resourceType":"video","bytes":1024,"format":"mp4","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Admin gọi POST complete trên ticket chưa hoàn tất nhưng đã quá 15 phút ('resourceType lệch loại ticket'): MediaController kiểm tra ticket.ExpiresAtUtc < UtcNow trước VerifyUpload -> trả HTTP 410 Gone ('Upload ticket has expired.'); không tạo Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 84. MED-COMPLETE-0084 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / resourceType lệch loại ticket / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0084 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / resourceType lệch loại ticket / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Admin / resourceType lệch loại ticket / ticket đã complete trước đó (replay chuẩn). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'resourceType lệch loại ticket': {"publicId":"qa/501","signature":"<sig>","resourceType":"video","bytes":1024,"format":"mp4","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete trước đó (replay chuẩn)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"publicId":"qa/501","signature":"<sig>","resourceType":"video","bytes":1024,"format":"mp4","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Admin gọi POST complete trên ticket đã hoàn tất nhưng 'resourceType lệch loại ticket' không khớp ('ticket đã complete trước đó (replay chuẩn)'): VerifyUpload trả false -> trả HTTP 400 Bad Request ('Upload response could not be verified.'); bản ghi hoàn tất cũ giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 85. MED-COMPLETE-0085 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / resourceType lệch loại ticket / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0085 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / resourceType lệch loại ticket / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Admin / resourceType lệch loại ticket / ticket đã complete nhưng phát lại dữ liệu lệch. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'resourceType lệch loại ticket': {"publicId":"qa/501","signature":"<sig>","resourceType":"video","bytes":1024,"format":"mp4","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete nhưng phát lại dữ liệu lệch'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"publicId":"qa/501","signature":"<sig>","resourceType":"video","bytes":1024,"format":"mp4","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Admin gọi POST complete trên ticket đã hoàn tất nhưng 'resourceType lệch loại ticket' không khớp ('ticket đã complete nhưng phát lại dữ liệu lệch'): VerifyUpload trả false -> trả HTTP 400 Bad Request ('Upload response could not be verified.'); bản ghi hoàn tất cũ giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 86. MED-COMPLETE-0086 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / ticket GUID không tồn tại trên URL / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0086 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / ticket GUID không tồn tại trên URL / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Admin / ticket GUID không tồn tại trên URL / ticket mới thuộc chủ sở hữu gốc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'ticket GUID không tồn tại trên URL': gọi POST /api/media/upload-ticket/bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb/complete. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket mới thuộc chủ sở hữu gốc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: gọi POST /api/media/upload-ticket/bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb/complete. Fixture/precondition: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Admin gọi POST complete ('ticket GUID không tồn tại trên URL', 'ticket mới thuộc chủ sở hữu gốc'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 87. MED-COMPLETE-0087 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / ticket GUID không tồn tại trên URL / ticket thuộc tài khoản khác [MED-COMPLETE-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0087 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / ticket GUID không tồn tại trên URL / ticket thuộc tài khoản khác [MED-COMPLETE-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Admin / ticket GUID không tồn tại trên URL / ticket thuộc tài khoản khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'ticket GUID không tồn tại trên URL': gọi POST /api/media/upload-ticket/bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb/complete. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket thuộc tài khoản khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: gọi POST /api/media/upload-ticket/bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb/complete. Fixture/precondition: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Admin gọi POST complete ('ticket GUID không tồn tại trên URL', 'ticket thuộc tài khoản khác'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 88. MED-COMPLETE-0088 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / ticket GUID không tồn tại trên URL / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0088 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / ticket GUID không tồn tại trên URL / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Admin / ticket GUID không tồn tại trên URL / ticket đã hết hạn (>15 phút). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'ticket GUID không tồn tại trên URL': gọi POST /api/media/upload-ticket/bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb/complete. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã hết hạn (>15 phút)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: gọi POST /api/media/upload-ticket/bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb/complete. Fixture/precondition: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Admin gọi POST complete ('ticket GUID không tồn tại trên URL', 'ticket đã hết hạn (>15 phút)'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 89. MED-COMPLETE-0089 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / ticket GUID không tồn tại trên URL / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0089 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / ticket GUID không tồn tại trên URL / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Admin / ticket GUID không tồn tại trên URL / ticket đã complete trước đó (replay chuẩn). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'ticket GUID không tồn tại trên URL': gọi POST /api/media/upload-ticket/bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb/complete. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete trước đó (replay chuẩn)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: gọi POST /api/media/upload-ticket/bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb/complete. Fixture/precondition: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Admin gọi POST complete ('ticket GUID không tồn tại trên URL', 'ticket đã complete trước đó (replay chuẩn)'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 90. MED-COMPLETE-0090 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / ticket GUID không tồn tại trên URL / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0090 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — Admin / ticket GUID không tồn tại trên URL / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với Admin / ticket GUID không tồn tại trên URL / ticket đã complete nhưng phát lại dữ liệu lệch. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'ticket GUID không tồn tại trên URL': gọi POST /api/media/upload-ticket/bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb/complete. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete nhưng phát lại dữ liệu lệch'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: gọi POST /api/media/upload-ticket/bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb/complete. Fixture/precondition: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | Admin gọi POST complete ('ticket GUID không tồn tại trên URL', 'ticket đã complete nhưng phát lại dữ liệu lệch'): truy vấn SingleOrDefaultAsync(TicketId == ticketId && UserId == userId) không khớp -> trả HTTP 404 Not Found ('Upload ticket was not found.'); DB và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 91. MED-COMPLETE-0091 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / signature đúng và metadata khớp / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0091 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / signature đúng và metadata khớp / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với chưa xác thực / signature đúng và metadata khớp / ticket mới thuộc chủ sở hữu gốc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'signature đúng và metadata khớp': {"publicId":"qa/501","signature":"<valid-hmac>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket mới thuộc chủ sở hữu gốc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"publicId":"qa/501","signature":"<valid-hmac>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 92. MED-COMPLETE-0092 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / signature đúng và metadata khớp / ticket thuộc tài khoản khác [MED-COMPLETE-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0092 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / signature đúng và metadata khớp / ticket thuộc tài khoản khác [MED-COMPLETE-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với chưa xác thực / signature đúng và metadata khớp / ticket thuộc tài khoản khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'signature đúng và metadata khớp': {"publicId":"qa/501","signature":"<valid-hmac>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket thuộc tài khoản khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"publicId":"qa/501","signature":"<valid-hmac>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 93. MED-COMPLETE-0093 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / signature đúng và metadata khớp / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0093 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / signature đúng và metadata khớp / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với chưa xác thực / signature đúng và metadata khớp / ticket đã hết hạn (>15 phút). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'signature đúng và metadata khớp': {"publicId":"qa/501","signature":"<valid-hmac>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã hết hạn (>15 phút)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"publicId":"qa/501","signature":"<valid-hmac>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 94. MED-COMPLETE-0094 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / signature đúng và metadata khớp / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0094 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / signature đúng và metadata khớp / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với chưa xác thực / signature đúng và metadata khớp / ticket đã complete trước đó (replay chuẩn). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'signature đúng và metadata khớp': {"publicId":"qa/501","signature":"<valid-hmac>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete trước đó (replay chuẩn)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"publicId":"qa/501","signature":"<valid-hmac>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 95. MED-COMPLETE-0095 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / signature đúng và metadata khớp / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0095 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / signature đúng và metadata khớp / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với chưa xác thực / signature đúng và metadata khớp / ticket đã complete nhưng phát lại dữ liệu lệch. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'signature đúng và metadata khớp': {"publicId":"qa/501","signature":"<valid-hmac>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete nhưng phát lại dữ liệu lệch'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"publicId":"qa/501","signature":"<valid-hmac>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 96. MED-COMPLETE-0096 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / signature sai / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0096 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / signature sai / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với chưa xác thực / signature sai / ticket mới thuộc chủ sở hữu gốc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'signature sai': {"publicId":"qa/501","signature":"invalid_sig","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket mới thuộc chủ sở hữu gốc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"publicId":"qa/501","signature":"invalid_sig","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 97. MED-COMPLETE-0097 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / signature sai / ticket thuộc tài khoản khác [MED-COMPLETE-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0097 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / signature sai / ticket thuộc tài khoản khác [MED-COMPLETE-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với chưa xác thực / signature sai / ticket thuộc tài khoản khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'signature sai': {"publicId":"qa/501","signature":"invalid_sig","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket thuộc tài khoản khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"publicId":"qa/501","signature":"invalid_sig","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 98. MED-COMPLETE-0098 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / signature sai / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0098 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / signature sai / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với chưa xác thực / signature sai / ticket đã hết hạn (>15 phút). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'signature sai': {"publicId":"qa/501","signature":"invalid_sig","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã hết hạn (>15 phút)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"publicId":"qa/501","signature":"invalid_sig","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 99. MED-COMPLETE-0099 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / signature sai / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0099 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / signature sai / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với chưa xác thực / signature sai / ticket đã complete trước đó (replay chuẩn). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'signature sai': {"publicId":"qa/501","signature":"invalid_sig","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete trước đó (replay chuẩn)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"publicId":"qa/501","signature":"invalid_sig","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 100. MED-COMPLETE-0100 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / signature sai / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0100 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / signature sai / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với chưa xác thực / signature sai / ticket đã complete nhưng phát lại dữ liệu lệch. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'signature sai': {"publicId":"qa/501","signature":"invalid_sig","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete nhưng phát lại dữ liệu lệch'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"publicId":"qa/501","signature":"invalid_sig","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 101. MED-COMPLETE-0101 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / publicId không khớp ticket / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0101]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 101 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0101 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / publicId không khớp ticket / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0101] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với chưa xác thực / publicId không khớp ticket / ticket mới thuộc chủ sở hữu gốc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'publicId không khớp ticket': {"publicId":"other/asset","signature":"<sig>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket mới thuộc chủ sở hữu gốc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"publicId":"other/asset","signature":"<sig>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 102. MED-COMPLETE-0102 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / publicId không khớp ticket / ticket thuộc tài khoản khác [MED-COMPLETE-0102]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 102 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0102 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / publicId không khớp ticket / ticket thuộc tài khoản khác [MED-COMPLETE-0102] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với chưa xác thực / publicId không khớp ticket / ticket thuộc tài khoản khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'publicId không khớp ticket': {"publicId":"other/asset","signature":"<sig>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket thuộc tài khoản khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"publicId":"other/asset","signature":"<sig>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 103. MED-COMPLETE-0103 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / publicId không khớp ticket / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0103]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 103 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0103 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / publicId không khớp ticket / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0103] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với chưa xác thực / publicId không khớp ticket / ticket đã hết hạn (>15 phút). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'publicId không khớp ticket': {"publicId":"other/asset","signature":"<sig>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã hết hạn (>15 phút)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"publicId":"other/asset","signature":"<sig>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 104. MED-COMPLETE-0104 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / publicId không khớp ticket / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0104]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 104 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0104 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / publicId không khớp ticket / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0104] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với chưa xác thực / publicId không khớp ticket / ticket đã complete trước đó (replay chuẩn). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'publicId không khớp ticket': {"publicId":"other/asset","signature":"<sig>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete trước đó (replay chuẩn)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"publicId":"other/asset","signature":"<sig>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 105. MED-COMPLETE-0105 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / publicId không khớp ticket / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0105]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 105 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0105 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / publicId không khớp ticket / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0105] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với chưa xác thực / publicId không khớp ticket / ticket đã complete nhưng phát lại dữ liệu lệch. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'publicId không khớp ticket': {"publicId":"other/asset","signature":"<sig>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete nhưng phát lại dữ liệu lệch'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"publicId":"other/asset","signature":"<sig>","resourceType":"image","bytes":1024,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 106. MED-COMPLETE-0106 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / bytes vượt ExpectedBytes / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0106]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 106 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0106 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / bytes vượt ExpectedBytes / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0106] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với chưa xác thực / bytes vượt ExpectedBytes / ticket mới thuộc chủ sở hữu gốc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'bytes vượt ExpectedBytes': {"publicId":"qa/501","signature":"<sig>","resourceType":"image","bytes":2048,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket mới thuộc chủ sở hữu gốc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"publicId":"qa/501","signature":"<sig>","resourceType":"image","bytes":2048,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 107. MED-COMPLETE-0107 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / bytes vượt ExpectedBytes / ticket thuộc tài khoản khác [MED-COMPLETE-0107]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 107 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0107 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / bytes vượt ExpectedBytes / ticket thuộc tài khoản khác [MED-COMPLETE-0107] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với chưa xác thực / bytes vượt ExpectedBytes / ticket thuộc tài khoản khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'bytes vượt ExpectedBytes': {"publicId":"qa/501","signature":"<sig>","resourceType":"image","bytes":2048,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket thuộc tài khoản khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"publicId":"qa/501","signature":"<sig>","resourceType":"image","bytes":2048,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 108. MED-COMPLETE-0108 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / bytes vượt ExpectedBytes / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0108]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 108 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0108 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / bytes vượt ExpectedBytes / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0108] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với chưa xác thực / bytes vượt ExpectedBytes / ticket đã hết hạn (>15 phút). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'bytes vượt ExpectedBytes': {"publicId":"qa/501","signature":"<sig>","resourceType":"image","bytes":2048,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã hết hạn (>15 phút)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"publicId":"qa/501","signature":"<sig>","resourceType":"image","bytes":2048,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 109. MED-COMPLETE-0109 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / bytes vượt ExpectedBytes / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0109]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 109 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0109 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / bytes vượt ExpectedBytes / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0109] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với chưa xác thực / bytes vượt ExpectedBytes / ticket đã complete trước đó (replay chuẩn). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'bytes vượt ExpectedBytes': {"publicId":"qa/501","signature":"<sig>","resourceType":"image","bytes":2048,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete trước đó (replay chuẩn)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"publicId":"qa/501","signature":"<sig>","resourceType":"image","bytes":2048,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 110. MED-COMPLETE-0110 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / bytes vượt ExpectedBytes / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0110]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 110 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0110 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / bytes vượt ExpectedBytes / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0110] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với chưa xác thực / bytes vượt ExpectedBytes / ticket đã complete nhưng phát lại dữ liệu lệch. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'bytes vượt ExpectedBytes': {"publicId":"qa/501","signature":"<sig>","resourceType":"image","bytes":2048,"format":"webp","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete nhưng phát lại dữ liệu lệch'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"publicId":"qa/501","signature":"<sig>","resourceType":"image","bytes":2048,"format":"webp","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 111. MED-COMPLETE-0111 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / resourceType lệch loại ticket / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0111]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 111 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0111 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / resourceType lệch loại ticket / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0111] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với chưa xác thực / resourceType lệch loại ticket / ticket mới thuộc chủ sở hữu gốc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'resourceType lệch loại ticket': {"publicId":"qa/501","signature":"<sig>","resourceType":"video","bytes":1024,"format":"mp4","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket mới thuộc chủ sở hữu gốc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"publicId":"qa/501","signature":"<sig>","resourceType":"video","bytes":1024,"format":"mp4","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 112. MED-COMPLETE-0112 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / resourceType lệch loại ticket / ticket thuộc tài khoản khác [MED-COMPLETE-0112]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 112 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0112 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / resourceType lệch loại ticket / ticket thuộc tài khoản khác [MED-COMPLETE-0112] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với chưa xác thực / resourceType lệch loại ticket / ticket thuộc tài khoản khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'resourceType lệch loại ticket': {"publicId":"qa/501","signature":"<sig>","resourceType":"video","bytes":1024,"format":"mp4","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket thuộc tài khoản khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"publicId":"qa/501","signature":"<sig>","resourceType":"video","bytes":1024,"format":"mp4","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 113. MED-COMPLETE-0113 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / resourceType lệch loại ticket / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0113]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 113 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0113 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / resourceType lệch loại ticket / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0113] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với chưa xác thực / resourceType lệch loại ticket / ticket đã hết hạn (>15 phút). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'resourceType lệch loại ticket': {"publicId":"qa/501","signature":"<sig>","resourceType":"video","bytes":1024,"format":"mp4","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã hết hạn (>15 phút)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"publicId":"qa/501","signature":"<sig>","resourceType":"video","bytes":1024,"format":"mp4","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 114. MED-COMPLETE-0114 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / resourceType lệch loại ticket / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0114]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 114 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0114 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / resourceType lệch loại ticket / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0114] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với chưa xác thực / resourceType lệch loại ticket / ticket đã complete trước đó (replay chuẩn). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'resourceType lệch loại ticket': {"publicId":"qa/501","signature":"<sig>","resourceType":"video","bytes":1024,"format":"mp4","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete trước đó (replay chuẩn)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"publicId":"qa/501","signature":"<sig>","resourceType":"video","bytes":1024,"format":"mp4","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 115. MED-COMPLETE-0115 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / resourceType lệch loại ticket / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0115]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 115 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0115 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / resourceType lệch loại ticket / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0115] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với chưa xác thực / resourceType lệch loại ticket / ticket đã complete nhưng phát lại dữ liệu lệch. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'resourceType lệch loại ticket': {"publicId":"qa/501","signature":"<sig>","resourceType":"video","bytes":1024,"format":"mp4","version":1700000000}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete nhưng phát lại dữ liệu lệch'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"publicId":"qa/501","signature":"<sig>","resourceType":"video","bytes":1024,"format":"mp4","version":1700000000}. Fixture/precondition: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 116. MED-COMPLETE-0116 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / ticket GUID không tồn tại trên URL / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0116]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 116 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0116 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / ticket GUID không tồn tại trên URL / ticket mới thuộc chủ sở hữu gốc [MED-COMPLETE-0116] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với chưa xác thực / ticket GUID không tồn tại trên URL / ticket mới thuộc chủ sở hữu gốc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'ticket GUID không tồn tại trên URL': gọi POST /api/media/upload-ticket/bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb/complete. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket mới thuộc chủ sở hữu gốc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: gọi POST /api/media/upload-ticket/bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb/complete. Fixture/precondition: Ticket aaaaaaaa-... chưa complete, còn hạn 15 phút; owner là user hiện tại (riêng 'Member khác chủ ticket' có UserId khác owner). Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 117. MED-COMPLETE-0117 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / ticket GUID không tồn tại trên URL / ticket thuộc tài khoản khác [MED-COMPLETE-0117]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 117 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0117 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / ticket GUID không tồn tại trên URL / ticket thuộc tài khoản khác [MED-COMPLETE-0117] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với chưa xác thực / ticket GUID không tồn tại trên URL / ticket thuộc tài khoản khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'ticket GUID không tồn tại trên URL': gọi POST /api/media/upload-ticket/bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb/complete. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket thuộc tài khoản khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: gọi POST /api/media/upload-ticket/bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb/complete. Fixture/precondition: Ticket aaaaaaaa-... có UserId thuộc tài khoản khác với JWT đang gọi. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 118. MED-COMPLETE-0118 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / ticket GUID không tồn tại trên URL / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0118]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 118 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0118 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / ticket GUID không tồn tại trên URL / ticket đã hết hạn (>15 phút) [MED-COMPLETE-0118] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với chưa xác thực / ticket GUID không tồn tại trên URL / ticket đã hết hạn (>15 phút). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'ticket GUID không tồn tại trên URL': gọi POST /api/media/upload-ticket/bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb/complete. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã hết hạn (>15 phút)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: gọi POST /api/media/upload-ticket/bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb/complete. Fixture/precondition: Ticket aaaaaaaa-... của caller chưa complete nhưng ExpiresAtUtc < DateTime.UtcNow. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 119. MED-COMPLETE-0119 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / ticket GUID không tồn tại trên URL / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0119]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 119 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0119 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / ticket GUID không tồn tại trên URL / ticket đã complete trước đó (replay chuẩn) [MED-COMPLETE-0119] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với chưa xác thực / ticket GUID không tồn tại trên URL / ticket đã complete trước đó (replay chuẩn). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'ticket GUID không tồn tại trên URL': gọi POST /api/media/upload-ticket/bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb/complete. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete trước đó (replay chuẩn)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: gọi POST /api/media/upload-ticket/bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb/complete. Fixture/precondition: Ticket aaaaaaaa-... của caller đã có CompletedAtUtc != null. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 120. MED-COMPLETE-0120 — Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / ticket GUID không tồn tại trên URL / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0120]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 120 |
| 2 | **ID/Mã kiểm thử** | MED-COMPLETE-0120 |
| 3 | **Tên kiểm thử** | Complete upload: quyền sở hữu, expiry, signature và replay [POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete] — chưa xác thực / ticket GUID không tồn tại trên URL / ticket đã complete nhưng phát lại dữ liệu lệch [MED-COMPLETE-0120] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Complete upload: quyền sở hữu, expiry, signature và replay tại POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với chưa xác thực / ticket GUID không tồn tại trên URL / ticket đã complete nhưng phát lại dữ liệu lệch. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete với vector 'ticket GUID không tồn tại trên URL': gọi POST /api/media/upload-ticket/bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb/complete. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ticket đã complete nhưng phát lại dữ liệu lệch'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: gọi POST /api/media/upload-ticket/bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb/complete. Fixture/precondition: Ticket aaaaaaaa-... của caller đã complete; lần gọi này đối chiếu nhánh chống ghi đè. Route/action: POST /api/media/upload-ticket/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa/complete. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Controllers/MediaController.cs; CloudinaryUploadProvider.VerifyUpload/BuildSecureUrl. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |
