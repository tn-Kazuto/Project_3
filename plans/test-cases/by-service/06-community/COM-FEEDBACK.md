# COM-FEEDBACK — Gửi feedback

- **Service / Thư mục:** `06-community` — Community - Feedback - Share
- **Mã nguồn đối chiếu:** `services/community/`
- **Tổng số test case:** **180** (`Critical`: 0 · `Major`: 180 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `COM-FEEDBACK-0001` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / feedback tối thiểu hợp lệ / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0001] | Major | Untested |
| 2 | `COM-FEEDBACK-0002` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / feedback tối thiểu hợp lệ / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0002] | Major | Untested |
| 3 | `COM-FEEDBACK-0003` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / feedback tối thiểu hợp lệ / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0003] | Major | Untested |
| 4 | `COM-FEEDBACK-0004` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / feedback tối thiểu hợp lệ / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0004] | Major | Untested |
| 5 | `COM-FEEDBACK-0005` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / feedback tối thiểu hợp lệ / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0005] | Major | Untested |
| 6 | `COM-FEEDBACK-0006` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / feedback tối thiểu hợp lệ / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0006] | Major | Untested |
| 7 | `COM-FEEDBACK-0007` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / recipe feedback kèm HTTPS media / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0007] | Major | Untested |
| 8 | `COM-FEEDBACK-0008` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / recipe feedback kèm HTTPS media / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0008] | Major | Untested |
| 9 | `COM-FEEDBACK-0009` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / recipe feedback kèm HTTPS media / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0009] | Major | Untested |
| 10 | `COM-FEEDBACK-0010` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / recipe feedback kèm HTTPS media / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0010] | Major | Untested |
| 11 | `COM-FEEDBACK-0011` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / recipe feedback kèm HTTPS media / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0011] | Major | Untested |
| 12 | `COM-FEEDBACK-0012` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / recipe feedback kèm HTTPS media / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0012] | Major | Untested |
| 13 | `COM-FEEDBACK-0013` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / comment bỏ trống / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0013] | Major | Untested |
| 14 | `COM-FEEDBACK-0014` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / comment bỏ trống / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0014] | Major | Untested |
| 15 | `COM-FEEDBACK-0015` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / comment bỏ trống / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0015] | Major | Untested |
| 16 | `COM-FEEDBACK-0016` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / comment bỏ trống / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0016] | Major | Untested |
| 17 | `COM-FEEDBACK-0017` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / comment bỏ trống / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0017] | Major | Untested |
| 18 | `COM-FEEDBACK-0018` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / comment bỏ trống / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0018] | Major | Untested |
| 19 | `COM-FEEDBACK-0019` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / rating dưới biên (0) / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0019] | Major | Untested |
| 20 | `COM-FEEDBACK-0020` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / rating dưới biên (0) / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0020] | Major | Untested |
| 21 | `COM-FEEDBACK-0021` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / rating dưới biên (0) / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0021] | Major | Untested |
| 22 | `COM-FEEDBACK-0022` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / rating dưới biên (0) / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0022] | Major | Untested |
| 23 | `COM-FEEDBACK-0023` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / rating dưới biên (0) / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0023] | Major | Untested |
| 24 | `COM-FEEDBACK-0024` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / rating dưới biên (0) / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0024] | Major | Untested |
| 25 | `COM-FEEDBACK-0025` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / rating trên biên (6) / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0025] | Major | Untested |
| 26 | `COM-FEEDBACK-0026` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / rating trên biên (6) / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0026] | Major | Untested |
| 27 | `COM-FEEDBACK-0027` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / rating trên biên (6) / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0027] | Major | Untested |
| 28 | `COM-FEEDBACK-0028` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / rating trên biên (6) / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0028] | Major | Untested |
| 29 | `COM-FEEDBACK-0029` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / rating trên biên (6) / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0029] | Major | Untested |
| 30 | `COM-FEEDBACK-0030` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / rating trên biên (6) / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0030] | Major | Untested |
| 31 | `COM-FEEDBACK-0031` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / feedback tối thiểu hợp lệ / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0031] | Major | Untested |
| 32 | `COM-FEEDBACK-0032` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / feedback tối thiểu hợp lệ / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0032] | Major | Untested |
| 33 | `COM-FEEDBACK-0033` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / feedback tối thiểu hợp lệ / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0033] | Major | Untested |
| 34 | `COM-FEEDBACK-0034` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / feedback tối thiểu hợp lệ / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0034] | Major | Untested |
| 35 | `COM-FEEDBACK-0035` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / feedback tối thiểu hợp lệ / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0035] | Major | Untested |
| 36 | `COM-FEEDBACK-0036` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / feedback tối thiểu hợp lệ / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0036] | Major | Untested |
| 37 | `COM-FEEDBACK-0037` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / recipe feedback kèm HTTPS media / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0037] | Major | Untested |
| 38 | `COM-FEEDBACK-0038` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / recipe feedback kèm HTTPS media / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0038] | Major | Untested |
| 39 | `COM-FEEDBACK-0039` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / recipe feedback kèm HTTPS media / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0039] | Major | Untested |
| 40 | `COM-FEEDBACK-0040` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / recipe feedback kèm HTTPS media / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0040] | Major | Untested |
| 41 | `COM-FEEDBACK-0041` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / recipe feedback kèm HTTPS media / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0041] | Major | Untested |
| 42 | `COM-FEEDBACK-0042` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / recipe feedback kèm HTTPS media / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0042] | Major | Untested |
| 43 | `COM-FEEDBACK-0043` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / comment bỏ trống / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0043] | Major | Untested |
| 44 | `COM-FEEDBACK-0044` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / comment bỏ trống / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0044] | Major | Untested |
| 45 | `COM-FEEDBACK-0045` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / comment bỏ trống / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0045] | Major | Untested |
| 46 | `COM-FEEDBACK-0046` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / comment bỏ trống / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0046] | Major | Untested |
| 47 | `COM-FEEDBACK-0047` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / comment bỏ trống / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0047] | Major | Untested |
| 48 | `COM-FEEDBACK-0048` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / comment bỏ trống / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0048] | Major | Untested |
| 49 | `COM-FEEDBACK-0049` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / rating dưới biên (0) / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0049] | Major | Untested |
| 50 | `COM-FEEDBACK-0050` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / rating dưới biên (0) / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0050] | Major | Untested |
| 51 | `COM-FEEDBACK-0051` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / rating dưới biên (0) / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0051] | Major | Untested |
| 52 | `COM-FEEDBACK-0052` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / rating dưới biên (0) / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0052] | Major | Untested |
| 53 | `COM-FEEDBACK-0053` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / rating dưới biên (0) / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0053] | Major | Untested |
| 54 | `COM-FEEDBACK-0054` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / rating dưới biên (0) / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0054] | Major | Untested |
| 55 | `COM-FEEDBACK-0055` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / rating trên biên (6) / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0055] | Major | Untested |
| 56 | `COM-FEEDBACK-0056` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / rating trên biên (6) / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0056] | Major | Untested |
| 57 | `COM-FEEDBACK-0057` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / rating trên biên (6) / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0057] | Major | Untested |
| 58 | `COM-FEEDBACK-0058` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / rating trên biên (6) / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0058] | Major | Untested |
| 59 | `COM-FEEDBACK-0059` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / rating trên biên (6) / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0059] | Major | Untested |
| 60 | `COM-FEEDBACK-0060` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / rating trên biên (6) / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0060] | Major | Untested |
| 61 | `COM-FEEDBACK-0061` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / feedback tối thiểu hợp lệ / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0061] | Major | Untested |
| 62 | `COM-FEEDBACK-0062` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / feedback tối thiểu hợp lệ / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0062] | Major | Untested |
| 63 | `COM-FEEDBACK-0063` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / feedback tối thiểu hợp lệ / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0063] | Major | Untested |
| 64 | `COM-FEEDBACK-0064` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / feedback tối thiểu hợp lệ / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0064] | Major | Untested |
| 65 | `COM-FEEDBACK-0065` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / feedback tối thiểu hợp lệ / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0065] | Major | Untested |
| 66 | `COM-FEEDBACK-0066` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / feedback tối thiểu hợp lệ / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0066] | Major | Untested |
| 67 | `COM-FEEDBACK-0067` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / recipe feedback kèm HTTPS media / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0067] | Major | Untested |
| 68 | `COM-FEEDBACK-0068` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / recipe feedback kèm HTTPS media / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0068] | Major | Untested |
| 69 | `COM-FEEDBACK-0069` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / recipe feedback kèm HTTPS media / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0069] | Major | Untested |
| 70 | `COM-FEEDBACK-0070` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / recipe feedback kèm HTTPS media / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0070] | Major | Untested |
| 71 | `COM-FEEDBACK-0071` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / recipe feedback kèm HTTPS media / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0071] | Major | Untested |
| 72 | `COM-FEEDBACK-0072` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / recipe feedback kèm HTTPS media / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0072] | Major | Untested |
| 73 | `COM-FEEDBACK-0073` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / comment bỏ trống / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0073] | Major | Untested |
| 74 | `COM-FEEDBACK-0074` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / comment bỏ trống / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0074] | Major | Untested |
| 75 | `COM-FEEDBACK-0075` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / comment bỏ trống / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0075] | Major | Untested |
| 76 | `COM-FEEDBACK-0076` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / comment bỏ trống / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0076] | Major | Untested |
| 77 | `COM-FEEDBACK-0077` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / comment bỏ trống / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0077] | Major | Untested |
| 78 | `COM-FEEDBACK-0078` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / comment bỏ trống / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0078] | Major | Untested |
| 79 | `COM-FEEDBACK-0079` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / rating dưới biên (0) / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0079] | Major | Untested |
| 80 | `COM-FEEDBACK-0080` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / rating dưới biên (0) / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0080] | Major | Untested |
| 81 | `COM-FEEDBACK-0081` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / rating dưới biên (0) / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0081] | Major | Untested |
| 82 | `COM-FEEDBACK-0082` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / rating dưới biên (0) / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0082] | Major | Untested |
| 83 | `COM-FEEDBACK-0083` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / rating dưới biên (0) / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0083] | Major | Untested |
| 84 | `COM-FEEDBACK-0084` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / rating dưới biên (0) / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0084] | Major | Untested |
| 85 | `COM-FEEDBACK-0085` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / rating trên biên (6) / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0085] | Major | Untested |
| 86 | `COM-FEEDBACK-0086` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / rating trên biên (6) / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0086] | Major | Untested |
| 87 | `COM-FEEDBACK-0087` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / rating trên biên (6) / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0087] | Major | Untested |
| 88 | `COM-FEEDBACK-0088` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / rating trên biên (6) / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0088] | Major | Untested |
| 89 | `COM-FEEDBACK-0089` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / rating trên biên (6) / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0089] | Major | Untested |
| 90 | `COM-FEEDBACK-0090` | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / rating trên biên (6) / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0090] | Major | Untested |
| 91 | `COM-FEEDBACK-0091` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / feedback tối thiểu hợp lệ / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0091] | Major | Untested |
| 92 | `COM-FEEDBACK-0092` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / feedback tối thiểu hợp lệ / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0092] | Major | Untested |
| 93 | `COM-FEEDBACK-0093` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / feedback tối thiểu hợp lệ / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0093] | Major | Untested |
| 94 | `COM-FEEDBACK-0094` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / feedback tối thiểu hợp lệ / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0094] | Major | Untested |
| 95 | `COM-FEEDBACK-0095` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / feedback tối thiểu hợp lệ / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0095] | Major | Untested |
| 96 | `COM-FEEDBACK-0096` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / feedback tối thiểu hợp lệ / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0096] | Major | Untested |
| 97 | `COM-FEEDBACK-0097` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / recipe feedback kèm HTTPS media / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0097] | Major | Untested |
| 98 | `COM-FEEDBACK-0098` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / recipe feedback kèm HTTPS media / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0098] | Major | Untested |
| 99 | `COM-FEEDBACK-0099` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / recipe feedback kèm HTTPS media / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0099] | Major | Untested |
| 100 | `COM-FEEDBACK-0100` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / recipe feedback kèm HTTPS media / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0100] | Major | Untested |
| 101 | `COM-FEEDBACK-0101` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / recipe feedback kèm HTTPS media / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0101] | Major | Untested |
| 102 | `COM-FEEDBACK-0102` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / recipe feedback kèm HTTPS media / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0102] | Major | Untested |
| 103 | `COM-FEEDBACK-0103` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / comment bỏ trống / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0103] | Major | Untested |
| 104 | `COM-FEEDBACK-0104` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / comment bỏ trống / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0104] | Major | Untested |
| 105 | `COM-FEEDBACK-0105` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / comment bỏ trống / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0105] | Major | Untested |
| 106 | `COM-FEEDBACK-0106` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / comment bỏ trống / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0106] | Major | Untested |
| 107 | `COM-FEEDBACK-0107` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / comment bỏ trống / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0107] | Major | Untested |
| 108 | `COM-FEEDBACK-0108` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / comment bỏ trống / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0108] | Major | Untested |
| 109 | `COM-FEEDBACK-0109` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / rating dưới biên (0) / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0109] | Major | Untested |
| 110 | `COM-FEEDBACK-0110` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / rating dưới biên (0) / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0110] | Major | Untested |
| 111 | `COM-FEEDBACK-0111` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / rating dưới biên (0) / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0111] | Major | Untested |
| 112 | `COM-FEEDBACK-0112` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / rating dưới biên (0) / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0112] | Major | Untested |
| 113 | `COM-FEEDBACK-0113` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / rating dưới biên (0) / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0113] | Major | Untested |
| 114 | `COM-FEEDBACK-0114` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / rating dưới biên (0) / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0114] | Major | Untested |
| 115 | `COM-FEEDBACK-0115` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / rating trên biên (6) / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0115] | Major | Untested |
| 116 | `COM-FEEDBACK-0116` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / rating trên biên (6) / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0116] | Major | Untested |
| 117 | `COM-FEEDBACK-0117` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / rating trên biên (6) / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0117] | Major | Untested |
| 118 | `COM-FEEDBACK-0118` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / rating trên biên (6) / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0118] | Major | Untested |
| 119 | `COM-FEEDBACK-0119` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / rating trên biên (6) / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0119] | Major | Untested |
| 120 | `COM-FEEDBACK-0120` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / rating trên biên (6) / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0120] | Major | Untested |
| 121 | `COM-FEEDBACK-0121` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / feedback tối thiểu hợp lệ / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0121] | Major | Untested |
| 122 | `COM-FEEDBACK-0122` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / feedback tối thiểu hợp lệ / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0122] | Major | Untested |
| 123 | `COM-FEEDBACK-0123` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / feedback tối thiểu hợp lệ / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0123] | Major | Untested |
| 124 | `COM-FEEDBACK-0124` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / feedback tối thiểu hợp lệ / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0124] | Major | Untested |
| 125 | `COM-FEEDBACK-0125` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / feedback tối thiểu hợp lệ / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0125] | Major | Untested |
| 126 | `COM-FEEDBACK-0126` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / feedback tối thiểu hợp lệ / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0126] | Major | Untested |
| 127 | `COM-FEEDBACK-0127` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / recipe feedback kèm HTTPS media / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0127] | Major | Untested |
| 128 | `COM-FEEDBACK-0128` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / recipe feedback kèm HTTPS media / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0128] | Major | Untested |
| 129 | `COM-FEEDBACK-0129` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / recipe feedback kèm HTTPS media / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0129] | Major | Untested |
| 130 | `COM-FEEDBACK-0130` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / recipe feedback kèm HTTPS media / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0130] | Major | Untested |
| 131 | `COM-FEEDBACK-0131` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / recipe feedback kèm HTTPS media / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0131] | Major | Untested |
| 132 | `COM-FEEDBACK-0132` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / recipe feedback kèm HTTPS media / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0132] | Major | Untested |
| 133 | `COM-FEEDBACK-0133` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / comment bỏ trống / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0133] | Major | Untested |
| 134 | `COM-FEEDBACK-0134` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / comment bỏ trống / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0134] | Major | Untested |
| 135 | `COM-FEEDBACK-0135` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / comment bỏ trống / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0135] | Major | Untested |
| 136 | `COM-FEEDBACK-0136` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / comment bỏ trống / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0136] | Major | Untested |
| 137 | `COM-FEEDBACK-0137` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / comment bỏ trống / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0137] | Major | Untested |
| 138 | `COM-FEEDBACK-0138` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / comment bỏ trống / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0138] | Major | Untested |
| 139 | `COM-FEEDBACK-0139` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / rating dưới biên (0) / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0139] | Major | Untested |
| 140 | `COM-FEEDBACK-0140` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / rating dưới biên (0) / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0140] | Major | Untested |
| 141 | `COM-FEEDBACK-0141` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / rating dưới biên (0) / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0141] | Major | Untested |
| 142 | `COM-FEEDBACK-0142` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / rating dưới biên (0) / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0142] | Major | Untested |
| 143 | `COM-FEEDBACK-0143` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / rating dưới biên (0) / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0143] | Major | Untested |
| 144 | `COM-FEEDBACK-0144` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / rating dưới biên (0) / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0144] | Major | Untested |
| 145 | `COM-FEEDBACK-0145` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / rating trên biên (6) / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0145] | Major | Untested |
| 146 | `COM-FEEDBACK-0146` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / rating trên biên (6) / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0146] | Major | Untested |
| 147 | `COM-FEEDBACK-0147` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / rating trên biên (6) / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0147] | Major | Untested |
| 148 | `COM-FEEDBACK-0148` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / rating trên biên (6) / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0148] | Major | Untested |
| 149 | `COM-FEEDBACK-0149` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / rating trên biên (6) / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0149] | Major | Untested |
| 150 | `COM-FEEDBACK-0150` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / rating trên biên (6) / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0150] | Major | Untested |
| 151 | `COM-FEEDBACK-0151` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / feedback tối thiểu hợp lệ / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0151] | Major | Untested |
| 152 | `COM-FEEDBACK-0152` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / feedback tối thiểu hợp lệ / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0152] | Major | Untested |
| 153 | `COM-FEEDBACK-0153` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / feedback tối thiểu hợp lệ / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0153] | Major | Untested |
| 154 | `COM-FEEDBACK-0154` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / feedback tối thiểu hợp lệ / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0154] | Major | Untested |
| 155 | `COM-FEEDBACK-0155` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / feedback tối thiểu hợp lệ / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0155] | Major | Untested |
| 156 | `COM-FEEDBACK-0156` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / feedback tối thiểu hợp lệ / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0156] | Major | Untested |
| 157 | `COM-FEEDBACK-0157` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / recipe feedback kèm HTTPS media / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0157] | Major | Untested |
| 158 | `COM-FEEDBACK-0158` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / recipe feedback kèm HTTPS media / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0158] | Major | Untested |
| 159 | `COM-FEEDBACK-0159` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / recipe feedback kèm HTTPS media / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0159] | Major | Untested |
| 160 | `COM-FEEDBACK-0160` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / recipe feedback kèm HTTPS media / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0160] | Major | Untested |
| 161 | `COM-FEEDBACK-0161` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / recipe feedback kèm HTTPS media / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0161] | Major | Untested |
| 162 | `COM-FEEDBACK-0162` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / recipe feedback kèm HTTPS media / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0162] | Major | Untested |
| 163 | `COM-FEEDBACK-0163` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / comment bỏ trống / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0163] | Major | Untested |
| 164 | `COM-FEEDBACK-0164` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / comment bỏ trống / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0164] | Major | Untested |
| 165 | `COM-FEEDBACK-0165` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / comment bỏ trống / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0165] | Major | Untested |
| 166 | `COM-FEEDBACK-0166` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / comment bỏ trống / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0166] | Major | Untested |
| 167 | `COM-FEEDBACK-0167` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / comment bỏ trống / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0167] | Major | Untested |
| 168 | `COM-FEEDBACK-0168` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / comment bỏ trống / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0168] | Major | Untested |
| 169 | `COM-FEEDBACK-0169` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / rating dưới biên (0) / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0169] | Major | Untested |
| 170 | `COM-FEEDBACK-0170` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / rating dưới biên (0) / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0170] | Major | Untested |
| 171 | `COM-FEEDBACK-0171` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / rating dưới biên (0) / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0171] | Major | Untested |
| 172 | `COM-FEEDBACK-0172` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / rating dưới biên (0) / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0172] | Major | Untested |
| 173 | `COM-FEEDBACK-0173` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / rating dưới biên (0) / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0173] | Major | Untested |
| 174 | `COM-FEEDBACK-0174` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / rating dưới biên (0) / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0174] | Major | Untested |
| 175 | `COM-FEEDBACK-0175` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / rating trên biên (6) / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0175] | Major | Untested |
| 176 | `COM-FEEDBACK-0176` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / rating trên biên (6) / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0176] | Major | Untested |
| 177 | `COM-FEEDBACK-0177` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / rating trên biên (6) / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0177] | Major | Untested |
| 178 | `COM-FEEDBACK-0178` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / rating trên biên (6) / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0178] | Major | Untested |
| 179 | `COM-FEEDBACK-0179` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / rating trên biên (6) / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0179] | Major | Untested |
| 180 | `COM-FEEDBACK-0180` | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / rating trên biên (6) / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0180] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. COM-FEEDBACK-0001 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / feedback tối thiểu hợp lệ / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0001 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / feedback tối thiểu hợp lệ / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Guest / feedback tối thiểu hợp lệ / thông tin liên hệ chuẩn trong body. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: senderName/senderEmail hợp lệ; các trường khác theo input. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'feedback tối thiểu hợp lệ': {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'thông tin liên hệ chuẩn trong body'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: senderName/senderEmail hợp lệ; các trường khác theo input. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/feedbacks ('feedback tối thiểu hợp lệ', 'thông tin liên hệ chuẩn trong body'): trả HTTP 201 Created, lưu senderName/senderEmail từ request body nhưng che rỗng SenderEmail khi đọc qua endpoint công khai, đồng thời ghi đúng 1 sự kiện FeedbackSubmitted vào Outbox trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 2. COM-FEEDBACK-0002 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / feedback tối thiểu hợp lệ / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0002 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / feedback tối thiểu hợp lệ / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Guest / feedback tối thiểu hợp lệ / gửi senderName/senderEmail khác danh tính token. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: body truyền senderName='Other', senderEmail='other@example.test'. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'feedback tối thiểu hợp lệ': {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi senderName/senderEmail khác danh tính token'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: body truyền senderName='Other', senderEmail='other@example.test'. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/feedbacks ('feedback tối thiểu hợp lệ', 'gửi senderName/senderEmail khác danh tính token'): trả HTTP 201 Created, lưu senderName/senderEmail từ request body nhưng che rỗng SenderEmail khi đọc qua endpoint công khai, đồng thời ghi đúng 1 sự kiện FeedbackSubmitted vào Outbox trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 3. COM-FEEDBACK-0003 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / feedback tối thiểu hợp lệ / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0003 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / feedback tối thiểu hợp lệ / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Guest / feedback tối thiểu hợp lệ / comment chạm biên tối đa 5.000 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'feedback tối thiểu hợp lệ': {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment chạm biên tối đa 5.000 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/feedbacks ('feedback tối thiểu hợp lệ', 'comment chạm biên tối đa 5.000 ký tự'): trả HTTP 201 Created, lưu senderName/senderEmail từ request body nhưng che rỗng SenderEmail khi đọc qua endpoint công khai, đồng thời ghi đúng 1 sự kiện FeedbackSubmitted vào Outbox trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 4. COM-FEEDBACK-0004 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / feedback tối thiểu hợp lệ / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0004 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / feedback tối thiểu hợp lệ / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Guest / feedback tối thiểu hợp lệ / comment vượt giới hạn 5.001 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment kéo dài 5.001 ký tự vượt MaxLength. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'feedback tối thiểu hợp lệ': {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment vượt giới hạn 5.001 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment kéo dài 5.001 ký tự vượt MaxLength. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/feedbacks với 'feedback tối thiểu hợp lệ' và 'comment vượt giới hạn 5.001 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 5. COM-FEEDBACK-0005 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / feedback tối thiểu hợp lệ / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0005 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / feedback tối thiểu hợp lệ / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Guest / feedback tối thiểu hợp lệ / mediaUrl dùng giao thức không an toàn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'feedback tối thiểu hợp lệ': {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'mediaUrl dùng giao thức không an toàn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/feedbacks với 'feedback tối thiểu hợp lệ' và 'mediaUrl dùng giao thức không an toàn': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 6. COM-FEEDBACK-0006 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / feedback tối thiểu hợp lệ / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0006 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / feedback tối thiểu hợp lệ / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Guest / feedback tối thiểu hợp lệ / recipeId không hợp lệ (<= 0). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: truyền recipeId=0 hoặc recipeId=-5 trong body. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'feedback tối thiểu hợp lệ': {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipeId không hợp lệ (<= 0)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: truyền recipeId=0 hoặc recipeId=-5 trong body. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/feedbacks với 'feedback tối thiểu hợp lệ' và 'recipeId không hợp lệ (<= 0)': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 7. COM-FEEDBACK-0007 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / recipe feedback kèm HTTPS media / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0007 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / recipe feedback kèm HTTPS media / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Guest / recipe feedback kèm HTTPS media / thông tin liên hệ chuẩn trong body. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: senderName/senderEmail hợp lệ; các trường khác theo input. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'recipe feedback kèm HTTPS media': {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'thông tin liên hệ chuẩn trong body'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: senderName/senderEmail hợp lệ; các trường khác theo input. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/feedbacks ('recipe feedback kèm HTTPS media', 'thông tin liên hệ chuẩn trong body'): trả HTTP 201 Created, lưu senderName/senderEmail từ request body nhưng che rỗng SenderEmail khi đọc qua endpoint công khai, đồng thời ghi đúng 1 sự kiện FeedbackSubmitted vào Outbox trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 8. COM-FEEDBACK-0008 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / recipe feedback kèm HTTPS media / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0008 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / recipe feedback kèm HTTPS media / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Guest / recipe feedback kèm HTTPS media / gửi senderName/senderEmail khác danh tính token. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: body truyền senderName='Other', senderEmail='other@example.test'. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'recipe feedback kèm HTTPS media': {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi senderName/senderEmail khác danh tính token'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: body truyền senderName='Other', senderEmail='other@example.test'. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/feedbacks ('recipe feedback kèm HTTPS media', 'gửi senderName/senderEmail khác danh tính token'): trả HTTP 201 Created, lưu senderName/senderEmail từ request body nhưng che rỗng SenderEmail khi đọc qua endpoint công khai, đồng thời ghi đúng 1 sự kiện FeedbackSubmitted vào Outbox trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 9. COM-FEEDBACK-0009 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / recipe feedback kèm HTTPS media / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0009 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / recipe feedback kèm HTTPS media / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Guest / recipe feedback kèm HTTPS media / comment chạm biên tối đa 5.000 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'recipe feedback kèm HTTPS media': {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment chạm biên tối đa 5.000 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/feedbacks ('recipe feedback kèm HTTPS media', 'comment chạm biên tối đa 5.000 ký tự'): trả HTTP 201 Created, lưu senderName/senderEmail từ request body nhưng che rỗng SenderEmail khi đọc qua endpoint công khai, đồng thời ghi đúng 1 sự kiện FeedbackSubmitted vào Outbox trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 10. COM-FEEDBACK-0010 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / recipe feedback kèm HTTPS media / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0010 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / recipe feedback kèm HTTPS media / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Guest / recipe feedback kèm HTTPS media / comment vượt giới hạn 5.001 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment kéo dài 5.001 ký tự vượt MaxLength. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'recipe feedback kèm HTTPS media': {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment vượt giới hạn 5.001 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment kéo dài 5.001 ký tự vượt MaxLength. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/feedbacks với 'recipe feedback kèm HTTPS media' và 'comment vượt giới hạn 5.001 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 11. COM-FEEDBACK-0011 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / recipe feedback kèm HTTPS media / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0011 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / recipe feedback kèm HTTPS media / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Guest / recipe feedback kèm HTTPS media / mediaUrl dùng giao thức không an toàn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'recipe feedback kèm HTTPS media': {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'mediaUrl dùng giao thức không an toàn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/feedbacks với 'recipe feedback kèm HTTPS media' và 'mediaUrl dùng giao thức không an toàn': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 12. COM-FEEDBACK-0012 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / recipe feedback kèm HTTPS media / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0012 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / recipe feedback kèm HTTPS media / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Guest / recipe feedback kèm HTTPS media / recipeId không hợp lệ (<= 0). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: truyền recipeId=0 hoặc recipeId=-5 trong body. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'recipe feedback kèm HTTPS media': {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipeId không hợp lệ (<= 0)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: truyền recipeId=0 hoặc recipeId=-5 trong body. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/feedbacks với 'recipe feedback kèm HTTPS media' và 'recipeId không hợp lệ (<= 0)': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 13. COM-FEEDBACK-0013 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / comment bỏ trống / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0013 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / comment bỏ trống / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Guest / comment bỏ trống / thông tin liên hệ chuẩn trong body. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: senderName/senderEmail hợp lệ; các trường khác theo input. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'comment bỏ trống': {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'thông tin liên hệ chuẩn trong body'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: senderName/senderEmail hợp lệ; các trường khác theo input. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/feedbacks với 'comment bỏ trống' và 'thông tin liên hệ chuẩn trong body': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 14. COM-FEEDBACK-0014 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / comment bỏ trống / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0014 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / comment bỏ trống / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Guest / comment bỏ trống / gửi senderName/senderEmail khác danh tính token. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: body truyền senderName='Other', senderEmail='other@example.test'. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'comment bỏ trống': {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi senderName/senderEmail khác danh tính token'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: body truyền senderName='Other', senderEmail='other@example.test'. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/feedbacks với 'comment bỏ trống' và 'gửi senderName/senderEmail khác danh tính token': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 15. COM-FEEDBACK-0015 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / comment bỏ trống / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0015 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / comment bỏ trống / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Guest / comment bỏ trống / comment chạm biên tối đa 5.000 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'comment bỏ trống': {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment chạm biên tối đa 5.000 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/feedbacks với 'comment bỏ trống' và 'comment chạm biên tối đa 5.000 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 16. COM-FEEDBACK-0016 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / comment bỏ trống / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0016 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / comment bỏ trống / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Guest / comment bỏ trống / comment vượt giới hạn 5.001 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment kéo dài 5.001 ký tự vượt MaxLength. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'comment bỏ trống': {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment vượt giới hạn 5.001 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment kéo dài 5.001 ký tự vượt MaxLength. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/feedbacks với 'comment bỏ trống' và 'comment vượt giới hạn 5.001 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 17. COM-FEEDBACK-0017 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / comment bỏ trống / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0017 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / comment bỏ trống / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Guest / comment bỏ trống / mediaUrl dùng giao thức không an toàn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'comment bỏ trống': {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'mediaUrl dùng giao thức không an toàn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/feedbacks với 'comment bỏ trống' và 'mediaUrl dùng giao thức không an toàn': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 18. COM-FEEDBACK-0018 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / comment bỏ trống / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0018 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / comment bỏ trống / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Guest / comment bỏ trống / recipeId không hợp lệ (<= 0). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: truyền recipeId=0 hoặc recipeId=-5 trong body. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'comment bỏ trống': {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipeId không hợp lệ (<= 0)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: truyền recipeId=0 hoặc recipeId=-5 trong body. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/feedbacks với 'comment bỏ trống' và 'recipeId không hợp lệ (<= 0)': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 19. COM-FEEDBACK-0019 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / rating dưới biên (0) / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0019 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / rating dưới biên (0) / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Guest / rating dưới biên (0) / thông tin liên hệ chuẩn trong body. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: senderName/senderEmail hợp lệ; các trường khác theo input. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'rating dưới biên (0)': {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'thông tin liên hệ chuẩn trong body'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: senderName/senderEmail hợp lệ; các trường khác theo input. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/feedbacks với 'rating dưới biên (0)' và 'thông tin liên hệ chuẩn trong body': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 20. COM-FEEDBACK-0020 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / rating dưới biên (0) / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0020 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / rating dưới biên (0) / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Guest / rating dưới biên (0) / gửi senderName/senderEmail khác danh tính token. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: body truyền senderName='Other', senderEmail='other@example.test'. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'rating dưới biên (0)': {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi senderName/senderEmail khác danh tính token'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: body truyền senderName='Other', senderEmail='other@example.test'. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/feedbacks với 'rating dưới biên (0)' và 'gửi senderName/senderEmail khác danh tính token': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 21. COM-FEEDBACK-0021 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / rating dưới biên (0) / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0021 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / rating dưới biên (0) / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Guest / rating dưới biên (0) / comment chạm biên tối đa 5.000 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'rating dưới biên (0)': {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment chạm biên tối đa 5.000 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/feedbacks với 'rating dưới biên (0)' và 'comment chạm biên tối đa 5.000 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 22. COM-FEEDBACK-0022 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / rating dưới biên (0) / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0022 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / rating dưới biên (0) / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Guest / rating dưới biên (0) / comment vượt giới hạn 5.001 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment kéo dài 5.001 ký tự vượt MaxLength. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'rating dưới biên (0)': {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment vượt giới hạn 5.001 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment kéo dài 5.001 ký tự vượt MaxLength. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/feedbacks với 'rating dưới biên (0)' và 'comment vượt giới hạn 5.001 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 23. COM-FEEDBACK-0023 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / rating dưới biên (0) / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0023 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / rating dưới biên (0) / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Guest / rating dưới biên (0) / mediaUrl dùng giao thức không an toàn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'rating dưới biên (0)': {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'mediaUrl dùng giao thức không an toàn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/feedbacks với 'rating dưới biên (0)' và 'mediaUrl dùng giao thức không an toàn': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 24. COM-FEEDBACK-0024 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / rating dưới biên (0) / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0024 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / rating dưới biên (0) / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Guest / rating dưới biên (0) / recipeId không hợp lệ (<= 0). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: truyền recipeId=0 hoặc recipeId=-5 trong body. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'rating dưới biên (0)': {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipeId không hợp lệ (<= 0)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: truyền recipeId=0 hoặc recipeId=-5 trong body. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/feedbacks với 'rating dưới biên (0)' và 'recipeId không hợp lệ (<= 0)': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 25. COM-FEEDBACK-0025 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / rating trên biên (6) / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0025 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / rating trên biên (6) / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Guest / rating trên biên (6) / thông tin liên hệ chuẩn trong body. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: senderName/senderEmail hợp lệ; các trường khác theo input. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'rating trên biên (6)': {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'thông tin liên hệ chuẩn trong body'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: senderName/senderEmail hợp lệ; các trường khác theo input. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/feedbacks với 'rating trên biên (6)' và 'thông tin liên hệ chuẩn trong body': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 26. COM-FEEDBACK-0026 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / rating trên biên (6) / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0026 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / rating trên biên (6) / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Guest / rating trên biên (6) / gửi senderName/senderEmail khác danh tính token. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: body truyền senderName='Other', senderEmail='other@example.test'. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'rating trên biên (6)': {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi senderName/senderEmail khác danh tính token'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: body truyền senderName='Other', senderEmail='other@example.test'. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/feedbacks với 'rating trên biên (6)' và 'gửi senderName/senderEmail khác danh tính token': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 27. COM-FEEDBACK-0027 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / rating trên biên (6) / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0027 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / rating trên biên (6) / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Guest / rating trên biên (6) / comment chạm biên tối đa 5.000 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'rating trên biên (6)': {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment chạm biên tối đa 5.000 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/feedbacks với 'rating trên biên (6)' và 'comment chạm biên tối đa 5.000 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 28. COM-FEEDBACK-0028 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / rating trên biên (6) / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0028 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / rating trên biên (6) / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Guest / rating trên biên (6) / comment vượt giới hạn 5.001 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment kéo dài 5.001 ký tự vượt MaxLength. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'rating trên biên (6)': {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment vượt giới hạn 5.001 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment kéo dài 5.001 ký tự vượt MaxLength. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/feedbacks với 'rating trên biên (6)' và 'comment vượt giới hạn 5.001 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 29. COM-FEEDBACK-0029 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / rating trên biên (6) / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0029 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / rating trên biên (6) / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Guest / rating trên biên (6) / mediaUrl dùng giao thức không an toàn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'rating trên biên (6)': {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'mediaUrl dùng giao thức không an toàn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/feedbacks với 'rating trên biên (6)' và 'mediaUrl dùng giao thức không an toàn': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 30. COM-FEEDBACK-0030 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / rating trên biên (6) / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0030 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Guest / rating trên biên (6) / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Guest / rating trên biên (6) / recipeId không hợp lệ (<= 0). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: truyền recipeId=0 hoặc recipeId=-5 trong body. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'rating trên biên (6)': {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipeId không hợp lệ (<= 0)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: truyền recipeId=0 hoặc recipeId=-5 trong body. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/feedbacks với 'rating trên biên (6)' và 'recipeId không hợp lệ (<= 0)': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 31. COM-FEEDBACK-0031 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / feedback tối thiểu hợp lệ / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0031 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / feedback tối thiểu hợp lệ / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Member còn hạn / feedback tối thiểu hợp lệ / thông tin liên hệ chuẩn trong body. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: senderName/senderEmail hợp lệ; các trường khác theo input. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'feedback tối thiểu hợp lệ': {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'thông tin liên hệ chuẩn trong body'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: senderName/senderEmail hợp lệ; các trường khác theo input. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/feedbacks ('feedback tối thiểu hợp lệ', 'thông tin liên hệ chuẩn trong body'): trả HTTP 201 Created, gắn UserId và tên/email xác thực từ JWT claims của Member còn hạn (bỏ qua senderName/senderEmail giả trong body), đồng thời ghi đúng 1 sự kiện FeedbackSubmitted vào Outbox trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 32. COM-FEEDBACK-0032 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / feedback tối thiểu hợp lệ / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0032 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / feedback tối thiểu hợp lệ / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Member còn hạn / feedback tối thiểu hợp lệ / gửi senderName/senderEmail khác danh tính token. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: body truyền senderName='Other', senderEmail='other@example.test'. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'feedback tối thiểu hợp lệ': {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi senderName/senderEmail khác danh tính token'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: body truyền senderName='Other', senderEmail='other@example.test'. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/feedbacks ('feedback tối thiểu hợp lệ', 'gửi senderName/senderEmail khác danh tính token'): trả HTTP 201 Created, gắn UserId và tên/email xác thực từ JWT claims của Member còn hạn (bỏ qua senderName/senderEmail giả trong body), đồng thời ghi đúng 1 sự kiện FeedbackSubmitted vào Outbox trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 33. COM-FEEDBACK-0033 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / feedback tối thiểu hợp lệ / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0033 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / feedback tối thiểu hợp lệ / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Member còn hạn / feedback tối thiểu hợp lệ / comment chạm biên tối đa 5.000 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'feedback tối thiểu hợp lệ': {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment chạm biên tối đa 5.000 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/feedbacks ('feedback tối thiểu hợp lệ', 'comment chạm biên tối đa 5.000 ký tự'): trả HTTP 201 Created, gắn UserId và tên/email xác thực từ JWT claims của Member còn hạn (bỏ qua senderName/senderEmail giả trong body), đồng thời ghi đúng 1 sự kiện FeedbackSubmitted vào Outbox trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 34. COM-FEEDBACK-0034 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / feedback tối thiểu hợp lệ / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0034 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / feedback tối thiểu hợp lệ / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Member còn hạn / feedback tối thiểu hợp lệ / comment vượt giới hạn 5.001 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment kéo dài 5.001 ký tự vượt MaxLength. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'feedback tối thiểu hợp lệ': {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment vượt giới hạn 5.001 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment kéo dài 5.001 ký tự vượt MaxLength. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/feedbacks với 'feedback tối thiểu hợp lệ' và 'comment vượt giới hạn 5.001 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 35. COM-FEEDBACK-0035 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / feedback tối thiểu hợp lệ / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0035 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / feedback tối thiểu hợp lệ / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Member còn hạn / feedback tối thiểu hợp lệ / mediaUrl dùng giao thức không an toàn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'feedback tối thiểu hợp lệ': {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'mediaUrl dùng giao thức không an toàn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/feedbacks với 'feedback tối thiểu hợp lệ' và 'mediaUrl dùng giao thức không an toàn': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 36. COM-FEEDBACK-0036 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / feedback tối thiểu hợp lệ / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0036 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / feedback tối thiểu hợp lệ / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Member còn hạn / feedback tối thiểu hợp lệ / recipeId không hợp lệ (<= 0). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: truyền recipeId=0 hoặc recipeId=-5 trong body. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'feedback tối thiểu hợp lệ': {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipeId không hợp lệ (<= 0)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: truyền recipeId=0 hoặc recipeId=-5 trong body. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/feedbacks với 'feedback tối thiểu hợp lệ' và 'recipeId không hợp lệ (<= 0)': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 37. COM-FEEDBACK-0037 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / recipe feedback kèm HTTPS media / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0037 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / recipe feedback kèm HTTPS media / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Member còn hạn / recipe feedback kèm HTTPS media / thông tin liên hệ chuẩn trong body. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: senderName/senderEmail hợp lệ; các trường khác theo input. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'recipe feedback kèm HTTPS media': {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'thông tin liên hệ chuẩn trong body'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: senderName/senderEmail hợp lệ; các trường khác theo input. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/feedbacks ('recipe feedback kèm HTTPS media', 'thông tin liên hệ chuẩn trong body'): trả HTTP 201 Created, gắn UserId và tên/email xác thực từ JWT claims của Member còn hạn (bỏ qua senderName/senderEmail giả trong body), đồng thời ghi đúng 1 sự kiện FeedbackSubmitted vào Outbox trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 38. COM-FEEDBACK-0038 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / recipe feedback kèm HTTPS media / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0038 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / recipe feedback kèm HTTPS media / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Member còn hạn / recipe feedback kèm HTTPS media / gửi senderName/senderEmail khác danh tính token. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: body truyền senderName='Other', senderEmail='other@example.test'. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'recipe feedback kèm HTTPS media': {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi senderName/senderEmail khác danh tính token'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: body truyền senderName='Other', senderEmail='other@example.test'. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/feedbacks ('recipe feedback kèm HTTPS media', 'gửi senderName/senderEmail khác danh tính token'): trả HTTP 201 Created, gắn UserId và tên/email xác thực từ JWT claims của Member còn hạn (bỏ qua senderName/senderEmail giả trong body), đồng thời ghi đúng 1 sự kiện FeedbackSubmitted vào Outbox trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 39. COM-FEEDBACK-0039 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / recipe feedback kèm HTTPS media / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0039 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / recipe feedback kèm HTTPS media / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Member còn hạn / recipe feedback kèm HTTPS media / comment chạm biên tối đa 5.000 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'recipe feedback kèm HTTPS media': {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment chạm biên tối đa 5.000 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/feedbacks ('recipe feedback kèm HTTPS media', 'comment chạm biên tối đa 5.000 ký tự'): trả HTTP 201 Created, gắn UserId và tên/email xác thực từ JWT claims của Member còn hạn (bỏ qua senderName/senderEmail giả trong body), đồng thời ghi đúng 1 sự kiện FeedbackSubmitted vào Outbox trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 40. COM-FEEDBACK-0040 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / recipe feedback kèm HTTPS media / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0040 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / recipe feedback kèm HTTPS media / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Member còn hạn / recipe feedback kèm HTTPS media / comment vượt giới hạn 5.001 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment kéo dài 5.001 ký tự vượt MaxLength. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'recipe feedback kèm HTTPS media': {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment vượt giới hạn 5.001 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment kéo dài 5.001 ký tự vượt MaxLength. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/feedbacks với 'recipe feedback kèm HTTPS media' và 'comment vượt giới hạn 5.001 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 41. COM-FEEDBACK-0041 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / recipe feedback kèm HTTPS media / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0041 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / recipe feedback kèm HTTPS media / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Member còn hạn / recipe feedback kèm HTTPS media / mediaUrl dùng giao thức không an toàn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'recipe feedback kèm HTTPS media': {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'mediaUrl dùng giao thức không an toàn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/feedbacks với 'recipe feedback kèm HTTPS media' và 'mediaUrl dùng giao thức không an toàn': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 42. COM-FEEDBACK-0042 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / recipe feedback kèm HTTPS media / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0042 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / recipe feedback kèm HTTPS media / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Member còn hạn / recipe feedback kèm HTTPS media / recipeId không hợp lệ (<= 0). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: truyền recipeId=0 hoặc recipeId=-5 trong body. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'recipe feedback kèm HTTPS media': {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipeId không hợp lệ (<= 0)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: truyền recipeId=0 hoặc recipeId=-5 trong body. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/feedbacks với 'recipe feedback kèm HTTPS media' và 'recipeId không hợp lệ (<= 0)': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 43. COM-FEEDBACK-0043 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / comment bỏ trống / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0043 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / comment bỏ trống / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Member còn hạn / comment bỏ trống / thông tin liên hệ chuẩn trong body. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: senderName/senderEmail hợp lệ; các trường khác theo input. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'comment bỏ trống': {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'thông tin liên hệ chuẩn trong body'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: senderName/senderEmail hợp lệ; các trường khác theo input. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/feedbacks với 'comment bỏ trống' và 'thông tin liên hệ chuẩn trong body': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 44. COM-FEEDBACK-0044 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / comment bỏ trống / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0044 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / comment bỏ trống / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Member còn hạn / comment bỏ trống / gửi senderName/senderEmail khác danh tính token. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: body truyền senderName='Other', senderEmail='other@example.test'. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'comment bỏ trống': {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi senderName/senderEmail khác danh tính token'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: body truyền senderName='Other', senderEmail='other@example.test'. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/feedbacks với 'comment bỏ trống' và 'gửi senderName/senderEmail khác danh tính token': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 45. COM-FEEDBACK-0045 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / comment bỏ trống / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0045 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / comment bỏ trống / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Member còn hạn / comment bỏ trống / comment chạm biên tối đa 5.000 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'comment bỏ trống': {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment chạm biên tối đa 5.000 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/feedbacks với 'comment bỏ trống' và 'comment chạm biên tối đa 5.000 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 46. COM-FEEDBACK-0046 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / comment bỏ trống / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0046 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / comment bỏ trống / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Member còn hạn / comment bỏ trống / comment vượt giới hạn 5.001 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment kéo dài 5.001 ký tự vượt MaxLength. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'comment bỏ trống': {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment vượt giới hạn 5.001 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment kéo dài 5.001 ký tự vượt MaxLength. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/feedbacks với 'comment bỏ trống' và 'comment vượt giới hạn 5.001 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 47. COM-FEEDBACK-0047 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / comment bỏ trống / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0047 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / comment bỏ trống / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Member còn hạn / comment bỏ trống / mediaUrl dùng giao thức không an toàn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'comment bỏ trống': {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'mediaUrl dùng giao thức không an toàn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/feedbacks với 'comment bỏ trống' và 'mediaUrl dùng giao thức không an toàn': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 48. COM-FEEDBACK-0048 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / comment bỏ trống / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0048 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / comment bỏ trống / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Member còn hạn / comment bỏ trống / recipeId không hợp lệ (<= 0). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: truyền recipeId=0 hoặc recipeId=-5 trong body. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'comment bỏ trống': {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipeId không hợp lệ (<= 0)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: truyền recipeId=0 hoặc recipeId=-5 trong body. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/feedbacks với 'comment bỏ trống' và 'recipeId không hợp lệ (<= 0)': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 49. COM-FEEDBACK-0049 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / rating dưới biên (0) / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0049 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / rating dưới biên (0) / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Member còn hạn / rating dưới biên (0) / thông tin liên hệ chuẩn trong body. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: senderName/senderEmail hợp lệ; các trường khác theo input. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'rating dưới biên (0)': {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'thông tin liên hệ chuẩn trong body'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: senderName/senderEmail hợp lệ; các trường khác theo input. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/feedbacks với 'rating dưới biên (0)' và 'thông tin liên hệ chuẩn trong body': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 50. COM-FEEDBACK-0050 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / rating dưới biên (0) / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0050 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / rating dưới biên (0) / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Member còn hạn / rating dưới biên (0) / gửi senderName/senderEmail khác danh tính token. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: body truyền senderName='Other', senderEmail='other@example.test'. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'rating dưới biên (0)': {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi senderName/senderEmail khác danh tính token'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: body truyền senderName='Other', senderEmail='other@example.test'. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/feedbacks với 'rating dưới biên (0)' và 'gửi senderName/senderEmail khác danh tính token': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 51. COM-FEEDBACK-0051 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / rating dưới biên (0) / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0051 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / rating dưới biên (0) / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Member còn hạn / rating dưới biên (0) / comment chạm biên tối đa 5.000 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'rating dưới biên (0)': {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment chạm biên tối đa 5.000 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/feedbacks với 'rating dưới biên (0)' và 'comment chạm biên tối đa 5.000 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 52. COM-FEEDBACK-0052 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / rating dưới biên (0) / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0052 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / rating dưới biên (0) / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Member còn hạn / rating dưới biên (0) / comment vượt giới hạn 5.001 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment kéo dài 5.001 ký tự vượt MaxLength. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'rating dưới biên (0)': {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment vượt giới hạn 5.001 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment kéo dài 5.001 ký tự vượt MaxLength. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/feedbacks với 'rating dưới biên (0)' và 'comment vượt giới hạn 5.001 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 53. COM-FEEDBACK-0053 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / rating dưới biên (0) / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0053 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / rating dưới biên (0) / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Member còn hạn / rating dưới biên (0) / mediaUrl dùng giao thức không an toàn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'rating dưới biên (0)': {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'mediaUrl dùng giao thức không an toàn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/feedbacks với 'rating dưới biên (0)' và 'mediaUrl dùng giao thức không an toàn': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 54. COM-FEEDBACK-0054 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / rating dưới biên (0) / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0054 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / rating dưới biên (0) / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Member còn hạn / rating dưới biên (0) / recipeId không hợp lệ (<= 0). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: truyền recipeId=0 hoặc recipeId=-5 trong body. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'rating dưới biên (0)': {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipeId không hợp lệ (<= 0)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: truyền recipeId=0 hoặc recipeId=-5 trong body. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/feedbacks với 'rating dưới biên (0)' và 'recipeId không hợp lệ (<= 0)': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 55. COM-FEEDBACK-0055 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / rating trên biên (6) / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0055 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / rating trên biên (6) / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Member còn hạn / rating trên biên (6) / thông tin liên hệ chuẩn trong body. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: senderName/senderEmail hợp lệ; các trường khác theo input. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'rating trên biên (6)': {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'thông tin liên hệ chuẩn trong body'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: senderName/senderEmail hợp lệ; các trường khác theo input. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/feedbacks với 'rating trên biên (6)' và 'thông tin liên hệ chuẩn trong body': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 56. COM-FEEDBACK-0056 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / rating trên biên (6) / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0056 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / rating trên biên (6) / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Member còn hạn / rating trên biên (6) / gửi senderName/senderEmail khác danh tính token. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: body truyền senderName='Other', senderEmail='other@example.test'. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'rating trên biên (6)': {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi senderName/senderEmail khác danh tính token'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: body truyền senderName='Other', senderEmail='other@example.test'. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/feedbacks với 'rating trên biên (6)' và 'gửi senderName/senderEmail khác danh tính token': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 57. COM-FEEDBACK-0057 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / rating trên biên (6) / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0057 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / rating trên biên (6) / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Member còn hạn / rating trên biên (6) / comment chạm biên tối đa 5.000 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'rating trên biên (6)': {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment chạm biên tối đa 5.000 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/feedbacks với 'rating trên biên (6)' và 'comment chạm biên tối đa 5.000 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 58. COM-FEEDBACK-0058 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / rating trên biên (6) / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0058 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / rating trên biên (6) / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Member còn hạn / rating trên biên (6) / comment vượt giới hạn 5.001 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment kéo dài 5.001 ký tự vượt MaxLength. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'rating trên biên (6)': {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment vượt giới hạn 5.001 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment kéo dài 5.001 ký tự vượt MaxLength. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/feedbacks với 'rating trên biên (6)' và 'comment vượt giới hạn 5.001 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 59. COM-FEEDBACK-0059 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / rating trên biên (6) / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0059 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / rating trên biên (6) / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Member còn hạn / rating trên biên (6) / mediaUrl dùng giao thức không an toàn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'rating trên biên (6)': {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'mediaUrl dùng giao thức không an toàn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/feedbacks với 'rating trên biên (6)' và 'mediaUrl dùng giao thức không an toàn': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 60. COM-FEEDBACK-0060 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / rating trên biên (6) / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0060 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Member còn hạn / rating trên biên (6) / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Member còn hạn / rating trên biên (6) / recipeId không hợp lệ (<= 0). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: truyền recipeId=0 hoặc recipeId=-5 trong body. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'rating trên biên (6)': {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipeId không hợp lệ (<= 0)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: truyền recipeId=0 hoặc recipeId=-5 trong body. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/feedbacks với 'rating trên biên (6)' và 'recipeId không hợp lệ (<= 0)': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 61. COM-FEEDBACK-0061 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / feedback tối thiểu hợp lệ / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0061 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / feedback tối thiểu hợp lệ / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Admin / feedback tối thiểu hợp lệ / thông tin liên hệ chuẩn trong body. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: senderName/senderEmail hợp lệ; các trường khác theo input. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'feedback tối thiểu hợp lệ': {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'thông tin liên hệ chuẩn trong body'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: senderName/senderEmail hợp lệ; các trường khác theo input. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/feedbacks ('feedback tối thiểu hợp lệ', 'thông tin liên hệ chuẩn trong body'): trả HTTP 201 Created, gắn UserId và tên/email xác thực từ JWT claims của Admin (bỏ qua senderName/senderEmail giả trong body), đồng thời ghi đúng 1 sự kiện FeedbackSubmitted vào Outbox trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 62. COM-FEEDBACK-0062 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / feedback tối thiểu hợp lệ / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0062 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / feedback tối thiểu hợp lệ / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Admin / feedback tối thiểu hợp lệ / gửi senderName/senderEmail khác danh tính token. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: body truyền senderName='Other', senderEmail='other@example.test'. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'feedback tối thiểu hợp lệ': {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi senderName/senderEmail khác danh tính token'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: body truyền senderName='Other', senderEmail='other@example.test'. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/feedbacks ('feedback tối thiểu hợp lệ', 'gửi senderName/senderEmail khác danh tính token'): trả HTTP 201 Created, gắn UserId và tên/email xác thực từ JWT claims của Admin (bỏ qua senderName/senderEmail giả trong body), đồng thời ghi đúng 1 sự kiện FeedbackSubmitted vào Outbox trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 63. COM-FEEDBACK-0063 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / feedback tối thiểu hợp lệ / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0063 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / feedback tối thiểu hợp lệ / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Admin / feedback tối thiểu hợp lệ / comment chạm biên tối đa 5.000 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'feedback tối thiểu hợp lệ': {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment chạm biên tối đa 5.000 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/feedbacks ('feedback tối thiểu hợp lệ', 'comment chạm biên tối đa 5.000 ký tự'): trả HTTP 201 Created, gắn UserId và tên/email xác thực từ JWT claims của Admin (bỏ qua senderName/senderEmail giả trong body), đồng thời ghi đúng 1 sự kiện FeedbackSubmitted vào Outbox trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 64. COM-FEEDBACK-0064 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / feedback tối thiểu hợp lệ / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0064 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / feedback tối thiểu hợp lệ / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Admin / feedback tối thiểu hợp lệ / comment vượt giới hạn 5.001 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment kéo dài 5.001 ký tự vượt MaxLength. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'feedback tối thiểu hợp lệ': {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment vượt giới hạn 5.001 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment kéo dài 5.001 ký tự vượt MaxLength. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/feedbacks với 'feedback tối thiểu hợp lệ' và 'comment vượt giới hạn 5.001 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 65. COM-FEEDBACK-0065 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / feedback tối thiểu hợp lệ / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0065 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / feedback tối thiểu hợp lệ / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Admin / feedback tối thiểu hợp lệ / mediaUrl dùng giao thức không an toàn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'feedback tối thiểu hợp lệ': {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'mediaUrl dùng giao thức không an toàn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/feedbacks với 'feedback tối thiểu hợp lệ' và 'mediaUrl dùng giao thức không an toàn': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 66. COM-FEEDBACK-0066 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / feedback tối thiểu hợp lệ / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0066 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / feedback tối thiểu hợp lệ / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Admin / feedback tối thiểu hợp lệ / recipeId không hợp lệ (<= 0). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: truyền recipeId=0 hoặc recipeId=-5 trong body. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'feedback tối thiểu hợp lệ': {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipeId không hợp lệ (<= 0)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: truyền recipeId=0 hoặc recipeId=-5 trong body. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/feedbacks với 'feedback tối thiểu hợp lệ' và 'recipeId không hợp lệ (<= 0)': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 67. COM-FEEDBACK-0067 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / recipe feedback kèm HTTPS media / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0067 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / recipe feedback kèm HTTPS media / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Admin / recipe feedback kèm HTTPS media / thông tin liên hệ chuẩn trong body. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: senderName/senderEmail hợp lệ; các trường khác theo input. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'recipe feedback kèm HTTPS media': {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'thông tin liên hệ chuẩn trong body'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: senderName/senderEmail hợp lệ; các trường khác theo input. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/feedbacks ('recipe feedback kèm HTTPS media', 'thông tin liên hệ chuẩn trong body'): trả HTTP 201 Created, gắn UserId và tên/email xác thực từ JWT claims của Admin (bỏ qua senderName/senderEmail giả trong body), đồng thời ghi đúng 1 sự kiện FeedbackSubmitted vào Outbox trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 68. COM-FEEDBACK-0068 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / recipe feedback kèm HTTPS media / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0068 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / recipe feedback kèm HTTPS media / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Admin / recipe feedback kèm HTTPS media / gửi senderName/senderEmail khác danh tính token. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: body truyền senderName='Other', senderEmail='other@example.test'. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'recipe feedback kèm HTTPS media': {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi senderName/senderEmail khác danh tính token'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: body truyền senderName='Other', senderEmail='other@example.test'. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/feedbacks ('recipe feedback kèm HTTPS media', 'gửi senderName/senderEmail khác danh tính token'): trả HTTP 201 Created, gắn UserId và tên/email xác thực từ JWT claims của Admin (bỏ qua senderName/senderEmail giả trong body), đồng thời ghi đúng 1 sự kiện FeedbackSubmitted vào Outbox trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 69. COM-FEEDBACK-0069 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / recipe feedback kèm HTTPS media / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0069 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / recipe feedback kèm HTTPS media / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Admin / recipe feedback kèm HTTPS media / comment chạm biên tối đa 5.000 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'recipe feedback kèm HTTPS media': {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment chạm biên tối đa 5.000 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/feedbacks ('recipe feedback kèm HTTPS media', 'comment chạm biên tối đa 5.000 ký tự'): trả HTTP 201 Created, gắn UserId và tên/email xác thực từ JWT claims của Admin (bỏ qua senderName/senderEmail giả trong body), đồng thời ghi đúng 1 sự kiện FeedbackSubmitted vào Outbox trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 70. COM-FEEDBACK-0070 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / recipe feedback kèm HTTPS media / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0070 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / recipe feedback kèm HTTPS media / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Admin / recipe feedback kèm HTTPS media / comment vượt giới hạn 5.001 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment kéo dài 5.001 ký tự vượt MaxLength. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'recipe feedback kèm HTTPS media': {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment vượt giới hạn 5.001 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment kéo dài 5.001 ký tự vượt MaxLength. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/feedbacks với 'recipe feedback kèm HTTPS media' và 'comment vượt giới hạn 5.001 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 71. COM-FEEDBACK-0071 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / recipe feedback kèm HTTPS media / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0071 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / recipe feedback kèm HTTPS media / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Admin / recipe feedback kèm HTTPS media / mediaUrl dùng giao thức không an toàn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'recipe feedback kèm HTTPS media': {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'mediaUrl dùng giao thức không an toàn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/feedbacks với 'recipe feedback kèm HTTPS media' và 'mediaUrl dùng giao thức không an toàn': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 72. COM-FEEDBACK-0072 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / recipe feedback kèm HTTPS media / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0072 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / recipe feedback kèm HTTPS media / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Admin / recipe feedback kèm HTTPS media / recipeId không hợp lệ (<= 0). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: truyền recipeId=0 hoặc recipeId=-5 trong body. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'recipe feedback kèm HTTPS media': {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipeId không hợp lệ (<= 0)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: truyền recipeId=0 hoặc recipeId=-5 trong body. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/feedbacks với 'recipe feedback kèm HTTPS media' và 'recipeId không hợp lệ (<= 0)': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 73. COM-FEEDBACK-0073 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / comment bỏ trống / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0073 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / comment bỏ trống / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Admin / comment bỏ trống / thông tin liên hệ chuẩn trong body. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: senderName/senderEmail hợp lệ; các trường khác theo input. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'comment bỏ trống': {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'thông tin liên hệ chuẩn trong body'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: senderName/senderEmail hợp lệ; các trường khác theo input. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/feedbacks với 'comment bỏ trống' và 'thông tin liên hệ chuẩn trong body': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 74. COM-FEEDBACK-0074 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / comment bỏ trống / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0074 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / comment bỏ trống / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Admin / comment bỏ trống / gửi senderName/senderEmail khác danh tính token. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: body truyền senderName='Other', senderEmail='other@example.test'. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'comment bỏ trống': {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi senderName/senderEmail khác danh tính token'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: body truyền senderName='Other', senderEmail='other@example.test'. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/feedbacks với 'comment bỏ trống' và 'gửi senderName/senderEmail khác danh tính token': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 75. COM-FEEDBACK-0075 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / comment bỏ trống / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0075 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / comment bỏ trống / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Admin / comment bỏ trống / comment chạm biên tối đa 5.000 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'comment bỏ trống': {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment chạm biên tối đa 5.000 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/feedbacks với 'comment bỏ trống' và 'comment chạm biên tối đa 5.000 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 76. COM-FEEDBACK-0076 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / comment bỏ trống / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0076 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / comment bỏ trống / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Admin / comment bỏ trống / comment vượt giới hạn 5.001 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment kéo dài 5.001 ký tự vượt MaxLength. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'comment bỏ trống': {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment vượt giới hạn 5.001 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment kéo dài 5.001 ký tự vượt MaxLength. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/feedbacks với 'comment bỏ trống' và 'comment vượt giới hạn 5.001 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 77. COM-FEEDBACK-0077 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / comment bỏ trống / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0077 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / comment bỏ trống / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Admin / comment bỏ trống / mediaUrl dùng giao thức không an toàn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'comment bỏ trống': {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'mediaUrl dùng giao thức không an toàn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/feedbacks với 'comment bỏ trống' và 'mediaUrl dùng giao thức không an toàn': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 78. COM-FEEDBACK-0078 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / comment bỏ trống / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0078 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / comment bỏ trống / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Admin / comment bỏ trống / recipeId không hợp lệ (<= 0). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: truyền recipeId=0 hoặc recipeId=-5 trong body. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'comment bỏ trống': {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipeId không hợp lệ (<= 0)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: truyền recipeId=0 hoặc recipeId=-5 trong body. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/feedbacks với 'comment bỏ trống' và 'recipeId không hợp lệ (<= 0)': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 79. COM-FEEDBACK-0079 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / rating dưới biên (0) / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0079 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / rating dưới biên (0) / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Admin / rating dưới biên (0) / thông tin liên hệ chuẩn trong body. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: senderName/senderEmail hợp lệ; các trường khác theo input. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'rating dưới biên (0)': {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'thông tin liên hệ chuẩn trong body'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: senderName/senderEmail hợp lệ; các trường khác theo input. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/feedbacks với 'rating dưới biên (0)' và 'thông tin liên hệ chuẩn trong body': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 80. COM-FEEDBACK-0080 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / rating dưới biên (0) / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0080 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / rating dưới biên (0) / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Admin / rating dưới biên (0) / gửi senderName/senderEmail khác danh tính token. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: body truyền senderName='Other', senderEmail='other@example.test'. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'rating dưới biên (0)': {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi senderName/senderEmail khác danh tính token'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: body truyền senderName='Other', senderEmail='other@example.test'. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/feedbacks với 'rating dưới biên (0)' và 'gửi senderName/senderEmail khác danh tính token': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 81. COM-FEEDBACK-0081 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / rating dưới biên (0) / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0081 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / rating dưới biên (0) / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Admin / rating dưới biên (0) / comment chạm biên tối đa 5.000 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'rating dưới biên (0)': {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment chạm biên tối đa 5.000 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/feedbacks với 'rating dưới biên (0)' và 'comment chạm biên tối đa 5.000 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 82. COM-FEEDBACK-0082 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / rating dưới biên (0) / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0082 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / rating dưới biên (0) / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Admin / rating dưới biên (0) / comment vượt giới hạn 5.001 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment kéo dài 5.001 ký tự vượt MaxLength. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'rating dưới biên (0)': {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment vượt giới hạn 5.001 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment kéo dài 5.001 ký tự vượt MaxLength. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/feedbacks với 'rating dưới biên (0)' và 'comment vượt giới hạn 5.001 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 83. COM-FEEDBACK-0083 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / rating dưới biên (0) / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0083 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / rating dưới biên (0) / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Admin / rating dưới biên (0) / mediaUrl dùng giao thức không an toàn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'rating dưới biên (0)': {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'mediaUrl dùng giao thức không an toàn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/feedbacks với 'rating dưới biên (0)' và 'mediaUrl dùng giao thức không an toàn': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 84. COM-FEEDBACK-0084 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / rating dưới biên (0) / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0084 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / rating dưới biên (0) / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Admin / rating dưới biên (0) / recipeId không hợp lệ (<= 0). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: truyền recipeId=0 hoặc recipeId=-5 trong body. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'rating dưới biên (0)': {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipeId không hợp lệ (<= 0)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: truyền recipeId=0 hoặc recipeId=-5 trong body. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/feedbacks với 'rating dưới biên (0)' và 'recipeId không hợp lệ (<= 0)': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 85. COM-FEEDBACK-0085 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / rating trên biên (6) / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0085 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / rating trên biên (6) / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Admin / rating trên biên (6) / thông tin liên hệ chuẩn trong body. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: senderName/senderEmail hợp lệ; các trường khác theo input. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'rating trên biên (6)': {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'thông tin liên hệ chuẩn trong body'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: senderName/senderEmail hợp lệ; các trường khác theo input. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/feedbacks với 'rating trên biên (6)' và 'thông tin liên hệ chuẩn trong body': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 86. COM-FEEDBACK-0086 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / rating trên biên (6) / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0086 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / rating trên biên (6) / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Admin / rating trên biên (6) / gửi senderName/senderEmail khác danh tính token. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: body truyền senderName='Other', senderEmail='other@example.test'. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'rating trên biên (6)': {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi senderName/senderEmail khác danh tính token'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: body truyền senderName='Other', senderEmail='other@example.test'. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/feedbacks với 'rating trên biên (6)' và 'gửi senderName/senderEmail khác danh tính token': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 87. COM-FEEDBACK-0087 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / rating trên biên (6) / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0087 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / rating trên biên (6) / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Admin / rating trên biên (6) / comment chạm biên tối đa 5.000 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'rating trên biên (6)': {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment chạm biên tối đa 5.000 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/feedbacks với 'rating trên biên (6)' và 'comment chạm biên tối đa 5.000 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 88. COM-FEEDBACK-0088 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / rating trên biên (6) / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0088 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / rating trên biên (6) / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Admin / rating trên biên (6) / comment vượt giới hạn 5.001 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment kéo dài 5.001 ký tự vượt MaxLength. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'rating trên biên (6)': {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment vượt giới hạn 5.001 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment kéo dài 5.001 ký tự vượt MaxLength. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/feedbacks với 'rating trên biên (6)' và 'comment vượt giới hạn 5.001 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 89. COM-FEEDBACK-0089 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / rating trên biên (6) / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0089 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / rating trên biên (6) / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Admin / rating trên biên (6) / mediaUrl dùng giao thức không an toàn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'rating trên biên (6)': {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'mediaUrl dùng giao thức không an toàn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/feedbacks với 'rating trên biên (6)' và 'mediaUrl dùng giao thức không an toàn': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 90. COM-FEEDBACK-0090 — Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / rating trên biên (6) / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0090 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/feedbacks] — Admin / rating trên biên (6) / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/feedbacks với Admin / rating trên biên (6) / recipeId không hợp lệ (<= 0). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: truyền recipeId=0 hoặc recipeId=-5 trong body. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/feedbacks với vector 'rating trên biên (6)': {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipeId không hợp lệ (<= 0)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: truyền recipeId=0 hoặc recipeId=-5 trong body. Route/action: POST /api/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/feedbacks với 'rating trên biên (6)' và 'recipeId không hợp lệ (<= 0)': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 91. COM-FEEDBACK-0091 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / feedback tối thiểu hợp lệ / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0091 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / feedback tối thiểu hợp lệ / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Guest / feedback tối thiểu hợp lệ / thông tin liên hệ chuẩn trong body. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: senderName/senderEmail hợp lệ; các trường khác theo input. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'feedback tối thiểu hợp lệ': {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'thông tin liên hệ chuẩn trong body'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: senderName/senderEmail hợp lệ; các trường khác theo input. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/v1/feedbacks ('feedback tối thiểu hợp lệ', 'thông tin liên hệ chuẩn trong body'): trả HTTP 201 Created, lưu senderName/senderEmail từ request body nhưng che rỗng SenderEmail khi đọc qua endpoint công khai, đồng thời ghi đúng 1 sự kiện FeedbackSubmitted vào Outbox trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 92. COM-FEEDBACK-0092 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / feedback tối thiểu hợp lệ / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0092 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / feedback tối thiểu hợp lệ / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Guest / feedback tối thiểu hợp lệ / gửi senderName/senderEmail khác danh tính token. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: body truyền senderName='Other', senderEmail='other@example.test'. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'feedback tối thiểu hợp lệ': {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi senderName/senderEmail khác danh tính token'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: body truyền senderName='Other', senderEmail='other@example.test'. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/v1/feedbacks ('feedback tối thiểu hợp lệ', 'gửi senderName/senderEmail khác danh tính token'): trả HTTP 201 Created, lưu senderName/senderEmail từ request body nhưng che rỗng SenderEmail khi đọc qua endpoint công khai, đồng thời ghi đúng 1 sự kiện FeedbackSubmitted vào Outbox trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 93. COM-FEEDBACK-0093 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / feedback tối thiểu hợp lệ / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0093 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / feedback tối thiểu hợp lệ / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Guest / feedback tối thiểu hợp lệ / comment chạm biên tối đa 5.000 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'feedback tối thiểu hợp lệ': {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment chạm biên tối đa 5.000 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/v1/feedbacks ('feedback tối thiểu hợp lệ', 'comment chạm biên tối đa 5.000 ký tự'): trả HTTP 201 Created, lưu senderName/senderEmail từ request body nhưng che rỗng SenderEmail khi đọc qua endpoint công khai, đồng thời ghi đúng 1 sự kiện FeedbackSubmitted vào Outbox trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 94. COM-FEEDBACK-0094 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / feedback tối thiểu hợp lệ / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0094 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / feedback tối thiểu hợp lệ / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Guest / feedback tối thiểu hợp lệ / comment vượt giới hạn 5.001 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment kéo dài 5.001 ký tự vượt MaxLength. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'feedback tối thiểu hợp lệ': {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment vượt giới hạn 5.001 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment kéo dài 5.001 ký tự vượt MaxLength. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/v1/feedbacks với 'feedback tối thiểu hợp lệ' và 'comment vượt giới hạn 5.001 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 95. COM-FEEDBACK-0095 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / feedback tối thiểu hợp lệ / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0095 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / feedback tối thiểu hợp lệ / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Guest / feedback tối thiểu hợp lệ / mediaUrl dùng giao thức không an toàn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'feedback tối thiểu hợp lệ': {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'mediaUrl dùng giao thức không an toàn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/v1/feedbacks với 'feedback tối thiểu hợp lệ' và 'mediaUrl dùng giao thức không an toàn': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 96. COM-FEEDBACK-0096 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / feedback tối thiểu hợp lệ / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0096 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / feedback tối thiểu hợp lệ / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Guest / feedback tối thiểu hợp lệ / recipeId không hợp lệ (<= 0). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: truyền recipeId=0 hoặc recipeId=-5 trong body. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'feedback tối thiểu hợp lệ': {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipeId không hợp lệ (<= 0)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: truyền recipeId=0 hoặc recipeId=-5 trong body. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/v1/feedbacks với 'feedback tối thiểu hợp lệ' và 'recipeId không hợp lệ (<= 0)': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 97. COM-FEEDBACK-0097 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / recipe feedback kèm HTTPS media / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0097 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / recipe feedback kèm HTTPS media / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Guest / recipe feedback kèm HTTPS media / thông tin liên hệ chuẩn trong body. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: senderName/senderEmail hợp lệ; các trường khác theo input. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'recipe feedback kèm HTTPS media': {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'thông tin liên hệ chuẩn trong body'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: senderName/senderEmail hợp lệ; các trường khác theo input. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/v1/feedbacks ('recipe feedback kèm HTTPS media', 'thông tin liên hệ chuẩn trong body'): trả HTTP 201 Created, lưu senderName/senderEmail từ request body nhưng che rỗng SenderEmail khi đọc qua endpoint công khai, đồng thời ghi đúng 1 sự kiện FeedbackSubmitted vào Outbox trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 98. COM-FEEDBACK-0098 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / recipe feedback kèm HTTPS media / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0098 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / recipe feedback kèm HTTPS media / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Guest / recipe feedback kèm HTTPS media / gửi senderName/senderEmail khác danh tính token. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: body truyền senderName='Other', senderEmail='other@example.test'. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'recipe feedback kèm HTTPS media': {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi senderName/senderEmail khác danh tính token'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: body truyền senderName='Other', senderEmail='other@example.test'. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/v1/feedbacks ('recipe feedback kèm HTTPS media', 'gửi senderName/senderEmail khác danh tính token'): trả HTTP 201 Created, lưu senderName/senderEmail từ request body nhưng che rỗng SenderEmail khi đọc qua endpoint công khai, đồng thời ghi đúng 1 sự kiện FeedbackSubmitted vào Outbox trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 99. COM-FEEDBACK-0099 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / recipe feedback kèm HTTPS media / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0099 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / recipe feedback kèm HTTPS media / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Guest / recipe feedback kèm HTTPS media / comment chạm biên tối đa 5.000 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'recipe feedback kèm HTTPS media': {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment chạm biên tối đa 5.000 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/v1/feedbacks ('recipe feedback kèm HTTPS media', 'comment chạm biên tối đa 5.000 ký tự'): trả HTTP 201 Created, lưu senderName/senderEmail từ request body nhưng che rỗng SenderEmail khi đọc qua endpoint công khai, đồng thời ghi đúng 1 sự kiện FeedbackSubmitted vào Outbox trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 100. COM-FEEDBACK-0100 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / recipe feedback kèm HTTPS media / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0100 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / recipe feedback kèm HTTPS media / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Guest / recipe feedback kèm HTTPS media / comment vượt giới hạn 5.001 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment kéo dài 5.001 ký tự vượt MaxLength. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'recipe feedback kèm HTTPS media': {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment vượt giới hạn 5.001 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment kéo dài 5.001 ký tự vượt MaxLength. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/v1/feedbacks với 'recipe feedback kèm HTTPS media' và 'comment vượt giới hạn 5.001 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 101. COM-FEEDBACK-0101 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / recipe feedback kèm HTTPS media / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0101]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 101 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0101 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / recipe feedback kèm HTTPS media / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0101] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Guest / recipe feedback kèm HTTPS media / mediaUrl dùng giao thức không an toàn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'recipe feedback kèm HTTPS media': {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'mediaUrl dùng giao thức không an toàn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/v1/feedbacks với 'recipe feedback kèm HTTPS media' và 'mediaUrl dùng giao thức không an toàn': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 102. COM-FEEDBACK-0102 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / recipe feedback kèm HTTPS media / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0102]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 102 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0102 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / recipe feedback kèm HTTPS media / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0102] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Guest / recipe feedback kèm HTTPS media / recipeId không hợp lệ (<= 0). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: truyền recipeId=0 hoặc recipeId=-5 trong body. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'recipe feedback kèm HTTPS media': {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipeId không hợp lệ (<= 0)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: truyền recipeId=0 hoặc recipeId=-5 trong body. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/v1/feedbacks với 'recipe feedback kèm HTTPS media' và 'recipeId không hợp lệ (<= 0)': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 103. COM-FEEDBACK-0103 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / comment bỏ trống / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0103]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 103 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0103 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / comment bỏ trống / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0103] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Guest / comment bỏ trống / thông tin liên hệ chuẩn trong body. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: senderName/senderEmail hợp lệ; các trường khác theo input. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'comment bỏ trống': {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'thông tin liên hệ chuẩn trong body'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: senderName/senderEmail hợp lệ; các trường khác theo input. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/v1/feedbacks với 'comment bỏ trống' và 'thông tin liên hệ chuẩn trong body': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 104. COM-FEEDBACK-0104 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / comment bỏ trống / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0104]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 104 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0104 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / comment bỏ trống / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0104] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Guest / comment bỏ trống / gửi senderName/senderEmail khác danh tính token. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: body truyền senderName='Other', senderEmail='other@example.test'. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'comment bỏ trống': {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi senderName/senderEmail khác danh tính token'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: body truyền senderName='Other', senderEmail='other@example.test'. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/v1/feedbacks với 'comment bỏ trống' và 'gửi senderName/senderEmail khác danh tính token': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 105. COM-FEEDBACK-0105 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / comment bỏ trống / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0105]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 105 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0105 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / comment bỏ trống / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0105] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Guest / comment bỏ trống / comment chạm biên tối đa 5.000 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'comment bỏ trống': {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment chạm biên tối đa 5.000 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/v1/feedbacks với 'comment bỏ trống' và 'comment chạm biên tối đa 5.000 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 106. COM-FEEDBACK-0106 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / comment bỏ trống / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0106]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 106 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0106 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / comment bỏ trống / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0106] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Guest / comment bỏ trống / comment vượt giới hạn 5.001 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment kéo dài 5.001 ký tự vượt MaxLength. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'comment bỏ trống': {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment vượt giới hạn 5.001 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment kéo dài 5.001 ký tự vượt MaxLength. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/v1/feedbacks với 'comment bỏ trống' và 'comment vượt giới hạn 5.001 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 107. COM-FEEDBACK-0107 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / comment bỏ trống / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0107]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 107 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0107 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / comment bỏ trống / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0107] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Guest / comment bỏ trống / mediaUrl dùng giao thức không an toàn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'comment bỏ trống': {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'mediaUrl dùng giao thức không an toàn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/v1/feedbacks với 'comment bỏ trống' và 'mediaUrl dùng giao thức không an toàn': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 108. COM-FEEDBACK-0108 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / comment bỏ trống / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0108]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 108 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0108 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / comment bỏ trống / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0108] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Guest / comment bỏ trống / recipeId không hợp lệ (<= 0). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: truyền recipeId=0 hoặc recipeId=-5 trong body. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'comment bỏ trống': {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipeId không hợp lệ (<= 0)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: truyền recipeId=0 hoặc recipeId=-5 trong body. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/v1/feedbacks với 'comment bỏ trống' và 'recipeId không hợp lệ (<= 0)': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 109. COM-FEEDBACK-0109 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / rating dưới biên (0) / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0109]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 109 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0109 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / rating dưới biên (0) / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0109] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Guest / rating dưới biên (0) / thông tin liên hệ chuẩn trong body. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: senderName/senderEmail hợp lệ; các trường khác theo input. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'rating dưới biên (0)': {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'thông tin liên hệ chuẩn trong body'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: senderName/senderEmail hợp lệ; các trường khác theo input. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/v1/feedbacks với 'rating dưới biên (0)' và 'thông tin liên hệ chuẩn trong body': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 110. COM-FEEDBACK-0110 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / rating dưới biên (0) / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0110]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 110 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0110 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / rating dưới biên (0) / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0110] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Guest / rating dưới biên (0) / gửi senderName/senderEmail khác danh tính token. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: body truyền senderName='Other', senderEmail='other@example.test'. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'rating dưới biên (0)': {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi senderName/senderEmail khác danh tính token'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: body truyền senderName='Other', senderEmail='other@example.test'. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/v1/feedbacks với 'rating dưới biên (0)' và 'gửi senderName/senderEmail khác danh tính token': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 111. COM-FEEDBACK-0111 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / rating dưới biên (0) / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0111]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 111 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0111 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / rating dưới biên (0) / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0111] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Guest / rating dưới biên (0) / comment chạm biên tối đa 5.000 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'rating dưới biên (0)': {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment chạm biên tối đa 5.000 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/v1/feedbacks với 'rating dưới biên (0)' và 'comment chạm biên tối đa 5.000 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 112. COM-FEEDBACK-0112 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / rating dưới biên (0) / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0112]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 112 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0112 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / rating dưới biên (0) / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0112] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Guest / rating dưới biên (0) / comment vượt giới hạn 5.001 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment kéo dài 5.001 ký tự vượt MaxLength. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'rating dưới biên (0)': {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment vượt giới hạn 5.001 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment kéo dài 5.001 ký tự vượt MaxLength. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/v1/feedbacks với 'rating dưới biên (0)' và 'comment vượt giới hạn 5.001 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 113. COM-FEEDBACK-0113 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / rating dưới biên (0) / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0113]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 113 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0113 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / rating dưới biên (0) / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0113] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Guest / rating dưới biên (0) / mediaUrl dùng giao thức không an toàn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'rating dưới biên (0)': {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'mediaUrl dùng giao thức không an toàn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/v1/feedbacks với 'rating dưới biên (0)' và 'mediaUrl dùng giao thức không an toàn': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 114. COM-FEEDBACK-0114 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / rating dưới biên (0) / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0114]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 114 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0114 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / rating dưới biên (0) / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0114] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Guest / rating dưới biên (0) / recipeId không hợp lệ (<= 0). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: truyền recipeId=0 hoặc recipeId=-5 trong body. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'rating dưới biên (0)': {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipeId không hợp lệ (<= 0)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: truyền recipeId=0 hoặc recipeId=-5 trong body. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/v1/feedbacks với 'rating dưới biên (0)' và 'recipeId không hợp lệ (<= 0)': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 115. COM-FEEDBACK-0115 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / rating trên biên (6) / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0115]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 115 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0115 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / rating trên biên (6) / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0115] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Guest / rating trên biên (6) / thông tin liên hệ chuẩn trong body. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: senderName/senderEmail hợp lệ; các trường khác theo input. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'rating trên biên (6)': {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'thông tin liên hệ chuẩn trong body'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: senderName/senderEmail hợp lệ; các trường khác theo input. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/v1/feedbacks với 'rating trên biên (6)' và 'thông tin liên hệ chuẩn trong body': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 116. COM-FEEDBACK-0116 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / rating trên biên (6) / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0116]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 116 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0116 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / rating trên biên (6) / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0116] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Guest / rating trên biên (6) / gửi senderName/senderEmail khác danh tính token. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: body truyền senderName='Other', senderEmail='other@example.test'. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'rating trên biên (6)': {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi senderName/senderEmail khác danh tính token'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: body truyền senderName='Other', senderEmail='other@example.test'. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/v1/feedbacks với 'rating trên biên (6)' và 'gửi senderName/senderEmail khác danh tính token': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 117. COM-FEEDBACK-0117 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / rating trên biên (6) / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0117]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 117 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0117 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / rating trên biên (6) / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0117] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Guest / rating trên biên (6) / comment chạm biên tối đa 5.000 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'rating trên biên (6)': {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment chạm biên tối đa 5.000 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/v1/feedbacks với 'rating trên biên (6)' và 'comment chạm biên tối đa 5.000 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 118. COM-FEEDBACK-0118 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / rating trên biên (6) / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0118]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 118 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0118 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / rating trên biên (6) / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0118] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Guest / rating trên biên (6) / comment vượt giới hạn 5.001 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment kéo dài 5.001 ký tự vượt MaxLength. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'rating trên biên (6)': {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment vượt giới hạn 5.001 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment kéo dài 5.001 ký tự vượt MaxLength. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/v1/feedbacks với 'rating trên biên (6)' và 'comment vượt giới hạn 5.001 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 119. COM-FEEDBACK-0119 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / rating trên biên (6) / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0119]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 119 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0119 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / rating trên biên (6) / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0119] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Guest / rating trên biên (6) / mediaUrl dùng giao thức không an toàn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'rating trên biên (6)': {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'mediaUrl dùng giao thức không an toàn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/v1/feedbacks với 'rating trên biên (6)' và 'mediaUrl dùng giao thức không an toàn': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 120. COM-FEEDBACK-0120 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / rating trên biên (6) / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0120]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 120 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0120 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Guest / rating trên biên (6) / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0120] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Guest / rating trên biên (6) / recipeId không hợp lệ (<= 0). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: truyền recipeId=0 hoặc recipeId=-5 trong body. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'rating trên biên (6)': {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipeId không hợp lệ (<= 0)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: truyền recipeId=0 hoặc recipeId=-5 trong body. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/v1/feedbacks với 'rating trên biên (6)' và 'recipeId không hợp lệ (<= 0)': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 121. COM-FEEDBACK-0121 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / feedback tối thiểu hợp lệ / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0121]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 121 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0121 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / feedback tối thiểu hợp lệ / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0121] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Member còn hạn / feedback tối thiểu hợp lệ / thông tin liên hệ chuẩn trong body. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: senderName/senderEmail hợp lệ; các trường khác theo input. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'feedback tối thiểu hợp lệ': {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'thông tin liên hệ chuẩn trong body'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: senderName/senderEmail hợp lệ; các trường khác theo input. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/v1/feedbacks ('feedback tối thiểu hợp lệ', 'thông tin liên hệ chuẩn trong body'): trả HTTP 201 Created, gắn UserId và tên/email xác thực từ JWT claims của Member còn hạn (bỏ qua senderName/senderEmail giả trong body), đồng thời ghi đúng 1 sự kiện FeedbackSubmitted vào Outbox trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 122. COM-FEEDBACK-0122 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / feedback tối thiểu hợp lệ / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0122]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 122 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0122 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / feedback tối thiểu hợp lệ / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0122] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Member còn hạn / feedback tối thiểu hợp lệ / gửi senderName/senderEmail khác danh tính token. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: body truyền senderName='Other', senderEmail='other@example.test'. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'feedback tối thiểu hợp lệ': {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi senderName/senderEmail khác danh tính token'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: body truyền senderName='Other', senderEmail='other@example.test'. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/v1/feedbacks ('feedback tối thiểu hợp lệ', 'gửi senderName/senderEmail khác danh tính token'): trả HTTP 201 Created, gắn UserId và tên/email xác thực từ JWT claims của Member còn hạn (bỏ qua senderName/senderEmail giả trong body), đồng thời ghi đúng 1 sự kiện FeedbackSubmitted vào Outbox trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 123. COM-FEEDBACK-0123 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / feedback tối thiểu hợp lệ / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0123]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 123 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0123 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / feedback tối thiểu hợp lệ / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0123] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Member còn hạn / feedback tối thiểu hợp lệ / comment chạm biên tối đa 5.000 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'feedback tối thiểu hợp lệ': {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment chạm biên tối đa 5.000 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/v1/feedbacks ('feedback tối thiểu hợp lệ', 'comment chạm biên tối đa 5.000 ký tự'): trả HTTP 201 Created, gắn UserId và tên/email xác thực từ JWT claims của Member còn hạn (bỏ qua senderName/senderEmail giả trong body), đồng thời ghi đúng 1 sự kiện FeedbackSubmitted vào Outbox trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 124. COM-FEEDBACK-0124 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / feedback tối thiểu hợp lệ / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0124]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 124 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0124 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / feedback tối thiểu hợp lệ / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0124] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Member còn hạn / feedback tối thiểu hợp lệ / comment vượt giới hạn 5.001 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment kéo dài 5.001 ký tự vượt MaxLength. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'feedback tối thiểu hợp lệ': {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment vượt giới hạn 5.001 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment kéo dài 5.001 ký tự vượt MaxLength. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/v1/feedbacks với 'feedback tối thiểu hợp lệ' và 'comment vượt giới hạn 5.001 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 125. COM-FEEDBACK-0125 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / feedback tối thiểu hợp lệ / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0125]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 125 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0125 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / feedback tối thiểu hợp lệ / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0125] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Member còn hạn / feedback tối thiểu hợp lệ / mediaUrl dùng giao thức không an toàn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'feedback tối thiểu hợp lệ': {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'mediaUrl dùng giao thức không an toàn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/v1/feedbacks với 'feedback tối thiểu hợp lệ' và 'mediaUrl dùng giao thức không an toàn': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 126. COM-FEEDBACK-0126 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / feedback tối thiểu hợp lệ / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0126]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 126 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0126 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / feedback tối thiểu hợp lệ / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0126] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Member còn hạn / feedback tối thiểu hợp lệ / recipeId không hợp lệ (<= 0). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: truyền recipeId=0 hoặc recipeId=-5 trong body. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'feedback tối thiểu hợp lệ': {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipeId không hợp lệ (<= 0)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: truyền recipeId=0 hoặc recipeId=-5 trong body. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/v1/feedbacks với 'feedback tối thiểu hợp lệ' và 'recipeId không hợp lệ (<= 0)': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 127. COM-FEEDBACK-0127 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / recipe feedback kèm HTTPS media / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0127]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 127 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0127 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / recipe feedback kèm HTTPS media / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0127] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Member còn hạn / recipe feedback kèm HTTPS media / thông tin liên hệ chuẩn trong body. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: senderName/senderEmail hợp lệ; các trường khác theo input. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'recipe feedback kèm HTTPS media': {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'thông tin liên hệ chuẩn trong body'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: senderName/senderEmail hợp lệ; các trường khác theo input. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/v1/feedbacks ('recipe feedback kèm HTTPS media', 'thông tin liên hệ chuẩn trong body'): trả HTTP 201 Created, gắn UserId và tên/email xác thực từ JWT claims của Member còn hạn (bỏ qua senderName/senderEmail giả trong body), đồng thời ghi đúng 1 sự kiện FeedbackSubmitted vào Outbox trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 128. COM-FEEDBACK-0128 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / recipe feedback kèm HTTPS media / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0128]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 128 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0128 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / recipe feedback kèm HTTPS media / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0128] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Member còn hạn / recipe feedback kèm HTTPS media / gửi senderName/senderEmail khác danh tính token. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: body truyền senderName='Other', senderEmail='other@example.test'. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'recipe feedback kèm HTTPS media': {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi senderName/senderEmail khác danh tính token'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: body truyền senderName='Other', senderEmail='other@example.test'. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/v1/feedbacks ('recipe feedback kèm HTTPS media', 'gửi senderName/senderEmail khác danh tính token'): trả HTTP 201 Created, gắn UserId và tên/email xác thực từ JWT claims của Member còn hạn (bỏ qua senderName/senderEmail giả trong body), đồng thời ghi đúng 1 sự kiện FeedbackSubmitted vào Outbox trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 129. COM-FEEDBACK-0129 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / recipe feedback kèm HTTPS media / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0129]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 129 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0129 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / recipe feedback kèm HTTPS media / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0129] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Member còn hạn / recipe feedback kèm HTTPS media / comment chạm biên tối đa 5.000 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'recipe feedback kèm HTTPS media': {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment chạm biên tối đa 5.000 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/v1/feedbacks ('recipe feedback kèm HTTPS media', 'comment chạm biên tối đa 5.000 ký tự'): trả HTTP 201 Created, gắn UserId và tên/email xác thực từ JWT claims của Member còn hạn (bỏ qua senderName/senderEmail giả trong body), đồng thời ghi đúng 1 sự kiện FeedbackSubmitted vào Outbox trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 130. COM-FEEDBACK-0130 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / recipe feedback kèm HTTPS media / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0130]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 130 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0130 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / recipe feedback kèm HTTPS media / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0130] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Member còn hạn / recipe feedback kèm HTTPS media / comment vượt giới hạn 5.001 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment kéo dài 5.001 ký tự vượt MaxLength. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'recipe feedback kèm HTTPS media': {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment vượt giới hạn 5.001 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment kéo dài 5.001 ký tự vượt MaxLength. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/v1/feedbacks với 'recipe feedback kèm HTTPS media' và 'comment vượt giới hạn 5.001 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 131. COM-FEEDBACK-0131 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / recipe feedback kèm HTTPS media / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0131]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 131 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0131 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / recipe feedback kèm HTTPS media / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0131] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Member còn hạn / recipe feedback kèm HTTPS media / mediaUrl dùng giao thức không an toàn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'recipe feedback kèm HTTPS media': {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'mediaUrl dùng giao thức không an toàn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/v1/feedbacks với 'recipe feedback kèm HTTPS media' và 'mediaUrl dùng giao thức không an toàn': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 132. COM-FEEDBACK-0132 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / recipe feedback kèm HTTPS media / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0132]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 132 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0132 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / recipe feedback kèm HTTPS media / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0132] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Member còn hạn / recipe feedback kèm HTTPS media / recipeId không hợp lệ (<= 0). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: truyền recipeId=0 hoặc recipeId=-5 trong body. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'recipe feedback kèm HTTPS media': {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipeId không hợp lệ (<= 0)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: truyền recipeId=0 hoặc recipeId=-5 trong body. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/v1/feedbacks với 'recipe feedback kèm HTTPS media' và 'recipeId không hợp lệ (<= 0)': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 133. COM-FEEDBACK-0133 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / comment bỏ trống / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0133]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 133 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0133 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / comment bỏ trống / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0133] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Member còn hạn / comment bỏ trống / thông tin liên hệ chuẩn trong body. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: senderName/senderEmail hợp lệ; các trường khác theo input. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'comment bỏ trống': {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'thông tin liên hệ chuẩn trong body'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: senderName/senderEmail hợp lệ; các trường khác theo input. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/v1/feedbacks với 'comment bỏ trống' và 'thông tin liên hệ chuẩn trong body': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 134. COM-FEEDBACK-0134 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / comment bỏ trống / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0134]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 134 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0134 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / comment bỏ trống / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0134] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Member còn hạn / comment bỏ trống / gửi senderName/senderEmail khác danh tính token. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: body truyền senderName='Other', senderEmail='other@example.test'. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'comment bỏ trống': {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi senderName/senderEmail khác danh tính token'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: body truyền senderName='Other', senderEmail='other@example.test'. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/v1/feedbacks với 'comment bỏ trống' và 'gửi senderName/senderEmail khác danh tính token': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 135. COM-FEEDBACK-0135 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / comment bỏ trống / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0135]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 135 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0135 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / comment bỏ trống / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0135] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Member còn hạn / comment bỏ trống / comment chạm biên tối đa 5.000 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'comment bỏ trống': {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment chạm biên tối đa 5.000 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/v1/feedbacks với 'comment bỏ trống' và 'comment chạm biên tối đa 5.000 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 136. COM-FEEDBACK-0136 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / comment bỏ trống / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0136]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 136 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0136 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / comment bỏ trống / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0136] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Member còn hạn / comment bỏ trống / comment vượt giới hạn 5.001 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment kéo dài 5.001 ký tự vượt MaxLength. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'comment bỏ trống': {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment vượt giới hạn 5.001 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment kéo dài 5.001 ký tự vượt MaxLength. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/v1/feedbacks với 'comment bỏ trống' và 'comment vượt giới hạn 5.001 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 137. COM-FEEDBACK-0137 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / comment bỏ trống / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0137]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 137 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0137 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / comment bỏ trống / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0137] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Member còn hạn / comment bỏ trống / mediaUrl dùng giao thức không an toàn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'comment bỏ trống': {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'mediaUrl dùng giao thức không an toàn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/v1/feedbacks với 'comment bỏ trống' và 'mediaUrl dùng giao thức không an toàn': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 138. COM-FEEDBACK-0138 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / comment bỏ trống / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0138]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 138 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0138 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / comment bỏ trống / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0138] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Member còn hạn / comment bỏ trống / recipeId không hợp lệ (<= 0). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: truyền recipeId=0 hoặc recipeId=-5 trong body. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'comment bỏ trống': {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipeId không hợp lệ (<= 0)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: truyền recipeId=0 hoặc recipeId=-5 trong body. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/v1/feedbacks với 'comment bỏ trống' và 'recipeId không hợp lệ (<= 0)': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 139. COM-FEEDBACK-0139 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / rating dưới biên (0) / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0139]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 139 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0139 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / rating dưới biên (0) / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0139] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Member còn hạn / rating dưới biên (0) / thông tin liên hệ chuẩn trong body. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: senderName/senderEmail hợp lệ; các trường khác theo input. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'rating dưới biên (0)': {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'thông tin liên hệ chuẩn trong body'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: senderName/senderEmail hợp lệ; các trường khác theo input. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/v1/feedbacks với 'rating dưới biên (0)' và 'thông tin liên hệ chuẩn trong body': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 140. COM-FEEDBACK-0140 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / rating dưới biên (0) / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0140]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 140 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0140 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / rating dưới biên (0) / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0140] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Member còn hạn / rating dưới biên (0) / gửi senderName/senderEmail khác danh tính token. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: body truyền senderName='Other', senderEmail='other@example.test'. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'rating dưới biên (0)': {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi senderName/senderEmail khác danh tính token'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: body truyền senderName='Other', senderEmail='other@example.test'. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/v1/feedbacks với 'rating dưới biên (0)' và 'gửi senderName/senderEmail khác danh tính token': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 141. COM-FEEDBACK-0141 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / rating dưới biên (0) / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0141]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 141 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0141 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / rating dưới biên (0) / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0141] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Member còn hạn / rating dưới biên (0) / comment chạm biên tối đa 5.000 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'rating dưới biên (0)': {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment chạm biên tối đa 5.000 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/v1/feedbacks với 'rating dưới biên (0)' và 'comment chạm biên tối đa 5.000 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 142. COM-FEEDBACK-0142 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / rating dưới biên (0) / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0142]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 142 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0142 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / rating dưới biên (0) / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0142] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Member còn hạn / rating dưới biên (0) / comment vượt giới hạn 5.001 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment kéo dài 5.001 ký tự vượt MaxLength. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'rating dưới biên (0)': {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment vượt giới hạn 5.001 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment kéo dài 5.001 ký tự vượt MaxLength. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/v1/feedbacks với 'rating dưới biên (0)' và 'comment vượt giới hạn 5.001 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 143. COM-FEEDBACK-0143 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / rating dưới biên (0) / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0143]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 143 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0143 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / rating dưới biên (0) / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0143] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Member còn hạn / rating dưới biên (0) / mediaUrl dùng giao thức không an toàn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'rating dưới biên (0)': {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'mediaUrl dùng giao thức không an toàn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/v1/feedbacks với 'rating dưới biên (0)' và 'mediaUrl dùng giao thức không an toàn': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 144. COM-FEEDBACK-0144 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / rating dưới biên (0) / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0144]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 144 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0144 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / rating dưới biên (0) / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0144] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Member còn hạn / rating dưới biên (0) / recipeId không hợp lệ (<= 0). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: truyền recipeId=0 hoặc recipeId=-5 trong body. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'rating dưới biên (0)': {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipeId không hợp lệ (<= 0)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: truyền recipeId=0 hoặc recipeId=-5 trong body. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/v1/feedbacks với 'rating dưới biên (0)' và 'recipeId không hợp lệ (<= 0)': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 145. COM-FEEDBACK-0145 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / rating trên biên (6) / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0145]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 145 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0145 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / rating trên biên (6) / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0145] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Member còn hạn / rating trên biên (6) / thông tin liên hệ chuẩn trong body. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: senderName/senderEmail hợp lệ; các trường khác theo input. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'rating trên biên (6)': {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'thông tin liên hệ chuẩn trong body'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: senderName/senderEmail hợp lệ; các trường khác theo input. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/v1/feedbacks với 'rating trên biên (6)' và 'thông tin liên hệ chuẩn trong body': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 146. COM-FEEDBACK-0146 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / rating trên biên (6) / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0146]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 146 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0146 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / rating trên biên (6) / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0146] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Member còn hạn / rating trên biên (6) / gửi senderName/senderEmail khác danh tính token. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: body truyền senderName='Other', senderEmail='other@example.test'. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'rating trên biên (6)': {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi senderName/senderEmail khác danh tính token'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: body truyền senderName='Other', senderEmail='other@example.test'. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/v1/feedbacks với 'rating trên biên (6)' và 'gửi senderName/senderEmail khác danh tính token': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 147. COM-FEEDBACK-0147 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / rating trên biên (6) / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0147]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 147 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0147 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / rating trên biên (6) / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0147] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Member còn hạn / rating trên biên (6) / comment chạm biên tối đa 5.000 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'rating trên biên (6)': {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment chạm biên tối đa 5.000 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/v1/feedbacks với 'rating trên biên (6)' và 'comment chạm biên tối đa 5.000 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 148. COM-FEEDBACK-0148 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / rating trên biên (6) / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0148]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 148 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0148 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / rating trên biên (6) / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0148] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Member còn hạn / rating trên biên (6) / comment vượt giới hạn 5.001 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment kéo dài 5.001 ký tự vượt MaxLength. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'rating trên biên (6)': {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment vượt giới hạn 5.001 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment kéo dài 5.001 ký tự vượt MaxLength. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/v1/feedbacks với 'rating trên biên (6)' và 'comment vượt giới hạn 5.001 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 149. COM-FEEDBACK-0149 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / rating trên biên (6) / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0149]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 149 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0149 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / rating trên biên (6) / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0149] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Member còn hạn / rating trên biên (6) / mediaUrl dùng giao thức không an toàn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'rating trên biên (6)': {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'mediaUrl dùng giao thức không an toàn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/v1/feedbacks với 'rating trên biên (6)' và 'mediaUrl dùng giao thức không an toàn': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 150. COM-FEEDBACK-0150 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / rating trên biên (6) / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0150]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 150 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0150 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Member còn hạn / rating trên biên (6) / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0150] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Member còn hạn / rating trên biên (6) / recipeId không hợp lệ (<= 0). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: truyền recipeId=0 hoặc recipeId=-5 trong body. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'rating trên biên (6)': {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipeId không hợp lệ (<= 0)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: truyền recipeId=0 hoặc recipeId=-5 trong body. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/v1/feedbacks với 'rating trên biên (6)' và 'recipeId không hợp lệ (<= 0)': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 151. COM-FEEDBACK-0151 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / feedback tối thiểu hợp lệ / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0151]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 151 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0151 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / feedback tối thiểu hợp lệ / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0151] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Admin / feedback tối thiểu hợp lệ / thông tin liên hệ chuẩn trong body. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: senderName/senderEmail hợp lệ; các trường khác theo input. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'feedback tối thiểu hợp lệ': {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'thông tin liên hệ chuẩn trong body'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: senderName/senderEmail hợp lệ; các trường khác theo input. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/v1/feedbacks ('feedback tối thiểu hợp lệ', 'thông tin liên hệ chuẩn trong body'): trả HTTP 201 Created, gắn UserId và tên/email xác thực từ JWT claims của Admin (bỏ qua senderName/senderEmail giả trong body), đồng thời ghi đúng 1 sự kiện FeedbackSubmitted vào Outbox trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 152. COM-FEEDBACK-0152 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / feedback tối thiểu hợp lệ / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0152]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 152 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0152 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / feedback tối thiểu hợp lệ / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0152] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Admin / feedback tối thiểu hợp lệ / gửi senderName/senderEmail khác danh tính token. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: body truyền senderName='Other', senderEmail='other@example.test'. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'feedback tối thiểu hợp lệ': {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi senderName/senderEmail khác danh tính token'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: body truyền senderName='Other', senderEmail='other@example.test'. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/v1/feedbacks ('feedback tối thiểu hợp lệ', 'gửi senderName/senderEmail khác danh tính token'): trả HTTP 201 Created, gắn UserId và tên/email xác thực từ JWT claims của Admin (bỏ qua senderName/senderEmail giả trong body), đồng thời ghi đúng 1 sự kiện FeedbackSubmitted vào Outbox trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 153. COM-FEEDBACK-0153 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / feedback tối thiểu hợp lệ / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0153]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 153 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0153 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / feedback tối thiểu hợp lệ / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0153] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Admin / feedback tối thiểu hợp lệ / comment chạm biên tối đa 5.000 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'feedback tối thiểu hợp lệ': {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment chạm biên tối đa 5.000 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/v1/feedbacks ('feedback tối thiểu hợp lệ', 'comment chạm biên tối đa 5.000 ký tự'): trả HTTP 201 Created, gắn UserId và tên/email xác thực từ JWT claims của Admin (bỏ qua senderName/senderEmail giả trong body), đồng thời ghi đúng 1 sự kiện FeedbackSubmitted vào Outbox trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 154. COM-FEEDBACK-0154 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / feedback tối thiểu hợp lệ / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0154]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 154 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0154 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / feedback tối thiểu hợp lệ / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0154] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Admin / feedback tối thiểu hợp lệ / comment vượt giới hạn 5.001 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment kéo dài 5.001 ký tự vượt MaxLength. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'feedback tối thiểu hợp lệ': {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment vượt giới hạn 5.001 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment kéo dài 5.001 ký tự vượt MaxLength. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/v1/feedbacks với 'feedback tối thiểu hợp lệ' và 'comment vượt giới hạn 5.001 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 155. COM-FEEDBACK-0155 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / feedback tối thiểu hợp lệ / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0155]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 155 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0155 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / feedback tối thiểu hợp lệ / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0155] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Admin / feedback tối thiểu hợp lệ / mediaUrl dùng giao thức không an toàn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'feedback tối thiểu hợp lệ': {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'mediaUrl dùng giao thức không an toàn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/v1/feedbacks với 'feedback tối thiểu hợp lệ' và 'mediaUrl dùng giao thức không an toàn': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 156. COM-FEEDBACK-0156 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / feedback tối thiểu hợp lệ / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0156]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 156 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0156 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / feedback tối thiểu hợp lệ / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0156] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Admin / feedback tối thiểu hợp lệ / recipeId không hợp lệ (<= 0). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: truyền recipeId=0 hoặc recipeId=-5 trong body. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'feedback tối thiểu hợp lệ': {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipeId không hợp lệ (<= 0)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"QA feedback","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: truyền recipeId=0 hoặc recipeId=-5 trong body. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/v1/feedbacks với 'feedback tối thiểu hợp lệ' và 'recipeId không hợp lệ (<= 0)': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 157. COM-FEEDBACK-0157 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / recipe feedback kèm HTTPS media / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0157]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 157 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0157 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / recipe feedback kèm HTTPS media / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0157] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Admin / recipe feedback kèm HTTPS media / thông tin liên hệ chuẩn trong body. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: senderName/senderEmail hợp lệ; các trường khác theo input. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'recipe feedback kèm HTTPS media': {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'thông tin liên hệ chuẩn trong body'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: senderName/senderEmail hợp lệ; các trường khác theo input. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/v1/feedbacks ('recipe feedback kèm HTTPS media', 'thông tin liên hệ chuẩn trong body'): trả HTTP 201 Created, gắn UserId và tên/email xác thực từ JWT claims của Admin (bỏ qua senderName/senderEmail giả trong body), đồng thời ghi đúng 1 sự kiện FeedbackSubmitted vào Outbox trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 158. COM-FEEDBACK-0158 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / recipe feedback kèm HTTPS media / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0158]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 158 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0158 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / recipe feedback kèm HTTPS media / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0158] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Admin / recipe feedback kèm HTTPS media / gửi senderName/senderEmail khác danh tính token. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: body truyền senderName='Other', senderEmail='other@example.test'. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'recipe feedback kèm HTTPS media': {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi senderName/senderEmail khác danh tính token'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: body truyền senderName='Other', senderEmail='other@example.test'. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/v1/feedbacks ('recipe feedback kèm HTTPS media', 'gửi senderName/senderEmail khác danh tính token'): trả HTTP 201 Created, gắn UserId và tên/email xác thực từ JWT claims của Admin (bỏ qua senderName/senderEmail giả trong body), đồng thời ghi đúng 1 sự kiện FeedbackSubmitted vào Outbox trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 159. COM-FEEDBACK-0159 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / recipe feedback kèm HTTPS media / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0159]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 159 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0159 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / recipe feedback kèm HTTPS media / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0159] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Admin / recipe feedback kèm HTTPS media / comment chạm biên tối đa 5.000 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'recipe feedback kèm HTTPS media': {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment chạm biên tối đa 5.000 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/v1/feedbacks ('recipe feedback kèm HTTPS media', 'comment chạm biên tối đa 5.000 ký tự'): trả HTTP 201 Created, gắn UserId và tên/email xác thực từ JWT claims của Admin (bỏ qua senderName/senderEmail giả trong body), đồng thời ghi đúng 1 sự kiện FeedbackSubmitted vào Outbox trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 160. COM-FEEDBACK-0160 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / recipe feedback kèm HTTPS media / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0160]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 160 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0160 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / recipe feedback kèm HTTPS media / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0160] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Admin / recipe feedback kèm HTTPS media / comment vượt giới hạn 5.001 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment kéo dài 5.001 ký tự vượt MaxLength. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'recipe feedback kèm HTTPS media': {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment vượt giới hạn 5.001 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment kéo dài 5.001 ký tự vượt MaxLength. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/v1/feedbacks với 'recipe feedback kèm HTTPS media' và 'comment vượt giới hạn 5.001 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 161. COM-FEEDBACK-0161 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / recipe feedback kèm HTTPS media / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0161]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 161 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0161 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / recipe feedback kèm HTTPS media / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0161] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Admin / recipe feedback kèm HTTPS media / mediaUrl dùng giao thức không an toàn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'recipe feedback kèm HTTPS media': {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'mediaUrl dùng giao thức không an toàn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/v1/feedbacks với 'recipe feedback kèm HTTPS media' và 'mediaUrl dùng giao thức không an toàn': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 162. COM-FEEDBACK-0162 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / recipe feedback kèm HTTPS media / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0162]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 162 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0162 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / recipe feedback kèm HTTPS media / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0162] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Admin / recipe feedback kèm HTTPS media / recipeId không hợp lệ (<= 0). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: truyền recipeId=0 hoặc recipeId=-5 trong body. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'recipe feedback kèm HTTPS media': {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipeId không hợp lệ (<= 0)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"recipeId":501,"comment":"Great dish","rating":4,"mediaUrl":"https://qa.example.test/photo.webp","senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: truyền recipeId=0 hoặc recipeId=-5 trong body. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/v1/feedbacks với 'recipe feedback kèm HTTPS media' và 'recipeId không hợp lệ (<= 0)': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 163. COM-FEEDBACK-0163 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / comment bỏ trống / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0163]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 163 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0163 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / comment bỏ trống / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0163] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Admin / comment bỏ trống / thông tin liên hệ chuẩn trong body. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: senderName/senderEmail hợp lệ; các trường khác theo input. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'comment bỏ trống': {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'thông tin liên hệ chuẩn trong body'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: senderName/senderEmail hợp lệ; các trường khác theo input. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/v1/feedbacks với 'comment bỏ trống' và 'thông tin liên hệ chuẩn trong body': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 164. COM-FEEDBACK-0164 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / comment bỏ trống / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0164]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 164 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0164 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / comment bỏ trống / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0164] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Admin / comment bỏ trống / gửi senderName/senderEmail khác danh tính token. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: body truyền senderName='Other', senderEmail='other@example.test'. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'comment bỏ trống': {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi senderName/senderEmail khác danh tính token'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: body truyền senderName='Other', senderEmail='other@example.test'. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/v1/feedbacks với 'comment bỏ trống' và 'gửi senderName/senderEmail khác danh tính token': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 165. COM-FEEDBACK-0165 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / comment bỏ trống / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0165]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 165 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0165 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / comment bỏ trống / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0165] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Admin / comment bỏ trống / comment chạm biên tối đa 5.000 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'comment bỏ trống': {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment chạm biên tối đa 5.000 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/v1/feedbacks với 'comment bỏ trống' và 'comment chạm biên tối đa 5.000 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 166. COM-FEEDBACK-0166 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / comment bỏ trống / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0166]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 166 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0166 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / comment bỏ trống / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0166] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Admin / comment bỏ trống / comment vượt giới hạn 5.001 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment kéo dài 5.001 ký tự vượt MaxLength. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'comment bỏ trống': {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment vượt giới hạn 5.001 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment kéo dài 5.001 ký tự vượt MaxLength. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/v1/feedbacks với 'comment bỏ trống' và 'comment vượt giới hạn 5.001 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 167. COM-FEEDBACK-0167 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / comment bỏ trống / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0167]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 167 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0167 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / comment bỏ trống / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0167] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Admin / comment bỏ trống / mediaUrl dùng giao thức không an toàn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'comment bỏ trống': {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'mediaUrl dùng giao thức không an toàn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/v1/feedbacks với 'comment bỏ trống' và 'mediaUrl dùng giao thức không an toàn': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 168. COM-FEEDBACK-0168 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / comment bỏ trống / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0168]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 168 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0168 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / comment bỏ trống / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0168] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Admin / comment bỏ trống / recipeId không hợp lệ (<= 0). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: truyền recipeId=0 hoặc recipeId=-5 trong body. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'comment bỏ trống': {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipeId không hợp lệ (<= 0)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"   ","rating":5,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: truyền recipeId=0 hoặc recipeId=-5 trong body. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/v1/feedbacks với 'comment bỏ trống' và 'recipeId không hợp lệ (<= 0)': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 169. COM-FEEDBACK-0169 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / rating dưới biên (0) / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0169]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 169 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0169 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / rating dưới biên (0) / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0169] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Admin / rating dưới biên (0) / thông tin liên hệ chuẩn trong body. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: senderName/senderEmail hợp lệ; các trường khác theo input. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'rating dưới biên (0)': {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'thông tin liên hệ chuẩn trong body'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: senderName/senderEmail hợp lệ; các trường khác theo input. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/v1/feedbacks với 'rating dưới biên (0)' và 'thông tin liên hệ chuẩn trong body': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 170. COM-FEEDBACK-0170 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / rating dưới biên (0) / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0170]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 170 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0170 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / rating dưới biên (0) / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0170] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Admin / rating dưới biên (0) / gửi senderName/senderEmail khác danh tính token. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: body truyền senderName='Other', senderEmail='other@example.test'. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'rating dưới biên (0)': {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi senderName/senderEmail khác danh tính token'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: body truyền senderName='Other', senderEmail='other@example.test'. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/v1/feedbacks với 'rating dưới biên (0)' và 'gửi senderName/senderEmail khác danh tính token': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 171. COM-FEEDBACK-0171 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / rating dưới biên (0) / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0171]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 171 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0171 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / rating dưới biên (0) / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0171] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Admin / rating dưới biên (0) / comment chạm biên tối đa 5.000 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'rating dưới biên (0)': {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment chạm biên tối đa 5.000 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/v1/feedbacks với 'rating dưới biên (0)' và 'comment chạm biên tối đa 5.000 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 172. COM-FEEDBACK-0172 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / rating dưới biên (0) / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0172]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 172 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0172 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / rating dưới biên (0) / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0172] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Admin / rating dưới biên (0) / comment vượt giới hạn 5.001 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment kéo dài 5.001 ký tự vượt MaxLength. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'rating dưới biên (0)': {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment vượt giới hạn 5.001 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment kéo dài 5.001 ký tự vượt MaxLength. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/v1/feedbacks với 'rating dưới biên (0)' và 'comment vượt giới hạn 5.001 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 173. COM-FEEDBACK-0173 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / rating dưới biên (0) / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0173]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 173 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0173 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / rating dưới biên (0) / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0173] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Admin / rating dưới biên (0) / mediaUrl dùng giao thức không an toàn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'rating dưới biên (0)': {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'mediaUrl dùng giao thức không an toàn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/v1/feedbacks với 'rating dưới biên (0)' và 'mediaUrl dùng giao thức không an toàn': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 174. COM-FEEDBACK-0174 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / rating dưới biên (0) / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0174]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 174 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0174 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / rating dưới biên (0) / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0174] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Admin / rating dưới biên (0) / recipeId không hợp lệ (<= 0). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: truyền recipeId=0 hoặc recipeId=-5 trong body. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'rating dưới biên (0)': {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipeId không hợp lệ (<= 0)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"QA","rating":0,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: truyền recipeId=0 hoặc recipeId=-5 trong body. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/v1/feedbacks với 'rating dưới biên (0)' và 'recipeId không hợp lệ (<= 0)': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 175. COM-FEEDBACK-0175 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / rating trên biên (6) / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0175]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 175 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0175 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / rating trên biên (6) / thông tin liên hệ chuẩn trong body [COM-FEEDBACK-0175] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Admin / rating trên biên (6) / thông tin liên hệ chuẩn trong body. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: senderName/senderEmail hợp lệ; các trường khác theo input. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'rating trên biên (6)': {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'thông tin liên hệ chuẩn trong body'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: senderName/senderEmail hợp lệ; các trường khác theo input. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/v1/feedbacks với 'rating trên biên (6)' và 'thông tin liên hệ chuẩn trong body': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 176. COM-FEEDBACK-0176 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / rating trên biên (6) / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0176]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 176 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0176 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / rating trên biên (6) / gửi senderName/senderEmail khác danh tính token [COM-FEEDBACK-0176] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Admin / rating trên biên (6) / gửi senderName/senderEmail khác danh tính token. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: body truyền senderName='Other', senderEmail='other@example.test'. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'rating trên biên (6)': {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gửi senderName/senderEmail khác danh tính token'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: body truyền senderName='Other', senderEmail='other@example.test'. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/v1/feedbacks với 'rating trên biên (6)' và 'gửi senderName/senderEmail khác danh tính token': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 177. COM-FEEDBACK-0177 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / rating trên biên (6) / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0177]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 177 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0177 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / rating trên biên (6) / comment chạm biên tối đa 5.000 ký tự [COM-FEEDBACK-0177] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Admin / rating trên biên (6) / comment chạm biên tối đa 5.000 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'rating trên biên (6)': {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment chạm biên tối đa 5.000 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment có độ dài đúng 5.000 ký tự (trừ khi input đang test comment rỗng). Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/v1/feedbacks với 'rating trên biên (6)' và 'comment chạm biên tối đa 5.000 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 178. COM-FEEDBACK-0178 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / rating trên biên (6) / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0178]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 178 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0178 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / rating trên biên (6) / comment vượt giới hạn 5.001 ký tự [COM-FEEDBACK-0178] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Admin / rating trên biên (6) / comment vượt giới hạn 5.001 ký tự. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: trường comment kéo dài 5.001 ký tự vượt MaxLength. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'rating trên biên (6)': {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'comment vượt giới hạn 5.001 ký tự'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: trường comment kéo dài 5.001 ký tự vượt MaxLength. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/v1/feedbacks với 'rating trên biên (6)' và 'comment vượt giới hạn 5.001 ký tự': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 179. COM-FEEDBACK-0179 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / rating trên biên (6) / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0179]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 179 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0179 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / rating trên biên (6) / mediaUrl dùng giao thức không an toàn [COM-FEEDBACK-0179] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Admin / rating trên biên (6) / mediaUrl dùng giao thức không an toàn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'rating trên biên (6)': {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'mediaUrl dùng giao thức không an toàn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: mediaUrl='javascript:alert(1)' hoặc 'http://insecure.local/a.jpg'. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/v1/feedbacks với 'rating trên biên (6)' và 'mediaUrl dùng giao thức không an toàn': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 180. COM-FEEDBACK-0180 — Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / rating trên biên (6) / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0180]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 180 |
| 2 | **ID/Mã kiểm thử** | COM-FEEDBACK-0180 |
| 3 | **Tên kiểm thử** | Gửi feedback công thức hoặc góp ý chung [POST /api/v1/feedbacks] — Admin / rating trên biên (6) / recipeId không hợp lệ (<= 0) [COM-FEEDBACK-0180] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Gửi feedback công thức hoặc góp ý chung tại POST /api/v1/feedbacks với Admin / rating trên biên (6) / recipeId không hợp lệ (<= 0). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: truyền recipeId=0 hoặc recipeId=-5 trong body. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/v1/feedbacks với vector 'rating trên biên (6)': {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipeId không hợp lệ (<= 0)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"comment":"QA","rating":6,"senderName":"An QA","senderEmail":"an.qa@example.test"}. Fixture/precondition: truyền recipeId=0 hoặc recipeId=-5 trong body. Route/action: POST /api/v1/feedbacks. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/v1/feedbacks với 'rating trên biên (6)' và 'recipeId không hợp lệ (<= 0)': bị chặn HTTP 400 Bad Request validation; 0 dòng Feedbacks và 0 dòng CommunityOutboxMessages được ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.CreateFeedbackAsync/ValidateFeedback; CreateFeedbackRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |
