# CON-WINNER — Chọn winner và announcement

- **Service / Thư mục:** `05-contest` — Contest - Announcement
- **Mã nguồn đối chiếu:** `services/contest/`
- **Tổng số test case:** **150** (`Critical`: 150 · `Major`: 0 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `CON-WINNER-0001` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / contest và entry liên kết đúng [CON-WINNER-0001] | Critical | Untested |
| 2 | `CON-WINNER-0002` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / entry thuộc contest khác [CON-WINNER-0002] | Critical | Untested |
| 3 | `CON-WINNER-0003` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / đã có announcement cho winner này [CON-WINNER-0003] | Critical | Untested |
| 4 | `CON-WINNER-0004` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / contest chưa có entry nào [CON-WINNER-0004] | Critical | Untested |
| 5 | `CON-WINNER-0005` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0005] | Critical | Untested |
| 6 | `CON-WINNER-0006` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / thiếu trường title trong body / contest và entry liên kết đúng [CON-WINNER-0006] | Critical | Untested |
| 7 | `CON-WINNER-0007` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / thiếu trường title trong body / entry thuộc contest khác [CON-WINNER-0007] | Critical | Untested |
| 8 | `CON-WINNER-0008` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / thiếu trường title trong body / đã có announcement cho winner này [CON-WINNER-0008] | Critical | Untested |
| 9 | `CON-WINNER-0009` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / thiếu trường title trong body / contest chưa có entry nào [CON-WINNER-0009] | Critical | Untested |
| 10 | `CON-WINNER-0010` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / thiếu trường title trong body / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0010] | Critical | Untested |
| 11 | `CON-WINNER-0011` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / contest và entry liên kết đúng [CON-WINNER-0011] | Critical | Untested |
| 12 | `CON-WINNER-0012` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / entry thuộc contest khác [CON-WINNER-0012] | Critical | Untested |
| 13 | `CON-WINNER-0013` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / đã có announcement cho winner này [CON-WINNER-0013] | Critical | Untested |
| 14 | `CON-WINNER-0014` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / contest chưa có entry nào [CON-WINNER-0014] | Critical | Untested |
| 15 | `CON-WINNER-0015` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0015] | Critical | Untested |
| 16 | `CON-WINNER-0016` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / contest và entry liên kết đúng [CON-WINNER-0016] | Critical | Untested |
| 17 | `CON-WINNER-0017` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / entry thuộc contest khác [CON-WINNER-0017] | Critical | Untested |
| 18 | `CON-WINNER-0018` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / đã có announcement cho winner này [CON-WINNER-0018] | Critical | Untested |
| 19 | `CON-WINNER-0019` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / contest chưa có entry nào [CON-WINNER-0019] | Critical | Untested |
| 20 | `CON-WINNER-0020` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0020] | Critical | Untested |
| 21 | `CON-WINNER-0021` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest và entry liên kết đúng [CON-WINNER-0021] | Critical | Untested |
| 22 | `CON-WINNER-0022` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / entry thuộc contest khác [CON-WINNER-0022] | Critical | Untested |
| 23 | `CON-WINNER-0023` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / đã có announcement cho winner này [CON-WINNER-0023] | Critical | Untested |
| 24 | `CON-WINNER-0024` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest chưa có entry nào [CON-WINNER-0024] | Critical | Untested |
| 25 | `CON-WINNER-0025` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0025] | Critical | Untested |
| 26 | `CON-WINNER-0026` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / dữ liệu chuẩn hợp lệ / contest và entry liên kết đúng [CON-WINNER-0026] | Critical | Untested |
| 27 | `CON-WINNER-0027` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / dữ liệu chuẩn hợp lệ / entry thuộc contest khác [CON-WINNER-0027] | Critical | Untested |
| 28 | `CON-WINNER-0028` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / dữ liệu chuẩn hợp lệ / đã có announcement cho winner này [CON-WINNER-0028] | Critical | Untested |
| 29 | `CON-WINNER-0029` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / dữ liệu chuẩn hợp lệ / contest chưa có entry nào [CON-WINNER-0029] | Critical | Untested |
| 30 | `CON-WINNER-0030` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / dữ liệu chuẩn hợp lệ / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0030] | Critical | Untested |
| 31 | `CON-WINNER-0031` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / thiếu trường title trong body / contest và entry liên kết đúng [CON-WINNER-0031] | Critical | Untested |
| 32 | `CON-WINNER-0032` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / thiếu trường title trong body / entry thuộc contest khác [CON-WINNER-0032] | Critical | Untested |
| 33 | `CON-WINNER-0033` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / thiếu trường title trong body / đã có announcement cho winner này [CON-WINNER-0033] | Critical | Untested |
| 34 | `CON-WINNER-0034` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / thiếu trường title trong body / contest chưa có entry nào [CON-WINNER-0034] | Critical | Untested |
| 35 | `CON-WINNER-0035` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / thiếu trường title trong body / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0035] | Critical | Untested |
| 36 | `CON-WINNER-0036` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / tham chiếu entry không tồn tại (999999) / contest và entry liên kết đúng [CON-WINNER-0036] | Critical | Untested |
| 37 | `CON-WINNER-0037` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / tham chiếu entry không tồn tại (999999) / entry thuộc contest khác [CON-WINNER-0037] | Critical | Untested |
| 38 | `CON-WINNER-0038` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / tham chiếu entry không tồn tại (999999) / đã có announcement cho winner này [CON-WINNER-0038] | Critical | Untested |
| 39 | `CON-WINNER-0039` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / tham chiếu entry không tồn tại (999999) / contest chưa có entry nào [CON-WINNER-0039] | Critical | Untested |
| 40 | `CON-WINNER-0040` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / tham chiếu entry không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0040] | Critical | Untested |
| 41 | `CON-WINNER-0041` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / tham chiếu announcement không tồn tại (999999) / contest và entry liên kết đúng [CON-WINNER-0041] | Critical | Untested |
| 42 | `CON-WINNER-0042` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / tham chiếu announcement không tồn tại (999999) / entry thuộc contest khác [CON-WINNER-0042] | Critical | Untested |
| 43 | `CON-WINNER-0043` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / tham chiếu announcement không tồn tại (999999) / đã có announcement cho winner này [CON-WINNER-0043] | Critical | Untested |
| 44 | `CON-WINNER-0044` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / tham chiếu announcement không tồn tại (999999) / contest chưa có entry nào [CON-WINNER-0044] | Critical | Untested |
| 45 | `CON-WINNER-0045` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / tham chiếu announcement không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0045] | Critical | Untested |
| 46 | `CON-WINNER-0046` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest và entry liên kết đúng [CON-WINNER-0046] | Critical | Untested |
| 47 | `CON-WINNER-0047` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / entry thuộc contest khác [CON-WINNER-0047] | Critical | Untested |
| 48 | `CON-WINNER-0048` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / đã có announcement cho winner này [CON-WINNER-0048] | Critical | Untested |
| 49 | `CON-WINNER-0049` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest chưa có entry nào [CON-WINNER-0049] | Critical | Untested |
| 50 | `CON-WINNER-0050` | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0050] | Critical | Untested |
| 51 | `CON-WINNER-0051` | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / contest và entry liên kết đúng [CON-WINNER-0051] | Critical | Untested |
| 52 | `CON-WINNER-0052` | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / entry thuộc contest khác [CON-WINNER-0052] | Critical | Untested |
| 53 | `CON-WINNER-0053` | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / đã có announcement cho winner này [CON-WINNER-0053] | Critical | Untested |
| 54 | `CON-WINNER-0054` | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / contest chưa có entry nào [CON-WINNER-0054] | Critical | Untested |
| 55 | `CON-WINNER-0055` | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0055] | Critical | Untested |
| 56 | `CON-WINNER-0056` | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / thiếu trường title trong body / contest và entry liên kết đúng [CON-WINNER-0056] | Critical | Untested |
| 57 | `CON-WINNER-0057` | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / thiếu trường title trong body / entry thuộc contest khác [CON-WINNER-0057] | Critical | Untested |
| 58 | `CON-WINNER-0058` | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / thiếu trường title trong body / đã có announcement cho winner này [CON-WINNER-0058] | Critical | Untested |
| 59 | `CON-WINNER-0059` | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / thiếu trường title trong body / contest chưa có entry nào [CON-WINNER-0059] | Critical | Untested |
| 60 | `CON-WINNER-0060` | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / thiếu trường title trong body / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0060] | Critical | Untested |
| 61 | `CON-WINNER-0061` | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / contest và entry liên kết đúng [CON-WINNER-0061] | Critical | Untested |
| 62 | `CON-WINNER-0062` | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / entry thuộc contest khác [CON-WINNER-0062] | Critical | Untested |
| 63 | `CON-WINNER-0063` | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / đã có announcement cho winner này [CON-WINNER-0063] | Critical | Untested |
| 64 | `CON-WINNER-0064` | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / contest chưa có entry nào [CON-WINNER-0064] | Critical | Untested |
| 65 | `CON-WINNER-0065` | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0065] | Critical | Untested |
| 66 | `CON-WINNER-0066` | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / contest và entry liên kết đúng [CON-WINNER-0066] | Critical | Untested |
| 67 | `CON-WINNER-0067` | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / entry thuộc contest khác [CON-WINNER-0067] | Critical | Untested |
| 68 | `CON-WINNER-0068` | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / đã có announcement cho winner này [CON-WINNER-0068] | Critical | Untested |
| 69 | `CON-WINNER-0069` | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / contest chưa có entry nào [CON-WINNER-0069] | Critical | Untested |
| 70 | `CON-WINNER-0070` | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0070] | Critical | Untested |
| 71 | `CON-WINNER-0071` | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest và entry liên kết đúng [CON-WINNER-0071] | Critical | Untested |
| 72 | `CON-WINNER-0072` | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / entry thuộc contest khác [CON-WINNER-0072] | Critical | Untested |
| 73 | `CON-WINNER-0073` | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / đã có announcement cho winner này [CON-WINNER-0073] | Critical | Untested |
| 74 | `CON-WINNER-0074` | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest chưa có entry nào [CON-WINNER-0074] | Critical | Untested |
| 75 | `CON-WINNER-0075` | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0075] | Critical | Untested |
| 76 | `CON-WINNER-0076` | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / dữ liệu chuẩn hợp lệ / contest và entry liên kết đúng [CON-WINNER-0076] | Critical | Untested |
| 77 | `CON-WINNER-0077` | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / dữ liệu chuẩn hợp lệ / entry thuộc contest khác [CON-WINNER-0077] | Critical | Untested |
| 78 | `CON-WINNER-0078` | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / dữ liệu chuẩn hợp lệ / đã có announcement cho winner này [CON-WINNER-0078] | Critical | Untested |
| 79 | `CON-WINNER-0079` | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / dữ liệu chuẩn hợp lệ / contest chưa có entry nào [CON-WINNER-0079] | Critical | Untested |
| 80 | `CON-WINNER-0080` | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / dữ liệu chuẩn hợp lệ / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0080] | Critical | Untested |
| 81 | `CON-WINNER-0081` | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / thiếu trường title trong body / contest và entry liên kết đúng [CON-WINNER-0081] | Critical | Untested |
| 82 | `CON-WINNER-0082` | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / thiếu trường title trong body / entry thuộc contest khác [CON-WINNER-0082] | Critical | Untested |
| 83 | `CON-WINNER-0083` | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / thiếu trường title trong body / đã có announcement cho winner này [CON-WINNER-0083] | Critical | Untested |
| 84 | `CON-WINNER-0084` | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / thiếu trường title trong body / contest chưa có entry nào [CON-WINNER-0084] | Critical | Untested |
| 85 | `CON-WINNER-0085` | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / thiếu trường title trong body / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0085] | Critical | Untested |
| 86 | `CON-WINNER-0086` | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / tham chiếu entry không tồn tại (999999) / contest và entry liên kết đúng [CON-WINNER-0086] | Critical | Untested |
| 87 | `CON-WINNER-0087` | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / tham chiếu entry không tồn tại (999999) / entry thuộc contest khác [CON-WINNER-0087] | Critical | Untested |
| 88 | `CON-WINNER-0088` | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / tham chiếu entry không tồn tại (999999) / đã có announcement cho winner này [CON-WINNER-0088] | Critical | Untested |
| 89 | `CON-WINNER-0089` | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / tham chiếu entry không tồn tại (999999) / contest chưa có entry nào [CON-WINNER-0089] | Critical | Untested |
| 90 | `CON-WINNER-0090` | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / tham chiếu entry không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0090] | Critical | Untested |
| 91 | `CON-WINNER-0091` | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / tham chiếu announcement không tồn tại (999999) / contest và entry liên kết đúng [CON-WINNER-0091] | Critical | Untested |
| 92 | `CON-WINNER-0092` | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / tham chiếu announcement không tồn tại (999999) / entry thuộc contest khác [CON-WINNER-0092] | Critical | Untested |
| 93 | `CON-WINNER-0093` | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / tham chiếu announcement không tồn tại (999999) / đã có announcement cho winner này [CON-WINNER-0093] | Critical | Untested |
| 94 | `CON-WINNER-0094` | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / tham chiếu announcement không tồn tại (999999) / contest chưa có entry nào [CON-WINNER-0094] | Critical | Untested |
| 95 | `CON-WINNER-0095` | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / tham chiếu announcement không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0095] | Critical | Untested |
| 96 | `CON-WINNER-0096` | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest và entry liên kết đúng [CON-WINNER-0096] | Critical | Untested |
| 97 | `CON-WINNER-0097` | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / entry thuộc contest khác [CON-WINNER-0097] | Critical | Untested |
| 98 | `CON-WINNER-0098` | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / đã có announcement cho winner này [CON-WINNER-0098] | Critical | Untested |
| 99 | `CON-WINNER-0099` | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest chưa có entry nào [CON-WINNER-0099] | Critical | Untested |
| 100 | `CON-WINNER-0100` | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0100] | Critical | Untested |
| 101 | `CON-WINNER-0101` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / contest và entry liên kết đúng [CON-WINNER-0101] | Critical | Untested |
| 102 | `CON-WINNER-0102` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / entry thuộc contest khác [CON-WINNER-0102] | Critical | Untested |
| 103 | `CON-WINNER-0103` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / đã có announcement cho winner này [CON-WINNER-0103] | Critical | Untested |
| 104 | `CON-WINNER-0104` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / contest chưa có entry nào [CON-WINNER-0104] | Critical | Untested |
| 105 | `CON-WINNER-0105` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0105] | Critical | Untested |
| 106 | `CON-WINNER-0106` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / thiếu trường title trong body / contest và entry liên kết đúng [CON-WINNER-0106] | Critical | Untested |
| 107 | `CON-WINNER-0107` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / thiếu trường title trong body / entry thuộc contest khác [CON-WINNER-0107] | Critical | Untested |
| 108 | `CON-WINNER-0108` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / thiếu trường title trong body / đã có announcement cho winner này [CON-WINNER-0108] | Critical | Untested |
| 109 | `CON-WINNER-0109` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / thiếu trường title trong body / contest chưa có entry nào [CON-WINNER-0109] | Critical | Untested |
| 110 | `CON-WINNER-0110` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / thiếu trường title trong body / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0110] | Critical | Untested |
| 111 | `CON-WINNER-0111` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / contest và entry liên kết đúng [CON-WINNER-0111] | Critical | Untested |
| 112 | `CON-WINNER-0112` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / entry thuộc contest khác [CON-WINNER-0112] | Critical | Untested |
| 113 | `CON-WINNER-0113` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / đã có announcement cho winner này [CON-WINNER-0113] | Critical | Untested |
| 114 | `CON-WINNER-0114` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / contest chưa có entry nào [CON-WINNER-0114] | Critical | Untested |
| 115 | `CON-WINNER-0115` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0115] | Critical | Untested |
| 116 | `CON-WINNER-0116` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / contest và entry liên kết đúng [CON-WINNER-0116] | Critical | Untested |
| 117 | `CON-WINNER-0117` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / entry thuộc contest khác [CON-WINNER-0117] | Critical | Untested |
| 118 | `CON-WINNER-0118` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / đã có announcement cho winner này [CON-WINNER-0118] | Critical | Untested |
| 119 | `CON-WINNER-0119` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / contest chưa có entry nào [CON-WINNER-0119] | Critical | Untested |
| 120 | `CON-WINNER-0120` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0120] | Critical | Untested |
| 121 | `CON-WINNER-0121` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest và entry liên kết đúng [CON-WINNER-0121] | Critical | Untested |
| 122 | `CON-WINNER-0122` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / entry thuộc contest khác [CON-WINNER-0122] | Critical | Untested |
| 123 | `CON-WINNER-0123` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / đã có announcement cho winner này [CON-WINNER-0123] | Critical | Untested |
| 124 | `CON-WINNER-0124` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest chưa có entry nào [CON-WINNER-0124] | Critical | Untested |
| 125 | `CON-WINNER-0125` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0125] | Critical | Untested |
| 126 | `CON-WINNER-0126` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / dữ liệu chuẩn hợp lệ / contest và entry liên kết đúng [CON-WINNER-0126] | Critical | Untested |
| 127 | `CON-WINNER-0127` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / dữ liệu chuẩn hợp lệ / entry thuộc contest khác [CON-WINNER-0127] | Critical | Untested |
| 128 | `CON-WINNER-0128` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / dữ liệu chuẩn hợp lệ / đã có announcement cho winner này [CON-WINNER-0128] | Critical | Untested |
| 129 | `CON-WINNER-0129` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / dữ liệu chuẩn hợp lệ / contest chưa có entry nào [CON-WINNER-0129] | Critical | Untested |
| 130 | `CON-WINNER-0130` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / dữ liệu chuẩn hợp lệ / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0130] | Critical | Untested |
| 131 | `CON-WINNER-0131` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / thiếu trường title trong body / contest và entry liên kết đúng [CON-WINNER-0131] | Critical | Untested |
| 132 | `CON-WINNER-0132` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / thiếu trường title trong body / entry thuộc contest khác [CON-WINNER-0132] | Critical | Untested |
| 133 | `CON-WINNER-0133` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / thiếu trường title trong body / đã có announcement cho winner này [CON-WINNER-0133] | Critical | Untested |
| 134 | `CON-WINNER-0134` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / thiếu trường title trong body / contest chưa có entry nào [CON-WINNER-0134] | Critical | Untested |
| 135 | `CON-WINNER-0135` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / thiếu trường title trong body / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0135] | Critical | Untested |
| 136 | `CON-WINNER-0136` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / tham chiếu entry không tồn tại (999999) / contest và entry liên kết đúng [CON-WINNER-0136] | Critical | Untested |
| 137 | `CON-WINNER-0137` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / tham chiếu entry không tồn tại (999999) / entry thuộc contest khác [CON-WINNER-0137] | Critical | Untested |
| 138 | `CON-WINNER-0138` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / tham chiếu entry không tồn tại (999999) / đã có announcement cho winner này [CON-WINNER-0138] | Critical | Untested |
| 139 | `CON-WINNER-0139` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / tham chiếu entry không tồn tại (999999) / contest chưa có entry nào [CON-WINNER-0139] | Critical | Untested |
| 140 | `CON-WINNER-0140` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / tham chiếu entry không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0140] | Critical | Untested |
| 141 | `CON-WINNER-0141` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / tham chiếu announcement không tồn tại (999999) / contest và entry liên kết đúng [CON-WINNER-0141] | Critical | Untested |
| 142 | `CON-WINNER-0142` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / tham chiếu announcement không tồn tại (999999) / entry thuộc contest khác [CON-WINNER-0142] | Critical | Untested |
| 143 | `CON-WINNER-0143` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / tham chiếu announcement không tồn tại (999999) / đã có announcement cho winner này [CON-WINNER-0143] | Critical | Untested |
| 144 | `CON-WINNER-0144` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / tham chiếu announcement không tồn tại (999999) / contest chưa có entry nào [CON-WINNER-0144] | Critical | Untested |
| 145 | `CON-WINNER-0145` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / tham chiếu announcement không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0145] | Critical | Untested |
| 146 | `CON-WINNER-0146` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest và entry liên kết đúng [CON-WINNER-0146] | Critical | Untested |
| 147 | `CON-WINNER-0147` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / entry thuộc contest khác [CON-WINNER-0147] | Critical | Untested |
| 148 | `CON-WINNER-0148` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / đã có announcement cho winner này [CON-WINNER-0148] | Critical | Untested |
| 149 | `CON-WINNER-0149` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest chưa có entry nào [CON-WINNER-0149] | Critical | Untested |
| 150 | `CON-WINNER-0150` | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0150] | Critical | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. CON-WINNER-0001 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / contest và entry liên kết đúng [CON-WINNER-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0001 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / contest và entry liên kết đúng [CON-WINNER-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Member không có quyền Admin / dữ liệu chuẩn hợp lệ / contest và entry liên kết đúng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'dữ liệu chuẩn hợp lệ': {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest và entry liên kết đúng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. Fixture/precondition: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 2. CON-WINNER-0002 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / entry thuộc contest khác [CON-WINNER-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0002 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / entry thuộc contest khác [CON-WINNER-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Member không có quyền Admin / dữ liệu chuẩn hợp lệ / entry thuộc contest khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'dữ liệu chuẩn hợp lệ': {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry thuộc contest khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. Fixture/precondition: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 3. CON-WINNER-0003 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / đã có announcement cho winner này [CON-WINNER-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0003 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / đã có announcement cho winner này [CON-WINNER-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Member không có quyền Admin / dữ liệu chuẩn hợp lệ / đã có announcement cho winner này. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'dữ liệu chuẩn hợp lệ': {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đã có announcement cho winner này'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. Fixture/precondition: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 4. CON-WINNER-0004 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / contest chưa có entry nào [CON-WINNER-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0004 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / contest chưa có entry nào [CON-WINNER-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Member không có quyền Admin / dữ liệu chuẩn hợp lệ / contest chưa có entry nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'dữ liệu chuẩn hợp lệ': {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa có entry nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. Fixture/precondition: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 5. CON-WINNER-0005 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0005 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Member không có quyền Admin / dữ liệu chuẩn hợp lệ / nhiều bản tin độc lập cùng tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'dữ liệu chuẩn hợp lệ': {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'nhiều bản tin độc lập cùng tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. Fixture/precondition: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 6. CON-WINNER-0006 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / thiếu trường title trong body / contest và entry liên kết đúng [CON-WINNER-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0006 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / thiếu trường title trong body / contest và entry liên kết đúng [CON-WINNER-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Member không có quyền Admin / thiếu trường title trong body / contest và entry liên kết đúng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'thiếu trường title trong body': {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest và entry liên kết đúng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. Fixture/precondition: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 7. CON-WINNER-0007 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / thiếu trường title trong body / entry thuộc contest khác [CON-WINNER-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0007 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / thiếu trường title trong body / entry thuộc contest khác [CON-WINNER-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Member không có quyền Admin / thiếu trường title trong body / entry thuộc contest khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'thiếu trường title trong body': {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry thuộc contest khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. Fixture/precondition: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 8. CON-WINNER-0008 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / thiếu trường title trong body / đã có announcement cho winner này [CON-WINNER-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0008 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / thiếu trường title trong body / đã có announcement cho winner này [CON-WINNER-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Member không có quyền Admin / thiếu trường title trong body / đã có announcement cho winner này. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'thiếu trường title trong body': {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đã có announcement cho winner này'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. Fixture/precondition: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 9. CON-WINNER-0009 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / thiếu trường title trong body / contest chưa có entry nào [CON-WINNER-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0009 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / thiếu trường title trong body / contest chưa có entry nào [CON-WINNER-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Member không có quyền Admin / thiếu trường title trong body / contest chưa có entry nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'thiếu trường title trong body': {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa có entry nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. Fixture/precondition: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 10. CON-WINNER-0010 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / thiếu trường title trong body / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0010 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / thiếu trường title trong body / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Member không có quyền Admin / thiếu trường title trong body / nhiều bản tin độc lập cùng tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'thiếu trường title trong body': {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'nhiều bản tin độc lập cùng tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. Fixture/precondition: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 11. CON-WINNER-0011 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / contest và entry liên kết đúng [CON-WINNER-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0011 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / contest và entry liên kết đúng [CON-WINNER-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / contest và entry liên kết đúng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'tham chiếu entry không tồn tại (999999)': PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest và entry liên kết đúng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. Fixture/precondition: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 12. CON-WINNER-0012 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / entry thuộc contest khác [CON-WINNER-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0012 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / entry thuộc contest khác [CON-WINNER-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / entry thuộc contest khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'tham chiếu entry không tồn tại (999999)': PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry thuộc contest khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. Fixture/precondition: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 13. CON-WINNER-0013 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / đã có announcement cho winner này [CON-WINNER-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0013 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / đã có announcement cho winner này [CON-WINNER-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / đã có announcement cho winner này. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'tham chiếu entry không tồn tại (999999)': PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đã có announcement cho winner này'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. Fixture/precondition: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 14. CON-WINNER-0014 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / contest chưa có entry nào [CON-WINNER-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0014 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / contest chưa có entry nào [CON-WINNER-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / contest chưa có entry nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'tham chiếu entry không tồn tại (999999)': PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa có entry nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. Fixture/precondition: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 15. CON-WINNER-0015 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0015 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'tham chiếu entry không tồn tại (999999)': PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'nhiều bản tin độc lập cùng tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. Fixture/precondition: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 16. CON-WINNER-0016 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / contest và entry liên kết đúng [CON-WINNER-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0016 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / contest và entry liên kết đúng [CON-WINNER-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / contest và entry liên kết đúng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'tham chiếu announcement không tồn tại (999999)': DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest và entry liên kết đúng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). Fixture/precondition: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 17. CON-WINNER-0017 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / entry thuộc contest khác [CON-WINNER-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0017 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / entry thuộc contest khác [CON-WINNER-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / entry thuộc contest khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'tham chiếu announcement không tồn tại (999999)': DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry thuộc contest khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). Fixture/precondition: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 18. CON-WINNER-0018 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / đã có announcement cho winner này [CON-WINNER-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0018 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / đã có announcement cho winner này [CON-WINNER-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / đã có announcement cho winner này. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'tham chiếu announcement không tồn tại (999999)': DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đã có announcement cho winner này'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). Fixture/precondition: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 19. CON-WINNER-0019 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / contest chưa có entry nào [CON-WINNER-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0019 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / contest chưa có entry nào [CON-WINNER-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / contest chưa có entry nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'tham chiếu announcement không tồn tại (999999)': DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa có entry nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). Fixture/precondition: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 20. CON-WINNER-0020 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0020 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'tham chiếu announcement không tồn tại (999999)': DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'nhiều bản tin độc lập cùng tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). Fixture/precondition: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 21. CON-WINNER-0021 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest và entry liên kết đúng [CON-WINNER-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0021 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest và entry liên kết đúng [CON-WINNER-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest và entry liên kết đúng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'nội dung chứa chuỗi script/URL nguy hiểm': {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest và entry liên kết đúng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. Fixture/precondition: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 22. CON-WINNER-0022 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / entry thuộc contest khác [CON-WINNER-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0022 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / entry thuộc contest khác [CON-WINNER-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / entry thuộc contest khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'nội dung chứa chuỗi script/URL nguy hiểm': {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry thuộc contest khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. Fixture/precondition: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 23. CON-WINNER-0023 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / đã có announcement cho winner này [CON-WINNER-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0023 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / đã có announcement cho winner này [CON-WINNER-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / đã có announcement cho winner này. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'nội dung chứa chuỗi script/URL nguy hiểm': {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đã có announcement cho winner này'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. Fixture/precondition: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 24. CON-WINNER-0024 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest chưa có entry nào [CON-WINNER-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0024 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest chưa có entry nào [CON-WINNER-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest chưa có entry nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'nội dung chứa chuỗi script/URL nguy hiểm': {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa có entry nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. Fixture/precondition: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 25. CON-WINNER-0025 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0025 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / nhiều bản tin độc lập cùng tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'nội dung chứa chuỗi script/URL nguy hiểm': {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'nhiều bản tin độc lập cùng tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. Fixture/precondition: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 26. CON-WINNER-0026 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / dữ liệu chuẩn hợp lệ / contest và entry liên kết đúng [CON-WINNER-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0026 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / dữ liệu chuẩn hợp lệ / contest và entry liên kết đúng [CON-WINNER-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Admin / dữ liệu chuẩn hợp lệ / contest và entry liên kết đúng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'dữ liệu chuẩn hợp lệ': {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest và entry liên kết đúng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. Fixture/precondition: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | Admin gọi PUT /api/contests/entries/4001/winner ('contest và entry liên kết đúng'): trả HTTP 200 OK, đánh dấu entry.IsWinner=true, đóng contest.IsActive=false, tạo 1 Announcement và ghi 1 Outbox contest.announced nguyên tử trong SQL transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 27. CON-WINNER-0027 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / dữ liệu chuẩn hợp lệ / entry thuộc contest khác [CON-WINNER-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0027 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / dữ liệu chuẩn hợp lệ / entry thuộc contest khác [CON-WINNER-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Admin / dữ liệu chuẩn hợp lệ / entry thuộc contest khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'dữ liệu chuẩn hợp lệ': {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry thuộc contest khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. Fixture/precondition: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | Admin gọi PUT /api/contests/entries/4001/winner ('entry thuộc contest khác'): trả HTTP 200 OK, đánh dấu entry.IsWinner=true, đóng contest.IsActive=false, tạo 1 Announcement và ghi 1 Outbox contest.announced nguyên tử trong SQL transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 28. CON-WINNER-0028 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / dữ liệu chuẩn hợp lệ / đã có announcement cho winner này [CON-WINNER-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0028 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / dữ liệu chuẩn hợp lệ / đã có announcement cho winner này [CON-WINNER-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Admin / dữ liệu chuẩn hợp lệ / đã có announcement cho winner này. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'dữ liệu chuẩn hợp lệ': {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đã có announcement cho winner này'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. Fixture/precondition: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | Admin gọi lặp PUT /api/contests/entries/4001/winner khi đã công bố trước đó: xử lý lũy đẳng (HTTP 200/409 theo contract hiện hành), KHÔNG tạo bản ghi Announcement thứ 2 và KHÔNG nhân đôi Outbox contest.announced. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 29. CON-WINNER-0029 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / dữ liệu chuẩn hợp lệ / contest chưa có entry nào [CON-WINNER-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0029 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / dữ liệu chuẩn hợp lệ / contest chưa có entry nào [CON-WINNER-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Admin / dữ liệu chuẩn hợp lệ / contest chưa có entry nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'dữ liệu chuẩn hợp lệ': {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa có entry nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. Fixture/precondition: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | Admin gọi PUT chọn Winner cho entry không tồn tại: trả HTTP 404 Not Found; trạng thái cuộc thi, Announcements và Outbox không thay đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 30. CON-WINNER-0030 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / dữ liệu chuẩn hợp lệ / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0030 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / dữ liệu chuẩn hợp lệ / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Admin / dữ liệu chuẩn hợp lệ / nhiều bản tin độc lập cùng tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'dữ liệu chuẩn hợp lệ': {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'nhiều bản tin độc lập cùng tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. Fixture/precondition: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | Admin gọi PUT /api/contests/entries/4001/winner ('nhiều bản tin độc lập cùng tồn tại'): trả HTTP 200 OK, đánh dấu entry.IsWinner=true, đóng contest.IsActive=false, tạo 1 Announcement và ghi 1 Outbox contest.announced nguyên tử trong SQL transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 31. CON-WINNER-0031 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / thiếu trường title trong body / contest và entry liên kết đúng [CON-WINNER-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0031 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / thiếu trường title trong body / contest và entry liên kết đúng [CON-WINNER-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Admin / thiếu trường title trong body / contest và entry liên kết đúng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'thiếu trường title trong body': {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest và entry liên kết đúng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. Fixture/precondition: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | Admin gọi PUT /api/contests/entries/4001/winner ('contest và entry liên kết đúng'): trả HTTP 200 OK, đánh dấu entry.IsWinner=true, đóng contest.IsActive=false, tạo 1 Announcement và ghi 1 Outbox contest.announced nguyên tử trong SQL transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 32. CON-WINNER-0032 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / thiếu trường title trong body / entry thuộc contest khác [CON-WINNER-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0032 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / thiếu trường title trong body / entry thuộc contest khác [CON-WINNER-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Admin / thiếu trường title trong body / entry thuộc contest khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'thiếu trường title trong body': {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry thuộc contest khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. Fixture/precondition: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | Admin gọi PUT /api/contests/entries/4001/winner ('entry thuộc contest khác'): trả HTTP 200 OK, đánh dấu entry.IsWinner=true, đóng contest.IsActive=false, tạo 1 Announcement và ghi 1 Outbox contest.announced nguyên tử trong SQL transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 33. CON-WINNER-0033 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / thiếu trường title trong body / đã có announcement cho winner này [CON-WINNER-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0033 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / thiếu trường title trong body / đã có announcement cho winner này [CON-WINNER-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Admin / thiếu trường title trong body / đã có announcement cho winner này. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'thiếu trường title trong body': {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đã có announcement cho winner này'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. Fixture/precondition: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | Admin gọi lặp PUT /api/contests/entries/4001/winner khi đã công bố trước đó: xử lý lũy đẳng (HTTP 200/409 theo contract hiện hành), KHÔNG tạo bản ghi Announcement thứ 2 và KHÔNG nhân đôi Outbox contest.announced. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 34. CON-WINNER-0034 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / thiếu trường title trong body / contest chưa có entry nào [CON-WINNER-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0034 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / thiếu trường title trong body / contest chưa có entry nào [CON-WINNER-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Admin / thiếu trường title trong body / contest chưa có entry nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'thiếu trường title trong body': {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa có entry nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. Fixture/precondition: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | Admin gọi PUT chọn Winner cho entry không tồn tại: trả HTTP 404 Not Found; trạng thái cuộc thi, Announcements và Outbox không thay đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 35. CON-WINNER-0035 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / thiếu trường title trong body / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0035 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / thiếu trường title trong body / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Admin / thiếu trường title trong body / nhiều bản tin độc lập cùng tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'thiếu trường title trong body': {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'nhiều bản tin độc lập cùng tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. Fixture/precondition: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | Admin gọi PUT /api/contests/entries/4001/winner ('nhiều bản tin độc lập cùng tồn tại'): trả HTTP 200 OK, đánh dấu entry.IsWinner=true, đóng contest.IsActive=false, tạo 1 Announcement và ghi 1 Outbox contest.announced nguyên tử trong SQL transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 36. CON-WINNER-0036 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / tham chiếu entry không tồn tại (999999) / contest và entry liên kết đúng [CON-WINNER-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0036 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / tham chiếu entry không tồn tại (999999) / contest và entry liên kết đúng [CON-WINNER-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Admin / tham chiếu entry không tồn tại (999999) / contest và entry liên kết đúng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'tham chiếu entry không tồn tại (999999)': PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest và entry liên kết đúng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. Fixture/precondition: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | Admin gọi PUT chọn Winner cho entry không tồn tại: trả HTTP 404 Not Found; trạng thái cuộc thi, Announcements và Outbox không thay đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 37. CON-WINNER-0037 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / tham chiếu entry không tồn tại (999999) / entry thuộc contest khác [CON-WINNER-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0037 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / tham chiếu entry không tồn tại (999999) / entry thuộc contest khác [CON-WINNER-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Admin / tham chiếu entry không tồn tại (999999) / entry thuộc contest khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'tham chiếu entry không tồn tại (999999)': PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry thuộc contest khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. Fixture/precondition: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | Admin gọi PUT chọn Winner cho entry không tồn tại: trả HTTP 404 Not Found; trạng thái cuộc thi, Announcements và Outbox không thay đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 38. CON-WINNER-0038 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / tham chiếu entry không tồn tại (999999) / đã có announcement cho winner này [CON-WINNER-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0038 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / tham chiếu entry không tồn tại (999999) / đã có announcement cho winner này [CON-WINNER-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Admin / tham chiếu entry không tồn tại (999999) / đã có announcement cho winner này. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'tham chiếu entry không tồn tại (999999)': PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đã có announcement cho winner này'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. Fixture/precondition: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | Admin gọi PUT chọn Winner cho entry không tồn tại: trả HTTP 404 Not Found; trạng thái cuộc thi, Announcements và Outbox không thay đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 39. CON-WINNER-0039 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / tham chiếu entry không tồn tại (999999) / contest chưa có entry nào [CON-WINNER-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0039 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / tham chiếu entry không tồn tại (999999) / contest chưa có entry nào [CON-WINNER-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Admin / tham chiếu entry không tồn tại (999999) / contest chưa có entry nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'tham chiếu entry không tồn tại (999999)': PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa có entry nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. Fixture/precondition: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | Admin gọi PUT chọn Winner cho entry không tồn tại: trả HTTP 404 Not Found; trạng thái cuộc thi, Announcements và Outbox không thay đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 40. CON-WINNER-0040 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / tham chiếu entry không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0040 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / tham chiếu entry không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Admin / tham chiếu entry không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'tham chiếu entry không tồn tại (999999)': PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'nhiều bản tin độc lập cùng tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. Fixture/precondition: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | Admin gọi PUT chọn Winner cho entry không tồn tại: trả HTTP 404 Not Found; trạng thái cuộc thi, Announcements và Outbox không thay đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 41. CON-WINNER-0041 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / tham chiếu announcement không tồn tại (999999) / contest và entry liên kết đúng [CON-WINNER-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0041 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / tham chiếu announcement không tồn tại (999999) / contest và entry liên kết đúng [CON-WINNER-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Admin / tham chiếu announcement không tồn tại (999999) / contest và entry liên kết đúng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'tham chiếu announcement không tồn tại (999999)': DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest và entry liên kết đúng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). Fixture/precondition: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | Admin gọi PUT /api/contests/entries/4001/winner ('contest và entry liên kết đúng'): trả HTTP 200 OK, đánh dấu entry.IsWinner=true, đóng contest.IsActive=false, tạo 1 Announcement và ghi 1 Outbox contest.announced nguyên tử trong SQL transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 42. CON-WINNER-0042 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / tham chiếu announcement không tồn tại (999999) / entry thuộc contest khác [CON-WINNER-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0042 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / tham chiếu announcement không tồn tại (999999) / entry thuộc contest khác [CON-WINNER-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Admin / tham chiếu announcement không tồn tại (999999) / entry thuộc contest khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'tham chiếu announcement không tồn tại (999999)': DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry thuộc contest khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). Fixture/precondition: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | Admin gọi PUT /api/contests/entries/4001/winner ('entry thuộc contest khác'): trả HTTP 200 OK, đánh dấu entry.IsWinner=true, đóng contest.IsActive=false, tạo 1 Announcement và ghi 1 Outbox contest.announced nguyên tử trong SQL transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 43. CON-WINNER-0043 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / tham chiếu announcement không tồn tại (999999) / đã có announcement cho winner này [CON-WINNER-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0043 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / tham chiếu announcement không tồn tại (999999) / đã có announcement cho winner này [CON-WINNER-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Admin / tham chiếu announcement không tồn tại (999999) / đã có announcement cho winner này. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'tham chiếu announcement không tồn tại (999999)': DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đã có announcement cho winner này'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). Fixture/precondition: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | Admin gọi lặp PUT /api/contests/entries/4001/winner khi đã công bố trước đó: xử lý lũy đẳng (HTTP 200/409 theo contract hiện hành), KHÔNG tạo bản ghi Announcement thứ 2 và KHÔNG nhân đôi Outbox contest.announced. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 44. CON-WINNER-0044 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / tham chiếu announcement không tồn tại (999999) / contest chưa có entry nào [CON-WINNER-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0044 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / tham chiếu announcement không tồn tại (999999) / contest chưa có entry nào [CON-WINNER-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Admin / tham chiếu announcement không tồn tại (999999) / contest chưa có entry nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'tham chiếu announcement không tồn tại (999999)': DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa có entry nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). Fixture/precondition: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | Admin gọi PUT chọn Winner cho entry không tồn tại: trả HTTP 404 Not Found; trạng thái cuộc thi, Announcements và Outbox không thay đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 45. CON-WINNER-0045 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / tham chiếu announcement không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0045 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / tham chiếu announcement không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Admin / tham chiếu announcement không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'tham chiếu announcement không tồn tại (999999)': DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'nhiều bản tin độc lập cùng tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). Fixture/precondition: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | Admin gọi PUT /api/contests/entries/4001/winner ('nhiều bản tin độc lập cùng tồn tại'): trả HTTP 200 OK, đánh dấu entry.IsWinner=true, đóng contest.IsActive=false, tạo 1 Announcement và ghi 1 Outbox contest.announced nguyên tử trong SQL transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 46. CON-WINNER-0046 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest và entry liên kết đúng [CON-WINNER-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0046 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest và entry liên kết đúng [CON-WINNER-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest và entry liên kết đúng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'nội dung chứa chuỗi script/URL nguy hiểm': {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest và entry liên kết đúng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. Fixture/precondition: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | Admin gọi PUT /api/contests/entries/4001/winner ('contest và entry liên kết đúng'): trả HTTP 200 OK, đánh dấu entry.IsWinner=true, đóng contest.IsActive=false, tạo 1 Announcement và ghi 1 Outbox contest.announced nguyên tử trong SQL transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 47. CON-WINNER-0047 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / entry thuộc contest khác [CON-WINNER-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0047 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / entry thuộc contest khác [CON-WINNER-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Admin / nội dung chứa chuỗi script/URL nguy hiểm / entry thuộc contest khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'nội dung chứa chuỗi script/URL nguy hiểm': {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry thuộc contest khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. Fixture/precondition: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | Admin gọi PUT /api/contests/entries/4001/winner ('entry thuộc contest khác'): trả HTTP 200 OK, đánh dấu entry.IsWinner=true, đóng contest.IsActive=false, tạo 1 Announcement và ghi 1 Outbox contest.announced nguyên tử trong SQL transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 48. CON-WINNER-0048 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / đã có announcement cho winner này [CON-WINNER-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0048 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / đã có announcement cho winner này [CON-WINNER-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Admin / nội dung chứa chuỗi script/URL nguy hiểm / đã có announcement cho winner này. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'nội dung chứa chuỗi script/URL nguy hiểm': {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đã có announcement cho winner này'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. Fixture/precondition: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | Admin gọi lặp PUT /api/contests/entries/4001/winner khi đã công bố trước đó: xử lý lũy đẳng (HTTP 200/409 theo contract hiện hành), KHÔNG tạo bản ghi Announcement thứ 2 và KHÔNG nhân đôi Outbox contest.announced. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 49. CON-WINNER-0049 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest chưa có entry nào [CON-WINNER-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0049 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest chưa có entry nào [CON-WINNER-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest chưa có entry nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'nội dung chứa chuỗi script/URL nguy hiểm': {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa có entry nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. Fixture/precondition: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | Admin gọi PUT chọn Winner cho entry không tồn tại: trả HTTP 404 Not Found; trạng thái cuộc thi, Announcements và Outbox không thay đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 50. CON-WINNER-0050 — Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0050 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [PUT /api/contests/entries/4001/winner] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại PUT /api/contests/entries/4001/winner với Admin / nội dung chứa chuỗi script/URL nguy hiểm / nhiều bản tin độc lập cùng tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi PUT /api/contests/entries/4001/winner với vector 'nội dung chứa chuỗi script/URL nguy hiểm': {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'nhiều bản tin độc lập cùng tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. Fixture/precondition: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. Route/action: PUT /api/contests/entries/4001/winner. |
| 8 | **Kết quả mong đợi** | Admin gọi PUT /api/contests/entries/4001/winner ('nhiều bản tin độc lập cùng tồn tại'): trả HTTP 200 OK, đánh dấu entry.IsWinner=true, đóng contest.IsActive=false, tạo 1 Announcement và ghi 1 Outbox contest.announced nguyên tử trong SQL transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 51. CON-WINNER-0051 — Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / contest và entry liên kết đúng [CON-WINNER-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0051 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / contest và entry liên kết đúng [CON-WINNER-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Member không có quyền Admin / dữ liệu chuẩn hợp lệ / contest và entry liên kết đúng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'dữ liệu chuẩn hợp lệ': {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest và entry liên kết đúng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. Fixture/precondition: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 52. CON-WINNER-0052 — Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / entry thuộc contest khác [CON-WINNER-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0052 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / entry thuộc contest khác [CON-WINNER-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Member không có quyền Admin / dữ liệu chuẩn hợp lệ / entry thuộc contest khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'dữ liệu chuẩn hợp lệ': {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry thuộc contest khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. Fixture/precondition: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 53. CON-WINNER-0053 — Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / đã có announcement cho winner này [CON-WINNER-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0053 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / đã có announcement cho winner này [CON-WINNER-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Member không có quyền Admin / dữ liệu chuẩn hợp lệ / đã có announcement cho winner này. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'dữ liệu chuẩn hợp lệ': {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đã có announcement cho winner này'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. Fixture/precondition: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 54. CON-WINNER-0054 — Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / contest chưa có entry nào [CON-WINNER-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0054 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / contest chưa có entry nào [CON-WINNER-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Member không có quyền Admin / dữ liệu chuẩn hợp lệ / contest chưa có entry nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'dữ liệu chuẩn hợp lệ': {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa có entry nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. Fixture/precondition: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 55. CON-WINNER-0055 — Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0055 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Member không có quyền Admin / dữ liệu chuẩn hợp lệ / nhiều bản tin độc lập cùng tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'dữ liệu chuẩn hợp lệ': {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'nhiều bản tin độc lập cùng tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. Fixture/precondition: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 56. CON-WINNER-0056 — Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / thiếu trường title trong body / contest và entry liên kết đúng [CON-WINNER-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0056 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / thiếu trường title trong body / contest và entry liên kết đúng [CON-WINNER-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Member không có quyền Admin / thiếu trường title trong body / contest và entry liên kết đúng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'thiếu trường title trong body': {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest và entry liên kết đúng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. Fixture/precondition: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 57. CON-WINNER-0057 — Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / thiếu trường title trong body / entry thuộc contest khác [CON-WINNER-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0057 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / thiếu trường title trong body / entry thuộc contest khác [CON-WINNER-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Member không có quyền Admin / thiếu trường title trong body / entry thuộc contest khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'thiếu trường title trong body': {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry thuộc contest khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. Fixture/precondition: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 58. CON-WINNER-0058 — Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / thiếu trường title trong body / đã có announcement cho winner này [CON-WINNER-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0058 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / thiếu trường title trong body / đã có announcement cho winner này [CON-WINNER-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Member không có quyền Admin / thiếu trường title trong body / đã có announcement cho winner này. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'thiếu trường title trong body': {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đã có announcement cho winner này'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. Fixture/precondition: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 59. CON-WINNER-0059 — Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / thiếu trường title trong body / contest chưa có entry nào [CON-WINNER-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0059 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / thiếu trường title trong body / contest chưa có entry nào [CON-WINNER-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Member không có quyền Admin / thiếu trường title trong body / contest chưa có entry nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'thiếu trường title trong body': {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa có entry nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. Fixture/precondition: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 60. CON-WINNER-0060 — Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / thiếu trường title trong body / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0060 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / thiếu trường title trong body / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Member không có quyền Admin / thiếu trường title trong body / nhiều bản tin độc lập cùng tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'thiếu trường title trong body': {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'nhiều bản tin độc lập cùng tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. Fixture/precondition: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 61. CON-WINNER-0061 — Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / contest và entry liên kết đúng [CON-WINNER-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0061 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / contest và entry liên kết đúng [CON-WINNER-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / contest và entry liên kết đúng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'tham chiếu entry không tồn tại (999999)': PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest và entry liên kết đúng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. Fixture/precondition: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 62. CON-WINNER-0062 — Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / entry thuộc contest khác [CON-WINNER-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0062 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / entry thuộc contest khác [CON-WINNER-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / entry thuộc contest khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'tham chiếu entry không tồn tại (999999)': PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry thuộc contest khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. Fixture/precondition: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 63. CON-WINNER-0063 — Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / đã có announcement cho winner này [CON-WINNER-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0063 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / đã có announcement cho winner này [CON-WINNER-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / đã có announcement cho winner này. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'tham chiếu entry không tồn tại (999999)': PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đã có announcement cho winner này'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. Fixture/precondition: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 64. CON-WINNER-0064 — Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / contest chưa có entry nào [CON-WINNER-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0064 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / contest chưa có entry nào [CON-WINNER-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / contest chưa có entry nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'tham chiếu entry không tồn tại (999999)': PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa có entry nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. Fixture/precondition: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 65. CON-WINNER-0065 — Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0065 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'tham chiếu entry không tồn tại (999999)': PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'nhiều bản tin độc lập cùng tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. Fixture/precondition: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 66. CON-WINNER-0066 — Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / contest và entry liên kết đúng [CON-WINNER-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0066 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / contest và entry liên kết đúng [CON-WINNER-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / contest và entry liên kết đúng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'tham chiếu announcement không tồn tại (999999)': DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest và entry liên kết đúng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). Fixture/precondition: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 67. CON-WINNER-0067 — Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / entry thuộc contest khác [CON-WINNER-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0067 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / entry thuộc contest khác [CON-WINNER-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / entry thuộc contest khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'tham chiếu announcement không tồn tại (999999)': DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry thuộc contest khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). Fixture/precondition: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 68. CON-WINNER-0068 — Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / đã có announcement cho winner này [CON-WINNER-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0068 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / đã có announcement cho winner này [CON-WINNER-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / đã có announcement cho winner này. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'tham chiếu announcement không tồn tại (999999)': DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đã có announcement cho winner này'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). Fixture/precondition: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 69. CON-WINNER-0069 — Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / contest chưa có entry nào [CON-WINNER-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0069 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / contest chưa có entry nào [CON-WINNER-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / contest chưa có entry nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'tham chiếu announcement không tồn tại (999999)': DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa có entry nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). Fixture/precondition: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 70. CON-WINNER-0070 — Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0070 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'tham chiếu announcement không tồn tại (999999)': DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'nhiều bản tin độc lập cùng tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). Fixture/precondition: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 71. CON-WINNER-0071 — Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest và entry liên kết đúng [CON-WINNER-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0071 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest và entry liên kết đúng [CON-WINNER-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest và entry liên kết đúng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'nội dung chứa chuỗi script/URL nguy hiểm': {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest và entry liên kết đúng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. Fixture/precondition: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 72. CON-WINNER-0072 — Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / entry thuộc contest khác [CON-WINNER-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0072 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / entry thuộc contest khác [CON-WINNER-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / entry thuộc contest khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'nội dung chứa chuỗi script/URL nguy hiểm': {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry thuộc contest khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. Fixture/precondition: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 73. CON-WINNER-0073 — Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / đã có announcement cho winner này [CON-WINNER-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0073 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / đã có announcement cho winner này [CON-WINNER-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / đã có announcement cho winner này. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'nội dung chứa chuỗi script/URL nguy hiểm': {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đã có announcement cho winner này'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. Fixture/precondition: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 74. CON-WINNER-0074 — Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest chưa có entry nào [CON-WINNER-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0074 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest chưa có entry nào [CON-WINNER-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest chưa có entry nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'nội dung chứa chuỗi script/URL nguy hiểm': {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa có entry nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. Fixture/precondition: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 75. CON-WINNER-0075 — Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0075 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / nhiều bản tin độc lập cùng tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'nội dung chứa chuỗi script/URL nguy hiểm': {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'nhiều bản tin độc lập cùng tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. Fixture/precondition: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 76. CON-WINNER-0076 — Chọn winner và quản lý announcement [POST /api/announcements] — Admin / dữ liệu chuẩn hợp lệ / contest và entry liên kết đúng [CON-WINNER-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0076 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / dữ liệu chuẩn hợp lệ / contest và entry liên kết đúng [CON-WINNER-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Admin / dữ liệu chuẩn hợp lệ / contest và entry liên kết đúng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'dữ liệu chuẩn hợp lệ': {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest và entry liên kết đúng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. Fixture/precondition: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/announcements ('dữ liệu chuẩn hợp lệ', 'contest và entry liên kết đúng'): trả HTTP 201 Created, lưu bản tin vinh danh an toàn (escape chuỗi script/URL nguy hiểm nếu có) và đồng bộ Outbox theo cờ thông báo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 77. CON-WINNER-0077 — Chọn winner và quản lý announcement [POST /api/announcements] — Admin / dữ liệu chuẩn hợp lệ / entry thuộc contest khác [CON-WINNER-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0077 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / dữ liệu chuẩn hợp lệ / entry thuộc contest khác [CON-WINNER-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Admin / dữ liệu chuẩn hợp lệ / entry thuộc contest khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'dữ liệu chuẩn hợp lệ': {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry thuộc contest khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. Fixture/precondition: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/announcements nhưng WinnerEntryId không tồn tại hoặc không thuộc ContestId đã chọn ('entry thuộc contest khác'): ResolveReferencesAsync từ chối HTTP 400/404; không lưu dữ liệu mâu thuẫn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 78. CON-WINNER-0078 — Chọn winner và quản lý announcement [POST /api/announcements] — Admin / dữ liệu chuẩn hợp lệ / đã có announcement cho winner này [CON-WINNER-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0078 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / dữ liệu chuẩn hợp lệ / đã có announcement cho winner này [CON-WINNER-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Admin / dữ liệu chuẩn hợp lệ / đã có announcement cho winner này. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'dữ liệu chuẩn hợp lệ': {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đã có announcement cho winner này'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. Fixture/precondition: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/announcements ('dữ liệu chuẩn hợp lệ', 'đã có announcement cho winner này'): trả HTTP 201 Created, lưu bản tin vinh danh an toàn (escape chuỗi script/URL nguy hiểm nếu có) và đồng bộ Outbox theo cờ thông báo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 79. CON-WINNER-0079 — Chọn winner và quản lý announcement [POST /api/announcements] — Admin / dữ liệu chuẩn hợp lệ / contest chưa có entry nào [CON-WINNER-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0079 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / dữ liệu chuẩn hợp lệ / contest chưa có entry nào [CON-WINNER-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Admin / dữ liệu chuẩn hợp lệ / contest chưa có entry nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'dữ liệu chuẩn hợp lệ': {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa có entry nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. Fixture/precondition: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/announcements nhưng WinnerEntryId không tồn tại hoặc không thuộc ContestId đã chọn ('contest chưa có entry nào'): ResolveReferencesAsync từ chối HTTP 400/404; không lưu dữ liệu mâu thuẫn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 80. CON-WINNER-0080 — Chọn winner và quản lý announcement [POST /api/announcements] — Admin / dữ liệu chuẩn hợp lệ / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0080 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / dữ liệu chuẩn hợp lệ / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Admin / dữ liệu chuẩn hợp lệ / nhiều bản tin độc lập cùng tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'dữ liệu chuẩn hợp lệ': {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'nhiều bản tin độc lập cùng tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. Fixture/precondition: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/announcements ('dữ liệu chuẩn hợp lệ', 'nhiều bản tin độc lập cùng tồn tại'): trả HTTP 201 Created, lưu bản tin vinh danh an toàn (escape chuỗi script/URL nguy hiểm nếu có) và đồng bộ Outbox theo cờ thông báo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 81. CON-WINNER-0081 — Chọn winner và quản lý announcement [POST /api/announcements] — Admin / thiếu trường title trong body / contest và entry liên kết đúng [CON-WINNER-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0081 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / thiếu trường title trong body / contest và entry liên kết đúng [CON-WINNER-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Admin / thiếu trường title trong body / contest và entry liên kết đúng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'thiếu trường title trong body': {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest và entry liên kết đúng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. Fixture/precondition: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/announcements với title trống ('contest và entry liên kết đúng'): trả HTTP 400 Bad Request validation; không tạo Announcement hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 82. CON-WINNER-0082 — Chọn winner và quản lý announcement [POST /api/announcements] — Admin / thiếu trường title trong body / entry thuộc contest khác [CON-WINNER-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0082 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / thiếu trường title trong body / entry thuộc contest khác [CON-WINNER-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Admin / thiếu trường title trong body / entry thuộc contest khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'thiếu trường title trong body': {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry thuộc contest khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. Fixture/precondition: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/announcements với title trống ('entry thuộc contest khác'): trả HTTP 400 Bad Request validation; không tạo Announcement hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 83. CON-WINNER-0083 — Chọn winner và quản lý announcement [POST /api/announcements] — Admin / thiếu trường title trong body / đã có announcement cho winner này [CON-WINNER-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0083 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / thiếu trường title trong body / đã có announcement cho winner này [CON-WINNER-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Admin / thiếu trường title trong body / đã có announcement cho winner này. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'thiếu trường title trong body': {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đã có announcement cho winner này'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. Fixture/precondition: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/announcements với title trống ('đã có announcement cho winner này'): trả HTTP 400 Bad Request validation; không tạo Announcement hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 84. CON-WINNER-0084 — Chọn winner và quản lý announcement [POST /api/announcements] — Admin / thiếu trường title trong body / contest chưa có entry nào [CON-WINNER-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0084 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / thiếu trường title trong body / contest chưa có entry nào [CON-WINNER-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Admin / thiếu trường title trong body / contest chưa có entry nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'thiếu trường title trong body': {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa có entry nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. Fixture/precondition: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/announcements với title trống ('contest chưa có entry nào'): trả HTTP 400 Bad Request validation; không tạo Announcement hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 85. CON-WINNER-0085 — Chọn winner và quản lý announcement [POST /api/announcements] — Admin / thiếu trường title trong body / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0085 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / thiếu trường title trong body / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Admin / thiếu trường title trong body / nhiều bản tin độc lập cùng tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'thiếu trường title trong body': {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'nhiều bản tin độc lập cùng tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. Fixture/precondition: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/announcements với title trống ('nhiều bản tin độc lập cùng tồn tại'): trả HTTP 400 Bad Request validation; không tạo Announcement hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 86. CON-WINNER-0086 — Chọn winner và quản lý announcement [POST /api/announcements] — Admin / tham chiếu entry không tồn tại (999999) / contest và entry liên kết đúng [CON-WINNER-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0086 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / tham chiếu entry không tồn tại (999999) / contest và entry liên kết đúng [CON-WINNER-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Admin / tham chiếu entry không tồn tại (999999) / contest và entry liên kết đúng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'tham chiếu entry không tồn tại (999999)': PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest và entry liên kết đúng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. Fixture/precondition: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/announcements nhưng WinnerEntryId không tồn tại hoặc không thuộc ContestId đã chọn ('contest và entry liên kết đúng'): ResolveReferencesAsync từ chối HTTP 400/404; không lưu dữ liệu mâu thuẫn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 87. CON-WINNER-0087 — Chọn winner và quản lý announcement [POST /api/announcements] — Admin / tham chiếu entry không tồn tại (999999) / entry thuộc contest khác [CON-WINNER-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0087 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / tham chiếu entry không tồn tại (999999) / entry thuộc contest khác [CON-WINNER-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Admin / tham chiếu entry không tồn tại (999999) / entry thuộc contest khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'tham chiếu entry không tồn tại (999999)': PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry thuộc contest khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. Fixture/precondition: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/announcements nhưng WinnerEntryId không tồn tại hoặc không thuộc ContestId đã chọn ('entry thuộc contest khác'): ResolveReferencesAsync từ chối HTTP 400/404; không lưu dữ liệu mâu thuẫn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 88. CON-WINNER-0088 — Chọn winner và quản lý announcement [POST /api/announcements] — Admin / tham chiếu entry không tồn tại (999999) / đã có announcement cho winner này [CON-WINNER-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0088 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / tham chiếu entry không tồn tại (999999) / đã có announcement cho winner này [CON-WINNER-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Admin / tham chiếu entry không tồn tại (999999) / đã có announcement cho winner này. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'tham chiếu entry không tồn tại (999999)': PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đã có announcement cho winner này'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. Fixture/precondition: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/announcements nhưng WinnerEntryId không tồn tại hoặc không thuộc ContestId đã chọn ('đã có announcement cho winner này'): ResolveReferencesAsync từ chối HTTP 400/404; không lưu dữ liệu mâu thuẫn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 89. CON-WINNER-0089 — Chọn winner và quản lý announcement [POST /api/announcements] — Admin / tham chiếu entry không tồn tại (999999) / contest chưa có entry nào [CON-WINNER-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0089 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / tham chiếu entry không tồn tại (999999) / contest chưa có entry nào [CON-WINNER-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Admin / tham chiếu entry không tồn tại (999999) / contest chưa có entry nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'tham chiếu entry không tồn tại (999999)': PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa có entry nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. Fixture/precondition: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/announcements nhưng WinnerEntryId không tồn tại hoặc không thuộc ContestId đã chọn ('contest chưa có entry nào'): ResolveReferencesAsync từ chối HTTP 400/404; không lưu dữ liệu mâu thuẫn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 90. CON-WINNER-0090 — Chọn winner và quản lý announcement [POST /api/announcements] — Admin / tham chiếu entry không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0090 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / tham chiếu entry không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Admin / tham chiếu entry không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'tham chiếu entry không tồn tại (999999)': PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'nhiều bản tin độc lập cùng tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. Fixture/precondition: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/announcements nhưng WinnerEntryId không tồn tại hoặc không thuộc ContestId đã chọn ('nhiều bản tin độc lập cùng tồn tại'): ResolveReferencesAsync từ chối HTTP 400/404; không lưu dữ liệu mâu thuẫn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 91. CON-WINNER-0091 — Chọn winner và quản lý announcement [POST /api/announcements] — Admin / tham chiếu announcement không tồn tại (999999) / contest và entry liên kết đúng [CON-WINNER-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0091 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / tham chiếu announcement không tồn tại (999999) / contest và entry liên kết đúng [CON-WINNER-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Admin / tham chiếu announcement không tồn tại (999999) / contest và entry liên kết đúng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'tham chiếu announcement không tồn tại (999999)': DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest và entry liên kết đúng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). Fixture/precondition: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/announcements ('tham chiếu announcement không tồn tại (999999)', 'contest và entry liên kết đúng'): trả HTTP 201 Created, lưu bản tin vinh danh an toàn (escape chuỗi script/URL nguy hiểm nếu có) và đồng bộ Outbox theo cờ thông báo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 92. CON-WINNER-0092 — Chọn winner và quản lý announcement [POST /api/announcements] — Admin / tham chiếu announcement không tồn tại (999999) / entry thuộc contest khác [CON-WINNER-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0092 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / tham chiếu announcement không tồn tại (999999) / entry thuộc contest khác [CON-WINNER-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Admin / tham chiếu announcement không tồn tại (999999) / entry thuộc contest khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'tham chiếu announcement không tồn tại (999999)': DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry thuộc contest khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). Fixture/precondition: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/announcements nhưng WinnerEntryId không tồn tại hoặc không thuộc ContestId đã chọn ('entry thuộc contest khác'): ResolveReferencesAsync từ chối HTTP 400/404; không lưu dữ liệu mâu thuẫn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 93. CON-WINNER-0093 — Chọn winner và quản lý announcement [POST /api/announcements] — Admin / tham chiếu announcement không tồn tại (999999) / đã có announcement cho winner này [CON-WINNER-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0093 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / tham chiếu announcement không tồn tại (999999) / đã có announcement cho winner này [CON-WINNER-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Admin / tham chiếu announcement không tồn tại (999999) / đã có announcement cho winner này. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'tham chiếu announcement không tồn tại (999999)': DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đã có announcement cho winner này'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). Fixture/precondition: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/announcements ('tham chiếu announcement không tồn tại (999999)', 'đã có announcement cho winner này'): trả HTTP 201 Created, lưu bản tin vinh danh an toàn (escape chuỗi script/URL nguy hiểm nếu có) và đồng bộ Outbox theo cờ thông báo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 94. CON-WINNER-0094 — Chọn winner và quản lý announcement [POST /api/announcements] — Admin / tham chiếu announcement không tồn tại (999999) / contest chưa có entry nào [CON-WINNER-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0094 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / tham chiếu announcement không tồn tại (999999) / contest chưa có entry nào [CON-WINNER-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Admin / tham chiếu announcement không tồn tại (999999) / contest chưa có entry nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'tham chiếu announcement không tồn tại (999999)': DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa có entry nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). Fixture/precondition: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/announcements nhưng WinnerEntryId không tồn tại hoặc không thuộc ContestId đã chọn ('contest chưa có entry nào'): ResolveReferencesAsync từ chối HTTP 400/404; không lưu dữ liệu mâu thuẫn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 95. CON-WINNER-0095 — Chọn winner và quản lý announcement [POST /api/announcements] — Admin / tham chiếu announcement không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0095 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / tham chiếu announcement không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Admin / tham chiếu announcement không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'tham chiếu announcement không tồn tại (999999)': DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'nhiều bản tin độc lập cùng tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). Fixture/precondition: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/announcements ('tham chiếu announcement không tồn tại (999999)', 'nhiều bản tin độc lập cùng tồn tại'): trả HTTP 201 Created, lưu bản tin vinh danh an toàn (escape chuỗi script/URL nguy hiểm nếu có) và đồng bộ Outbox theo cờ thông báo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 96. CON-WINNER-0096 — Chọn winner và quản lý announcement [POST /api/announcements] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest và entry liên kết đúng [CON-WINNER-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0096 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest và entry liên kết đúng [CON-WINNER-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest và entry liên kết đúng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'nội dung chứa chuỗi script/URL nguy hiểm': {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest và entry liên kết đúng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. Fixture/precondition: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/announcements ('nội dung chứa chuỗi script/URL nguy hiểm', 'contest và entry liên kết đúng'): trả HTTP 201 Created, lưu bản tin vinh danh an toàn (escape chuỗi script/URL nguy hiểm nếu có) và đồng bộ Outbox theo cờ thông báo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 97. CON-WINNER-0097 — Chọn winner và quản lý announcement [POST /api/announcements] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / entry thuộc contest khác [CON-WINNER-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0097 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / entry thuộc contest khác [CON-WINNER-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Admin / nội dung chứa chuỗi script/URL nguy hiểm / entry thuộc contest khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'nội dung chứa chuỗi script/URL nguy hiểm': {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry thuộc contest khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. Fixture/precondition: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/announcements nhưng WinnerEntryId không tồn tại hoặc không thuộc ContestId đã chọn ('entry thuộc contest khác'): ResolveReferencesAsync từ chối HTTP 400/404; không lưu dữ liệu mâu thuẫn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 98. CON-WINNER-0098 — Chọn winner và quản lý announcement [POST /api/announcements] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / đã có announcement cho winner này [CON-WINNER-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0098 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / đã có announcement cho winner này [CON-WINNER-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Admin / nội dung chứa chuỗi script/URL nguy hiểm / đã có announcement cho winner này. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'nội dung chứa chuỗi script/URL nguy hiểm': {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đã có announcement cho winner này'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. Fixture/precondition: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/announcements ('nội dung chứa chuỗi script/URL nguy hiểm', 'đã có announcement cho winner này'): trả HTTP 201 Created, lưu bản tin vinh danh an toàn (escape chuỗi script/URL nguy hiểm nếu có) và đồng bộ Outbox theo cờ thông báo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 99. CON-WINNER-0099 — Chọn winner và quản lý announcement [POST /api/announcements] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest chưa có entry nào [CON-WINNER-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0099 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest chưa có entry nào [CON-WINNER-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest chưa có entry nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'nội dung chứa chuỗi script/URL nguy hiểm': {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa có entry nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. Fixture/precondition: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/announcements nhưng WinnerEntryId không tồn tại hoặc không thuộc ContestId đã chọn ('contest chưa có entry nào'): ResolveReferencesAsync từ chối HTTP 400/404; không lưu dữ liệu mâu thuẫn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 100. CON-WINNER-0100 — Chọn winner và quản lý announcement [POST /api/announcements] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0100 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [POST /api/announcements] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại POST /api/announcements với Admin / nội dung chứa chuỗi script/URL nguy hiểm / nhiều bản tin độc lập cùng tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/announcements với vector 'nội dung chứa chuỗi script/URL nguy hiểm': {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'nhiều bản tin độc lập cùng tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. Fixture/precondition: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. Route/action: POST /api/announcements. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/announcements ('nội dung chứa chuỗi script/URL nguy hiểm', 'nhiều bản tin độc lập cùng tồn tại'): trả HTTP 201 Created, lưu bản tin vinh danh an toàn (escape chuỗi script/URL nguy hiểm nếu có) và đồng bộ Outbox theo cờ thông báo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 101. CON-WINNER-0101 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / contest và entry liên kết đúng [CON-WINNER-0101]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 101 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0101 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / contest và entry liên kết đúng [CON-WINNER-0101] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Member không có quyền Admin / dữ liệu chuẩn hợp lệ / contest và entry liên kết đúng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'dữ liệu chuẩn hợp lệ': {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest và entry liên kết đúng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. Fixture/precondition: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 102. CON-WINNER-0102 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / entry thuộc contest khác [CON-WINNER-0102]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 102 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0102 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / entry thuộc contest khác [CON-WINNER-0102] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Member không có quyền Admin / dữ liệu chuẩn hợp lệ / entry thuộc contest khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'dữ liệu chuẩn hợp lệ': {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry thuộc contest khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. Fixture/precondition: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 103. CON-WINNER-0103 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / đã có announcement cho winner này [CON-WINNER-0103]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 103 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0103 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / đã có announcement cho winner này [CON-WINNER-0103] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Member không có quyền Admin / dữ liệu chuẩn hợp lệ / đã có announcement cho winner này. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'dữ liệu chuẩn hợp lệ': {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đã có announcement cho winner này'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. Fixture/precondition: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 104. CON-WINNER-0104 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / contest chưa có entry nào [CON-WINNER-0104]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 104 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0104 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / contest chưa có entry nào [CON-WINNER-0104] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Member không có quyền Admin / dữ liệu chuẩn hợp lệ / contest chưa có entry nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'dữ liệu chuẩn hợp lệ': {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa có entry nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. Fixture/precondition: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 105. CON-WINNER-0105 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0105]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 105 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0105 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / dữ liệu chuẩn hợp lệ / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0105] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Member không có quyền Admin / dữ liệu chuẩn hợp lệ / nhiều bản tin độc lập cùng tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'dữ liệu chuẩn hợp lệ': {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'nhiều bản tin độc lập cùng tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. Fixture/precondition: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 106. CON-WINNER-0106 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / thiếu trường title trong body / contest và entry liên kết đúng [CON-WINNER-0106]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 106 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0106 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / thiếu trường title trong body / contest và entry liên kết đúng [CON-WINNER-0106] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Member không có quyền Admin / thiếu trường title trong body / contest và entry liên kết đúng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'thiếu trường title trong body': {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest và entry liên kết đúng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. Fixture/precondition: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 107. CON-WINNER-0107 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / thiếu trường title trong body / entry thuộc contest khác [CON-WINNER-0107]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 107 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0107 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / thiếu trường title trong body / entry thuộc contest khác [CON-WINNER-0107] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Member không có quyền Admin / thiếu trường title trong body / entry thuộc contest khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'thiếu trường title trong body': {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry thuộc contest khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. Fixture/precondition: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 108. CON-WINNER-0108 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / thiếu trường title trong body / đã có announcement cho winner này [CON-WINNER-0108]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 108 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0108 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / thiếu trường title trong body / đã có announcement cho winner này [CON-WINNER-0108] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Member không có quyền Admin / thiếu trường title trong body / đã có announcement cho winner này. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'thiếu trường title trong body': {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đã có announcement cho winner này'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. Fixture/precondition: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 109. CON-WINNER-0109 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / thiếu trường title trong body / contest chưa có entry nào [CON-WINNER-0109]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 109 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0109 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / thiếu trường title trong body / contest chưa có entry nào [CON-WINNER-0109] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Member không có quyền Admin / thiếu trường title trong body / contest chưa có entry nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'thiếu trường title trong body': {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa có entry nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. Fixture/precondition: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 110. CON-WINNER-0110 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / thiếu trường title trong body / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0110]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 110 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0110 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / thiếu trường title trong body / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0110] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Member không có quyền Admin / thiếu trường title trong body / nhiều bản tin độc lập cùng tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'thiếu trường title trong body': {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'nhiều bản tin độc lập cùng tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. Fixture/precondition: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 111. CON-WINNER-0111 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / contest và entry liên kết đúng [CON-WINNER-0111]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 111 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0111 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / contest và entry liên kết đúng [CON-WINNER-0111] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / contest và entry liên kết đúng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'tham chiếu entry không tồn tại (999999)': PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest và entry liên kết đúng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. Fixture/precondition: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 112. CON-WINNER-0112 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / entry thuộc contest khác [CON-WINNER-0112]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 112 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0112 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / entry thuộc contest khác [CON-WINNER-0112] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / entry thuộc contest khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'tham chiếu entry không tồn tại (999999)': PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry thuộc contest khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. Fixture/precondition: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 113. CON-WINNER-0113 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / đã có announcement cho winner này [CON-WINNER-0113]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 113 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0113 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / đã có announcement cho winner này [CON-WINNER-0113] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / đã có announcement cho winner này. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'tham chiếu entry không tồn tại (999999)': PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đã có announcement cho winner này'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. Fixture/precondition: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 114. CON-WINNER-0114 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / contest chưa có entry nào [CON-WINNER-0114]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 114 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0114 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / contest chưa có entry nào [CON-WINNER-0114] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / contest chưa có entry nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'tham chiếu entry không tồn tại (999999)': PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa có entry nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. Fixture/precondition: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 115. CON-WINNER-0115 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0115]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 115 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0115 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0115] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Member không có quyền Admin / tham chiếu entry không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'tham chiếu entry không tồn tại (999999)': PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'nhiều bản tin độc lập cùng tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. Fixture/precondition: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 116. CON-WINNER-0116 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / contest và entry liên kết đúng [CON-WINNER-0116]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 116 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0116 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / contest và entry liên kết đúng [CON-WINNER-0116] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / contest và entry liên kết đúng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'tham chiếu announcement không tồn tại (999999)': DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest và entry liên kết đúng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). Fixture/precondition: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 117. CON-WINNER-0117 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / entry thuộc contest khác [CON-WINNER-0117]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 117 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0117 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / entry thuộc contest khác [CON-WINNER-0117] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / entry thuộc contest khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'tham chiếu announcement không tồn tại (999999)': DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry thuộc contest khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). Fixture/precondition: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 118. CON-WINNER-0118 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / đã có announcement cho winner này [CON-WINNER-0118]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 118 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0118 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / đã có announcement cho winner này [CON-WINNER-0118] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / đã có announcement cho winner này. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'tham chiếu announcement không tồn tại (999999)': DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đã có announcement cho winner này'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). Fixture/precondition: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 119. CON-WINNER-0119 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / contest chưa có entry nào [CON-WINNER-0119]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 119 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0119 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / contest chưa có entry nào [CON-WINNER-0119] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / contest chưa có entry nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'tham chiếu announcement không tồn tại (999999)': DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa có entry nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). Fixture/precondition: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 120. CON-WINNER-0120 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0120]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 120 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0120 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0120] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Member không có quyền Admin / tham chiếu announcement không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'tham chiếu announcement không tồn tại (999999)': DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'nhiều bản tin độc lập cùng tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). Fixture/precondition: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 121. CON-WINNER-0121 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest và entry liên kết đúng [CON-WINNER-0121]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 121 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0121 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest và entry liên kết đúng [CON-WINNER-0121] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest và entry liên kết đúng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'nội dung chứa chuỗi script/URL nguy hiểm': {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest và entry liên kết đúng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. Fixture/precondition: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 122. CON-WINNER-0122 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / entry thuộc contest khác [CON-WINNER-0122]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 122 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0122 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / entry thuộc contest khác [CON-WINNER-0122] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / entry thuộc contest khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'nội dung chứa chuỗi script/URL nguy hiểm': {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry thuộc contest khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. Fixture/precondition: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 123. CON-WINNER-0123 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / đã có announcement cho winner này [CON-WINNER-0123]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 123 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0123 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / đã có announcement cho winner này [CON-WINNER-0123] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / đã có announcement cho winner này. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'nội dung chứa chuỗi script/URL nguy hiểm': {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đã có announcement cho winner này'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. Fixture/precondition: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 124. CON-WINNER-0124 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest chưa có entry nào [CON-WINNER-0124]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 124 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0124 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest chưa có entry nào [CON-WINNER-0124] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest chưa có entry nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'nội dung chứa chuỗi script/URL nguy hiểm': {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa có entry nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. Fixture/precondition: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 125. CON-WINNER-0125 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0125]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 125 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0125 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0125] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Member không có quyền Admin / nội dung chứa chuỗi script/URL nguy hiểm / nhiều bản tin độc lập cùng tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'nội dung chứa chuỗi script/URL nguy hiểm': {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'nhiều bản tin độc lập cùng tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. Fixture/precondition: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 126. CON-WINNER-0126 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / dữ liệu chuẩn hợp lệ / contest và entry liên kết đúng [CON-WINNER-0126]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 126 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0126 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / dữ liệu chuẩn hợp lệ / contest và entry liên kết đúng [CON-WINNER-0126] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Admin / dữ liệu chuẩn hợp lệ / contest và entry liên kết đúng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'dữ liệu chuẩn hợp lệ': {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest và entry liên kết đúng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. Fixture/precondition: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/announcements/5001 ('contest và entry liên kết đúng'): trả HTTP 200 OK, chỉ xóa đúng bản tin 5001 mục tiêu, không ảnh hưởng các bản tin khác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 127. CON-WINNER-0127 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / dữ liệu chuẩn hợp lệ / entry thuộc contest khác [CON-WINNER-0127]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 127 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0127 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / dữ liệu chuẩn hợp lệ / entry thuộc contest khác [CON-WINNER-0127] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Admin / dữ liệu chuẩn hợp lệ / entry thuộc contest khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'dữ liệu chuẩn hợp lệ': {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry thuộc contest khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. Fixture/precondition: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/announcements/5001 ('entry thuộc contest khác'): trả HTTP 200 OK, chỉ xóa đúng bản tin 5001 mục tiêu, không ảnh hưởng các bản tin khác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 128. CON-WINNER-0128 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / dữ liệu chuẩn hợp lệ / đã có announcement cho winner này [CON-WINNER-0128]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 128 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0128 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / dữ liệu chuẩn hợp lệ / đã có announcement cho winner này [CON-WINNER-0128] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Admin / dữ liệu chuẩn hợp lệ / đã có announcement cho winner này. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'dữ liệu chuẩn hợp lệ': {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đã có announcement cho winner này'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. Fixture/precondition: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/announcements/5001 ('đã có announcement cho winner này'): trả HTTP 200 OK, chỉ xóa đúng bản tin 5001 mục tiêu, không ảnh hưởng các bản tin khác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 129. CON-WINNER-0129 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / dữ liệu chuẩn hợp lệ / contest chưa có entry nào [CON-WINNER-0129]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 129 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0129 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / dữ liệu chuẩn hợp lệ / contest chưa có entry nào [CON-WINNER-0129] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Admin / dữ liệu chuẩn hợp lệ / contest chưa có entry nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'dữ liệu chuẩn hợp lệ': {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa có entry nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. Fixture/precondition: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/announcements/5001 ('contest chưa có entry nào'): trả HTTP 200 OK, chỉ xóa đúng bản tin 5001 mục tiêu, không ảnh hưởng các bản tin khác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 130. CON-WINNER-0130 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / dữ liệu chuẩn hợp lệ / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0130]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 130 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0130 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / dữ liệu chuẩn hợp lệ / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0130] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Admin / dữ liệu chuẩn hợp lệ / nhiều bản tin độc lập cùng tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'dữ liệu chuẩn hợp lệ': {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'nhiều bản tin độc lập cùng tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"QA Winner","content":"Congratulations","sendEmailNotification":false}. Fixture/precondition: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/announcements/5001 ('nhiều bản tin độc lập cùng tồn tại'): trả HTTP 200 OK, chỉ xóa đúng bản tin 5001 mục tiêu, không ảnh hưởng các bản tin khác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 131. CON-WINNER-0131 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / thiếu trường title trong body / contest và entry liên kết đúng [CON-WINNER-0131]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 131 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0131 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / thiếu trường title trong body / contest và entry liên kết đúng [CON-WINNER-0131] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Admin / thiếu trường title trong body / contest và entry liên kết đúng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'thiếu trường title trong body': {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest và entry liên kết đúng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. Fixture/precondition: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/announcements/5001 ('contest và entry liên kết đúng'): trả HTTP 200 OK, chỉ xóa đúng bản tin 5001 mục tiêu, không ảnh hưởng các bản tin khác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 132. CON-WINNER-0132 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / thiếu trường title trong body / entry thuộc contest khác [CON-WINNER-0132]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 132 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0132 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / thiếu trường title trong body / entry thuộc contest khác [CON-WINNER-0132] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Admin / thiếu trường title trong body / entry thuộc contest khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'thiếu trường title trong body': {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry thuộc contest khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. Fixture/precondition: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/announcements/5001 ('entry thuộc contest khác'): trả HTTP 200 OK, chỉ xóa đúng bản tin 5001 mục tiêu, không ảnh hưởng các bản tin khác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 133. CON-WINNER-0133 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / thiếu trường title trong body / đã có announcement cho winner này [CON-WINNER-0133]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 133 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0133 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / thiếu trường title trong body / đã có announcement cho winner này [CON-WINNER-0133] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Admin / thiếu trường title trong body / đã có announcement cho winner này. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'thiếu trường title trong body': {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đã có announcement cho winner này'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. Fixture/precondition: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/announcements/5001 ('đã có announcement cho winner này'): trả HTTP 200 OK, chỉ xóa đúng bản tin 5001 mục tiêu, không ảnh hưởng các bản tin khác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 134. CON-WINNER-0134 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / thiếu trường title trong body / contest chưa có entry nào [CON-WINNER-0134]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 134 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0134 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / thiếu trường title trong body / contest chưa có entry nào [CON-WINNER-0134] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Admin / thiếu trường title trong body / contest chưa có entry nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'thiếu trường title trong body': {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa có entry nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. Fixture/precondition: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/announcements/5001 ('contest chưa có entry nào'): trả HTTP 200 OK, chỉ xóa đúng bản tin 5001 mục tiêu, không ảnh hưởng các bản tin khác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 135. CON-WINNER-0135 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / thiếu trường title trong body / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0135]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 135 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0135 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / thiếu trường title trong body / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0135] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Admin / thiếu trường title trong body / nhiều bản tin độc lập cùng tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'thiếu trường title trong body': {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'nhiều bản tin độc lập cùng tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"   ","content":"Winner"}. Fixture/precondition: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/announcements/5001 ('nhiều bản tin độc lập cùng tồn tại'): trả HTTP 200 OK, chỉ xóa đúng bản tin 5001 mục tiêu, không ảnh hưởng các bản tin khác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 136. CON-WINNER-0136 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / tham chiếu entry không tồn tại (999999) / contest và entry liên kết đúng [CON-WINNER-0136]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 136 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0136 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / tham chiếu entry không tồn tại (999999) / contest và entry liên kết đúng [CON-WINNER-0136] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Admin / tham chiếu entry không tồn tại (999999) / contest và entry liên kết đúng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'tham chiếu entry không tồn tại (999999)': PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest và entry liên kết đúng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. Fixture/precondition: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/announcements/5001 ('contest và entry liên kết đúng'): trả HTTP 200 OK, chỉ xóa đúng bản tin 5001 mục tiêu, không ảnh hưởng các bản tin khác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 137. CON-WINNER-0137 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / tham chiếu entry không tồn tại (999999) / entry thuộc contest khác [CON-WINNER-0137]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 137 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0137 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / tham chiếu entry không tồn tại (999999) / entry thuộc contest khác [CON-WINNER-0137] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Admin / tham chiếu entry không tồn tại (999999) / entry thuộc contest khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'tham chiếu entry không tồn tại (999999)': PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry thuộc contest khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. Fixture/precondition: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/announcements/5001 ('entry thuộc contest khác'): trả HTTP 200 OK, chỉ xóa đúng bản tin 5001 mục tiêu, không ảnh hưởng các bản tin khác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 138. CON-WINNER-0138 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / tham chiếu entry không tồn tại (999999) / đã có announcement cho winner này [CON-WINNER-0138]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 138 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0138 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / tham chiếu entry không tồn tại (999999) / đã có announcement cho winner này [CON-WINNER-0138] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Admin / tham chiếu entry không tồn tại (999999) / đã có announcement cho winner này. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'tham chiếu entry không tồn tại (999999)': PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đã có announcement cho winner này'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. Fixture/precondition: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/announcements/5001 ('đã có announcement cho winner này'): trả HTTP 200 OK, chỉ xóa đúng bản tin 5001 mục tiêu, không ảnh hưởng các bản tin khác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 139. CON-WINNER-0139 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / tham chiếu entry không tồn tại (999999) / contest chưa có entry nào [CON-WINNER-0139]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 139 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0139 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / tham chiếu entry không tồn tại (999999) / contest chưa có entry nào [CON-WINNER-0139] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Admin / tham chiếu entry không tồn tại (999999) / contest chưa có entry nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'tham chiếu entry không tồn tại (999999)': PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa có entry nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. Fixture/precondition: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/announcements/5001 ('contest chưa có entry nào'): trả HTTP 200 OK, chỉ xóa đúng bản tin 5001 mục tiêu, không ảnh hưởng các bản tin khác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 140. CON-WINNER-0140 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / tham chiếu entry không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0140]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 140 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0140 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / tham chiếu entry không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0140] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Admin / tham chiếu entry không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'tham chiếu entry không tồn tại (999999)': PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'nhiều bản tin độc lập cùng tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: PUT /entries/999999/winner hoặc POST body winnerEntryId=999999. Fixture/precondition: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/announcements/5001 ('nhiều bản tin độc lập cùng tồn tại'): trả HTTP 200 OK, chỉ xóa đúng bản tin 5001 mục tiêu, không ảnh hưởng các bản tin khác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 141. CON-WINNER-0141 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / tham chiếu announcement không tồn tại (999999) / contest và entry liên kết đúng [CON-WINNER-0141]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 141 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0141 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / tham chiếu announcement không tồn tại (999999) / contest và entry liên kết đúng [CON-WINNER-0141] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Admin / tham chiếu announcement không tồn tại (999999) / contest và entry liên kết đúng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'tham chiếu announcement không tồn tại (999999)': DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest và entry liên kết đúng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). Fixture/precondition: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/announcements/999999: trả HTTP 404 Not Found; các bản tin hiện có trong DB giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 142. CON-WINNER-0142 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / tham chiếu announcement không tồn tại (999999) / entry thuộc contest khác [CON-WINNER-0142]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 142 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0142 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / tham chiếu announcement không tồn tại (999999) / entry thuộc contest khác [CON-WINNER-0142] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Admin / tham chiếu announcement không tồn tại (999999) / entry thuộc contest khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'tham chiếu announcement không tồn tại (999999)': DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry thuộc contest khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). Fixture/precondition: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/announcements/999999: trả HTTP 404 Not Found; các bản tin hiện có trong DB giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 143. CON-WINNER-0143 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / tham chiếu announcement không tồn tại (999999) / đã có announcement cho winner này [CON-WINNER-0143]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 143 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0143 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / tham chiếu announcement không tồn tại (999999) / đã có announcement cho winner này [CON-WINNER-0143] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Admin / tham chiếu announcement không tồn tại (999999) / đã có announcement cho winner này. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'tham chiếu announcement không tồn tại (999999)': DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đã có announcement cho winner này'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). Fixture/precondition: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/announcements/999999: trả HTTP 404 Not Found; các bản tin hiện có trong DB giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 144. CON-WINNER-0144 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / tham chiếu announcement không tồn tại (999999) / contest chưa có entry nào [CON-WINNER-0144]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 144 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0144 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / tham chiếu announcement không tồn tại (999999) / contest chưa có entry nào [CON-WINNER-0144] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Admin / tham chiếu announcement không tồn tại (999999) / contest chưa có entry nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'tham chiếu announcement không tồn tại (999999)': DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa có entry nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). Fixture/precondition: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/announcements/999999: trả HTTP 404 Not Found; các bản tin hiện có trong DB giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 145. CON-WINNER-0145 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / tham chiếu announcement không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0145]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 145 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0145 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / tham chiếu announcement không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0145] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Admin / tham chiếu announcement không tồn tại (999999) / nhiều bản tin độc lập cùng tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'tham chiếu announcement không tồn tại (999999)': DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'nhiều bản tin độc lập cùng tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: DELETE /api/announcements/999999 (PUT/POST dùng tham chiếu chuẩn). Fixture/precondition: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/announcements/999999: trả HTTP 404 Not Found; các bản tin hiện có trong DB giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 146. CON-WINNER-0146 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest và entry liên kết đúng [CON-WINNER-0146]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 146 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0146 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest và entry liên kết đúng [CON-WINNER-0146] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest và entry liên kết đúng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'nội dung chứa chuỗi script/URL nguy hiểm': {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest và entry liên kết đúng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. Fixture/precondition: ContestId=3001 đang mở, EntryId=4001 thuộc Contest 3001, AnnouncementId=5001 tồn tại. Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/announcements/5001 ('contest và entry liên kết đúng'): trả HTTP 200 OK, chỉ xóa đúng bản tin 5001 mục tiêu, không ảnh hưởng các bản tin khác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 147. CON-WINNER-0147 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / entry thuộc contest khác [CON-WINNER-0147]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 147 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0147 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / entry thuộc contest khác [CON-WINNER-0147] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Admin / nội dung chứa chuỗi script/URL nguy hiểm / entry thuộc contest khác. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'nội dung chứa chuỗi script/URL nguy hiểm': {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry thuộc contest khác'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. Fixture/precondition: EntryId=4001 thuộc ContestId=3002 != 3001; AnnouncementId=5001 tồn tại. Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/announcements/5001 ('entry thuộc contest khác'): trả HTTP 200 OK, chỉ xóa đúng bản tin 5001 mục tiêu, không ảnh hưởng các bản tin khác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 148. CON-WINNER-0148 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / đã có announcement cho winner này [CON-WINNER-0148]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 148 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0148 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / đã có announcement cho winner này [CON-WINNER-0148] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Admin / nội dung chứa chuỗi script/URL nguy hiểm / đã có announcement cho winner này. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'nội dung chứa chuỗi script/URL nguy hiểm': {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'đã có announcement cho winner này'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. Fixture/precondition: Announcement cho EntryId=4001 / ContestId=3001 đã tồn tại sẵn (id=5001). Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/announcements/5001 ('đã có announcement cho winner này'): trả HTTP 200 OK, chỉ xóa đúng bản tin 5001 mục tiêu, không ảnh hưởng các bản tin khác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 149. CON-WINNER-0149 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest chưa có entry nào [CON-WINNER-0149]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 149 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0149 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest chưa có entry nào [CON-WINNER-0149] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Admin / nội dung chứa chuỗi script/URL nguy hiểm / contest chưa có entry nào. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'nội dung chứa chuỗi script/URL nguy hiểm': {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa có entry nào'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. Fixture/precondition: ContestId=3001 tồn tại nhưng 0 entries (không có EntryId=4001); AnnouncementId=5001 là bản tin chung. Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/announcements/5001 ('contest chưa có entry nào'): trả HTTP 200 OK, chỉ xóa đúng bản tin 5001 mục tiêu, không ảnh hưởng các bản tin khác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 150. CON-WINNER-0150 — Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0150]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 150 |
| 2 | **ID/Mã kiểm thử** | CON-WINNER-0150 |
| 3 | **Tên kiểm thử** | Chọn winner và quản lý announcement [DELETE /api/announcements/5001] — Admin / nội dung chứa chuỗi script/URL nguy hiểm / nhiều bản tin độc lập cùng tồn tại [CON-WINNER-0150] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Chọn winner và quản lý announcement tại DELETE /api/announcements/5001 với Admin / nội dung chứa chuỗi script/URL nguy hiểm / nhiều bản tin độc lập cùng tồn tại. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi DELETE /api/announcements/5001 với vector 'nội dung chứa chuỗi script/URL nguy hiểm': {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'nhiều bản tin độc lập cùng tồn tại'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"contestId":3001,"winnerEntryId":4001,"title":"Winner <script>alert(1)</script>","content":"javascript:alert(1)"}. Fixture/precondition: DB có Announcement 5001, 5002, 5003 và Contest 3001 + Entry 4001 hợp lệ. Route/action: DELETE /api/announcements/5001. |
| 8 | **Kết quả mong đợi** | Admin gọi DELETE /api/announcements/5001 ('nhiều bản tin độc lập cùng tồn tại'): trả HTTP 200 OK, chỉ xóa đúng bản tin 5001 mục tiêu, không ảnh hưởng các bản tin khác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; AnnouncementsController.cs; AnnouncementApplicationService.SelectWinnerAsync/CreateAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |
