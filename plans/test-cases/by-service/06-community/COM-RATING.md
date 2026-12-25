# COM-RATING — Rating summary

- **Service / Thư mục:** `06-community` — Community - Feedback - Share
- **Mã nguồn đối chiếu:** `services/community/`
- **Tổng số test case:** **100** (`Critical`: 0 · `Major`: 100 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `COM-RATING-0001` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / chưa có rating nào / recipe tồn tại (501) [COM-RATING-0001] | Major | Untested |
| 2 | `COM-RATING-0002` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / chưa có rating nào / recipe chưa có trong DB (999999) [COM-RATING-0002] | Major | Untested |
| 3 | `COM-RATING-0003` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / chưa có rating nào / route recipeId bằng 0 [COM-RATING-0003] | Major | Untested |
| 4 | `COM-RATING-0004` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / chưa có rating nào / route recipeId âm (-1) [COM-RATING-0004] | Major | Untested |
| 5 | `COM-RATING-0005` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / chưa có rating nào / sau khi xóa 1 đánh giá sao [COM-RATING-0005] | Major | Untested |
| 6 | `COM-RATING-0006` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / rating đồng nhất [5,5,5] / recipe tồn tại (501) [COM-RATING-0006] | Major | Untested |
| 7 | `COM-RATING-0007` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / rating đồng nhất [5,5,5] / recipe chưa có trong DB (999999) [COM-RATING-0007] | Major | Untested |
| 8 | `COM-RATING-0008` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / rating đồng nhất [5,5,5] / route recipeId bằng 0 [COM-RATING-0008] | Major | Untested |
| 9 | `COM-RATING-0009` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / rating đồng nhất [5,5,5] / route recipeId âm (-1) [COM-RATING-0009] | Major | Untested |
| 10 | `COM-RATING-0010` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / rating đồng nhất [5,5,5] / sau khi xóa 1 đánh giá sao [COM-RATING-0010] | Major | Untested |
| 11 | `COM-RATING-0011` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / rating hỗn hợp [1,3,5] / recipe tồn tại (501) [COM-RATING-0011] | Major | Untested |
| 12 | `COM-RATING-0012` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / rating hỗn hợp [1,3,5] / recipe chưa có trong DB (999999) [COM-RATING-0012] | Major | Untested |
| 13 | `COM-RATING-0013` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / rating hỗn hợp [1,3,5] / route recipeId bằng 0 [COM-RATING-0013] | Major | Untested |
| 14 | `COM-RATING-0014` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / rating hỗn hợp [1,3,5] / route recipeId âm (-1) [COM-RATING-0014] | Major | Untested |
| 15 | `COM-RATING-0015` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / rating hỗn hợp [1,3,5] / sau khi xóa 1 đánh giá sao [COM-RATING-0015] | Major | Untested |
| 16 | `COM-RATING-0016` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / chỉ có nhận xét không chấm sao / recipe tồn tại (501) [COM-RATING-0016] | Major | Untested |
| 17 | `COM-RATING-0017` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / chỉ có nhận xét không chấm sao / recipe chưa có trong DB (999999) [COM-RATING-0017] | Major | Untested |
| 18 | `COM-RATING-0018` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / chỉ có nhận xét không chấm sao / route recipeId bằng 0 [COM-RATING-0018] | Major | Untested |
| 19 | `COM-RATING-0019` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / chỉ có nhận xét không chấm sao / route recipeId âm (-1) [COM-RATING-0019] | Major | Untested |
| 20 | `COM-RATING-0020` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / chỉ có nhận xét không chấm sao / sau khi xóa 1 đánh giá sao [COM-RATING-0020] | Major | Untested |
| 21 | `COM-RATING-0021` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / chưa có rating nào / recipe tồn tại (501) [COM-RATING-0021] | Major | Untested |
| 22 | `COM-RATING-0022` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / chưa có rating nào / recipe chưa có trong DB (999999) [COM-RATING-0022] | Major | Untested |
| 23 | `COM-RATING-0023` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / chưa có rating nào / route recipeId bằng 0 [COM-RATING-0023] | Major | Untested |
| 24 | `COM-RATING-0024` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / chưa có rating nào / route recipeId âm (-1) [COM-RATING-0024] | Major | Untested |
| 25 | `COM-RATING-0025` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / chưa có rating nào / sau khi xóa 1 đánh giá sao [COM-RATING-0025] | Major | Untested |
| 26 | `COM-RATING-0026` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / rating đồng nhất [5,5,5] / recipe tồn tại (501) [COM-RATING-0026] | Major | Untested |
| 27 | `COM-RATING-0027` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / rating đồng nhất [5,5,5] / recipe chưa có trong DB (999999) [COM-RATING-0027] | Major | Untested |
| 28 | `COM-RATING-0028` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / rating đồng nhất [5,5,5] / route recipeId bằng 0 [COM-RATING-0028] | Major | Untested |
| 29 | `COM-RATING-0029` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / rating đồng nhất [5,5,5] / route recipeId âm (-1) [COM-RATING-0029] | Major | Untested |
| 30 | `COM-RATING-0030` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / rating đồng nhất [5,5,5] / sau khi xóa 1 đánh giá sao [COM-RATING-0030] | Major | Untested |
| 31 | `COM-RATING-0031` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / rating hỗn hợp [1,3,5] / recipe tồn tại (501) [COM-RATING-0031] | Major | Untested |
| 32 | `COM-RATING-0032` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / rating hỗn hợp [1,3,5] / recipe chưa có trong DB (999999) [COM-RATING-0032] | Major | Untested |
| 33 | `COM-RATING-0033` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / rating hỗn hợp [1,3,5] / route recipeId bằng 0 [COM-RATING-0033] | Major | Untested |
| 34 | `COM-RATING-0034` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / rating hỗn hợp [1,3,5] / route recipeId âm (-1) [COM-RATING-0034] | Major | Untested |
| 35 | `COM-RATING-0035` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / rating hỗn hợp [1,3,5] / sau khi xóa 1 đánh giá sao [COM-RATING-0035] | Major | Untested |
| 36 | `COM-RATING-0036` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / chỉ có nhận xét không chấm sao / recipe tồn tại (501) [COM-RATING-0036] | Major | Untested |
| 37 | `COM-RATING-0037` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / chỉ có nhận xét không chấm sao / recipe chưa có trong DB (999999) [COM-RATING-0037] | Major | Untested |
| 38 | `COM-RATING-0038` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / chỉ có nhận xét không chấm sao / route recipeId bằng 0 [COM-RATING-0038] | Major | Untested |
| 39 | `COM-RATING-0039` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / chỉ có nhận xét không chấm sao / route recipeId âm (-1) [COM-RATING-0039] | Major | Untested |
| 40 | `COM-RATING-0040` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / chỉ có nhận xét không chấm sao / sau khi xóa 1 đánh giá sao [COM-RATING-0040] | Major | Untested |
| 41 | `COM-RATING-0041` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / chưa có rating nào / recipe tồn tại (501) [COM-RATING-0041] | Major | Untested |
| 42 | `COM-RATING-0042` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / chưa có rating nào / recipe chưa có trong DB (999999) [COM-RATING-0042] | Major | Untested |
| 43 | `COM-RATING-0043` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / chưa có rating nào / route recipeId bằng 0 [COM-RATING-0043] | Major | Untested |
| 44 | `COM-RATING-0044` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / chưa có rating nào / route recipeId âm (-1) [COM-RATING-0044] | Major | Untested |
| 45 | `COM-RATING-0045` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / chưa có rating nào / sau khi xóa 1 đánh giá sao [COM-RATING-0045] | Major | Untested |
| 46 | `COM-RATING-0046` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / rating đồng nhất [5,5,5] / recipe tồn tại (501) [COM-RATING-0046] | Major | Untested |
| 47 | `COM-RATING-0047` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / rating đồng nhất [5,5,5] / recipe chưa có trong DB (999999) [COM-RATING-0047] | Major | Untested |
| 48 | `COM-RATING-0048` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / rating đồng nhất [5,5,5] / route recipeId bằng 0 [COM-RATING-0048] | Major | Untested |
| 49 | `COM-RATING-0049` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / rating đồng nhất [5,5,5] / route recipeId âm (-1) [COM-RATING-0049] | Major | Untested |
| 50 | `COM-RATING-0050` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / rating đồng nhất [5,5,5] / sau khi xóa 1 đánh giá sao [COM-RATING-0050] | Major | Untested |
| 51 | `COM-RATING-0051` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / rating hỗn hợp [1,3,5] / recipe tồn tại (501) [COM-RATING-0051] | Major | Untested |
| 52 | `COM-RATING-0052` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / rating hỗn hợp [1,3,5] / recipe chưa có trong DB (999999) [COM-RATING-0052] | Major | Untested |
| 53 | `COM-RATING-0053` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / rating hỗn hợp [1,3,5] / route recipeId bằng 0 [COM-RATING-0053] | Major | Untested |
| 54 | `COM-RATING-0054` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / rating hỗn hợp [1,3,5] / route recipeId âm (-1) [COM-RATING-0054] | Major | Untested |
| 55 | `COM-RATING-0055` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / rating hỗn hợp [1,3,5] / sau khi xóa 1 đánh giá sao [COM-RATING-0055] | Major | Untested |
| 56 | `COM-RATING-0056` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / chỉ có nhận xét không chấm sao / recipe tồn tại (501) [COM-RATING-0056] | Major | Untested |
| 57 | `COM-RATING-0057` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / chỉ có nhận xét không chấm sao / recipe chưa có trong DB (999999) [COM-RATING-0057] | Major | Untested |
| 58 | `COM-RATING-0058` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / chỉ có nhận xét không chấm sao / route recipeId bằng 0 [COM-RATING-0058] | Major | Untested |
| 59 | `COM-RATING-0059` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / chỉ có nhận xét không chấm sao / route recipeId âm (-1) [COM-RATING-0059] | Major | Untested |
| 60 | `COM-RATING-0060` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / chỉ có nhận xét không chấm sao / sau khi xóa 1 đánh giá sao [COM-RATING-0060] | Major | Untested |
| 61 | `COM-RATING-0061` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / chưa có rating nào / recipe tồn tại (501) [COM-RATING-0061] | Major | Untested |
| 62 | `COM-RATING-0062` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / chưa có rating nào / recipe chưa có trong DB (999999) [COM-RATING-0062] | Major | Untested |
| 63 | `COM-RATING-0063` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / chưa có rating nào / route recipeId bằng 0 [COM-RATING-0063] | Major | Untested |
| 64 | `COM-RATING-0064` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / chưa có rating nào / route recipeId âm (-1) [COM-RATING-0064] | Major | Untested |
| 65 | `COM-RATING-0065` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / chưa có rating nào / sau khi xóa 1 đánh giá sao [COM-RATING-0065] | Major | Untested |
| 66 | `COM-RATING-0066` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / rating đồng nhất [5,5,5] / recipe tồn tại (501) [COM-RATING-0066] | Major | Untested |
| 67 | `COM-RATING-0067` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / rating đồng nhất [5,5,5] / recipe chưa có trong DB (999999) [COM-RATING-0067] | Major | Untested |
| 68 | `COM-RATING-0068` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / rating đồng nhất [5,5,5] / route recipeId bằng 0 [COM-RATING-0068] | Major | Untested |
| 69 | `COM-RATING-0069` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / rating đồng nhất [5,5,5] / route recipeId âm (-1) [COM-RATING-0069] | Major | Untested |
| 70 | `COM-RATING-0070` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / rating đồng nhất [5,5,5] / sau khi xóa 1 đánh giá sao [COM-RATING-0070] | Major | Untested |
| 71 | `COM-RATING-0071` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / rating hỗn hợp [1,3,5] / recipe tồn tại (501) [COM-RATING-0071] | Major | Untested |
| 72 | `COM-RATING-0072` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / rating hỗn hợp [1,3,5] / recipe chưa có trong DB (999999) [COM-RATING-0072] | Major | Untested |
| 73 | `COM-RATING-0073` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / rating hỗn hợp [1,3,5] / route recipeId bằng 0 [COM-RATING-0073] | Major | Untested |
| 74 | `COM-RATING-0074` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / rating hỗn hợp [1,3,5] / route recipeId âm (-1) [COM-RATING-0074] | Major | Untested |
| 75 | `COM-RATING-0075` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / rating hỗn hợp [1,3,5] / sau khi xóa 1 đánh giá sao [COM-RATING-0075] | Major | Untested |
| 76 | `COM-RATING-0076` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / chỉ có nhận xét không chấm sao / recipe tồn tại (501) [COM-RATING-0076] | Major | Untested |
| 77 | `COM-RATING-0077` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / chỉ có nhận xét không chấm sao / recipe chưa có trong DB (999999) [COM-RATING-0077] | Major | Untested |
| 78 | `COM-RATING-0078` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / chỉ có nhận xét không chấm sao / route recipeId bằng 0 [COM-RATING-0078] | Major | Untested |
| 79 | `COM-RATING-0079` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / chỉ có nhận xét không chấm sao / route recipeId âm (-1) [COM-RATING-0079] | Major | Untested |
| 80 | `COM-RATING-0080` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / chỉ có nhận xét không chấm sao / sau khi xóa 1 đánh giá sao [COM-RATING-0080] | Major | Untested |
| 81 | `COM-RATING-0081` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / chưa có rating nào / recipe tồn tại (501) [COM-RATING-0081] | Major | Untested |
| 82 | `COM-RATING-0082` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / chưa có rating nào / recipe chưa có trong DB (999999) [COM-RATING-0082] | Major | Untested |
| 83 | `COM-RATING-0083` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / chưa có rating nào / route recipeId bằng 0 [COM-RATING-0083] | Major | Untested |
| 84 | `COM-RATING-0084` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / chưa có rating nào / route recipeId âm (-1) [COM-RATING-0084] | Major | Untested |
| 85 | `COM-RATING-0085` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / chưa có rating nào / sau khi xóa 1 đánh giá sao [COM-RATING-0085] | Major | Untested |
| 86 | `COM-RATING-0086` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / rating đồng nhất [5,5,5] / recipe tồn tại (501) [COM-RATING-0086] | Major | Untested |
| 87 | `COM-RATING-0087` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / rating đồng nhất [5,5,5] / recipe chưa có trong DB (999999) [COM-RATING-0087] | Major | Untested |
| 88 | `COM-RATING-0088` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / rating đồng nhất [5,5,5] / route recipeId bằng 0 [COM-RATING-0088] | Major | Untested |
| 89 | `COM-RATING-0089` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / rating đồng nhất [5,5,5] / route recipeId âm (-1) [COM-RATING-0089] | Major | Untested |
| 90 | `COM-RATING-0090` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / rating đồng nhất [5,5,5] / sau khi xóa 1 đánh giá sao [COM-RATING-0090] | Major | Untested |
| 91 | `COM-RATING-0091` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / rating hỗn hợp [1,3,5] / recipe tồn tại (501) [COM-RATING-0091] | Major | Untested |
| 92 | `COM-RATING-0092` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / rating hỗn hợp [1,3,5] / recipe chưa có trong DB (999999) [COM-RATING-0092] | Major | Untested |
| 93 | `COM-RATING-0093` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / rating hỗn hợp [1,3,5] / route recipeId bằng 0 [COM-RATING-0093] | Major | Untested |
| 94 | `COM-RATING-0094` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / rating hỗn hợp [1,3,5] / route recipeId âm (-1) [COM-RATING-0094] | Major | Untested |
| 95 | `COM-RATING-0095` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / rating hỗn hợp [1,3,5] / sau khi xóa 1 đánh giá sao [COM-RATING-0095] | Major | Untested |
| 96 | `COM-RATING-0096` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / chỉ có nhận xét không chấm sao / recipe tồn tại (501) [COM-RATING-0096] | Major | Untested |
| 97 | `COM-RATING-0097` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / chỉ có nhận xét không chấm sao / recipe chưa có trong DB (999999) [COM-RATING-0097] | Major | Untested |
| 98 | `COM-RATING-0098` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / chỉ có nhận xét không chấm sao / route recipeId bằng 0 [COM-RATING-0098] | Major | Untested |
| 99 | `COM-RATING-0099` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / chỉ có nhận xét không chấm sao / route recipeId âm (-1) [COM-RATING-0099] | Major | Untested |
| 100 | `COM-RATING-0100` | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / chỉ có nhận xét không chấm sao / sau khi xóa 1 đánh giá sao [COM-RATING-0100] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. COM-RATING-0001 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / chưa có rating nào / recipe tồn tại (501) [COM-RATING-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0001 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / chưa có rating nào / recipe tồn tại (501) [COM-RATING-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Guest / chưa có rating nào / recipe tồn tại (501). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: route recipeId=501 có dữ liệu theo input. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chưa có rating nào': seed recipe không có feedback mang điểm sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe tồn tại (501)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: seed recipe không có feedback mang điểm sao. Fixture/precondition: route recipeId=501 có dữ liệu theo input. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Guest' trên 'recipe tồn tại (501)' (chưa có rating nào): trả HTTP 200 OK; RatingCount=0, AverageRating=null/0 theo DTO, FeedbackCount khớp thực tế. (HTTP 200; chỉ trả số liệu tổng hợp và recipeId, không lộ PII). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 2. COM-RATING-0002 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / chưa có rating nào / recipe chưa có trong DB (999999) [COM-RATING-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0002 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / chưa có rating nào / recipe chưa có trong DB (999999) [COM-RATING-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Guest / chưa có rating nào / recipe chưa có trong DB (999999). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: route recipeId=999999 không có feedback. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chưa có rating nào': seed recipe không có feedback mang điểm sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe chưa có trong DB (999999)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: seed recipe không có feedback mang điểm sao. Fixture/precondition: route recipeId=999999 không có feedback. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Guest' trên 'recipe chưa có trong DB (999999)' (chưa có rating nào): trả HTTP 200 OK; RatingCount=0, AverageRating=null/0 theo DTO, FeedbackCount khớp thực tế. (HTTP 200 với bộ đếm 0 an toàn, không văng 500). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 3. COM-RATING-0003 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / chưa có rating nào / route recipeId bằng 0 [COM-RATING-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0003 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / chưa có rating nào / route recipeId bằng 0 [COM-RATING-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Guest / chưa có rating nào / route recipeId bằng 0. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/recipe/0/rating-summary. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chưa có rating nào': seed recipe không có feedback mang điểm sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'route recipeId bằng 0'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: seed recipe không có feedback mang điểm sao. Fixture/precondition: gọi GET /api/feedbacks/recipe/0/rating-summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Guest' khi 'route recipeId bằng 0': trả HTTP 400 Bad Request do vi phạm Range validation (recipeId >= 1); không truy vấn/lộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 4. COM-RATING-0004 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / chưa có rating nào / route recipeId âm (-1) [COM-RATING-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0004 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / chưa có rating nào / route recipeId âm (-1) [COM-RATING-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Guest / chưa có rating nào / route recipeId âm (-1). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/recipe/-1/rating-summary. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chưa có rating nào': seed recipe không có feedback mang điểm sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'route recipeId âm (-1)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: seed recipe không có feedback mang điểm sao. Fixture/precondition: gọi GET /api/feedbacks/recipe/-1/rating-summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Guest' khi 'route recipeId âm (-1)': trả HTTP 400 Bad Request do vi phạm Range validation (recipeId >= 1); không truy vấn/lộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 5. COM-RATING-0005 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / chưa có rating nào / sau khi xóa 1 đánh giá sao [COM-RATING-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0005 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / chưa có rating nào / sau khi xóa 1 đánh giá sao [COM-RATING-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Guest / chưa có rating nào / sau khi xóa 1 đánh giá sao. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: xóa 1 bản ghi rating trước khi truy vấn summary. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chưa có rating nào': seed recipe không có feedback mang điểm sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'sau khi xóa 1 đánh giá sao'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: seed recipe không có feedback mang điểm sao. Fixture/precondition: xóa 1 bản ghi rating trước khi truy vấn summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Guest' trên 'sau khi xóa 1 đánh giá sao' (chưa có rating nào): trả HTTP 200 OK; RatingCount=0, AverageRating=null/0 theo DTO, FeedbackCount khớp thực tế. (AverageRating và RatingCount tính lại chính xác trên tập còn lại). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 6. COM-RATING-0006 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / rating đồng nhất [5,5,5] / recipe tồn tại (501) [COM-RATING-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0006 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / rating đồng nhất [5,5,5] / recipe tồn tại (501) [COM-RATING-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Guest / rating đồng nhất [5,5,5] / recipe tồn tại (501). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: route recipeId=501 có dữ liệu theo input. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating đồng nhất [5,5,5]': seed 3 đánh giá đều 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe tồn tại (501)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: seed 3 đánh giá đều 5 sao. Fixture/precondition: route recipeId=501 có dữ liệu theo input. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Guest' trên 'recipe tồn tại (501)' (rating đồng nhất [5,5,5]): trả HTTP 200 OK; AverageRating=5.0 và RatingCount=3. (HTTP 200; chỉ trả số liệu tổng hợp và recipeId, không lộ PII). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 7. COM-RATING-0007 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / rating đồng nhất [5,5,5] / recipe chưa có trong DB (999999) [COM-RATING-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0007 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / rating đồng nhất [5,5,5] / recipe chưa có trong DB (999999) [COM-RATING-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Guest / rating đồng nhất [5,5,5] / recipe chưa có trong DB (999999). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: route recipeId=999999 không có feedback. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating đồng nhất [5,5,5]': seed 3 đánh giá đều 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe chưa có trong DB (999999)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: seed 3 đánh giá đều 5 sao. Fixture/precondition: route recipeId=999999 không có feedback. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Guest' trên 'recipe chưa có trong DB (999999)' (rating đồng nhất [5,5,5]): trả HTTP 200 OK; AverageRating=5.0 và RatingCount=3. (HTTP 200 với bộ đếm 0 an toàn, không văng 500). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 8. COM-RATING-0008 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / rating đồng nhất [5,5,5] / route recipeId bằng 0 [COM-RATING-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0008 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / rating đồng nhất [5,5,5] / route recipeId bằng 0 [COM-RATING-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Guest / rating đồng nhất [5,5,5] / route recipeId bằng 0. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/recipe/0/rating-summary. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating đồng nhất [5,5,5]': seed 3 đánh giá đều 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'route recipeId bằng 0'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: seed 3 đánh giá đều 5 sao. Fixture/precondition: gọi GET /api/feedbacks/recipe/0/rating-summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Guest' khi 'route recipeId bằng 0': trả HTTP 400 Bad Request do vi phạm Range validation (recipeId >= 1); không truy vấn/lộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 9. COM-RATING-0009 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / rating đồng nhất [5,5,5] / route recipeId âm (-1) [COM-RATING-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0009 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / rating đồng nhất [5,5,5] / route recipeId âm (-1) [COM-RATING-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Guest / rating đồng nhất [5,5,5] / route recipeId âm (-1). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/recipe/-1/rating-summary. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating đồng nhất [5,5,5]': seed 3 đánh giá đều 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'route recipeId âm (-1)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: seed 3 đánh giá đều 5 sao. Fixture/precondition: gọi GET /api/feedbacks/recipe/-1/rating-summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Guest' khi 'route recipeId âm (-1)': trả HTTP 400 Bad Request do vi phạm Range validation (recipeId >= 1); không truy vấn/lộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 10. COM-RATING-0010 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / rating đồng nhất [5,5,5] / sau khi xóa 1 đánh giá sao [COM-RATING-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0010 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / rating đồng nhất [5,5,5] / sau khi xóa 1 đánh giá sao [COM-RATING-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Guest / rating đồng nhất [5,5,5] / sau khi xóa 1 đánh giá sao. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: xóa 1 bản ghi rating trước khi truy vấn summary. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating đồng nhất [5,5,5]': seed 3 đánh giá đều 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'sau khi xóa 1 đánh giá sao'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: seed 3 đánh giá đều 5 sao. Fixture/precondition: xóa 1 bản ghi rating trước khi truy vấn summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Guest' trên 'sau khi xóa 1 đánh giá sao' (rating đồng nhất [5,5,5]): trả HTTP 200 OK; AverageRating=5.0 và RatingCount=3. (AverageRating và RatingCount tính lại chính xác trên tập còn lại). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 11. COM-RATING-0011 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / rating hỗn hợp [1,3,5] / recipe tồn tại (501) [COM-RATING-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0011 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / rating hỗn hợp [1,3,5] / recipe tồn tại (501) [COM-RATING-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Guest / rating hỗn hợp [1,3,5] / recipe tồn tại (501). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: route recipeId=501 có dữ liệu theo input. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating hỗn hợp [1,3,5]': seed 3 đánh giá 1, 3, 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe tồn tại (501)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: seed 3 đánh giá 1, 3, 5 sao. Fixture/precondition: route recipeId=501 có dữ liệu theo input. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Guest' trên 'recipe tồn tại (501)' (rating hỗn hợp [1,3,5]): trả HTTP 200 OK; AverageRating=3.0 và RatingCount=3 không sai số làm tròn. (HTTP 200; chỉ trả số liệu tổng hợp và recipeId, không lộ PII). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 12. COM-RATING-0012 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / rating hỗn hợp [1,3,5] / recipe chưa có trong DB (999999) [COM-RATING-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0012 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / rating hỗn hợp [1,3,5] / recipe chưa có trong DB (999999) [COM-RATING-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Guest / rating hỗn hợp [1,3,5] / recipe chưa có trong DB (999999). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: route recipeId=999999 không có feedback. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating hỗn hợp [1,3,5]': seed 3 đánh giá 1, 3, 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe chưa có trong DB (999999)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: seed 3 đánh giá 1, 3, 5 sao. Fixture/precondition: route recipeId=999999 không có feedback. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Guest' trên 'recipe chưa có trong DB (999999)' (rating hỗn hợp [1,3,5]): trả HTTP 200 OK; AverageRating=3.0 và RatingCount=3 không sai số làm tròn. (HTTP 200 với bộ đếm 0 an toàn, không văng 500). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 13. COM-RATING-0013 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / rating hỗn hợp [1,3,5] / route recipeId bằng 0 [COM-RATING-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0013 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / rating hỗn hợp [1,3,5] / route recipeId bằng 0 [COM-RATING-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Guest / rating hỗn hợp [1,3,5] / route recipeId bằng 0. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/recipe/0/rating-summary. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating hỗn hợp [1,3,5]': seed 3 đánh giá 1, 3, 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'route recipeId bằng 0'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: seed 3 đánh giá 1, 3, 5 sao. Fixture/precondition: gọi GET /api/feedbacks/recipe/0/rating-summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Guest' khi 'route recipeId bằng 0': trả HTTP 400 Bad Request do vi phạm Range validation (recipeId >= 1); không truy vấn/lộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 14. COM-RATING-0014 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / rating hỗn hợp [1,3,5] / route recipeId âm (-1) [COM-RATING-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0014 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / rating hỗn hợp [1,3,5] / route recipeId âm (-1) [COM-RATING-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Guest / rating hỗn hợp [1,3,5] / route recipeId âm (-1). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/recipe/-1/rating-summary. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating hỗn hợp [1,3,5]': seed 3 đánh giá 1, 3, 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'route recipeId âm (-1)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: seed 3 đánh giá 1, 3, 5 sao. Fixture/precondition: gọi GET /api/feedbacks/recipe/-1/rating-summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Guest' khi 'route recipeId âm (-1)': trả HTTP 400 Bad Request do vi phạm Range validation (recipeId >= 1); không truy vấn/lộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 15. COM-RATING-0015 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / rating hỗn hợp [1,3,5] / sau khi xóa 1 đánh giá sao [COM-RATING-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0015 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / rating hỗn hợp [1,3,5] / sau khi xóa 1 đánh giá sao [COM-RATING-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Guest / rating hỗn hợp [1,3,5] / sau khi xóa 1 đánh giá sao. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: xóa 1 bản ghi rating trước khi truy vấn summary. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating hỗn hợp [1,3,5]': seed 3 đánh giá 1, 3, 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'sau khi xóa 1 đánh giá sao'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: seed 3 đánh giá 1, 3, 5 sao. Fixture/precondition: xóa 1 bản ghi rating trước khi truy vấn summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Guest' trên 'sau khi xóa 1 đánh giá sao' (rating hỗn hợp [1,3,5]): trả HTTP 200 OK; AverageRating=3.0 và RatingCount=3 không sai số làm tròn. (AverageRating và RatingCount tính lại chính xác trên tập còn lại). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 16. COM-RATING-0016 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / chỉ có nhận xét không chấm sao / recipe tồn tại (501) [COM-RATING-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0016 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / chỉ có nhận xét không chấm sao / recipe tồn tại (501) [COM-RATING-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Guest / chỉ có nhận xét không chấm sao / recipe tồn tại (501). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: route recipeId=501 có dữ liệu theo input. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chỉ có nhận xét không chấm sao': seed 3 feedback có rating=null. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe tồn tại (501)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: seed 3 feedback có rating=null. Fixture/precondition: route recipeId=501 có dữ liệu theo input. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Guest' trên 'recipe tồn tại (501)' (chỉ có nhận xét không chấm sao): trả HTTP 200 OK; FeedbackCount=3 nhưng RatingCount=0 (không chia cho 0). (HTTP 200; chỉ trả số liệu tổng hợp và recipeId, không lộ PII). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 17. COM-RATING-0017 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / chỉ có nhận xét không chấm sao / recipe chưa có trong DB (999999) [COM-RATING-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0017 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / chỉ có nhận xét không chấm sao / recipe chưa có trong DB (999999) [COM-RATING-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Guest / chỉ có nhận xét không chấm sao / recipe chưa có trong DB (999999). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: route recipeId=999999 không có feedback. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chỉ có nhận xét không chấm sao': seed 3 feedback có rating=null. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe chưa có trong DB (999999)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: seed 3 feedback có rating=null. Fixture/precondition: route recipeId=999999 không có feedback. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Guest' trên 'recipe chưa có trong DB (999999)' (chỉ có nhận xét không chấm sao): trả HTTP 200 OK; FeedbackCount=3 nhưng RatingCount=0 (không chia cho 0). (HTTP 200 với bộ đếm 0 an toàn, không văng 500). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 18. COM-RATING-0018 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / chỉ có nhận xét không chấm sao / route recipeId bằng 0 [COM-RATING-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0018 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / chỉ có nhận xét không chấm sao / route recipeId bằng 0 [COM-RATING-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Guest / chỉ có nhận xét không chấm sao / route recipeId bằng 0. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/recipe/0/rating-summary. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chỉ có nhận xét không chấm sao': seed 3 feedback có rating=null. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'route recipeId bằng 0'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: seed 3 feedback có rating=null. Fixture/precondition: gọi GET /api/feedbacks/recipe/0/rating-summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Guest' khi 'route recipeId bằng 0': trả HTTP 400 Bad Request do vi phạm Range validation (recipeId >= 1); không truy vấn/lộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 19. COM-RATING-0019 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / chỉ có nhận xét không chấm sao / route recipeId âm (-1) [COM-RATING-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0019 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / chỉ có nhận xét không chấm sao / route recipeId âm (-1) [COM-RATING-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Guest / chỉ có nhận xét không chấm sao / route recipeId âm (-1). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/recipe/-1/rating-summary. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chỉ có nhận xét không chấm sao': seed 3 feedback có rating=null. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'route recipeId âm (-1)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: seed 3 feedback có rating=null. Fixture/precondition: gọi GET /api/feedbacks/recipe/-1/rating-summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Guest' khi 'route recipeId âm (-1)': trả HTTP 400 Bad Request do vi phạm Range validation (recipeId >= 1); không truy vấn/lộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 20. COM-RATING-0020 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / chỉ có nhận xét không chấm sao / sau khi xóa 1 đánh giá sao [COM-RATING-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0020 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Guest / chỉ có nhận xét không chấm sao / sau khi xóa 1 đánh giá sao [COM-RATING-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Guest / chỉ có nhận xét không chấm sao / sau khi xóa 1 đánh giá sao. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: xóa 1 bản ghi rating trước khi truy vấn summary. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chỉ có nhận xét không chấm sao': seed 3 feedback có rating=null. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'sau khi xóa 1 đánh giá sao'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: seed 3 feedback có rating=null. Fixture/precondition: xóa 1 bản ghi rating trước khi truy vấn summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Guest' trên 'sau khi xóa 1 đánh giá sao' (chỉ có nhận xét không chấm sao): trả HTTP 200 OK; FeedbackCount=3 nhưng RatingCount=0 (không chia cho 0). (AverageRating và RatingCount tính lại chính xác trên tập còn lại). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 21. COM-RATING-0021 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / chưa có rating nào / recipe tồn tại (501) [COM-RATING-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0021 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / chưa có rating nào / recipe tồn tại (501) [COM-RATING-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Member còn hạn / chưa có rating nào / recipe tồn tại (501). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: route recipeId=501 có dữ liệu theo input. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chưa có rating nào': seed recipe không có feedback mang điểm sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe tồn tại (501)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: seed recipe không có feedback mang điểm sao. Fixture/precondition: route recipeId=501 có dữ liệu theo input. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Member còn hạn' trên 'recipe tồn tại (501)' (chưa có rating nào): trả HTTP 200 OK; RatingCount=0, AverageRating=null/0 theo DTO, FeedbackCount khớp thực tế. (HTTP 200; chỉ trả số liệu tổng hợp và recipeId, không lộ PII). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 22. COM-RATING-0022 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / chưa có rating nào / recipe chưa có trong DB (999999) [COM-RATING-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0022 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / chưa có rating nào / recipe chưa có trong DB (999999) [COM-RATING-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Member còn hạn / chưa có rating nào / recipe chưa có trong DB (999999). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: route recipeId=999999 không có feedback. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chưa có rating nào': seed recipe không có feedback mang điểm sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe chưa có trong DB (999999)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: seed recipe không có feedback mang điểm sao. Fixture/precondition: route recipeId=999999 không có feedback. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Member còn hạn' trên 'recipe chưa có trong DB (999999)' (chưa có rating nào): trả HTTP 200 OK; RatingCount=0, AverageRating=null/0 theo DTO, FeedbackCount khớp thực tế. (HTTP 200 với bộ đếm 0 an toàn, không văng 500). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 23. COM-RATING-0023 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / chưa có rating nào / route recipeId bằng 0 [COM-RATING-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0023 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / chưa có rating nào / route recipeId bằng 0 [COM-RATING-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Member còn hạn / chưa có rating nào / route recipeId bằng 0. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/recipe/0/rating-summary. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chưa có rating nào': seed recipe không có feedback mang điểm sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'route recipeId bằng 0'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: seed recipe không có feedback mang điểm sao. Fixture/precondition: gọi GET /api/feedbacks/recipe/0/rating-summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Member còn hạn' khi 'route recipeId bằng 0': trả HTTP 400 Bad Request do vi phạm Range validation (recipeId >= 1); không truy vấn/lộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 24. COM-RATING-0024 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / chưa có rating nào / route recipeId âm (-1) [COM-RATING-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0024 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / chưa có rating nào / route recipeId âm (-1) [COM-RATING-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Member còn hạn / chưa có rating nào / route recipeId âm (-1). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/recipe/-1/rating-summary. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chưa có rating nào': seed recipe không có feedback mang điểm sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'route recipeId âm (-1)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: seed recipe không có feedback mang điểm sao. Fixture/precondition: gọi GET /api/feedbacks/recipe/-1/rating-summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Member còn hạn' khi 'route recipeId âm (-1)': trả HTTP 400 Bad Request do vi phạm Range validation (recipeId >= 1); không truy vấn/lộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 25. COM-RATING-0025 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / chưa có rating nào / sau khi xóa 1 đánh giá sao [COM-RATING-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0025 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / chưa có rating nào / sau khi xóa 1 đánh giá sao [COM-RATING-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Member còn hạn / chưa có rating nào / sau khi xóa 1 đánh giá sao. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: xóa 1 bản ghi rating trước khi truy vấn summary. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chưa có rating nào': seed recipe không có feedback mang điểm sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'sau khi xóa 1 đánh giá sao'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: seed recipe không có feedback mang điểm sao. Fixture/precondition: xóa 1 bản ghi rating trước khi truy vấn summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Member còn hạn' trên 'sau khi xóa 1 đánh giá sao' (chưa có rating nào): trả HTTP 200 OK; RatingCount=0, AverageRating=null/0 theo DTO, FeedbackCount khớp thực tế. (AverageRating và RatingCount tính lại chính xác trên tập còn lại). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 26. COM-RATING-0026 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / rating đồng nhất [5,5,5] / recipe tồn tại (501) [COM-RATING-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0026 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / rating đồng nhất [5,5,5] / recipe tồn tại (501) [COM-RATING-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Member còn hạn / rating đồng nhất [5,5,5] / recipe tồn tại (501). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: route recipeId=501 có dữ liệu theo input. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating đồng nhất [5,5,5]': seed 3 đánh giá đều 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe tồn tại (501)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: seed 3 đánh giá đều 5 sao. Fixture/precondition: route recipeId=501 có dữ liệu theo input. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Member còn hạn' trên 'recipe tồn tại (501)' (rating đồng nhất [5,5,5]): trả HTTP 200 OK; AverageRating=5.0 và RatingCount=3. (HTTP 200; chỉ trả số liệu tổng hợp và recipeId, không lộ PII). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 27. COM-RATING-0027 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / rating đồng nhất [5,5,5] / recipe chưa có trong DB (999999) [COM-RATING-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0027 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / rating đồng nhất [5,5,5] / recipe chưa có trong DB (999999) [COM-RATING-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Member còn hạn / rating đồng nhất [5,5,5] / recipe chưa có trong DB (999999). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: route recipeId=999999 không có feedback. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating đồng nhất [5,5,5]': seed 3 đánh giá đều 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe chưa có trong DB (999999)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: seed 3 đánh giá đều 5 sao. Fixture/precondition: route recipeId=999999 không có feedback. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Member còn hạn' trên 'recipe chưa có trong DB (999999)' (rating đồng nhất [5,5,5]): trả HTTP 200 OK; AverageRating=5.0 và RatingCount=3. (HTTP 200 với bộ đếm 0 an toàn, không văng 500). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 28. COM-RATING-0028 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / rating đồng nhất [5,5,5] / route recipeId bằng 0 [COM-RATING-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0028 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / rating đồng nhất [5,5,5] / route recipeId bằng 0 [COM-RATING-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Member còn hạn / rating đồng nhất [5,5,5] / route recipeId bằng 0. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/recipe/0/rating-summary. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating đồng nhất [5,5,5]': seed 3 đánh giá đều 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'route recipeId bằng 0'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: seed 3 đánh giá đều 5 sao. Fixture/precondition: gọi GET /api/feedbacks/recipe/0/rating-summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Member còn hạn' khi 'route recipeId bằng 0': trả HTTP 400 Bad Request do vi phạm Range validation (recipeId >= 1); không truy vấn/lộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 29. COM-RATING-0029 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / rating đồng nhất [5,5,5] / route recipeId âm (-1) [COM-RATING-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0029 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / rating đồng nhất [5,5,5] / route recipeId âm (-1) [COM-RATING-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Member còn hạn / rating đồng nhất [5,5,5] / route recipeId âm (-1). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/recipe/-1/rating-summary. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating đồng nhất [5,5,5]': seed 3 đánh giá đều 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'route recipeId âm (-1)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: seed 3 đánh giá đều 5 sao. Fixture/precondition: gọi GET /api/feedbacks/recipe/-1/rating-summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Member còn hạn' khi 'route recipeId âm (-1)': trả HTTP 400 Bad Request do vi phạm Range validation (recipeId >= 1); không truy vấn/lộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 30. COM-RATING-0030 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / rating đồng nhất [5,5,5] / sau khi xóa 1 đánh giá sao [COM-RATING-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0030 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / rating đồng nhất [5,5,5] / sau khi xóa 1 đánh giá sao [COM-RATING-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Member còn hạn / rating đồng nhất [5,5,5] / sau khi xóa 1 đánh giá sao. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: xóa 1 bản ghi rating trước khi truy vấn summary. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating đồng nhất [5,5,5]': seed 3 đánh giá đều 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'sau khi xóa 1 đánh giá sao'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: seed 3 đánh giá đều 5 sao. Fixture/precondition: xóa 1 bản ghi rating trước khi truy vấn summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Member còn hạn' trên 'sau khi xóa 1 đánh giá sao' (rating đồng nhất [5,5,5]): trả HTTP 200 OK; AverageRating=5.0 và RatingCount=3. (AverageRating và RatingCount tính lại chính xác trên tập còn lại). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 31. COM-RATING-0031 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / rating hỗn hợp [1,3,5] / recipe tồn tại (501) [COM-RATING-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0031 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / rating hỗn hợp [1,3,5] / recipe tồn tại (501) [COM-RATING-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Member còn hạn / rating hỗn hợp [1,3,5] / recipe tồn tại (501). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: route recipeId=501 có dữ liệu theo input. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating hỗn hợp [1,3,5]': seed 3 đánh giá 1, 3, 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe tồn tại (501)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: seed 3 đánh giá 1, 3, 5 sao. Fixture/precondition: route recipeId=501 có dữ liệu theo input. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Member còn hạn' trên 'recipe tồn tại (501)' (rating hỗn hợp [1,3,5]): trả HTTP 200 OK; AverageRating=3.0 và RatingCount=3 không sai số làm tròn. (HTTP 200; chỉ trả số liệu tổng hợp và recipeId, không lộ PII). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 32. COM-RATING-0032 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / rating hỗn hợp [1,3,5] / recipe chưa có trong DB (999999) [COM-RATING-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0032 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / rating hỗn hợp [1,3,5] / recipe chưa có trong DB (999999) [COM-RATING-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Member còn hạn / rating hỗn hợp [1,3,5] / recipe chưa có trong DB (999999). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: route recipeId=999999 không có feedback. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating hỗn hợp [1,3,5]': seed 3 đánh giá 1, 3, 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe chưa có trong DB (999999)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: seed 3 đánh giá 1, 3, 5 sao. Fixture/precondition: route recipeId=999999 không có feedback. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Member còn hạn' trên 'recipe chưa có trong DB (999999)' (rating hỗn hợp [1,3,5]): trả HTTP 200 OK; AverageRating=3.0 và RatingCount=3 không sai số làm tròn. (HTTP 200 với bộ đếm 0 an toàn, không văng 500). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 33. COM-RATING-0033 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / rating hỗn hợp [1,3,5] / route recipeId bằng 0 [COM-RATING-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0033 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / rating hỗn hợp [1,3,5] / route recipeId bằng 0 [COM-RATING-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Member còn hạn / rating hỗn hợp [1,3,5] / route recipeId bằng 0. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/recipe/0/rating-summary. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating hỗn hợp [1,3,5]': seed 3 đánh giá 1, 3, 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'route recipeId bằng 0'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: seed 3 đánh giá 1, 3, 5 sao. Fixture/precondition: gọi GET /api/feedbacks/recipe/0/rating-summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Member còn hạn' khi 'route recipeId bằng 0': trả HTTP 400 Bad Request do vi phạm Range validation (recipeId >= 1); không truy vấn/lộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 34. COM-RATING-0034 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / rating hỗn hợp [1,3,5] / route recipeId âm (-1) [COM-RATING-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0034 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / rating hỗn hợp [1,3,5] / route recipeId âm (-1) [COM-RATING-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Member còn hạn / rating hỗn hợp [1,3,5] / route recipeId âm (-1). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/recipe/-1/rating-summary. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating hỗn hợp [1,3,5]': seed 3 đánh giá 1, 3, 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'route recipeId âm (-1)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: seed 3 đánh giá 1, 3, 5 sao. Fixture/precondition: gọi GET /api/feedbacks/recipe/-1/rating-summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Member còn hạn' khi 'route recipeId âm (-1)': trả HTTP 400 Bad Request do vi phạm Range validation (recipeId >= 1); không truy vấn/lộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 35. COM-RATING-0035 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / rating hỗn hợp [1,3,5] / sau khi xóa 1 đánh giá sao [COM-RATING-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0035 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / rating hỗn hợp [1,3,5] / sau khi xóa 1 đánh giá sao [COM-RATING-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Member còn hạn / rating hỗn hợp [1,3,5] / sau khi xóa 1 đánh giá sao. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: xóa 1 bản ghi rating trước khi truy vấn summary. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating hỗn hợp [1,3,5]': seed 3 đánh giá 1, 3, 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'sau khi xóa 1 đánh giá sao'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: seed 3 đánh giá 1, 3, 5 sao. Fixture/precondition: xóa 1 bản ghi rating trước khi truy vấn summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Member còn hạn' trên 'sau khi xóa 1 đánh giá sao' (rating hỗn hợp [1,3,5]): trả HTTP 200 OK; AverageRating=3.0 và RatingCount=3 không sai số làm tròn. (AverageRating và RatingCount tính lại chính xác trên tập còn lại). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 36. COM-RATING-0036 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / chỉ có nhận xét không chấm sao / recipe tồn tại (501) [COM-RATING-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0036 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / chỉ có nhận xét không chấm sao / recipe tồn tại (501) [COM-RATING-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Member còn hạn / chỉ có nhận xét không chấm sao / recipe tồn tại (501). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: route recipeId=501 có dữ liệu theo input. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chỉ có nhận xét không chấm sao': seed 3 feedback có rating=null. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe tồn tại (501)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: seed 3 feedback có rating=null. Fixture/precondition: route recipeId=501 có dữ liệu theo input. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Member còn hạn' trên 'recipe tồn tại (501)' (chỉ có nhận xét không chấm sao): trả HTTP 200 OK; FeedbackCount=3 nhưng RatingCount=0 (không chia cho 0). (HTTP 200; chỉ trả số liệu tổng hợp và recipeId, không lộ PII). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 37. COM-RATING-0037 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / chỉ có nhận xét không chấm sao / recipe chưa có trong DB (999999) [COM-RATING-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0037 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / chỉ có nhận xét không chấm sao / recipe chưa có trong DB (999999) [COM-RATING-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Member còn hạn / chỉ có nhận xét không chấm sao / recipe chưa có trong DB (999999). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: route recipeId=999999 không có feedback. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chỉ có nhận xét không chấm sao': seed 3 feedback có rating=null. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe chưa có trong DB (999999)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: seed 3 feedback có rating=null. Fixture/precondition: route recipeId=999999 không có feedback. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Member còn hạn' trên 'recipe chưa có trong DB (999999)' (chỉ có nhận xét không chấm sao): trả HTTP 200 OK; FeedbackCount=3 nhưng RatingCount=0 (không chia cho 0). (HTTP 200 với bộ đếm 0 an toàn, không văng 500). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 38. COM-RATING-0038 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / chỉ có nhận xét không chấm sao / route recipeId bằng 0 [COM-RATING-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0038 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / chỉ có nhận xét không chấm sao / route recipeId bằng 0 [COM-RATING-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Member còn hạn / chỉ có nhận xét không chấm sao / route recipeId bằng 0. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/recipe/0/rating-summary. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chỉ có nhận xét không chấm sao': seed 3 feedback có rating=null. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'route recipeId bằng 0'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: seed 3 feedback có rating=null. Fixture/precondition: gọi GET /api/feedbacks/recipe/0/rating-summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Member còn hạn' khi 'route recipeId bằng 0': trả HTTP 400 Bad Request do vi phạm Range validation (recipeId >= 1); không truy vấn/lộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 39. COM-RATING-0039 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / chỉ có nhận xét không chấm sao / route recipeId âm (-1) [COM-RATING-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0039 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / chỉ có nhận xét không chấm sao / route recipeId âm (-1) [COM-RATING-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Member còn hạn / chỉ có nhận xét không chấm sao / route recipeId âm (-1). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/recipe/-1/rating-summary. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chỉ có nhận xét không chấm sao': seed 3 feedback có rating=null. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'route recipeId âm (-1)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: seed 3 feedback có rating=null. Fixture/precondition: gọi GET /api/feedbacks/recipe/-1/rating-summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Member còn hạn' khi 'route recipeId âm (-1)': trả HTTP 400 Bad Request do vi phạm Range validation (recipeId >= 1); không truy vấn/lộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 40. COM-RATING-0040 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / chỉ có nhận xét không chấm sao / sau khi xóa 1 đánh giá sao [COM-RATING-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0040 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member còn hạn / chỉ có nhận xét không chấm sao / sau khi xóa 1 đánh giá sao [COM-RATING-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Member còn hạn / chỉ có nhận xét không chấm sao / sau khi xóa 1 đánh giá sao. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: xóa 1 bản ghi rating trước khi truy vấn summary. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chỉ có nhận xét không chấm sao': seed 3 feedback có rating=null. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'sau khi xóa 1 đánh giá sao'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: seed 3 feedback có rating=null. Fixture/precondition: xóa 1 bản ghi rating trước khi truy vấn summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Member còn hạn' trên 'sau khi xóa 1 đánh giá sao' (chỉ có nhận xét không chấm sao): trả HTTP 200 OK; FeedbackCount=3 nhưng RatingCount=0 (không chia cho 0). (AverageRating và RatingCount tính lại chính xác trên tập còn lại). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 41. COM-RATING-0041 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / chưa có rating nào / recipe tồn tại (501) [COM-RATING-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0041 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / chưa có rating nào / recipe tồn tại (501) [COM-RATING-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Member hết hạn / chưa có rating nào / recipe tồn tại (501). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: route recipeId=501 có dữ liệu theo input. 2) Thiết lập xác thực cho 'Member hết hạn' (Bearer QA_MEMBER_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chưa có rating nào': seed recipe không có feedback mang điểm sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe tồn tại (501)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn; auth: Bearer QA_MEMBER_EXPIRED. Request: seed recipe không có feedback mang điểm sao. Fixture/precondition: route recipeId=501 có dữ liệu theo input. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Member hết hạn' trên 'recipe tồn tại (501)' (chưa có rating nào): trả HTTP 200 OK; RatingCount=0, AverageRating=null/0 theo DTO, FeedbackCount khớp thực tế. (HTTP 200; chỉ trả số liệu tổng hợp và recipeId, không lộ PII). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 42. COM-RATING-0042 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / chưa có rating nào / recipe chưa có trong DB (999999) [COM-RATING-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0042 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / chưa có rating nào / recipe chưa có trong DB (999999) [COM-RATING-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Member hết hạn / chưa có rating nào / recipe chưa có trong DB (999999). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: route recipeId=999999 không có feedback. 2) Thiết lập xác thực cho 'Member hết hạn' (Bearer QA_MEMBER_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chưa có rating nào': seed recipe không có feedback mang điểm sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe chưa có trong DB (999999)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn; auth: Bearer QA_MEMBER_EXPIRED. Request: seed recipe không có feedback mang điểm sao. Fixture/precondition: route recipeId=999999 không có feedback. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Member hết hạn' trên 'recipe chưa có trong DB (999999)' (chưa có rating nào): trả HTTP 200 OK; RatingCount=0, AverageRating=null/0 theo DTO, FeedbackCount khớp thực tế. (HTTP 200 với bộ đếm 0 an toàn, không văng 500). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 43. COM-RATING-0043 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / chưa có rating nào / route recipeId bằng 0 [COM-RATING-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0043 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / chưa có rating nào / route recipeId bằng 0 [COM-RATING-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Member hết hạn / chưa có rating nào / route recipeId bằng 0. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/recipe/0/rating-summary. 2) Thiết lập xác thực cho 'Member hết hạn' (Bearer QA_MEMBER_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chưa có rating nào': seed recipe không có feedback mang điểm sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'route recipeId bằng 0'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn; auth: Bearer QA_MEMBER_EXPIRED. Request: seed recipe không có feedback mang điểm sao. Fixture/precondition: gọi GET /api/feedbacks/recipe/0/rating-summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Member hết hạn' khi 'route recipeId bằng 0': trả HTTP 400 Bad Request do vi phạm Range validation (recipeId >= 1); không truy vấn/lộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 44. COM-RATING-0044 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / chưa có rating nào / route recipeId âm (-1) [COM-RATING-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0044 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / chưa có rating nào / route recipeId âm (-1) [COM-RATING-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Member hết hạn / chưa có rating nào / route recipeId âm (-1). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/recipe/-1/rating-summary. 2) Thiết lập xác thực cho 'Member hết hạn' (Bearer QA_MEMBER_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chưa có rating nào': seed recipe không có feedback mang điểm sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'route recipeId âm (-1)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn; auth: Bearer QA_MEMBER_EXPIRED. Request: seed recipe không có feedback mang điểm sao. Fixture/precondition: gọi GET /api/feedbacks/recipe/-1/rating-summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Member hết hạn' khi 'route recipeId âm (-1)': trả HTTP 400 Bad Request do vi phạm Range validation (recipeId >= 1); không truy vấn/lộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 45. COM-RATING-0045 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / chưa có rating nào / sau khi xóa 1 đánh giá sao [COM-RATING-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0045 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / chưa có rating nào / sau khi xóa 1 đánh giá sao [COM-RATING-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Member hết hạn / chưa có rating nào / sau khi xóa 1 đánh giá sao. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: xóa 1 bản ghi rating trước khi truy vấn summary. 2) Thiết lập xác thực cho 'Member hết hạn' (Bearer QA_MEMBER_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chưa có rating nào': seed recipe không có feedback mang điểm sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'sau khi xóa 1 đánh giá sao'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn; auth: Bearer QA_MEMBER_EXPIRED. Request: seed recipe không có feedback mang điểm sao. Fixture/precondition: xóa 1 bản ghi rating trước khi truy vấn summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Member hết hạn' trên 'sau khi xóa 1 đánh giá sao' (chưa có rating nào): trả HTTP 200 OK; RatingCount=0, AverageRating=null/0 theo DTO, FeedbackCount khớp thực tế. (AverageRating và RatingCount tính lại chính xác trên tập còn lại). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 46. COM-RATING-0046 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / rating đồng nhất [5,5,5] / recipe tồn tại (501) [COM-RATING-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0046 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / rating đồng nhất [5,5,5] / recipe tồn tại (501) [COM-RATING-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Member hết hạn / rating đồng nhất [5,5,5] / recipe tồn tại (501). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: route recipeId=501 có dữ liệu theo input. 2) Thiết lập xác thực cho 'Member hết hạn' (Bearer QA_MEMBER_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating đồng nhất [5,5,5]': seed 3 đánh giá đều 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe tồn tại (501)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn; auth: Bearer QA_MEMBER_EXPIRED. Request: seed 3 đánh giá đều 5 sao. Fixture/precondition: route recipeId=501 có dữ liệu theo input. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Member hết hạn' trên 'recipe tồn tại (501)' (rating đồng nhất [5,5,5]): trả HTTP 200 OK; AverageRating=5.0 và RatingCount=3. (HTTP 200; chỉ trả số liệu tổng hợp và recipeId, không lộ PII). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 47. COM-RATING-0047 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / rating đồng nhất [5,5,5] / recipe chưa có trong DB (999999) [COM-RATING-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0047 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / rating đồng nhất [5,5,5] / recipe chưa có trong DB (999999) [COM-RATING-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Member hết hạn / rating đồng nhất [5,5,5] / recipe chưa có trong DB (999999). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: route recipeId=999999 không có feedback. 2) Thiết lập xác thực cho 'Member hết hạn' (Bearer QA_MEMBER_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating đồng nhất [5,5,5]': seed 3 đánh giá đều 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe chưa có trong DB (999999)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn; auth: Bearer QA_MEMBER_EXPIRED. Request: seed 3 đánh giá đều 5 sao. Fixture/precondition: route recipeId=999999 không có feedback. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Member hết hạn' trên 'recipe chưa có trong DB (999999)' (rating đồng nhất [5,5,5]): trả HTTP 200 OK; AverageRating=5.0 và RatingCount=3. (HTTP 200 với bộ đếm 0 an toàn, không văng 500). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 48. COM-RATING-0048 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / rating đồng nhất [5,5,5] / route recipeId bằng 0 [COM-RATING-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0048 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / rating đồng nhất [5,5,5] / route recipeId bằng 0 [COM-RATING-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Member hết hạn / rating đồng nhất [5,5,5] / route recipeId bằng 0. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/recipe/0/rating-summary. 2) Thiết lập xác thực cho 'Member hết hạn' (Bearer QA_MEMBER_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating đồng nhất [5,5,5]': seed 3 đánh giá đều 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'route recipeId bằng 0'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn; auth: Bearer QA_MEMBER_EXPIRED. Request: seed 3 đánh giá đều 5 sao. Fixture/precondition: gọi GET /api/feedbacks/recipe/0/rating-summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Member hết hạn' khi 'route recipeId bằng 0': trả HTTP 400 Bad Request do vi phạm Range validation (recipeId >= 1); không truy vấn/lộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 49. COM-RATING-0049 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / rating đồng nhất [5,5,5] / route recipeId âm (-1) [COM-RATING-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0049 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / rating đồng nhất [5,5,5] / route recipeId âm (-1) [COM-RATING-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Member hết hạn / rating đồng nhất [5,5,5] / route recipeId âm (-1). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/recipe/-1/rating-summary. 2) Thiết lập xác thực cho 'Member hết hạn' (Bearer QA_MEMBER_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating đồng nhất [5,5,5]': seed 3 đánh giá đều 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'route recipeId âm (-1)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn; auth: Bearer QA_MEMBER_EXPIRED. Request: seed 3 đánh giá đều 5 sao. Fixture/precondition: gọi GET /api/feedbacks/recipe/-1/rating-summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Member hết hạn' khi 'route recipeId âm (-1)': trả HTTP 400 Bad Request do vi phạm Range validation (recipeId >= 1); không truy vấn/lộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 50. COM-RATING-0050 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / rating đồng nhất [5,5,5] / sau khi xóa 1 đánh giá sao [COM-RATING-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0050 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / rating đồng nhất [5,5,5] / sau khi xóa 1 đánh giá sao [COM-RATING-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Member hết hạn / rating đồng nhất [5,5,5] / sau khi xóa 1 đánh giá sao. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: xóa 1 bản ghi rating trước khi truy vấn summary. 2) Thiết lập xác thực cho 'Member hết hạn' (Bearer QA_MEMBER_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating đồng nhất [5,5,5]': seed 3 đánh giá đều 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'sau khi xóa 1 đánh giá sao'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn; auth: Bearer QA_MEMBER_EXPIRED. Request: seed 3 đánh giá đều 5 sao. Fixture/precondition: xóa 1 bản ghi rating trước khi truy vấn summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Member hết hạn' trên 'sau khi xóa 1 đánh giá sao' (rating đồng nhất [5,5,5]): trả HTTP 200 OK; AverageRating=5.0 và RatingCount=3. (AverageRating và RatingCount tính lại chính xác trên tập còn lại). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 51. COM-RATING-0051 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / rating hỗn hợp [1,3,5] / recipe tồn tại (501) [COM-RATING-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0051 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / rating hỗn hợp [1,3,5] / recipe tồn tại (501) [COM-RATING-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Member hết hạn / rating hỗn hợp [1,3,5] / recipe tồn tại (501). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: route recipeId=501 có dữ liệu theo input. 2) Thiết lập xác thực cho 'Member hết hạn' (Bearer QA_MEMBER_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating hỗn hợp [1,3,5]': seed 3 đánh giá 1, 3, 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe tồn tại (501)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn; auth: Bearer QA_MEMBER_EXPIRED. Request: seed 3 đánh giá 1, 3, 5 sao. Fixture/precondition: route recipeId=501 có dữ liệu theo input. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Member hết hạn' trên 'recipe tồn tại (501)' (rating hỗn hợp [1,3,5]): trả HTTP 200 OK; AverageRating=3.0 và RatingCount=3 không sai số làm tròn. (HTTP 200; chỉ trả số liệu tổng hợp và recipeId, không lộ PII). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 52. COM-RATING-0052 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / rating hỗn hợp [1,3,5] / recipe chưa có trong DB (999999) [COM-RATING-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0052 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / rating hỗn hợp [1,3,5] / recipe chưa có trong DB (999999) [COM-RATING-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Member hết hạn / rating hỗn hợp [1,3,5] / recipe chưa có trong DB (999999). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: route recipeId=999999 không có feedback. 2) Thiết lập xác thực cho 'Member hết hạn' (Bearer QA_MEMBER_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating hỗn hợp [1,3,5]': seed 3 đánh giá 1, 3, 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe chưa có trong DB (999999)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn; auth: Bearer QA_MEMBER_EXPIRED. Request: seed 3 đánh giá 1, 3, 5 sao. Fixture/precondition: route recipeId=999999 không có feedback. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Member hết hạn' trên 'recipe chưa có trong DB (999999)' (rating hỗn hợp [1,3,5]): trả HTTP 200 OK; AverageRating=3.0 và RatingCount=3 không sai số làm tròn. (HTTP 200 với bộ đếm 0 an toàn, không văng 500). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 53. COM-RATING-0053 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / rating hỗn hợp [1,3,5] / route recipeId bằng 0 [COM-RATING-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0053 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / rating hỗn hợp [1,3,5] / route recipeId bằng 0 [COM-RATING-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Member hết hạn / rating hỗn hợp [1,3,5] / route recipeId bằng 0. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/recipe/0/rating-summary. 2) Thiết lập xác thực cho 'Member hết hạn' (Bearer QA_MEMBER_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating hỗn hợp [1,3,5]': seed 3 đánh giá 1, 3, 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'route recipeId bằng 0'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn; auth: Bearer QA_MEMBER_EXPIRED. Request: seed 3 đánh giá 1, 3, 5 sao. Fixture/precondition: gọi GET /api/feedbacks/recipe/0/rating-summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Member hết hạn' khi 'route recipeId bằng 0': trả HTTP 400 Bad Request do vi phạm Range validation (recipeId >= 1); không truy vấn/lộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 54. COM-RATING-0054 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / rating hỗn hợp [1,3,5] / route recipeId âm (-1) [COM-RATING-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0054 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / rating hỗn hợp [1,3,5] / route recipeId âm (-1) [COM-RATING-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Member hết hạn / rating hỗn hợp [1,3,5] / route recipeId âm (-1). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/recipe/-1/rating-summary. 2) Thiết lập xác thực cho 'Member hết hạn' (Bearer QA_MEMBER_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating hỗn hợp [1,3,5]': seed 3 đánh giá 1, 3, 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'route recipeId âm (-1)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn; auth: Bearer QA_MEMBER_EXPIRED. Request: seed 3 đánh giá 1, 3, 5 sao. Fixture/precondition: gọi GET /api/feedbacks/recipe/-1/rating-summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Member hết hạn' khi 'route recipeId âm (-1)': trả HTTP 400 Bad Request do vi phạm Range validation (recipeId >= 1); không truy vấn/lộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 55. COM-RATING-0055 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / rating hỗn hợp [1,3,5] / sau khi xóa 1 đánh giá sao [COM-RATING-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0055 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / rating hỗn hợp [1,3,5] / sau khi xóa 1 đánh giá sao [COM-RATING-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Member hết hạn / rating hỗn hợp [1,3,5] / sau khi xóa 1 đánh giá sao. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: xóa 1 bản ghi rating trước khi truy vấn summary. 2) Thiết lập xác thực cho 'Member hết hạn' (Bearer QA_MEMBER_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating hỗn hợp [1,3,5]': seed 3 đánh giá 1, 3, 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'sau khi xóa 1 đánh giá sao'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn; auth: Bearer QA_MEMBER_EXPIRED. Request: seed 3 đánh giá 1, 3, 5 sao. Fixture/precondition: xóa 1 bản ghi rating trước khi truy vấn summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Member hết hạn' trên 'sau khi xóa 1 đánh giá sao' (rating hỗn hợp [1,3,5]): trả HTTP 200 OK; AverageRating=3.0 và RatingCount=3 không sai số làm tròn. (AverageRating và RatingCount tính lại chính xác trên tập còn lại). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 56. COM-RATING-0056 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / chỉ có nhận xét không chấm sao / recipe tồn tại (501) [COM-RATING-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0056 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / chỉ có nhận xét không chấm sao / recipe tồn tại (501) [COM-RATING-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Member hết hạn / chỉ có nhận xét không chấm sao / recipe tồn tại (501). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: route recipeId=501 có dữ liệu theo input. 2) Thiết lập xác thực cho 'Member hết hạn' (Bearer QA_MEMBER_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chỉ có nhận xét không chấm sao': seed 3 feedback có rating=null. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe tồn tại (501)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn; auth: Bearer QA_MEMBER_EXPIRED. Request: seed 3 feedback có rating=null. Fixture/precondition: route recipeId=501 có dữ liệu theo input. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Member hết hạn' trên 'recipe tồn tại (501)' (chỉ có nhận xét không chấm sao): trả HTTP 200 OK; FeedbackCount=3 nhưng RatingCount=0 (không chia cho 0). (HTTP 200; chỉ trả số liệu tổng hợp và recipeId, không lộ PII). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 57. COM-RATING-0057 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / chỉ có nhận xét không chấm sao / recipe chưa có trong DB (999999) [COM-RATING-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0057 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / chỉ có nhận xét không chấm sao / recipe chưa có trong DB (999999) [COM-RATING-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Member hết hạn / chỉ có nhận xét không chấm sao / recipe chưa có trong DB (999999). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: route recipeId=999999 không có feedback. 2) Thiết lập xác thực cho 'Member hết hạn' (Bearer QA_MEMBER_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chỉ có nhận xét không chấm sao': seed 3 feedback có rating=null. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe chưa có trong DB (999999)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn; auth: Bearer QA_MEMBER_EXPIRED. Request: seed 3 feedback có rating=null. Fixture/precondition: route recipeId=999999 không có feedback. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Member hết hạn' trên 'recipe chưa có trong DB (999999)' (chỉ có nhận xét không chấm sao): trả HTTP 200 OK; FeedbackCount=3 nhưng RatingCount=0 (không chia cho 0). (HTTP 200 với bộ đếm 0 an toàn, không văng 500). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 58. COM-RATING-0058 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / chỉ có nhận xét không chấm sao / route recipeId bằng 0 [COM-RATING-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0058 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / chỉ có nhận xét không chấm sao / route recipeId bằng 0 [COM-RATING-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Member hết hạn / chỉ có nhận xét không chấm sao / route recipeId bằng 0. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/recipe/0/rating-summary. 2) Thiết lập xác thực cho 'Member hết hạn' (Bearer QA_MEMBER_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chỉ có nhận xét không chấm sao': seed 3 feedback có rating=null. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'route recipeId bằng 0'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn; auth: Bearer QA_MEMBER_EXPIRED. Request: seed 3 feedback có rating=null. Fixture/precondition: gọi GET /api/feedbacks/recipe/0/rating-summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Member hết hạn' khi 'route recipeId bằng 0': trả HTTP 400 Bad Request do vi phạm Range validation (recipeId >= 1); không truy vấn/lộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 59. COM-RATING-0059 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / chỉ có nhận xét không chấm sao / route recipeId âm (-1) [COM-RATING-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0059 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / chỉ có nhận xét không chấm sao / route recipeId âm (-1) [COM-RATING-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Member hết hạn / chỉ có nhận xét không chấm sao / route recipeId âm (-1). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/recipe/-1/rating-summary. 2) Thiết lập xác thực cho 'Member hết hạn' (Bearer QA_MEMBER_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chỉ có nhận xét không chấm sao': seed 3 feedback có rating=null. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'route recipeId âm (-1)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn; auth: Bearer QA_MEMBER_EXPIRED. Request: seed 3 feedback có rating=null. Fixture/precondition: gọi GET /api/feedbacks/recipe/-1/rating-summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Member hết hạn' khi 'route recipeId âm (-1)': trả HTTP 400 Bad Request do vi phạm Range validation (recipeId >= 1); không truy vấn/lộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 60. COM-RATING-0060 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / chỉ có nhận xét không chấm sao / sau khi xóa 1 đánh giá sao [COM-RATING-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0060 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Member hết hạn / chỉ có nhận xét không chấm sao / sau khi xóa 1 đánh giá sao [COM-RATING-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Member hết hạn / chỉ có nhận xét không chấm sao / sau khi xóa 1 đánh giá sao. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: xóa 1 bản ghi rating trước khi truy vấn summary. 2) Thiết lập xác thực cho 'Member hết hạn' (Bearer QA_MEMBER_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chỉ có nhận xét không chấm sao': seed 3 feedback có rating=null. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'sau khi xóa 1 đánh giá sao'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn; auth: Bearer QA_MEMBER_EXPIRED. Request: seed 3 feedback có rating=null. Fixture/precondition: xóa 1 bản ghi rating trước khi truy vấn summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Member hết hạn' trên 'sau khi xóa 1 đánh giá sao' (chỉ có nhận xét không chấm sao): trả HTTP 200 OK; FeedbackCount=3 nhưng RatingCount=0 (không chia cho 0). (AverageRating và RatingCount tính lại chính xác trên tập còn lại). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 61. COM-RATING-0061 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / chưa có rating nào / recipe tồn tại (501) [COM-RATING-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0061 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / chưa có rating nào / recipe tồn tại (501) [COM-RATING-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Admin / chưa có rating nào / recipe tồn tại (501). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: route recipeId=501 có dữ liệu theo input. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chưa có rating nào': seed recipe không có feedback mang điểm sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe tồn tại (501)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: seed recipe không có feedback mang điểm sao. Fixture/precondition: route recipeId=501 có dữ liệu theo input. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Admin' trên 'recipe tồn tại (501)' (chưa có rating nào): trả HTTP 200 OK; RatingCount=0, AverageRating=null/0 theo DTO, FeedbackCount khớp thực tế. (HTTP 200; chỉ trả số liệu tổng hợp và recipeId, không lộ PII). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 62. COM-RATING-0062 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / chưa có rating nào / recipe chưa có trong DB (999999) [COM-RATING-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0062 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / chưa có rating nào / recipe chưa có trong DB (999999) [COM-RATING-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Admin / chưa có rating nào / recipe chưa có trong DB (999999). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: route recipeId=999999 không có feedback. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chưa có rating nào': seed recipe không có feedback mang điểm sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe chưa có trong DB (999999)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: seed recipe không có feedback mang điểm sao. Fixture/precondition: route recipeId=999999 không có feedback. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Admin' trên 'recipe chưa có trong DB (999999)' (chưa có rating nào): trả HTTP 200 OK; RatingCount=0, AverageRating=null/0 theo DTO, FeedbackCount khớp thực tế. (HTTP 200 với bộ đếm 0 an toàn, không văng 500). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 63. COM-RATING-0063 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / chưa có rating nào / route recipeId bằng 0 [COM-RATING-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0063 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / chưa có rating nào / route recipeId bằng 0 [COM-RATING-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Admin / chưa có rating nào / route recipeId bằng 0. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/recipe/0/rating-summary. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chưa có rating nào': seed recipe không có feedback mang điểm sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'route recipeId bằng 0'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: seed recipe không có feedback mang điểm sao. Fixture/precondition: gọi GET /api/feedbacks/recipe/0/rating-summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Admin' khi 'route recipeId bằng 0': trả HTTP 400 Bad Request do vi phạm Range validation (recipeId >= 1); không truy vấn/lộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 64. COM-RATING-0064 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / chưa có rating nào / route recipeId âm (-1) [COM-RATING-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0064 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / chưa có rating nào / route recipeId âm (-1) [COM-RATING-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Admin / chưa có rating nào / route recipeId âm (-1). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/recipe/-1/rating-summary. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chưa có rating nào': seed recipe không có feedback mang điểm sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'route recipeId âm (-1)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: seed recipe không có feedback mang điểm sao. Fixture/precondition: gọi GET /api/feedbacks/recipe/-1/rating-summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Admin' khi 'route recipeId âm (-1)': trả HTTP 400 Bad Request do vi phạm Range validation (recipeId >= 1); không truy vấn/lộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 65. COM-RATING-0065 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / chưa có rating nào / sau khi xóa 1 đánh giá sao [COM-RATING-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0065 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / chưa có rating nào / sau khi xóa 1 đánh giá sao [COM-RATING-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Admin / chưa có rating nào / sau khi xóa 1 đánh giá sao. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: xóa 1 bản ghi rating trước khi truy vấn summary. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chưa có rating nào': seed recipe không có feedback mang điểm sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'sau khi xóa 1 đánh giá sao'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: seed recipe không có feedback mang điểm sao. Fixture/precondition: xóa 1 bản ghi rating trước khi truy vấn summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Admin' trên 'sau khi xóa 1 đánh giá sao' (chưa có rating nào): trả HTTP 200 OK; RatingCount=0, AverageRating=null/0 theo DTO, FeedbackCount khớp thực tế. (AverageRating và RatingCount tính lại chính xác trên tập còn lại). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 66. COM-RATING-0066 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / rating đồng nhất [5,5,5] / recipe tồn tại (501) [COM-RATING-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0066 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / rating đồng nhất [5,5,5] / recipe tồn tại (501) [COM-RATING-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Admin / rating đồng nhất [5,5,5] / recipe tồn tại (501). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: route recipeId=501 có dữ liệu theo input. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating đồng nhất [5,5,5]': seed 3 đánh giá đều 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe tồn tại (501)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: seed 3 đánh giá đều 5 sao. Fixture/precondition: route recipeId=501 có dữ liệu theo input. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Admin' trên 'recipe tồn tại (501)' (rating đồng nhất [5,5,5]): trả HTTP 200 OK; AverageRating=5.0 và RatingCount=3. (HTTP 200; chỉ trả số liệu tổng hợp và recipeId, không lộ PII). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 67. COM-RATING-0067 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / rating đồng nhất [5,5,5] / recipe chưa có trong DB (999999) [COM-RATING-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0067 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / rating đồng nhất [5,5,5] / recipe chưa có trong DB (999999) [COM-RATING-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Admin / rating đồng nhất [5,5,5] / recipe chưa có trong DB (999999). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: route recipeId=999999 không có feedback. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating đồng nhất [5,5,5]': seed 3 đánh giá đều 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe chưa có trong DB (999999)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: seed 3 đánh giá đều 5 sao. Fixture/precondition: route recipeId=999999 không có feedback. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Admin' trên 'recipe chưa có trong DB (999999)' (rating đồng nhất [5,5,5]): trả HTTP 200 OK; AverageRating=5.0 và RatingCount=3. (HTTP 200 với bộ đếm 0 an toàn, không văng 500). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 68. COM-RATING-0068 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / rating đồng nhất [5,5,5] / route recipeId bằng 0 [COM-RATING-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0068 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / rating đồng nhất [5,5,5] / route recipeId bằng 0 [COM-RATING-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Admin / rating đồng nhất [5,5,5] / route recipeId bằng 0. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/recipe/0/rating-summary. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating đồng nhất [5,5,5]': seed 3 đánh giá đều 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'route recipeId bằng 0'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: seed 3 đánh giá đều 5 sao. Fixture/precondition: gọi GET /api/feedbacks/recipe/0/rating-summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Admin' khi 'route recipeId bằng 0': trả HTTP 400 Bad Request do vi phạm Range validation (recipeId >= 1); không truy vấn/lộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 69. COM-RATING-0069 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / rating đồng nhất [5,5,5] / route recipeId âm (-1) [COM-RATING-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0069 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / rating đồng nhất [5,5,5] / route recipeId âm (-1) [COM-RATING-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Admin / rating đồng nhất [5,5,5] / route recipeId âm (-1). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/recipe/-1/rating-summary. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating đồng nhất [5,5,5]': seed 3 đánh giá đều 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'route recipeId âm (-1)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: seed 3 đánh giá đều 5 sao. Fixture/precondition: gọi GET /api/feedbacks/recipe/-1/rating-summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Admin' khi 'route recipeId âm (-1)': trả HTTP 400 Bad Request do vi phạm Range validation (recipeId >= 1); không truy vấn/lộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 70. COM-RATING-0070 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / rating đồng nhất [5,5,5] / sau khi xóa 1 đánh giá sao [COM-RATING-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0070 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / rating đồng nhất [5,5,5] / sau khi xóa 1 đánh giá sao [COM-RATING-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Admin / rating đồng nhất [5,5,5] / sau khi xóa 1 đánh giá sao. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: xóa 1 bản ghi rating trước khi truy vấn summary. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating đồng nhất [5,5,5]': seed 3 đánh giá đều 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'sau khi xóa 1 đánh giá sao'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: seed 3 đánh giá đều 5 sao. Fixture/precondition: xóa 1 bản ghi rating trước khi truy vấn summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Admin' trên 'sau khi xóa 1 đánh giá sao' (rating đồng nhất [5,5,5]): trả HTTP 200 OK; AverageRating=5.0 và RatingCount=3. (AverageRating và RatingCount tính lại chính xác trên tập còn lại). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 71. COM-RATING-0071 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / rating hỗn hợp [1,3,5] / recipe tồn tại (501) [COM-RATING-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0071 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / rating hỗn hợp [1,3,5] / recipe tồn tại (501) [COM-RATING-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Admin / rating hỗn hợp [1,3,5] / recipe tồn tại (501). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: route recipeId=501 có dữ liệu theo input. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating hỗn hợp [1,3,5]': seed 3 đánh giá 1, 3, 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe tồn tại (501)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: seed 3 đánh giá 1, 3, 5 sao. Fixture/precondition: route recipeId=501 có dữ liệu theo input. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Admin' trên 'recipe tồn tại (501)' (rating hỗn hợp [1,3,5]): trả HTTP 200 OK; AverageRating=3.0 và RatingCount=3 không sai số làm tròn. (HTTP 200; chỉ trả số liệu tổng hợp và recipeId, không lộ PII). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 72. COM-RATING-0072 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / rating hỗn hợp [1,3,5] / recipe chưa có trong DB (999999) [COM-RATING-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0072 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / rating hỗn hợp [1,3,5] / recipe chưa có trong DB (999999) [COM-RATING-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Admin / rating hỗn hợp [1,3,5] / recipe chưa có trong DB (999999). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: route recipeId=999999 không có feedback. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating hỗn hợp [1,3,5]': seed 3 đánh giá 1, 3, 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe chưa có trong DB (999999)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: seed 3 đánh giá 1, 3, 5 sao. Fixture/precondition: route recipeId=999999 không có feedback. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Admin' trên 'recipe chưa có trong DB (999999)' (rating hỗn hợp [1,3,5]): trả HTTP 200 OK; AverageRating=3.0 và RatingCount=3 không sai số làm tròn. (HTTP 200 với bộ đếm 0 an toàn, không văng 500). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 73. COM-RATING-0073 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / rating hỗn hợp [1,3,5] / route recipeId bằng 0 [COM-RATING-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0073 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / rating hỗn hợp [1,3,5] / route recipeId bằng 0 [COM-RATING-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Admin / rating hỗn hợp [1,3,5] / route recipeId bằng 0. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/recipe/0/rating-summary. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating hỗn hợp [1,3,5]': seed 3 đánh giá 1, 3, 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'route recipeId bằng 0'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: seed 3 đánh giá 1, 3, 5 sao. Fixture/precondition: gọi GET /api/feedbacks/recipe/0/rating-summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Admin' khi 'route recipeId bằng 0': trả HTTP 400 Bad Request do vi phạm Range validation (recipeId >= 1); không truy vấn/lộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 74. COM-RATING-0074 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / rating hỗn hợp [1,3,5] / route recipeId âm (-1) [COM-RATING-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0074 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / rating hỗn hợp [1,3,5] / route recipeId âm (-1) [COM-RATING-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Admin / rating hỗn hợp [1,3,5] / route recipeId âm (-1). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/recipe/-1/rating-summary. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating hỗn hợp [1,3,5]': seed 3 đánh giá 1, 3, 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'route recipeId âm (-1)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: seed 3 đánh giá 1, 3, 5 sao. Fixture/precondition: gọi GET /api/feedbacks/recipe/-1/rating-summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Admin' khi 'route recipeId âm (-1)': trả HTTP 400 Bad Request do vi phạm Range validation (recipeId >= 1); không truy vấn/lộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 75. COM-RATING-0075 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / rating hỗn hợp [1,3,5] / sau khi xóa 1 đánh giá sao [COM-RATING-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0075 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / rating hỗn hợp [1,3,5] / sau khi xóa 1 đánh giá sao [COM-RATING-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Admin / rating hỗn hợp [1,3,5] / sau khi xóa 1 đánh giá sao. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: xóa 1 bản ghi rating trước khi truy vấn summary. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating hỗn hợp [1,3,5]': seed 3 đánh giá 1, 3, 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'sau khi xóa 1 đánh giá sao'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: seed 3 đánh giá 1, 3, 5 sao. Fixture/precondition: xóa 1 bản ghi rating trước khi truy vấn summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Admin' trên 'sau khi xóa 1 đánh giá sao' (rating hỗn hợp [1,3,5]): trả HTTP 200 OK; AverageRating=3.0 và RatingCount=3 không sai số làm tròn. (AverageRating và RatingCount tính lại chính xác trên tập còn lại). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 76. COM-RATING-0076 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / chỉ có nhận xét không chấm sao / recipe tồn tại (501) [COM-RATING-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0076 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / chỉ có nhận xét không chấm sao / recipe tồn tại (501) [COM-RATING-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Admin / chỉ có nhận xét không chấm sao / recipe tồn tại (501). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: route recipeId=501 có dữ liệu theo input. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chỉ có nhận xét không chấm sao': seed 3 feedback có rating=null. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe tồn tại (501)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: seed 3 feedback có rating=null. Fixture/precondition: route recipeId=501 có dữ liệu theo input. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Admin' trên 'recipe tồn tại (501)' (chỉ có nhận xét không chấm sao): trả HTTP 200 OK; FeedbackCount=3 nhưng RatingCount=0 (không chia cho 0). (HTTP 200; chỉ trả số liệu tổng hợp và recipeId, không lộ PII). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 77. COM-RATING-0077 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / chỉ có nhận xét không chấm sao / recipe chưa có trong DB (999999) [COM-RATING-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0077 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / chỉ có nhận xét không chấm sao / recipe chưa có trong DB (999999) [COM-RATING-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Admin / chỉ có nhận xét không chấm sao / recipe chưa có trong DB (999999). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: route recipeId=999999 không có feedback. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chỉ có nhận xét không chấm sao': seed 3 feedback có rating=null. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe chưa có trong DB (999999)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: seed 3 feedback có rating=null. Fixture/precondition: route recipeId=999999 không có feedback. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Admin' trên 'recipe chưa có trong DB (999999)' (chỉ có nhận xét không chấm sao): trả HTTP 200 OK; FeedbackCount=3 nhưng RatingCount=0 (không chia cho 0). (HTTP 200 với bộ đếm 0 an toàn, không văng 500). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 78. COM-RATING-0078 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / chỉ có nhận xét không chấm sao / route recipeId bằng 0 [COM-RATING-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0078 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / chỉ có nhận xét không chấm sao / route recipeId bằng 0 [COM-RATING-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Admin / chỉ có nhận xét không chấm sao / route recipeId bằng 0. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/recipe/0/rating-summary. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chỉ có nhận xét không chấm sao': seed 3 feedback có rating=null. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'route recipeId bằng 0'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: seed 3 feedback có rating=null. Fixture/precondition: gọi GET /api/feedbacks/recipe/0/rating-summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Admin' khi 'route recipeId bằng 0': trả HTTP 400 Bad Request do vi phạm Range validation (recipeId >= 1); không truy vấn/lộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 79. COM-RATING-0079 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / chỉ có nhận xét không chấm sao / route recipeId âm (-1) [COM-RATING-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0079 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / chỉ có nhận xét không chấm sao / route recipeId âm (-1) [COM-RATING-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Admin / chỉ có nhận xét không chấm sao / route recipeId âm (-1). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/recipe/-1/rating-summary. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chỉ có nhận xét không chấm sao': seed 3 feedback có rating=null. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'route recipeId âm (-1)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: seed 3 feedback có rating=null. Fixture/precondition: gọi GET /api/feedbacks/recipe/-1/rating-summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Admin' khi 'route recipeId âm (-1)': trả HTTP 400 Bad Request do vi phạm Range validation (recipeId >= 1); không truy vấn/lộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 80. COM-RATING-0080 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / chỉ có nhận xét không chấm sao / sau khi xóa 1 đánh giá sao [COM-RATING-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0080 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — Admin / chỉ có nhận xét không chấm sao / sau khi xóa 1 đánh giá sao [COM-RATING-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với Admin / chỉ có nhận xét không chấm sao / sau khi xóa 1 đánh giá sao. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: xóa 1 bản ghi rating trước khi truy vấn summary. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chỉ có nhận xét không chấm sao': seed 3 feedback có rating=null. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'sau khi xóa 1 đánh giá sao'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: seed 3 feedback có rating=null. Fixture/precondition: xóa 1 bản ghi rating trước khi truy vấn summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'Admin' trên 'sau khi xóa 1 đánh giá sao' (chỉ có nhận xét không chấm sao): trả HTTP 200 OK; FeedbackCount=3 nhưng RatingCount=0 (không chia cho 0). (AverageRating và RatingCount tính lại chính xác trên tập còn lại). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 81. COM-RATING-0081 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / chưa có rating nào / recipe tồn tại (501) [COM-RATING-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0081 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / chưa có rating nào / recipe tồn tại (501) [COM-RATING-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với token sai/hết hạn / chưa có rating nào / recipe tồn tại (501). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: route recipeId=501 có dữ liệu theo input. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chưa có rating nào': seed recipe không có feedback mang điểm sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe tồn tại (501)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: seed recipe không có feedback mang điểm sao. Fixture/precondition: route recipeId=501 có dữ liệu theo input. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'token sai/hết hạn' (endpoint [AllowAnonymous] xử lý an toàn cả khi gửi kèm header token lỗi) trên 'recipe tồn tại (501)' (chưa có rating nào): trả HTTP 200 OK; RatingCount=0, AverageRating=null/0 theo DTO, FeedbackCount khớp thực tế. (HTTP 200; chỉ trả số liệu tổng hợp và recipeId, không lộ PII). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 82. COM-RATING-0082 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / chưa có rating nào / recipe chưa có trong DB (999999) [COM-RATING-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0082 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / chưa có rating nào / recipe chưa có trong DB (999999) [COM-RATING-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với token sai/hết hạn / chưa có rating nào / recipe chưa có trong DB (999999). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: route recipeId=999999 không có feedback. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chưa có rating nào': seed recipe không có feedback mang điểm sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe chưa có trong DB (999999)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: seed recipe không có feedback mang điểm sao. Fixture/precondition: route recipeId=999999 không có feedback. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'token sai/hết hạn' (endpoint [AllowAnonymous] xử lý an toàn cả khi gửi kèm header token lỗi) trên 'recipe chưa có trong DB (999999)' (chưa có rating nào): trả HTTP 200 OK; RatingCount=0, AverageRating=null/0 theo DTO, FeedbackCount khớp thực tế. (HTTP 200 với bộ đếm 0 an toàn, không văng 500). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 83. COM-RATING-0083 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / chưa có rating nào / route recipeId bằng 0 [COM-RATING-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0083 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / chưa có rating nào / route recipeId bằng 0 [COM-RATING-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với token sai/hết hạn / chưa có rating nào / route recipeId bằng 0. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/recipe/0/rating-summary. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chưa có rating nào': seed recipe không có feedback mang điểm sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'route recipeId bằng 0'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: seed recipe không có feedback mang điểm sao. Fixture/precondition: gọi GET /api/feedbacks/recipe/0/rating-summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'token sai/hết hạn' khi 'route recipeId bằng 0': trả HTTP 400 Bad Request do vi phạm Range validation (recipeId >= 1); không truy vấn/lộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 84. COM-RATING-0084 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / chưa có rating nào / route recipeId âm (-1) [COM-RATING-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0084 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / chưa có rating nào / route recipeId âm (-1) [COM-RATING-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với token sai/hết hạn / chưa có rating nào / route recipeId âm (-1). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/recipe/-1/rating-summary. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chưa có rating nào': seed recipe không có feedback mang điểm sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'route recipeId âm (-1)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: seed recipe không có feedback mang điểm sao. Fixture/precondition: gọi GET /api/feedbacks/recipe/-1/rating-summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'token sai/hết hạn' khi 'route recipeId âm (-1)': trả HTTP 400 Bad Request do vi phạm Range validation (recipeId >= 1); không truy vấn/lộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 85. COM-RATING-0085 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / chưa có rating nào / sau khi xóa 1 đánh giá sao [COM-RATING-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0085 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / chưa có rating nào / sau khi xóa 1 đánh giá sao [COM-RATING-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với token sai/hết hạn / chưa có rating nào / sau khi xóa 1 đánh giá sao. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: xóa 1 bản ghi rating trước khi truy vấn summary. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chưa có rating nào': seed recipe không có feedback mang điểm sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'sau khi xóa 1 đánh giá sao'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: seed recipe không có feedback mang điểm sao. Fixture/precondition: xóa 1 bản ghi rating trước khi truy vấn summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'token sai/hết hạn' (endpoint [AllowAnonymous] xử lý an toàn cả khi gửi kèm header token lỗi) trên 'sau khi xóa 1 đánh giá sao' (chưa có rating nào): trả HTTP 200 OK; RatingCount=0, AverageRating=null/0 theo DTO, FeedbackCount khớp thực tế. (AverageRating và RatingCount tính lại chính xác trên tập còn lại). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 86. COM-RATING-0086 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / rating đồng nhất [5,5,5] / recipe tồn tại (501) [COM-RATING-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0086 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / rating đồng nhất [5,5,5] / recipe tồn tại (501) [COM-RATING-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với token sai/hết hạn / rating đồng nhất [5,5,5] / recipe tồn tại (501). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: route recipeId=501 có dữ liệu theo input. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating đồng nhất [5,5,5]': seed 3 đánh giá đều 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe tồn tại (501)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: seed 3 đánh giá đều 5 sao. Fixture/precondition: route recipeId=501 có dữ liệu theo input. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'token sai/hết hạn' (endpoint [AllowAnonymous] xử lý an toàn cả khi gửi kèm header token lỗi) trên 'recipe tồn tại (501)' (rating đồng nhất [5,5,5]): trả HTTP 200 OK; AverageRating=5.0 và RatingCount=3. (HTTP 200; chỉ trả số liệu tổng hợp và recipeId, không lộ PII). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 87. COM-RATING-0087 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / rating đồng nhất [5,5,5] / recipe chưa có trong DB (999999) [COM-RATING-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0087 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / rating đồng nhất [5,5,5] / recipe chưa có trong DB (999999) [COM-RATING-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với token sai/hết hạn / rating đồng nhất [5,5,5] / recipe chưa có trong DB (999999). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: route recipeId=999999 không có feedback. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating đồng nhất [5,5,5]': seed 3 đánh giá đều 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe chưa có trong DB (999999)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: seed 3 đánh giá đều 5 sao. Fixture/precondition: route recipeId=999999 không có feedback. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'token sai/hết hạn' (endpoint [AllowAnonymous] xử lý an toàn cả khi gửi kèm header token lỗi) trên 'recipe chưa có trong DB (999999)' (rating đồng nhất [5,5,5]): trả HTTP 200 OK; AverageRating=5.0 và RatingCount=3. (HTTP 200 với bộ đếm 0 an toàn, không văng 500). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 88. COM-RATING-0088 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / rating đồng nhất [5,5,5] / route recipeId bằng 0 [COM-RATING-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0088 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / rating đồng nhất [5,5,5] / route recipeId bằng 0 [COM-RATING-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với token sai/hết hạn / rating đồng nhất [5,5,5] / route recipeId bằng 0. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/recipe/0/rating-summary. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating đồng nhất [5,5,5]': seed 3 đánh giá đều 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'route recipeId bằng 0'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: seed 3 đánh giá đều 5 sao. Fixture/precondition: gọi GET /api/feedbacks/recipe/0/rating-summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'token sai/hết hạn' khi 'route recipeId bằng 0': trả HTTP 400 Bad Request do vi phạm Range validation (recipeId >= 1); không truy vấn/lộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 89. COM-RATING-0089 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / rating đồng nhất [5,5,5] / route recipeId âm (-1) [COM-RATING-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0089 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / rating đồng nhất [5,5,5] / route recipeId âm (-1) [COM-RATING-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với token sai/hết hạn / rating đồng nhất [5,5,5] / route recipeId âm (-1). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/recipe/-1/rating-summary. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating đồng nhất [5,5,5]': seed 3 đánh giá đều 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'route recipeId âm (-1)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: seed 3 đánh giá đều 5 sao. Fixture/precondition: gọi GET /api/feedbacks/recipe/-1/rating-summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'token sai/hết hạn' khi 'route recipeId âm (-1)': trả HTTP 400 Bad Request do vi phạm Range validation (recipeId >= 1); không truy vấn/lộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 90. COM-RATING-0090 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / rating đồng nhất [5,5,5] / sau khi xóa 1 đánh giá sao [COM-RATING-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0090 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / rating đồng nhất [5,5,5] / sau khi xóa 1 đánh giá sao [COM-RATING-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với token sai/hết hạn / rating đồng nhất [5,5,5] / sau khi xóa 1 đánh giá sao. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: xóa 1 bản ghi rating trước khi truy vấn summary. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating đồng nhất [5,5,5]': seed 3 đánh giá đều 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'sau khi xóa 1 đánh giá sao'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: seed 3 đánh giá đều 5 sao. Fixture/precondition: xóa 1 bản ghi rating trước khi truy vấn summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'token sai/hết hạn' (endpoint [AllowAnonymous] xử lý an toàn cả khi gửi kèm header token lỗi) trên 'sau khi xóa 1 đánh giá sao' (rating đồng nhất [5,5,5]): trả HTTP 200 OK; AverageRating=5.0 và RatingCount=3. (AverageRating và RatingCount tính lại chính xác trên tập còn lại). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 91. COM-RATING-0091 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / rating hỗn hợp [1,3,5] / recipe tồn tại (501) [COM-RATING-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0091 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / rating hỗn hợp [1,3,5] / recipe tồn tại (501) [COM-RATING-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với token sai/hết hạn / rating hỗn hợp [1,3,5] / recipe tồn tại (501). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: route recipeId=501 có dữ liệu theo input. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating hỗn hợp [1,3,5]': seed 3 đánh giá 1, 3, 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe tồn tại (501)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: seed 3 đánh giá 1, 3, 5 sao. Fixture/precondition: route recipeId=501 có dữ liệu theo input. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'token sai/hết hạn' (endpoint [AllowAnonymous] xử lý an toàn cả khi gửi kèm header token lỗi) trên 'recipe tồn tại (501)' (rating hỗn hợp [1,3,5]): trả HTTP 200 OK; AverageRating=3.0 và RatingCount=3 không sai số làm tròn. (HTTP 200; chỉ trả số liệu tổng hợp và recipeId, không lộ PII). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 92. COM-RATING-0092 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / rating hỗn hợp [1,3,5] / recipe chưa có trong DB (999999) [COM-RATING-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0092 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / rating hỗn hợp [1,3,5] / recipe chưa có trong DB (999999) [COM-RATING-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với token sai/hết hạn / rating hỗn hợp [1,3,5] / recipe chưa có trong DB (999999). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: route recipeId=999999 không có feedback. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating hỗn hợp [1,3,5]': seed 3 đánh giá 1, 3, 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe chưa có trong DB (999999)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: seed 3 đánh giá 1, 3, 5 sao. Fixture/precondition: route recipeId=999999 không có feedback. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'token sai/hết hạn' (endpoint [AllowAnonymous] xử lý an toàn cả khi gửi kèm header token lỗi) trên 'recipe chưa có trong DB (999999)' (rating hỗn hợp [1,3,5]): trả HTTP 200 OK; AverageRating=3.0 và RatingCount=3 không sai số làm tròn. (HTTP 200 với bộ đếm 0 an toàn, không văng 500). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 93. COM-RATING-0093 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / rating hỗn hợp [1,3,5] / route recipeId bằng 0 [COM-RATING-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0093 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / rating hỗn hợp [1,3,5] / route recipeId bằng 0 [COM-RATING-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với token sai/hết hạn / rating hỗn hợp [1,3,5] / route recipeId bằng 0. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/recipe/0/rating-summary. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating hỗn hợp [1,3,5]': seed 3 đánh giá 1, 3, 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'route recipeId bằng 0'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: seed 3 đánh giá 1, 3, 5 sao. Fixture/precondition: gọi GET /api/feedbacks/recipe/0/rating-summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'token sai/hết hạn' khi 'route recipeId bằng 0': trả HTTP 400 Bad Request do vi phạm Range validation (recipeId >= 1); không truy vấn/lộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 94. COM-RATING-0094 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / rating hỗn hợp [1,3,5] / route recipeId âm (-1) [COM-RATING-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0094 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / rating hỗn hợp [1,3,5] / route recipeId âm (-1) [COM-RATING-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với token sai/hết hạn / rating hỗn hợp [1,3,5] / route recipeId âm (-1). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/recipe/-1/rating-summary. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating hỗn hợp [1,3,5]': seed 3 đánh giá 1, 3, 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'route recipeId âm (-1)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: seed 3 đánh giá 1, 3, 5 sao. Fixture/precondition: gọi GET /api/feedbacks/recipe/-1/rating-summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'token sai/hết hạn' khi 'route recipeId âm (-1)': trả HTTP 400 Bad Request do vi phạm Range validation (recipeId >= 1); không truy vấn/lộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 95. COM-RATING-0095 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / rating hỗn hợp [1,3,5] / sau khi xóa 1 đánh giá sao [COM-RATING-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0095 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / rating hỗn hợp [1,3,5] / sau khi xóa 1 đánh giá sao [COM-RATING-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với token sai/hết hạn / rating hỗn hợp [1,3,5] / sau khi xóa 1 đánh giá sao. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: xóa 1 bản ghi rating trước khi truy vấn summary. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'rating hỗn hợp [1,3,5]': seed 3 đánh giá 1, 3, 5 sao. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'sau khi xóa 1 đánh giá sao'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: seed 3 đánh giá 1, 3, 5 sao. Fixture/precondition: xóa 1 bản ghi rating trước khi truy vấn summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'token sai/hết hạn' (endpoint [AllowAnonymous] xử lý an toàn cả khi gửi kèm header token lỗi) trên 'sau khi xóa 1 đánh giá sao' (rating hỗn hợp [1,3,5]): trả HTTP 200 OK; AverageRating=3.0 và RatingCount=3 không sai số làm tròn. (AverageRating và RatingCount tính lại chính xác trên tập còn lại). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 96. COM-RATING-0096 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / chỉ có nhận xét không chấm sao / recipe tồn tại (501) [COM-RATING-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0096 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / chỉ có nhận xét không chấm sao / recipe tồn tại (501) [COM-RATING-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với token sai/hết hạn / chỉ có nhận xét không chấm sao / recipe tồn tại (501). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: route recipeId=501 có dữ liệu theo input. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chỉ có nhận xét không chấm sao': seed 3 feedback có rating=null. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe tồn tại (501)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: seed 3 feedback có rating=null. Fixture/precondition: route recipeId=501 có dữ liệu theo input. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'token sai/hết hạn' (endpoint [AllowAnonymous] xử lý an toàn cả khi gửi kèm header token lỗi) trên 'recipe tồn tại (501)' (chỉ có nhận xét không chấm sao): trả HTTP 200 OK; FeedbackCount=3 nhưng RatingCount=0 (không chia cho 0). (HTTP 200; chỉ trả số liệu tổng hợp và recipeId, không lộ PII). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 97. COM-RATING-0097 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / chỉ có nhận xét không chấm sao / recipe chưa có trong DB (999999) [COM-RATING-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0097 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / chỉ có nhận xét không chấm sao / recipe chưa có trong DB (999999) [COM-RATING-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với token sai/hết hạn / chỉ có nhận xét không chấm sao / recipe chưa có trong DB (999999). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: route recipeId=999999 không có feedback. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chỉ có nhận xét không chấm sao': seed 3 feedback có rating=null. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'recipe chưa có trong DB (999999)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: seed 3 feedback có rating=null. Fixture/precondition: route recipeId=999999 không có feedback. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'token sai/hết hạn' (endpoint [AllowAnonymous] xử lý an toàn cả khi gửi kèm header token lỗi) trên 'recipe chưa có trong DB (999999)' (chỉ có nhận xét không chấm sao): trả HTTP 200 OK; FeedbackCount=3 nhưng RatingCount=0 (không chia cho 0). (HTTP 200 với bộ đếm 0 an toàn, không văng 500). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 98. COM-RATING-0098 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / chỉ có nhận xét không chấm sao / route recipeId bằng 0 [COM-RATING-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0098 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / chỉ có nhận xét không chấm sao / route recipeId bằng 0 [COM-RATING-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với token sai/hết hạn / chỉ có nhận xét không chấm sao / route recipeId bằng 0. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/recipe/0/rating-summary. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chỉ có nhận xét không chấm sao': seed 3 feedback có rating=null. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'route recipeId bằng 0'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: seed 3 feedback có rating=null. Fixture/precondition: gọi GET /api/feedbacks/recipe/0/rating-summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'token sai/hết hạn' khi 'route recipeId bằng 0': trả HTTP 400 Bad Request do vi phạm Range validation (recipeId >= 1); không truy vấn/lộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 99. COM-RATING-0099 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / chỉ có nhận xét không chấm sao / route recipeId âm (-1) [COM-RATING-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0099 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / chỉ có nhận xét không chấm sao / route recipeId âm (-1) [COM-RATING-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với token sai/hết hạn / chỉ có nhận xét không chấm sao / route recipeId âm (-1). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/recipe/-1/rating-summary. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chỉ có nhận xét không chấm sao': seed 3 feedback có rating=null. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'route recipeId âm (-1)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: seed 3 feedback có rating=null. Fixture/precondition: gọi GET /api/feedbacks/recipe/-1/rating-summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'token sai/hết hạn' khi 'route recipeId âm (-1)': trả HTTP 400 Bad Request do vi phạm Range validation (recipeId >= 1); không truy vấn/lộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 100. COM-RATING-0100 — Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / chỉ có nhận xét không chấm sao / sau khi xóa 1 đánh giá sao [COM-RATING-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | COM-RATING-0100 |
| 3 | **Tên kiểm thử** | Rating summary công khai và tính trung bình [GET /api/feedbacks/recipe/501/rating-summary] — token sai/hết hạn / chỉ có nhận xét không chấm sao / sau khi xóa 1 đánh giá sao [COM-RATING-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Rating summary công khai và tính trung bình tại GET /api/feedbacks/recipe/501/rating-summary với token sai/hết hạn / chỉ có nhận xét không chấm sao / sau khi xóa 1 đánh giá sao. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: xóa 1 bản ghi rating trước khi truy vấn summary. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/recipe/501/rating-summary với vector 'chỉ có nhận xét không chấm sao': seed 3 feedback có rating=null. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'sau khi xóa 1 đánh giá sao'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: seed 3 feedback có rating=null. Fixture/precondition: xóa 1 bản ghi rating trước khi truy vấn summary. Route/action: GET /api/feedbacks/recipe/501/rating-summary. |
| 8 | **Kết quả mong đợi** | Với actor 'token sai/hết hạn' (endpoint [AllowAnonymous] xử lý an toàn cả khi gửi kèm header token lỗi) trên 'sau khi xóa 1 đánh giá sao' (chỉ có nhận xét không chấm sao): trả HTTP 200 OK; FeedbackCount=3 nhưng RatingCount=0 (không chia cho 0). (AverageRating và RatingCount tính lại chính xác trên tập còn lại). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetRatingSummaryAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |
