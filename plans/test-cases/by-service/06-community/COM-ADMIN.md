# COM-ADMIN — Quản lý feedback (Admin)

- **Service / Thư mục:** `06-community` — Community - Feedback - Share
- **Mã nguồn đối chiếu:** `services/community/`
- **Tổng số test case:** **140** (`Critical`: 0 · `Major`: 140 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `COM-ADMIN-0001` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / mặc định page / có mixed feedback (>50 bản ghi) [COM-ADMIN-0001] | Major | Untested |
| 2 | `COM-ADMIN-0002` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / mặc định page / DB không có feedback [COM-ADMIN-0002] | Major | Untested |
| 3 | `COM-ADMIN-0003` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / mặc định page / có PII email người gửi [COM-ADMIN-0003] | Major | Untested |
| 4 | `COM-ADMIN-0004` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / mặc định page / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0004] | Major | Untested |
| 5 | `COM-ADMIN-0005` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / mặc định page / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0005] | Major | Untested |
| 6 | `COM-ADMIN-0006` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / lọc Recipe / có mixed feedback (>50 bản ghi) [COM-ADMIN-0006] | Major | Untested |
| 7 | `COM-ADMIN-0007` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / lọc Recipe / DB không có feedback [COM-ADMIN-0007] | Major | Untested |
| 8 | `COM-ADMIN-0008` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / lọc Recipe / có PII email người gửi [COM-ADMIN-0008] | Major | Untested |
| 9 | `COM-ADMIN-0009` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / lọc Recipe / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0009] | Major | Untested |
| 10 | `COM-ADMIN-0010` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / lọc Recipe / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0010] | Major | Untested |
| 11 | `COM-ADMIN-0011` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / lọc GENERAL / có mixed feedback (>50 bản ghi) [COM-ADMIN-0011] | Major | Untested |
| 12 | `COM-ADMIN-0012` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / lọc GENERAL / DB không có feedback [COM-ADMIN-0012] | Major | Untested |
| 13 | `COM-ADMIN-0013` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / lọc GENERAL / có PII email người gửi [COM-ADMIN-0013] | Major | Untested |
| 14 | `COM-ADMIN-0014` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / lọc GENERAL / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0014] | Major | Untested |
| 15 | `COM-ADMIN-0015` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / lọc GENERAL / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0015] | Major | Untested |
| 16 | `COM-ADMIN-0016` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / filter không xác định / có mixed feedback (>50 bản ghi) [COM-ADMIN-0016] | Major | Untested |
| 17 | `COM-ADMIN-0017` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / filter không xác định / DB không có feedback [COM-ADMIN-0017] | Major | Untested |
| 18 | `COM-ADMIN-0018` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / filter không xác định / có PII email người gửi [COM-ADMIN-0018] | Major | Untested |
| 19 | `COM-ADMIN-0019` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / filter không xác định / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0019] | Major | Untested |
| 20 | `COM-ADMIN-0020` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / filter không xác định / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0020] | Major | Untested |
| 21 | `COM-ADMIN-0021` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / pageSize vượt max (500) / có mixed feedback (>50 bản ghi) [COM-ADMIN-0021] | Major | Untested |
| 22 | `COM-ADMIN-0022` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / pageSize vượt max (500) / DB không có feedback [COM-ADMIN-0022] | Major | Untested |
| 23 | `COM-ADMIN-0023` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / pageSize vượt max (500) / có PII email người gửi [COM-ADMIN-0023] | Major | Untested |
| 24 | `COM-ADMIN-0024` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / pageSize vượt max (500) / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0024] | Major | Untested |
| 25 | `COM-ADMIN-0025` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / pageSize vượt max (500) / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0025] | Major | Untested |
| 26 | `COM-ADMIN-0026` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / page âm (-2) / có mixed feedback (>50 bản ghi) [COM-ADMIN-0026] | Major | Untested |
| 27 | `COM-ADMIN-0027` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / page âm (-2) / DB không có feedback [COM-ADMIN-0027] | Major | Untested |
| 28 | `COM-ADMIN-0028` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / page âm (-2) / có PII email người gửi [COM-ADMIN-0028] | Major | Untested |
| 29 | `COM-ADMIN-0029` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / page âm (-2) / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0029] | Major | Untested |
| 30 | `COM-ADMIN-0030` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / page âm (-2) / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0030] | Major | Untested |
| 31 | `COM-ADMIN-0031` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / page vượt cuối (9999) / có mixed feedback (>50 bản ghi) [COM-ADMIN-0031] | Major | Untested |
| 32 | `COM-ADMIN-0032` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / page vượt cuối (9999) / DB không có feedback [COM-ADMIN-0032] | Major | Untested |
| 33 | `COM-ADMIN-0033` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / page vượt cuối (9999) / có PII email người gửi [COM-ADMIN-0033] | Major | Untested |
| 34 | `COM-ADMIN-0034` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / page vượt cuối (9999) / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0034] | Major | Untested |
| 35 | `COM-ADMIN-0035` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / page vượt cuối (9999) / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0035] | Major | Untested |
| 36 | `COM-ADMIN-0036` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / mặc định page / có mixed feedback (>50 bản ghi) [COM-ADMIN-0036] | Major | Untested |
| 37 | `COM-ADMIN-0037` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / mặc định page / DB không có feedback [COM-ADMIN-0037] | Major | Untested |
| 38 | `COM-ADMIN-0038` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / mặc định page / có PII email người gửi [COM-ADMIN-0038] | Major | Untested |
| 39 | `COM-ADMIN-0039` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / mặc định page / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0039] | Major | Untested |
| 40 | `COM-ADMIN-0040` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / mặc định page / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0040] | Major | Untested |
| 41 | `COM-ADMIN-0041` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / lọc Recipe / có mixed feedback (>50 bản ghi) [COM-ADMIN-0041] | Major | Untested |
| 42 | `COM-ADMIN-0042` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / lọc Recipe / DB không có feedback [COM-ADMIN-0042] | Major | Untested |
| 43 | `COM-ADMIN-0043` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / lọc Recipe / có PII email người gửi [COM-ADMIN-0043] | Major | Untested |
| 44 | `COM-ADMIN-0044` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / lọc Recipe / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0044] | Major | Untested |
| 45 | `COM-ADMIN-0045` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / lọc Recipe / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0045] | Major | Untested |
| 46 | `COM-ADMIN-0046` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / lọc GENERAL / có mixed feedback (>50 bản ghi) [COM-ADMIN-0046] | Major | Untested |
| 47 | `COM-ADMIN-0047` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / lọc GENERAL / DB không có feedback [COM-ADMIN-0047] | Major | Untested |
| 48 | `COM-ADMIN-0048` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / lọc GENERAL / có PII email người gửi [COM-ADMIN-0048] | Major | Untested |
| 49 | `COM-ADMIN-0049` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / lọc GENERAL / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0049] | Major | Untested |
| 50 | `COM-ADMIN-0050` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / lọc GENERAL / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0050] | Major | Untested |
| 51 | `COM-ADMIN-0051` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / filter không xác định / có mixed feedback (>50 bản ghi) [COM-ADMIN-0051] | Major | Untested |
| 52 | `COM-ADMIN-0052` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / filter không xác định / DB không có feedback [COM-ADMIN-0052] | Major | Untested |
| 53 | `COM-ADMIN-0053` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / filter không xác định / có PII email người gửi [COM-ADMIN-0053] | Major | Untested |
| 54 | `COM-ADMIN-0054` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / filter không xác định / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0054] | Major | Untested |
| 55 | `COM-ADMIN-0055` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / filter không xác định / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0055] | Major | Untested |
| 56 | `COM-ADMIN-0056` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / pageSize vượt max (500) / có mixed feedback (>50 bản ghi) [COM-ADMIN-0056] | Major | Untested |
| 57 | `COM-ADMIN-0057` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / pageSize vượt max (500) / DB không có feedback [COM-ADMIN-0057] | Major | Untested |
| 58 | `COM-ADMIN-0058` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / pageSize vượt max (500) / có PII email người gửi [COM-ADMIN-0058] | Major | Untested |
| 59 | `COM-ADMIN-0059` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / pageSize vượt max (500) / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0059] | Major | Untested |
| 60 | `COM-ADMIN-0060` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / pageSize vượt max (500) / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0060] | Major | Untested |
| 61 | `COM-ADMIN-0061` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / page âm (-2) / có mixed feedback (>50 bản ghi) [COM-ADMIN-0061] | Major | Untested |
| 62 | `COM-ADMIN-0062` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / page âm (-2) / DB không có feedback [COM-ADMIN-0062] | Major | Untested |
| 63 | `COM-ADMIN-0063` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / page âm (-2) / có PII email người gửi [COM-ADMIN-0063] | Major | Untested |
| 64 | `COM-ADMIN-0064` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / page âm (-2) / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0064] | Major | Untested |
| 65 | `COM-ADMIN-0065` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / page âm (-2) / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0065] | Major | Untested |
| 66 | `COM-ADMIN-0066` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / page vượt cuối (9999) / có mixed feedback (>50 bản ghi) [COM-ADMIN-0066] | Major | Untested |
| 67 | `COM-ADMIN-0067` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / page vượt cuối (9999) / DB không có feedback [COM-ADMIN-0067] | Major | Untested |
| 68 | `COM-ADMIN-0068` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / page vượt cuối (9999) / có PII email người gửi [COM-ADMIN-0068] | Major | Untested |
| 69 | `COM-ADMIN-0069` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / page vượt cuối (9999) / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0069] | Major | Untested |
| 70 | `COM-ADMIN-0070` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / page vượt cuối (9999) / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0070] | Major | Untested |
| 71 | `COM-ADMIN-0071` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / mặc định page / có mixed feedback (>50 bản ghi) [COM-ADMIN-0071] | Major | Untested |
| 72 | `COM-ADMIN-0072` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / mặc định page / DB không có feedback [COM-ADMIN-0072] | Major | Untested |
| 73 | `COM-ADMIN-0073` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / mặc định page / có PII email người gửi [COM-ADMIN-0073] | Major | Untested |
| 74 | `COM-ADMIN-0074` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / mặc định page / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0074] | Major | Untested |
| 75 | `COM-ADMIN-0075` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / mặc định page / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0075] | Major | Untested |
| 76 | `COM-ADMIN-0076` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / lọc Recipe / có mixed feedback (>50 bản ghi) [COM-ADMIN-0076] | Major | Untested |
| 77 | `COM-ADMIN-0077` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / lọc Recipe / DB không có feedback [COM-ADMIN-0077] | Major | Untested |
| 78 | `COM-ADMIN-0078` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / lọc Recipe / có PII email người gửi [COM-ADMIN-0078] | Major | Untested |
| 79 | `COM-ADMIN-0079` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / lọc Recipe / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0079] | Major | Untested |
| 80 | `COM-ADMIN-0080` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / lọc Recipe / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0080] | Major | Untested |
| 81 | `COM-ADMIN-0081` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / lọc GENERAL / có mixed feedback (>50 bản ghi) [COM-ADMIN-0081] | Major | Untested |
| 82 | `COM-ADMIN-0082` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / lọc GENERAL / DB không có feedback [COM-ADMIN-0082] | Major | Untested |
| 83 | `COM-ADMIN-0083` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / lọc GENERAL / có PII email người gửi [COM-ADMIN-0083] | Major | Untested |
| 84 | `COM-ADMIN-0084` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / lọc GENERAL / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0084] | Major | Untested |
| 85 | `COM-ADMIN-0085` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / lọc GENERAL / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0085] | Major | Untested |
| 86 | `COM-ADMIN-0086` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / filter không xác định / có mixed feedback (>50 bản ghi) [COM-ADMIN-0086] | Major | Untested |
| 87 | `COM-ADMIN-0087` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / filter không xác định / DB không có feedback [COM-ADMIN-0087] | Major | Untested |
| 88 | `COM-ADMIN-0088` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / filter không xác định / có PII email người gửi [COM-ADMIN-0088] | Major | Untested |
| 89 | `COM-ADMIN-0089` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / filter không xác định / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0089] | Major | Untested |
| 90 | `COM-ADMIN-0090` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / filter không xác định / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0090] | Major | Untested |
| 91 | `COM-ADMIN-0091` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / pageSize vượt max (500) / có mixed feedback (>50 bản ghi) [COM-ADMIN-0091] | Major | Untested |
| 92 | `COM-ADMIN-0092` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / pageSize vượt max (500) / DB không có feedback [COM-ADMIN-0092] | Major | Untested |
| 93 | `COM-ADMIN-0093` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / pageSize vượt max (500) / có PII email người gửi [COM-ADMIN-0093] | Major | Untested |
| 94 | `COM-ADMIN-0094` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / pageSize vượt max (500) / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0094] | Major | Untested |
| 95 | `COM-ADMIN-0095` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / pageSize vượt max (500) / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0095] | Major | Untested |
| 96 | `COM-ADMIN-0096` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / page âm (-2) / có mixed feedback (>50 bản ghi) [COM-ADMIN-0096] | Major | Untested |
| 97 | `COM-ADMIN-0097` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / page âm (-2) / DB không có feedback [COM-ADMIN-0097] | Major | Untested |
| 98 | `COM-ADMIN-0098` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / page âm (-2) / có PII email người gửi [COM-ADMIN-0098] | Major | Untested |
| 99 | `COM-ADMIN-0099` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / page âm (-2) / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0099] | Major | Untested |
| 100 | `COM-ADMIN-0100` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / page âm (-2) / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0100] | Major | Untested |
| 101 | `COM-ADMIN-0101` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / page vượt cuối (9999) / có mixed feedback (>50 bản ghi) [COM-ADMIN-0101] | Major | Untested |
| 102 | `COM-ADMIN-0102` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / page vượt cuối (9999) / DB không có feedback [COM-ADMIN-0102] | Major | Untested |
| 103 | `COM-ADMIN-0103` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / page vượt cuối (9999) / có PII email người gửi [COM-ADMIN-0103] | Major | Untested |
| 104 | `COM-ADMIN-0104` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / page vượt cuối (9999) / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0104] | Major | Untested |
| 105 | `COM-ADMIN-0105` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / page vượt cuối (9999) / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0105] | Major | Untested |
| 106 | `COM-ADMIN-0106` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / mặc định page / có mixed feedback (>50 bản ghi) [COM-ADMIN-0106] | Major | Untested |
| 107 | `COM-ADMIN-0107` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / mặc định page / DB không có feedback [COM-ADMIN-0107] | Major | Untested |
| 108 | `COM-ADMIN-0108` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / mặc định page / có PII email người gửi [COM-ADMIN-0108] | Major | Untested |
| 109 | `COM-ADMIN-0109` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / mặc định page / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0109] | Major | Untested |
| 110 | `COM-ADMIN-0110` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / mặc định page / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0110] | Major | Untested |
| 111 | `COM-ADMIN-0111` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / lọc Recipe / có mixed feedback (>50 bản ghi) [COM-ADMIN-0111] | Major | Untested |
| 112 | `COM-ADMIN-0112` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / lọc Recipe / DB không có feedback [COM-ADMIN-0112] | Major | Untested |
| 113 | `COM-ADMIN-0113` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / lọc Recipe / có PII email người gửi [COM-ADMIN-0113] | Major | Untested |
| 114 | `COM-ADMIN-0114` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / lọc Recipe / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0114] | Major | Untested |
| 115 | `COM-ADMIN-0115` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / lọc Recipe / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0115] | Major | Untested |
| 116 | `COM-ADMIN-0116` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / lọc GENERAL / có mixed feedback (>50 bản ghi) [COM-ADMIN-0116] | Major | Untested |
| 117 | `COM-ADMIN-0117` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / lọc GENERAL / DB không có feedback [COM-ADMIN-0117] | Major | Untested |
| 118 | `COM-ADMIN-0118` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / lọc GENERAL / có PII email người gửi [COM-ADMIN-0118] | Major | Untested |
| 119 | `COM-ADMIN-0119` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / lọc GENERAL / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0119] | Major | Untested |
| 120 | `COM-ADMIN-0120` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / lọc GENERAL / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0120] | Major | Untested |
| 121 | `COM-ADMIN-0121` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / filter không xác định / có mixed feedback (>50 bản ghi) [COM-ADMIN-0121] | Major | Untested |
| 122 | `COM-ADMIN-0122` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / filter không xác định / DB không có feedback [COM-ADMIN-0122] | Major | Untested |
| 123 | `COM-ADMIN-0123` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / filter không xác định / có PII email người gửi [COM-ADMIN-0123] | Major | Untested |
| 124 | `COM-ADMIN-0124` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / filter không xác định / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0124] | Major | Untested |
| 125 | `COM-ADMIN-0125` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / filter không xác định / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0125] | Major | Untested |
| 126 | `COM-ADMIN-0126` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / pageSize vượt max (500) / có mixed feedback (>50 bản ghi) [COM-ADMIN-0126] | Major | Untested |
| 127 | `COM-ADMIN-0127` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / pageSize vượt max (500) / DB không có feedback [COM-ADMIN-0127] | Major | Untested |
| 128 | `COM-ADMIN-0128` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / pageSize vượt max (500) / có PII email người gửi [COM-ADMIN-0128] | Major | Untested |
| 129 | `COM-ADMIN-0129` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / pageSize vượt max (500) / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0129] | Major | Untested |
| 130 | `COM-ADMIN-0130` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / pageSize vượt max (500) / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0130] | Major | Untested |
| 131 | `COM-ADMIN-0131` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / page âm (-2) / có mixed feedback (>50 bản ghi) [COM-ADMIN-0131] | Major | Untested |
| 132 | `COM-ADMIN-0132` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / page âm (-2) / DB không có feedback [COM-ADMIN-0132] | Major | Untested |
| 133 | `COM-ADMIN-0133` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / page âm (-2) / có PII email người gửi [COM-ADMIN-0133] | Major | Untested |
| 134 | `COM-ADMIN-0134` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / page âm (-2) / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0134] | Major | Untested |
| 135 | `COM-ADMIN-0135` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / page âm (-2) / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0135] | Major | Untested |
| 136 | `COM-ADMIN-0136` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / page vượt cuối (9999) / có mixed feedback (>50 bản ghi) [COM-ADMIN-0136] | Major | Untested |
| 137 | `COM-ADMIN-0137` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / page vượt cuối (9999) / DB không có feedback [COM-ADMIN-0137] | Major | Untested |
| 138 | `COM-ADMIN-0138` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / page vượt cuối (9999) / có PII email người gửi [COM-ADMIN-0138] | Major | Untested |
| 139 | `COM-ADMIN-0139` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / page vượt cuối (9999) / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0139] | Major | Untested |
| 140 | `COM-ADMIN-0140` | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / page vượt cuối (9999) / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0140] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. COM-ADMIN-0001 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / mặc định page / có mixed feedback (>50 bản ghi) [COM-ADMIN-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0001 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / mặc định page / có mixed feedback (>50 bản ghi) [COM-ADMIN-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với chưa xác thực / mặc định page / có mixed feedback (>50 bản ghi). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'mặc định page': page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có mixed feedback (>50 bản ghi)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: page=1&pageSize=10. Fixture/precondition: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 2. COM-ADMIN-0002 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / mặc định page / DB không có feedback [COM-ADMIN-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0002 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / mặc định page / DB không có feedback [COM-ADMIN-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với chưa xác thực / mặc định page / DB không có feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: bảng Feedbacks trống (0 dòng). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'mặc định page': page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB không có feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: page=1&pageSize=10. Fixture/precondition: bảng Feedbacks trống (0 dòng). Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 3. COM-ADMIN-0003 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / mặc định page / có PII email người gửi [COM-ADMIN-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0003 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / mặc định page / có PII email người gửi [COM-ADMIN-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với chưa xác thực / mặc định page / có PII email người gửi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: feedback chứa senderEmail='qa.private@example.test'. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'mặc định page': page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có PII email người gửi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: page=1&pageSize=10. Fixture/precondition: feedback chứa senderEmail='qa.private@example.test'. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 4. COM-ADMIN-0004 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / mặc định page / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0004 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / mặc định page / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với chưa xác thực / mặc định page / gọi đọc lặp lại (idempotent GET). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/paged 2 lần liên tiếp. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'mặc định page': page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gọi đọc lặp lại (idempotent GET)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: page=1&pageSize=10. Fixture/precondition: gọi GET /api/feedbacks/paged 2 lần liên tiếp. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 5. COM-ADMIN-0005 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / mặc định page / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0005 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / mặc định page / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với chưa xác thực / mặc định page / ngay sau khi Admin xóa 1 feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'mặc định page': page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ngay sau khi Admin xóa 1 feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: page=1&pageSize=10. Fixture/precondition: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 6. COM-ADMIN-0006 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / lọc Recipe / có mixed feedback (>50 bản ghi) [COM-ADMIN-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0006 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / lọc Recipe / có mixed feedback (>50 bản ghi) [COM-ADMIN-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với chưa xác thực / lọc Recipe / có mixed feedback (>50 bản ghi). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'lọc Recipe': feedbackType=RECIPE&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có mixed feedback (>50 bản ghi)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: feedbackType=RECIPE&page=1&pageSize=10. Fixture/precondition: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 7. COM-ADMIN-0007 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / lọc Recipe / DB không có feedback [COM-ADMIN-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0007 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / lọc Recipe / DB không có feedback [COM-ADMIN-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với chưa xác thực / lọc Recipe / DB không có feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: bảng Feedbacks trống (0 dòng). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'lọc Recipe': feedbackType=RECIPE&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB không có feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: feedbackType=RECIPE&page=1&pageSize=10. Fixture/precondition: bảng Feedbacks trống (0 dòng). Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 8. COM-ADMIN-0008 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / lọc Recipe / có PII email người gửi [COM-ADMIN-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0008 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / lọc Recipe / có PII email người gửi [COM-ADMIN-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với chưa xác thực / lọc Recipe / có PII email người gửi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: feedback chứa senderEmail='qa.private@example.test'. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'lọc Recipe': feedbackType=RECIPE&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có PII email người gửi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: feedbackType=RECIPE&page=1&pageSize=10. Fixture/precondition: feedback chứa senderEmail='qa.private@example.test'. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 9. COM-ADMIN-0009 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / lọc Recipe / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0009 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / lọc Recipe / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với chưa xác thực / lọc Recipe / gọi đọc lặp lại (idempotent GET). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/paged 2 lần liên tiếp. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'lọc Recipe': feedbackType=RECIPE&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gọi đọc lặp lại (idempotent GET)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: feedbackType=RECIPE&page=1&pageSize=10. Fixture/precondition: gọi GET /api/feedbacks/paged 2 lần liên tiếp. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 10. COM-ADMIN-0010 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / lọc Recipe / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0010 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / lọc Recipe / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với chưa xác thực / lọc Recipe / ngay sau khi Admin xóa 1 feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'lọc Recipe': feedbackType=RECIPE&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ngay sau khi Admin xóa 1 feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: feedbackType=RECIPE&page=1&pageSize=10. Fixture/precondition: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 11. COM-ADMIN-0011 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / lọc GENERAL / có mixed feedback (>50 bản ghi) [COM-ADMIN-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0011 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / lọc GENERAL / có mixed feedback (>50 bản ghi) [COM-ADMIN-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với chưa xác thực / lọc GENERAL / có mixed feedback (>50 bản ghi). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'lọc GENERAL': feedbackType=GENERAL&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có mixed feedback (>50 bản ghi)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: feedbackType=GENERAL&page=1&pageSize=10. Fixture/precondition: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 12. COM-ADMIN-0012 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / lọc GENERAL / DB không có feedback [COM-ADMIN-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0012 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / lọc GENERAL / DB không có feedback [COM-ADMIN-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với chưa xác thực / lọc GENERAL / DB không có feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: bảng Feedbacks trống (0 dòng). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'lọc GENERAL': feedbackType=GENERAL&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB không có feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: feedbackType=GENERAL&page=1&pageSize=10. Fixture/precondition: bảng Feedbacks trống (0 dòng). Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 13. COM-ADMIN-0013 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / lọc GENERAL / có PII email người gửi [COM-ADMIN-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0013 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / lọc GENERAL / có PII email người gửi [COM-ADMIN-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với chưa xác thực / lọc GENERAL / có PII email người gửi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: feedback chứa senderEmail='qa.private@example.test'. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'lọc GENERAL': feedbackType=GENERAL&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có PII email người gửi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: feedbackType=GENERAL&page=1&pageSize=10. Fixture/precondition: feedback chứa senderEmail='qa.private@example.test'. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 14. COM-ADMIN-0014 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / lọc GENERAL / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0014 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / lọc GENERAL / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với chưa xác thực / lọc GENERAL / gọi đọc lặp lại (idempotent GET). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/paged 2 lần liên tiếp. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'lọc GENERAL': feedbackType=GENERAL&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gọi đọc lặp lại (idempotent GET)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: feedbackType=GENERAL&page=1&pageSize=10. Fixture/precondition: gọi GET /api/feedbacks/paged 2 lần liên tiếp. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 15. COM-ADMIN-0015 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / lọc GENERAL / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0015 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / lọc GENERAL / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với chưa xác thực / lọc GENERAL / ngay sau khi Admin xóa 1 feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'lọc GENERAL': feedbackType=GENERAL&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ngay sau khi Admin xóa 1 feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: feedbackType=GENERAL&page=1&pageSize=10. Fixture/precondition: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 16. COM-ADMIN-0016 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / filter không xác định / có mixed feedback (>50 bản ghi) [COM-ADMIN-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0016 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / filter không xác định / có mixed feedback (>50 bản ghi) [COM-ADMIN-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với chưa xác thực / filter không xác định / có mixed feedback (>50 bản ghi). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'filter không xác định': feedbackType=UNKNOWN&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có mixed feedback (>50 bản ghi)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: feedbackType=UNKNOWN&page=1&pageSize=10. Fixture/precondition: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 17. COM-ADMIN-0017 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / filter không xác định / DB không có feedback [COM-ADMIN-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0017 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / filter không xác định / DB không có feedback [COM-ADMIN-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với chưa xác thực / filter không xác định / DB không có feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: bảng Feedbacks trống (0 dòng). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'filter không xác định': feedbackType=UNKNOWN&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB không có feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: feedbackType=UNKNOWN&page=1&pageSize=10. Fixture/precondition: bảng Feedbacks trống (0 dòng). Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 18. COM-ADMIN-0018 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / filter không xác định / có PII email người gửi [COM-ADMIN-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0018 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / filter không xác định / có PII email người gửi [COM-ADMIN-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với chưa xác thực / filter không xác định / có PII email người gửi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: feedback chứa senderEmail='qa.private@example.test'. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'filter không xác định': feedbackType=UNKNOWN&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có PII email người gửi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: feedbackType=UNKNOWN&page=1&pageSize=10. Fixture/precondition: feedback chứa senderEmail='qa.private@example.test'. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 19. COM-ADMIN-0019 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / filter không xác định / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0019 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / filter không xác định / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với chưa xác thực / filter không xác định / gọi đọc lặp lại (idempotent GET). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/paged 2 lần liên tiếp. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'filter không xác định': feedbackType=UNKNOWN&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gọi đọc lặp lại (idempotent GET)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: feedbackType=UNKNOWN&page=1&pageSize=10. Fixture/precondition: gọi GET /api/feedbacks/paged 2 lần liên tiếp. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 20. COM-ADMIN-0020 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / filter không xác định / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0020 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / filter không xác định / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với chưa xác thực / filter không xác định / ngay sau khi Admin xóa 1 feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'filter không xác định': feedbackType=UNKNOWN&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ngay sau khi Admin xóa 1 feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: feedbackType=UNKNOWN&page=1&pageSize=10. Fixture/precondition: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 21. COM-ADMIN-0021 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / pageSize vượt max (500) / có mixed feedback (>50 bản ghi) [COM-ADMIN-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0021 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / pageSize vượt max (500) / có mixed feedback (>50 bản ghi) [COM-ADMIN-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với chưa xác thực / pageSize vượt max (500) / có mixed feedback (>50 bản ghi). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'pageSize vượt max (500)': page=1&pageSize=500. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có mixed feedback (>50 bản ghi)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: page=1&pageSize=500. Fixture/precondition: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 22. COM-ADMIN-0022 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / pageSize vượt max (500) / DB không có feedback [COM-ADMIN-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0022 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / pageSize vượt max (500) / DB không có feedback [COM-ADMIN-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với chưa xác thực / pageSize vượt max (500) / DB không có feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: bảng Feedbacks trống (0 dòng). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'pageSize vượt max (500)': page=1&pageSize=500. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB không có feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: page=1&pageSize=500. Fixture/precondition: bảng Feedbacks trống (0 dòng). Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 23. COM-ADMIN-0023 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / pageSize vượt max (500) / có PII email người gửi [COM-ADMIN-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0023 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / pageSize vượt max (500) / có PII email người gửi [COM-ADMIN-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với chưa xác thực / pageSize vượt max (500) / có PII email người gửi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: feedback chứa senderEmail='qa.private@example.test'. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'pageSize vượt max (500)': page=1&pageSize=500. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có PII email người gửi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: page=1&pageSize=500. Fixture/precondition: feedback chứa senderEmail='qa.private@example.test'. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 24. COM-ADMIN-0024 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / pageSize vượt max (500) / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0024 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / pageSize vượt max (500) / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với chưa xác thực / pageSize vượt max (500) / gọi đọc lặp lại (idempotent GET). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/paged 2 lần liên tiếp. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'pageSize vượt max (500)': page=1&pageSize=500. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gọi đọc lặp lại (idempotent GET)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: page=1&pageSize=500. Fixture/precondition: gọi GET /api/feedbacks/paged 2 lần liên tiếp. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 25. COM-ADMIN-0025 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / pageSize vượt max (500) / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0025 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / pageSize vượt max (500) / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với chưa xác thực / pageSize vượt max (500) / ngay sau khi Admin xóa 1 feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'pageSize vượt max (500)': page=1&pageSize=500. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ngay sau khi Admin xóa 1 feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: page=1&pageSize=500. Fixture/precondition: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 26. COM-ADMIN-0026 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / page âm (-2) / có mixed feedback (>50 bản ghi) [COM-ADMIN-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0026 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / page âm (-2) / có mixed feedback (>50 bản ghi) [COM-ADMIN-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với chưa xác thực / page âm (-2) / có mixed feedback (>50 bản ghi). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'page âm (-2)': page=-2&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có mixed feedback (>50 bản ghi)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: page=-2&pageSize=10. Fixture/precondition: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 27. COM-ADMIN-0027 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / page âm (-2) / DB không có feedback [COM-ADMIN-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0027 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / page âm (-2) / DB không có feedback [COM-ADMIN-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với chưa xác thực / page âm (-2) / DB không có feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: bảng Feedbacks trống (0 dòng). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'page âm (-2)': page=-2&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB không có feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: page=-2&pageSize=10. Fixture/precondition: bảng Feedbacks trống (0 dòng). Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 28. COM-ADMIN-0028 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / page âm (-2) / có PII email người gửi [COM-ADMIN-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0028 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / page âm (-2) / có PII email người gửi [COM-ADMIN-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với chưa xác thực / page âm (-2) / có PII email người gửi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: feedback chứa senderEmail='qa.private@example.test'. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'page âm (-2)': page=-2&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có PII email người gửi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: page=-2&pageSize=10. Fixture/precondition: feedback chứa senderEmail='qa.private@example.test'. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 29. COM-ADMIN-0029 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / page âm (-2) / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0029 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / page âm (-2) / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với chưa xác thực / page âm (-2) / gọi đọc lặp lại (idempotent GET). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/paged 2 lần liên tiếp. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'page âm (-2)': page=-2&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gọi đọc lặp lại (idempotent GET)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: page=-2&pageSize=10. Fixture/precondition: gọi GET /api/feedbacks/paged 2 lần liên tiếp. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 30. COM-ADMIN-0030 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / page âm (-2) / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0030 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / page âm (-2) / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với chưa xác thực / page âm (-2) / ngay sau khi Admin xóa 1 feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'page âm (-2)': page=-2&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ngay sau khi Admin xóa 1 feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: page=-2&pageSize=10. Fixture/precondition: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 31. COM-ADMIN-0031 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / page vượt cuối (9999) / có mixed feedback (>50 bản ghi) [COM-ADMIN-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0031 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / page vượt cuối (9999) / có mixed feedback (>50 bản ghi) [COM-ADMIN-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với chưa xác thực / page vượt cuối (9999) / có mixed feedback (>50 bản ghi). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'page vượt cuối (9999)': page=9999&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có mixed feedback (>50 bản ghi)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: page=9999&pageSize=10. Fixture/precondition: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 32. COM-ADMIN-0032 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / page vượt cuối (9999) / DB không có feedback [COM-ADMIN-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0032 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / page vượt cuối (9999) / DB không có feedback [COM-ADMIN-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với chưa xác thực / page vượt cuối (9999) / DB không có feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: bảng Feedbacks trống (0 dòng). 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'page vượt cuối (9999)': page=9999&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB không có feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: page=9999&pageSize=10. Fixture/precondition: bảng Feedbacks trống (0 dòng). Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 33. COM-ADMIN-0033 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / page vượt cuối (9999) / có PII email người gửi [COM-ADMIN-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0033 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / page vượt cuối (9999) / có PII email người gửi [COM-ADMIN-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với chưa xác thực / page vượt cuối (9999) / có PII email người gửi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: feedback chứa senderEmail='qa.private@example.test'. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'page vượt cuối (9999)': page=9999&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có PII email người gửi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: page=9999&pageSize=10. Fixture/precondition: feedback chứa senderEmail='qa.private@example.test'. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 34. COM-ADMIN-0034 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / page vượt cuối (9999) / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0034 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / page vượt cuối (9999) / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với chưa xác thực / page vượt cuối (9999) / gọi đọc lặp lại (idempotent GET). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/paged 2 lần liên tiếp. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'page vượt cuối (9999)': page=9999&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gọi đọc lặp lại (idempotent GET)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: page=9999&pageSize=10. Fixture/precondition: gọi GET /api/feedbacks/paged 2 lần liên tiếp. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 35. COM-ADMIN-0035 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / page vượt cuối (9999) / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0035 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — chưa xác thực / page vượt cuối (9999) / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với chưa xác thực / page vượt cuối (9999) / ngay sau khi Admin xóa 1 feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. 2) Thiết lập xác thực cho 'chưa xác thực' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'page vượt cuối (9999)': page=9999&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ngay sau khi Admin xóa 1 feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: chưa xác thực; auth: không gửi Authorization. Request: page=9999&pageSize=10. Fixture/precondition: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'chưa xác thực', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 36. COM-ADMIN-0036 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / mặc định page / có mixed feedback (>50 bản ghi) [COM-ADMIN-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0036 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / mặc định page / có mixed feedback (>50 bản ghi) [COM-ADMIN-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Member không có quyền Admin / mặc định page / có mixed feedback (>50 bản ghi). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'mặc định page': page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có mixed feedback (>50 bản ghi)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: page=1&pageSize=10. Fixture/precondition: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 37. COM-ADMIN-0037 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / mặc định page / DB không có feedback [COM-ADMIN-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0037 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / mặc định page / DB không có feedback [COM-ADMIN-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Member không có quyền Admin / mặc định page / DB không có feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: bảng Feedbacks trống (0 dòng). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'mặc định page': page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB không có feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: page=1&pageSize=10. Fixture/precondition: bảng Feedbacks trống (0 dòng). Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 38. COM-ADMIN-0038 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / mặc định page / có PII email người gửi [COM-ADMIN-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0038 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / mặc định page / có PII email người gửi [COM-ADMIN-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Member không có quyền Admin / mặc định page / có PII email người gửi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: feedback chứa senderEmail='qa.private@example.test'. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'mặc định page': page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có PII email người gửi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: page=1&pageSize=10. Fixture/precondition: feedback chứa senderEmail='qa.private@example.test'. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 39. COM-ADMIN-0039 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / mặc định page / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0039 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / mặc định page / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Member không có quyền Admin / mặc định page / gọi đọc lặp lại (idempotent GET). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/paged 2 lần liên tiếp. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'mặc định page': page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gọi đọc lặp lại (idempotent GET)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: page=1&pageSize=10. Fixture/precondition: gọi GET /api/feedbacks/paged 2 lần liên tiếp. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 40. COM-ADMIN-0040 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / mặc định page / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0040 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / mặc định page / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Member không có quyền Admin / mặc định page / ngay sau khi Admin xóa 1 feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'mặc định page': page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ngay sau khi Admin xóa 1 feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: page=1&pageSize=10. Fixture/precondition: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 41. COM-ADMIN-0041 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / lọc Recipe / có mixed feedback (>50 bản ghi) [COM-ADMIN-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0041 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / lọc Recipe / có mixed feedback (>50 bản ghi) [COM-ADMIN-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Member không có quyền Admin / lọc Recipe / có mixed feedback (>50 bản ghi). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'lọc Recipe': feedbackType=RECIPE&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có mixed feedback (>50 bản ghi)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: feedbackType=RECIPE&page=1&pageSize=10. Fixture/precondition: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 42. COM-ADMIN-0042 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / lọc Recipe / DB không có feedback [COM-ADMIN-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0042 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / lọc Recipe / DB không có feedback [COM-ADMIN-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Member không có quyền Admin / lọc Recipe / DB không có feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: bảng Feedbacks trống (0 dòng). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'lọc Recipe': feedbackType=RECIPE&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB không có feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: feedbackType=RECIPE&page=1&pageSize=10. Fixture/precondition: bảng Feedbacks trống (0 dòng). Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 43. COM-ADMIN-0043 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / lọc Recipe / có PII email người gửi [COM-ADMIN-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0043 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / lọc Recipe / có PII email người gửi [COM-ADMIN-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Member không có quyền Admin / lọc Recipe / có PII email người gửi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: feedback chứa senderEmail='qa.private@example.test'. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'lọc Recipe': feedbackType=RECIPE&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có PII email người gửi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: feedbackType=RECIPE&page=1&pageSize=10. Fixture/precondition: feedback chứa senderEmail='qa.private@example.test'. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 44. COM-ADMIN-0044 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / lọc Recipe / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0044 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / lọc Recipe / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Member không có quyền Admin / lọc Recipe / gọi đọc lặp lại (idempotent GET). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/paged 2 lần liên tiếp. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'lọc Recipe': feedbackType=RECIPE&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gọi đọc lặp lại (idempotent GET)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: feedbackType=RECIPE&page=1&pageSize=10. Fixture/precondition: gọi GET /api/feedbacks/paged 2 lần liên tiếp. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 45. COM-ADMIN-0045 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / lọc Recipe / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0045 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / lọc Recipe / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Member không có quyền Admin / lọc Recipe / ngay sau khi Admin xóa 1 feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'lọc Recipe': feedbackType=RECIPE&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ngay sau khi Admin xóa 1 feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: feedbackType=RECIPE&page=1&pageSize=10. Fixture/precondition: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 46. COM-ADMIN-0046 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / lọc GENERAL / có mixed feedback (>50 bản ghi) [COM-ADMIN-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0046 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / lọc GENERAL / có mixed feedback (>50 bản ghi) [COM-ADMIN-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Member không có quyền Admin / lọc GENERAL / có mixed feedback (>50 bản ghi). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'lọc GENERAL': feedbackType=GENERAL&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có mixed feedback (>50 bản ghi)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: feedbackType=GENERAL&page=1&pageSize=10. Fixture/precondition: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 47. COM-ADMIN-0047 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / lọc GENERAL / DB không có feedback [COM-ADMIN-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0047 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / lọc GENERAL / DB không có feedback [COM-ADMIN-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Member không có quyền Admin / lọc GENERAL / DB không có feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: bảng Feedbacks trống (0 dòng). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'lọc GENERAL': feedbackType=GENERAL&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB không có feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: feedbackType=GENERAL&page=1&pageSize=10. Fixture/precondition: bảng Feedbacks trống (0 dòng). Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 48. COM-ADMIN-0048 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / lọc GENERAL / có PII email người gửi [COM-ADMIN-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0048 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / lọc GENERAL / có PII email người gửi [COM-ADMIN-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Member không có quyền Admin / lọc GENERAL / có PII email người gửi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: feedback chứa senderEmail='qa.private@example.test'. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'lọc GENERAL': feedbackType=GENERAL&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có PII email người gửi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: feedbackType=GENERAL&page=1&pageSize=10. Fixture/precondition: feedback chứa senderEmail='qa.private@example.test'. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 49. COM-ADMIN-0049 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / lọc GENERAL / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0049 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / lọc GENERAL / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Member không có quyền Admin / lọc GENERAL / gọi đọc lặp lại (idempotent GET). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/paged 2 lần liên tiếp. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'lọc GENERAL': feedbackType=GENERAL&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gọi đọc lặp lại (idempotent GET)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: feedbackType=GENERAL&page=1&pageSize=10. Fixture/precondition: gọi GET /api/feedbacks/paged 2 lần liên tiếp. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 50. COM-ADMIN-0050 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / lọc GENERAL / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0050 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / lọc GENERAL / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Member không có quyền Admin / lọc GENERAL / ngay sau khi Admin xóa 1 feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'lọc GENERAL': feedbackType=GENERAL&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ngay sau khi Admin xóa 1 feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: feedbackType=GENERAL&page=1&pageSize=10. Fixture/precondition: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 51. COM-ADMIN-0051 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / filter không xác định / có mixed feedback (>50 bản ghi) [COM-ADMIN-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0051 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / filter không xác định / có mixed feedback (>50 bản ghi) [COM-ADMIN-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Member không có quyền Admin / filter không xác định / có mixed feedback (>50 bản ghi). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'filter không xác định': feedbackType=UNKNOWN&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có mixed feedback (>50 bản ghi)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: feedbackType=UNKNOWN&page=1&pageSize=10. Fixture/precondition: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 52. COM-ADMIN-0052 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / filter không xác định / DB không có feedback [COM-ADMIN-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0052 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / filter không xác định / DB không có feedback [COM-ADMIN-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Member không có quyền Admin / filter không xác định / DB không có feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: bảng Feedbacks trống (0 dòng). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'filter không xác định': feedbackType=UNKNOWN&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB không có feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: feedbackType=UNKNOWN&page=1&pageSize=10. Fixture/precondition: bảng Feedbacks trống (0 dòng). Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 53. COM-ADMIN-0053 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / filter không xác định / có PII email người gửi [COM-ADMIN-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0053 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / filter không xác định / có PII email người gửi [COM-ADMIN-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Member không có quyền Admin / filter không xác định / có PII email người gửi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: feedback chứa senderEmail='qa.private@example.test'. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'filter không xác định': feedbackType=UNKNOWN&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có PII email người gửi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: feedbackType=UNKNOWN&page=1&pageSize=10. Fixture/precondition: feedback chứa senderEmail='qa.private@example.test'. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 54. COM-ADMIN-0054 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / filter không xác định / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0054 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / filter không xác định / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Member không có quyền Admin / filter không xác định / gọi đọc lặp lại (idempotent GET). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/paged 2 lần liên tiếp. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'filter không xác định': feedbackType=UNKNOWN&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gọi đọc lặp lại (idempotent GET)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: feedbackType=UNKNOWN&page=1&pageSize=10. Fixture/precondition: gọi GET /api/feedbacks/paged 2 lần liên tiếp. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 55. COM-ADMIN-0055 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / filter không xác định / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0055 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / filter không xác định / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Member không có quyền Admin / filter không xác định / ngay sau khi Admin xóa 1 feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'filter không xác định': feedbackType=UNKNOWN&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ngay sau khi Admin xóa 1 feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: feedbackType=UNKNOWN&page=1&pageSize=10. Fixture/precondition: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 56. COM-ADMIN-0056 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / pageSize vượt max (500) / có mixed feedback (>50 bản ghi) [COM-ADMIN-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0056 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / pageSize vượt max (500) / có mixed feedback (>50 bản ghi) [COM-ADMIN-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Member không có quyền Admin / pageSize vượt max (500) / có mixed feedback (>50 bản ghi). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'pageSize vượt max (500)': page=1&pageSize=500. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có mixed feedback (>50 bản ghi)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: page=1&pageSize=500. Fixture/precondition: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 57. COM-ADMIN-0057 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / pageSize vượt max (500) / DB không có feedback [COM-ADMIN-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0057 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / pageSize vượt max (500) / DB không có feedback [COM-ADMIN-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Member không có quyền Admin / pageSize vượt max (500) / DB không có feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: bảng Feedbacks trống (0 dòng). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'pageSize vượt max (500)': page=1&pageSize=500. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB không có feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: page=1&pageSize=500. Fixture/precondition: bảng Feedbacks trống (0 dòng). Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 58. COM-ADMIN-0058 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / pageSize vượt max (500) / có PII email người gửi [COM-ADMIN-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0058 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / pageSize vượt max (500) / có PII email người gửi [COM-ADMIN-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Member không có quyền Admin / pageSize vượt max (500) / có PII email người gửi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: feedback chứa senderEmail='qa.private@example.test'. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'pageSize vượt max (500)': page=1&pageSize=500. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có PII email người gửi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: page=1&pageSize=500. Fixture/precondition: feedback chứa senderEmail='qa.private@example.test'. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 59. COM-ADMIN-0059 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / pageSize vượt max (500) / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0059 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / pageSize vượt max (500) / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Member không có quyền Admin / pageSize vượt max (500) / gọi đọc lặp lại (idempotent GET). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/paged 2 lần liên tiếp. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'pageSize vượt max (500)': page=1&pageSize=500. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gọi đọc lặp lại (idempotent GET)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: page=1&pageSize=500. Fixture/precondition: gọi GET /api/feedbacks/paged 2 lần liên tiếp. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 60. COM-ADMIN-0060 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / pageSize vượt max (500) / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0060 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / pageSize vượt max (500) / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Member không có quyền Admin / pageSize vượt max (500) / ngay sau khi Admin xóa 1 feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'pageSize vượt max (500)': page=1&pageSize=500. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ngay sau khi Admin xóa 1 feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: page=1&pageSize=500. Fixture/precondition: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 61. COM-ADMIN-0061 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / page âm (-2) / có mixed feedback (>50 bản ghi) [COM-ADMIN-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0061 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / page âm (-2) / có mixed feedback (>50 bản ghi) [COM-ADMIN-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Member không có quyền Admin / page âm (-2) / có mixed feedback (>50 bản ghi). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'page âm (-2)': page=-2&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có mixed feedback (>50 bản ghi)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: page=-2&pageSize=10. Fixture/precondition: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 62. COM-ADMIN-0062 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / page âm (-2) / DB không có feedback [COM-ADMIN-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0062 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / page âm (-2) / DB không có feedback [COM-ADMIN-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Member không có quyền Admin / page âm (-2) / DB không có feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: bảng Feedbacks trống (0 dòng). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'page âm (-2)': page=-2&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB không có feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: page=-2&pageSize=10. Fixture/precondition: bảng Feedbacks trống (0 dòng). Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 63. COM-ADMIN-0063 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / page âm (-2) / có PII email người gửi [COM-ADMIN-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0063 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / page âm (-2) / có PII email người gửi [COM-ADMIN-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Member không có quyền Admin / page âm (-2) / có PII email người gửi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: feedback chứa senderEmail='qa.private@example.test'. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'page âm (-2)': page=-2&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có PII email người gửi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: page=-2&pageSize=10. Fixture/precondition: feedback chứa senderEmail='qa.private@example.test'. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 64. COM-ADMIN-0064 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / page âm (-2) / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0064 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / page âm (-2) / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Member không có quyền Admin / page âm (-2) / gọi đọc lặp lại (idempotent GET). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/paged 2 lần liên tiếp. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'page âm (-2)': page=-2&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gọi đọc lặp lại (idempotent GET)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: page=-2&pageSize=10. Fixture/precondition: gọi GET /api/feedbacks/paged 2 lần liên tiếp. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 65. COM-ADMIN-0065 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / page âm (-2) / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0065 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / page âm (-2) / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Member không có quyền Admin / page âm (-2) / ngay sau khi Admin xóa 1 feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'page âm (-2)': page=-2&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ngay sau khi Admin xóa 1 feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: page=-2&pageSize=10. Fixture/precondition: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 66. COM-ADMIN-0066 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / page vượt cuối (9999) / có mixed feedback (>50 bản ghi) [COM-ADMIN-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0066 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / page vượt cuối (9999) / có mixed feedback (>50 bản ghi) [COM-ADMIN-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Member không có quyền Admin / page vượt cuối (9999) / có mixed feedback (>50 bản ghi). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'page vượt cuối (9999)': page=9999&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có mixed feedback (>50 bản ghi)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: page=9999&pageSize=10. Fixture/precondition: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 67. COM-ADMIN-0067 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / page vượt cuối (9999) / DB không có feedback [COM-ADMIN-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0067 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / page vượt cuối (9999) / DB không có feedback [COM-ADMIN-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Member không có quyền Admin / page vượt cuối (9999) / DB không có feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: bảng Feedbacks trống (0 dòng). 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'page vượt cuối (9999)': page=9999&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB không có feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: page=9999&pageSize=10. Fixture/precondition: bảng Feedbacks trống (0 dòng). Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 68. COM-ADMIN-0068 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / page vượt cuối (9999) / có PII email người gửi [COM-ADMIN-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0068 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / page vượt cuối (9999) / có PII email người gửi [COM-ADMIN-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Member không có quyền Admin / page vượt cuối (9999) / có PII email người gửi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: feedback chứa senderEmail='qa.private@example.test'. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'page vượt cuối (9999)': page=9999&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có PII email người gửi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: page=9999&pageSize=10. Fixture/precondition: feedback chứa senderEmail='qa.private@example.test'. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 69. COM-ADMIN-0069 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / page vượt cuối (9999) / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0069 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / page vượt cuối (9999) / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Member không có quyền Admin / page vượt cuối (9999) / gọi đọc lặp lại (idempotent GET). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/paged 2 lần liên tiếp. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'page vượt cuối (9999)': page=9999&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gọi đọc lặp lại (idempotent GET)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: page=9999&pageSize=10. Fixture/precondition: gọi GET /api/feedbacks/paged 2 lần liên tiếp. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 70. COM-ADMIN-0070 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / page vượt cuối (9999) / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0070 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Member không có quyền Admin / page vượt cuối (9999) / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Member không có quyền Admin / page vượt cuối (9999) / ngay sau khi Admin xóa 1 feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. 2) Thiết lập xác thực cho 'Member không có quyền Admin' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'page vượt cuối (9999)': page=9999&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ngay sau khi Admin xóa 1 feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member không có quyền Admin; auth: Bearer QA_MEMBER_ACTIVE. Request: page=9999&pageSize=10. Fixture/precondition: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối ngay tại tầng xác thực/phân quyền cho 'Member không có quyền Admin', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 71. COM-ADMIN-0071 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / mặc định page / có mixed feedback (>50 bản ghi) [COM-ADMIN-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0071 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / mặc định page / có mixed feedback (>50 bản ghi) [COM-ADMIN-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Admin / mặc định page / có mixed feedback (>50 bản ghi). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'mặc định page': page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có mixed feedback (>50 bản ghi)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: page=1&pageSize=10. Fixture/precondition: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | Admin gọi GET /api/feedbacks/paged?page=1&pageSize=10 trên 'có mixed feedback (>50 bản ghi)': HTTP 200; Admin nhận trang đầu sắp xếp CreatedAt/FeedbackId giảm dần. Chi tiết fixture: bộ lọc, thứ tự và tổng số trang tính chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 72. COM-ADMIN-0072 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / mặc định page / DB không có feedback [COM-ADMIN-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0072 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / mặc định page / DB không có feedback [COM-ADMIN-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Admin / mặc định page / DB không có feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: bảng Feedbacks trống (0 dòng). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'mặc định page': page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB không có feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: page=1&pageSize=10. Fixture/precondition: bảng Feedbacks trống (0 dòng). Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | Admin gọi GET /api/feedbacks/paged?page=1&pageSize=10 trên 'DB không có feedback': HTTP 200; Admin nhận trang đầu sắp xếp CreatedAt/FeedbackId giảm dần. Chi tiết fixture: trả items=[] và totalCount=0 an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 73. COM-ADMIN-0073 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / mặc định page / có PII email người gửi [COM-ADMIN-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0073 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / mặc định page / có PII email người gửi [COM-ADMIN-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Admin / mặc định page / có PII email người gửi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: feedback chứa senderEmail='qa.private@example.test'. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'mặc định page': page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có PII email người gửi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: page=1&pageSize=10. Fixture/precondition: feedback chứa senderEmail='qa.private@example.test'. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | Admin gọi GET /api/feedbacks/paged?page=1&pageSize=10 trên 'có PII email người gửi': HTTP 200; Admin nhận trang đầu sắp xếp CreatedAt/FeedbackId giảm dần. Chi tiết fixture: chỉ endpoint quản trị của Admin mới đọc được email phục vụ kiểm duyệt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 74. COM-ADMIN-0074 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / mặc định page / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0074 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / mặc định page / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Admin / mặc định page / gọi đọc lặp lại (idempotent GET). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/paged 2 lần liên tiếp. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'mặc định page': page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gọi đọc lặp lại (idempotent GET)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: page=1&pageSize=10. Fixture/precondition: gọi GET /api/feedbacks/paged 2 lần liên tiếp. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | Admin gọi GET /api/feedbacks/paged?page=1&pageSize=10 trên 'gọi đọc lặp lại (idempotent GET)': HTTP 200; Admin nhận trang đầu sắp xếp CreatedAt/FeedbackId giảm dần. Chi tiết fixture: thao tác chỉ đọc, không biến đổi DB hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 75. COM-ADMIN-0075 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / mặc định page / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0075 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / mặc định page / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Admin / mặc định page / ngay sau khi Admin xóa 1 feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'mặc định page': page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ngay sau khi Admin xóa 1 feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: page=1&pageSize=10. Fixture/precondition: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | Admin gọi GET /api/feedbacks/paged?page=1&pageSize=10 trên 'ngay sau khi Admin xóa 1 feedback': HTTP 200; Admin nhận trang đầu sắp xếp CreatedAt/FeedbackId giảm dần. Chi tiết fixture: bản ghi 501 biến mất khỏi kết quả phân trang và TotalCount giảm đúng 1. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 76. COM-ADMIN-0076 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / lọc Recipe / có mixed feedback (>50 bản ghi) [COM-ADMIN-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0076 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / lọc Recipe / có mixed feedback (>50 bản ghi) [COM-ADMIN-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Admin / lọc Recipe / có mixed feedback (>50 bản ghi). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'lọc Recipe': feedbackType=RECIPE&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có mixed feedback (>50 bản ghi)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: feedbackType=RECIPE&page=1&pageSize=10. Fixture/precondition: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | Admin gọi GET /api/feedbacks/paged?feedbackType=RECIPE&page=1&pageSize=10 trên 'có mixed feedback (>50 bản ghi)': HTTP 200; chỉ trả các feedback có RecipeId != null và TotalCount khớp tập lọc. Chi tiết fixture: bộ lọc, thứ tự và tổng số trang tính chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 77. COM-ADMIN-0077 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / lọc Recipe / DB không có feedback [COM-ADMIN-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0077 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / lọc Recipe / DB không có feedback [COM-ADMIN-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Admin / lọc Recipe / DB không có feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: bảng Feedbacks trống (0 dòng). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'lọc Recipe': feedbackType=RECIPE&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB không có feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: feedbackType=RECIPE&page=1&pageSize=10. Fixture/precondition: bảng Feedbacks trống (0 dòng). Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | Admin gọi GET /api/feedbacks/paged?feedbackType=RECIPE&page=1&pageSize=10 trên 'DB không có feedback': HTTP 200; chỉ trả các feedback có RecipeId != null và TotalCount khớp tập lọc. Chi tiết fixture: trả items=[] và totalCount=0 an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 78. COM-ADMIN-0078 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / lọc Recipe / có PII email người gửi [COM-ADMIN-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0078 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / lọc Recipe / có PII email người gửi [COM-ADMIN-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Admin / lọc Recipe / có PII email người gửi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: feedback chứa senderEmail='qa.private@example.test'. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'lọc Recipe': feedbackType=RECIPE&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có PII email người gửi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: feedbackType=RECIPE&page=1&pageSize=10. Fixture/precondition: feedback chứa senderEmail='qa.private@example.test'. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | Admin gọi GET /api/feedbacks/paged?feedbackType=RECIPE&page=1&pageSize=10 trên 'có PII email người gửi': HTTP 200; chỉ trả các feedback có RecipeId != null và TotalCount khớp tập lọc. Chi tiết fixture: chỉ endpoint quản trị của Admin mới đọc được email phục vụ kiểm duyệt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 79. COM-ADMIN-0079 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / lọc Recipe / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0079 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / lọc Recipe / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Admin / lọc Recipe / gọi đọc lặp lại (idempotent GET). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/paged 2 lần liên tiếp. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'lọc Recipe': feedbackType=RECIPE&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gọi đọc lặp lại (idempotent GET)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: feedbackType=RECIPE&page=1&pageSize=10. Fixture/precondition: gọi GET /api/feedbacks/paged 2 lần liên tiếp. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | Admin gọi GET /api/feedbacks/paged?feedbackType=RECIPE&page=1&pageSize=10 trên 'gọi đọc lặp lại (idempotent GET)': HTTP 200; chỉ trả các feedback có RecipeId != null và TotalCount khớp tập lọc. Chi tiết fixture: thao tác chỉ đọc, không biến đổi DB hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 80. COM-ADMIN-0080 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / lọc Recipe / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0080 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / lọc Recipe / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Admin / lọc Recipe / ngay sau khi Admin xóa 1 feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'lọc Recipe': feedbackType=RECIPE&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ngay sau khi Admin xóa 1 feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: feedbackType=RECIPE&page=1&pageSize=10. Fixture/precondition: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | Admin gọi GET /api/feedbacks/paged?feedbackType=RECIPE&page=1&pageSize=10 trên 'ngay sau khi Admin xóa 1 feedback': HTTP 200; chỉ trả các feedback có RecipeId != null và TotalCount khớp tập lọc. Chi tiết fixture: bản ghi 501 biến mất khỏi kết quả phân trang và TotalCount giảm đúng 1. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 81. COM-ADMIN-0081 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / lọc GENERAL / có mixed feedback (>50 bản ghi) [COM-ADMIN-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0081 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / lọc GENERAL / có mixed feedback (>50 bản ghi) [COM-ADMIN-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Admin / lọc GENERAL / có mixed feedback (>50 bản ghi). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'lọc GENERAL': feedbackType=GENERAL&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có mixed feedback (>50 bản ghi)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: feedbackType=GENERAL&page=1&pageSize=10. Fixture/precondition: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | Admin gọi GET /api/feedbacks/paged?feedbackType=GENERAL&page=1&pageSize=10 trên 'có mixed feedback (>50 bản ghi)': HTTP 200; chỉ trả các góp ý chung có RecipeId == null. Chi tiết fixture: bộ lọc, thứ tự và tổng số trang tính chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 82. COM-ADMIN-0082 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / lọc GENERAL / DB không có feedback [COM-ADMIN-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0082 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / lọc GENERAL / DB không có feedback [COM-ADMIN-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Admin / lọc GENERAL / DB không có feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: bảng Feedbacks trống (0 dòng). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'lọc GENERAL': feedbackType=GENERAL&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB không có feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: feedbackType=GENERAL&page=1&pageSize=10. Fixture/precondition: bảng Feedbacks trống (0 dòng). Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | Admin gọi GET /api/feedbacks/paged?feedbackType=GENERAL&page=1&pageSize=10 trên 'DB không có feedback': HTTP 200; chỉ trả các góp ý chung có RecipeId == null. Chi tiết fixture: trả items=[] và totalCount=0 an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 83. COM-ADMIN-0083 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / lọc GENERAL / có PII email người gửi [COM-ADMIN-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0083 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / lọc GENERAL / có PII email người gửi [COM-ADMIN-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Admin / lọc GENERAL / có PII email người gửi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: feedback chứa senderEmail='qa.private@example.test'. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'lọc GENERAL': feedbackType=GENERAL&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có PII email người gửi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: feedbackType=GENERAL&page=1&pageSize=10. Fixture/precondition: feedback chứa senderEmail='qa.private@example.test'. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | Admin gọi GET /api/feedbacks/paged?feedbackType=GENERAL&page=1&pageSize=10 trên 'có PII email người gửi': HTTP 200; chỉ trả các góp ý chung có RecipeId == null. Chi tiết fixture: chỉ endpoint quản trị của Admin mới đọc được email phục vụ kiểm duyệt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 84. COM-ADMIN-0084 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / lọc GENERAL / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0084 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / lọc GENERAL / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Admin / lọc GENERAL / gọi đọc lặp lại (idempotent GET). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/paged 2 lần liên tiếp. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'lọc GENERAL': feedbackType=GENERAL&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gọi đọc lặp lại (idempotent GET)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: feedbackType=GENERAL&page=1&pageSize=10. Fixture/precondition: gọi GET /api/feedbacks/paged 2 lần liên tiếp. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | Admin gọi GET /api/feedbacks/paged?feedbackType=GENERAL&page=1&pageSize=10 trên 'gọi đọc lặp lại (idempotent GET)': HTTP 200; chỉ trả các góp ý chung có RecipeId == null. Chi tiết fixture: thao tác chỉ đọc, không biến đổi DB hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 85. COM-ADMIN-0085 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / lọc GENERAL / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0085 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / lọc GENERAL / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Admin / lọc GENERAL / ngay sau khi Admin xóa 1 feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'lọc GENERAL': feedbackType=GENERAL&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ngay sau khi Admin xóa 1 feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: feedbackType=GENERAL&page=1&pageSize=10. Fixture/precondition: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | Admin gọi GET /api/feedbacks/paged?feedbackType=GENERAL&page=1&pageSize=10 trên 'ngay sau khi Admin xóa 1 feedback': HTTP 200; chỉ trả các góp ý chung có RecipeId == null. Chi tiết fixture: bản ghi 501 biến mất khỏi kết quả phân trang và TotalCount giảm đúng 1. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 86. COM-ADMIN-0086 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / filter không xác định / có mixed feedback (>50 bản ghi) [COM-ADMIN-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0086 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / filter không xác định / có mixed feedback (>50 bản ghi) [COM-ADMIN-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Admin / filter không xác định / có mixed feedback (>50 bản ghi). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'filter không xác định': feedbackType=UNKNOWN&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có mixed feedback (>50 bản ghi)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: feedbackType=UNKNOWN&page=1&pageSize=10. Fixture/precondition: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | Admin gọi GET /api/feedbacks/paged?feedbackType=UNKNOWN&page=1&pageSize=10 trên 'có mixed feedback (>50 bản ghi)': HTTP 200; service bỏ qua giá trị lọc lạ và trả tập mặc định không lỗi. Chi tiết fixture: bộ lọc, thứ tự và tổng số trang tính chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 87. COM-ADMIN-0087 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / filter không xác định / DB không có feedback [COM-ADMIN-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0087 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / filter không xác định / DB không có feedback [COM-ADMIN-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Admin / filter không xác định / DB không có feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: bảng Feedbacks trống (0 dòng). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'filter không xác định': feedbackType=UNKNOWN&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB không có feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: feedbackType=UNKNOWN&page=1&pageSize=10. Fixture/precondition: bảng Feedbacks trống (0 dòng). Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | Admin gọi GET /api/feedbacks/paged?feedbackType=UNKNOWN&page=1&pageSize=10 trên 'DB không có feedback': HTTP 200; service bỏ qua giá trị lọc lạ và trả tập mặc định không lỗi. Chi tiết fixture: trả items=[] và totalCount=0 an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 88. COM-ADMIN-0088 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / filter không xác định / có PII email người gửi [COM-ADMIN-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0088 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / filter không xác định / có PII email người gửi [COM-ADMIN-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Admin / filter không xác định / có PII email người gửi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: feedback chứa senderEmail='qa.private@example.test'. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'filter không xác định': feedbackType=UNKNOWN&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có PII email người gửi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: feedbackType=UNKNOWN&page=1&pageSize=10. Fixture/precondition: feedback chứa senderEmail='qa.private@example.test'. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | Admin gọi GET /api/feedbacks/paged?feedbackType=UNKNOWN&page=1&pageSize=10 trên 'có PII email người gửi': HTTP 200; service bỏ qua giá trị lọc lạ và trả tập mặc định không lỗi. Chi tiết fixture: chỉ endpoint quản trị của Admin mới đọc được email phục vụ kiểm duyệt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 89. COM-ADMIN-0089 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / filter không xác định / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0089 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / filter không xác định / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Admin / filter không xác định / gọi đọc lặp lại (idempotent GET). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/paged 2 lần liên tiếp. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'filter không xác định': feedbackType=UNKNOWN&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gọi đọc lặp lại (idempotent GET)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: feedbackType=UNKNOWN&page=1&pageSize=10. Fixture/precondition: gọi GET /api/feedbacks/paged 2 lần liên tiếp. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | Admin gọi GET /api/feedbacks/paged?feedbackType=UNKNOWN&page=1&pageSize=10 trên 'gọi đọc lặp lại (idempotent GET)': HTTP 200; service bỏ qua giá trị lọc lạ và trả tập mặc định không lỗi. Chi tiết fixture: thao tác chỉ đọc, không biến đổi DB hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 90. COM-ADMIN-0090 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / filter không xác định / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0090 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / filter không xác định / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Admin / filter không xác định / ngay sau khi Admin xóa 1 feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'filter không xác định': feedbackType=UNKNOWN&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ngay sau khi Admin xóa 1 feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: feedbackType=UNKNOWN&page=1&pageSize=10. Fixture/precondition: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | Admin gọi GET /api/feedbacks/paged?feedbackType=UNKNOWN&page=1&pageSize=10 trên 'ngay sau khi Admin xóa 1 feedback': HTTP 200; service bỏ qua giá trị lọc lạ và trả tập mặc định không lỗi. Chi tiết fixture: bản ghi 501 biến mất khỏi kết quả phân trang và TotalCount giảm đúng 1. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 91. COM-ADMIN-0091 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / pageSize vượt max (500) / có mixed feedback (>50 bản ghi) [COM-ADMIN-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0091 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / pageSize vượt max (500) / có mixed feedback (>50 bản ghi) [COM-ADMIN-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Admin / pageSize vượt max (500) / có mixed feedback (>50 bản ghi). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'pageSize vượt max (500)': page=1&pageSize=500. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có mixed feedback (>50 bản ghi)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: page=1&pageSize=500. Fixture/precondition: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | Admin gọi GET /api/feedbacks/paged?page=1&pageSize=500 trên 'có mixed feedback (>50 bản ghi)': HTTP 200; PageSize bị clamp tối đa <= 50 bản ghi. Chi tiết fixture: bộ lọc, thứ tự và tổng số trang tính chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 92. COM-ADMIN-0092 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / pageSize vượt max (500) / DB không có feedback [COM-ADMIN-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0092 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / pageSize vượt max (500) / DB không có feedback [COM-ADMIN-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Admin / pageSize vượt max (500) / DB không có feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: bảng Feedbacks trống (0 dòng). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'pageSize vượt max (500)': page=1&pageSize=500. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB không có feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: page=1&pageSize=500. Fixture/precondition: bảng Feedbacks trống (0 dòng). Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | Admin gọi GET /api/feedbacks/paged?page=1&pageSize=500 trên 'DB không có feedback': HTTP 200; PageSize bị clamp tối đa <= 50 bản ghi. Chi tiết fixture: trả items=[] và totalCount=0 an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 93. COM-ADMIN-0093 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / pageSize vượt max (500) / có PII email người gửi [COM-ADMIN-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0093 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / pageSize vượt max (500) / có PII email người gửi [COM-ADMIN-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Admin / pageSize vượt max (500) / có PII email người gửi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: feedback chứa senderEmail='qa.private@example.test'. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'pageSize vượt max (500)': page=1&pageSize=500. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có PII email người gửi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: page=1&pageSize=500. Fixture/precondition: feedback chứa senderEmail='qa.private@example.test'. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | Admin gọi GET /api/feedbacks/paged?page=1&pageSize=500 trên 'có PII email người gửi': HTTP 200; PageSize bị clamp tối đa <= 50 bản ghi. Chi tiết fixture: chỉ endpoint quản trị của Admin mới đọc được email phục vụ kiểm duyệt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 94. COM-ADMIN-0094 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / pageSize vượt max (500) / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0094 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / pageSize vượt max (500) / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Admin / pageSize vượt max (500) / gọi đọc lặp lại (idempotent GET). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/paged 2 lần liên tiếp. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'pageSize vượt max (500)': page=1&pageSize=500. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gọi đọc lặp lại (idempotent GET)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: page=1&pageSize=500. Fixture/precondition: gọi GET /api/feedbacks/paged 2 lần liên tiếp. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | Admin gọi GET /api/feedbacks/paged?page=1&pageSize=500 trên 'gọi đọc lặp lại (idempotent GET)': HTTP 200; PageSize bị clamp tối đa <= 50 bản ghi. Chi tiết fixture: thao tác chỉ đọc, không biến đổi DB hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 95. COM-ADMIN-0095 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / pageSize vượt max (500) / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0095 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / pageSize vượt max (500) / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Admin / pageSize vượt max (500) / ngay sau khi Admin xóa 1 feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'pageSize vượt max (500)': page=1&pageSize=500. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ngay sau khi Admin xóa 1 feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: page=1&pageSize=500. Fixture/precondition: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | Admin gọi GET /api/feedbacks/paged?page=1&pageSize=500 trên 'ngay sau khi Admin xóa 1 feedback': HTTP 200; PageSize bị clamp tối đa <= 50 bản ghi. Chi tiết fixture: bản ghi 501 biến mất khỏi kết quả phân trang và TotalCount giảm đúng 1. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 96. COM-ADMIN-0096 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / page âm (-2) / có mixed feedback (>50 bản ghi) [COM-ADMIN-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0096 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / page âm (-2) / có mixed feedback (>50 bản ghi) [COM-ADMIN-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Admin / page âm (-2) / có mixed feedback (>50 bản ghi). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'page âm (-2)': page=-2&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có mixed feedback (>50 bản ghi)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: page=-2&pageSize=10. Fixture/precondition: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | Admin gọi GET /api/feedbacks/paged?page=-2&pageSize=10 trên 'có mixed feedback (>50 bản ghi)': HTTP 200; Page bị clamp tối thiểu về trang 1. Chi tiết fixture: bộ lọc, thứ tự và tổng số trang tính chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 97. COM-ADMIN-0097 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / page âm (-2) / DB không có feedback [COM-ADMIN-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0097 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / page âm (-2) / DB không có feedback [COM-ADMIN-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Admin / page âm (-2) / DB không có feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: bảng Feedbacks trống (0 dòng). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'page âm (-2)': page=-2&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB không có feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: page=-2&pageSize=10. Fixture/precondition: bảng Feedbacks trống (0 dòng). Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | Admin gọi GET /api/feedbacks/paged?page=-2&pageSize=10 trên 'DB không có feedback': HTTP 200; Page bị clamp tối thiểu về trang 1. Chi tiết fixture: trả items=[] và totalCount=0 an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 98. COM-ADMIN-0098 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / page âm (-2) / có PII email người gửi [COM-ADMIN-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0098 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / page âm (-2) / có PII email người gửi [COM-ADMIN-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Admin / page âm (-2) / có PII email người gửi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: feedback chứa senderEmail='qa.private@example.test'. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'page âm (-2)': page=-2&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có PII email người gửi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: page=-2&pageSize=10. Fixture/precondition: feedback chứa senderEmail='qa.private@example.test'. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | Admin gọi GET /api/feedbacks/paged?page=-2&pageSize=10 trên 'có PII email người gửi': HTTP 200; Page bị clamp tối thiểu về trang 1. Chi tiết fixture: chỉ endpoint quản trị của Admin mới đọc được email phục vụ kiểm duyệt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 99. COM-ADMIN-0099 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / page âm (-2) / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0099 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / page âm (-2) / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Admin / page âm (-2) / gọi đọc lặp lại (idempotent GET). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/paged 2 lần liên tiếp. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'page âm (-2)': page=-2&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gọi đọc lặp lại (idempotent GET)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: page=-2&pageSize=10. Fixture/precondition: gọi GET /api/feedbacks/paged 2 lần liên tiếp. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | Admin gọi GET /api/feedbacks/paged?page=-2&pageSize=10 trên 'gọi đọc lặp lại (idempotent GET)': HTTP 200; Page bị clamp tối thiểu về trang 1. Chi tiết fixture: thao tác chỉ đọc, không biến đổi DB hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 100. COM-ADMIN-0100 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / page âm (-2) / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0100 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / page âm (-2) / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Admin / page âm (-2) / ngay sau khi Admin xóa 1 feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'page âm (-2)': page=-2&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ngay sau khi Admin xóa 1 feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: page=-2&pageSize=10. Fixture/precondition: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | Admin gọi GET /api/feedbacks/paged?page=-2&pageSize=10 trên 'ngay sau khi Admin xóa 1 feedback': HTTP 200; Page bị clamp tối thiểu về trang 1. Chi tiết fixture: bản ghi 501 biến mất khỏi kết quả phân trang và TotalCount giảm đúng 1. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 101. COM-ADMIN-0101 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / page vượt cuối (9999) / có mixed feedback (>50 bản ghi) [COM-ADMIN-0101]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 101 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0101 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / page vượt cuối (9999) / có mixed feedback (>50 bản ghi) [COM-ADMIN-0101] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Admin / page vượt cuối (9999) / có mixed feedback (>50 bản ghi). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'page vượt cuối (9999)': page=9999&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có mixed feedback (>50 bản ghi)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: page=9999&pageSize=10. Fixture/precondition: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | Admin gọi GET /api/feedbacks/paged?page=9999&pageSize=10 trên 'có mixed feedback (>50 bản ghi)': HTTP 200; trả mảng items rỗng hoặc trang hợp lệ với TotalCount chính xác. Chi tiết fixture: bộ lọc, thứ tự và tổng số trang tính chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 102. COM-ADMIN-0102 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / page vượt cuối (9999) / DB không có feedback [COM-ADMIN-0102]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 102 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0102 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / page vượt cuối (9999) / DB không có feedback [COM-ADMIN-0102] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Admin / page vượt cuối (9999) / DB không có feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: bảng Feedbacks trống (0 dòng). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'page vượt cuối (9999)': page=9999&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB không có feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: page=9999&pageSize=10. Fixture/precondition: bảng Feedbacks trống (0 dòng). Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | Admin gọi GET /api/feedbacks/paged?page=9999&pageSize=10 trên 'DB không có feedback': HTTP 200; trả mảng items rỗng hoặc trang hợp lệ với TotalCount chính xác. Chi tiết fixture: trả items=[] và totalCount=0 an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 103. COM-ADMIN-0103 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / page vượt cuối (9999) / có PII email người gửi [COM-ADMIN-0103]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 103 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0103 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / page vượt cuối (9999) / có PII email người gửi [COM-ADMIN-0103] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Admin / page vượt cuối (9999) / có PII email người gửi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: feedback chứa senderEmail='qa.private@example.test'. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'page vượt cuối (9999)': page=9999&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có PII email người gửi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: page=9999&pageSize=10. Fixture/precondition: feedback chứa senderEmail='qa.private@example.test'. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | Admin gọi GET /api/feedbacks/paged?page=9999&pageSize=10 trên 'có PII email người gửi': HTTP 200; trả mảng items rỗng hoặc trang hợp lệ với TotalCount chính xác. Chi tiết fixture: chỉ endpoint quản trị của Admin mới đọc được email phục vụ kiểm duyệt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 104. COM-ADMIN-0104 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / page vượt cuối (9999) / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0104]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 104 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0104 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / page vượt cuối (9999) / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0104] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Admin / page vượt cuối (9999) / gọi đọc lặp lại (idempotent GET). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/paged 2 lần liên tiếp. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'page vượt cuối (9999)': page=9999&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gọi đọc lặp lại (idempotent GET)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: page=9999&pageSize=10. Fixture/precondition: gọi GET /api/feedbacks/paged 2 lần liên tiếp. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | Admin gọi GET /api/feedbacks/paged?page=9999&pageSize=10 trên 'gọi đọc lặp lại (idempotent GET)': HTTP 200; trả mảng items rỗng hoặc trang hợp lệ với TotalCount chính xác. Chi tiết fixture: thao tác chỉ đọc, không biến đổi DB hay Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 105. COM-ADMIN-0105 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / page vượt cuối (9999) / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0105]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 105 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0105 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — Admin / page vượt cuối (9999) / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0105] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với Admin / page vượt cuối (9999) / ngay sau khi Admin xóa 1 feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'page vượt cuối (9999)': page=9999&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ngay sau khi Admin xóa 1 feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: page=9999&pageSize=10. Fixture/precondition: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | Admin gọi GET /api/feedbacks/paged?page=9999&pageSize=10 trên 'ngay sau khi Admin xóa 1 feedback': HTTP 200; trả mảng items rỗng hoặc trang hợp lệ với TotalCount chính xác. Chi tiết fixture: bản ghi 501 biến mất khỏi kết quả phân trang và TotalCount giảm đúng 1. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 106. COM-ADMIN-0106 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / mặc định page / có mixed feedback (>50 bản ghi) [COM-ADMIN-0106]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 106 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0106 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / mặc định page / có mixed feedback (>50 bản ghi) [COM-ADMIN-0106] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với token sai/hết hạn / mặc định page / có mixed feedback (>50 bản ghi). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'mặc định page': page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có mixed feedback (>50 bản ghi)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: page=1&pageSize=10. Fixture/precondition: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 107. COM-ADMIN-0107 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / mặc định page / DB không có feedback [COM-ADMIN-0107]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 107 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0107 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / mặc định page / DB không có feedback [COM-ADMIN-0107] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với token sai/hết hạn / mặc định page / DB không có feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: bảng Feedbacks trống (0 dòng). 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'mặc định page': page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB không có feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: page=1&pageSize=10. Fixture/precondition: bảng Feedbacks trống (0 dòng). Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 108. COM-ADMIN-0108 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / mặc định page / có PII email người gửi [COM-ADMIN-0108]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 108 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0108 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / mặc định page / có PII email người gửi [COM-ADMIN-0108] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với token sai/hết hạn / mặc định page / có PII email người gửi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: feedback chứa senderEmail='qa.private@example.test'. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'mặc định page': page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có PII email người gửi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: page=1&pageSize=10. Fixture/precondition: feedback chứa senderEmail='qa.private@example.test'. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 109. COM-ADMIN-0109 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / mặc định page / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0109]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 109 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0109 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / mặc định page / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0109] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với token sai/hết hạn / mặc định page / gọi đọc lặp lại (idempotent GET). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/paged 2 lần liên tiếp. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'mặc định page': page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gọi đọc lặp lại (idempotent GET)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: page=1&pageSize=10. Fixture/precondition: gọi GET /api/feedbacks/paged 2 lần liên tiếp. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 110. COM-ADMIN-0110 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / mặc định page / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0110]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 110 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0110 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / mặc định page / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0110] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với token sai/hết hạn / mặc định page / ngay sau khi Admin xóa 1 feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'mặc định page': page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ngay sau khi Admin xóa 1 feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: page=1&pageSize=10. Fixture/precondition: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 111. COM-ADMIN-0111 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / lọc Recipe / có mixed feedback (>50 bản ghi) [COM-ADMIN-0111]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 111 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0111 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / lọc Recipe / có mixed feedback (>50 bản ghi) [COM-ADMIN-0111] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với token sai/hết hạn / lọc Recipe / có mixed feedback (>50 bản ghi). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'lọc Recipe': feedbackType=RECIPE&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có mixed feedback (>50 bản ghi)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: feedbackType=RECIPE&page=1&pageSize=10. Fixture/precondition: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 112. COM-ADMIN-0112 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / lọc Recipe / DB không có feedback [COM-ADMIN-0112]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 112 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0112 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / lọc Recipe / DB không có feedback [COM-ADMIN-0112] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với token sai/hết hạn / lọc Recipe / DB không có feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: bảng Feedbacks trống (0 dòng). 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'lọc Recipe': feedbackType=RECIPE&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB không có feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: feedbackType=RECIPE&page=1&pageSize=10. Fixture/precondition: bảng Feedbacks trống (0 dòng). Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 113. COM-ADMIN-0113 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / lọc Recipe / có PII email người gửi [COM-ADMIN-0113]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 113 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0113 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / lọc Recipe / có PII email người gửi [COM-ADMIN-0113] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với token sai/hết hạn / lọc Recipe / có PII email người gửi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: feedback chứa senderEmail='qa.private@example.test'. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'lọc Recipe': feedbackType=RECIPE&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có PII email người gửi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: feedbackType=RECIPE&page=1&pageSize=10. Fixture/precondition: feedback chứa senderEmail='qa.private@example.test'. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 114. COM-ADMIN-0114 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / lọc Recipe / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0114]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 114 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0114 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / lọc Recipe / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0114] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với token sai/hết hạn / lọc Recipe / gọi đọc lặp lại (idempotent GET). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/paged 2 lần liên tiếp. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'lọc Recipe': feedbackType=RECIPE&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gọi đọc lặp lại (idempotent GET)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: feedbackType=RECIPE&page=1&pageSize=10. Fixture/precondition: gọi GET /api/feedbacks/paged 2 lần liên tiếp. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 115. COM-ADMIN-0115 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / lọc Recipe / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0115]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 115 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0115 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / lọc Recipe / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0115] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với token sai/hết hạn / lọc Recipe / ngay sau khi Admin xóa 1 feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'lọc Recipe': feedbackType=RECIPE&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ngay sau khi Admin xóa 1 feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: feedbackType=RECIPE&page=1&pageSize=10. Fixture/precondition: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 116. COM-ADMIN-0116 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / lọc GENERAL / có mixed feedback (>50 bản ghi) [COM-ADMIN-0116]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 116 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0116 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / lọc GENERAL / có mixed feedback (>50 bản ghi) [COM-ADMIN-0116] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với token sai/hết hạn / lọc GENERAL / có mixed feedback (>50 bản ghi). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'lọc GENERAL': feedbackType=GENERAL&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có mixed feedback (>50 bản ghi)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: feedbackType=GENERAL&page=1&pageSize=10. Fixture/precondition: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 117. COM-ADMIN-0117 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / lọc GENERAL / DB không có feedback [COM-ADMIN-0117]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 117 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0117 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / lọc GENERAL / DB không có feedback [COM-ADMIN-0117] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với token sai/hết hạn / lọc GENERAL / DB không có feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: bảng Feedbacks trống (0 dòng). 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'lọc GENERAL': feedbackType=GENERAL&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB không có feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: feedbackType=GENERAL&page=1&pageSize=10. Fixture/precondition: bảng Feedbacks trống (0 dòng). Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 118. COM-ADMIN-0118 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / lọc GENERAL / có PII email người gửi [COM-ADMIN-0118]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 118 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0118 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / lọc GENERAL / có PII email người gửi [COM-ADMIN-0118] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với token sai/hết hạn / lọc GENERAL / có PII email người gửi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: feedback chứa senderEmail='qa.private@example.test'. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'lọc GENERAL': feedbackType=GENERAL&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có PII email người gửi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: feedbackType=GENERAL&page=1&pageSize=10. Fixture/precondition: feedback chứa senderEmail='qa.private@example.test'. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 119. COM-ADMIN-0119 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / lọc GENERAL / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0119]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 119 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0119 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / lọc GENERAL / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0119] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với token sai/hết hạn / lọc GENERAL / gọi đọc lặp lại (idempotent GET). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/paged 2 lần liên tiếp. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'lọc GENERAL': feedbackType=GENERAL&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gọi đọc lặp lại (idempotent GET)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: feedbackType=GENERAL&page=1&pageSize=10. Fixture/precondition: gọi GET /api/feedbacks/paged 2 lần liên tiếp. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 120. COM-ADMIN-0120 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / lọc GENERAL / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0120]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 120 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0120 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / lọc GENERAL / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0120] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với token sai/hết hạn / lọc GENERAL / ngay sau khi Admin xóa 1 feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'lọc GENERAL': feedbackType=GENERAL&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ngay sau khi Admin xóa 1 feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: feedbackType=GENERAL&page=1&pageSize=10. Fixture/precondition: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 121. COM-ADMIN-0121 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / filter không xác định / có mixed feedback (>50 bản ghi) [COM-ADMIN-0121]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 121 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0121 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / filter không xác định / có mixed feedback (>50 bản ghi) [COM-ADMIN-0121] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với token sai/hết hạn / filter không xác định / có mixed feedback (>50 bản ghi). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'filter không xác định': feedbackType=UNKNOWN&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có mixed feedback (>50 bản ghi)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: feedbackType=UNKNOWN&page=1&pageSize=10. Fixture/precondition: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 122. COM-ADMIN-0122 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / filter không xác định / DB không có feedback [COM-ADMIN-0122]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 122 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0122 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / filter không xác định / DB không có feedback [COM-ADMIN-0122] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với token sai/hết hạn / filter không xác định / DB không có feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: bảng Feedbacks trống (0 dòng). 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'filter không xác định': feedbackType=UNKNOWN&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB không có feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: feedbackType=UNKNOWN&page=1&pageSize=10. Fixture/precondition: bảng Feedbacks trống (0 dòng). Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 123. COM-ADMIN-0123 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / filter không xác định / có PII email người gửi [COM-ADMIN-0123]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 123 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0123 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / filter không xác định / có PII email người gửi [COM-ADMIN-0123] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với token sai/hết hạn / filter không xác định / có PII email người gửi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: feedback chứa senderEmail='qa.private@example.test'. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'filter không xác định': feedbackType=UNKNOWN&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có PII email người gửi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: feedbackType=UNKNOWN&page=1&pageSize=10. Fixture/precondition: feedback chứa senderEmail='qa.private@example.test'. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 124. COM-ADMIN-0124 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / filter không xác định / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0124]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 124 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0124 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / filter không xác định / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0124] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với token sai/hết hạn / filter không xác định / gọi đọc lặp lại (idempotent GET). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/paged 2 lần liên tiếp. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'filter không xác định': feedbackType=UNKNOWN&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gọi đọc lặp lại (idempotent GET)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: feedbackType=UNKNOWN&page=1&pageSize=10. Fixture/precondition: gọi GET /api/feedbacks/paged 2 lần liên tiếp. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 125. COM-ADMIN-0125 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / filter không xác định / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0125]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 125 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0125 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / filter không xác định / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0125] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với token sai/hết hạn / filter không xác định / ngay sau khi Admin xóa 1 feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'filter không xác định': feedbackType=UNKNOWN&page=1&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ngay sau khi Admin xóa 1 feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: feedbackType=UNKNOWN&page=1&pageSize=10. Fixture/precondition: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 126. COM-ADMIN-0126 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / pageSize vượt max (500) / có mixed feedback (>50 bản ghi) [COM-ADMIN-0126]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 126 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0126 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / pageSize vượt max (500) / có mixed feedback (>50 bản ghi) [COM-ADMIN-0126] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với token sai/hết hạn / pageSize vượt max (500) / có mixed feedback (>50 bản ghi). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'pageSize vượt max (500)': page=1&pageSize=500. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có mixed feedback (>50 bản ghi)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: page=1&pageSize=500. Fixture/precondition: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 127. COM-ADMIN-0127 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / pageSize vượt max (500) / DB không có feedback [COM-ADMIN-0127]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 127 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0127 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / pageSize vượt max (500) / DB không có feedback [COM-ADMIN-0127] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với token sai/hết hạn / pageSize vượt max (500) / DB không có feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: bảng Feedbacks trống (0 dòng). 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'pageSize vượt max (500)': page=1&pageSize=500. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB không có feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: page=1&pageSize=500. Fixture/precondition: bảng Feedbacks trống (0 dòng). Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 128. COM-ADMIN-0128 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / pageSize vượt max (500) / có PII email người gửi [COM-ADMIN-0128]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 128 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0128 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / pageSize vượt max (500) / có PII email người gửi [COM-ADMIN-0128] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với token sai/hết hạn / pageSize vượt max (500) / có PII email người gửi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: feedback chứa senderEmail='qa.private@example.test'. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'pageSize vượt max (500)': page=1&pageSize=500. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có PII email người gửi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: page=1&pageSize=500. Fixture/precondition: feedback chứa senderEmail='qa.private@example.test'. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 129. COM-ADMIN-0129 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / pageSize vượt max (500) / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0129]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 129 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0129 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / pageSize vượt max (500) / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0129] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với token sai/hết hạn / pageSize vượt max (500) / gọi đọc lặp lại (idempotent GET). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/paged 2 lần liên tiếp. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'pageSize vượt max (500)': page=1&pageSize=500. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gọi đọc lặp lại (idempotent GET)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: page=1&pageSize=500. Fixture/precondition: gọi GET /api/feedbacks/paged 2 lần liên tiếp. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 130. COM-ADMIN-0130 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / pageSize vượt max (500) / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0130]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 130 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0130 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / pageSize vượt max (500) / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0130] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với token sai/hết hạn / pageSize vượt max (500) / ngay sau khi Admin xóa 1 feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'pageSize vượt max (500)': page=1&pageSize=500. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ngay sau khi Admin xóa 1 feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: page=1&pageSize=500. Fixture/precondition: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 131. COM-ADMIN-0131 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / page âm (-2) / có mixed feedback (>50 bản ghi) [COM-ADMIN-0131]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 131 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0131 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / page âm (-2) / có mixed feedback (>50 bản ghi) [COM-ADMIN-0131] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với token sai/hết hạn / page âm (-2) / có mixed feedback (>50 bản ghi). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'page âm (-2)': page=-2&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có mixed feedback (>50 bản ghi)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: page=-2&pageSize=10. Fixture/precondition: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 132. COM-ADMIN-0132 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / page âm (-2) / DB không có feedback [COM-ADMIN-0132]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 132 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0132 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / page âm (-2) / DB không có feedback [COM-ADMIN-0132] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với token sai/hết hạn / page âm (-2) / DB không có feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: bảng Feedbacks trống (0 dòng). 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'page âm (-2)': page=-2&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB không có feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: page=-2&pageSize=10. Fixture/precondition: bảng Feedbacks trống (0 dòng). Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 133. COM-ADMIN-0133 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / page âm (-2) / có PII email người gửi [COM-ADMIN-0133]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 133 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0133 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / page âm (-2) / có PII email người gửi [COM-ADMIN-0133] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với token sai/hết hạn / page âm (-2) / có PII email người gửi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: feedback chứa senderEmail='qa.private@example.test'. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'page âm (-2)': page=-2&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có PII email người gửi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: page=-2&pageSize=10. Fixture/precondition: feedback chứa senderEmail='qa.private@example.test'. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 134. COM-ADMIN-0134 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / page âm (-2) / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0134]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 134 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0134 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / page âm (-2) / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0134] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với token sai/hết hạn / page âm (-2) / gọi đọc lặp lại (idempotent GET). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/paged 2 lần liên tiếp. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'page âm (-2)': page=-2&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gọi đọc lặp lại (idempotent GET)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: page=-2&pageSize=10. Fixture/precondition: gọi GET /api/feedbacks/paged 2 lần liên tiếp. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 135. COM-ADMIN-0135 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / page âm (-2) / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0135]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 135 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0135 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / page âm (-2) / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0135] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với token sai/hết hạn / page âm (-2) / ngay sau khi Admin xóa 1 feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'page âm (-2)': page=-2&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ngay sau khi Admin xóa 1 feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: page=-2&pageSize=10. Fixture/precondition: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 136. COM-ADMIN-0136 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / page vượt cuối (9999) / có mixed feedback (>50 bản ghi) [COM-ADMIN-0136]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 136 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0136 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / page vượt cuối (9999) / có mixed feedback (>50 bản ghi) [COM-ADMIN-0136] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với token sai/hết hạn / page vượt cuối (9999) / có mixed feedback (>50 bản ghi). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'page vượt cuối (9999)': page=9999&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có mixed feedback (>50 bản ghi)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: page=9999&pageSize=10. Fixture/precondition: seed cả feedback RECIPE lẫn GENERAL, tổng > 55 bản ghi. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 137. COM-ADMIN-0137 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / page vượt cuối (9999) / DB không có feedback [COM-ADMIN-0137]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 137 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0137 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / page vượt cuối (9999) / DB không có feedback [COM-ADMIN-0137] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với token sai/hết hạn / page vượt cuối (9999) / DB không có feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: bảng Feedbacks trống (0 dòng). 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'page vượt cuối (9999)': page=9999&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB không có feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: page=9999&pageSize=10. Fixture/precondition: bảng Feedbacks trống (0 dòng). Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 138. COM-ADMIN-0138 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / page vượt cuối (9999) / có PII email người gửi [COM-ADMIN-0138]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 138 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0138 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / page vượt cuối (9999) / có PII email người gửi [COM-ADMIN-0138] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với token sai/hết hạn / page vượt cuối (9999) / có PII email người gửi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: feedback chứa senderEmail='qa.private@example.test'. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'page vượt cuối (9999)': page=9999&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'có PII email người gửi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: page=9999&pageSize=10. Fixture/precondition: feedback chứa senderEmail='qa.private@example.test'. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 139. COM-ADMIN-0139 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / page vượt cuối (9999) / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0139]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 139 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0139 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / page vượt cuối (9999) / gọi đọc lặp lại (idempotent GET) [COM-ADMIN-0139] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với token sai/hết hạn / page vượt cuối (9999) / gọi đọc lặp lại (idempotent GET). Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: gọi GET /api/feedbacks/paged 2 lần liên tiếp. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'page vượt cuối (9999)': page=9999&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'gọi đọc lặp lại (idempotent GET)'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: page=9999&pageSize=10. Fixture/precondition: gọi GET /api/feedbacks/paged 2 lần liên tiếp. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 140. COM-ADMIN-0140 — Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / page vượt cuối (9999) / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0140]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 140 |
| 2 | **ID/Mã kiểm thử** | COM-ADMIN-0140 |
| 3 | **Tên kiểm thử** | Phân trang, lọc và quyền xem/xóa feedback [GET /api/feedbacks/paged] — token sai/hết hạn / page vượt cuối (9999) / ngay sau khi Admin xóa 1 feedback [COM-ADMIN-0140] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Phân trang, lọc và quyền xem/xóa feedback tại GET /api/feedbacks/paged với token sai/hết hạn / page vượt cuối (9999) / ngay sau khi Admin xóa 1 feedback. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. 2) Thiết lập xác thực cho 'token sai/hết hạn' (Bearer QA_INVALID_OR_EXPIRED) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/feedbacks/paged với vector 'page vượt cuối (9999)': page=9999&pageSize=10. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'ngay sau khi Admin xóa 1 feedback'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: token sai/hết hạn; auth: Bearer QA_INVALID_OR_EXPIRED. Request: page=9999&pageSize=10. Fixture/precondition: vừa gọi DELETE /api/feedbacks/501 (phát 1 FeedbackDeleted outbox) trước khi đọc trang. Route/action: GET /api/feedbacks/paged. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; từ chối ngay tại tầng xác thực/phân quyền cho 'token sai/hết hạn', không rò rỉ dữ liệu nội bộ và không làm thay đổi SQL/Outbox/Provider. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Controllers/FeedbacksController.cs; CommunityApplicationService.GetPagedAsync/DeleteAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |
