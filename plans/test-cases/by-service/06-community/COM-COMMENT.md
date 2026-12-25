# COM-COMMENT — Bình luận công thức

- **Service / Thư mục:** `06-community` — Community - Feedback - Share
- **Mã nguồn đối chiếu:** `services/community/`
- **Tổng số test case:** **100** (`Critical`: 0 · `Major`: 100 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `COM-COMMENT-0001` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Guest / kịch bản bình luận chuẩn (rating=5) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0001] | Major | Untested |
| 2 | `COM-COMMENT-0002` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Guest / kịch bản bình luận chuẩn (rating=5) / recipe 502 chưa có bình luận nào [COM-COMMENT-0002] | Major | Untested |
| 3 | `COM-COMMENT-0003` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Guest / bình luận kèm thông tin người gửi tùy chỉnh / recipe 501 đã có bình luận mẫu [COM-COMMENT-0003] | Major | Untested |
| 4 | `COM-COMMENT-0004` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Guest / bình luận kèm thông tin người gửi tùy chỉnh / recipe 502 chưa có bình luận nào [COM-COMMENT-0004] | Major | Untested |
| 5 | `COM-COMMENT-0005` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Guest / bình luận chứa ký tự Unicode & HTML sentinel / recipe 501 đã có bình luận mẫu [COM-COMMENT-0005] | Major | Untested |
| 6 | `COM-COMMENT-0006` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Guest / bình luận chứa ký tự Unicode & HTML sentinel / recipe 502 chưa có bình luận nào [COM-COMMENT-0006] | Major | Untested |
| 7 | `COM-COMMENT-0007` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Guest / route recipeId không hợp lệ (recipeId=0) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0007] | Major | Untested |
| 8 | `COM-COMMENT-0008` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Guest / route recipeId không hợp lệ (recipeId=0) / recipe 502 chưa có bình luận nào [COM-COMMENT-0008] | Major | Untested |
| 9 | `COM-COMMENT-0009` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Guest / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 501 đã có bình luận mẫu [COM-COMMENT-0009] | Major | Untested |
| 10 | `COM-COMMENT-0010` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Guest / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 502 chưa có bình luận nào [COM-COMMENT-0010] | Major | Untested |
| 11 | `COM-COMMENT-0011` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member còn hạn / kịch bản bình luận chuẩn (rating=5) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0011] | Major | Untested |
| 12 | `COM-COMMENT-0012` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member còn hạn / kịch bản bình luận chuẩn (rating=5) / recipe 502 chưa có bình luận nào [COM-COMMENT-0012] | Major | Untested |
| 13 | `COM-COMMENT-0013` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member còn hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 501 đã có bình luận mẫu [COM-COMMENT-0013] | Major | Untested |
| 14 | `COM-COMMENT-0014` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member còn hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 502 chưa có bình luận nào [COM-COMMENT-0014] | Major | Untested |
| 15 | `COM-COMMENT-0015` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member còn hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 501 đã có bình luận mẫu [COM-COMMENT-0015] | Major | Untested |
| 16 | `COM-COMMENT-0016` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member còn hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 502 chưa có bình luận nào [COM-COMMENT-0016] | Major | Untested |
| 17 | `COM-COMMENT-0017` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member còn hạn / route recipeId không hợp lệ (recipeId=0) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0017] | Major | Untested |
| 18 | `COM-COMMENT-0018` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member còn hạn / route recipeId không hợp lệ (recipeId=0) / recipe 502 chưa có bình luận nào [COM-COMMENT-0018] | Major | Untested |
| 19 | `COM-COMMENT-0019` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member còn hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 501 đã có bình luận mẫu [COM-COMMENT-0019] | Major | Untested |
| 20 | `COM-COMMENT-0020` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member còn hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 502 chưa có bình luận nào [COM-COMMENT-0020] | Major | Untested |
| 21 | `COM-COMMENT-0021` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member hết hạn / kịch bản bình luận chuẩn (rating=5) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0021] | Major | Untested |
| 22 | `COM-COMMENT-0022` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member hết hạn / kịch bản bình luận chuẩn (rating=5) / recipe 502 chưa có bình luận nào [COM-COMMENT-0022] | Major | Untested |
| 23 | `COM-COMMENT-0023` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member hết hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 501 đã có bình luận mẫu [COM-COMMENT-0023] | Major | Untested |
| 24 | `COM-COMMENT-0024` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member hết hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 502 chưa có bình luận nào [COM-COMMENT-0024] | Major | Untested |
| 25 | `COM-COMMENT-0025` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member hết hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 501 đã có bình luận mẫu [COM-COMMENT-0025] | Major | Untested |
| 26 | `COM-COMMENT-0026` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member hết hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 502 chưa có bình luận nào [COM-COMMENT-0026] | Major | Untested |
| 27 | `COM-COMMENT-0027` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member hết hạn / route recipeId không hợp lệ (recipeId=0) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0027] | Major | Untested |
| 28 | `COM-COMMENT-0028` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member hết hạn / route recipeId không hợp lệ (recipeId=0) / recipe 502 chưa có bình luận nào [COM-COMMENT-0028] | Major | Untested |
| 29 | `COM-COMMENT-0029` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member hết hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 501 đã có bình luận mẫu [COM-COMMENT-0029] | Major | Untested |
| 30 | `COM-COMMENT-0030` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member hết hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 502 chưa có bình luận nào [COM-COMMENT-0030] | Major | Untested |
| 31 | `COM-COMMENT-0031` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Admin / kịch bản bình luận chuẩn (rating=5) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0031] | Major | Untested |
| 32 | `COM-COMMENT-0032` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Admin / kịch bản bình luận chuẩn (rating=5) / recipe 502 chưa có bình luận nào [COM-COMMENT-0032] | Major | Untested |
| 33 | `COM-COMMENT-0033` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Admin / bình luận kèm thông tin người gửi tùy chỉnh / recipe 501 đã có bình luận mẫu [COM-COMMENT-0033] | Major | Untested |
| 34 | `COM-COMMENT-0034` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Admin / bình luận kèm thông tin người gửi tùy chỉnh / recipe 502 chưa có bình luận nào [COM-COMMENT-0034] | Major | Untested |
| 35 | `COM-COMMENT-0035` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Admin / bình luận chứa ký tự Unicode & HTML sentinel / recipe 501 đã có bình luận mẫu [COM-COMMENT-0035] | Major | Untested |
| 36 | `COM-COMMENT-0036` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Admin / bình luận chứa ký tự Unicode & HTML sentinel / recipe 502 chưa có bình luận nào [COM-COMMENT-0036] | Major | Untested |
| 37 | `COM-COMMENT-0037` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Admin / route recipeId không hợp lệ (recipeId=0) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0037] | Major | Untested |
| 38 | `COM-COMMENT-0038` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Admin / route recipeId không hợp lệ (recipeId=0) / recipe 502 chưa có bình luận nào [COM-COMMENT-0038] | Major | Untested |
| 39 | `COM-COMMENT-0039` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Admin / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 501 đã có bình luận mẫu [COM-COMMENT-0039] | Major | Untested |
| 40 | `COM-COMMENT-0040` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Admin / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 502 chưa có bình luận nào [COM-COMMENT-0040] | Major | Untested |
| 41 | `COM-COMMENT-0041` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — token sai/hết hạn / kịch bản bình luận chuẩn (rating=5) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0041] | Major | Untested |
| 42 | `COM-COMMENT-0042` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — token sai/hết hạn / kịch bản bình luận chuẩn (rating=5) / recipe 502 chưa có bình luận nào [COM-COMMENT-0042] | Major | Untested |
| 43 | `COM-COMMENT-0043` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — token sai/hết hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 501 đã có bình luận mẫu [COM-COMMENT-0043] | Major | Untested |
| 44 | `COM-COMMENT-0044` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — token sai/hết hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 502 chưa có bình luận nào [COM-COMMENT-0044] | Major | Untested |
| 45 | `COM-COMMENT-0045` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — token sai/hết hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 501 đã có bình luận mẫu [COM-COMMENT-0045] | Major | Untested |
| 46 | `COM-COMMENT-0046` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — token sai/hết hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 502 chưa có bình luận nào [COM-COMMENT-0046] | Major | Untested |
| 47 | `COM-COMMENT-0047` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — token sai/hết hạn / route recipeId không hợp lệ (recipeId=0) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0047] | Major | Untested |
| 48 | `COM-COMMENT-0048` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — token sai/hết hạn / route recipeId không hợp lệ (recipeId=0) / recipe 502 chưa có bình luận nào [COM-COMMENT-0048] | Major | Untested |
| 49 | `COM-COMMENT-0049` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — token sai/hết hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 501 đã có bình luận mẫu [COM-COMMENT-0049] | Major | Untested |
| 50 | `COM-COMMENT-0050` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — token sai/hết hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 502 chưa có bình luận nào [COM-COMMENT-0050] | Major | Untested |
| 51 | `COM-COMMENT-0051` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Guest / kịch bản bình luận chuẩn (rating=5) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0051] | Major | Untested |
| 52 | `COM-COMMENT-0052` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Guest / kịch bản bình luận chuẩn (rating=5) / recipe 502 chưa có bình luận nào [COM-COMMENT-0052] | Major | Untested |
| 53 | `COM-COMMENT-0053` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Guest / bình luận kèm thông tin người gửi tùy chỉnh / recipe 501 đã có bình luận mẫu [COM-COMMENT-0053] | Major | Untested |
| 54 | `COM-COMMENT-0054` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Guest / bình luận kèm thông tin người gửi tùy chỉnh / recipe 502 chưa có bình luận nào [COM-COMMENT-0054] | Major | Untested |
| 55 | `COM-COMMENT-0055` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Guest / bình luận chứa ký tự Unicode & HTML sentinel / recipe 501 đã có bình luận mẫu [COM-COMMENT-0055] | Major | Untested |
| 56 | `COM-COMMENT-0056` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Guest / bình luận chứa ký tự Unicode & HTML sentinel / recipe 502 chưa có bình luận nào [COM-COMMENT-0056] | Major | Untested |
| 57 | `COM-COMMENT-0057` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Guest / route recipeId không hợp lệ (recipeId=0) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0057] | Major | Untested |
| 58 | `COM-COMMENT-0058` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Guest / route recipeId không hợp lệ (recipeId=0) / recipe 502 chưa có bình luận nào [COM-COMMENT-0058] | Major | Untested |
| 59 | `COM-COMMENT-0059` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Guest / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 501 đã có bình luận mẫu [COM-COMMENT-0059] | Major | Untested |
| 60 | `COM-COMMENT-0060` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Guest / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 502 chưa có bình luận nào [COM-COMMENT-0060] | Major | Untested |
| 61 | `COM-COMMENT-0061` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member còn hạn / kịch bản bình luận chuẩn (rating=5) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0061] | Major | Untested |
| 62 | `COM-COMMENT-0062` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member còn hạn / kịch bản bình luận chuẩn (rating=5) / recipe 502 chưa có bình luận nào [COM-COMMENT-0062] | Major | Untested |
| 63 | `COM-COMMENT-0063` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member còn hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 501 đã có bình luận mẫu [COM-COMMENT-0063] | Major | Untested |
| 64 | `COM-COMMENT-0064` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member còn hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 502 chưa có bình luận nào [COM-COMMENT-0064] | Major | Untested |
| 65 | `COM-COMMENT-0065` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member còn hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 501 đã có bình luận mẫu [COM-COMMENT-0065] | Major | Untested |
| 66 | `COM-COMMENT-0066` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member còn hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 502 chưa có bình luận nào [COM-COMMENT-0066] | Major | Untested |
| 67 | `COM-COMMENT-0067` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member còn hạn / route recipeId không hợp lệ (recipeId=0) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0067] | Major | Untested |
| 68 | `COM-COMMENT-0068` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member còn hạn / route recipeId không hợp lệ (recipeId=0) / recipe 502 chưa có bình luận nào [COM-COMMENT-0068] | Major | Untested |
| 69 | `COM-COMMENT-0069` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member còn hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 501 đã có bình luận mẫu [COM-COMMENT-0069] | Major | Untested |
| 70 | `COM-COMMENT-0070` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member còn hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 502 chưa có bình luận nào [COM-COMMENT-0070] | Major | Untested |
| 71 | `COM-COMMENT-0071` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member hết hạn / kịch bản bình luận chuẩn (rating=5) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0071] | Major | Untested |
| 72 | `COM-COMMENT-0072` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member hết hạn / kịch bản bình luận chuẩn (rating=5) / recipe 502 chưa có bình luận nào [COM-COMMENT-0072] | Major | Untested |
| 73 | `COM-COMMENT-0073` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member hết hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 501 đã có bình luận mẫu [COM-COMMENT-0073] | Major | Untested |
| 74 | `COM-COMMENT-0074` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member hết hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 502 chưa có bình luận nào [COM-COMMENT-0074] | Major | Untested |
| 75 | `COM-COMMENT-0075` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member hết hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 501 đã có bình luận mẫu [COM-COMMENT-0075] | Major | Untested |
| 76 | `COM-COMMENT-0076` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member hết hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 502 chưa có bình luận nào [COM-COMMENT-0076] | Major | Untested |
| 77 | `COM-COMMENT-0077` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member hết hạn / route recipeId không hợp lệ (recipeId=0) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0077] | Major | Untested |
| 78 | `COM-COMMENT-0078` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member hết hạn / route recipeId không hợp lệ (recipeId=0) / recipe 502 chưa có bình luận nào [COM-COMMENT-0078] | Major | Untested |
| 79 | `COM-COMMENT-0079` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member hết hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 501 đã có bình luận mẫu [COM-COMMENT-0079] | Major | Untested |
| 80 | `COM-COMMENT-0080` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member hết hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 502 chưa có bình luận nào [COM-COMMENT-0080] | Major | Untested |
| 81 | `COM-COMMENT-0081` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Admin / kịch bản bình luận chuẩn (rating=5) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0081] | Major | Untested |
| 82 | `COM-COMMENT-0082` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Admin / kịch bản bình luận chuẩn (rating=5) / recipe 502 chưa có bình luận nào [COM-COMMENT-0082] | Major | Untested |
| 83 | `COM-COMMENT-0083` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Admin / bình luận kèm thông tin người gửi tùy chỉnh / recipe 501 đã có bình luận mẫu [COM-COMMENT-0083] | Major | Untested |
| 84 | `COM-COMMENT-0084` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Admin / bình luận kèm thông tin người gửi tùy chỉnh / recipe 502 chưa có bình luận nào [COM-COMMENT-0084] | Major | Untested |
| 85 | `COM-COMMENT-0085` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Admin / bình luận chứa ký tự Unicode & HTML sentinel / recipe 501 đã có bình luận mẫu [COM-COMMENT-0085] | Major | Untested |
| 86 | `COM-COMMENT-0086` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Admin / bình luận chứa ký tự Unicode & HTML sentinel / recipe 502 chưa có bình luận nào [COM-COMMENT-0086] | Major | Untested |
| 87 | `COM-COMMENT-0087` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Admin / route recipeId không hợp lệ (recipeId=0) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0087] | Major | Untested |
| 88 | `COM-COMMENT-0088` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Admin / route recipeId không hợp lệ (recipeId=0) / recipe 502 chưa có bình luận nào [COM-COMMENT-0088] | Major | Untested |
| 89 | `COM-COMMENT-0089` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Admin / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 501 đã có bình luận mẫu [COM-COMMENT-0089] | Major | Untested |
| 90 | `COM-COMMENT-0090` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Admin / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 502 chưa có bình luận nào [COM-COMMENT-0090] | Major | Untested |
| 91 | `COM-COMMENT-0091` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — token sai/hết hạn / kịch bản bình luận chuẩn (rating=5) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0091] | Major | Untested |
| 92 | `COM-COMMENT-0092` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — token sai/hết hạn / kịch bản bình luận chuẩn (rating=5) / recipe 502 chưa có bình luận nào [COM-COMMENT-0092] | Major | Untested |
| 93 | `COM-COMMENT-0093` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — token sai/hết hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 501 đã có bình luận mẫu [COM-COMMENT-0093] | Major | Untested |
| 94 | `COM-COMMENT-0094` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — token sai/hết hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 502 chưa có bình luận nào [COM-COMMENT-0094] | Major | Untested |
| 95 | `COM-COMMENT-0095` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — token sai/hết hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 501 đã có bình luận mẫu [COM-COMMENT-0095] | Major | Untested |
| 96 | `COM-COMMENT-0096` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — token sai/hết hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 502 chưa có bình luận nào [COM-COMMENT-0096] | Major | Untested |
| 97 | `COM-COMMENT-0097` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — token sai/hết hạn / route recipeId không hợp lệ (recipeId=0) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0097] | Major | Untested |
| 98 | `COM-COMMENT-0098` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — token sai/hết hạn / route recipeId không hợp lệ (recipeId=0) / recipe 502 chưa có bình luận nào [COM-COMMENT-0098] | Major | Untested |
| 99 | `COM-COMMENT-0099` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — token sai/hết hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 501 đã có bình luận mẫu [COM-COMMENT-0099] | Major | Untested |
| 100 | `COM-COMMENT-0100` | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — token sai/hết hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 502 chưa có bình luận nào [COM-COMMENT-0100] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. COM-COMMENT-0001 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Guest / kịch bản bình luận chuẩn (rating=5) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0001 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Guest / kịch bản bình luận chuẩn (rating=5) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với Guest / kịch bản bình luận chuẩn (rating=5) / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'kịch bản bình luận chuẩn (rating=5)': {"comment":"QA recipe comment","rating":5,"senderName":"Guest QA","senderEmail":"guest.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"QA recipe comment","rating":5,"senderName":"Guest QA","senderEmail":"guest.qa@example.test"}. Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Guest' gọi GET /api/recipes/501/comments (recipe 501 đã có bình luận mẫu, biến thể 'kịch bản bình luận chuẩn (rating=5)'): trả HTTP 200 OK sắp xếp mới nhất trước (đủ bình luận mẫu), SenderEmail luôn ẩn/rỗng bảo vệ PII. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 2. COM-COMMENT-0002 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Guest / kịch bản bình luận chuẩn (rating=5) / recipe 502 chưa có bình luận nào [COM-COMMENT-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0002 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Guest / kịch bản bình luận chuẩn (rating=5) / recipe 502 chưa có bình luận nào [COM-COMMENT-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với Guest / kịch bản bình luận chuẩn (rating=5) / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'kịch bản bình luận chuẩn (rating=5)': {"comment":"QA recipe comment","rating":5,"senderName":"Guest QA","senderEmail":"guest.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"QA recipe comment","rating":5,"senderName":"Guest QA","senderEmail":"guest.qa@example.test"}. Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Guest' gọi GET /api/recipes/501/comments (recipe 502 chưa có bình luận nào, biến thể 'kịch bản bình luận chuẩn (rating=5)'): trả HTTP 200 OK sắp xếp mới nhất trước (mảng rỗng []), SenderEmail luôn ẩn/rỗng bảo vệ PII. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 3. COM-COMMENT-0003 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Guest / bình luận kèm thông tin người gửi tùy chỉnh / recipe 501 đã có bình luận mẫu [COM-COMMENT-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0003 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Guest / bình luận kèm thông tin người gửi tùy chỉnh / recipe 501 đã có bình luận mẫu [COM-COMMENT-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với Guest / bình luận kèm thông tin người gửi tùy chỉnh / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'bình luận kèm thông tin người gửi tùy chỉnh': {"comment":"Crispy crust!","rating":4,"senderName":"Custom Name","senderEmail":"custom@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"Crispy crust!","rating":4,"senderName":"Custom Name","senderEmail":"custom@example.test"}. Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Guest' gọi GET /api/recipes/501/comments (recipe 501 đã có bình luận mẫu, biến thể 'bình luận kèm thông tin người gửi tùy chỉnh'): trả HTTP 200 OK sắp xếp mới nhất trước (đủ bình luận mẫu), SenderEmail luôn ẩn/rỗng bảo vệ PII. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 4. COM-COMMENT-0004 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Guest / bình luận kèm thông tin người gửi tùy chỉnh / recipe 502 chưa có bình luận nào [COM-COMMENT-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0004 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Guest / bình luận kèm thông tin người gửi tùy chỉnh / recipe 502 chưa có bình luận nào [COM-COMMENT-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với Guest / bình luận kèm thông tin người gửi tùy chỉnh / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'bình luận kèm thông tin người gửi tùy chỉnh': {"comment":"Crispy crust!","rating":4,"senderName":"Custom Name","senderEmail":"custom@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"Crispy crust!","rating":4,"senderName":"Custom Name","senderEmail":"custom@example.test"}. Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Guest' gọi GET /api/recipes/501/comments (recipe 502 chưa có bình luận nào, biến thể 'bình luận kèm thông tin người gửi tùy chỉnh'): trả HTTP 200 OK sắp xếp mới nhất trước (mảng rỗng []), SenderEmail luôn ẩn/rỗng bảo vệ PII. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 5. COM-COMMENT-0005 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Guest / bình luận chứa ký tự Unicode & HTML sentinel / recipe 501 đã có bình luận mẫu [COM-COMMENT-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0005 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Guest / bình luận chứa ký tự Unicode & HTML sentinel / recipe 501 đã có bình luận mẫu [COM-COMMENT-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với Guest / bình luận chứa ký tự Unicode & HTML sentinel / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'bình luận chứa ký tự Unicode & HTML sentinel': {"comment":"Ngon tuyệt <script>alert(1)</script>","rating":5,"senderName":"An","senderEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"Ngon tuyệt <script>alert(1)</script>","rating":5,"senderName":"An","senderEmail":"an@example.test"}. Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Guest' gọi GET /api/recipes/501/comments (recipe 501 đã có bình luận mẫu, biến thể 'bình luận chứa ký tự Unicode & HTML sentinel'): trả HTTP 200 OK sắp xếp mới nhất trước (đủ bình luận mẫu), SenderEmail luôn ẩn/rỗng bảo vệ PII. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 6. COM-COMMENT-0006 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Guest / bình luận chứa ký tự Unicode & HTML sentinel / recipe 502 chưa có bình luận nào [COM-COMMENT-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0006 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Guest / bình luận chứa ký tự Unicode & HTML sentinel / recipe 502 chưa có bình luận nào [COM-COMMENT-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với Guest / bình luận chứa ký tự Unicode & HTML sentinel / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'bình luận chứa ký tự Unicode & HTML sentinel': {"comment":"Ngon tuyệt <script>alert(1)</script>","rating":5,"senderName":"An","senderEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"Ngon tuyệt <script>alert(1)</script>","rating":5,"senderName":"An","senderEmail":"an@example.test"}. Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Guest' gọi GET /api/recipes/501/comments (recipe 502 chưa có bình luận nào, biến thể 'bình luận chứa ký tự Unicode & HTML sentinel'): trả HTTP 200 OK sắp xếp mới nhất trước (mảng rỗng []), SenderEmail luôn ẩn/rỗng bảo vệ PII. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 7. COM-COMMENT-0007 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Guest / route recipeId không hợp lệ (recipeId=0) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0007 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Guest / route recipeId không hợp lệ (recipeId=0) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với Guest / route recipeId không hợp lệ (recipeId=0) / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'route recipeId không hợp lệ (recipeId=0)': route /api/recipes/0/comments (hoặc /api/v1/recipes/0/comments). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: route /api/recipes/0/comments (hoặc /api/v1/recipes/0/comments). Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Guest' gọi GET trên recipeId=0 (recipe 501 đã có bình luận mẫu): trả HTTP 400 Bad Request Range validation; không đọc/ghi bình luận. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 8. COM-COMMENT-0008 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Guest / route recipeId không hợp lệ (recipeId=0) / recipe 502 chưa có bình luận nào [COM-COMMENT-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0008 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Guest / route recipeId không hợp lệ (recipeId=0) / recipe 502 chưa có bình luận nào [COM-COMMENT-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với Guest / route recipeId không hợp lệ (recipeId=0) / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'route recipeId không hợp lệ (recipeId=0)': route /api/recipes/0/comments (hoặc /api/v1/recipes/0/comments). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: route /api/recipes/0/comments (hoặc /api/v1/recipes/0/comments). Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Guest' gọi GET trên recipeId=0 (recipe 502 chưa có bình luận nào): trả HTTP 400 Bad Request Range validation; không đọc/ghi bình luận. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 9. COM-COMMENT-0009 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Guest / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 501 đã có bình luận mẫu [COM-COMMENT-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0009 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Guest / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 501 đã có bình luận mẫu [COM-COMMENT-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với Guest / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'nội dung comment vượt ngưỡng 5.001 ký tự': POST body có comment dài 5.001 ký tự (GET không dùng body). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: POST body có comment dài 5.001 ký tự (GET không dùng body). Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Guest' gọi GET /api/recipes/501/comments (recipe 501 đã có bình luận mẫu, biến thể 'nội dung comment vượt ngưỡng 5.001 ký tự'): trả HTTP 200 OK sắp xếp mới nhất trước (đủ bình luận mẫu), SenderEmail luôn ẩn/rỗng bảo vệ PII. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 10. COM-COMMENT-0010 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Guest / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 502 chưa có bình luận nào [COM-COMMENT-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0010 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Guest / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 502 chưa có bình luận nào [COM-COMMENT-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với Guest / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'nội dung comment vượt ngưỡng 5.001 ký tự': POST body có comment dài 5.001 ký tự (GET không dùng body). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: POST body có comment dài 5.001 ký tự (GET không dùng body). Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Guest' gọi GET /api/recipes/501/comments (recipe 502 chưa có bình luận nào, biến thể 'nội dung comment vượt ngưỡng 5.001 ký tự'): trả HTTP 200 OK sắp xếp mới nhất trước (mảng rỗng []), SenderEmail luôn ẩn/rỗng bảo vệ PII. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 11. COM-COMMENT-0011 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member còn hạn / kịch bản bình luận chuẩn (rating=5) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0011 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member còn hạn / kịch bản bình luận chuẩn (rating=5) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với Member còn hạn / kịch bản bình luận chuẩn (rating=5) / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'kịch bản bình luận chuẩn (rating=5)': {"comment":"QA recipe comment","rating":5,"senderName":"Guest QA","senderEmail":"guest.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"QA recipe comment","rating":5,"senderName":"Guest QA","senderEmail":"guest.qa@example.test"}. Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Member còn hạn' gọi GET /api/recipes/501/comments (recipe 501 đã có bình luận mẫu, biến thể 'kịch bản bình luận chuẩn (rating=5)'): trả HTTP 200 OK sắp xếp mới nhất trước (đủ bình luận mẫu), SenderEmail luôn ẩn/rỗng bảo vệ PII. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 12. COM-COMMENT-0012 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member còn hạn / kịch bản bình luận chuẩn (rating=5) / recipe 502 chưa có bình luận nào [COM-COMMENT-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0012 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member còn hạn / kịch bản bình luận chuẩn (rating=5) / recipe 502 chưa có bình luận nào [COM-COMMENT-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với Member còn hạn / kịch bản bình luận chuẩn (rating=5) / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'kịch bản bình luận chuẩn (rating=5)': {"comment":"QA recipe comment","rating":5,"senderName":"Guest QA","senderEmail":"guest.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"QA recipe comment","rating":5,"senderName":"Guest QA","senderEmail":"guest.qa@example.test"}. Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Member còn hạn' gọi GET /api/recipes/501/comments (recipe 502 chưa có bình luận nào, biến thể 'kịch bản bình luận chuẩn (rating=5)'): trả HTTP 200 OK sắp xếp mới nhất trước (mảng rỗng []), SenderEmail luôn ẩn/rỗng bảo vệ PII. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 13. COM-COMMENT-0013 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member còn hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 501 đã có bình luận mẫu [COM-COMMENT-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0013 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member còn hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 501 đã có bình luận mẫu [COM-COMMENT-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với Member còn hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'bình luận kèm thông tin người gửi tùy chỉnh': {"comment":"Crispy crust!","rating":4,"senderName":"Custom Name","senderEmail":"custom@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"Crispy crust!","rating":4,"senderName":"Custom Name","senderEmail":"custom@example.test"}. Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Member còn hạn' gọi GET /api/recipes/501/comments (recipe 501 đã có bình luận mẫu, biến thể 'bình luận kèm thông tin người gửi tùy chỉnh'): trả HTTP 200 OK sắp xếp mới nhất trước (đủ bình luận mẫu), SenderEmail luôn ẩn/rỗng bảo vệ PII. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 14. COM-COMMENT-0014 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member còn hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 502 chưa có bình luận nào [COM-COMMENT-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0014 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member còn hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 502 chưa có bình luận nào [COM-COMMENT-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với Member còn hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'bình luận kèm thông tin người gửi tùy chỉnh': {"comment":"Crispy crust!","rating":4,"senderName":"Custom Name","senderEmail":"custom@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"Crispy crust!","rating":4,"senderName":"Custom Name","senderEmail":"custom@example.test"}. Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Member còn hạn' gọi GET /api/recipes/501/comments (recipe 502 chưa có bình luận nào, biến thể 'bình luận kèm thông tin người gửi tùy chỉnh'): trả HTTP 200 OK sắp xếp mới nhất trước (mảng rỗng []), SenderEmail luôn ẩn/rỗng bảo vệ PII. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 15. COM-COMMENT-0015 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member còn hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 501 đã có bình luận mẫu [COM-COMMENT-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0015 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member còn hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 501 đã có bình luận mẫu [COM-COMMENT-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với Member còn hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'bình luận chứa ký tự Unicode & HTML sentinel': {"comment":"Ngon tuyệt <script>alert(1)</script>","rating":5,"senderName":"An","senderEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"Ngon tuyệt <script>alert(1)</script>","rating":5,"senderName":"An","senderEmail":"an@example.test"}. Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Member còn hạn' gọi GET /api/recipes/501/comments (recipe 501 đã có bình luận mẫu, biến thể 'bình luận chứa ký tự Unicode & HTML sentinel'): trả HTTP 200 OK sắp xếp mới nhất trước (đủ bình luận mẫu), SenderEmail luôn ẩn/rỗng bảo vệ PII. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 16. COM-COMMENT-0016 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member còn hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 502 chưa có bình luận nào [COM-COMMENT-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0016 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member còn hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 502 chưa có bình luận nào [COM-COMMENT-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với Member còn hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'bình luận chứa ký tự Unicode & HTML sentinel': {"comment":"Ngon tuyệt <script>alert(1)</script>","rating":5,"senderName":"An","senderEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"Ngon tuyệt <script>alert(1)</script>","rating":5,"senderName":"An","senderEmail":"an@example.test"}. Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Member còn hạn' gọi GET /api/recipes/501/comments (recipe 502 chưa có bình luận nào, biến thể 'bình luận chứa ký tự Unicode & HTML sentinel'): trả HTTP 200 OK sắp xếp mới nhất trước (mảng rỗng []), SenderEmail luôn ẩn/rỗng bảo vệ PII. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 17. COM-COMMENT-0017 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member còn hạn / route recipeId không hợp lệ (recipeId=0) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0017 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member còn hạn / route recipeId không hợp lệ (recipeId=0) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với Member còn hạn / route recipeId không hợp lệ (recipeId=0) / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'route recipeId không hợp lệ (recipeId=0)': route /api/recipes/0/comments (hoặc /api/v1/recipes/0/comments). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: route /api/recipes/0/comments (hoặc /api/v1/recipes/0/comments). Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Member còn hạn' gọi GET trên recipeId=0 (recipe 501 đã có bình luận mẫu): trả HTTP 400 Bad Request Range validation; không đọc/ghi bình luận. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 18. COM-COMMENT-0018 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member còn hạn / route recipeId không hợp lệ (recipeId=0) / recipe 502 chưa có bình luận nào [COM-COMMENT-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0018 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member còn hạn / route recipeId không hợp lệ (recipeId=0) / recipe 502 chưa có bình luận nào [COM-COMMENT-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với Member còn hạn / route recipeId không hợp lệ (recipeId=0) / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'route recipeId không hợp lệ (recipeId=0)': route /api/recipes/0/comments (hoặc /api/v1/recipes/0/comments). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: route /api/recipes/0/comments (hoặc /api/v1/recipes/0/comments). Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Member còn hạn' gọi GET trên recipeId=0 (recipe 502 chưa có bình luận nào): trả HTTP 400 Bad Request Range validation; không đọc/ghi bình luận. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 19. COM-COMMENT-0019 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member còn hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 501 đã có bình luận mẫu [COM-COMMENT-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0019 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member còn hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 501 đã có bình luận mẫu [COM-COMMENT-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với Member còn hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'nội dung comment vượt ngưỡng 5.001 ký tự': POST body có comment dài 5.001 ký tự (GET không dùng body). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: POST body có comment dài 5.001 ký tự (GET không dùng body). Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Member còn hạn' gọi GET /api/recipes/501/comments (recipe 501 đã có bình luận mẫu, biến thể 'nội dung comment vượt ngưỡng 5.001 ký tự'): trả HTTP 200 OK sắp xếp mới nhất trước (đủ bình luận mẫu), SenderEmail luôn ẩn/rỗng bảo vệ PII. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 20. COM-COMMENT-0020 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member còn hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 502 chưa có bình luận nào [COM-COMMENT-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0020 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member còn hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 502 chưa có bình luận nào [COM-COMMENT-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với Member còn hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'nội dung comment vượt ngưỡng 5.001 ký tự': POST body có comment dài 5.001 ký tự (GET không dùng body). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: POST body có comment dài 5.001 ký tự (GET không dùng body). Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Member còn hạn' gọi GET /api/recipes/501/comments (recipe 502 chưa có bình luận nào, biến thể 'nội dung comment vượt ngưỡng 5.001 ký tự'): trả HTTP 200 OK sắp xếp mới nhất trước (mảng rỗng []), SenderEmail luôn ẩn/rỗng bảo vệ PII. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 21. COM-COMMENT-0021 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member hết hạn / kịch bản bình luận chuẩn (rating=5) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0021 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member hết hạn / kịch bản bình luận chuẩn (rating=5) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với Member hết hạn / kịch bản bình luận chuẩn (rating=5) / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'Member hết hạn' (Bearer QA_MEMBER_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'kịch bản bình luận chuẩn (rating=5)': {"comment":"QA recipe comment","rating":5,"senderName":"Guest QA","senderEmail":"guest.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn; auth: Bearer QA_MEMBER_EXPIRED. Request: {"comment":"QA recipe comment","rating":5,"senderName":"Guest QA","senderEmail":"guest.qa@example.test"}. Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Member hết hạn' gọi GET /api/recipes/501/comments (recipe 501 đã có bình luận mẫu, biến thể 'kịch bản bình luận chuẩn (rating=5)'): trả HTTP 200 OK sắp xếp mới nhất trước (đủ bình luận mẫu), SenderEmail luôn ẩn/rỗng bảo vệ PII. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 22. COM-COMMENT-0022 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member hết hạn / kịch bản bình luận chuẩn (rating=5) / recipe 502 chưa có bình luận nào [COM-COMMENT-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0022 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member hết hạn / kịch bản bình luận chuẩn (rating=5) / recipe 502 chưa có bình luận nào [COM-COMMENT-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với Member hết hạn / kịch bản bình luận chuẩn (rating=5) / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'Member hết hạn' (Bearer QA_MEMBER_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'kịch bản bình luận chuẩn (rating=5)': {"comment":"QA recipe comment","rating":5,"senderName":"Guest QA","senderEmail":"guest.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn; auth: Bearer QA_MEMBER_EXPIRED. Request: {"comment":"QA recipe comment","rating":5,"senderName":"Guest QA","senderEmail":"guest.qa@example.test"}. Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Member hết hạn' gọi GET /api/recipes/501/comments (recipe 502 chưa có bình luận nào, biến thể 'kịch bản bình luận chuẩn (rating=5)'): trả HTTP 200 OK sắp xếp mới nhất trước (mảng rỗng []), SenderEmail luôn ẩn/rỗng bảo vệ PII. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 23. COM-COMMENT-0023 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member hết hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 501 đã có bình luận mẫu [COM-COMMENT-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0023 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member hết hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 501 đã có bình luận mẫu [COM-COMMENT-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với Member hết hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'Member hết hạn' (Bearer QA_MEMBER_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'bình luận kèm thông tin người gửi tùy chỉnh': {"comment":"Crispy crust!","rating":4,"senderName":"Custom Name","senderEmail":"custom@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn; auth: Bearer QA_MEMBER_EXPIRED. Request: {"comment":"Crispy crust!","rating":4,"senderName":"Custom Name","senderEmail":"custom@example.test"}. Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Member hết hạn' gọi GET /api/recipes/501/comments (recipe 501 đã có bình luận mẫu, biến thể 'bình luận kèm thông tin người gửi tùy chỉnh'): trả HTTP 200 OK sắp xếp mới nhất trước (đủ bình luận mẫu), SenderEmail luôn ẩn/rỗng bảo vệ PII. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 24. COM-COMMENT-0024 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member hết hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 502 chưa có bình luận nào [COM-COMMENT-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0024 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member hết hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 502 chưa có bình luận nào [COM-COMMENT-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với Member hết hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'Member hết hạn' (Bearer QA_MEMBER_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'bình luận kèm thông tin người gửi tùy chỉnh': {"comment":"Crispy crust!","rating":4,"senderName":"Custom Name","senderEmail":"custom@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn; auth: Bearer QA_MEMBER_EXPIRED. Request: {"comment":"Crispy crust!","rating":4,"senderName":"Custom Name","senderEmail":"custom@example.test"}. Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Member hết hạn' gọi GET /api/recipes/501/comments (recipe 502 chưa có bình luận nào, biến thể 'bình luận kèm thông tin người gửi tùy chỉnh'): trả HTTP 200 OK sắp xếp mới nhất trước (mảng rỗng []), SenderEmail luôn ẩn/rỗng bảo vệ PII. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 25. COM-COMMENT-0025 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member hết hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 501 đã có bình luận mẫu [COM-COMMENT-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0025 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member hết hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 501 đã có bình luận mẫu [COM-COMMENT-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với Member hết hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'Member hết hạn' (Bearer QA_MEMBER_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'bình luận chứa ký tự Unicode & HTML sentinel': {"comment":"Ngon tuyệt <script>alert(1)</script>","rating":5,"senderName":"An","senderEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn; auth: Bearer QA_MEMBER_EXPIRED. Request: {"comment":"Ngon tuyệt <script>alert(1)</script>","rating":5,"senderName":"An","senderEmail":"an@example.test"}. Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Member hết hạn' gọi GET /api/recipes/501/comments (recipe 501 đã có bình luận mẫu, biến thể 'bình luận chứa ký tự Unicode & HTML sentinel'): trả HTTP 200 OK sắp xếp mới nhất trước (đủ bình luận mẫu), SenderEmail luôn ẩn/rỗng bảo vệ PII. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 26. COM-COMMENT-0026 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member hết hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 502 chưa có bình luận nào [COM-COMMENT-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0026 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member hết hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 502 chưa có bình luận nào [COM-COMMENT-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với Member hết hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'Member hết hạn' (Bearer QA_MEMBER_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'bình luận chứa ký tự Unicode & HTML sentinel': {"comment":"Ngon tuyệt <script>alert(1)</script>","rating":5,"senderName":"An","senderEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn; auth: Bearer QA_MEMBER_EXPIRED. Request: {"comment":"Ngon tuyệt <script>alert(1)</script>","rating":5,"senderName":"An","senderEmail":"an@example.test"}. Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Member hết hạn' gọi GET /api/recipes/501/comments (recipe 502 chưa có bình luận nào, biến thể 'bình luận chứa ký tự Unicode & HTML sentinel'): trả HTTP 200 OK sắp xếp mới nhất trước (mảng rỗng []), SenderEmail luôn ẩn/rỗng bảo vệ PII. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 27. COM-COMMENT-0027 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member hết hạn / route recipeId không hợp lệ (recipeId=0) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0027 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member hết hạn / route recipeId không hợp lệ (recipeId=0) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với Member hết hạn / route recipeId không hợp lệ (recipeId=0) / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'Member hết hạn' (Bearer QA_MEMBER_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'route recipeId không hợp lệ (recipeId=0)': route /api/recipes/0/comments (hoặc /api/v1/recipes/0/comments). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn; auth: Bearer QA_MEMBER_EXPIRED. Request: route /api/recipes/0/comments (hoặc /api/v1/recipes/0/comments). Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Member hết hạn' gọi GET trên recipeId=0 (recipe 501 đã có bình luận mẫu): trả HTTP 400 Bad Request Range validation; không đọc/ghi bình luận. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 28. COM-COMMENT-0028 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member hết hạn / route recipeId không hợp lệ (recipeId=0) / recipe 502 chưa có bình luận nào [COM-COMMENT-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0028 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member hết hạn / route recipeId không hợp lệ (recipeId=0) / recipe 502 chưa có bình luận nào [COM-COMMENT-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với Member hết hạn / route recipeId không hợp lệ (recipeId=0) / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'Member hết hạn' (Bearer QA_MEMBER_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'route recipeId không hợp lệ (recipeId=0)': route /api/recipes/0/comments (hoặc /api/v1/recipes/0/comments). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn; auth: Bearer QA_MEMBER_EXPIRED. Request: route /api/recipes/0/comments (hoặc /api/v1/recipes/0/comments). Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Member hết hạn' gọi GET trên recipeId=0 (recipe 502 chưa có bình luận nào): trả HTTP 400 Bad Request Range validation; không đọc/ghi bình luận. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 29. COM-COMMENT-0029 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member hết hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 501 đã có bình luận mẫu [COM-COMMENT-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0029 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member hết hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 501 đã có bình luận mẫu [COM-COMMENT-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với Member hết hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'Member hết hạn' (Bearer QA_MEMBER_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'nội dung comment vượt ngưỡng 5.001 ký tự': POST body có comment dài 5.001 ký tự (GET không dùng body). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn; auth: Bearer QA_MEMBER_EXPIRED. Request: POST body có comment dài 5.001 ký tự (GET không dùng body). Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Member hết hạn' gọi GET /api/recipes/501/comments (recipe 501 đã có bình luận mẫu, biến thể 'nội dung comment vượt ngưỡng 5.001 ký tự'): trả HTTP 200 OK sắp xếp mới nhất trước (đủ bình luận mẫu), SenderEmail luôn ẩn/rỗng bảo vệ PII. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 30. COM-COMMENT-0030 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member hết hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 502 chưa có bình luận nào [COM-COMMENT-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0030 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Member hết hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 502 chưa có bình luận nào [COM-COMMENT-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với Member hết hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'Member hết hạn' (Bearer QA_MEMBER_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'nội dung comment vượt ngưỡng 5.001 ký tự': POST body có comment dài 5.001 ký tự (GET không dùng body). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn; auth: Bearer QA_MEMBER_EXPIRED. Request: POST body có comment dài 5.001 ký tự (GET không dùng body). Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Member hết hạn' gọi GET /api/recipes/501/comments (recipe 502 chưa có bình luận nào, biến thể 'nội dung comment vượt ngưỡng 5.001 ký tự'): trả HTTP 200 OK sắp xếp mới nhất trước (mảng rỗng []), SenderEmail luôn ẩn/rỗng bảo vệ PII. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 31. COM-COMMENT-0031 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Admin / kịch bản bình luận chuẩn (rating=5) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0031 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Admin / kịch bản bình luận chuẩn (rating=5) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với Admin / kịch bản bình luận chuẩn (rating=5) / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'kịch bản bình luận chuẩn (rating=5)': {"comment":"QA recipe comment","rating":5,"senderName":"Guest QA","senderEmail":"guest.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"QA recipe comment","rating":5,"senderName":"Guest QA","senderEmail":"guest.qa@example.test"}. Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Admin' gọi GET /api/recipes/501/comments (recipe 501 đã có bình luận mẫu, biến thể 'kịch bản bình luận chuẩn (rating=5)'): trả HTTP 200 OK sắp xếp mới nhất trước (đủ bình luận mẫu), SenderEmail luôn ẩn/rỗng bảo vệ PII. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 32. COM-COMMENT-0032 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Admin / kịch bản bình luận chuẩn (rating=5) / recipe 502 chưa có bình luận nào [COM-COMMENT-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0032 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Admin / kịch bản bình luận chuẩn (rating=5) / recipe 502 chưa có bình luận nào [COM-COMMENT-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với Admin / kịch bản bình luận chuẩn (rating=5) / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'kịch bản bình luận chuẩn (rating=5)': {"comment":"QA recipe comment","rating":5,"senderName":"Guest QA","senderEmail":"guest.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"QA recipe comment","rating":5,"senderName":"Guest QA","senderEmail":"guest.qa@example.test"}. Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Admin' gọi GET /api/recipes/501/comments (recipe 502 chưa có bình luận nào, biến thể 'kịch bản bình luận chuẩn (rating=5)'): trả HTTP 200 OK sắp xếp mới nhất trước (mảng rỗng []), SenderEmail luôn ẩn/rỗng bảo vệ PII. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 33. COM-COMMENT-0033 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Admin / bình luận kèm thông tin người gửi tùy chỉnh / recipe 501 đã có bình luận mẫu [COM-COMMENT-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0033 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Admin / bình luận kèm thông tin người gửi tùy chỉnh / recipe 501 đã có bình luận mẫu [COM-COMMENT-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với Admin / bình luận kèm thông tin người gửi tùy chỉnh / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'bình luận kèm thông tin người gửi tùy chỉnh': {"comment":"Crispy crust!","rating":4,"senderName":"Custom Name","senderEmail":"custom@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"Crispy crust!","rating":4,"senderName":"Custom Name","senderEmail":"custom@example.test"}. Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Admin' gọi GET /api/recipes/501/comments (recipe 501 đã có bình luận mẫu, biến thể 'bình luận kèm thông tin người gửi tùy chỉnh'): trả HTTP 200 OK sắp xếp mới nhất trước (đủ bình luận mẫu), SenderEmail luôn ẩn/rỗng bảo vệ PII. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 34. COM-COMMENT-0034 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Admin / bình luận kèm thông tin người gửi tùy chỉnh / recipe 502 chưa có bình luận nào [COM-COMMENT-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0034 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Admin / bình luận kèm thông tin người gửi tùy chỉnh / recipe 502 chưa có bình luận nào [COM-COMMENT-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với Admin / bình luận kèm thông tin người gửi tùy chỉnh / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'bình luận kèm thông tin người gửi tùy chỉnh': {"comment":"Crispy crust!","rating":4,"senderName":"Custom Name","senderEmail":"custom@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"Crispy crust!","rating":4,"senderName":"Custom Name","senderEmail":"custom@example.test"}. Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Admin' gọi GET /api/recipes/501/comments (recipe 502 chưa có bình luận nào, biến thể 'bình luận kèm thông tin người gửi tùy chỉnh'): trả HTTP 200 OK sắp xếp mới nhất trước (mảng rỗng []), SenderEmail luôn ẩn/rỗng bảo vệ PII. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 35. COM-COMMENT-0035 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Admin / bình luận chứa ký tự Unicode & HTML sentinel / recipe 501 đã có bình luận mẫu [COM-COMMENT-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0035 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Admin / bình luận chứa ký tự Unicode & HTML sentinel / recipe 501 đã có bình luận mẫu [COM-COMMENT-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với Admin / bình luận chứa ký tự Unicode & HTML sentinel / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'bình luận chứa ký tự Unicode & HTML sentinel': {"comment":"Ngon tuyệt <script>alert(1)</script>","rating":5,"senderName":"An","senderEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"Ngon tuyệt <script>alert(1)</script>","rating":5,"senderName":"An","senderEmail":"an@example.test"}. Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Admin' gọi GET /api/recipes/501/comments (recipe 501 đã có bình luận mẫu, biến thể 'bình luận chứa ký tự Unicode & HTML sentinel'): trả HTTP 200 OK sắp xếp mới nhất trước (đủ bình luận mẫu), SenderEmail luôn ẩn/rỗng bảo vệ PII. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 36. COM-COMMENT-0036 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Admin / bình luận chứa ký tự Unicode & HTML sentinel / recipe 502 chưa có bình luận nào [COM-COMMENT-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0036 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Admin / bình luận chứa ký tự Unicode & HTML sentinel / recipe 502 chưa có bình luận nào [COM-COMMENT-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với Admin / bình luận chứa ký tự Unicode & HTML sentinel / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'bình luận chứa ký tự Unicode & HTML sentinel': {"comment":"Ngon tuyệt <script>alert(1)</script>","rating":5,"senderName":"An","senderEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"Ngon tuyệt <script>alert(1)</script>","rating":5,"senderName":"An","senderEmail":"an@example.test"}. Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Admin' gọi GET /api/recipes/501/comments (recipe 502 chưa có bình luận nào, biến thể 'bình luận chứa ký tự Unicode & HTML sentinel'): trả HTTP 200 OK sắp xếp mới nhất trước (mảng rỗng []), SenderEmail luôn ẩn/rỗng bảo vệ PII. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 37. COM-COMMENT-0037 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Admin / route recipeId không hợp lệ (recipeId=0) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0037 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Admin / route recipeId không hợp lệ (recipeId=0) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với Admin / route recipeId không hợp lệ (recipeId=0) / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'route recipeId không hợp lệ (recipeId=0)': route /api/recipes/0/comments (hoặc /api/v1/recipes/0/comments). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: route /api/recipes/0/comments (hoặc /api/v1/recipes/0/comments). Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Admin' gọi GET trên recipeId=0 (recipe 501 đã có bình luận mẫu): trả HTTP 400 Bad Request Range validation; không đọc/ghi bình luận. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 38. COM-COMMENT-0038 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Admin / route recipeId không hợp lệ (recipeId=0) / recipe 502 chưa có bình luận nào [COM-COMMENT-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0038 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Admin / route recipeId không hợp lệ (recipeId=0) / recipe 502 chưa có bình luận nào [COM-COMMENT-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với Admin / route recipeId không hợp lệ (recipeId=0) / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'route recipeId không hợp lệ (recipeId=0)': route /api/recipes/0/comments (hoặc /api/v1/recipes/0/comments). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: route /api/recipes/0/comments (hoặc /api/v1/recipes/0/comments). Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Admin' gọi GET trên recipeId=0 (recipe 502 chưa có bình luận nào): trả HTTP 400 Bad Request Range validation; không đọc/ghi bình luận. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 39. COM-COMMENT-0039 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Admin / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 501 đã có bình luận mẫu [COM-COMMENT-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0039 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Admin / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 501 đã có bình luận mẫu [COM-COMMENT-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với Admin / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'nội dung comment vượt ngưỡng 5.001 ký tự': POST body có comment dài 5.001 ký tự (GET không dùng body). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: POST body có comment dài 5.001 ký tự (GET không dùng body). Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Admin' gọi GET /api/recipes/501/comments (recipe 501 đã có bình luận mẫu, biến thể 'nội dung comment vượt ngưỡng 5.001 ký tự'): trả HTTP 200 OK sắp xếp mới nhất trước (đủ bình luận mẫu), SenderEmail luôn ẩn/rỗng bảo vệ PII. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 40. COM-COMMENT-0040 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Admin / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 502 chưa có bình luận nào [COM-COMMENT-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0040 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — Admin / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 502 chưa có bình luận nào [COM-COMMENT-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với Admin / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'nội dung comment vượt ngưỡng 5.001 ký tự': POST body có comment dài 5.001 ký tự (GET không dùng body). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: POST body có comment dài 5.001 ký tự (GET không dùng body). Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Admin' gọi GET /api/recipes/501/comments (recipe 502 chưa có bình luận nào, biến thể 'nội dung comment vượt ngưỡng 5.001 ký tự'): trả HTTP 200 OK sắp xếp mới nhất trước (mảng rỗng []), SenderEmail luôn ẩn/rỗng bảo vệ PII. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 41. COM-COMMENT-0041 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — token sai/hết hạn / kịch bản bình luận chuẩn (rating=5) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0041 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — token sai/hết hạn / kịch bản bình luận chuẩn (rating=5) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với token sai/hết hạn / kịch bản bình luận chuẩn (rating=5) / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'kịch bản bình luận chuẩn (rating=5)': {"comment":"QA recipe comment","rating":5,"senderName":"Guest QA","senderEmail":"guest.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: {"comment":"QA recipe comment","rating":5,"senderName":"Guest QA","senderEmail":"guest.qa@example.test"}. Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'token sai/hết hạn' gọi GET /api/recipes/501/comments (recipe 501 đã có bình luận mẫu, biến thể 'kịch bản bình luận chuẩn (rating=5)'): trả HTTP 200 OK sắp xếp mới nhất trước (đủ bình luận mẫu), SenderEmail luôn ẩn/rỗng bảo vệ PII. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 42. COM-COMMENT-0042 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — token sai/hết hạn / kịch bản bình luận chuẩn (rating=5) / recipe 502 chưa có bình luận nào [COM-COMMENT-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0042 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — token sai/hết hạn / kịch bản bình luận chuẩn (rating=5) / recipe 502 chưa có bình luận nào [COM-COMMENT-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với token sai/hết hạn / kịch bản bình luận chuẩn (rating=5) / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'kịch bản bình luận chuẩn (rating=5)': {"comment":"QA recipe comment","rating":5,"senderName":"Guest QA","senderEmail":"guest.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: {"comment":"QA recipe comment","rating":5,"senderName":"Guest QA","senderEmail":"guest.qa@example.test"}. Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'token sai/hết hạn' gọi GET /api/recipes/501/comments (recipe 502 chưa có bình luận nào, biến thể 'kịch bản bình luận chuẩn (rating=5)'): trả HTTP 200 OK sắp xếp mới nhất trước (mảng rỗng []), SenderEmail luôn ẩn/rỗng bảo vệ PII. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 43. COM-COMMENT-0043 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — token sai/hết hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 501 đã có bình luận mẫu [COM-COMMENT-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0043 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — token sai/hết hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 501 đã có bình luận mẫu [COM-COMMENT-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với token sai/hết hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'bình luận kèm thông tin người gửi tùy chỉnh': {"comment":"Crispy crust!","rating":4,"senderName":"Custom Name","senderEmail":"custom@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: {"comment":"Crispy crust!","rating":4,"senderName":"Custom Name","senderEmail":"custom@example.test"}. Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'token sai/hết hạn' gọi GET /api/recipes/501/comments (recipe 501 đã có bình luận mẫu, biến thể 'bình luận kèm thông tin người gửi tùy chỉnh'): trả HTTP 200 OK sắp xếp mới nhất trước (đủ bình luận mẫu), SenderEmail luôn ẩn/rỗng bảo vệ PII. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 44. COM-COMMENT-0044 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — token sai/hết hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 502 chưa có bình luận nào [COM-COMMENT-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0044 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — token sai/hết hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 502 chưa có bình luận nào [COM-COMMENT-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với token sai/hết hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'bình luận kèm thông tin người gửi tùy chỉnh': {"comment":"Crispy crust!","rating":4,"senderName":"Custom Name","senderEmail":"custom@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: {"comment":"Crispy crust!","rating":4,"senderName":"Custom Name","senderEmail":"custom@example.test"}. Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'token sai/hết hạn' gọi GET /api/recipes/501/comments (recipe 502 chưa có bình luận nào, biến thể 'bình luận kèm thông tin người gửi tùy chỉnh'): trả HTTP 200 OK sắp xếp mới nhất trước (mảng rỗng []), SenderEmail luôn ẩn/rỗng bảo vệ PII. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 45. COM-COMMENT-0045 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — token sai/hết hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 501 đã có bình luận mẫu [COM-COMMENT-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0045 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — token sai/hết hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 501 đã có bình luận mẫu [COM-COMMENT-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với token sai/hết hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'bình luận chứa ký tự Unicode & HTML sentinel': {"comment":"Ngon tuyệt <script>alert(1)</script>","rating":5,"senderName":"An","senderEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: {"comment":"Ngon tuyệt <script>alert(1)</script>","rating":5,"senderName":"An","senderEmail":"an@example.test"}. Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'token sai/hết hạn' gọi GET /api/recipes/501/comments (recipe 501 đã có bình luận mẫu, biến thể 'bình luận chứa ký tự Unicode & HTML sentinel'): trả HTTP 200 OK sắp xếp mới nhất trước (đủ bình luận mẫu), SenderEmail luôn ẩn/rỗng bảo vệ PII. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 46. COM-COMMENT-0046 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — token sai/hết hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 502 chưa có bình luận nào [COM-COMMENT-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0046 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — token sai/hết hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 502 chưa có bình luận nào [COM-COMMENT-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với token sai/hết hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'bình luận chứa ký tự Unicode & HTML sentinel': {"comment":"Ngon tuyệt <script>alert(1)</script>","rating":5,"senderName":"An","senderEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: {"comment":"Ngon tuyệt <script>alert(1)</script>","rating":5,"senderName":"An","senderEmail":"an@example.test"}. Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'token sai/hết hạn' gọi GET /api/recipes/501/comments (recipe 502 chưa có bình luận nào, biến thể 'bình luận chứa ký tự Unicode & HTML sentinel'): trả HTTP 200 OK sắp xếp mới nhất trước (mảng rỗng []), SenderEmail luôn ẩn/rỗng bảo vệ PII. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 47. COM-COMMENT-0047 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — token sai/hết hạn / route recipeId không hợp lệ (recipeId=0) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0047 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — token sai/hết hạn / route recipeId không hợp lệ (recipeId=0) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với token sai/hết hạn / route recipeId không hợp lệ (recipeId=0) / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'route recipeId không hợp lệ (recipeId=0)': route /api/recipes/0/comments (hoặc /api/v1/recipes/0/comments). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: route /api/recipes/0/comments (hoặc /api/v1/recipes/0/comments). Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'token sai/hết hạn' gọi GET trên recipeId=0 (recipe 501 đã có bình luận mẫu): trả HTTP 400 Bad Request Range validation; không đọc/ghi bình luận. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 48. COM-COMMENT-0048 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — token sai/hết hạn / route recipeId không hợp lệ (recipeId=0) / recipe 502 chưa có bình luận nào [COM-COMMENT-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0048 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — token sai/hết hạn / route recipeId không hợp lệ (recipeId=0) / recipe 502 chưa có bình luận nào [COM-COMMENT-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với token sai/hết hạn / route recipeId không hợp lệ (recipeId=0) / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'route recipeId không hợp lệ (recipeId=0)': route /api/recipes/0/comments (hoặc /api/v1/recipes/0/comments). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: route /api/recipes/0/comments (hoặc /api/v1/recipes/0/comments). Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'token sai/hết hạn' gọi GET trên recipeId=0 (recipe 502 chưa có bình luận nào): trả HTTP 400 Bad Request Range validation; không đọc/ghi bình luận. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 49. COM-COMMENT-0049 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — token sai/hết hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 501 đã có bình luận mẫu [COM-COMMENT-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0049 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — token sai/hết hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 501 đã có bình luận mẫu [COM-COMMENT-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với token sai/hết hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'nội dung comment vượt ngưỡng 5.001 ký tự': POST body có comment dài 5.001 ký tự (GET không dùng body). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: POST body có comment dài 5.001 ký tự (GET không dùng body). Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'token sai/hết hạn' gọi GET /api/recipes/501/comments (recipe 501 đã có bình luận mẫu, biến thể 'nội dung comment vượt ngưỡng 5.001 ký tự'): trả HTTP 200 OK sắp xếp mới nhất trước (đủ bình luận mẫu), SenderEmail luôn ẩn/rỗng bảo vệ PII. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 50. COM-COMMENT-0050 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — token sai/hết hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 502 chưa có bình luận nào [COM-COMMENT-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0050 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [GET /api/recipes/501/comments] — token sai/hết hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 502 chưa có bình luận nào [COM-COMMENT-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại GET /api/recipes/501/comments với token sai/hết hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/recipes/501/comments với vector 'nội dung comment vượt ngưỡng 5.001 ký tự': POST body có comment dài 5.001 ký tự (GET không dùng body). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: POST body có comment dài 5.001 ký tự (GET không dùng body). Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: GET /api/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'token sai/hết hạn' gọi GET /api/recipes/501/comments (recipe 502 chưa có bình luận nào, biến thể 'nội dung comment vượt ngưỡng 5.001 ký tự'): trả HTTP 200 OK sắp xếp mới nhất trước (mảng rỗng []), SenderEmail luôn ẩn/rỗng bảo vệ PII. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 51. COM-COMMENT-0051 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Guest / kịch bản bình luận chuẩn (rating=5) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0051 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Guest / kịch bản bình luận chuẩn (rating=5) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với Guest / kịch bản bình luận chuẩn (rating=5) / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'kịch bản bình luận chuẩn (rating=5)': {"comment":"QA recipe comment","rating":5,"senderName":"Guest QA","senderEmail":"guest.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"QA recipe comment","rating":5,"senderName":"Guest QA","senderEmail":"guest.qa@example.test"}. Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/v1/recipes/501/comments ('kịch bản bình luận chuẩn (rating=5)', 'recipe 501 đã có bình luận mẫu'): trả HTTP 201 Created, gắn RecipeId từ route, lưu bình luận khách và ẩn SenderEmail trên DTO trả về và ghi 1 FeedbackSubmitted outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 52. COM-COMMENT-0052 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Guest / kịch bản bình luận chuẩn (rating=5) / recipe 502 chưa có bình luận nào [COM-COMMENT-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0052 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Guest / kịch bản bình luận chuẩn (rating=5) / recipe 502 chưa có bình luận nào [COM-COMMENT-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với Guest / kịch bản bình luận chuẩn (rating=5) / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'kịch bản bình luận chuẩn (rating=5)': {"comment":"QA recipe comment","rating":5,"senderName":"Guest QA","senderEmail":"guest.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"QA recipe comment","rating":5,"senderName":"Guest QA","senderEmail":"guest.qa@example.test"}. Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/v1/recipes/501/comments ('kịch bản bình luận chuẩn (rating=5)', 'recipe 502 chưa có bình luận nào'): trả HTTP 201 Created, gắn RecipeId từ route, lưu bình luận khách và ẩn SenderEmail trên DTO trả về và ghi 1 FeedbackSubmitted outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 53. COM-COMMENT-0053 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Guest / bình luận kèm thông tin người gửi tùy chỉnh / recipe 501 đã có bình luận mẫu [COM-COMMENT-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0053 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Guest / bình luận kèm thông tin người gửi tùy chỉnh / recipe 501 đã có bình luận mẫu [COM-COMMENT-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với Guest / bình luận kèm thông tin người gửi tùy chỉnh / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'bình luận kèm thông tin người gửi tùy chỉnh': {"comment":"Crispy crust!","rating":4,"senderName":"Custom Name","senderEmail":"custom@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"Crispy crust!","rating":4,"senderName":"Custom Name","senderEmail":"custom@example.test"}. Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/v1/recipes/501/comments ('bình luận kèm thông tin người gửi tùy chỉnh', 'recipe 501 đã có bình luận mẫu'): trả HTTP 201 Created, gắn RecipeId từ route, lưu bình luận khách và ẩn SenderEmail trên DTO trả về và ghi 1 FeedbackSubmitted outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 54. COM-COMMENT-0054 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Guest / bình luận kèm thông tin người gửi tùy chỉnh / recipe 502 chưa có bình luận nào [COM-COMMENT-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0054 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Guest / bình luận kèm thông tin người gửi tùy chỉnh / recipe 502 chưa có bình luận nào [COM-COMMENT-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với Guest / bình luận kèm thông tin người gửi tùy chỉnh / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'bình luận kèm thông tin người gửi tùy chỉnh': {"comment":"Crispy crust!","rating":4,"senderName":"Custom Name","senderEmail":"custom@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"Crispy crust!","rating":4,"senderName":"Custom Name","senderEmail":"custom@example.test"}. Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/v1/recipes/501/comments ('bình luận kèm thông tin người gửi tùy chỉnh', 'recipe 502 chưa có bình luận nào'): trả HTTP 201 Created, gắn RecipeId từ route, lưu bình luận khách và ẩn SenderEmail trên DTO trả về và ghi 1 FeedbackSubmitted outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 55. COM-COMMENT-0055 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Guest / bình luận chứa ký tự Unicode & HTML sentinel / recipe 501 đã có bình luận mẫu [COM-COMMENT-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0055 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Guest / bình luận chứa ký tự Unicode & HTML sentinel / recipe 501 đã có bình luận mẫu [COM-COMMENT-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với Guest / bình luận chứa ký tự Unicode & HTML sentinel / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'bình luận chứa ký tự Unicode & HTML sentinel': {"comment":"Ngon tuyệt <script>alert(1)</script>","rating":5,"senderName":"An","senderEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"Ngon tuyệt <script>alert(1)</script>","rating":5,"senderName":"An","senderEmail":"an@example.test"}. Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/v1/recipes/501/comments ('bình luận chứa ký tự Unicode & HTML sentinel', 'recipe 501 đã có bình luận mẫu'): trả HTTP 201 Created, gắn RecipeId từ route, lưu bình luận khách và ẩn SenderEmail trên DTO trả về và ghi 1 FeedbackSubmitted outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 56. COM-COMMENT-0056 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Guest / bình luận chứa ký tự Unicode & HTML sentinel / recipe 502 chưa có bình luận nào [COM-COMMENT-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0056 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Guest / bình luận chứa ký tự Unicode & HTML sentinel / recipe 502 chưa có bình luận nào [COM-COMMENT-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với Guest / bình luận chứa ký tự Unicode & HTML sentinel / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'bình luận chứa ký tự Unicode & HTML sentinel': {"comment":"Ngon tuyệt <script>alert(1)</script>","rating":5,"senderName":"An","senderEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"Ngon tuyệt <script>alert(1)</script>","rating":5,"senderName":"An","senderEmail":"an@example.test"}. Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/v1/recipes/501/comments ('bình luận chứa ký tự Unicode & HTML sentinel', 'recipe 502 chưa có bình luận nào'): trả HTTP 201 Created, gắn RecipeId từ route, lưu bình luận khách và ẩn SenderEmail trên DTO trả về và ghi 1 FeedbackSubmitted outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 57. COM-COMMENT-0057 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Guest / route recipeId không hợp lệ (recipeId=0) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0057 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Guest / route recipeId không hợp lệ (recipeId=0) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với Guest / route recipeId không hợp lệ (recipeId=0) / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'route recipeId không hợp lệ (recipeId=0)': route /api/recipes/0/comments (hoặc /api/v1/recipes/0/comments). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: route /api/recipes/0/comments (hoặc /api/v1/recipes/0/comments). Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Guest' gọi POST trên recipeId=0 (recipe 501 đã có bình luận mẫu): trả HTTP 400 Bad Request Range validation; không đọc/ghi bình luận. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 58. COM-COMMENT-0058 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Guest / route recipeId không hợp lệ (recipeId=0) / recipe 502 chưa có bình luận nào [COM-COMMENT-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0058 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Guest / route recipeId không hợp lệ (recipeId=0) / recipe 502 chưa có bình luận nào [COM-COMMENT-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với Guest / route recipeId không hợp lệ (recipeId=0) / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'route recipeId không hợp lệ (recipeId=0)': route /api/recipes/0/comments (hoặc /api/v1/recipes/0/comments). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: route /api/recipes/0/comments (hoặc /api/v1/recipes/0/comments). Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Guest' gọi POST trên recipeId=0 (recipe 502 chưa có bình luận nào): trả HTTP 400 Bad Request Range validation; không đọc/ghi bình luận. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 59. COM-COMMENT-0059 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Guest / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 501 đã có bình luận mẫu [COM-COMMENT-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0059 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Guest / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 501 đã có bình luận mẫu [COM-COMMENT-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với Guest / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'nội dung comment vượt ngưỡng 5.001 ký tự': POST body có comment dài 5.001 ký tự (GET không dùng body). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: POST body có comment dài 5.001 ký tự (GET không dùng body). Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Guest' gọi POST /api/v1/recipes/501/comments comment dài 5.001 ký tự (recipe 501 đã có bình luận mẫu): trả HTTP 400 Bad Request MaxLength validation; không lưu bình luận hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 60. COM-COMMENT-0060 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Guest / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 502 chưa có bình luận nào [COM-COMMENT-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0060 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Guest / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 502 chưa có bình luận nào [COM-COMMENT-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với Guest / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'nội dung comment vượt ngưỡng 5.001 ký tự': POST body có comment dài 5.001 ký tự (GET không dùng body). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: POST body có comment dài 5.001 ký tự (GET không dùng body). Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Guest' gọi POST /api/v1/recipes/501/comments comment dài 5.001 ký tự (recipe 502 chưa có bình luận nào): trả HTTP 400 Bad Request MaxLength validation; không lưu bình luận hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 61. COM-COMMENT-0061 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member còn hạn / kịch bản bình luận chuẩn (rating=5) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0061 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member còn hạn / kịch bản bình luận chuẩn (rating=5) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với Member còn hạn / kịch bản bình luận chuẩn (rating=5) / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'kịch bản bình luận chuẩn (rating=5)': {"comment":"QA recipe comment","rating":5,"senderName":"Guest QA","senderEmail":"guest.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"QA recipe comment","rating":5,"senderName":"Guest QA","senderEmail":"guest.qa@example.test"}. Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/v1/recipes/501/comments ('kịch bản bình luận chuẩn (rating=5)', 'recipe 501 đã có bình luận mẫu'): trả HTTP 201 Created, gắn RecipeId từ route, gắn bình luận theo danh tính JWT của Member còn hạn và ẩn SenderEmail công khai và ghi 1 FeedbackSubmitted outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 62. COM-COMMENT-0062 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member còn hạn / kịch bản bình luận chuẩn (rating=5) / recipe 502 chưa có bình luận nào [COM-COMMENT-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0062 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member còn hạn / kịch bản bình luận chuẩn (rating=5) / recipe 502 chưa có bình luận nào [COM-COMMENT-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với Member còn hạn / kịch bản bình luận chuẩn (rating=5) / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'kịch bản bình luận chuẩn (rating=5)': {"comment":"QA recipe comment","rating":5,"senderName":"Guest QA","senderEmail":"guest.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"QA recipe comment","rating":5,"senderName":"Guest QA","senderEmail":"guest.qa@example.test"}. Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/v1/recipes/501/comments ('kịch bản bình luận chuẩn (rating=5)', 'recipe 502 chưa có bình luận nào'): trả HTTP 201 Created, gắn RecipeId từ route, gắn bình luận theo danh tính JWT của Member còn hạn và ẩn SenderEmail công khai và ghi 1 FeedbackSubmitted outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 63. COM-COMMENT-0063 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member còn hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 501 đã có bình luận mẫu [COM-COMMENT-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0063 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member còn hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 501 đã có bình luận mẫu [COM-COMMENT-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với Member còn hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'bình luận kèm thông tin người gửi tùy chỉnh': {"comment":"Crispy crust!","rating":4,"senderName":"Custom Name","senderEmail":"custom@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"Crispy crust!","rating":4,"senderName":"Custom Name","senderEmail":"custom@example.test"}. Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/v1/recipes/501/comments ('bình luận kèm thông tin người gửi tùy chỉnh', 'recipe 501 đã có bình luận mẫu'): trả HTTP 201 Created, gắn RecipeId từ route, gắn bình luận theo danh tính JWT của Member còn hạn và ẩn SenderEmail công khai và ghi 1 FeedbackSubmitted outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 64. COM-COMMENT-0064 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member còn hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 502 chưa có bình luận nào [COM-COMMENT-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0064 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member còn hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 502 chưa có bình luận nào [COM-COMMENT-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với Member còn hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'bình luận kèm thông tin người gửi tùy chỉnh': {"comment":"Crispy crust!","rating":4,"senderName":"Custom Name","senderEmail":"custom@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"Crispy crust!","rating":4,"senderName":"Custom Name","senderEmail":"custom@example.test"}. Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/v1/recipes/501/comments ('bình luận kèm thông tin người gửi tùy chỉnh', 'recipe 502 chưa có bình luận nào'): trả HTTP 201 Created, gắn RecipeId từ route, gắn bình luận theo danh tính JWT của Member còn hạn và ẩn SenderEmail công khai và ghi 1 FeedbackSubmitted outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 65. COM-COMMENT-0065 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member còn hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 501 đã có bình luận mẫu [COM-COMMENT-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0065 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member còn hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 501 đã có bình luận mẫu [COM-COMMENT-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với Member còn hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'bình luận chứa ký tự Unicode & HTML sentinel': {"comment":"Ngon tuyệt <script>alert(1)</script>","rating":5,"senderName":"An","senderEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"Ngon tuyệt <script>alert(1)</script>","rating":5,"senderName":"An","senderEmail":"an@example.test"}. Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/v1/recipes/501/comments ('bình luận chứa ký tự Unicode & HTML sentinel', 'recipe 501 đã có bình luận mẫu'): trả HTTP 201 Created, gắn RecipeId từ route, gắn bình luận theo danh tính JWT của Member còn hạn và ẩn SenderEmail công khai và ghi 1 FeedbackSubmitted outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 66. COM-COMMENT-0066 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member còn hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 502 chưa có bình luận nào [COM-COMMENT-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0066 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member còn hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 502 chưa có bình luận nào [COM-COMMENT-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với Member còn hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'bình luận chứa ký tự Unicode & HTML sentinel': {"comment":"Ngon tuyệt <script>alert(1)</script>","rating":5,"senderName":"An","senderEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"Ngon tuyệt <script>alert(1)</script>","rating":5,"senderName":"An","senderEmail":"an@example.test"}. Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/v1/recipes/501/comments ('bình luận chứa ký tự Unicode & HTML sentinel', 'recipe 502 chưa có bình luận nào'): trả HTTP 201 Created, gắn RecipeId từ route, gắn bình luận theo danh tính JWT của Member còn hạn và ẩn SenderEmail công khai và ghi 1 FeedbackSubmitted outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 67. COM-COMMENT-0067 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member còn hạn / route recipeId không hợp lệ (recipeId=0) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0067 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member còn hạn / route recipeId không hợp lệ (recipeId=0) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với Member còn hạn / route recipeId không hợp lệ (recipeId=0) / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'route recipeId không hợp lệ (recipeId=0)': route /api/recipes/0/comments (hoặc /api/v1/recipes/0/comments). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: route /api/recipes/0/comments (hoặc /api/v1/recipes/0/comments). Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Member còn hạn' gọi POST trên recipeId=0 (recipe 501 đã có bình luận mẫu): trả HTTP 400 Bad Request Range validation; không đọc/ghi bình luận. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 68. COM-COMMENT-0068 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member còn hạn / route recipeId không hợp lệ (recipeId=0) / recipe 502 chưa có bình luận nào [COM-COMMENT-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0068 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member còn hạn / route recipeId không hợp lệ (recipeId=0) / recipe 502 chưa có bình luận nào [COM-COMMENT-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với Member còn hạn / route recipeId không hợp lệ (recipeId=0) / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'route recipeId không hợp lệ (recipeId=0)': route /api/recipes/0/comments (hoặc /api/v1/recipes/0/comments). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: route /api/recipes/0/comments (hoặc /api/v1/recipes/0/comments). Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Member còn hạn' gọi POST trên recipeId=0 (recipe 502 chưa có bình luận nào): trả HTTP 400 Bad Request Range validation; không đọc/ghi bình luận. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 69. COM-COMMENT-0069 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member còn hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 501 đã có bình luận mẫu [COM-COMMENT-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0069 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member còn hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 501 đã có bình luận mẫu [COM-COMMENT-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với Member còn hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'nội dung comment vượt ngưỡng 5.001 ký tự': POST body có comment dài 5.001 ký tự (GET không dùng body). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: POST body có comment dài 5.001 ký tự (GET không dùng body). Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Member còn hạn' gọi POST /api/v1/recipes/501/comments comment dài 5.001 ký tự (recipe 501 đã có bình luận mẫu): trả HTTP 400 Bad Request MaxLength validation; không lưu bình luận hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 70. COM-COMMENT-0070 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member còn hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 502 chưa có bình luận nào [COM-COMMENT-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0070 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member còn hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 502 chưa có bình luận nào [COM-COMMENT-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với Member còn hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'nội dung comment vượt ngưỡng 5.001 ký tự': POST body có comment dài 5.001 ký tự (GET không dùng body). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: POST body có comment dài 5.001 ký tự (GET không dùng body). Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Member còn hạn' gọi POST /api/v1/recipes/501/comments comment dài 5.001 ký tự (recipe 502 chưa có bình luận nào): trả HTTP 400 Bad Request MaxLength validation; không lưu bình luận hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 71. COM-COMMENT-0071 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member hết hạn / kịch bản bình luận chuẩn (rating=5) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0071 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member hết hạn / kịch bản bình luận chuẩn (rating=5) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với Member hết hạn / kịch bản bình luận chuẩn (rating=5) / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'Member hết hạn' (Bearer QA_MEMBER_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'kịch bản bình luận chuẩn (rating=5)': {"comment":"QA recipe comment","rating":5,"senderName":"Guest QA","senderEmail":"guest.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn; auth: Bearer QA_MEMBER_EXPIRED. Request: {"comment":"QA recipe comment","rating":5,"senderName":"Guest QA","senderEmail":"guest.qa@example.test"}. Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Member hết hạn gọi POST /api/v1/recipes/501/comments ('kịch bản bình luận chuẩn (rating=5)', 'recipe 501 đã có bình luận mẫu'): trả HTTP 201 Created, gắn RecipeId từ route, gắn bình luận theo danh tính JWT của Member hết hạn và ẩn SenderEmail công khai và ghi 1 FeedbackSubmitted outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 72. COM-COMMENT-0072 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member hết hạn / kịch bản bình luận chuẩn (rating=5) / recipe 502 chưa có bình luận nào [COM-COMMENT-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0072 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member hết hạn / kịch bản bình luận chuẩn (rating=5) / recipe 502 chưa có bình luận nào [COM-COMMENT-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với Member hết hạn / kịch bản bình luận chuẩn (rating=5) / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'Member hết hạn' (Bearer QA_MEMBER_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'kịch bản bình luận chuẩn (rating=5)': {"comment":"QA recipe comment","rating":5,"senderName":"Guest QA","senderEmail":"guest.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn; auth: Bearer QA_MEMBER_EXPIRED. Request: {"comment":"QA recipe comment","rating":5,"senderName":"Guest QA","senderEmail":"guest.qa@example.test"}. Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Member hết hạn gọi POST /api/v1/recipes/501/comments ('kịch bản bình luận chuẩn (rating=5)', 'recipe 502 chưa có bình luận nào'): trả HTTP 201 Created, gắn RecipeId từ route, gắn bình luận theo danh tính JWT của Member hết hạn và ẩn SenderEmail công khai và ghi 1 FeedbackSubmitted outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 73. COM-COMMENT-0073 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member hết hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 501 đã có bình luận mẫu [COM-COMMENT-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0073 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member hết hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 501 đã có bình luận mẫu [COM-COMMENT-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với Member hết hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'Member hết hạn' (Bearer QA_MEMBER_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'bình luận kèm thông tin người gửi tùy chỉnh': {"comment":"Crispy crust!","rating":4,"senderName":"Custom Name","senderEmail":"custom@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn; auth: Bearer QA_MEMBER_EXPIRED. Request: {"comment":"Crispy crust!","rating":4,"senderName":"Custom Name","senderEmail":"custom@example.test"}. Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Member hết hạn gọi POST /api/v1/recipes/501/comments ('bình luận kèm thông tin người gửi tùy chỉnh', 'recipe 501 đã có bình luận mẫu'): trả HTTP 201 Created, gắn RecipeId từ route, gắn bình luận theo danh tính JWT của Member hết hạn và ẩn SenderEmail công khai và ghi 1 FeedbackSubmitted outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 74. COM-COMMENT-0074 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member hết hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 502 chưa có bình luận nào [COM-COMMENT-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0074 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member hết hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 502 chưa có bình luận nào [COM-COMMENT-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với Member hết hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'Member hết hạn' (Bearer QA_MEMBER_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'bình luận kèm thông tin người gửi tùy chỉnh': {"comment":"Crispy crust!","rating":4,"senderName":"Custom Name","senderEmail":"custom@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn; auth: Bearer QA_MEMBER_EXPIRED. Request: {"comment":"Crispy crust!","rating":4,"senderName":"Custom Name","senderEmail":"custom@example.test"}. Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Member hết hạn gọi POST /api/v1/recipes/501/comments ('bình luận kèm thông tin người gửi tùy chỉnh', 'recipe 502 chưa có bình luận nào'): trả HTTP 201 Created, gắn RecipeId từ route, gắn bình luận theo danh tính JWT của Member hết hạn và ẩn SenderEmail công khai và ghi 1 FeedbackSubmitted outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 75. COM-COMMENT-0075 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member hết hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 501 đã có bình luận mẫu [COM-COMMENT-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0075 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member hết hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 501 đã có bình luận mẫu [COM-COMMENT-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với Member hết hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'Member hết hạn' (Bearer QA_MEMBER_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'bình luận chứa ký tự Unicode & HTML sentinel': {"comment":"Ngon tuyệt <script>alert(1)</script>","rating":5,"senderName":"An","senderEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn; auth: Bearer QA_MEMBER_EXPIRED. Request: {"comment":"Ngon tuyệt <script>alert(1)</script>","rating":5,"senderName":"An","senderEmail":"an@example.test"}. Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Member hết hạn gọi POST /api/v1/recipes/501/comments ('bình luận chứa ký tự Unicode & HTML sentinel', 'recipe 501 đã có bình luận mẫu'): trả HTTP 201 Created, gắn RecipeId từ route, gắn bình luận theo danh tính JWT của Member hết hạn và ẩn SenderEmail công khai và ghi 1 FeedbackSubmitted outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 76. COM-COMMENT-0076 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member hết hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 502 chưa có bình luận nào [COM-COMMENT-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0076 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member hết hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 502 chưa có bình luận nào [COM-COMMENT-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với Member hết hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'Member hết hạn' (Bearer QA_MEMBER_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'bình luận chứa ký tự Unicode & HTML sentinel': {"comment":"Ngon tuyệt <script>alert(1)</script>","rating":5,"senderName":"An","senderEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn; auth: Bearer QA_MEMBER_EXPIRED. Request: {"comment":"Ngon tuyệt <script>alert(1)</script>","rating":5,"senderName":"An","senderEmail":"an@example.test"}. Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Member hết hạn gọi POST /api/v1/recipes/501/comments ('bình luận chứa ký tự Unicode & HTML sentinel', 'recipe 502 chưa có bình luận nào'): trả HTTP 201 Created, gắn RecipeId từ route, gắn bình luận theo danh tính JWT của Member hết hạn và ẩn SenderEmail công khai và ghi 1 FeedbackSubmitted outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 77. COM-COMMENT-0077 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member hết hạn / route recipeId không hợp lệ (recipeId=0) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0077 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member hết hạn / route recipeId không hợp lệ (recipeId=0) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với Member hết hạn / route recipeId không hợp lệ (recipeId=0) / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'Member hết hạn' (Bearer QA_MEMBER_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'route recipeId không hợp lệ (recipeId=0)': route /api/recipes/0/comments (hoặc /api/v1/recipes/0/comments). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn; auth: Bearer QA_MEMBER_EXPIRED. Request: route /api/recipes/0/comments (hoặc /api/v1/recipes/0/comments). Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Member hết hạn' gọi POST trên recipeId=0 (recipe 501 đã có bình luận mẫu): trả HTTP 400 Bad Request Range validation; không đọc/ghi bình luận. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 78. COM-COMMENT-0078 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member hết hạn / route recipeId không hợp lệ (recipeId=0) / recipe 502 chưa có bình luận nào [COM-COMMENT-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0078 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member hết hạn / route recipeId không hợp lệ (recipeId=0) / recipe 502 chưa có bình luận nào [COM-COMMENT-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với Member hết hạn / route recipeId không hợp lệ (recipeId=0) / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'Member hết hạn' (Bearer QA_MEMBER_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'route recipeId không hợp lệ (recipeId=0)': route /api/recipes/0/comments (hoặc /api/v1/recipes/0/comments). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn; auth: Bearer QA_MEMBER_EXPIRED. Request: route /api/recipes/0/comments (hoặc /api/v1/recipes/0/comments). Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Member hết hạn' gọi POST trên recipeId=0 (recipe 502 chưa có bình luận nào): trả HTTP 400 Bad Request Range validation; không đọc/ghi bình luận. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 79. COM-COMMENT-0079 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member hết hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 501 đã có bình luận mẫu [COM-COMMENT-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0079 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member hết hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 501 đã có bình luận mẫu [COM-COMMENT-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với Member hết hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'Member hết hạn' (Bearer QA_MEMBER_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'nội dung comment vượt ngưỡng 5.001 ký tự': POST body có comment dài 5.001 ký tự (GET không dùng body). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn; auth: Bearer QA_MEMBER_EXPIRED. Request: POST body có comment dài 5.001 ký tự (GET không dùng body). Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Member hết hạn' gọi POST /api/v1/recipes/501/comments comment dài 5.001 ký tự (recipe 501 đã có bình luận mẫu): trả HTTP 400 Bad Request MaxLength validation; không lưu bình luận hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 80. COM-COMMENT-0080 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member hết hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 502 chưa có bình luận nào [COM-COMMENT-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0080 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Member hết hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 502 chưa có bình luận nào [COM-COMMENT-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với Member hết hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'Member hết hạn' (Bearer QA_MEMBER_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'nội dung comment vượt ngưỡng 5.001 ký tự': POST body có comment dài 5.001 ký tự (GET không dùng body). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn; auth: Bearer QA_MEMBER_EXPIRED. Request: POST body có comment dài 5.001 ký tự (GET không dùng body). Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Member hết hạn' gọi POST /api/v1/recipes/501/comments comment dài 5.001 ký tự (recipe 502 chưa có bình luận nào): trả HTTP 400 Bad Request MaxLength validation; không lưu bình luận hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 81. COM-COMMENT-0081 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Admin / kịch bản bình luận chuẩn (rating=5) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0081 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Admin / kịch bản bình luận chuẩn (rating=5) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với Admin / kịch bản bình luận chuẩn (rating=5) / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'kịch bản bình luận chuẩn (rating=5)': {"comment":"QA recipe comment","rating":5,"senderName":"Guest QA","senderEmail":"guest.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"QA recipe comment","rating":5,"senderName":"Guest QA","senderEmail":"guest.qa@example.test"}. Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/v1/recipes/501/comments ('kịch bản bình luận chuẩn (rating=5)', 'recipe 501 đã có bình luận mẫu'): trả HTTP 201 Created, gắn RecipeId từ route, gắn bình luận theo danh tính JWT của Admin và ẩn SenderEmail công khai và ghi 1 FeedbackSubmitted outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 82. COM-COMMENT-0082 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Admin / kịch bản bình luận chuẩn (rating=5) / recipe 502 chưa có bình luận nào [COM-COMMENT-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0082 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Admin / kịch bản bình luận chuẩn (rating=5) / recipe 502 chưa có bình luận nào [COM-COMMENT-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với Admin / kịch bản bình luận chuẩn (rating=5) / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'kịch bản bình luận chuẩn (rating=5)': {"comment":"QA recipe comment","rating":5,"senderName":"Guest QA","senderEmail":"guest.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"QA recipe comment","rating":5,"senderName":"Guest QA","senderEmail":"guest.qa@example.test"}. Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/v1/recipes/501/comments ('kịch bản bình luận chuẩn (rating=5)', 'recipe 502 chưa có bình luận nào'): trả HTTP 201 Created, gắn RecipeId từ route, gắn bình luận theo danh tính JWT của Admin và ẩn SenderEmail công khai và ghi 1 FeedbackSubmitted outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 83. COM-COMMENT-0083 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Admin / bình luận kèm thông tin người gửi tùy chỉnh / recipe 501 đã có bình luận mẫu [COM-COMMENT-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0083 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Admin / bình luận kèm thông tin người gửi tùy chỉnh / recipe 501 đã có bình luận mẫu [COM-COMMENT-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với Admin / bình luận kèm thông tin người gửi tùy chỉnh / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'bình luận kèm thông tin người gửi tùy chỉnh': {"comment":"Crispy crust!","rating":4,"senderName":"Custom Name","senderEmail":"custom@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"Crispy crust!","rating":4,"senderName":"Custom Name","senderEmail":"custom@example.test"}. Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/v1/recipes/501/comments ('bình luận kèm thông tin người gửi tùy chỉnh', 'recipe 501 đã có bình luận mẫu'): trả HTTP 201 Created, gắn RecipeId từ route, gắn bình luận theo danh tính JWT của Admin và ẩn SenderEmail công khai và ghi 1 FeedbackSubmitted outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 84. COM-COMMENT-0084 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Admin / bình luận kèm thông tin người gửi tùy chỉnh / recipe 502 chưa có bình luận nào [COM-COMMENT-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0084 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Admin / bình luận kèm thông tin người gửi tùy chỉnh / recipe 502 chưa có bình luận nào [COM-COMMENT-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với Admin / bình luận kèm thông tin người gửi tùy chỉnh / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'bình luận kèm thông tin người gửi tùy chỉnh': {"comment":"Crispy crust!","rating":4,"senderName":"Custom Name","senderEmail":"custom@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"Crispy crust!","rating":4,"senderName":"Custom Name","senderEmail":"custom@example.test"}. Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/v1/recipes/501/comments ('bình luận kèm thông tin người gửi tùy chỉnh', 'recipe 502 chưa có bình luận nào'): trả HTTP 201 Created, gắn RecipeId từ route, gắn bình luận theo danh tính JWT của Admin và ẩn SenderEmail công khai và ghi 1 FeedbackSubmitted outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 85. COM-COMMENT-0085 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Admin / bình luận chứa ký tự Unicode & HTML sentinel / recipe 501 đã có bình luận mẫu [COM-COMMENT-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0085 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Admin / bình luận chứa ký tự Unicode & HTML sentinel / recipe 501 đã có bình luận mẫu [COM-COMMENT-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với Admin / bình luận chứa ký tự Unicode & HTML sentinel / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'bình luận chứa ký tự Unicode & HTML sentinel': {"comment":"Ngon tuyệt <script>alert(1)</script>","rating":5,"senderName":"An","senderEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"Ngon tuyệt <script>alert(1)</script>","rating":5,"senderName":"An","senderEmail":"an@example.test"}. Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/v1/recipes/501/comments ('bình luận chứa ký tự Unicode & HTML sentinel', 'recipe 501 đã có bình luận mẫu'): trả HTTP 201 Created, gắn RecipeId từ route, gắn bình luận theo danh tính JWT của Admin và ẩn SenderEmail công khai và ghi 1 FeedbackSubmitted outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 86. COM-COMMENT-0086 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Admin / bình luận chứa ký tự Unicode & HTML sentinel / recipe 502 chưa có bình luận nào [COM-COMMENT-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0086 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Admin / bình luận chứa ký tự Unicode & HTML sentinel / recipe 502 chưa có bình luận nào [COM-COMMENT-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với Admin / bình luận chứa ký tự Unicode & HTML sentinel / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'bình luận chứa ký tự Unicode & HTML sentinel': {"comment":"Ngon tuyệt <script>alert(1)</script>","rating":5,"senderName":"An","senderEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"Ngon tuyệt <script>alert(1)</script>","rating":5,"senderName":"An","senderEmail":"an@example.test"}. Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/v1/recipes/501/comments ('bình luận chứa ký tự Unicode & HTML sentinel', 'recipe 502 chưa có bình luận nào'): trả HTTP 201 Created, gắn RecipeId từ route, gắn bình luận theo danh tính JWT của Admin và ẩn SenderEmail công khai và ghi 1 FeedbackSubmitted outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 87. COM-COMMENT-0087 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Admin / route recipeId không hợp lệ (recipeId=0) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0087 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Admin / route recipeId không hợp lệ (recipeId=0) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với Admin / route recipeId không hợp lệ (recipeId=0) / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'route recipeId không hợp lệ (recipeId=0)': route /api/recipes/0/comments (hoặc /api/v1/recipes/0/comments). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: route /api/recipes/0/comments (hoặc /api/v1/recipes/0/comments). Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Admin' gọi POST trên recipeId=0 (recipe 501 đã có bình luận mẫu): trả HTTP 400 Bad Request Range validation; không đọc/ghi bình luận. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 88. COM-COMMENT-0088 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Admin / route recipeId không hợp lệ (recipeId=0) / recipe 502 chưa có bình luận nào [COM-COMMENT-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0088 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Admin / route recipeId không hợp lệ (recipeId=0) / recipe 502 chưa có bình luận nào [COM-COMMENT-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với Admin / route recipeId không hợp lệ (recipeId=0) / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'route recipeId không hợp lệ (recipeId=0)': route /api/recipes/0/comments (hoặc /api/v1/recipes/0/comments). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: route /api/recipes/0/comments (hoặc /api/v1/recipes/0/comments). Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Admin' gọi POST trên recipeId=0 (recipe 502 chưa có bình luận nào): trả HTTP 400 Bad Request Range validation; không đọc/ghi bình luận. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 89. COM-COMMENT-0089 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Admin / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 501 đã có bình luận mẫu [COM-COMMENT-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0089 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Admin / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 501 đã có bình luận mẫu [COM-COMMENT-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với Admin / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'nội dung comment vượt ngưỡng 5.001 ký tự': POST body có comment dài 5.001 ký tự (GET không dùng body). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: POST body có comment dài 5.001 ký tự (GET không dùng body). Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Admin' gọi POST /api/v1/recipes/501/comments comment dài 5.001 ký tự (recipe 501 đã có bình luận mẫu): trả HTTP 400 Bad Request MaxLength validation; không lưu bình luận hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 90. COM-COMMENT-0090 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Admin / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 502 chưa có bình luận nào [COM-COMMENT-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0090 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — Admin / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 502 chưa có bình luận nào [COM-COMMENT-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với Admin / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'nội dung comment vượt ngưỡng 5.001 ký tự': POST body có comment dài 5.001 ký tự (GET không dùng body). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: POST body có comment dài 5.001 ký tự (GET không dùng body). Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'Admin' gọi POST /api/v1/recipes/501/comments comment dài 5.001 ký tự (recipe 502 chưa có bình luận nào): trả HTTP 400 Bad Request MaxLength validation; không lưu bình luận hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 91. COM-COMMENT-0091 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — token sai/hết hạn / kịch bản bình luận chuẩn (rating=5) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0091 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — token sai/hết hạn / kịch bản bình luận chuẩn (rating=5) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với token sai/hết hạn / kịch bản bình luận chuẩn (rating=5) / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'kịch bản bình luận chuẩn (rating=5)': {"comment":"QA recipe comment","rating":5,"senderName":"Guest QA","senderEmail":"guest.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: {"comment":"QA recipe comment","rating":5,"senderName":"Guest QA","senderEmail":"guest.qa@example.test"}. Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Gọi POST /api/v1/recipes/501/comments kèm Bearer token sai/hết hạn ('kịch bản bình luận chuẩn (rating=5)', 'recipe 501 đã có bình luận mẫu'): middleware JWT từ chối 401 hoặc hạ về anonymous theo cấu hình [AllowAnonymous] hiện hành nhưng tuyệt đối không gắn nhầm UserId của bất kỳ thành viên nào. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 92. COM-COMMENT-0092 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — token sai/hết hạn / kịch bản bình luận chuẩn (rating=5) / recipe 502 chưa có bình luận nào [COM-COMMENT-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0092 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — token sai/hết hạn / kịch bản bình luận chuẩn (rating=5) / recipe 502 chưa có bình luận nào [COM-COMMENT-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với token sai/hết hạn / kịch bản bình luận chuẩn (rating=5) / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'kịch bản bình luận chuẩn (rating=5)': {"comment":"QA recipe comment","rating":5,"senderName":"Guest QA","senderEmail":"guest.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: {"comment":"QA recipe comment","rating":5,"senderName":"Guest QA","senderEmail":"guest.qa@example.test"}. Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Gọi POST /api/v1/recipes/501/comments kèm Bearer token sai/hết hạn ('kịch bản bình luận chuẩn (rating=5)', 'recipe 502 chưa có bình luận nào'): middleware JWT từ chối 401 hoặc hạ về anonymous theo cấu hình [AllowAnonymous] hiện hành nhưng tuyệt đối không gắn nhầm UserId của bất kỳ thành viên nào. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 93. COM-COMMENT-0093 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — token sai/hết hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 501 đã có bình luận mẫu [COM-COMMENT-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0093 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — token sai/hết hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 501 đã có bình luận mẫu [COM-COMMENT-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với token sai/hết hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'bình luận kèm thông tin người gửi tùy chỉnh': {"comment":"Crispy crust!","rating":4,"senderName":"Custom Name","senderEmail":"custom@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: {"comment":"Crispy crust!","rating":4,"senderName":"Custom Name","senderEmail":"custom@example.test"}. Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Gọi POST /api/v1/recipes/501/comments kèm Bearer token sai/hết hạn ('bình luận kèm thông tin người gửi tùy chỉnh', 'recipe 501 đã có bình luận mẫu'): middleware JWT từ chối 401 hoặc hạ về anonymous theo cấu hình [AllowAnonymous] hiện hành nhưng tuyệt đối không gắn nhầm UserId của bất kỳ thành viên nào. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 94. COM-COMMENT-0094 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — token sai/hết hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 502 chưa có bình luận nào [COM-COMMENT-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0094 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — token sai/hết hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 502 chưa có bình luận nào [COM-COMMENT-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với token sai/hết hạn / bình luận kèm thông tin người gửi tùy chỉnh / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'bình luận kèm thông tin người gửi tùy chỉnh': {"comment":"Crispy crust!","rating":4,"senderName":"Custom Name","senderEmail":"custom@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: {"comment":"Crispy crust!","rating":4,"senderName":"Custom Name","senderEmail":"custom@example.test"}. Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Gọi POST /api/v1/recipes/501/comments kèm Bearer token sai/hết hạn ('bình luận kèm thông tin người gửi tùy chỉnh', 'recipe 502 chưa có bình luận nào'): middleware JWT từ chối 401 hoặc hạ về anonymous theo cấu hình [AllowAnonymous] hiện hành nhưng tuyệt đối không gắn nhầm UserId của bất kỳ thành viên nào. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 95. COM-COMMENT-0095 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — token sai/hết hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 501 đã có bình luận mẫu [COM-COMMENT-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0095 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — token sai/hết hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 501 đã có bình luận mẫu [COM-COMMENT-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với token sai/hết hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'bình luận chứa ký tự Unicode & HTML sentinel': {"comment":"Ngon tuyệt <script>alert(1)</script>","rating":5,"senderName":"An","senderEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: {"comment":"Ngon tuyệt <script>alert(1)</script>","rating":5,"senderName":"An","senderEmail":"an@example.test"}. Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Gọi POST /api/v1/recipes/501/comments kèm Bearer token sai/hết hạn ('bình luận chứa ký tự Unicode & HTML sentinel', 'recipe 501 đã có bình luận mẫu'): middleware JWT từ chối 401 hoặc hạ về anonymous theo cấu hình [AllowAnonymous] hiện hành nhưng tuyệt đối không gắn nhầm UserId của bất kỳ thành viên nào. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 96. COM-COMMENT-0096 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — token sai/hết hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 502 chưa có bình luận nào [COM-COMMENT-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0096 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — token sai/hết hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 502 chưa có bình luận nào [COM-COMMENT-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với token sai/hết hạn / bình luận chứa ký tự Unicode & HTML sentinel / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'bình luận chứa ký tự Unicode & HTML sentinel': {"comment":"Ngon tuyệt <script>alert(1)</script>","rating":5,"senderName":"An","senderEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: {"comment":"Ngon tuyệt <script>alert(1)</script>","rating":5,"senderName":"An","senderEmail":"an@example.test"}. Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Gọi POST /api/v1/recipes/501/comments kèm Bearer token sai/hết hạn ('bình luận chứa ký tự Unicode & HTML sentinel', 'recipe 502 chưa có bình luận nào'): middleware JWT từ chối 401 hoặc hạ về anonymous theo cấu hình [AllowAnonymous] hiện hành nhưng tuyệt đối không gắn nhầm UserId của bất kỳ thành viên nào. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 97. COM-COMMENT-0097 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — token sai/hết hạn / route recipeId không hợp lệ (recipeId=0) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0097 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — token sai/hết hạn / route recipeId không hợp lệ (recipeId=0) / recipe 501 đã có bình luận mẫu [COM-COMMENT-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với token sai/hết hạn / route recipeId không hợp lệ (recipeId=0) / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'route recipeId không hợp lệ (recipeId=0)': route /api/recipes/0/comments (hoặc /api/v1/recipes/0/comments). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: route /api/recipes/0/comments (hoặc /api/v1/recipes/0/comments). Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'token sai/hết hạn' gọi POST trên recipeId=0 (recipe 501 đã có bình luận mẫu): trả HTTP 400 Bad Request Range validation; không đọc/ghi bình luận. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 98. COM-COMMENT-0098 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — token sai/hết hạn / route recipeId không hợp lệ (recipeId=0) / recipe 502 chưa có bình luận nào [COM-COMMENT-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0098 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — token sai/hết hạn / route recipeId không hợp lệ (recipeId=0) / recipe 502 chưa có bình luận nào [COM-COMMENT-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với token sai/hết hạn / route recipeId không hợp lệ (recipeId=0) / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'route recipeId không hợp lệ (recipeId=0)': route /api/recipes/0/comments (hoặc /api/v1/recipes/0/comments). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: route /api/recipes/0/comments (hoặc /api/v1/recipes/0/comments). Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'token sai/hết hạn' gọi POST trên recipeId=0 (recipe 502 chưa có bình luận nào): trả HTTP 400 Bad Request Range validation; không đọc/ghi bình luận. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 99. COM-COMMENT-0099 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — token sai/hết hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 501 đã có bình luận mẫu [COM-COMMENT-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0099 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — token sai/hết hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 501 đã có bình luận mẫu [COM-COMMENT-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với token sai/hết hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 501 đã có bình luận mẫu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'nội dung comment vượt ngưỡng 5.001 ký tự': POST body có comment dài 5.001 ký tự (GET không dùng body). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 501 đã có bình luận mẫu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: POST body có comment dài 5.001 ký tự (GET không dùng body). Fixture/precondition: RecipeId=501 có sẵn bình luận của cả Guest lẫn Member kèm email nhạy cảm. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'token sai/hết hạn' gọi POST /api/v1/recipes/501/comments comment dài 5.001 ký tự (recipe 501 đã có bình luận mẫu): trả HTTP 400 Bad Request MaxLength validation; không lưu bình luận hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 100. COM-COMMENT-0100 — Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — token sai/hết hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 502 chưa có bình luận nào [COM-COMMENT-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | COM-COMMENT-0100 |
| 3 | **Tên kiểm thử** | Đọc/ghi recipe comments và bảo vệ thông tin riêng tư [POST /api/v1/recipes/501/comments] — token sai/hết hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 502 chưa có bình luận nào [COM-COMMENT-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc/ghi recipe comments và bảo vệ thông tin riêng tư tại POST /api/v1/recipes/501/comments với token sai/hết hạn / nội dung comment vượt ngưỡng 5.001 ký tự / recipe 502 chưa có bình luận nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: RecipeId=502 khởi đầu 0 bình luận. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/recipes/501/comments với vector 'nội dung comment vượt ngưỡng 5.001 ký tự': POST body có comment dài 5.001 ký tự (GET không dùng body). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe 502 chưa có bình luận nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: POST body có comment dài 5.001 ký tự (GET không dùng body). Fixture/precondition: RecipeId=502 khởi đầu 0 bình luận. Route/action: POST /api/v1/recipes/501/comments. |
| 8 | **Kết quả mong đợi** | Với actor 'token sai/hết hạn' gọi POST /api/v1/recipes/501/comments comment dài 5.001 ký tự (recipe 502 chưa có bình luận nào): trả HTTP 400 Bad Request MaxLength validation; không lưu bình luận hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/RecipeCommentsController.cs; CommunityApplicationService.GetByRecipeAsync/CreateFeedbackAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |
