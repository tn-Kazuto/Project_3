# CON-MGMT — Tạo/xóa contest (Admin)

- **Service / Thư mục:** `05-contest` — Contest - Announcement
- **Mã nguồn đối chiếu:** `services/contest/`
- **Tổng số test case:** **120** (`Critical`: 120 · `Major`: 0 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `CON-MGMT-0001` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / payload chuẩn hợp lệ / record tồn tại [CON-MGMT-0001] | Critical | Untested |
| 2 | `CON-MGMT-0002` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / payload chuẩn hợp lệ / record mục tiêu không tồn tại [CON-MGMT-0002] | Critical | Untested |
| 3 | `CON-MGMT-0003` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / payload chuẩn hợp lệ / cờ contest không active [CON-MGMT-0003] | Critical | Untested |
| 4 | `CON-MGMT-0004` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / payload chuẩn hợp lệ / cờ contest active [CON-MGMT-0004] | Critical | Untested |
| 5 | `CON-MGMT-0005` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / thiếu trường title trong body / record tồn tại [CON-MGMT-0005] | Critical | Untested |
| 6 | `CON-MGMT-0006` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / thiếu trường title trong body / record mục tiêu không tồn tại [CON-MGMT-0006] | Critical | Untested |
| 7 | `CON-MGMT-0007` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / thiếu trường title trong body / cờ contest không active [CON-MGMT-0007] | Critical | Untested |
| 8 | `CON-MGMT-0008` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / thiếu trường title trong body / cờ contest active [CON-MGMT-0008] | Critical | Untested |
| 9 | `CON-MGMT-0009` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / contestType ngoài tập RECIPE/TIP ('SOUP') / record tồn tại [CON-MGMT-0009] | Critical | Untested |
| 10 | `CON-MGMT-0010` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / contestType ngoài tập RECIPE/TIP ('SOUP') / record mục tiêu không tồn tại [CON-MGMT-0010] | Critical | Untested |
| 11 | `CON-MGMT-0011` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest không active [CON-MGMT-0011] | Critical | Untested |
| 12 | `CON-MGMT-0012` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest active [CON-MGMT-0012] | Critical | Untested |
| 13 | `CON-MGMT-0013` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / EndDate không sau StartDate / record tồn tại [CON-MGMT-0013] | Critical | Untested |
| 14 | `CON-MGMT-0014` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / EndDate không sau StartDate / record mục tiêu không tồn tại [CON-MGMT-0014] | Critical | Untested |
| 15 | `CON-MGMT-0015` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / EndDate không sau StartDate / cờ contest không active [CON-MGMT-0015] | Critical | Untested |
| 16 | `CON-MGMT-0016` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / EndDate không sau StartDate / cờ contest active [CON-MGMT-0016] | Critical | Untested |
| 17 | `CON-MGMT-0017` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / tiêu đề có khoảng trắng hai đầu / record tồn tại [CON-MGMT-0017] | Critical | Untested |
| 18 | `CON-MGMT-0018` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / tiêu đề có khoảng trắng hai đầu / record mục tiêu không tồn tại [CON-MGMT-0018] | Critical | Untested |
| 19 | `CON-MGMT-0019` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / tiêu đề có khoảng trắng hai đầu / cờ contest không active [CON-MGMT-0019] | Critical | Untested |
| 20 | `CON-MGMT-0020` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / tiêu đề có khoảng trắng hai đầu / cờ contest active [CON-MGMT-0020] | Critical | Untested |
| 21 | `CON-MGMT-0021` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / payload chuẩn hợp lệ / record tồn tại [CON-MGMT-0021] | Critical | Untested |
| 22 | `CON-MGMT-0022` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / payload chuẩn hợp lệ / record mục tiêu không tồn tại [CON-MGMT-0022] | Critical | Untested |
| 23 | `CON-MGMT-0023` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / payload chuẩn hợp lệ / cờ contest không active [CON-MGMT-0023] | Critical | Untested |
| 24 | `CON-MGMT-0024` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / payload chuẩn hợp lệ / cờ contest active [CON-MGMT-0024] | Critical | Untested |
| 25 | `CON-MGMT-0025` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / thiếu trường title trong body / record tồn tại [CON-MGMT-0025] | Critical | Untested |
| 26 | `CON-MGMT-0026` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / thiếu trường title trong body / record mục tiêu không tồn tại [CON-MGMT-0026] | Critical | Untested |
| 27 | `CON-MGMT-0027` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / thiếu trường title trong body / cờ contest không active [CON-MGMT-0027] | Critical | Untested |
| 28 | `CON-MGMT-0028` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / thiếu trường title trong body / cờ contest active [CON-MGMT-0028] | Critical | Untested |
| 29 | `CON-MGMT-0029` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / record tồn tại [CON-MGMT-0029] | Critical | Untested |
| 30 | `CON-MGMT-0030` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / record mục tiêu không tồn tại [CON-MGMT-0030] | Critical | Untested |
| 31 | `CON-MGMT-0031` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest không active [CON-MGMT-0031] | Critical | Untested |
| 32 | `CON-MGMT-0032` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest active [CON-MGMT-0032] | Critical | Untested |
| 33 | `CON-MGMT-0033` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / EndDate không sau StartDate / record tồn tại [CON-MGMT-0033] | Critical | Untested |
| 34 | `CON-MGMT-0034` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / EndDate không sau StartDate / record mục tiêu không tồn tại [CON-MGMT-0034] | Critical | Untested |
| 35 | `CON-MGMT-0035` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / EndDate không sau StartDate / cờ contest không active [CON-MGMT-0035] | Critical | Untested |
| 36 | `CON-MGMT-0036` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / EndDate không sau StartDate / cờ contest active [CON-MGMT-0036] | Critical | Untested |
| 37 | `CON-MGMT-0037` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / tiêu đề có khoảng trắng hai đầu / record tồn tại [CON-MGMT-0037] | Critical | Untested |
| 38 | `CON-MGMT-0038` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / tiêu đề có khoảng trắng hai đầu / record mục tiêu không tồn tại [CON-MGMT-0038] | Critical | Untested |
| 39 | `CON-MGMT-0039` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / tiêu đề có khoảng trắng hai đầu / cờ contest không active [CON-MGMT-0039] | Critical | Untested |
| 40 | `CON-MGMT-0040` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / tiêu đề có khoảng trắng hai đầu / cờ contest active [CON-MGMT-0040] | Critical | Untested |
| 41 | `CON-MGMT-0041` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / payload chuẩn hợp lệ / record tồn tại [CON-MGMT-0041] | Critical | Untested |
| 42 | `CON-MGMT-0042` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / payload chuẩn hợp lệ / record mục tiêu không tồn tại [CON-MGMT-0042] | Critical | Untested |
| 43 | `CON-MGMT-0043` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / payload chuẩn hợp lệ / cờ contest không active [CON-MGMT-0043] | Critical | Untested |
| 44 | `CON-MGMT-0044` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / payload chuẩn hợp lệ / cờ contest active [CON-MGMT-0044] | Critical | Untested |
| 45 | `CON-MGMT-0045` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / thiếu trường title trong body / record tồn tại [CON-MGMT-0045] | Critical | Untested |
| 46 | `CON-MGMT-0046` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / thiếu trường title trong body / record mục tiêu không tồn tại [CON-MGMT-0046] | Critical | Untested |
| 47 | `CON-MGMT-0047` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / thiếu trường title trong body / cờ contest không active [CON-MGMT-0047] | Critical | Untested |
| 48 | `CON-MGMT-0048` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / thiếu trường title trong body / cờ contest active [CON-MGMT-0048] | Critical | Untested |
| 49 | `CON-MGMT-0049` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / record tồn tại [CON-MGMT-0049] | Critical | Untested |
| 50 | `CON-MGMT-0050` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / record mục tiêu không tồn tại [CON-MGMT-0050] | Critical | Untested |
| 51 | `CON-MGMT-0051` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest không active [CON-MGMT-0051] | Critical | Untested |
| 52 | `CON-MGMT-0052` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest active [CON-MGMT-0052] | Critical | Untested |
| 53 | `CON-MGMT-0053` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / EndDate không sau StartDate / record tồn tại [CON-MGMT-0053] | Critical | Untested |
| 54 | `CON-MGMT-0054` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / EndDate không sau StartDate / record mục tiêu không tồn tại [CON-MGMT-0054] | Critical | Untested |
| 55 | `CON-MGMT-0055` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / EndDate không sau StartDate / cờ contest không active [CON-MGMT-0055] | Critical | Untested |
| 56 | `CON-MGMT-0056` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / EndDate không sau StartDate / cờ contest active [CON-MGMT-0056] | Critical | Untested |
| 57 | `CON-MGMT-0057` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / tiêu đề có khoảng trắng hai đầu / record tồn tại [CON-MGMT-0057] | Critical | Untested |
| 58 | `CON-MGMT-0058` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / tiêu đề có khoảng trắng hai đầu / record mục tiêu không tồn tại [CON-MGMT-0058] | Critical | Untested |
| 59 | `CON-MGMT-0059` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / tiêu đề có khoảng trắng hai đầu / cờ contest không active [CON-MGMT-0059] | Critical | Untested |
| 60 | `CON-MGMT-0060` | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / tiêu đề có khoảng trắng hai đầu / cờ contest active [CON-MGMT-0060] | Critical | Untested |
| 61 | `CON-MGMT-0061` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / payload chuẩn hợp lệ / record tồn tại [CON-MGMT-0061] | Critical | Untested |
| 62 | `CON-MGMT-0062` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / payload chuẩn hợp lệ / record mục tiêu không tồn tại [CON-MGMT-0062] | Critical | Untested |
| 63 | `CON-MGMT-0063` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / payload chuẩn hợp lệ / cờ contest không active [CON-MGMT-0063] | Critical | Untested |
| 64 | `CON-MGMT-0064` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / payload chuẩn hợp lệ / cờ contest active [CON-MGMT-0064] | Critical | Untested |
| 65 | `CON-MGMT-0065` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / thiếu trường title trong body / record tồn tại [CON-MGMT-0065] | Critical | Untested |
| 66 | `CON-MGMT-0066` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / thiếu trường title trong body / record mục tiêu không tồn tại [CON-MGMT-0066] | Critical | Untested |
| 67 | `CON-MGMT-0067` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / thiếu trường title trong body / cờ contest không active [CON-MGMT-0067] | Critical | Untested |
| 68 | `CON-MGMT-0068` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / thiếu trường title trong body / cờ contest active [CON-MGMT-0068] | Critical | Untested |
| 69 | `CON-MGMT-0069` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / contestType ngoài tập RECIPE/TIP ('SOUP') / record tồn tại [CON-MGMT-0069] | Critical | Untested |
| 70 | `CON-MGMT-0070` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / contestType ngoài tập RECIPE/TIP ('SOUP') / record mục tiêu không tồn tại [CON-MGMT-0070] | Critical | Untested |
| 71 | `CON-MGMT-0071` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest không active [CON-MGMT-0071] | Critical | Untested |
| 72 | `CON-MGMT-0072` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest active [CON-MGMT-0072] | Critical | Untested |
| 73 | `CON-MGMT-0073` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / EndDate không sau StartDate / record tồn tại [CON-MGMT-0073] | Critical | Untested |
| 74 | `CON-MGMT-0074` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / EndDate không sau StartDate / record mục tiêu không tồn tại [CON-MGMT-0074] | Critical | Untested |
| 75 | `CON-MGMT-0075` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / EndDate không sau StartDate / cờ contest không active [CON-MGMT-0075] | Critical | Untested |
| 76 | `CON-MGMT-0076` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / EndDate không sau StartDate / cờ contest active [CON-MGMT-0076] | Critical | Untested |
| 77 | `CON-MGMT-0077` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / tiêu đề có khoảng trắng hai đầu / record tồn tại [CON-MGMT-0077] | Critical | Untested |
| 78 | `CON-MGMT-0078` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / tiêu đề có khoảng trắng hai đầu / record mục tiêu không tồn tại [CON-MGMT-0078] | Critical | Untested |
| 79 | `CON-MGMT-0079` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / tiêu đề có khoảng trắng hai đầu / cờ contest không active [CON-MGMT-0079] | Critical | Untested |
| 80 | `CON-MGMT-0080` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / tiêu đề có khoảng trắng hai đầu / cờ contest active [CON-MGMT-0080] | Critical | Untested |
| 81 | `CON-MGMT-0081` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / payload chuẩn hợp lệ / record tồn tại [CON-MGMT-0081] | Critical | Untested |
| 82 | `CON-MGMT-0082` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / payload chuẩn hợp lệ / record mục tiêu không tồn tại [CON-MGMT-0082] | Critical | Untested |
| 83 | `CON-MGMT-0083` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / payload chuẩn hợp lệ / cờ contest không active [CON-MGMT-0083] | Critical | Untested |
| 84 | `CON-MGMT-0084` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / payload chuẩn hợp lệ / cờ contest active [CON-MGMT-0084] | Critical | Untested |
| 85 | `CON-MGMT-0085` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / thiếu trường title trong body / record tồn tại [CON-MGMT-0085] | Critical | Untested |
| 86 | `CON-MGMT-0086` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / thiếu trường title trong body / record mục tiêu không tồn tại [CON-MGMT-0086] | Critical | Untested |
| 87 | `CON-MGMT-0087` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / thiếu trường title trong body / cờ contest không active [CON-MGMT-0087] | Critical | Untested |
| 88 | `CON-MGMT-0088` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / thiếu trường title trong body / cờ contest active [CON-MGMT-0088] | Critical | Untested |
| 89 | `CON-MGMT-0089` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / record tồn tại [CON-MGMT-0089] | Critical | Untested |
| 90 | `CON-MGMT-0090` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / record mục tiêu không tồn tại [CON-MGMT-0090] | Critical | Untested |
| 91 | `CON-MGMT-0091` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest không active [CON-MGMT-0091] | Critical | Untested |
| 92 | `CON-MGMT-0092` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest active [CON-MGMT-0092] | Critical | Untested |
| 93 | `CON-MGMT-0093` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / EndDate không sau StartDate / record tồn tại [CON-MGMT-0093] | Critical | Untested |
| 94 | `CON-MGMT-0094` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / EndDate không sau StartDate / record mục tiêu không tồn tại [CON-MGMT-0094] | Critical | Untested |
| 95 | `CON-MGMT-0095` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / EndDate không sau StartDate / cờ contest không active [CON-MGMT-0095] | Critical | Untested |
| 96 | `CON-MGMT-0096` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / EndDate không sau StartDate / cờ contest active [CON-MGMT-0096] | Critical | Untested |
| 97 | `CON-MGMT-0097` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / tiêu đề có khoảng trắng hai đầu / record tồn tại [CON-MGMT-0097] | Critical | Untested |
| 98 | `CON-MGMT-0098` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / tiêu đề có khoảng trắng hai đầu / record mục tiêu không tồn tại [CON-MGMT-0098] | Critical | Untested |
| 99 | `CON-MGMT-0099` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / tiêu đề có khoảng trắng hai đầu / cờ contest không active [CON-MGMT-0099] | Critical | Untested |
| 100 | `CON-MGMT-0100` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / tiêu đề có khoảng trắng hai đầu / cờ contest active [CON-MGMT-0100] | Critical | Untested |
| 101 | `CON-MGMT-0101` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / payload chuẩn hợp lệ / record tồn tại [CON-MGMT-0101] | Critical | Untested |
| 102 | `CON-MGMT-0102` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / payload chuẩn hợp lệ / record mục tiêu không tồn tại [CON-MGMT-0102] | Critical | Untested |
| 103 | `CON-MGMT-0103` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / payload chuẩn hợp lệ / cờ contest không active [CON-MGMT-0103] | Critical | Untested |
| 104 | `CON-MGMT-0104` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / payload chuẩn hợp lệ / cờ contest active [CON-MGMT-0104] | Critical | Untested |
| 105 | `CON-MGMT-0105` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / thiếu trường title trong body / record tồn tại [CON-MGMT-0105] | Critical | Untested |
| 106 | `CON-MGMT-0106` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / thiếu trường title trong body / record mục tiêu không tồn tại [CON-MGMT-0106] | Critical | Untested |
| 107 | `CON-MGMT-0107` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / thiếu trường title trong body / cờ contest không active [CON-MGMT-0107] | Critical | Untested |
| 108 | `CON-MGMT-0108` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / thiếu trường title trong body / cờ contest active [CON-MGMT-0108] | Critical | Untested |
| 109 | `CON-MGMT-0109` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / record tồn tại [CON-MGMT-0109] | Critical | Untested |
| 110 | `CON-MGMT-0110` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / record mục tiêu không tồn tại [CON-MGMT-0110] | Critical | Untested |
| 111 | `CON-MGMT-0111` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest không active [CON-MGMT-0111] | Critical | Untested |
| 112 | `CON-MGMT-0112` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest active [CON-MGMT-0112] | Critical | Untested |
| 113 | `CON-MGMT-0113` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / EndDate không sau StartDate / record tồn tại [CON-MGMT-0113] | Critical | Untested |
| 114 | `CON-MGMT-0114` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / EndDate không sau StartDate / record mục tiêu không tồn tại [CON-MGMT-0114] | Critical | Untested |
| 115 | `CON-MGMT-0115` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / EndDate không sau StartDate / cờ contest không active [CON-MGMT-0115] | Critical | Untested |
| 116 | `CON-MGMT-0116` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / EndDate không sau StartDate / cờ contest active [CON-MGMT-0116] | Critical | Untested |
| 117 | `CON-MGMT-0117` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / tiêu đề có khoảng trắng hai đầu / record tồn tại [CON-MGMT-0117] | Critical | Untested |
| 118 | `CON-MGMT-0118` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / tiêu đề có khoảng trắng hai đầu / record mục tiêu không tồn tại [CON-MGMT-0118] | Critical | Untested |
| 119 | `CON-MGMT-0119` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / tiêu đề có khoảng trắng hai đầu / cờ contest không active [CON-MGMT-0119] | Critical | Untested |
| 120 | `CON-MGMT-0120` | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / tiêu đề có khoảng trắng hai đầu / cờ contest active [CON-MGMT-0120] | Critical | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. CON-MGMT-0001 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / payload chuẩn hợp lệ / record tồn tại [CON-MGMT-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0001 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / payload chuẩn hợp lệ / record tồn tại [CON-MGMT-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với chưa xác thực / payload chuẩn hợp lệ / record tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại trong DB, isActive=true. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'payload chuẩn hợp lệ': {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 tồn tại trong DB, isActive=true. Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 2. CON-MGMT-0002 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / payload chuẩn hợp lệ / record mục tiêu không tồn tại [CON-MGMT-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0002 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / payload chuẩn hợp lệ / record mục tiêu không tồn tại [CON-MGMT-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với chưa xác thực / payload chuẩn hợp lệ / record mục tiêu không tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'payload chuẩn hợp lệ': {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record mục tiêu không tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 3. CON-MGMT-0003 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / payload chuẩn hợp lệ / cờ contest không active [CON-MGMT-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0003 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / payload chuẩn hợp lệ / cờ contest không active [CON-MGMT-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với chưa xác thực / payload chuẩn hợp lệ / cờ contest không active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=false (và POST gửi isActive=false). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'payload chuẩn hợp lệ': {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest không active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=false (và POST gửi isActive=false). Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 4. CON-MGMT-0004 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / payload chuẩn hợp lệ / cờ contest active [CON-MGMT-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0004 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / payload chuẩn hợp lệ / cờ contest active [CON-MGMT-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với chưa xác thực / payload chuẩn hợp lệ / cờ contest active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=true (và POST gửi isActive=true). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'payload chuẩn hợp lệ': {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=true (và POST gửi isActive=true). Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 5. CON-MGMT-0005 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / thiếu trường title trong body / record tồn tại [CON-MGMT-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0005 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / thiếu trường title trong body / record tồn tại [CON-MGMT-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với chưa xác thực / thiếu trường title trong body / record tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại trong DB, isActive=true. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'thiếu trường title trong body': {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 tồn tại trong DB, isActive=true. Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 6. CON-MGMT-0006 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / thiếu trường title trong body / record mục tiêu không tồn tại [CON-MGMT-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0006 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / thiếu trường title trong body / record mục tiêu không tồn tại [CON-MGMT-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với chưa xác thực / thiếu trường title trong body / record mục tiêu không tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'thiếu trường title trong body': {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record mục tiêu không tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 7. CON-MGMT-0007 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / thiếu trường title trong body / cờ contest không active [CON-MGMT-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0007 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / thiếu trường title trong body / cờ contest không active [CON-MGMT-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với chưa xác thực / thiếu trường title trong body / cờ contest không active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=false (và POST gửi isActive=false). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'thiếu trường title trong body': {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest không active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=false (và POST gửi isActive=false). Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 8. CON-MGMT-0008 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / thiếu trường title trong body / cờ contest active [CON-MGMT-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0008 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / thiếu trường title trong body / cờ contest active [CON-MGMT-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với chưa xác thực / thiếu trường title trong body / cờ contest active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=true (và POST gửi isActive=true). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'thiếu trường title trong body': {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=true (và POST gửi isActive=true). Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 9. CON-MGMT-0009 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / contestType ngoài tập RECIPE/TIP ('SOUP') / record tồn tại [CON-MGMT-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0009 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / contestType ngoài tập RECIPE/TIP ('SOUP') / record tồn tại [CON-MGMT-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với chưa xác thực / contestType ngoài tập RECIPE/TIP ('SOUP') / record tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại trong DB, isActive=true. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'contestType ngoài tập RECIPE/TIP ('SOUP')': {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 tồn tại trong DB, isActive=true. Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 10. CON-MGMT-0010 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / contestType ngoài tập RECIPE/TIP ('SOUP') / record mục tiêu không tồn tại [CON-MGMT-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0010 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / contestType ngoài tập RECIPE/TIP ('SOUP') / record mục tiêu không tồn tại [CON-MGMT-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với chưa xác thực / contestType ngoài tập RECIPE/TIP ('SOUP') / record mục tiêu không tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'contestType ngoài tập RECIPE/TIP ('SOUP')': {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record mục tiêu không tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 11. CON-MGMT-0011 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest không active [CON-MGMT-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0011 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest không active [CON-MGMT-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với chưa xác thực / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest không active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=false (và POST gửi isActive=false). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'contestType ngoài tập RECIPE/TIP ('SOUP')': {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest không active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=false (và POST gửi isActive=false). Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 12. CON-MGMT-0012 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest active [CON-MGMT-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0012 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest active [CON-MGMT-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với chưa xác thực / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=true (và POST gửi isActive=true). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'contestType ngoài tập RECIPE/TIP ('SOUP')': {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=true (và POST gửi isActive=true). Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 13. CON-MGMT-0013 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / EndDate không sau StartDate / record tồn tại [CON-MGMT-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0013 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / EndDate không sau StartDate / record tồn tại [CON-MGMT-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với chưa xác thực / EndDate không sau StartDate / record tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại trong DB, isActive=true. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'EndDate không sau StartDate': {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 tồn tại trong DB, isActive=true. Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 14. CON-MGMT-0014 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / EndDate không sau StartDate / record mục tiêu không tồn tại [CON-MGMT-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0014 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / EndDate không sau StartDate / record mục tiêu không tồn tại [CON-MGMT-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với chưa xác thực / EndDate không sau StartDate / record mục tiêu không tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'EndDate không sau StartDate': {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record mục tiêu không tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 15. CON-MGMT-0015 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / EndDate không sau StartDate / cờ contest không active [CON-MGMT-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0015 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / EndDate không sau StartDate / cờ contest không active [CON-MGMT-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với chưa xác thực / EndDate không sau StartDate / cờ contest không active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=false (và POST gửi isActive=false). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'EndDate không sau StartDate': {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest không active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=false (và POST gửi isActive=false). Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 16. CON-MGMT-0016 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / EndDate không sau StartDate / cờ contest active [CON-MGMT-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0016 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / EndDate không sau StartDate / cờ contest active [CON-MGMT-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với chưa xác thực / EndDate không sau StartDate / cờ contest active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=true (và POST gửi isActive=true). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'EndDate không sau StartDate': {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=true (và POST gửi isActive=true). Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 17. CON-MGMT-0017 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / tiêu đề có khoảng trắng hai đầu / record tồn tại [CON-MGMT-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0017 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / tiêu đề có khoảng trắng hai đầu / record tồn tại [CON-MGMT-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với chưa xác thực / tiêu đề có khoảng trắng hai đầu / record tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại trong DB, isActive=true. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'tiêu đề có khoảng trắng hai đầu': {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 tồn tại trong DB, isActive=true. Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 18. CON-MGMT-0018 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / tiêu đề có khoảng trắng hai đầu / record mục tiêu không tồn tại [CON-MGMT-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0018 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / tiêu đề có khoảng trắng hai đầu / record mục tiêu không tồn tại [CON-MGMT-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với chưa xác thực / tiêu đề có khoảng trắng hai đầu / record mục tiêu không tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'tiêu đề có khoảng trắng hai đầu': {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record mục tiêu không tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 19. CON-MGMT-0019 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / tiêu đề có khoảng trắng hai đầu / cờ contest không active [CON-MGMT-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0019 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / tiêu đề có khoảng trắng hai đầu / cờ contest không active [CON-MGMT-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với chưa xác thực / tiêu đề có khoảng trắng hai đầu / cờ contest không active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=false (và POST gửi isActive=false). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'tiêu đề có khoảng trắng hai đầu': {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest không active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=false (và POST gửi isActive=false). Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 20. CON-MGMT-0020 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / tiêu đề có khoảng trắng hai đầu / cờ contest active [CON-MGMT-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0020 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — chưa xác thực / tiêu đề có khoảng trắng hai đầu / cờ contest active [CON-MGMT-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với chưa xác thực / tiêu đề có khoảng trắng hai đầu / cờ contest active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=true (và POST gửi isActive=true). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'tiêu đề có khoảng trắng hai đầu': {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=true (và POST gửi isActive=true). Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 21. CON-MGMT-0021 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / payload chuẩn hợp lệ / record tồn tại [CON-MGMT-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0021 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / payload chuẩn hợp lệ / record tồn tại [CON-MGMT-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với Member không có quyền Admin / payload chuẩn hợp lệ / record tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại trong DB, isActive=true. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'payload chuẩn hợp lệ': {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 tồn tại trong DB, isActive=true. Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 22. CON-MGMT-0022 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / payload chuẩn hợp lệ / record mục tiêu không tồn tại [CON-MGMT-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0022 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / payload chuẩn hợp lệ / record mục tiêu không tồn tại [CON-MGMT-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với Member không có quyền Admin / payload chuẩn hợp lệ / record mục tiêu không tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'payload chuẩn hợp lệ': {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record mục tiêu không tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 23. CON-MGMT-0023 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / payload chuẩn hợp lệ / cờ contest không active [CON-MGMT-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0023 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / payload chuẩn hợp lệ / cờ contest không active [CON-MGMT-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với Member không có quyền Admin / payload chuẩn hợp lệ / cờ contest không active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=false (và POST gửi isActive=false). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'payload chuẩn hợp lệ': {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest không active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=false (và POST gửi isActive=false). Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 24. CON-MGMT-0024 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / payload chuẩn hợp lệ / cờ contest active [CON-MGMT-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0024 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / payload chuẩn hợp lệ / cờ contest active [CON-MGMT-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với Member không có quyền Admin / payload chuẩn hợp lệ / cờ contest active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=true (và POST gửi isActive=true). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'payload chuẩn hợp lệ': {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=true (và POST gửi isActive=true). Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 25. CON-MGMT-0025 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / thiếu trường title trong body / record tồn tại [CON-MGMT-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0025 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / thiếu trường title trong body / record tồn tại [CON-MGMT-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với Member không có quyền Admin / thiếu trường title trong body / record tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại trong DB, isActive=true. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'thiếu trường title trong body': {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 tồn tại trong DB, isActive=true. Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 26. CON-MGMT-0026 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / thiếu trường title trong body / record mục tiêu không tồn tại [CON-MGMT-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0026 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / thiếu trường title trong body / record mục tiêu không tồn tại [CON-MGMT-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với Member không có quyền Admin / thiếu trường title trong body / record mục tiêu không tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'thiếu trường title trong body': {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record mục tiêu không tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 27. CON-MGMT-0027 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / thiếu trường title trong body / cờ contest không active [CON-MGMT-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0027 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / thiếu trường title trong body / cờ contest không active [CON-MGMT-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với Member không có quyền Admin / thiếu trường title trong body / cờ contest không active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=false (và POST gửi isActive=false). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'thiếu trường title trong body': {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest không active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=false (và POST gửi isActive=false). Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 28. CON-MGMT-0028 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / thiếu trường title trong body / cờ contest active [CON-MGMT-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0028 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / thiếu trường title trong body / cờ contest active [CON-MGMT-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với Member không có quyền Admin / thiếu trường title trong body / cờ contest active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=true (và POST gửi isActive=true). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'thiếu trường title trong body': {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=true (và POST gửi isActive=true). Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 29. CON-MGMT-0029 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / record tồn tại [CON-MGMT-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0029 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / record tồn tại [CON-MGMT-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với Member không có quyền Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / record tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại trong DB, isActive=true. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'contestType ngoài tập RECIPE/TIP ('SOUP')': {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 tồn tại trong DB, isActive=true. Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 30. CON-MGMT-0030 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / record mục tiêu không tồn tại [CON-MGMT-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0030 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / record mục tiêu không tồn tại [CON-MGMT-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với Member không có quyền Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / record mục tiêu không tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'contestType ngoài tập RECIPE/TIP ('SOUP')': {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record mục tiêu không tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 31. CON-MGMT-0031 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest không active [CON-MGMT-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0031 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest không active [CON-MGMT-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với Member không có quyền Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest không active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=false (và POST gửi isActive=false). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'contestType ngoài tập RECIPE/TIP ('SOUP')': {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest không active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=false (và POST gửi isActive=false). Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 32. CON-MGMT-0032 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest active [CON-MGMT-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0032 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest active [CON-MGMT-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với Member không có quyền Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=true (và POST gửi isActive=true). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'contestType ngoài tập RECIPE/TIP ('SOUP')': {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=true (và POST gửi isActive=true). Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 33. CON-MGMT-0033 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / EndDate không sau StartDate / record tồn tại [CON-MGMT-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0033 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / EndDate không sau StartDate / record tồn tại [CON-MGMT-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với Member không có quyền Admin / EndDate không sau StartDate / record tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại trong DB, isActive=true. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'EndDate không sau StartDate': {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 tồn tại trong DB, isActive=true. Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 34. CON-MGMT-0034 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / EndDate không sau StartDate / record mục tiêu không tồn tại [CON-MGMT-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0034 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / EndDate không sau StartDate / record mục tiêu không tồn tại [CON-MGMT-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với Member không có quyền Admin / EndDate không sau StartDate / record mục tiêu không tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'EndDate không sau StartDate': {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record mục tiêu không tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 35. CON-MGMT-0035 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / EndDate không sau StartDate / cờ contest không active [CON-MGMT-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0035 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / EndDate không sau StartDate / cờ contest không active [CON-MGMT-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với Member không có quyền Admin / EndDate không sau StartDate / cờ contest không active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=false (và POST gửi isActive=false). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'EndDate không sau StartDate': {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest không active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=false (và POST gửi isActive=false). Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 36. CON-MGMT-0036 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / EndDate không sau StartDate / cờ contest active [CON-MGMT-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0036 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / EndDate không sau StartDate / cờ contest active [CON-MGMT-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với Member không có quyền Admin / EndDate không sau StartDate / cờ contest active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=true (và POST gửi isActive=true). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'EndDate không sau StartDate': {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=true (và POST gửi isActive=true). Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 37. CON-MGMT-0037 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / tiêu đề có khoảng trắng hai đầu / record tồn tại [CON-MGMT-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0037 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / tiêu đề có khoảng trắng hai đầu / record tồn tại [CON-MGMT-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với Member không có quyền Admin / tiêu đề có khoảng trắng hai đầu / record tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại trong DB, isActive=true. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'tiêu đề có khoảng trắng hai đầu': {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 tồn tại trong DB, isActive=true. Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 38. CON-MGMT-0038 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / tiêu đề có khoảng trắng hai đầu / record mục tiêu không tồn tại [CON-MGMT-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0038 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / tiêu đề có khoảng trắng hai đầu / record mục tiêu không tồn tại [CON-MGMT-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với Member không có quyền Admin / tiêu đề có khoảng trắng hai đầu / record mục tiêu không tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'tiêu đề có khoảng trắng hai đầu': {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record mục tiêu không tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 39. CON-MGMT-0039 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / tiêu đề có khoảng trắng hai đầu / cờ contest không active [CON-MGMT-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0039 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / tiêu đề có khoảng trắng hai đầu / cờ contest không active [CON-MGMT-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với Member không có quyền Admin / tiêu đề có khoảng trắng hai đầu / cờ contest không active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=false (và POST gửi isActive=false). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'tiêu đề có khoảng trắng hai đầu': {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest không active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=false (và POST gửi isActive=false). Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 40. CON-MGMT-0040 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / tiêu đề có khoảng trắng hai đầu / cờ contest active [CON-MGMT-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0040 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Member không có quyền Admin / tiêu đề có khoảng trắng hai đầu / cờ contest active [CON-MGMT-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với Member không có quyền Admin / tiêu đề có khoảng trắng hai đầu / cờ contest active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=true (và POST gửi isActive=true). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'tiêu đề có khoảng trắng hai đầu': {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=true (và POST gửi isActive=true). Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 41. CON-MGMT-0041 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / payload chuẩn hợp lệ / record tồn tại [CON-MGMT-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0041 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / payload chuẩn hợp lệ / record tồn tại [CON-MGMT-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với Admin / payload chuẩn hợp lệ / record tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại trong DB, isActive=true. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'payload chuẩn hợp lệ': {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 tồn tại trong DB, isActive=true. Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/contests với isActive=true: trả HTTP 201 Created, lưu Contest mới và ghi đúng 1 sự kiện ContestCreated vào ContestOutboxMessages trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 42. CON-MGMT-0042 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / payload chuẩn hợp lệ / record mục tiêu không tồn tại [CON-MGMT-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0042 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / payload chuẩn hợp lệ / record mục tiêu không tồn tại [CON-MGMT-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với Admin / payload chuẩn hợp lệ / record mục tiêu không tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'payload chuẩn hợp lệ': {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record mục tiêu không tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/contests với isActive=true: trả HTTP 201 Created, lưu Contest mới và ghi đúng 1 sự kiện ContestCreated vào ContestOutboxMessages trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 43. CON-MGMT-0043 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / payload chuẩn hợp lệ / cờ contest không active [CON-MGMT-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0043 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / payload chuẩn hợp lệ / cờ contest không active [CON-MGMT-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với Admin / payload chuẩn hợp lệ / cờ contest không active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=false (và POST gửi isActive=false). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'payload chuẩn hợp lệ': {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest không active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=false (và POST gửi isActive=false). Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/contests với isActive=false: trả HTTP 201 Created, lưu Contest mới nhưng KHÔNG phát sự kiện ContestCreated ra Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 44. CON-MGMT-0044 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / payload chuẩn hợp lệ / cờ contest active [CON-MGMT-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0044 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / payload chuẩn hợp lệ / cờ contest active [CON-MGMT-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với Admin / payload chuẩn hợp lệ / cờ contest active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=true (và POST gửi isActive=true). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'payload chuẩn hợp lệ': {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=true (và POST gửi isActive=true). Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/contests với isActive=true: trả HTTP 201 Created, lưu Contest mới và ghi đúng 1 sự kiện ContestCreated vào ContestOutboxMessages trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 45. CON-MGMT-0045 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / thiếu trường title trong body / record tồn tại [CON-MGMT-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0045 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / thiếu trường title trong body / record tồn tại [CON-MGMT-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với Admin / thiếu trường title trong body / record tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại trong DB, isActive=true. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'thiếu trường title trong body': {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 tồn tại trong DB, isActive=true. Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/contests với 'thiếu trường title trong body' trên bối cảnh 'record tồn tại': trả HTTP 400 Bad Request validation; không tạo bản ghi Contest hay Outbox mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 46. CON-MGMT-0046 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / thiếu trường title trong body / record mục tiêu không tồn tại [CON-MGMT-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0046 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / thiếu trường title trong body / record mục tiêu không tồn tại [CON-MGMT-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với Admin / thiếu trường title trong body / record mục tiêu không tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'thiếu trường title trong body': {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record mục tiêu không tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/contests với 'thiếu trường title trong body' trên bối cảnh 'record mục tiêu không tồn tại': trả HTTP 400 Bad Request validation; không tạo bản ghi Contest hay Outbox mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 47. CON-MGMT-0047 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / thiếu trường title trong body / cờ contest không active [CON-MGMT-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0047 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / thiếu trường title trong body / cờ contest không active [CON-MGMT-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với Admin / thiếu trường title trong body / cờ contest không active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=false (và POST gửi isActive=false). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'thiếu trường title trong body': {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest không active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=false (và POST gửi isActive=false). Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/contests với 'thiếu trường title trong body' trên bối cảnh 'cờ contest không active': trả HTTP 400 Bad Request validation; không tạo bản ghi Contest hay Outbox mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 48. CON-MGMT-0048 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / thiếu trường title trong body / cờ contest active [CON-MGMT-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0048 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / thiếu trường title trong body / cờ contest active [CON-MGMT-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với Admin / thiếu trường title trong body / cờ contest active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=true (và POST gửi isActive=true). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'thiếu trường title trong body': {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=true (và POST gửi isActive=true). Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/contests với 'thiếu trường title trong body' trên bối cảnh 'cờ contest active': trả HTTP 400 Bad Request validation; không tạo bản ghi Contest hay Outbox mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 49. CON-MGMT-0049 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / record tồn tại [CON-MGMT-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0049 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / record tồn tại [CON-MGMT-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / record tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại trong DB, isActive=true. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'contestType ngoài tập RECIPE/TIP ('SOUP')': {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 tồn tại trong DB, isActive=true. Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/contests với 'contestType ngoài tập RECIPE/TIP ('SOUP')' trên bối cảnh 'record tồn tại': trả HTTP 400 Bad Request validation; không tạo bản ghi Contest hay Outbox mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 50. CON-MGMT-0050 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / record mục tiêu không tồn tại [CON-MGMT-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0050 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / record mục tiêu không tồn tại [CON-MGMT-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / record mục tiêu không tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'contestType ngoài tập RECIPE/TIP ('SOUP')': {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record mục tiêu không tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/contests với 'contestType ngoài tập RECIPE/TIP ('SOUP')' trên bối cảnh 'record mục tiêu không tồn tại': trả HTTP 400 Bad Request validation; không tạo bản ghi Contest hay Outbox mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 51. CON-MGMT-0051 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest không active [CON-MGMT-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0051 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest không active [CON-MGMT-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest không active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=false (và POST gửi isActive=false). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'contestType ngoài tập RECIPE/TIP ('SOUP')': {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest không active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=false (và POST gửi isActive=false). Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/contests với 'contestType ngoài tập RECIPE/TIP ('SOUP')' trên bối cảnh 'cờ contest không active': trả HTTP 400 Bad Request validation; không tạo bản ghi Contest hay Outbox mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 52. CON-MGMT-0052 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest active [CON-MGMT-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0052 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest active [CON-MGMT-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=true (và POST gửi isActive=true). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'contestType ngoài tập RECIPE/TIP ('SOUP')': {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=true (và POST gửi isActive=true). Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/contests với 'contestType ngoài tập RECIPE/TIP ('SOUP')' trên bối cảnh 'cờ contest active': trả HTTP 400 Bad Request validation; không tạo bản ghi Contest hay Outbox mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 53. CON-MGMT-0053 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / EndDate không sau StartDate / record tồn tại [CON-MGMT-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0053 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / EndDate không sau StartDate / record tồn tại [CON-MGMT-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với Admin / EndDate không sau StartDate / record tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại trong DB, isActive=true. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'EndDate không sau StartDate': {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 tồn tại trong DB, isActive=true. Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/contests với 'EndDate không sau StartDate' trên bối cảnh 'record tồn tại': trả HTTP 400 Bad Request validation; không tạo bản ghi Contest hay Outbox mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 54. CON-MGMT-0054 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / EndDate không sau StartDate / record mục tiêu không tồn tại [CON-MGMT-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0054 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / EndDate không sau StartDate / record mục tiêu không tồn tại [CON-MGMT-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với Admin / EndDate không sau StartDate / record mục tiêu không tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'EndDate không sau StartDate': {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record mục tiêu không tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/contests với 'EndDate không sau StartDate' trên bối cảnh 'record mục tiêu không tồn tại': trả HTTP 400 Bad Request validation; không tạo bản ghi Contest hay Outbox mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 55. CON-MGMT-0055 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / EndDate không sau StartDate / cờ contest không active [CON-MGMT-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0055 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / EndDate không sau StartDate / cờ contest không active [CON-MGMT-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với Admin / EndDate không sau StartDate / cờ contest không active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=false (và POST gửi isActive=false). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'EndDate không sau StartDate': {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest không active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=false (và POST gửi isActive=false). Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/contests với 'EndDate không sau StartDate' trên bối cảnh 'cờ contest không active': trả HTTP 400 Bad Request validation; không tạo bản ghi Contest hay Outbox mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 56. CON-MGMT-0056 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / EndDate không sau StartDate / cờ contest active [CON-MGMT-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0056 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / EndDate không sau StartDate / cờ contest active [CON-MGMT-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với Admin / EndDate không sau StartDate / cờ contest active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=true (và POST gửi isActive=true). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'EndDate không sau StartDate': {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=true (và POST gửi isActive=true). Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/contests với 'EndDate không sau StartDate' trên bối cảnh 'cờ contest active': trả HTTP 400 Bad Request validation; không tạo bản ghi Contest hay Outbox mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 57. CON-MGMT-0057 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / tiêu đề có khoảng trắng hai đầu / record tồn tại [CON-MGMT-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0057 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / tiêu đề có khoảng trắng hai đầu / record tồn tại [CON-MGMT-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với Admin / tiêu đề có khoảng trắng hai đầu / record tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại trong DB, isActive=true. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'tiêu đề có khoảng trắng hai đầu': {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 tồn tại trong DB, isActive=true. Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/contests với isActive=true (tiêu đề được trim sạch khoảng trắng hai đầu): trả HTTP 201 Created, lưu Contest mới và ghi đúng 1 sự kiện ContestCreated vào ContestOutboxMessages trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 58. CON-MGMT-0058 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / tiêu đề có khoảng trắng hai đầu / record mục tiêu không tồn tại [CON-MGMT-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0058 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / tiêu đề có khoảng trắng hai đầu / record mục tiêu không tồn tại [CON-MGMT-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với Admin / tiêu đề có khoảng trắng hai đầu / record mục tiêu không tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'tiêu đề có khoảng trắng hai đầu': {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record mục tiêu không tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/contests với isActive=true (tiêu đề được trim sạch khoảng trắng hai đầu): trả HTTP 201 Created, lưu Contest mới và ghi đúng 1 sự kiện ContestCreated vào ContestOutboxMessages trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 59. CON-MGMT-0059 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / tiêu đề có khoảng trắng hai đầu / cờ contest không active [CON-MGMT-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0059 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / tiêu đề có khoảng trắng hai đầu / cờ contest không active [CON-MGMT-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với Admin / tiêu đề có khoảng trắng hai đầu / cờ contest không active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=false (và POST gửi isActive=false). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'tiêu đề có khoảng trắng hai đầu': {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest không active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=false (và POST gửi isActive=false). Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/contests với isActive=false (tiêu đề được trim sạch khoảng trắng hai đầu): trả HTTP 201 Created, lưu Contest mới nhưng KHÔNG phát sự kiện ContestCreated ra Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 60. CON-MGMT-0060 — Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / tiêu đề có khoảng trắng hai đầu / cờ contest active [CON-MGMT-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0060 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [POST /api/contests] — Admin / tiêu đề có khoảng trắng hai đầu / cờ contest active [CON-MGMT-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại POST /api/contests với Admin / tiêu đề có khoảng trắng hai đầu / cờ contest active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=true (và POST gửi isActive=true). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests với vector 'tiêu đề có khoảng trắng hai đầu': {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=true (và POST gửi isActive=true). Route/action: POST /api/contests. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/contests với isActive=true (tiêu đề được trim sạch khoảng trắng hai đầu): trả HTTP 201 Created, lưu Contest mới và ghi đúng 1 sự kiện ContestCreated vào ContestOutboxMessages trong cùng transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 61. CON-MGMT-0061 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / payload chuẩn hợp lệ / record tồn tại [CON-MGMT-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0061 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / payload chuẩn hợp lệ / record tồn tại [CON-MGMT-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với chưa xác thực / payload chuẩn hợp lệ / record tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại trong DB, isActive=true. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'payload chuẩn hợp lệ': {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 tồn tại trong DB, isActive=true. Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 62. CON-MGMT-0062 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / payload chuẩn hợp lệ / record mục tiêu không tồn tại [CON-MGMT-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0062 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / payload chuẩn hợp lệ / record mục tiêu không tồn tại [CON-MGMT-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với chưa xác thực / payload chuẩn hợp lệ / record mục tiêu không tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'payload chuẩn hợp lệ': {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record mục tiêu không tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 63. CON-MGMT-0063 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / payload chuẩn hợp lệ / cờ contest không active [CON-MGMT-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0063 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / payload chuẩn hợp lệ / cờ contest không active [CON-MGMT-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với chưa xác thực / payload chuẩn hợp lệ / cờ contest không active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=false (và POST gửi isActive=false). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'payload chuẩn hợp lệ': {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest không active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=false (và POST gửi isActive=false). Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 64. CON-MGMT-0064 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / payload chuẩn hợp lệ / cờ contest active [CON-MGMT-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0064 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / payload chuẩn hợp lệ / cờ contest active [CON-MGMT-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với chưa xác thực / payload chuẩn hợp lệ / cờ contest active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=true (và POST gửi isActive=true). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'payload chuẩn hợp lệ': {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=true (và POST gửi isActive=true). Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 65. CON-MGMT-0065 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / thiếu trường title trong body / record tồn tại [CON-MGMT-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0065 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / thiếu trường title trong body / record tồn tại [CON-MGMT-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với chưa xác thực / thiếu trường title trong body / record tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại trong DB, isActive=true. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'thiếu trường title trong body': {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 tồn tại trong DB, isActive=true. Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 66. CON-MGMT-0066 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / thiếu trường title trong body / record mục tiêu không tồn tại [CON-MGMT-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0066 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / thiếu trường title trong body / record mục tiêu không tồn tại [CON-MGMT-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với chưa xác thực / thiếu trường title trong body / record mục tiêu không tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'thiếu trường title trong body': {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record mục tiêu không tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 67. CON-MGMT-0067 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / thiếu trường title trong body / cờ contest không active [CON-MGMT-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0067 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / thiếu trường title trong body / cờ contest không active [CON-MGMT-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với chưa xác thực / thiếu trường title trong body / cờ contest không active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=false (và POST gửi isActive=false). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'thiếu trường title trong body': {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest không active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=false (và POST gửi isActive=false). Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 68. CON-MGMT-0068 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / thiếu trường title trong body / cờ contest active [CON-MGMT-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0068 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / thiếu trường title trong body / cờ contest active [CON-MGMT-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với chưa xác thực / thiếu trường title trong body / cờ contest active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=true (và POST gửi isActive=true). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'thiếu trường title trong body': {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=true (và POST gửi isActive=true). Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 69. CON-MGMT-0069 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / contestType ngoài tập RECIPE/TIP ('SOUP') / record tồn tại [CON-MGMT-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0069 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / contestType ngoài tập RECIPE/TIP ('SOUP') / record tồn tại [CON-MGMT-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với chưa xác thực / contestType ngoài tập RECIPE/TIP ('SOUP') / record tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại trong DB, isActive=true. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'contestType ngoài tập RECIPE/TIP ('SOUP')': {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 tồn tại trong DB, isActive=true. Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 70. CON-MGMT-0070 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / contestType ngoài tập RECIPE/TIP ('SOUP') / record mục tiêu không tồn tại [CON-MGMT-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0070 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / contestType ngoài tập RECIPE/TIP ('SOUP') / record mục tiêu không tồn tại [CON-MGMT-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với chưa xác thực / contestType ngoài tập RECIPE/TIP ('SOUP') / record mục tiêu không tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'contestType ngoài tập RECIPE/TIP ('SOUP')': {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record mục tiêu không tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 71. CON-MGMT-0071 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest không active [CON-MGMT-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0071 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest không active [CON-MGMT-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với chưa xác thực / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest không active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=false (và POST gửi isActive=false). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'contestType ngoài tập RECIPE/TIP ('SOUP')': {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest không active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=false (và POST gửi isActive=false). Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 72. CON-MGMT-0072 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest active [CON-MGMT-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0072 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest active [CON-MGMT-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với chưa xác thực / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=true (và POST gửi isActive=true). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'contestType ngoài tập RECIPE/TIP ('SOUP')': {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=true (và POST gửi isActive=true). Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 73. CON-MGMT-0073 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / EndDate không sau StartDate / record tồn tại [CON-MGMT-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0073 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / EndDate không sau StartDate / record tồn tại [CON-MGMT-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với chưa xác thực / EndDate không sau StartDate / record tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại trong DB, isActive=true. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'EndDate không sau StartDate': {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 tồn tại trong DB, isActive=true. Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 74. CON-MGMT-0074 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / EndDate không sau StartDate / record mục tiêu không tồn tại [CON-MGMT-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0074 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / EndDate không sau StartDate / record mục tiêu không tồn tại [CON-MGMT-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với chưa xác thực / EndDate không sau StartDate / record mục tiêu không tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'EndDate không sau StartDate': {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record mục tiêu không tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 75. CON-MGMT-0075 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / EndDate không sau StartDate / cờ contest không active [CON-MGMT-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0075 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / EndDate không sau StartDate / cờ contest không active [CON-MGMT-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với chưa xác thực / EndDate không sau StartDate / cờ contest không active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=false (và POST gửi isActive=false). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'EndDate không sau StartDate': {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest không active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=false (và POST gửi isActive=false). Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 76. CON-MGMT-0076 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / EndDate không sau StartDate / cờ contest active [CON-MGMT-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0076 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / EndDate không sau StartDate / cờ contest active [CON-MGMT-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với chưa xác thực / EndDate không sau StartDate / cờ contest active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=true (và POST gửi isActive=true). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'EndDate không sau StartDate': {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=true (và POST gửi isActive=true). Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 77. CON-MGMT-0077 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / tiêu đề có khoảng trắng hai đầu / record tồn tại [CON-MGMT-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0077 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / tiêu đề có khoảng trắng hai đầu / record tồn tại [CON-MGMT-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với chưa xác thực / tiêu đề có khoảng trắng hai đầu / record tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại trong DB, isActive=true. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'tiêu đề có khoảng trắng hai đầu': {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 tồn tại trong DB, isActive=true. Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 78. CON-MGMT-0078 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / tiêu đề có khoảng trắng hai đầu / record mục tiêu không tồn tại [CON-MGMT-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0078 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / tiêu đề có khoảng trắng hai đầu / record mục tiêu không tồn tại [CON-MGMT-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với chưa xác thực / tiêu đề có khoảng trắng hai đầu / record mục tiêu không tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'tiêu đề có khoảng trắng hai đầu': {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record mục tiêu không tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 79. CON-MGMT-0079 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / tiêu đề có khoảng trắng hai đầu / cờ contest không active [CON-MGMT-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0079 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / tiêu đề có khoảng trắng hai đầu / cờ contest không active [CON-MGMT-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với chưa xác thực / tiêu đề có khoảng trắng hai đầu / cờ contest không active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=false (và POST gửi isActive=false). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'tiêu đề có khoảng trắng hai đầu': {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest không active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=false (và POST gửi isActive=false). Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 80. CON-MGMT-0080 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / tiêu đề có khoảng trắng hai đầu / cờ contest active [CON-MGMT-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0080 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — chưa xác thực / tiêu đề có khoảng trắng hai đầu / cờ contest active [CON-MGMT-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với chưa xác thực / tiêu đề có khoảng trắng hai đầu / cờ contest active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=true (và POST gửi isActive=true). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'tiêu đề có khoảng trắng hai đầu': {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=true (và POST gửi isActive=true). Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 81. CON-MGMT-0081 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / payload chuẩn hợp lệ / record tồn tại [CON-MGMT-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0081 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / payload chuẩn hợp lệ / record tồn tại [CON-MGMT-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với Member không có quyền Admin / payload chuẩn hợp lệ / record tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại trong DB, isActive=true. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'payload chuẩn hợp lệ': {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 tồn tại trong DB, isActive=true. Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 82. CON-MGMT-0082 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / payload chuẩn hợp lệ / record mục tiêu không tồn tại [CON-MGMT-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0082 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / payload chuẩn hợp lệ / record mục tiêu không tồn tại [CON-MGMT-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với Member không có quyền Admin / payload chuẩn hợp lệ / record mục tiêu không tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'payload chuẩn hợp lệ': {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record mục tiêu không tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 83. CON-MGMT-0083 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / payload chuẩn hợp lệ / cờ contest không active [CON-MGMT-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0083 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / payload chuẩn hợp lệ / cờ contest không active [CON-MGMT-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với Member không có quyền Admin / payload chuẩn hợp lệ / cờ contest không active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=false (và POST gửi isActive=false). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'payload chuẩn hợp lệ': {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest không active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=false (và POST gửi isActive=false). Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 84. CON-MGMT-0084 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / payload chuẩn hợp lệ / cờ contest active [CON-MGMT-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0084 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / payload chuẩn hợp lệ / cờ contest active [CON-MGMT-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với Member không có quyền Admin / payload chuẩn hợp lệ / cờ contest active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=true (và POST gửi isActive=true). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'payload chuẩn hợp lệ': {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=true (và POST gửi isActive=true). Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 85. CON-MGMT-0085 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / thiếu trường title trong body / record tồn tại [CON-MGMT-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0085 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / thiếu trường title trong body / record tồn tại [CON-MGMT-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với Member không có quyền Admin / thiếu trường title trong body / record tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại trong DB, isActive=true. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'thiếu trường title trong body': {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 tồn tại trong DB, isActive=true. Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 86. CON-MGMT-0086 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / thiếu trường title trong body / record mục tiêu không tồn tại [CON-MGMT-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0086 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / thiếu trường title trong body / record mục tiêu không tồn tại [CON-MGMT-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với Member không có quyền Admin / thiếu trường title trong body / record mục tiêu không tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'thiếu trường title trong body': {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record mục tiêu không tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 87. CON-MGMT-0087 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / thiếu trường title trong body / cờ contest không active [CON-MGMT-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0087 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / thiếu trường title trong body / cờ contest không active [CON-MGMT-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với Member không có quyền Admin / thiếu trường title trong body / cờ contest không active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=false (và POST gửi isActive=false). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'thiếu trường title trong body': {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest không active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=false (và POST gửi isActive=false). Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 88. CON-MGMT-0088 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / thiếu trường title trong body / cờ contest active [CON-MGMT-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0088 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / thiếu trường title trong body / cờ contest active [CON-MGMT-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với Member không có quyền Admin / thiếu trường title trong body / cờ contest active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=true (và POST gửi isActive=true). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'thiếu trường title trong body': {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=true (và POST gửi isActive=true). Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 89. CON-MGMT-0089 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / record tồn tại [CON-MGMT-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0089 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / record tồn tại [CON-MGMT-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với Member không có quyền Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / record tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại trong DB, isActive=true. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'contestType ngoài tập RECIPE/TIP ('SOUP')': {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 tồn tại trong DB, isActive=true. Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 90. CON-MGMT-0090 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / record mục tiêu không tồn tại [CON-MGMT-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0090 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / record mục tiêu không tồn tại [CON-MGMT-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với Member không có quyền Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / record mục tiêu không tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'contestType ngoài tập RECIPE/TIP ('SOUP')': {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record mục tiêu không tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 91. CON-MGMT-0091 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest không active [CON-MGMT-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0091 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest không active [CON-MGMT-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với Member không có quyền Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest không active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=false (và POST gửi isActive=false). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'contestType ngoài tập RECIPE/TIP ('SOUP')': {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest không active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=false (và POST gửi isActive=false). Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 92. CON-MGMT-0092 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest active [CON-MGMT-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0092 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest active [CON-MGMT-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với Member không có quyền Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=true (và POST gửi isActive=true). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'contestType ngoài tập RECIPE/TIP ('SOUP')': {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=true (và POST gửi isActive=true). Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 93. CON-MGMT-0093 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / EndDate không sau StartDate / record tồn tại [CON-MGMT-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0093 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / EndDate không sau StartDate / record tồn tại [CON-MGMT-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với Member không có quyền Admin / EndDate không sau StartDate / record tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại trong DB, isActive=true. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'EndDate không sau StartDate': {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 tồn tại trong DB, isActive=true. Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 94. CON-MGMT-0094 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / EndDate không sau StartDate / record mục tiêu không tồn tại [CON-MGMT-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0094 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / EndDate không sau StartDate / record mục tiêu không tồn tại [CON-MGMT-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với Member không có quyền Admin / EndDate không sau StartDate / record mục tiêu không tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'EndDate không sau StartDate': {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record mục tiêu không tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 95. CON-MGMT-0095 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / EndDate không sau StartDate / cờ contest không active [CON-MGMT-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0095 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / EndDate không sau StartDate / cờ contest không active [CON-MGMT-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với Member không có quyền Admin / EndDate không sau StartDate / cờ contest không active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=false (và POST gửi isActive=false). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'EndDate không sau StartDate': {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest không active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=false (và POST gửi isActive=false). Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 96. CON-MGMT-0096 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / EndDate không sau StartDate / cờ contest active [CON-MGMT-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0096 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / EndDate không sau StartDate / cờ contest active [CON-MGMT-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với Member không có quyền Admin / EndDate không sau StartDate / cờ contest active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=true (và POST gửi isActive=true). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'EndDate không sau StartDate': {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=true (và POST gửi isActive=true). Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 97. CON-MGMT-0097 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / tiêu đề có khoảng trắng hai đầu / record tồn tại [CON-MGMT-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0097 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / tiêu đề có khoảng trắng hai đầu / record tồn tại [CON-MGMT-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với Member không có quyền Admin / tiêu đề có khoảng trắng hai đầu / record tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại trong DB, isActive=true. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'tiêu đề có khoảng trắng hai đầu': {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 tồn tại trong DB, isActive=true. Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 98. CON-MGMT-0098 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / tiêu đề có khoảng trắng hai đầu / record mục tiêu không tồn tại [CON-MGMT-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0098 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / tiêu đề có khoảng trắng hai đầu / record mục tiêu không tồn tại [CON-MGMT-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với Member không có quyền Admin / tiêu đề có khoảng trắng hai đầu / record mục tiêu không tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'tiêu đề có khoảng trắng hai đầu': {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record mục tiêu không tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 99. CON-MGMT-0099 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / tiêu đề có khoảng trắng hai đầu / cờ contest không active [CON-MGMT-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0099 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / tiêu đề có khoảng trắng hai đầu / cờ contest không active [CON-MGMT-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với Member không có quyền Admin / tiêu đề có khoảng trắng hai đầu / cờ contest không active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=false (và POST gửi isActive=false). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'tiêu đề có khoảng trắng hai đầu': {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest không active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=false (và POST gửi isActive=false). Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 100. CON-MGMT-0100 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / tiêu đề có khoảng trắng hai đầu / cờ contest active [CON-MGMT-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0100 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Member không có quyền Admin / tiêu đề có khoảng trắng hai đầu / cờ contest active [CON-MGMT-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với Member không có quyền Admin / tiêu đề có khoảng trắng hai đầu / cờ contest active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=true (và POST gửi isActive=true). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'tiêu đề có khoảng trắng hai đầu': {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=true (và POST gửi isActive=true). Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 101. CON-MGMT-0101 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / payload chuẩn hợp lệ / record tồn tại [CON-MGMT-0101]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 101 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0101 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / payload chuẩn hợp lệ / record tồn tại [CON-MGMT-0101] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với Admin / payload chuẩn hợp lệ / record tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại trong DB, isActive=true. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'payload chuẩn hợp lệ': {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 tồn tại trong DB, isActive=true. Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/contests/3001 trên 'record tồn tại' (không phụ thuộc body mẫu 'payload chuẩn hợp lệ'): trả HTTP 200 OK, xóa nguyên tử Contest 3001 cùng entries/announcements liên quan trong SQL transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 102. CON-MGMT-0102 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / payload chuẩn hợp lệ / record mục tiêu không tồn tại [CON-MGMT-0102]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 102 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0102 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / payload chuẩn hợp lệ / record mục tiêu không tồn tại [CON-MGMT-0102] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với Admin / payload chuẩn hợp lệ / record mục tiêu không tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'payload chuẩn hợp lệ': {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record mục tiêu không tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/contests/999999 (bỏ qua body nếu có): trả HTTP 404 Not Found; bảng Contests, Announcements và ContestOutboxMessages không thay đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 103. CON-MGMT-0103 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / payload chuẩn hợp lệ / cờ contest không active [CON-MGMT-0103]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 103 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0103 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / payload chuẩn hợp lệ / cờ contest không active [CON-MGMT-0103] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với Admin / payload chuẩn hợp lệ / cờ contest không active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=false (và POST gửi isActive=false). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'payload chuẩn hợp lệ': {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest không active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=false (và POST gửi isActive=false). Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/contests/3001 trên 'cờ contest không active' (không phụ thuộc body mẫu 'payload chuẩn hợp lệ'): trả HTTP 200 OK, xóa nguyên tử Contest 3001 cùng entries/announcements liên quan trong SQL transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 104. CON-MGMT-0104 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / payload chuẩn hợp lệ / cờ contest active [CON-MGMT-0104]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 104 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0104 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / payload chuẩn hợp lệ / cờ contest active [CON-MGMT-0104] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với Admin / payload chuẩn hợp lệ / cờ contest active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=true (và POST gửi isActive=true). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'payload chuẩn hợp lệ': {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA contest","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=true (và POST gửi isActive=true). Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/contests/3001 trên 'cờ contest active' (không phụ thuộc body mẫu 'payload chuẩn hợp lệ'): trả HTTP 200 OK, xóa nguyên tử Contest 3001 cùng entries/announcements liên quan trong SQL transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 105. CON-MGMT-0105 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / thiếu trường title trong body / record tồn tại [CON-MGMT-0105]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 105 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0105 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / thiếu trường title trong body / record tồn tại [CON-MGMT-0105] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với Admin / thiếu trường title trong body / record tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại trong DB, isActive=true. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'thiếu trường title trong body': {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 tồn tại trong DB, isActive=true. Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/contests/3001 trên 'record tồn tại' (không phụ thuộc body mẫu 'thiếu trường title trong body'): trả HTTP 200 OK, xóa nguyên tử Contest 3001 cùng entries/announcements liên quan trong SQL transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 106. CON-MGMT-0106 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / thiếu trường title trong body / record mục tiêu không tồn tại [CON-MGMT-0106]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 106 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0106 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / thiếu trường title trong body / record mục tiêu không tồn tại [CON-MGMT-0106] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với Admin / thiếu trường title trong body / record mục tiêu không tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'thiếu trường title trong body': {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record mục tiêu không tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/contests/999999 (bỏ qua body nếu có): trả HTTP 404 Not Found; bảng Contests, Announcements và ContestOutboxMessages không thay đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 107. CON-MGMT-0107 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / thiếu trường title trong body / cờ contest không active [CON-MGMT-0107]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 107 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0107 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / thiếu trường title trong body / cờ contest không active [CON-MGMT-0107] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với Admin / thiếu trường title trong body / cờ contest không active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=false (và POST gửi isActive=false). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'thiếu trường title trong body': {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest không active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=false (và POST gửi isActive=false). Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/contests/3001 trên 'cờ contest không active' (không phụ thuộc body mẫu 'thiếu trường title trong body'): trả HTTP 200 OK, xóa nguyên tử Contest 3001 cùng entries/announcements liên quan trong SQL transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 108. CON-MGMT-0108 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / thiếu trường title trong body / cờ contest active [CON-MGMT-0108]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 108 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0108 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / thiếu trường title trong body / cờ contest active [CON-MGMT-0108] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với Admin / thiếu trường title trong body / cờ contest active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=true (và POST gửi isActive=true). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'thiếu trường title trong body': {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=true (và POST gửi isActive=true). Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/contests/3001 trên 'cờ contest active' (không phụ thuộc body mẫu 'thiếu trường title trong body'): trả HTTP 200 OK, xóa nguyên tử Contest 3001 cùng entries/announcements liên quan trong SQL transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 109. CON-MGMT-0109 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / record tồn tại [CON-MGMT-0109]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 109 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0109 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / record tồn tại [CON-MGMT-0109] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / record tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại trong DB, isActive=true. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'contestType ngoài tập RECIPE/TIP ('SOUP')': {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 tồn tại trong DB, isActive=true. Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/contests/3001 trên 'record tồn tại' (không phụ thuộc body mẫu 'contestType ngoài tập RECIPE/TIP ('SOUP')'): trả HTTP 200 OK, xóa nguyên tử Contest 3001 cùng entries/announcements liên quan trong SQL transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 110. CON-MGMT-0110 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / record mục tiêu không tồn tại [CON-MGMT-0110]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 110 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0110 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / record mục tiêu không tồn tại [CON-MGMT-0110] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / record mục tiêu không tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'contestType ngoài tập RECIPE/TIP ('SOUP')': {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record mục tiêu không tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/contests/999999 (bỏ qua body nếu có): trả HTTP 404 Not Found; bảng Contests, Announcements và ContestOutboxMessages không thay đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 111. CON-MGMT-0111 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest không active [CON-MGMT-0111]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 111 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0111 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest không active [CON-MGMT-0111] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest không active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=false (và POST gửi isActive=false). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'contestType ngoài tập RECIPE/TIP ('SOUP')': {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest không active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=false (và POST gửi isActive=false). Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/contests/3001 trên 'cờ contest không active' (không phụ thuộc body mẫu 'contestType ngoài tập RECIPE/TIP ('SOUP')'): trả HTTP 200 OK, xóa nguyên tử Contest 3001 cùng entries/announcements liên quan trong SQL transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 112. CON-MGMT-0112 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest active [CON-MGMT-0112]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 112 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0112 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest active [CON-MGMT-0112] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với Admin / contestType ngoài tập RECIPE/TIP ('SOUP') / cờ contest active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=true (và POST gửi isActive=true). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'contestType ngoài tập RECIPE/TIP ('SOUP')': {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA","description":"rules","contestType":"SOUP","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=true (và POST gửi isActive=true). Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/contests/3001 trên 'cờ contest active' (không phụ thuộc body mẫu 'contestType ngoài tập RECIPE/TIP ('SOUP')'): trả HTTP 200 OK, xóa nguyên tử Contest 3001 cùng entries/announcements liên quan trong SQL transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 113. CON-MGMT-0113 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / EndDate không sau StartDate / record tồn tại [CON-MGMT-0113]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 113 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0113 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / EndDate không sau StartDate / record tồn tại [CON-MGMT-0113] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với Admin / EndDate không sau StartDate / record tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại trong DB, isActive=true. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'EndDate không sau StartDate': {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 tồn tại trong DB, isActive=true. Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/contests/3001 trên 'record tồn tại' (không phụ thuộc body mẫu 'EndDate không sau StartDate'): trả HTTP 200 OK, xóa nguyên tử Contest 3001 cùng entries/announcements liên quan trong SQL transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 114. CON-MGMT-0114 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / EndDate không sau StartDate / record mục tiêu không tồn tại [CON-MGMT-0114]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 114 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0114 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / EndDate không sau StartDate / record mục tiêu không tồn tại [CON-MGMT-0114] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với Admin / EndDate không sau StartDate / record mục tiêu không tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'EndDate không sau StartDate': {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record mục tiêu không tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/contests/999999 (bỏ qua body nếu có): trả HTTP 404 Not Found; bảng Contests, Announcements và ContestOutboxMessages không thay đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 115. CON-MGMT-0115 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / EndDate không sau StartDate / cờ contest không active [CON-MGMT-0115]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 115 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0115 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / EndDate không sau StartDate / cờ contest không active [CON-MGMT-0115] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với Admin / EndDate không sau StartDate / cờ contest không active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=false (và POST gửi isActive=false). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'EndDate không sau StartDate': {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest không active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=false (và POST gửi isActive=false). Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/contests/3001 trên 'cờ contest không active' (không phụ thuộc body mẫu 'EndDate không sau StartDate'): trả HTTP 200 OK, xóa nguyên tử Contest 3001 cùng entries/announcements liên quan trong SQL transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 116. CON-MGMT-0116 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / EndDate không sau StartDate / cờ contest active [CON-MGMT-0116]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 116 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0116 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / EndDate không sau StartDate / cờ contest active [CON-MGMT-0116] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với Admin / EndDate không sau StartDate / cờ contest active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=true (và POST gửi isActive=true). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'EndDate không sau StartDate': {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA","description":"rules","contestType":"RECIPE","startDate":"2030-01-08T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=true (và POST gửi isActive=true). Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/contests/3001 trên 'cờ contest active' (không phụ thuộc body mẫu 'EndDate không sau StartDate'): trả HTTP 200 OK, xóa nguyên tử Contest 3001 cùng entries/announcements liên quan trong SQL transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 117. CON-MGMT-0117 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / tiêu đề có khoảng trắng hai đầu / record tồn tại [CON-MGMT-0117]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 117 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0117 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / tiêu đề có khoảng trắng hai đầu / record tồn tại [CON-MGMT-0117] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với Admin / tiêu đề có khoảng trắng hai đầu / record tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại trong DB, isActive=true. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'tiêu đề có khoảng trắng hai đầu': {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 tồn tại trong DB, isActive=true. Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/contests/3001 trên 'record tồn tại' (không phụ thuộc body mẫu 'tiêu đề có khoảng trắng hai đầu'): trả HTTP 200 OK, xóa nguyên tử Contest 3001 cùng entries/announcements liên quan trong SQL transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 118. CON-MGMT-0118 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / tiêu đề có khoảng trắng hai đầu / record mục tiêu không tồn tại [CON-MGMT-0118]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 118 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0118 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / tiêu đề có khoảng trắng hai đầu / record mục tiêu không tồn tại [CON-MGMT-0118] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với Admin / tiêu đề có khoảng trắng hai đầu / record mục tiêu không tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'tiêu đề có khoảng trắng hai đầu': {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'record mục tiêu không tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId trên URL DELETE là 999999 (không có trong DB); POST dùng isActive=true. Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/contests/999999 (bỏ qua body nếu có): trả HTTP 404 Not Found; bảng Contests, Announcements và ContestOutboxMessages không thay đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 119. CON-MGMT-0119 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / tiêu đề có khoảng trắng hai đầu / cờ contest không active [CON-MGMT-0119]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 119 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0119 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / tiêu đề có khoảng trắng hai đầu / cờ contest không active [CON-MGMT-0119] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với Admin / tiêu đề có khoảng trắng hai đầu / cờ contest không active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=false (và POST gửi isActive=false). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'tiêu đề có khoảng trắng hai đầu': {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest không active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=false (và POST gửi isActive=false). Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/contests/3001 trên 'cờ contest không active' (không phụ thuộc body mẫu 'tiêu đề có khoảng trắng hai đầu'): trả HTTP 200 OK, xóa nguyên tử Contest 3001 cùng entries/announcements liên quan trong SQL transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 120. CON-MGMT-0120 — Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / tiêu đề có khoảng trắng hai đầu / cờ contest active [CON-MGMT-0120]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 120 |
| 2 | **ID/Mã kiểm thử** | CON-MGMT-0120 |
| 3 | **Tên kiểm thử** | Tạo/xóa contest và kiểm soát quyền Admin [DELETE /api/contests/3001] — Admin / tiêu đề có khoảng trắng hai đầu / cờ contest active [CON-MGMT-0120] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Tạo/xóa contest và kiểm soát quyền Admin tại DELETE /api/contests/3001 với Admin / tiêu đề có khoảng trắng hai đầu / cờ contest active. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có IsActive=true (và POST gửi isActive=true). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/contests/3001 với vector 'tiêu đề có khoảng trắng hai đầu': {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'cờ contest active'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"  QA contest  ","description":"rules","contestType":"RECIPE","startDate":"2030-01-01T00:00:00Z","endDate":"2030-01-08T00:00:00Z"}. Fixture/precondition: ContestId=3001 có IsActive=true (và POST gửi isActive=true). Route/action: DELETE /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/contests/3001 trên 'cờ contest active' (không phụ thuộc body mẫu 'tiêu đề có khoảng trắng hai đầu'): trả HTTP 200 OK, xóa nguyên tử Contest 3001 cùng entries/announcements liên quan trong SQL transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.CreateContestAsync/DeleteContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |
