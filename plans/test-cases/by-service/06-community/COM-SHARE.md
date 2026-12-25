# COM-SHARE — Chia sẻ công thức

- **Service / Thư mục:** `06-community` — Community - Feedback - Share
- **Mã nguồn đối chiếu:** `services/community/`
- **Tổng số test case:** **100** (`Critical`: 0 · `Major`: 100 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `COM-SHARE-0001` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh chia sẻ Facebook / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0001] | Major | Untested |
| 2 | `COM-SHARE-0002` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh chia sẻ Facebook / recipe chưa từng được share (0 lượt) [COM-SHARE-0002] | Major | Untested |
| 3 | `COM-SHARE-0003` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh chia sẻ Facebook / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0003] | Major | Untested |
| 4 | `COM-SHARE-0004` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh chia sẻ Facebook / tham số route recipeId=0 không hợp lệ [COM-SHARE-0004] | Major | Untested |
| 5 | `COM-SHARE-0005` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh chia sẻ Facebook / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0005] | Major | Untested |
| 6 | `COM-SHARE-0006` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh sao chép liên kết (link) / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0006] | Major | Untested |
| 7 | `COM-SHARE-0007` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh sao chép liên kết (link) / recipe chưa từng được share (0 lượt) [COM-SHARE-0007] | Major | Untested |
| 8 | `COM-SHARE-0008` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh sao chép liên kết (link) / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0008] | Major | Untested |
| 9 | `COM-SHARE-0009` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh sao chép liên kết (link) / tham số route recipeId=0 không hợp lệ [COM-SHARE-0009] | Major | Untested |
| 10 | `COM-SHARE-0010` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh sao chép liên kết (link) / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0010] | Major | Untested |
| 11 | `COM-SHARE-0011` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh chia sẻ ngoài (external) / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0011] | Major | Untested |
| 12 | `COM-SHARE-0012` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh chia sẻ ngoài (external) / recipe chưa từng được share (0 lượt) [COM-SHARE-0012] | Major | Untested |
| 13 | `COM-SHARE-0013` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh chia sẻ ngoài (external) / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0013] | Major | Untested |
| 14 | `COM-SHARE-0014` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh chia sẻ ngoài (external) / tham số route recipeId=0 không hợp lệ [COM-SHARE-0014] | Major | Untested |
| 15 | `COM-SHARE-0015` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh chia sẻ ngoài (external) / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0015] | Major | Untested |
| 16 | `COM-SHARE-0016` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh không nằm trong allowlist ('email') / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0016] | Major | Untested |
| 17 | `COM-SHARE-0017` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh không nằm trong allowlist ('email') / recipe chưa từng được share (0 lượt) [COM-SHARE-0017] | Major | Untested |
| 18 | `COM-SHARE-0018` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh không nằm trong allowlist ('email') / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0018] | Major | Untested |
| 19 | `COM-SHARE-0019` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh không nằm trong allowlist ('email') / tham số route recipeId=0 không hợp lệ [COM-SHARE-0019] | Major | Untested |
| 20 | `COM-SHARE-0020` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh không nằm trong allowlist ('email') / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0020] | Major | Untested |
| 21 | `COM-SHARE-0021` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / không truyền body (rỗng/mặc định) / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0021] | Major | Untested |
| 22 | `COM-SHARE-0022` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / không truyền body (rỗng/mặc định) / recipe chưa từng được share (0 lượt) [COM-SHARE-0022] | Major | Untested |
| 23 | `COM-SHARE-0023` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / không truyền body (rỗng/mặc định) / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0023] | Major | Untested |
| 24 | `COM-SHARE-0024` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / không truyền body (rỗng/mặc định) / tham số route recipeId=0 không hợp lệ [COM-SHARE-0024] | Major | Untested |
| 25 | `COM-SHARE-0025` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / không truyền body (rỗng/mặc định) / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0025] | Major | Untested |
| 26 | `COM-SHARE-0026` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh chia sẻ Facebook / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0026] | Major | Untested |
| 27 | `COM-SHARE-0027` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh chia sẻ Facebook / recipe chưa từng được share (0 lượt) [COM-SHARE-0027] | Major | Untested |
| 28 | `COM-SHARE-0028` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh chia sẻ Facebook / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0028] | Major | Untested |
| 29 | `COM-SHARE-0029` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh chia sẻ Facebook / tham số route recipeId=0 không hợp lệ [COM-SHARE-0029] | Major | Untested |
| 30 | `COM-SHARE-0030` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh chia sẻ Facebook / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0030] | Major | Untested |
| 31 | `COM-SHARE-0031` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh sao chép liên kết (link) / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0031] | Major | Untested |
| 32 | `COM-SHARE-0032` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh sao chép liên kết (link) / recipe chưa từng được share (0 lượt) [COM-SHARE-0032] | Major | Untested |
| 33 | `COM-SHARE-0033` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh sao chép liên kết (link) / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0033] | Major | Untested |
| 34 | `COM-SHARE-0034` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh sao chép liên kết (link) / tham số route recipeId=0 không hợp lệ [COM-SHARE-0034] | Major | Untested |
| 35 | `COM-SHARE-0035` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh sao chép liên kết (link) / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0035] | Major | Untested |
| 36 | `COM-SHARE-0036` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh chia sẻ ngoài (external) / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0036] | Major | Untested |
| 37 | `COM-SHARE-0037` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh chia sẻ ngoài (external) / recipe chưa từng được share (0 lượt) [COM-SHARE-0037] | Major | Untested |
| 38 | `COM-SHARE-0038` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh chia sẻ ngoài (external) / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0038] | Major | Untested |
| 39 | `COM-SHARE-0039` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh chia sẻ ngoài (external) / tham số route recipeId=0 không hợp lệ [COM-SHARE-0039] | Major | Untested |
| 40 | `COM-SHARE-0040` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh chia sẻ ngoài (external) / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0040] | Major | Untested |
| 41 | `COM-SHARE-0041` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh không nằm trong allowlist ('email') / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0041] | Major | Untested |
| 42 | `COM-SHARE-0042` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh không nằm trong allowlist ('email') / recipe chưa từng được share (0 lượt) [COM-SHARE-0042] | Major | Untested |
| 43 | `COM-SHARE-0043` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh không nằm trong allowlist ('email') / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0043] | Major | Untested |
| 44 | `COM-SHARE-0044` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh không nằm trong allowlist ('email') / tham số route recipeId=0 không hợp lệ [COM-SHARE-0044] | Major | Untested |
| 45 | `COM-SHARE-0045` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh không nằm trong allowlist ('email') / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0045] | Major | Untested |
| 46 | `COM-SHARE-0046` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / không truyền body (rỗng/mặc định) / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0046] | Major | Untested |
| 47 | `COM-SHARE-0047` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / không truyền body (rỗng/mặc định) / recipe chưa từng được share (0 lượt) [COM-SHARE-0047] | Major | Untested |
| 48 | `COM-SHARE-0048` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / không truyền body (rỗng/mặc định) / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0048] | Major | Untested |
| 49 | `COM-SHARE-0049` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / không truyền body (rỗng/mặc định) / tham số route recipeId=0 không hợp lệ [COM-SHARE-0049] | Major | Untested |
| 50 | `COM-SHARE-0050` | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / không truyền body (rỗng/mặc định) / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0050] | Major | Untested |
| 51 | `COM-SHARE-0051` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh chia sẻ Facebook / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0051] | Major | Untested |
| 52 | `COM-SHARE-0052` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh chia sẻ Facebook / recipe chưa từng được share (0 lượt) [COM-SHARE-0052] | Major | Untested |
| 53 | `COM-SHARE-0053` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh chia sẻ Facebook / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0053] | Major | Untested |
| 54 | `COM-SHARE-0054` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh chia sẻ Facebook / tham số route recipeId=0 không hợp lệ [COM-SHARE-0054] | Major | Untested |
| 55 | `COM-SHARE-0055` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh chia sẻ Facebook / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0055] | Major | Untested |
| 56 | `COM-SHARE-0056` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh sao chép liên kết (link) / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0056] | Major | Untested |
| 57 | `COM-SHARE-0057` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh sao chép liên kết (link) / recipe chưa từng được share (0 lượt) [COM-SHARE-0057] | Major | Untested |
| 58 | `COM-SHARE-0058` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh sao chép liên kết (link) / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0058] | Major | Untested |
| 59 | `COM-SHARE-0059` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh sao chép liên kết (link) / tham số route recipeId=0 không hợp lệ [COM-SHARE-0059] | Major | Untested |
| 60 | `COM-SHARE-0060` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh sao chép liên kết (link) / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0060] | Major | Untested |
| 61 | `COM-SHARE-0061` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh chia sẻ ngoài (external) / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0061] | Major | Untested |
| 62 | `COM-SHARE-0062` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh chia sẻ ngoài (external) / recipe chưa từng được share (0 lượt) [COM-SHARE-0062] | Major | Untested |
| 63 | `COM-SHARE-0063` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh chia sẻ ngoài (external) / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0063] | Major | Untested |
| 64 | `COM-SHARE-0064` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh chia sẻ ngoài (external) / tham số route recipeId=0 không hợp lệ [COM-SHARE-0064] | Major | Untested |
| 65 | `COM-SHARE-0065` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh chia sẻ ngoài (external) / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0065] | Major | Untested |
| 66 | `COM-SHARE-0066` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh không nằm trong allowlist ('email') / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0066] | Major | Untested |
| 67 | `COM-SHARE-0067` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh không nằm trong allowlist ('email') / recipe chưa từng được share (0 lượt) [COM-SHARE-0067] | Major | Untested |
| 68 | `COM-SHARE-0068` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh không nằm trong allowlist ('email') / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0068] | Major | Untested |
| 69 | `COM-SHARE-0069` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh không nằm trong allowlist ('email') / tham số route recipeId=0 không hợp lệ [COM-SHARE-0069] | Major | Untested |
| 70 | `COM-SHARE-0070` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh không nằm trong allowlist ('email') / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0070] | Major | Untested |
| 71 | `COM-SHARE-0071` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / không truyền body (rỗng/mặc định) / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0071] | Major | Untested |
| 72 | `COM-SHARE-0072` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / không truyền body (rỗng/mặc định) / recipe chưa từng được share (0 lượt) [COM-SHARE-0072] | Major | Untested |
| 73 | `COM-SHARE-0073` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / không truyền body (rỗng/mặc định) / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0073] | Major | Untested |
| 74 | `COM-SHARE-0074` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / không truyền body (rỗng/mặc định) / tham số route recipeId=0 không hợp lệ [COM-SHARE-0074] | Major | Untested |
| 75 | `COM-SHARE-0075` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / không truyền body (rỗng/mặc định) / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0075] | Major | Untested |
| 76 | `COM-SHARE-0076` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh chia sẻ Facebook / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0076] | Major | Untested |
| 77 | `COM-SHARE-0077` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh chia sẻ Facebook / recipe chưa từng được share (0 lượt) [COM-SHARE-0077] | Major | Untested |
| 78 | `COM-SHARE-0078` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh chia sẻ Facebook / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0078] | Major | Untested |
| 79 | `COM-SHARE-0079` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh chia sẻ Facebook / tham số route recipeId=0 không hợp lệ [COM-SHARE-0079] | Major | Untested |
| 80 | `COM-SHARE-0080` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh chia sẻ Facebook / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0080] | Major | Untested |
| 81 | `COM-SHARE-0081` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh sao chép liên kết (link) / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0081] | Major | Untested |
| 82 | `COM-SHARE-0082` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh sao chép liên kết (link) / recipe chưa từng được share (0 lượt) [COM-SHARE-0082] | Major | Untested |
| 83 | `COM-SHARE-0083` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh sao chép liên kết (link) / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0083] | Major | Untested |
| 84 | `COM-SHARE-0084` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh sao chép liên kết (link) / tham số route recipeId=0 không hợp lệ [COM-SHARE-0084] | Major | Untested |
| 85 | `COM-SHARE-0085` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh sao chép liên kết (link) / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0085] | Major | Untested |
| 86 | `COM-SHARE-0086` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh chia sẻ ngoài (external) / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0086] | Major | Untested |
| 87 | `COM-SHARE-0087` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh chia sẻ ngoài (external) / recipe chưa từng được share (0 lượt) [COM-SHARE-0087] | Major | Untested |
| 88 | `COM-SHARE-0088` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh chia sẻ ngoài (external) / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0088] | Major | Untested |
| 89 | `COM-SHARE-0089` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh chia sẻ ngoài (external) / tham số route recipeId=0 không hợp lệ [COM-SHARE-0089] | Major | Untested |
| 90 | `COM-SHARE-0090` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh chia sẻ ngoài (external) / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0090] | Major | Untested |
| 91 | `COM-SHARE-0091` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh không nằm trong allowlist ('email') / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0091] | Major | Untested |
| 92 | `COM-SHARE-0092` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh không nằm trong allowlist ('email') / recipe chưa từng được share (0 lượt) [COM-SHARE-0092] | Major | Untested |
| 93 | `COM-SHARE-0093` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh không nằm trong allowlist ('email') / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0093] | Major | Untested |
| 94 | `COM-SHARE-0094` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh không nằm trong allowlist ('email') / tham số route recipeId=0 không hợp lệ [COM-SHARE-0094] | Major | Untested |
| 95 | `COM-SHARE-0095` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh không nằm trong allowlist ('email') / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0095] | Major | Untested |
| 96 | `COM-SHARE-0096` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / không truyền body (rỗng/mặc định) / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0096] | Major | Untested |
| 97 | `COM-SHARE-0097` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / không truyền body (rỗng/mặc định) / recipe chưa từng được share (0 lượt) [COM-SHARE-0097] | Major | Untested |
| 98 | `COM-SHARE-0098` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / không truyền body (rỗng/mặc định) / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0098] | Major | Untested |
| 99 | `COM-SHARE-0099` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / không truyền body (rỗng/mặc định) / tham số route recipeId=0 không hợp lệ [COM-SHARE-0099] | Major | Untested |
| 100 | `COM-SHARE-0100` | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / không truyền body (rỗng/mặc định) / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0100] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. COM-SHARE-0001 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh chia sẻ Facebook / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0001 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh chia sẻ Facebook / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Guest / kênh chia sẻ Facebook / recipe có sẵn 10 lượt share lịch sử. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có baseline 10 shares. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'kênh chia sẻ Facebook': {"channel":"facebook"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe có sẵn 10 lượt share lịch sử'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"channel":"facebook"}. Fixture/precondition: RecipeId=501 có baseline 10 shares. Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/recipes/501/share ('kênh chia sẻ Facebook', 'recipe có sẵn 10 lượt share lịch sử'): trả HTTP 200/201, tăng tổng lượt share thêm +1 (tổng lượt chia sẻ phản ánh đúng baseline + lượt mới) và ghi đúng 1 bản ghi ShareLog + 1 sự kiện RecipeShared trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 2. COM-SHARE-0002 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh chia sẻ Facebook / recipe chưa từng được share (0 lượt) [COM-SHARE-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0002 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh chia sẻ Facebook / recipe chưa từng được share (0 lượt) [COM-SHARE-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Guest / kênh chia sẻ Facebook / recipe chưa từng được share (0 lượt). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 có baseline 0 shares. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'kênh chia sẻ Facebook': {"channel":"facebook"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe chưa từng được share (0 lượt)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"channel":"facebook"}. Fixture/precondition: RecipeId=502 có baseline 0 shares. Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/recipes/501/share ('kênh chia sẻ Facebook', 'recipe chưa từng được share (0 lượt)'): trả HTTP 200/201, tăng tổng lượt share thêm +1 (bộ đếm bắt đầu từ 0 và tăng đúng theo thao tác POST hợp lệ) và ghi đúng 1 bản ghi ShareLog + 1 sự kiện RecipeShared trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 3. COM-SHARE-0003 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh chia sẻ Facebook / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0003 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh chia sẻ Facebook / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Guest / kênh chia sẻ Facebook / gửi 2 yêu cầu liên tiếp từ cùng client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: thực hiện 2 request nối tiếp nhau trên cùng recipe. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'kênh chia sẻ Facebook': {"channel":"facebook"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi 2 yêu cầu liên tiếp từ cùng client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"channel":"facebook"}. Fixture/precondition: thực hiện 2 request nối tiếp nhau trên cùng recipe. Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/recipes/501/share ('kênh chia sẻ Facebook', 'gửi 2 yêu cầu liên tiếp từ cùng client'): trả HTTP 200/201, tăng tổng lượt share thêm +1 (POST hợp lệ cộng dồn từng lượt share; GET luôn giữ nguyên số đếm) và ghi đúng 1 bản ghi ShareLog + 1 sự kiện RecipeShared trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 4. COM-SHARE-0004 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh chia sẻ Facebook / tham số route recipeId=0 không hợp lệ [COM-SHARE-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0004 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh chia sẻ Facebook / tham số route recipeId=0 không hợp lệ [COM-SHARE-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Guest / kênh chia sẻ Facebook / tham số route recipeId=0 không hợp lệ. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL dùng recipeId=0 (/api/recipes/0/share hoặc /shares). 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'kênh chia sẻ Facebook': {"channel":"facebook"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'tham số route recipeId=0 không hợp lệ'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"channel":"facebook"}. Fixture/precondition: URL dùng recipeId=0 (/api/recipes/0/share hoặc /shares). Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Guest gọi POST trên recipeId=0 ('kênh chia sẻ Facebook'): trả HTTP 400 Bad Request Range validation; không ghi ShareLogs hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 5. COM-SHARE-0005 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh chia sẻ Facebook / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0005 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh chia sẻ Facebook / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Guest / kênh chia sẻ Facebook / đối chiếu không phát sinh side-effect khi chỉ đọc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: kiểm tra bảng ShareLogs và CommunityOutboxMessages trước & sau request. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'kênh chia sẻ Facebook': {"channel":"facebook"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đối chiếu không phát sinh side-effect khi chỉ đọc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"channel":"facebook"}. Fixture/precondition: kiểm tra bảng ShareLogs và CommunityOutboxMessages trước & sau request. Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/recipes/501/share ('kênh chia sẻ Facebook', 'đối chiếu không phát sinh side-effect khi chỉ đọc'): trả HTTP 200/201, tăng tổng lượt share thêm +1 (GET tuyệt đối không ghi log/outbox; POST hợp lệ ghi đúng 1 log + 1 RecipeShared event) và ghi đúng 1 bản ghi ShareLog + 1 sự kiện RecipeShared trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 6. COM-SHARE-0006 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh sao chép liên kết (link) / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0006 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh sao chép liên kết (link) / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Guest / kênh sao chép liên kết (link) / recipe có sẵn 10 lượt share lịch sử. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có baseline 10 shares. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'kênh sao chép liên kết (link)': {"channel":"link"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe có sẵn 10 lượt share lịch sử'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"channel":"link"}. Fixture/precondition: RecipeId=501 có baseline 10 shares. Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/recipes/501/share ('kênh sao chép liên kết (link)', 'recipe có sẵn 10 lượt share lịch sử'): trả HTTP 200/201, tăng tổng lượt share thêm +1 (tổng lượt chia sẻ phản ánh đúng baseline + lượt mới) và ghi đúng 1 bản ghi ShareLog + 1 sự kiện RecipeShared trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 7. COM-SHARE-0007 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh sao chép liên kết (link) / recipe chưa từng được share (0 lượt) [COM-SHARE-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0007 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh sao chép liên kết (link) / recipe chưa từng được share (0 lượt) [COM-SHARE-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Guest / kênh sao chép liên kết (link) / recipe chưa từng được share (0 lượt). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 có baseline 0 shares. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'kênh sao chép liên kết (link)': {"channel":"link"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe chưa từng được share (0 lượt)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"channel":"link"}. Fixture/precondition: RecipeId=502 có baseline 0 shares. Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/recipes/501/share ('kênh sao chép liên kết (link)', 'recipe chưa từng được share (0 lượt)'): trả HTTP 200/201, tăng tổng lượt share thêm +1 (bộ đếm bắt đầu từ 0 và tăng đúng theo thao tác POST hợp lệ) và ghi đúng 1 bản ghi ShareLog + 1 sự kiện RecipeShared trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 8. COM-SHARE-0008 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh sao chép liên kết (link) / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0008 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh sao chép liên kết (link) / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Guest / kênh sao chép liên kết (link) / gửi 2 yêu cầu liên tiếp từ cùng client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: thực hiện 2 request nối tiếp nhau trên cùng recipe. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'kênh sao chép liên kết (link)': {"channel":"link"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi 2 yêu cầu liên tiếp từ cùng client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"channel":"link"}. Fixture/precondition: thực hiện 2 request nối tiếp nhau trên cùng recipe. Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/recipes/501/share ('kênh sao chép liên kết (link)', 'gửi 2 yêu cầu liên tiếp từ cùng client'): trả HTTP 200/201, tăng tổng lượt share thêm +1 (POST hợp lệ cộng dồn từng lượt share; GET luôn giữ nguyên số đếm) và ghi đúng 1 bản ghi ShareLog + 1 sự kiện RecipeShared trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 9. COM-SHARE-0009 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh sao chép liên kết (link) / tham số route recipeId=0 không hợp lệ [COM-SHARE-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0009 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh sao chép liên kết (link) / tham số route recipeId=0 không hợp lệ [COM-SHARE-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Guest / kênh sao chép liên kết (link) / tham số route recipeId=0 không hợp lệ. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL dùng recipeId=0 (/api/recipes/0/share hoặc /shares). 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'kênh sao chép liên kết (link)': {"channel":"link"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'tham số route recipeId=0 không hợp lệ'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"channel":"link"}. Fixture/precondition: URL dùng recipeId=0 (/api/recipes/0/share hoặc /shares). Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Guest gọi POST trên recipeId=0 ('kênh sao chép liên kết (link)'): trả HTTP 400 Bad Request Range validation; không ghi ShareLogs hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 10. COM-SHARE-0010 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh sao chép liên kết (link) / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0010 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh sao chép liên kết (link) / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Guest / kênh sao chép liên kết (link) / đối chiếu không phát sinh side-effect khi chỉ đọc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: kiểm tra bảng ShareLogs và CommunityOutboxMessages trước & sau request. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'kênh sao chép liên kết (link)': {"channel":"link"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đối chiếu không phát sinh side-effect khi chỉ đọc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"channel":"link"}. Fixture/precondition: kiểm tra bảng ShareLogs và CommunityOutboxMessages trước & sau request. Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/recipes/501/share ('kênh sao chép liên kết (link)', 'đối chiếu không phát sinh side-effect khi chỉ đọc'): trả HTTP 200/201, tăng tổng lượt share thêm +1 (GET tuyệt đối không ghi log/outbox; POST hợp lệ ghi đúng 1 log + 1 RecipeShared event) và ghi đúng 1 bản ghi ShareLog + 1 sự kiện RecipeShared trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 11. COM-SHARE-0011 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh chia sẻ ngoài (external) / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0011 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh chia sẻ ngoài (external) / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Guest / kênh chia sẻ ngoài (external) / recipe có sẵn 10 lượt share lịch sử. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có baseline 10 shares. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'kênh chia sẻ ngoài (external)': {"channel":"external"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe có sẵn 10 lượt share lịch sử'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"channel":"external"}. Fixture/precondition: RecipeId=501 có baseline 10 shares. Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/recipes/501/share ('kênh chia sẻ ngoài (external)', 'recipe có sẵn 10 lượt share lịch sử'): trả HTTP 200/201, tăng tổng lượt share thêm +1 (tổng lượt chia sẻ phản ánh đúng baseline + lượt mới) và ghi đúng 1 bản ghi ShareLog + 1 sự kiện RecipeShared trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 12. COM-SHARE-0012 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh chia sẻ ngoài (external) / recipe chưa từng được share (0 lượt) [COM-SHARE-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0012 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh chia sẻ ngoài (external) / recipe chưa từng được share (0 lượt) [COM-SHARE-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Guest / kênh chia sẻ ngoài (external) / recipe chưa từng được share (0 lượt). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 có baseline 0 shares. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'kênh chia sẻ ngoài (external)': {"channel":"external"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe chưa từng được share (0 lượt)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"channel":"external"}. Fixture/precondition: RecipeId=502 có baseline 0 shares. Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/recipes/501/share ('kênh chia sẻ ngoài (external)', 'recipe chưa từng được share (0 lượt)'): trả HTTP 200/201, tăng tổng lượt share thêm +1 (bộ đếm bắt đầu từ 0 và tăng đúng theo thao tác POST hợp lệ) và ghi đúng 1 bản ghi ShareLog + 1 sự kiện RecipeShared trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 13. COM-SHARE-0013 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh chia sẻ ngoài (external) / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0013 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh chia sẻ ngoài (external) / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Guest / kênh chia sẻ ngoài (external) / gửi 2 yêu cầu liên tiếp từ cùng client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: thực hiện 2 request nối tiếp nhau trên cùng recipe. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'kênh chia sẻ ngoài (external)': {"channel":"external"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi 2 yêu cầu liên tiếp từ cùng client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"channel":"external"}. Fixture/precondition: thực hiện 2 request nối tiếp nhau trên cùng recipe. Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/recipes/501/share ('kênh chia sẻ ngoài (external)', 'gửi 2 yêu cầu liên tiếp từ cùng client'): trả HTTP 200/201, tăng tổng lượt share thêm +1 (POST hợp lệ cộng dồn từng lượt share; GET luôn giữ nguyên số đếm) và ghi đúng 1 bản ghi ShareLog + 1 sự kiện RecipeShared trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 14. COM-SHARE-0014 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh chia sẻ ngoài (external) / tham số route recipeId=0 không hợp lệ [COM-SHARE-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0014 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh chia sẻ ngoài (external) / tham số route recipeId=0 không hợp lệ [COM-SHARE-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Guest / kênh chia sẻ ngoài (external) / tham số route recipeId=0 không hợp lệ. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL dùng recipeId=0 (/api/recipes/0/share hoặc /shares). 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'kênh chia sẻ ngoài (external)': {"channel":"external"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'tham số route recipeId=0 không hợp lệ'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"channel":"external"}. Fixture/precondition: URL dùng recipeId=0 (/api/recipes/0/share hoặc /shares). Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Guest gọi POST trên recipeId=0 ('kênh chia sẻ ngoài (external)'): trả HTTP 400 Bad Request Range validation; không ghi ShareLogs hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 15. COM-SHARE-0015 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh chia sẻ ngoài (external) / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0015 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh chia sẻ ngoài (external) / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Guest / kênh chia sẻ ngoài (external) / đối chiếu không phát sinh side-effect khi chỉ đọc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: kiểm tra bảng ShareLogs và CommunityOutboxMessages trước & sau request. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'kênh chia sẻ ngoài (external)': {"channel":"external"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đối chiếu không phát sinh side-effect khi chỉ đọc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"channel":"external"}. Fixture/precondition: kiểm tra bảng ShareLogs và CommunityOutboxMessages trước & sau request. Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/recipes/501/share ('kênh chia sẻ ngoài (external)', 'đối chiếu không phát sinh side-effect khi chỉ đọc'): trả HTTP 200/201, tăng tổng lượt share thêm +1 (GET tuyệt đối không ghi log/outbox; POST hợp lệ ghi đúng 1 log + 1 RecipeShared event) và ghi đúng 1 bản ghi ShareLog + 1 sự kiện RecipeShared trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 16. COM-SHARE-0016 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh không nằm trong allowlist ('email') / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0016 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh không nằm trong allowlist ('email') / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Guest / kênh không nằm trong allowlist ('email') / recipe có sẵn 10 lượt share lịch sử. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có baseline 10 shares. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'kênh không nằm trong allowlist ('email')': {"channel":"email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe có sẵn 10 lượt share lịch sử'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"channel":"email"}. Fixture/precondition: RecipeId=501 có baseline 10 shares. Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/recipes/501/share với channel='email' ('recipe có sẵn 10 lượt share lịch sử'): trả HTTP 400 Bad Request do channel ngoài allowlist; tổng số share và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 17. COM-SHARE-0017 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh không nằm trong allowlist ('email') / recipe chưa từng được share (0 lượt) [COM-SHARE-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0017 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh không nằm trong allowlist ('email') / recipe chưa từng được share (0 lượt) [COM-SHARE-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Guest / kênh không nằm trong allowlist ('email') / recipe chưa từng được share (0 lượt). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 có baseline 0 shares. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'kênh không nằm trong allowlist ('email')': {"channel":"email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe chưa từng được share (0 lượt)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"channel":"email"}. Fixture/precondition: RecipeId=502 có baseline 0 shares. Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/recipes/501/share với channel='email' ('recipe chưa từng được share (0 lượt)'): trả HTTP 400 Bad Request do channel ngoài allowlist; tổng số share và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 18. COM-SHARE-0018 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh không nằm trong allowlist ('email') / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0018 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh không nằm trong allowlist ('email') / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Guest / kênh không nằm trong allowlist ('email') / gửi 2 yêu cầu liên tiếp từ cùng client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: thực hiện 2 request nối tiếp nhau trên cùng recipe. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'kênh không nằm trong allowlist ('email')': {"channel":"email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi 2 yêu cầu liên tiếp từ cùng client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"channel":"email"}. Fixture/precondition: thực hiện 2 request nối tiếp nhau trên cùng recipe. Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/recipes/501/share với channel='email' ('gửi 2 yêu cầu liên tiếp từ cùng client'): trả HTTP 400 Bad Request do channel ngoài allowlist; tổng số share và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 19. COM-SHARE-0019 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh không nằm trong allowlist ('email') / tham số route recipeId=0 không hợp lệ [COM-SHARE-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0019 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh không nằm trong allowlist ('email') / tham số route recipeId=0 không hợp lệ [COM-SHARE-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Guest / kênh không nằm trong allowlist ('email') / tham số route recipeId=0 không hợp lệ. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL dùng recipeId=0 (/api/recipes/0/share hoặc /shares). 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'kênh không nằm trong allowlist ('email')': {"channel":"email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'tham số route recipeId=0 không hợp lệ'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"channel":"email"}. Fixture/precondition: URL dùng recipeId=0 (/api/recipes/0/share hoặc /shares). Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Guest gọi POST trên recipeId=0 ('kênh không nằm trong allowlist ('email')'): trả HTTP 400 Bad Request Range validation; không ghi ShareLogs hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 20. COM-SHARE-0020 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh không nằm trong allowlist ('email') / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0020 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / kênh không nằm trong allowlist ('email') / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Guest / kênh không nằm trong allowlist ('email') / đối chiếu không phát sinh side-effect khi chỉ đọc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: kiểm tra bảng ShareLogs và CommunityOutboxMessages trước & sau request. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'kênh không nằm trong allowlist ('email')': {"channel":"email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đối chiếu không phát sinh side-effect khi chỉ đọc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"channel":"email"}. Fixture/precondition: kiểm tra bảng ShareLogs và CommunityOutboxMessages trước & sau request. Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/recipes/501/share với channel='email' ('đối chiếu không phát sinh side-effect khi chỉ đọc'): trả HTTP 400 Bad Request do channel ngoài allowlist; tổng số share và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 21. COM-SHARE-0021 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / không truyền body (rỗng/mặc định) / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0021 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / không truyền body (rỗng/mặc định) / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Guest / không truyền body (rỗng/mặc định) / recipe có sẵn 10 lượt share lịch sử. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có baseline 10 shares. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'không truyền body (rỗng/mặc định)': no JSON body. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe có sẵn 10 lượt share lịch sử'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: no JSON body. Fixture/precondition: RecipeId=501 có baseline 10 shares. Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/recipes/501/share ('không truyền body (rỗng/mặc định)', 'recipe có sẵn 10 lượt share lịch sử'): trả HTTP 200/201, tăng tổng lượt share thêm +1 (tổng lượt chia sẻ phản ánh đúng baseline + lượt mới) và ghi đúng 1 bản ghi ShareLog + 1 sự kiện RecipeShared trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 22. COM-SHARE-0022 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / không truyền body (rỗng/mặc định) / recipe chưa từng được share (0 lượt) [COM-SHARE-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0022 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / không truyền body (rỗng/mặc định) / recipe chưa từng được share (0 lượt) [COM-SHARE-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Guest / không truyền body (rỗng/mặc định) / recipe chưa từng được share (0 lượt). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 có baseline 0 shares. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'không truyền body (rỗng/mặc định)': no JSON body. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe chưa từng được share (0 lượt)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: no JSON body. Fixture/precondition: RecipeId=502 có baseline 0 shares. Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/recipes/501/share ('không truyền body (rỗng/mặc định)', 'recipe chưa từng được share (0 lượt)'): trả HTTP 200/201, tăng tổng lượt share thêm +1 (bộ đếm bắt đầu từ 0 và tăng đúng theo thao tác POST hợp lệ) và ghi đúng 1 bản ghi ShareLog + 1 sự kiện RecipeShared trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 23. COM-SHARE-0023 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / không truyền body (rỗng/mặc định) / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0023 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / không truyền body (rỗng/mặc định) / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Guest / không truyền body (rỗng/mặc định) / gửi 2 yêu cầu liên tiếp từ cùng client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: thực hiện 2 request nối tiếp nhau trên cùng recipe. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'không truyền body (rỗng/mặc định)': no JSON body. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi 2 yêu cầu liên tiếp từ cùng client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: no JSON body. Fixture/precondition: thực hiện 2 request nối tiếp nhau trên cùng recipe. Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/recipes/501/share ('không truyền body (rỗng/mặc định)', 'gửi 2 yêu cầu liên tiếp từ cùng client'): trả HTTP 200/201, tăng tổng lượt share thêm +1 (POST hợp lệ cộng dồn từng lượt share; GET luôn giữ nguyên số đếm) và ghi đúng 1 bản ghi ShareLog + 1 sự kiện RecipeShared trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 24. COM-SHARE-0024 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / không truyền body (rỗng/mặc định) / tham số route recipeId=0 không hợp lệ [COM-SHARE-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0024 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / không truyền body (rỗng/mặc định) / tham số route recipeId=0 không hợp lệ [COM-SHARE-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Guest / không truyền body (rỗng/mặc định) / tham số route recipeId=0 không hợp lệ. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL dùng recipeId=0 (/api/recipes/0/share hoặc /shares). 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'không truyền body (rỗng/mặc định)': no JSON body. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'tham số route recipeId=0 không hợp lệ'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: no JSON body. Fixture/precondition: URL dùng recipeId=0 (/api/recipes/0/share hoặc /shares). Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Guest gọi POST trên recipeId=0 ('không truyền body (rỗng/mặc định)'): trả HTTP 400 Bad Request Range validation; không ghi ShareLogs hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 25. COM-SHARE-0025 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / không truyền body (rỗng/mặc định) / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0025 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Guest / không truyền body (rỗng/mặc định) / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Guest / không truyền body (rỗng/mặc định) / đối chiếu không phát sinh side-effect khi chỉ đọc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: kiểm tra bảng ShareLogs và CommunityOutboxMessages trước & sau request. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'không truyền body (rỗng/mặc định)': no JSON body. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đối chiếu không phát sinh side-effect khi chỉ đọc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: no JSON body. Fixture/precondition: kiểm tra bảng ShareLogs và CommunityOutboxMessages trước & sau request. Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/recipes/501/share ('không truyền body (rỗng/mặc định)', 'đối chiếu không phát sinh side-effect khi chỉ đọc'): trả HTTP 200/201, tăng tổng lượt share thêm +1 (GET tuyệt đối không ghi log/outbox; POST hợp lệ ghi đúng 1 log + 1 RecipeShared event) và ghi đúng 1 bản ghi ShareLog + 1 sự kiện RecipeShared trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 26. COM-SHARE-0026 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh chia sẻ Facebook / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0026 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh chia sẻ Facebook / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Member còn hạn / kênh chia sẻ Facebook / recipe có sẵn 10 lượt share lịch sử. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có baseline 10 shares. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'kênh chia sẻ Facebook': {"channel":"facebook"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe có sẵn 10 lượt share lịch sử'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"channel":"facebook"}. Fixture/precondition: RecipeId=501 có baseline 10 shares. Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/recipes/501/share ('kênh chia sẻ Facebook', 'recipe có sẵn 10 lượt share lịch sử'): trả HTTP 200/201, tăng tổng lượt share thêm +1 (tổng lượt chia sẻ phản ánh đúng baseline + lượt mới) và ghi đúng 1 bản ghi ShareLog + 1 sự kiện RecipeShared trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 27. COM-SHARE-0027 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh chia sẻ Facebook / recipe chưa từng được share (0 lượt) [COM-SHARE-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0027 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh chia sẻ Facebook / recipe chưa từng được share (0 lượt) [COM-SHARE-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Member còn hạn / kênh chia sẻ Facebook / recipe chưa từng được share (0 lượt). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 có baseline 0 shares. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'kênh chia sẻ Facebook': {"channel":"facebook"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe chưa từng được share (0 lượt)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"channel":"facebook"}. Fixture/precondition: RecipeId=502 có baseline 0 shares. Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/recipes/501/share ('kênh chia sẻ Facebook', 'recipe chưa từng được share (0 lượt)'): trả HTTP 200/201, tăng tổng lượt share thêm +1 (bộ đếm bắt đầu từ 0 và tăng đúng theo thao tác POST hợp lệ) và ghi đúng 1 bản ghi ShareLog + 1 sự kiện RecipeShared trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 28. COM-SHARE-0028 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh chia sẻ Facebook / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0028 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh chia sẻ Facebook / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Member còn hạn / kênh chia sẻ Facebook / gửi 2 yêu cầu liên tiếp từ cùng client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: thực hiện 2 request nối tiếp nhau trên cùng recipe. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'kênh chia sẻ Facebook': {"channel":"facebook"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi 2 yêu cầu liên tiếp từ cùng client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"channel":"facebook"}. Fixture/precondition: thực hiện 2 request nối tiếp nhau trên cùng recipe. Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/recipes/501/share ('kênh chia sẻ Facebook', 'gửi 2 yêu cầu liên tiếp từ cùng client'): trả HTTP 200/201, tăng tổng lượt share thêm +1 (POST hợp lệ cộng dồn từng lượt share; GET luôn giữ nguyên số đếm) và ghi đúng 1 bản ghi ShareLog + 1 sự kiện RecipeShared trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 29. COM-SHARE-0029 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh chia sẻ Facebook / tham số route recipeId=0 không hợp lệ [COM-SHARE-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0029 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh chia sẻ Facebook / tham số route recipeId=0 không hợp lệ [COM-SHARE-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Member còn hạn / kênh chia sẻ Facebook / tham số route recipeId=0 không hợp lệ. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL dùng recipeId=0 (/api/recipes/0/share hoặc /shares). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'kênh chia sẻ Facebook': {"channel":"facebook"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'tham số route recipeId=0 không hợp lệ'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"channel":"facebook"}. Fixture/precondition: URL dùng recipeId=0 (/api/recipes/0/share hoặc /shares). Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST trên recipeId=0 ('kênh chia sẻ Facebook'): trả HTTP 400 Bad Request Range validation; không ghi ShareLogs hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 30. COM-SHARE-0030 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh chia sẻ Facebook / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0030 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh chia sẻ Facebook / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Member còn hạn / kênh chia sẻ Facebook / đối chiếu không phát sinh side-effect khi chỉ đọc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: kiểm tra bảng ShareLogs và CommunityOutboxMessages trước & sau request. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'kênh chia sẻ Facebook': {"channel":"facebook"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đối chiếu không phát sinh side-effect khi chỉ đọc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"channel":"facebook"}. Fixture/precondition: kiểm tra bảng ShareLogs và CommunityOutboxMessages trước & sau request. Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/recipes/501/share ('kênh chia sẻ Facebook', 'đối chiếu không phát sinh side-effect khi chỉ đọc'): trả HTTP 200/201, tăng tổng lượt share thêm +1 (GET tuyệt đối không ghi log/outbox; POST hợp lệ ghi đúng 1 log + 1 RecipeShared event) và ghi đúng 1 bản ghi ShareLog + 1 sự kiện RecipeShared trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 31. COM-SHARE-0031 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh sao chép liên kết (link) / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0031 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh sao chép liên kết (link) / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Member còn hạn / kênh sao chép liên kết (link) / recipe có sẵn 10 lượt share lịch sử. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có baseline 10 shares. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'kênh sao chép liên kết (link)': {"channel":"link"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe có sẵn 10 lượt share lịch sử'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"channel":"link"}. Fixture/precondition: RecipeId=501 có baseline 10 shares. Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/recipes/501/share ('kênh sao chép liên kết (link)', 'recipe có sẵn 10 lượt share lịch sử'): trả HTTP 200/201, tăng tổng lượt share thêm +1 (tổng lượt chia sẻ phản ánh đúng baseline + lượt mới) và ghi đúng 1 bản ghi ShareLog + 1 sự kiện RecipeShared trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 32. COM-SHARE-0032 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh sao chép liên kết (link) / recipe chưa từng được share (0 lượt) [COM-SHARE-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0032 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh sao chép liên kết (link) / recipe chưa từng được share (0 lượt) [COM-SHARE-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Member còn hạn / kênh sao chép liên kết (link) / recipe chưa từng được share (0 lượt). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 có baseline 0 shares. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'kênh sao chép liên kết (link)': {"channel":"link"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe chưa từng được share (0 lượt)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"channel":"link"}. Fixture/precondition: RecipeId=502 có baseline 0 shares. Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/recipes/501/share ('kênh sao chép liên kết (link)', 'recipe chưa từng được share (0 lượt)'): trả HTTP 200/201, tăng tổng lượt share thêm +1 (bộ đếm bắt đầu từ 0 và tăng đúng theo thao tác POST hợp lệ) và ghi đúng 1 bản ghi ShareLog + 1 sự kiện RecipeShared trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 33. COM-SHARE-0033 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh sao chép liên kết (link) / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0033 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh sao chép liên kết (link) / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Member còn hạn / kênh sao chép liên kết (link) / gửi 2 yêu cầu liên tiếp từ cùng client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: thực hiện 2 request nối tiếp nhau trên cùng recipe. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'kênh sao chép liên kết (link)': {"channel":"link"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi 2 yêu cầu liên tiếp từ cùng client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"channel":"link"}. Fixture/precondition: thực hiện 2 request nối tiếp nhau trên cùng recipe. Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/recipes/501/share ('kênh sao chép liên kết (link)', 'gửi 2 yêu cầu liên tiếp từ cùng client'): trả HTTP 200/201, tăng tổng lượt share thêm +1 (POST hợp lệ cộng dồn từng lượt share; GET luôn giữ nguyên số đếm) và ghi đúng 1 bản ghi ShareLog + 1 sự kiện RecipeShared trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 34. COM-SHARE-0034 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh sao chép liên kết (link) / tham số route recipeId=0 không hợp lệ [COM-SHARE-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0034 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh sao chép liên kết (link) / tham số route recipeId=0 không hợp lệ [COM-SHARE-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Member còn hạn / kênh sao chép liên kết (link) / tham số route recipeId=0 không hợp lệ. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL dùng recipeId=0 (/api/recipes/0/share hoặc /shares). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'kênh sao chép liên kết (link)': {"channel":"link"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'tham số route recipeId=0 không hợp lệ'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"channel":"link"}. Fixture/precondition: URL dùng recipeId=0 (/api/recipes/0/share hoặc /shares). Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST trên recipeId=0 ('kênh sao chép liên kết (link)'): trả HTTP 400 Bad Request Range validation; không ghi ShareLogs hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 35. COM-SHARE-0035 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh sao chép liên kết (link) / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0035 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh sao chép liên kết (link) / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Member còn hạn / kênh sao chép liên kết (link) / đối chiếu không phát sinh side-effect khi chỉ đọc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: kiểm tra bảng ShareLogs và CommunityOutboxMessages trước & sau request. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'kênh sao chép liên kết (link)': {"channel":"link"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đối chiếu không phát sinh side-effect khi chỉ đọc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"channel":"link"}. Fixture/precondition: kiểm tra bảng ShareLogs và CommunityOutboxMessages trước & sau request. Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/recipes/501/share ('kênh sao chép liên kết (link)', 'đối chiếu không phát sinh side-effect khi chỉ đọc'): trả HTTP 200/201, tăng tổng lượt share thêm +1 (GET tuyệt đối không ghi log/outbox; POST hợp lệ ghi đúng 1 log + 1 RecipeShared event) và ghi đúng 1 bản ghi ShareLog + 1 sự kiện RecipeShared trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 36. COM-SHARE-0036 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh chia sẻ ngoài (external) / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0036 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh chia sẻ ngoài (external) / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Member còn hạn / kênh chia sẻ ngoài (external) / recipe có sẵn 10 lượt share lịch sử. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có baseline 10 shares. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'kênh chia sẻ ngoài (external)': {"channel":"external"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe có sẵn 10 lượt share lịch sử'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"channel":"external"}. Fixture/precondition: RecipeId=501 có baseline 10 shares. Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/recipes/501/share ('kênh chia sẻ ngoài (external)', 'recipe có sẵn 10 lượt share lịch sử'): trả HTTP 200/201, tăng tổng lượt share thêm +1 (tổng lượt chia sẻ phản ánh đúng baseline + lượt mới) và ghi đúng 1 bản ghi ShareLog + 1 sự kiện RecipeShared trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 37. COM-SHARE-0037 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh chia sẻ ngoài (external) / recipe chưa từng được share (0 lượt) [COM-SHARE-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0037 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh chia sẻ ngoài (external) / recipe chưa từng được share (0 lượt) [COM-SHARE-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Member còn hạn / kênh chia sẻ ngoài (external) / recipe chưa từng được share (0 lượt). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 có baseline 0 shares. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'kênh chia sẻ ngoài (external)': {"channel":"external"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe chưa từng được share (0 lượt)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"channel":"external"}. Fixture/precondition: RecipeId=502 có baseline 0 shares. Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/recipes/501/share ('kênh chia sẻ ngoài (external)', 'recipe chưa từng được share (0 lượt)'): trả HTTP 200/201, tăng tổng lượt share thêm +1 (bộ đếm bắt đầu từ 0 và tăng đúng theo thao tác POST hợp lệ) và ghi đúng 1 bản ghi ShareLog + 1 sự kiện RecipeShared trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 38. COM-SHARE-0038 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh chia sẻ ngoài (external) / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0038 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh chia sẻ ngoài (external) / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Member còn hạn / kênh chia sẻ ngoài (external) / gửi 2 yêu cầu liên tiếp từ cùng client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: thực hiện 2 request nối tiếp nhau trên cùng recipe. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'kênh chia sẻ ngoài (external)': {"channel":"external"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi 2 yêu cầu liên tiếp từ cùng client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"channel":"external"}. Fixture/precondition: thực hiện 2 request nối tiếp nhau trên cùng recipe. Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/recipes/501/share ('kênh chia sẻ ngoài (external)', 'gửi 2 yêu cầu liên tiếp từ cùng client'): trả HTTP 200/201, tăng tổng lượt share thêm +1 (POST hợp lệ cộng dồn từng lượt share; GET luôn giữ nguyên số đếm) và ghi đúng 1 bản ghi ShareLog + 1 sự kiện RecipeShared trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 39. COM-SHARE-0039 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh chia sẻ ngoài (external) / tham số route recipeId=0 không hợp lệ [COM-SHARE-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0039 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh chia sẻ ngoài (external) / tham số route recipeId=0 không hợp lệ [COM-SHARE-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Member còn hạn / kênh chia sẻ ngoài (external) / tham số route recipeId=0 không hợp lệ. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL dùng recipeId=0 (/api/recipes/0/share hoặc /shares). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'kênh chia sẻ ngoài (external)': {"channel":"external"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'tham số route recipeId=0 không hợp lệ'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"channel":"external"}. Fixture/precondition: URL dùng recipeId=0 (/api/recipes/0/share hoặc /shares). Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST trên recipeId=0 ('kênh chia sẻ ngoài (external)'): trả HTTP 400 Bad Request Range validation; không ghi ShareLogs hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 40. COM-SHARE-0040 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh chia sẻ ngoài (external) / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0040 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh chia sẻ ngoài (external) / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Member còn hạn / kênh chia sẻ ngoài (external) / đối chiếu không phát sinh side-effect khi chỉ đọc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: kiểm tra bảng ShareLogs và CommunityOutboxMessages trước & sau request. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'kênh chia sẻ ngoài (external)': {"channel":"external"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đối chiếu không phát sinh side-effect khi chỉ đọc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"channel":"external"}. Fixture/precondition: kiểm tra bảng ShareLogs và CommunityOutboxMessages trước & sau request. Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/recipes/501/share ('kênh chia sẻ ngoài (external)', 'đối chiếu không phát sinh side-effect khi chỉ đọc'): trả HTTP 200/201, tăng tổng lượt share thêm +1 (GET tuyệt đối không ghi log/outbox; POST hợp lệ ghi đúng 1 log + 1 RecipeShared event) và ghi đúng 1 bản ghi ShareLog + 1 sự kiện RecipeShared trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 41. COM-SHARE-0041 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh không nằm trong allowlist ('email') / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0041 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh không nằm trong allowlist ('email') / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Member còn hạn / kênh không nằm trong allowlist ('email') / recipe có sẵn 10 lượt share lịch sử. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có baseline 10 shares. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'kênh không nằm trong allowlist ('email')': {"channel":"email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe có sẵn 10 lượt share lịch sử'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"channel":"email"}. Fixture/precondition: RecipeId=501 có baseline 10 shares. Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/recipes/501/share với channel='email' ('recipe có sẵn 10 lượt share lịch sử'): trả HTTP 400 Bad Request do channel ngoài allowlist; tổng số share và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 42. COM-SHARE-0042 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh không nằm trong allowlist ('email') / recipe chưa từng được share (0 lượt) [COM-SHARE-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0042 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh không nằm trong allowlist ('email') / recipe chưa từng được share (0 lượt) [COM-SHARE-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Member còn hạn / kênh không nằm trong allowlist ('email') / recipe chưa từng được share (0 lượt). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 có baseline 0 shares. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'kênh không nằm trong allowlist ('email')': {"channel":"email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe chưa từng được share (0 lượt)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"channel":"email"}. Fixture/precondition: RecipeId=502 có baseline 0 shares. Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/recipes/501/share với channel='email' ('recipe chưa từng được share (0 lượt)'): trả HTTP 400 Bad Request do channel ngoài allowlist; tổng số share và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 43. COM-SHARE-0043 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh không nằm trong allowlist ('email') / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0043 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh không nằm trong allowlist ('email') / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Member còn hạn / kênh không nằm trong allowlist ('email') / gửi 2 yêu cầu liên tiếp từ cùng client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: thực hiện 2 request nối tiếp nhau trên cùng recipe. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'kênh không nằm trong allowlist ('email')': {"channel":"email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi 2 yêu cầu liên tiếp từ cùng client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"channel":"email"}. Fixture/precondition: thực hiện 2 request nối tiếp nhau trên cùng recipe. Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/recipes/501/share với channel='email' ('gửi 2 yêu cầu liên tiếp từ cùng client'): trả HTTP 400 Bad Request do channel ngoài allowlist; tổng số share và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 44. COM-SHARE-0044 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh không nằm trong allowlist ('email') / tham số route recipeId=0 không hợp lệ [COM-SHARE-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0044 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh không nằm trong allowlist ('email') / tham số route recipeId=0 không hợp lệ [COM-SHARE-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Member còn hạn / kênh không nằm trong allowlist ('email') / tham số route recipeId=0 không hợp lệ. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL dùng recipeId=0 (/api/recipes/0/share hoặc /shares). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'kênh không nằm trong allowlist ('email')': {"channel":"email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'tham số route recipeId=0 không hợp lệ'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"channel":"email"}. Fixture/precondition: URL dùng recipeId=0 (/api/recipes/0/share hoặc /shares). Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST trên recipeId=0 ('kênh không nằm trong allowlist ('email')'): trả HTTP 400 Bad Request Range validation; không ghi ShareLogs hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 45. COM-SHARE-0045 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh không nằm trong allowlist ('email') / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0045 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / kênh không nằm trong allowlist ('email') / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Member còn hạn / kênh không nằm trong allowlist ('email') / đối chiếu không phát sinh side-effect khi chỉ đọc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: kiểm tra bảng ShareLogs và CommunityOutboxMessages trước & sau request. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'kênh không nằm trong allowlist ('email')': {"channel":"email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đối chiếu không phát sinh side-effect khi chỉ đọc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"channel":"email"}. Fixture/precondition: kiểm tra bảng ShareLogs và CommunityOutboxMessages trước & sau request. Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/recipes/501/share với channel='email' ('đối chiếu không phát sinh side-effect khi chỉ đọc'): trả HTTP 400 Bad Request do channel ngoài allowlist; tổng số share và Outbox không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 46. COM-SHARE-0046 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / không truyền body (rỗng/mặc định) / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0046 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / không truyền body (rỗng/mặc định) / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Member còn hạn / không truyền body (rỗng/mặc định) / recipe có sẵn 10 lượt share lịch sử. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có baseline 10 shares. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'không truyền body (rỗng/mặc định)': no JSON body. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe có sẵn 10 lượt share lịch sử'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: no JSON body. Fixture/precondition: RecipeId=501 có baseline 10 shares. Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/recipes/501/share ('không truyền body (rỗng/mặc định)', 'recipe có sẵn 10 lượt share lịch sử'): trả HTTP 200/201, tăng tổng lượt share thêm +1 (tổng lượt chia sẻ phản ánh đúng baseline + lượt mới) và ghi đúng 1 bản ghi ShareLog + 1 sự kiện RecipeShared trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 47. COM-SHARE-0047 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / không truyền body (rỗng/mặc định) / recipe chưa từng được share (0 lượt) [COM-SHARE-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0047 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / không truyền body (rỗng/mặc định) / recipe chưa từng được share (0 lượt) [COM-SHARE-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Member còn hạn / không truyền body (rỗng/mặc định) / recipe chưa từng được share (0 lượt). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 có baseline 0 shares. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'không truyền body (rỗng/mặc định)': no JSON body. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe chưa từng được share (0 lượt)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: no JSON body. Fixture/precondition: RecipeId=502 có baseline 0 shares. Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/recipes/501/share ('không truyền body (rỗng/mặc định)', 'recipe chưa từng được share (0 lượt)'): trả HTTP 200/201, tăng tổng lượt share thêm +1 (bộ đếm bắt đầu từ 0 và tăng đúng theo thao tác POST hợp lệ) và ghi đúng 1 bản ghi ShareLog + 1 sự kiện RecipeShared trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 48. COM-SHARE-0048 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / không truyền body (rỗng/mặc định) / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0048 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / không truyền body (rỗng/mặc định) / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Member còn hạn / không truyền body (rỗng/mặc định) / gửi 2 yêu cầu liên tiếp từ cùng client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: thực hiện 2 request nối tiếp nhau trên cùng recipe. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'không truyền body (rỗng/mặc định)': no JSON body. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi 2 yêu cầu liên tiếp từ cùng client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: no JSON body. Fixture/precondition: thực hiện 2 request nối tiếp nhau trên cùng recipe. Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/recipes/501/share ('không truyền body (rỗng/mặc định)', 'gửi 2 yêu cầu liên tiếp từ cùng client'): trả HTTP 200/201, tăng tổng lượt share thêm +1 (POST hợp lệ cộng dồn từng lượt share; GET luôn giữ nguyên số đếm) và ghi đúng 1 bản ghi ShareLog + 1 sự kiện RecipeShared trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 49. COM-SHARE-0049 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / không truyền body (rỗng/mặc định) / tham số route recipeId=0 không hợp lệ [COM-SHARE-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0049 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / không truyền body (rỗng/mặc định) / tham số route recipeId=0 không hợp lệ [COM-SHARE-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Member còn hạn / không truyền body (rỗng/mặc định) / tham số route recipeId=0 không hợp lệ. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL dùng recipeId=0 (/api/recipes/0/share hoặc /shares). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'không truyền body (rỗng/mặc định)': no JSON body. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'tham số route recipeId=0 không hợp lệ'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: no JSON body. Fixture/precondition: URL dùng recipeId=0 (/api/recipes/0/share hoặc /shares). Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST trên recipeId=0 ('không truyền body (rỗng/mặc định)'): trả HTTP 400 Bad Request Range validation; không ghi ShareLogs hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 50. COM-SHARE-0050 — Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / không truyền body (rỗng/mặc định) / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0050 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [POST /api/recipes/501/share] — Member còn hạn / không truyền body (rỗng/mặc định) / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại POST /api/recipes/501/share với Member còn hạn / không truyền body (rỗng/mặc định) / đối chiếu không phát sinh side-effect khi chỉ đọc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: kiểm tra bảng ShareLogs và CommunityOutboxMessages trước & sau request. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/recipes/501/share với vector 'không truyền body (rỗng/mặc định)': no JSON body. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đối chiếu không phát sinh side-effect khi chỉ đọc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: no JSON body. Fixture/precondition: kiểm tra bảng ShareLogs và CommunityOutboxMessages trước & sau request. Route/action: POST /api/recipes/501/share. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/recipes/501/share ('không truyền body (rỗng/mặc định)', 'đối chiếu không phát sinh side-effect khi chỉ đọc'): trả HTTP 200/201, tăng tổng lượt share thêm +1 (GET tuyệt đối không ghi log/outbox; POST hợp lệ ghi đúng 1 log + 1 RecipeShared event) và ghi đúng 1 bản ghi ShareLog + 1 sự kiện RecipeShared trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 51. COM-SHARE-0051 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh chia sẻ Facebook / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0051 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh chia sẻ Facebook / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Guest / kênh chia sẻ Facebook / recipe có sẵn 10 lượt share lịch sử. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có baseline 10 shares. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'kênh chia sẻ Facebook': {"channel":"facebook"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe có sẵn 10 lượt share lịch sử'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"channel":"facebook"}. Fixture/precondition: RecipeId=501 có baseline 10 shares. Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Guest gọi GET /api/recipes/501/shares ('recipe có sẵn 10 lượt share lịch sử', không phụ thuộc trường mẫu 'kênh chia sẻ Facebook'): trả HTTP 200 OK với tổng số lượt chia sẻ hiện tại (tổng lượt chia sẻ phản ánh đúng baseline + lượt mới), tuyệt đối không ghi thêm ShareLog hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 52. COM-SHARE-0052 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh chia sẻ Facebook / recipe chưa từng được share (0 lượt) [COM-SHARE-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0052 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh chia sẻ Facebook / recipe chưa từng được share (0 lượt) [COM-SHARE-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Guest / kênh chia sẻ Facebook / recipe chưa từng được share (0 lượt). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 có baseline 0 shares. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'kênh chia sẻ Facebook': {"channel":"facebook"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe chưa từng được share (0 lượt)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"channel":"facebook"}. Fixture/precondition: RecipeId=502 có baseline 0 shares. Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Guest gọi GET /api/recipes/501/shares ('recipe chưa từng được share (0 lượt)', không phụ thuộc trường mẫu 'kênh chia sẻ Facebook'): trả HTTP 200 OK với tổng số lượt chia sẻ hiện tại (bộ đếm bắt đầu từ 0 và tăng đúng theo thao tác POST hợp lệ), tuyệt đối không ghi thêm ShareLog hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 53. COM-SHARE-0053 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh chia sẻ Facebook / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0053 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh chia sẻ Facebook / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Guest / kênh chia sẻ Facebook / gửi 2 yêu cầu liên tiếp từ cùng client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: thực hiện 2 request nối tiếp nhau trên cùng recipe. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'kênh chia sẻ Facebook': {"channel":"facebook"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi 2 yêu cầu liên tiếp từ cùng client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"channel":"facebook"}. Fixture/precondition: thực hiện 2 request nối tiếp nhau trên cùng recipe. Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Guest gọi GET /api/recipes/501/shares ('gửi 2 yêu cầu liên tiếp từ cùng client', không phụ thuộc trường mẫu 'kênh chia sẻ Facebook'): trả HTTP 200 OK với tổng số lượt chia sẻ hiện tại (POST hợp lệ cộng dồn từng lượt share; GET luôn giữ nguyên số đếm), tuyệt đối không ghi thêm ShareLog hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 54. COM-SHARE-0054 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh chia sẻ Facebook / tham số route recipeId=0 không hợp lệ [COM-SHARE-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0054 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh chia sẻ Facebook / tham số route recipeId=0 không hợp lệ [COM-SHARE-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Guest / kênh chia sẻ Facebook / tham số route recipeId=0 không hợp lệ. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL dùng recipeId=0 (/api/recipes/0/share hoặc /shares). 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'kênh chia sẻ Facebook': {"channel":"facebook"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'tham số route recipeId=0 không hợp lệ'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"channel":"facebook"}. Fixture/precondition: URL dùng recipeId=0 (/api/recipes/0/share hoặc /shares). Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Guest gọi GET trên recipeId=0 ('kênh chia sẻ Facebook'): trả HTTP 400 Bad Request Range validation; không ghi ShareLogs hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 55. COM-SHARE-0055 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh chia sẻ Facebook / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0055 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh chia sẻ Facebook / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Guest / kênh chia sẻ Facebook / đối chiếu không phát sinh side-effect khi chỉ đọc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: kiểm tra bảng ShareLogs và CommunityOutboxMessages trước & sau request. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'kênh chia sẻ Facebook': {"channel":"facebook"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đối chiếu không phát sinh side-effect khi chỉ đọc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"channel":"facebook"}. Fixture/precondition: kiểm tra bảng ShareLogs và CommunityOutboxMessages trước & sau request. Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Guest gọi GET /api/recipes/501/shares ('đối chiếu không phát sinh side-effect khi chỉ đọc', không phụ thuộc trường mẫu 'kênh chia sẻ Facebook'): trả HTTP 200 OK với tổng số lượt chia sẻ hiện tại (GET tuyệt đối không ghi log/outbox; POST hợp lệ ghi đúng 1 log + 1 RecipeShared event), tuyệt đối không ghi thêm ShareLog hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 56. COM-SHARE-0056 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh sao chép liên kết (link) / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0056 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh sao chép liên kết (link) / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Guest / kênh sao chép liên kết (link) / recipe có sẵn 10 lượt share lịch sử. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có baseline 10 shares. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'kênh sao chép liên kết (link)': {"channel":"link"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe có sẵn 10 lượt share lịch sử'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"channel":"link"}. Fixture/precondition: RecipeId=501 có baseline 10 shares. Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Guest gọi GET /api/recipes/501/shares ('recipe có sẵn 10 lượt share lịch sử', không phụ thuộc trường mẫu 'kênh sao chép liên kết (link)'): trả HTTP 200 OK với tổng số lượt chia sẻ hiện tại (tổng lượt chia sẻ phản ánh đúng baseline + lượt mới), tuyệt đối không ghi thêm ShareLog hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 57. COM-SHARE-0057 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh sao chép liên kết (link) / recipe chưa từng được share (0 lượt) [COM-SHARE-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0057 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh sao chép liên kết (link) / recipe chưa từng được share (0 lượt) [COM-SHARE-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Guest / kênh sao chép liên kết (link) / recipe chưa từng được share (0 lượt). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 có baseline 0 shares. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'kênh sao chép liên kết (link)': {"channel":"link"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe chưa từng được share (0 lượt)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"channel":"link"}. Fixture/precondition: RecipeId=502 có baseline 0 shares. Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Guest gọi GET /api/recipes/501/shares ('recipe chưa từng được share (0 lượt)', không phụ thuộc trường mẫu 'kênh sao chép liên kết (link)'): trả HTTP 200 OK với tổng số lượt chia sẻ hiện tại (bộ đếm bắt đầu từ 0 và tăng đúng theo thao tác POST hợp lệ), tuyệt đối không ghi thêm ShareLog hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 58. COM-SHARE-0058 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh sao chép liên kết (link) / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0058 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh sao chép liên kết (link) / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Guest / kênh sao chép liên kết (link) / gửi 2 yêu cầu liên tiếp từ cùng client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: thực hiện 2 request nối tiếp nhau trên cùng recipe. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'kênh sao chép liên kết (link)': {"channel":"link"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi 2 yêu cầu liên tiếp từ cùng client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"channel":"link"}. Fixture/precondition: thực hiện 2 request nối tiếp nhau trên cùng recipe. Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Guest gọi GET /api/recipes/501/shares ('gửi 2 yêu cầu liên tiếp từ cùng client', không phụ thuộc trường mẫu 'kênh sao chép liên kết (link)'): trả HTTP 200 OK với tổng số lượt chia sẻ hiện tại (POST hợp lệ cộng dồn từng lượt share; GET luôn giữ nguyên số đếm), tuyệt đối không ghi thêm ShareLog hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 59. COM-SHARE-0059 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh sao chép liên kết (link) / tham số route recipeId=0 không hợp lệ [COM-SHARE-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0059 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh sao chép liên kết (link) / tham số route recipeId=0 không hợp lệ [COM-SHARE-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Guest / kênh sao chép liên kết (link) / tham số route recipeId=0 không hợp lệ. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL dùng recipeId=0 (/api/recipes/0/share hoặc /shares). 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'kênh sao chép liên kết (link)': {"channel":"link"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'tham số route recipeId=0 không hợp lệ'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"channel":"link"}. Fixture/precondition: URL dùng recipeId=0 (/api/recipes/0/share hoặc /shares). Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Guest gọi GET trên recipeId=0 ('kênh sao chép liên kết (link)'): trả HTTP 400 Bad Request Range validation; không ghi ShareLogs hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 60. COM-SHARE-0060 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh sao chép liên kết (link) / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0060 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh sao chép liên kết (link) / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Guest / kênh sao chép liên kết (link) / đối chiếu không phát sinh side-effect khi chỉ đọc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: kiểm tra bảng ShareLogs và CommunityOutboxMessages trước & sau request. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'kênh sao chép liên kết (link)': {"channel":"link"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đối chiếu không phát sinh side-effect khi chỉ đọc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"channel":"link"}. Fixture/precondition: kiểm tra bảng ShareLogs và CommunityOutboxMessages trước & sau request. Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Guest gọi GET /api/recipes/501/shares ('đối chiếu không phát sinh side-effect khi chỉ đọc', không phụ thuộc trường mẫu 'kênh sao chép liên kết (link)'): trả HTTP 200 OK với tổng số lượt chia sẻ hiện tại (GET tuyệt đối không ghi log/outbox; POST hợp lệ ghi đúng 1 log + 1 RecipeShared event), tuyệt đối không ghi thêm ShareLog hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 61. COM-SHARE-0061 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh chia sẻ ngoài (external) / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0061 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh chia sẻ ngoài (external) / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Guest / kênh chia sẻ ngoài (external) / recipe có sẵn 10 lượt share lịch sử. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có baseline 10 shares. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'kênh chia sẻ ngoài (external)': {"channel":"external"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe có sẵn 10 lượt share lịch sử'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"channel":"external"}. Fixture/precondition: RecipeId=501 có baseline 10 shares. Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Guest gọi GET /api/recipes/501/shares ('recipe có sẵn 10 lượt share lịch sử', không phụ thuộc trường mẫu 'kênh chia sẻ ngoài (external)'): trả HTTP 200 OK với tổng số lượt chia sẻ hiện tại (tổng lượt chia sẻ phản ánh đúng baseline + lượt mới), tuyệt đối không ghi thêm ShareLog hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 62. COM-SHARE-0062 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh chia sẻ ngoài (external) / recipe chưa từng được share (0 lượt) [COM-SHARE-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0062 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh chia sẻ ngoài (external) / recipe chưa từng được share (0 lượt) [COM-SHARE-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Guest / kênh chia sẻ ngoài (external) / recipe chưa từng được share (0 lượt). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 có baseline 0 shares. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'kênh chia sẻ ngoài (external)': {"channel":"external"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe chưa từng được share (0 lượt)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"channel":"external"}. Fixture/precondition: RecipeId=502 có baseline 0 shares. Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Guest gọi GET /api/recipes/501/shares ('recipe chưa từng được share (0 lượt)', không phụ thuộc trường mẫu 'kênh chia sẻ ngoài (external)'): trả HTTP 200 OK với tổng số lượt chia sẻ hiện tại (bộ đếm bắt đầu từ 0 và tăng đúng theo thao tác POST hợp lệ), tuyệt đối không ghi thêm ShareLog hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 63. COM-SHARE-0063 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh chia sẻ ngoài (external) / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0063 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh chia sẻ ngoài (external) / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Guest / kênh chia sẻ ngoài (external) / gửi 2 yêu cầu liên tiếp từ cùng client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: thực hiện 2 request nối tiếp nhau trên cùng recipe. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'kênh chia sẻ ngoài (external)': {"channel":"external"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi 2 yêu cầu liên tiếp từ cùng client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"channel":"external"}. Fixture/precondition: thực hiện 2 request nối tiếp nhau trên cùng recipe. Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Guest gọi GET /api/recipes/501/shares ('gửi 2 yêu cầu liên tiếp từ cùng client', không phụ thuộc trường mẫu 'kênh chia sẻ ngoài (external)'): trả HTTP 200 OK với tổng số lượt chia sẻ hiện tại (POST hợp lệ cộng dồn từng lượt share; GET luôn giữ nguyên số đếm), tuyệt đối không ghi thêm ShareLog hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 64. COM-SHARE-0064 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh chia sẻ ngoài (external) / tham số route recipeId=0 không hợp lệ [COM-SHARE-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0064 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh chia sẻ ngoài (external) / tham số route recipeId=0 không hợp lệ [COM-SHARE-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Guest / kênh chia sẻ ngoài (external) / tham số route recipeId=0 không hợp lệ. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL dùng recipeId=0 (/api/recipes/0/share hoặc /shares). 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'kênh chia sẻ ngoài (external)': {"channel":"external"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'tham số route recipeId=0 không hợp lệ'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"channel":"external"}. Fixture/precondition: URL dùng recipeId=0 (/api/recipes/0/share hoặc /shares). Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Guest gọi GET trên recipeId=0 ('kênh chia sẻ ngoài (external)'): trả HTTP 400 Bad Request Range validation; không ghi ShareLogs hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 65. COM-SHARE-0065 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh chia sẻ ngoài (external) / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0065 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh chia sẻ ngoài (external) / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Guest / kênh chia sẻ ngoài (external) / đối chiếu không phát sinh side-effect khi chỉ đọc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: kiểm tra bảng ShareLogs và CommunityOutboxMessages trước & sau request. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'kênh chia sẻ ngoài (external)': {"channel":"external"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đối chiếu không phát sinh side-effect khi chỉ đọc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"channel":"external"}. Fixture/precondition: kiểm tra bảng ShareLogs và CommunityOutboxMessages trước & sau request. Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Guest gọi GET /api/recipes/501/shares ('đối chiếu không phát sinh side-effect khi chỉ đọc', không phụ thuộc trường mẫu 'kênh chia sẻ ngoài (external)'): trả HTTP 200 OK với tổng số lượt chia sẻ hiện tại (GET tuyệt đối không ghi log/outbox; POST hợp lệ ghi đúng 1 log + 1 RecipeShared event), tuyệt đối không ghi thêm ShareLog hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 66. COM-SHARE-0066 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh không nằm trong allowlist ('email') / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0066 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh không nằm trong allowlist ('email') / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Guest / kênh không nằm trong allowlist ('email') / recipe có sẵn 10 lượt share lịch sử. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có baseline 10 shares. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'kênh không nằm trong allowlist ('email')': {"channel":"email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe có sẵn 10 lượt share lịch sử'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"channel":"email"}. Fixture/precondition: RecipeId=501 có baseline 10 shares. Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Guest gọi GET /api/recipes/501/shares ('recipe có sẵn 10 lượt share lịch sử', không phụ thuộc trường mẫu 'kênh không nằm trong allowlist ('email')'): trả HTTP 200 OK với tổng số lượt chia sẻ hiện tại (tổng lượt chia sẻ phản ánh đúng baseline + lượt mới), tuyệt đối không ghi thêm ShareLog hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 67. COM-SHARE-0067 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh không nằm trong allowlist ('email') / recipe chưa từng được share (0 lượt) [COM-SHARE-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0067 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh không nằm trong allowlist ('email') / recipe chưa từng được share (0 lượt) [COM-SHARE-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Guest / kênh không nằm trong allowlist ('email') / recipe chưa từng được share (0 lượt). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 có baseline 0 shares. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'kênh không nằm trong allowlist ('email')': {"channel":"email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe chưa từng được share (0 lượt)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"channel":"email"}. Fixture/precondition: RecipeId=502 có baseline 0 shares. Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Guest gọi GET /api/recipes/501/shares ('recipe chưa từng được share (0 lượt)', không phụ thuộc trường mẫu 'kênh không nằm trong allowlist ('email')'): trả HTTP 200 OK với tổng số lượt chia sẻ hiện tại (bộ đếm bắt đầu từ 0 và tăng đúng theo thao tác POST hợp lệ), tuyệt đối không ghi thêm ShareLog hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 68. COM-SHARE-0068 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh không nằm trong allowlist ('email') / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0068 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh không nằm trong allowlist ('email') / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Guest / kênh không nằm trong allowlist ('email') / gửi 2 yêu cầu liên tiếp từ cùng client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: thực hiện 2 request nối tiếp nhau trên cùng recipe. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'kênh không nằm trong allowlist ('email')': {"channel":"email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi 2 yêu cầu liên tiếp từ cùng client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"channel":"email"}. Fixture/precondition: thực hiện 2 request nối tiếp nhau trên cùng recipe. Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Guest gọi GET /api/recipes/501/shares ('gửi 2 yêu cầu liên tiếp từ cùng client', không phụ thuộc trường mẫu 'kênh không nằm trong allowlist ('email')'): trả HTTP 200 OK với tổng số lượt chia sẻ hiện tại (POST hợp lệ cộng dồn từng lượt share; GET luôn giữ nguyên số đếm), tuyệt đối không ghi thêm ShareLog hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 69. COM-SHARE-0069 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh không nằm trong allowlist ('email') / tham số route recipeId=0 không hợp lệ [COM-SHARE-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0069 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh không nằm trong allowlist ('email') / tham số route recipeId=0 không hợp lệ [COM-SHARE-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Guest / kênh không nằm trong allowlist ('email') / tham số route recipeId=0 không hợp lệ. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL dùng recipeId=0 (/api/recipes/0/share hoặc /shares). 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'kênh không nằm trong allowlist ('email')': {"channel":"email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'tham số route recipeId=0 không hợp lệ'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"channel":"email"}. Fixture/precondition: URL dùng recipeId=0 (/api/recipes/0/share hoặc /shares). Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Guest gọi GET trên recipeId=0 ('kênh không nằm trong allowlist ('email')'): trả HTTP 400 Bad Request Range validation; không ghi ShareLogs hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 70. COM-SHARE-0070 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh không nằm trong allowlist ('email') / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0070 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / kênh không nằm trong allowlist ('email') / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Guest / kênh không nằm trong allowlist ('email') / đối chiếu không phát sinh side-effect khi chỉ đọc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: kiểm tra bảng ShareLogs và CommunityOutboxMessages trước & sau request. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'kênh không nằm trong allowlist ('email')': {"channel":"email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đối chiếu không phát sinh side-effect khi chỉ đọc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"channel":"email"}. Fixture/precondition: kiểm tra bảng ShareLogs và CommunityOutboxMessages trước & sau request. Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Guest gọi GET /api/recipes/501/shares ('đối chiếu không phát sinh side-effect khi chỉ đọc', không phụ thuộc trường mẫu 'kênh không nằm trong allowlist ('email')'): trả HTTP 200 OK với tổng số lượt chia sẻ hiện tại (GET tuyệt đối không ghi log/outbox; POST hợp lệ ghi đúng 1 log + 1 RecipeShared event), tuyệt đối không ghi thêm ShareLog hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 71. COM-SHARE-0071 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / không truyền body (rỗng/mặc định) / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0071 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / không truyền body (rỗng/mặc định) / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Guest / không truyền body (rỗng/mặc định) / recipe có sẵn 10 lượt share lịch sử. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có baseline 10 shares. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'không truyền body (rỗng/mặc định)': no JSON body. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe có sẵn 10 lượt share lịch sử'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: no JSON body. Fixture/precondition: RecipeId=501 có baseline 10 shares. Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Guest gọi GET /api/recipes/501/shares ('recipe có sẵn 10 lượt share lịch sử', không phụ thuộc trường mẫu 'không truyền body (rỗng/mặc định)'): trả HTTP 200 OK với tổng số lượt chia sẻ hiện tại (tổng lượt chia sẻ phản ánh đúng baseline + lượt mới), tuyệt đối không ghi thêm ShareLog hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 72. COM-SHARE-0072 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / không truyền body (rỗng/mặc định) / recipe chưa từng được share (0 lượt) [COM-SHARE-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0072 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / không truyền body (rỗng/mặc định) / recipe chưa từng được share (0 lượt) [COM-SHARE-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Guest / không truyền body (rỗng/mặc định) / recipe chưa từng được share (0 lượt). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 có baseline 0 shares. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'không truyền body (rỗng/mặc định)': no JSON body. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe chưa từng được share (0 lượt)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: no JSON body. Fixture/precondition: RecipeId=502 có baseline 0 shares. Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Guest gọi GET /api/recipes/501/shares ('recipe chưa từng được share (0 lượt)', không phụ thuộc trường mẫu 'không truyền body (rỗng/mặc định)'): trả HTTP 200 OK với tổng số lượt chia sẻ hiện tại (bộ đếm bắt đầu từ 0 và tăng đúng theo thao tác POST hợp lệ), tuyệt đối không ghi thêm ShareLog hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 73. COM-SHARE-0073 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / không truyền body (rỗng/mặc định) / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0073 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / không truyền body (rỗng/mặc định) / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Guest / không truyền body (rỗng/mặc định) / gửi 2 yêu cầu liên tiếp từ cùng client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: thực hiện 2 request nối tiếp nhau trên cùng recipe. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'không truyền body (rỗng/mặc định)': no JSON body. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi 2 yêu cầu liên tiếp từ cùng client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: no JSON body. Fixture/precondition: thực hiện 2 request nối tiếp nhau trên cùng recipe. Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Guest gọi GET /api/recipes/501/shares ('gửi 2 yêu cầu liên tiếp từ cùng client', không phụ thuộc trường mẫu 'không truyền body (rỗng/mặc định)'): trả HTTP 200 OK với tổng số lượt chia sẻ hiện tại (POST hợp lệ cộng dồn từng lượt share; GET luôn giữ nguyên số đếm), tuyệt đối không ghi thêm ShareLog hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 74. COM-SHARE-0074 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / không truyền body (rỗng/mặc định) / tham số route recipeId=0 không hợp lệ [COM-SHARE-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0074 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / không truyền body (rỗng/mặc định) / tham số route recipeId=0 không hợp lệ [COM-SHARE-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Guest / không truyền body (rỗng/mặc định) / tham số route recipeId=0 không hợp lệ. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL dùng recipeId=0 (/api/recipes/0/share hoặc /shares). 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'không truyền body (rỗng/mặc định)': no JSON body. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'tham số route recipeId=0 không hợp lệ'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: no JSON body. Fixture/precondition: URL dùng recipeId=0 (/api/recipes/0/share hoặc /shares). Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Guest gọi GET trên recipeId=0 ('không truyền body (rỗng/mặc định)'): trả HTTP 400 Bad Request Range validation; không ghi ShareLogs hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 75. COM-SHARE-0075 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / không truyền body (rỗng/mặc định) / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0075 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Guest / không truyền body (rỗng/mặc định) / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Guest / không truyền body (rỗng/mặc định) / đối chiếu không phát sinh side-effect khi chỉ đọc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: kiểm tra bảng ShareLogs và CommunityOutboxMessages trước & sau request. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'không truyền body (rỗng/mặc định)': no JSON body. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đối chiếu không phát sinh side-effect khi chỉ đọc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: no JSON body. Fixture/precondition: kiểm tra bảng ShareLogs và CommunityOutboxMessages trước & sau request. Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Guest gọi GET /api/recipes/501/shares ('đối chiếu không phát sinh side-effect khi chỉ đọc', không phụ thuộc trường mẫu 'không truyền body (rỗng/mặc định)'): trả HTTP 200 OK với tổng số lượt chia sẻ hiện tại (GET tuyệt đối không ghi log/outbox; POST hợp lệ ghi đúng 1 log + 1 RecipeShared event), tuyệt đối không ghi thêm ShareLog hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 76. COM-SHARE-0076 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh chia sẻ Facebook / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0076 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh chia sẻ Facebook / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Member còn hạn / kênh chia sẻ Facebook / recipe có sẵn 10 lượt share lịch sử. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có baseline 10 shares. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'kênh chia sẻ Facebook': {"channel":"facebook"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe có sẵn 10 lượt share lịch sử'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"channel":"facebook"}. Fixture/precondition: RecipeId=501 có baseline 10 shares. Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi GET /api/recipes/501/shares ('recipe có sẵn 10 lượt share lịch sử', không phụ thuộc trường mẫu 'kênh chia sẻ Facebook'): trả HTTP 200 OK với tổng số lượt chia sẻ hiện tại (tổng lượt chia sẻ phản ánh đúng baseline + lượt mới), tuyệt đối không ghi thêm ShareLog hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 77. COM-SHARE-0077 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh chia sẻ Facebook / recipe chưa từng được share (0 lượt) [COM-SHARE-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0077 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh chia sẻ Facebook / recipe chưa từng được share (0 lượt) [COM-SHARE-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Member còn hạn / kênh chia sẻ Facebook / recipe chưa từng được share (0 lượt). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 có baseline 0 shares. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'kênh chia sẻ Facebook': {"channel":"facebook"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe chưa từng được share (0 lượt)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"channel":"facebook"}. Fixture/precondition: RecipeId=502 có baseline 0 shares. Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi GET /api/recipes/501/shares ('recipe chưa từng được share (0 lượt)', không phụ thuộc trường mẫu 'kênh chia sẻ Facebook'): trả HTTP 200 OK với tổng số lượt chia sẻ hiện tại (bộ đếm bắt đầu từ 0 và tăng đúng theo thao tác POST hợp lệ), tuyệt đối không ghi thêm ShareLog hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 78. COM-SHARE-0078 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh chia sẻ Facebook / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0078 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh chia sẻ Facebook / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Member còn hạn / kênh chia sẻ Facebook / gửi 2 yêu cầu liên tiếp từ cùng client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: thực hiện 2 request nối tiếp nhau trên cùng recipe. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'kênh chia sẻ Facebook': {"channel":"facebook"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi 2 yêu cầu liên tiếp từ cùng client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"channel":"facebook"}. Fixture/precondition: thực hiện 2 request nối tiếp nhau trên cùng recipe. Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi GET /api/recipes/501/shares ('gửi 2 yêu cầu liên tiếp từ cùng client', không phụ thuộc trường mẫu 'kênh chia sẻ Facebook'): trả HTTP 200 OK với tổng số lượt chia sẻ hiện tại (POST hợp lệ cộng dồn từng lượt share; GET luôn giữ nguyên số đếm), tuyệt đối không ghi thêm ShareLog hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 79. COM-SHARE-0079 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh chia sẻ Facebook / tham số route recipeId=0 không hợp lệ [COM-SHARE-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0079 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh chia sẻ Facebook / tham số route recipeId=0 không hợp lệ [COM-SHARE-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Member còn hạn / kênh chia sẻ Facebook / tham số route recipeId=0 không hợp lệ. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL dùng recipeId=0 (/api/recipes/0/share hoặc /shares). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'kênh chia sẻ Facebook': {"channel":"facebook"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'tham số route recipeId=0 không hợp lệ'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"channel":"facebook"}. Fixture/precondition: URL dùng recipeId=0 (/api/recipes/0/share hoặc /shares). Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi GET trên recipeId=0 ('kênh chia sẻ Facebook'): trả HTTP 400 Bad Request Range validation; không ghi ShareLogs hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 80. COM-SHARE-0080 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh chia sẻ Facebook / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0080 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh chia sẻ Facebook / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Member còn hạn / kênh chia sẻ Facebook / đối chiếu không phát sinh side-effect khi chỉ đọc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: kiểm tra bảng ShareLogs và CommunityOutboxMessages trước & sau request. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'kênh chia sẻ Facebook': {"channel":"facebook"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đối chiếu không phát sinh side-effect khi chỉ đọc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"channel":"facebook"}. Fixture/precondition: kiểm tra bảng ShareLogs và CommunityOutboxMessages trước & sau request. Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi GET /api/recipes/501/shares ('đối chiếu không phát sinh side-effect khi chỉ đọc', không phụ thuộc trường mẫu 'kênh chia sẻ Facebook'): trả HTTP 200 OK với tổng số lượt chia sẻ hiện tại (GET tuyệt đối không ghi log/outbox; POST hợp lệ ghi đúng 1 log + 1 RecipeShared event), tuyệt đối không ghi thêm ShareLog hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 81. COM-SHARE-0081 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh sao chép liên kết (link) / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0081 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh sao chép liên kết (link) / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Member còn hạn / kênh sao chép liên kết (link) / recipe có sẵn 10 lượt share lịch sử. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có baseline 10 shares. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'kênh sao chép liên kết (link)': {"channel":"link"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe có sẵn 10 lượt share lịch sử'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"channel":"link"}. Fixture/precondition: RecipeId=501 có baseline 10 shares. Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi GET /api/recipes/501/shares ('recipe có sẵn 10 lượt share lịch sử', không phụ thuộc trường mẫu 'kênh sao chép liên kết (link)'): trả HTTP 200 OK với tổng số lượt chia sẻ hiện tại (tổng lượt chia sẻ phản ánh đúng baseline + lượt mới), tuyệt đối không ghi thêm ShareLog hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 82. COM-SHARE-0082 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh sao chép liên kết (link) / recipe chưa từng được share (0 lượt) [COM-SHARE-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0082 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh sao chép liên kết (link) / recipe chưa từng được share (0 lượt) [COM-SHARE-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Member còn hạn / kênh sao chép liên kết (link) / recipe chưa từng được share (0 lượt). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 có baseline 0 shares. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'kênh sao chép liên kết (link)': {"channel":"link"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe chưa từng được share (0 lượt)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"channel":"link"}. Fixture/precondition: RecipeId=502 có baseline 0 shares. Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi GET /api/recipes/501/shares ('recipe chưa từng được share (0 lượt)', không phụ thuộc trường mẫu 'kênh sao chép liên kết (link)'): trả HTTP 200 OK với tổng số lượt chia sẻ hiện tại (bộ đếm bắt đầu từ 0 và tăng đúng theo thao tác POST hợp lệ), tuyệt đối không ghi thêm ShareLog hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 83. COM-SHARE-0083 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh sao chép liên kết (link) / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0083 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh sao chép liên kết (link) / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Member còn hạn / kênh sao chép liên kết (link) / gửi 2 yêu cầu liên tiếp từ cùng client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: thực hiện 2 request nối tiếp nhau trên cùng recipe. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'kênh sao chép liên kết (link)': {"channel":"link"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi 2 yêu cầu liên tiếp từ cùng client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"channel":"link"}. Fixture/precondition: thực hiện 2 request nối tiếp nhau trên cùng recipe. Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi GET /api/recipes/501/shares ('gửi 2 yêu cầu liên tiếp từ cùng client', không phụ thuộc trường mẫu 'kênh sao chép liên kết (link)'): trả HTTP 200 OK với tổng số lượt chia sẻ hiện tại (POST hợp lệ cộng dồn từng lượt share; GET luôn giữ nguyên số đếm), tuyệt đối không ghi thêm ShareLog hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 84. COM-SHARE-0084 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh sao chép liên kết (link) / tham số route recipeId=0 không hợp lệ [COM-SHARE-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0084 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh sao chép liên kết (link) / tham số route recipeId=0 không hợp lệ [COM-SHARE-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Member còn hạn / kênh sao chép liên kết (link) / tham số route recipeId=0 không hợp lệ. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL dùng recipeId=0 (/api/recipes/0/share hoặc /shares). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'kênh sao chép liên kết (link)': {"channel":"link"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'tham số route recipeId=0 không hợp lệ'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"channel":"link"}. Fixture/precondition: URL dùng recipeId=0 (/api/recipes/0/share hoặc /shares). Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi GET trên recipeId=0 ('kênh sao chép liên kết (link)'): trả HTTP 400 Bad Request Range validation; không ghi ShareLogs hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 85. COM-SHARE-0085 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh sao chép liên kết (link) / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0085 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh sao chép liên kết (link) / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Member còn hạn / kênh sao chép liên kết (link) / đối chiếu không phát sinh side-effect khi chỉ đọc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: kiểm tra bảng ShareLogs và CommunityOutboxMessages trước & sau request. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'kênh sao chép liên kết (link)': {"channel":"link"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đối chiếu không phát sinh side-effect khi chỉ đọc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"channel":"link"}. Fixture/precondition: kiểm tra bảng ShareLogs và CommunityOutboxMessages trước & sau request. Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi GET /api/recipes/501/shares ('đối chiếu không phát sinh side-effect khi chỉ đọc', không phụ thuộc trường mẫu 'kênh sao chép liên kết (link)'): trả HTTP 200 OK với tổng số lượt chia sẻ hiện tại (GET tuyệt đối không ghi log/outbox; POST hợp lệ ghi đúng 1 log + 1 RecipeShared event), tuyệt đối không ghi thêm ShareLog hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 86. COM-SHARE-0086 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh chia sẻ ngoài (external) / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0086 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh chia sẻ ngoài (external) / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Member còn hạn / kênh chia sẻ ngoài (external) / recipe có sẵn 10 lượt share lịch sử. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có baseline 10 shares. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'kênh chia sẻ ngoài (external)': {"channel":"external"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe có sẵn 10 lượt share lịch sử'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"channel":"external"}. Fixture/precondition: RecipeId=501 có baseline 10 shares. Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi GET /api/recipes/501/shares ('recipe có sẵn 10 lượt share lịch sử', không phụ thuộc trường mẫu 'kênh chia sẻ ngoài (external)'): trả HTTP 200 OK với tổng số lượt chia sẻ hiện tại (tổng lượt chia sẻ phản ánh đúng baseline + lượt mới), tuyệt đối không ghi thêm ShareLog hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 87. COM-SHARE-0087 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh chia sẻ ngoài (external) / recipe chưa từng được share (0 lượt) [COM-SHARE-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0087 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh chia sẻ ngoài (external) / recipe chưa từng được share (0 lượt) [COM-SHARE-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Member còn hạn / kênh chia sẻ ngoài (external) / recipe chưa từng được share (0 lượt). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 có baseline 0 shares. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'kênh chia sẻ ngoài (external)': {"channel":"external"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe chưa từng được share (0 lượt)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"channel":"external"}. Fixture/precondition: RecipeId=502 có baseline 0 shares. Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi GET /api/recipes/501/shares ('recipe chưa từng được share (0 lượt)', không phụ thuộc trường mẫu 'kênh chia sẻ ngoài (external)'): trả HTTP 200 OK với tổng số lượt chia sẻ hiện tại (bộ đếm bắt đầu từ 0 và tăng đúng theo thao tác POST hợp lệ), tuyệt đối không ghi thêm ShareLog hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 88. COM-SHARE-0088 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh chia sẻ ngoài (external) / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0088 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh chia sẻ ngoài (external) / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Member còn hạn / kênh chia sẻ ngoài (external) / gửi 2 yêu cầu liên tiếp từ cùng client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: thực hiện 2 request nối tiếp nhau trên cùng recipe. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'kênh chia sẻ ngoài (external)': {"channel":"external"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi 2 yêu cầu liên tiếp từ cùng client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"channel":"external"}. Fixture/precondition: thực hiện 2 request nối tiếp nhau trên cùng recipe. Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi GET /api/recipes/501/shares ('gửi 2 yêu cầu liên tiếp từ cùng client', không phụ thuộc trường mẫu 'kênh chia sẻ ngoài (external)'): trả HTTP 200 OK với tổng số lượt chia sẻ hiện tại (POST hợp lệ cộng dồn từng lượt share; GET luôn giữ nguyên số đếm), tuyệt đối không ghi thêm ShareLog hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 89. COM-SHARE-0089 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh chia sẻ ngoài (external) / tham số route recipeId=0 không hợp lệ [COM-SHARE-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0089 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh chia sẻ ngoài (external) / tham số route recipeId=0 không hợp lệ [COM-SHARE-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Member còn hạn / kênh chia sẻ ngoài (external) / tham số route recipeId=0 không hợp lệ. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL dùng recipeId=0 (/api/recipes/0/share hoặc /shares). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'kênh chia sẻ ngoài (external)': {"channel":"external"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'tham số route recipeId=0 không hợp lệ'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"channel":"external"}. Fixture/precondition: URL dùng recipeId=0 (/api/recipes/0/share hoặc /shares). Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi GET trên recipeId=0 ('kênh chia sẻ ngoài (external)'): trả HTTP 400 Bad Request Range validation; không ghi ShareLogs hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 90. COM-SHARE-0090 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh chia sẻ ngoài (external) / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0090 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh chia sẻ ngoài (external) / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Member còn hạn / kênh chia sẻ ngoài (external) / đối chiếu không phát sinh side-effect khi chỉ đọc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: kiểm tra bảng ShareLogs và CommunityOutboxMessages trước & sau request. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'kênh chia sẻ ngoài (external)': {"channel":"external"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đối chiếu không phát sinh side-effect khi chỉ đọc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"channel":"external"}. Fixture/precondition: kiểm tra bảng ShareLogs và CommunityOutboxMessages trước & sau request. Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi GET /api/recipes/501/shares ('đối chiếu không phát sinh side-effect khi chỉ đọc', không phụ thuộc trường mẫu 'kênh chia sẻ ngoài (external)'): trả HTTP 200 OK với tổng số lượt chia sẻ hiện tại (GET tuyệt đối không ghi log/outbox; POST hợp lệ ghi đúng 1 log + 1 RecipeShared event), tuyệt đối không ghi thêm ShareLog hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 91. COM-SHARE-0091 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh không nằm trong allowlist ('email') / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0091 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh không nằm trong allowlist ('email') / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Member còn hạn / kênh không nằm trong allowlist ('email') / recipe có sẵn 10 lượt share lịch sử. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có baseline 10 shares. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'kênh không nằm trong allowlist ('email')': {"channel":"email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe có sẵn 10 lượt share lịch sử'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"channel":"email"}. Fixture/precondition: RecipeId=501 có baseline 10 shares. Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi GET /api/recipes/501/shares ('recipe có sẵn 10 lượt share lịch sử', không phụ thuộc trường mẫu 'kênh không nằm trong allowlist ('email')'): trả HTTP 200 OK với tổng số lượt chia sẻ hiện tại (tổng lượt chia sẻ phản ánh đúng baseline + lượt mới), tuyệt đối không ghi thêm ShareLog hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 92. COM-SHARE-0092 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh không nằm trong allowlist ('email') / recipe chưa từng được share (0 lượt) [COM-SHARE-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0092 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh không nằm trong allowlist ('email') / recipe chưa từng được share (0 lượt) [COM-SHARE-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Member còn hạn / kênh không nằm trong allowlist ('email') / recipe chưa từng được share (0 lượt). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 có baseline 0 shares. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'kênh không nằm trong allowlist ('email')': {"channel":"email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe chưa từng được share (0 lượt)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"channel":"email"}. Fixture/precondition: RecipeId=502 có baseline 0 shares. Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi GET /api/recipes/501/shares ('recipe chưa từng được share (0 lượt)', không phụ thuộc trường mẫu 'kênh không nằm trong allowlist ('email')'): trả HTTP 200 OK với tổng số lượt chia sẻ hiện tại (bộ đếm bắt đầu từ 0 và tăng đúng theo thao tác POST hợp lệ), tuyệt đối không ghi thêm ShareLog hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 93. COM-SHARE-0093 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh không nằm trong allowlist ('email') / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0093 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh không nằm trong allowlist ('email') / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Member còn hạn / kênh không nằm trong allowlist ('email') / gửi 2 yêu cầu liên tiếp từ cùng client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: thực hiện 2 request nối tiếp nhau trên cùng recipe. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'kênh không nằm trong allowlist ('email')': {"channel":"email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi 2 yêu cầu liên tiếp từ cùng client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"channel":"email"}. Fixture/precondition: thực hiện 2 request nối tiếp nhau trên cùng recipe. Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi GET /api/recipes/501/shares ('gửi 2 yêu cầu liên tiếp từ cùng client', không phụ thuộc trường mẫu 'kênh không nằm trong allowlist ('email')'): trả HTTP 200 OK với tổng số lượt chia sẻ hiện tại (POST hợp lệ cộng dồn từng lượt share; GET luôn giữ nguyên số đếm), tuyệt đối không ghi thêm ShareLog hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 94. COM-SHARE-0094 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh không nằm trong allowlist ('email') / tham số route recipeId=0 không hợp lệ [COM-SHARE-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0094 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh không nằm trong allowlist ('email') / tham số route recipeId=0 không hợp lệ [COM-SHARE-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Member còn hạn / kênh không nằm trong allowlist ('email') / tham số route recipeId=0 không hợp lệ. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL dùng recipeId=0 (/api/recipes/0/share hoặc /shares). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'kênh không nằm trong allowlist ('email')': {"channel":"email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'tham số route recipeId=0 không hợp lệ'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"channel":"email"}. Fixture/precondition: URL dùng recipeId=0 (/api/recipes/0/share hoặc /shares). Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi GET trên recipeId=0 ('kênh không nằm trong allowlist ('email')'): trả HTTP 400 Bad Request Range validation; không ghi ShareLogs hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 95. COM-SHARE-0095 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh không nằm trong allowlist ('email') / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0095 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / kênh không nằm trong allowlist ('email') / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Member còn hạn / kênh không nằm trong allowlist ('email') / đối chiếu không phát sinh side-effect khi chỉ đọc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: kiểm tra bảng ShareLogs và CommunityOutboxMessages trước & sau request. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'kênh không nằm trong allowlist ('email')': {"channel":"email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đối chiếu không phát sinh side-effect khi chỉ đọc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"channel":"email"}. Fixture/precondition: kiểm tra bảng ShareLogs và CommunityOutboxMessages trước & sau request. Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi GET /api/recipes/501/shares ('đối chiếu không phát sinh side-effect khi chỉ đọc', không phụ thuộc trường mẫu 'kênh không nằm trong allowlist ('email')'): trả HTTP 200 OK với tổng số lượt chia sẻ hiện tại (GET tuyệt đối không ghi log/outbox; POST hợp lệ ghi đúng 1 log + 1 RecipeShared event), tuyệt đối không ghi thêm ShareLog hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 96. COM-SHARE-0096 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / không truyền body (rỗng/mặc định) / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0096 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / không truyền body (rỗng/mặc định) / recipe có sẵn 10 lượt share lịch sử [COM-SHARE-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Member còn hạn / không truyền body (rỗng/mặc định) / recipe có sẵn 10 lượt share lịch sử. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có baseline 10 shares. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'không truyền body (rỗng/mặc định)': no JSON body. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe có sẵn 10 lượt share lịch sử'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: no JSON body. Fixture/precondition: RecipeId=501 có baseline 10 shares. Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi GET /api/recipes/501/shares ('recipe có sẵn 10 lượt share lịch sử', không phụ thuộc trường mẫu 'không truyền body (rỗng/mặc định)'): trả HTTP 200 OK với tổng số lượt chia sẻ hiện tại (tổng lượt chia sẻ phản ánh đúng baseline + lượt mới), tuyệt đối không ghi thêm ShareLog hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 97. COM-SHARE-0097 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / không truyền body (rỗng/mặc định) / recipe chưa từng được share (0 lượt) [COM-SHARE-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0097 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / không truyền body (rỗng/mặc định) / recipe chưa từng được share (0 lượt) [COM-SHARE-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Member còn hạn / không truyền body (rỗng/mặc định) / recipe chưa từng được share (0 lượt). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 có baseline 0 shares. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'không truyền body (rỗng/mặc định)': no JSON body. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe chưa từng được share (0 lượt)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: no JSON body. Fixture/precondition: RecipeId=502 có baseline 0 shares. Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi GET /api/recipes/501/shares ('recipe chưa từng được share (0 lượt)', không phụ thuộc trường mẫu 'không truyền body (rỗng/mặc định)'): trả HTTP 200 OK với tổng số lượt chia sẻ hiện tại (bộ đếm bắt đầu từ 0 và tăng đúng theo thao tác POST hợp lệ), tuyệt đối không ghi thêm ShareLog hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 98. COM-SHARE-0098 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / không truyền body (rỗng/mặc định) / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0098 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / không truyền body (rỗng/mặc định) / gửi 2 yêu cầu liên tiếp từ cùng client [COM-SHARE-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Member còn hạn / không truyền body (rỗng/mặc định) / gửi 2 yêu cầu liên tiếp từ cùng client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: thực hiện 2 request nối tiếp nhau trên cùng recipe. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'không truyền body (rỗng/mặc định)': no JSON body. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi 2 yêu cầu liên tiếp từ cùng client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: no JSON body. Fixture/precondition: thực hiện 2 request nối tiếp nhau trên cùng recipe. Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi GET /api/recipes/501/shares ('gửi 2 yêu cầu liên tiếp từ cùng client', không phụ thuộc trường mẫu 'không truyền body (rỗng/mặc định)'): trả HTTP 200 OK với tổng số lượt chia sẻ hiện tại (POST hợp lệ cộng dồn từng lượt share; GET luôn giữ nguyên số đếm), tuyệt đối không ghi thêm ShareLog hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 99. COM-SHARE-0099 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / không truyền body (rỗng/mặc định) / tham số route recipeId=0 không hợp lệ [COM-SHARE-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0099 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / không truyền body (rỗng/mặc định) / tham số route recipeId=0 không hợp lệ [COM-SHARE-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Member còn hạn / không truyền body (rỗng/mặc định) / tham số route recipeId=0 không hợp lệ. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL dùng recipeId=0 (/api/recipes/0/share hoặc /shares). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'không truyền body (rỗng/mặc định)': no JSON body. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'tham số route recipeId=0 không hợp lệ'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: no JSON body. Fixture/precondition: URL dùng recipeId=0 (/api/recipes/0/share hoặc /shares). Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi GET trên recipeId=0 ('không truyền body (rỗng/mặc định)'): trả HTTP 400 Bad Request Range validation; không ghi ShareLogs hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 100. COM-SHARE-0100 — Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / không truyền body (rỗng/mặc định) / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | COM-SHARE-0100 |
| 3 | **Tên kiểm thử** | Ghi share, đọc count và kiểm tra batch share-count [GET /api/recipes/501/shares] — Member còn hạn / không truyền body (rỗng/mặc định) / đối chiếu không phát sinh side-effect khi chỉ đọc [COM-SHARE-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ghi share, đọc count và kiểm tra batch share-count tại GET /api/recipes/501/shares với Member còn hạn / không truyền body (rỗng/mặc định) / đối chiếu không phát sinh side-effect khi chỉ đọc. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: kiểm tra bảng ShareLogs và CommunityOutboxMessages trước & sau request. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/shares với vector 'không truyền body (rỗng/mặc định)': no JSON body. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đối chiếu không phát sinh side-effect khi chỉ đọc'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: no JSON body. Fixture/precondition: kiểm tra bảng ShareLogs và CommunityOutboxMessages trước & sau request. Route/action: GET /api/recipes/501/shares. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi GET /api/recipes/501/shares ('đối chiếu không phát sinh side-effect khi chỉ đọc', không phụ thuộc trường mẫu 'không truyền body (rỗng/mặc định)'): trả HTTP 200 OK với tổng số lượt chia sẻ hiện tại (GET tuyệt đối không ghi log/outbox; POST hợp lệ ghi đúng 1 log + 1 RecipeShared event), tuyệt đối không ghi thêm ShareLog hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeSharesController.cs; RecipeShareCountsController.cs; CommunityApplicationService.RecordShareAsync/GetShareCountAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |
