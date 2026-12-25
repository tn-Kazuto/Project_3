# CON-READ — Đọc danh sách/chi tiết contest

- **Service / Thư mục:** `05-contest` — Contest - Announcement
- **Mã nguồn đối chiếu:** `services/contest/`
- **Tổng số test case:** **120** (`Critical`: 0 · `Major`: 120 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `CON-READ-0001` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Guest / không lọc / DB rỗng [CON-READ-0001] | Major | Untested |
| 2 | `CON-READ-0002` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Guest / không lọc / một contest mở [CON-READ-0002] | Major | Untested |
| 3 | `CON-READ-0003` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Guest / không lọc / contest đóng [CON-READ-0003] | Major | Untested |
| 4 | `CON-READ-0004` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Guest / không lọc / contest đã có winner [CON-READ-0004] | Major | Untested |
| 5 | `CON-READ-0005` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Guest / không lọc / trang ngoài phạm vi [CON-READ-0005] | Major | Untested |
| 6 | `CON-READ-0006` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Guest / chỉ contest active / DB rỗng [CON-READ-0006] | Major | Untested |
| 7 | `CON-READ-0007` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Guest / chỉ contest active / một contest mở [CON-READ-0007] | Major | Untested |
| 8 | `CON-READ-0008` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Guest / chỉ contest active / contest đóng [CON-READ-0008] | Major | Untested |
| 9 | `CON-READ-0009` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Guest / chỉ contest active / contest đã có winner [CON-READ-0009] | Major | Untested |
| 10 | `CON-READ-0010` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Guest / chỉ contest active / trang ngoài phạm vi [CON-READ-0010] | Major | Untested |
| 11 | `CON-READ-0011` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Member còn hạn / không lọc / DB rỗng [CON-READ-0011] | Major | Untested |
| 12 | `CON-READ-0012` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Member còn hạn / không lọc / một contest mở [CON-READ-0012] | Major | Untested |
| 13 | `CON-READ-0013` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Member còn hạn / không lọc / contest đóng [CON-READ-0013] | Major | Untested |
| 14 | `CON-READ-0014` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Member còn hạn / không lọc / contest đã có winner [CON-READ-0014] | Major | Untested |
| 15 | `CON-READ-0015` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Member còn hạn / không lọc / trang ngoài phạm vi [CON-READ-0015] | Major | Untested |
| 16 | `CON-READ-0016` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Member còn hạn / chỉ contest active / DB rỗng [CON-READ-0016] | Major | Untested |
| 17 | `CON-READ-0017` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Member còn hạn / chỉ contest active / một contest mở [CON-READ-0017] | Major | Untested |
| 18 | `CON-READ-0018` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Member còn hạn / chỉ contest active / contest đóng [CON-READ-0018] | Major | Untested |
| 19 | `CON-READ-0019` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Member còn hạn / chỉ contest active / contest đã có winner [CON-READ-0019] | Major | Untested |
| 20 | `CON-READ-0020` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Member còn hạn / chỉ contest active / trang ngoài phạm vi [CON-READ-0020] | Major | Untested |
| 21 | `CON-READ-0021` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Admin / không lọc / DB rỗng [CON-READ-0021] | Major | Untested |
| 22 | `CON-READ-0022` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Admin / không lọc / một contest mở [CON-READ-0022] | Major | Untested |
| 23 | `CON-READ-0023` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Admin / không lọc / contest đóng [CON-READ-0023] | Major | Untested |
| 24 | `CON-READ-0024` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Admin / không lọc / contest đã có winner [CON-READ-0024] | Major | Untested |
| 25 | `CON-READ-0025` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Admin / không lọc / trang ngoài phạm vi [CON-READ-0025] | Major | Untested |
| 26 | `CON-READ-0026` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Admin / chỉ contest active / DB rỗng [CON-READ-0026] | Major | Untested |
| 27 | `CON-READ-0027` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Admin / chỉ contest active / một contest mở [CON-READ-0027] | Major | Untested |
| 28 | `CON-READ-0028` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Admin / chỉ contest active / contest đóng [CON-READ-0028] | Major | Untested |
| 29 | `CON-READ-0029` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Admin / chỉ contest active / contest đã có winner [CON-READ-0029] | Major | Untested |
| 30 | `CON-READ-0030` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Admin / chỉ contest active / trang ngoài phạm vi [CON-READ-0030] | Major | Untested |
| 31 | `CON-READ-0031` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Guest / không lọc / DB rỗng [CON-READ-0031] | Major | Untested |
| 32 | `CON-READ-0032` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Guest / không lọc / một contest mở [CON-READ-0032] | Major | Untested |
| 33 | `CON-READ-0033` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Guest / không lọc / contest đóng [CON-READ-0033] | Major | Untested |
| 34 | `CON-READ-0034` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Guest / không lọc / contest đã có winner [CON-READ-0034] | Major | Untested |
| 35 | `CON-READ-0035` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Guest / không lọc / trang ngoài phạm vi [CON-READ-0035] | Major | Untested |
| 36 | `CON-READ-0036` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Guest / chỉ contest active / DB rỗng [CON-READ-0036] | Major | Untested |
| 37 | `CON-READ-0037` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Guest / chỉ contest active / một contest mở [CON-READ-0037] | Major | Untested |
| 38 | `CON-READ-0038` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Guest / chỉ contest active / contest đóng [CON-READ-0038] | Major | Untested |
| 39 | `CON-READ-0039` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Guest / chỉ contest active / contest đã có winner [CON-READ-0039] | Major | Untested |
| 40 | `CON-READ-0040` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Guest / chỉ contest active / trang ngoài phạm vi [CON-READ-0040] | Major | Untested |
| 41 | `CON-READ-0041` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Member còn hạn / không lọc / DB rỗng [CON-READ-0041] | Major | Untested |
| 42 | `CON-READ-0042` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Member còn hạn / không lọc / một contest mở [CON-READ-0042] | Major | Untested |
| 43 | `CON-READ-0043` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Member còn hạn / không lọc / contest đóng [CON-READ-0043] | Major | Untested |
| 44 | `CON-READ-0044` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Member còn hạn / không lọc / contest đã có winner [CON-READ-0044] | Major | Untested |
| 45 | `CON-READ-0045` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Member còn hạn / không lọc / trang ngoài phạm vi [CON-READ-0045] | Major | Untested |
| 46 | `CON-READ-0046` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Member còn hạn / chỉ contest active / DB rỗng [CON-READ-0046] | Major | Untested |
| 47 | `CON-READ-0047` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Member còn hạn / chỉ contest active / một contest mở [CON-READ-0047] | Major | Untested |
| 48 | `CON-READ-0048` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Member còn hạn / chỉ contest active / contest đóng [CON-READ-0048] | Major | Untested |
| 49 | `CON-READ-0049` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Member còn hạn / chỉ contest active / contest đã có winner [CON-READ-0049] | Major | Untested |
| 50 | `CON-READ-0050` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Member còn hạn / chỉ contest active / trang ngoài phạm vi [CON-READ-0050] | Major | Untested |
| 51 | `CON-READ-0051` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Admin / không lọc / DB rỗng [CON-READ-0051] | Major | Untested |
| 52 | `CON-READ-0052` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Admin / không lọc / một contest mở [CON-READ-0052] | Major | Untested |
| 53 | `CON-READ-0053` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Admin / không lọc / contest đóng [CON-READ-0053] | Major | Untested |
| 54 | `CON-READ-0054` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Admin / không lọc / contest đã có winner [CON-READ-0054] | Major | Untested |
| 55 | `CON-READ-0055` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Admin / không lọc / trang ngoài phạm vi [CON-READ-0055] | Major | Untested |
| 56 | `CON-READ-0056` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Admin / chỉ contest active / DB rỗng [CON-READ-0056] | Major | Untested |
| 57 | `CON-READ-0057` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Admin / chỉ contest active / một contest mở [CON-READ-0057] | Major | Untested |
| 58 | `CON-READ-0058` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Admin / chỉ contest active / contest đóng [CON-READ-0058] | Major | Untested |
| 59 | `CON-READ-0059` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Admin / chỉ contest active / contest đã có winner [CON-READ-0059] | Major | Untested |
| 60 | `CON-READ-0060` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Admin / chỉ contest active / trang ngoài phạm vi [CON-READ-0060] | Major | Untested |
| 61 | `CON-READ-0061` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Guest / không lọc / DB rỗng [CON-READ-0061] | Major | Untested |
| 62 | `CON-READ-0062` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Guest / không lọc / một contest mở [CON-READ-0062] | Major | Untested |
| 63 | `CON-READ-0063` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Guest / không lọc / contest đóng [CON-READ-0063] | Major | Untested |
| 64 | `CON-READ-0064` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Guest / không lọc / contest đã có winner [CON-READ-0064] | Major | Untested |
| 65 | `CON-READ-0065` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Guest / không lọc / trang ngoài phạm vi [CON-READ-0065] | Major | Untested |
| 66 | `CON-READ-0066` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Guest / chỉ contest active / DB rỗng [CON-READ-0066] | Major | Untested |
| 67 | `CON-READ-0067` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Guest / chỉ contest active / một contest mở [CON-READ-0067] | Major | Untested |
| 68 | `CON-READ-0068` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Guest / chỉ contest active / contest đóng [CON-READ-0068] | Major | Untested |
| 69 | `CON-READ-0069` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Guest / chỉ contest active / contest đã có winner [CON-READ-0069] | Major | Untested |
| 70 | `CON-READ-0070` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Guest / chỉ contest active / trang ngoài phạm vi [CON-READ-0070] | Major | Untested |
| 71 | `CON-READ-0071` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Member còn hạn / không lọc / DB rỗng [CON-READ-0071] | Major | Untested |
| 72 | `CON-READ-0072` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Member còn hạn / không lọc / một contest mở [CON-READ-0072] | Major | Untested |
| 73 | `CON-READ-0073` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Member còn hạn / không lọc / contest đóng [CON-READ-0073] | Major | Untested |
| 74 | `CON-READ-0074` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Member còn hạn / không lọc / contest đã có winner [CON-READ-0074] | Major | Untested |
| 75 | `CON-READ-0075` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Member còn hạn / không lọc / trang ngoài phạm vi [CON-READ-0075] | Major | Untested |
| 76 | `CON-READ-0076` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Member còn hạn / chỉ contest active / DB rỗng [CON-READ-0076] | Major | Untested |
| 77 | `CON-READ-0077` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Member còn hạn / chỉ contest active / một contest mở [CON-READ-0077] | Major | Untested |
| 78 | `CON-READ-0078` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Member còn hạn / chỉ contest active / contest đóng [CON-READ-0078] | Major | Untested |
| 79 | `CON-READ-0079` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Member còn hạn / chỉ contest active / contest đã có winner [CON-READ-0079] | Major | Untested |
| 80 | `CON-READ-0080` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Member còn hạn / chỉ contest active / trang ngoài phạm vi [CON-READ-0080] | Major | Untested |
| 81 | `CON-READ-0081` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Admin / không lọc / DB rỗng [CON-READ-0081] | Major | Untested |
| 82 | `CON-READ-0082` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Admin / không lọc / một contest mở [CON-READ-0082] | Major | Untested |
| 83 | `CON-READ-0083` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Admin / không lọc / contest đóng [CON-READ-0083] | Major | Untested |
| 84 | `CON-READ-0084` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Admin / không lọc / contest đã có winner [CON-READ-0084] | Major | Untested |
| 85 | `CON-READ-0085` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Admin / không lọc / trang ngoài phạm vi [CON-READ-0085] | Major | Untested |
| 86 | `CON-READ-0086` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Admin / chỉ contest active / DB rỗng [CON-READ-0086] | Major | Untested |
| 87 | `CON-READ-0087` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Admin / chỉ contest active / một contest mở [CON-READ-0087] | Major | Untested |
| 88 | `CON-READ-0088` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Admin / chỉ contest active / contest đóng [CON-READ-0088] | Major | Untested |
| 89 | `CON-READ-0089` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Admin / chỉ contest active / contest đã có winner [CON-READ-0089] | Major | Untested |
| 90 | `CON-READ-0090` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Admin / chỉ contest active / trang ngoài phạm vi [CON-READ-0090] | Major | Untested |
| 91 | `CON-READ-0091` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Guest / không lọc / DB rỗng [CON-READ-0091] | Major | Untested |
| 92 | `CON-READ-0092` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Guest / không lọc / một contest mở [CON-READ-0092] | Major | Untested |
| 93 | `CON-READ-0093` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Guest / không lọc / contest đóng [CON-READ-0093] | Major | Untested |
| 94 | `CON-READ-0094` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Guest / không lọc / contest đã có winner [CON-READ-0094] | Major | Untested |
| 95 | `CON-READ-0095` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Guest / không lọc / trang ngoài phạm vi [CON-READ-0095] | Major | Untested |
| 96 | `CON-READ-0096` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Guest / chỉ contest active / DB rỗng [CON-READ-0096] | Major | Untested |
| 97 | `CON-READ-0097` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Guest / chỉ contest active / một contest mở [CON-READ-0097] | Major | Untested |
| 98 | `CON-READ-0098` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Guest / chỉ contest active / contest đóng [CON-READ-0098] | Major | Untested |
| 99 | `CON-READ-0099` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Guest / chỉ contest active / contest đã có winner [CON-READ-0099] | Major | Untested |
| 100 | `CON-READ-0100` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Guest / chỉ contest active / trang ngoài phạm vi [CON-READ-0100] | Major | Untested |
| 101 | `CON-READ-0101` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Member còn hạn / không lọc / DB rỗng [CON-READ-0101] | Major | Untested |
| 102 | `CON-READ-0102` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Member còn hạn / không lọc / một contest mở [CON-READ-0102] | Major | Untested |
| 103 | `CON-READ-0103` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Member còn hạn / không lọc / contest đóng [CON-READ-0103] | Major | Untested |
| 104 | `CON-READ-0104` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Member còn hạn / không lọc / contest đã có winner [CON-READ-0104] | Major | Untested |
| 105 | `CON-READ-0105` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Member còn hạn / không lọc / trang ngoài phạm vi [CON-READ-0105] | Major | Untested |
| 106 | `CON-READ-0106` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Member còn hạn / chỉ contest active / DB rỗng [CON-READ-0106] | Major | Untested |
| 107 | `CON-READ-0107` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Member còn hạn / chỉ contest active / một contest mở [CON-READ-0107] | Major | Untested |
| 108 | `CON-READ-0108` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Member còn hạn / chỉ contest active / contest đóng [CON-READ-0108] | Major | Untested |
| 109 | `CON-READ-0109` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Member còn hạn / chỉ contest active / contest đã có winner [CON-READ-0109] | Major | Untested |
| 110 | `CON-READ-0110` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Member còn hạn / chỉ contest active / trang ngoài phạm vi [CON-READ-0110] | Major | Untested |
| 111 | `CON-READ-0111` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Admin / không lọc / DB rỗng [CON-READ-0111] | Major | Untested |
| 112 | `CON-READ-0112` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Admin / không lọc / một contest mở [CON-READ-0112] | Major | Untested |
| 113 | `CON-READ-0113` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Admin / không lọc / contest đóng [CON-READ-0113] | Major | Untested |
| 114 | `CON-READ-0114` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Admin / không lọc / contest đã có winner [CON-READ-0114] | Major | Untested |
| 115 | `CON-READ-0115` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Admin / không lọc / trang ngoài phạm vi [CON-READ-0115] | Major | Untested |
| 116 | `CON-READ-0116` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Admin / chỉ contest active / DB rỗng [CON-READ-0116] | Major | Untested |
| 117 | `CON-READ-0117` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Admin / chỉ contest active / một contest mở [CON-READ-0117] | Major | Untested |
| 118 | `CON-READ-0118` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Admin / chỉ contest active / contest đóng [CON-READ-0118] | Major | Untested |
| 119 | `CON-READ-0119` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Admin / chỉ contest active / contest đã có winner [CON-READ-0119] | Major | Untested |
| 120 | `CON-READ-0120` | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Admin / chỉ contest active / trang ngoài phạm vi [CON-READ-0120] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. CON-READ-0001 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Guest / không lọc / DB rỗng [CON-READ-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0001 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Guest / không lọc / DB rỗng [CON-READ-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests với Guest / không lọc / DB rỗng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: không có contest/entry. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB rỗng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: activeOnly omitted. Fixture/precondition: không có contest/entry. Route/action: GET /api/contests. |
| 8 | **Kết quả mong đợi** | Với Guest trên GET /api/contests (activeOnly omitted, DB rỗng): trả HTTP 200 OK danh sách cuộc thi; danh sách trả [], summary trả 0, chi tiết ID cụ thể trả 404. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 2. CON-READ-0002 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Guest / không lọc / một contest mở [CON-READ-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0002 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Guest / không lọc / một contest mở [CON-READ-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests với Guest / không lọc / một contest mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 active, chưa có winner. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'một contest mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: activeOnly omitted. Fixture/precondition: ContestId=3001 active, chưa có winner. Route/action: GET /api/contests. |
| 8 | **Kết quả mong đợi** | Với Guest trên GET /api/contests (activeOnly omitted, một contest mở): trả HTTP 200 OK danh sách cuộc thi; trả đúng contest 3001 với trạng thái active đang nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 3. CON-READ-0003 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Guest / không lọc / contest đóng [CON-READ-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0003 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Guest / không lọc / contest đóng [CON-READ-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests với Guest / không lọc / contest đóng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate đã qua. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đóng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: activeOnly omitted. Fixture/precondition: ContestId=3001 có EndDate đã qua. Route/action: GET /api/contests. |
| 8 | **Kết quả mong đợi** | Với Guest trên GET /api/contests (activeOnly omitted, contest đóng): trả HTTP 200 OK danh sách cuộc thi; activeOnly=true loại record hết hạn khỏi danh sách; unfiltered vẫn phản ánh trạng thái đã đóng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 4. CON-READ-0004 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Guest / không lọc / contest đã có winner [CON-READ-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0004 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Guest / không lọc / contest đã có winner [CON-READ-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests với Guest / không lọc / contest đã có winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có entry IsWinner=true. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã có winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: activeOnly omitted. Fixture/precondition: ContestId=3001 có entry IsWinner=true. Route/action: GET /api/contests. |
| 8 | **Kết quả mong đợi** | Với Guest trên GET /api/contests (activeOnly omitted, contest đã có winner): trả HTTP 200 OK danh sách cuộc thi; response phản ánh cuộc thi đã có người thắng và không còn mở nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 5. CON-READ-0005 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Guest / không lọc / trang ngoài phạm vi [CON-READ-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0005 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Guest / không lọc / trang ngoài phạm vi [CON-READ-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests với Guest / không lọc / trang ngoài phạm vi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed > 50 contest (gồm 3001), page=9999&pageSize=100. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'trang ngoài phạm vi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: activeOnly omitted. Fixture/precondition: seed > 50 contest (gồm 3001), page=9999&pageSize=100. Route/action: GET /api/contests. |
| 8 | **Kết quả mong đợi** | Với Guest trên GET /api/contests (activeOnly omitted, trang ngoài phạm vi): trả HTTP 200 OK danh sách cuộc thi; paged clamp pageSize <= 50 và xử lý trang vượt biên an toàn không lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 6. CON-READ-0006 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Guest / chỉ contest active / DB rỗng [CON-READ-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0006 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Guest / chỉ contest active / DB rỗng [CON-READ-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests với Guest / chỉ contest active / DB rỗng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: không có contest/entry. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB rỗng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: activeOnly=true. Fixture/precondition: không có contest/entry. Route/action: GET /api/contests. |
| 8 | **Kết quả mong đợi** | Với Guest trên GET /api/contests (activeOnly=true, DB rỗng): trả HTTP 200 OK danh sách cuộc thi; danh sách trả [], summary trả 0, chi tiết ID cụ thể trả 404. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 7. CON-READ-0007 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Guest / chỉ contest active / một contest mở [CON-READ-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0007 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Guest / chỉ contest active / một contest mở [CON-READ-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests với Guest / chỉ contest active / một contest mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 active, chưa có winner. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'một contest mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: activeOnly=true. Fixture/precondition: ContestId=3001 active, chưa có winner. Route/action: GET /api/contests. |
| 8 | **Kết quả mong đợi** | Với Guest trên GET /api/contests (activeOnly=true, một contest mở): trả HTTP 200 OK danh sách cuộc thi; trả đúng contest 3001 với trạng thái active đang nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 8. CON-READ-0008 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Guest / chỉ contest active / contest đóng [CON-READ-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0008 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Guest / chỉ contest active / contest đóng [CON-READ-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests với Guest / chỉ contest active / contest đóng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate đã qua. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đóng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: activeOnly=true. Fixture/precondition: ContestId=3001 có EndDate đã qua. Route/action: GET /api/contests. |
| 8 | **Kết quả mong đợi** | Với Guest trên GET /api/contests (activeOnly=true, contest đóng): trả HTTP 200 OK danh sách cuộc thi; activeOnly=true loại record hết hạn khỏi danh sách; unfiltered vẫn phản ánh trạng thái đã đóng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 9. CON-READ-0009 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Guest / chỉ contest active / contest đã có winner [CON-READ-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0009 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Guest / chỉ contest active / contest đã có winner [CON-READ-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests với Guest / chỉ contest active / contest đã có winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có entry IsWinner=true. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã có winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: activeOnly=true. Fixture/precondition: ContestId=3001 có entry IsWinner=true. Route/action: GET /api/contests. |
| 8 | **Kết quả mong đợi** | Với Guest trên GET /api/contests (activeOnly=true, contest đã có winner): trả HTTP 200 OK danh sách cuộc thi; response phản ánh cuộc thi đã có người thắng và không còn mở nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 10. CON-READ-0010 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Guest / chỉ contest active / trang ngoài phạm vi [CON-READ-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0010 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Guest / chỉ contest active / trang ngoài phạm vi [CON-READ-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests với Guest / chỉ contest active / trang ngoài phạm vi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed > 50 contest (gồm 3001), page=9999&pageSize=100. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'trang ngoài phạm vi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: activeOnly=true. Fixture/precondition: seed > 50 contest (gồm 3001), page=9999&pageSize=100. Route/action: GET /api/contests. |
| 8 | **Kết quả mong đợi** | Với Guest trên GET /api/contests (activeOnly=true, trang ngoài phạm vi): trả HTTP 200 OK danh sách cuộc thi; paged clamp pageSize <= 50 và xử lý trang vượt biên an toàn không lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 11. CON-READ-0011 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Member còn hạn / không lọc / DB rỗng [CON-READ-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0011 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Member còn hạn / không lọc / DB rỗng [CON-READ-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests với Member còn hạn / không lọc / DB rỗng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: không có contest/entry. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB rỗng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: activeOnly omitted. Fixture/precondition: không có contest/entry. Route/action: GET /api/contests. |
| 8 | **Kết quả mong đợi** | Với Member còn hạn trên GET /api/contests (activeOnly omitted, DB rỗng): trả HTTP 200 OK danh sách cuộc thi; danh sách trả [], summary trả 0, chi tiết ID cụ thể trả 404. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 12. CON-READ-0012 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Member còn hạn / không lọc / một contest mở [CON-READ-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0012 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Member còn hạn / không lọc / một contest mở [CON-READ-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests với Member còn hạn / không lọc / một contest mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 active, chưa có winner. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'một contest mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: activeOnly omitted. Fixture/precondition: ContestId=3001 active, chưa có winner. Route/action: GET /api/contests. |
| 8 | **Kết quả mong đợi** | Với Member còn hạn trên GET /api/contests (activeOnly omitted, một contest mở): trả HTTP 200 OK danh sách cuộc thi; trả đúng contest 3001 với trạng thái active đang nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 13. CON-READ-0013 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Member còn hạn / không lọc / contest đóng [CON-READ-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0013 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Member còn hạn / không lọc / contest đóng [CON-READ-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests với Member còn hạn / không lọc / contest đóng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate đã qua. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đóng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: activeOnly omitted. Fixture/precondition: ContestId=3001 có EndDate đã qua. Route/action: GET /api/contests. |
| 8 | **Kết quả mong đợi** | Với Member còn hạn trên GET /api/contests (activeOnly omitted, contest đóng): trả HTTP 200 OK danh sách cuộc thi; activeOnly=true loại record hết hạn khỏi danh sách; unfiltered vẫn phản ánh trạng thái đã đóng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 14. CON-READ-0014 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Member còn hạn / không lọc / contest đã có winner [CON-READ-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0014 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Member còn hạn / không lọc / contest đã có winner [CON-READ-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests với Member còn hạn / không lọc / contest đã có winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có entry IsWinner=true. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã có winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: activeOnly omitted. Fixture/precondition: ContestId=3001 có entry IsWinner=true. Route/action: GET /api/contests. |
| 8 | **Kết quả mong đợi** | Với Member còn hạn trên GET /api/contests (activeOnly omitted, contest đã có winner): trả HTTP 200 OK danh sách cuộc thi; response phản ánh cuộc thi đã có người thắng và không còn mở nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 15. CON-READ-0015 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Member còn hạn / không lọc / trang ngoài phạm vi [CON-READ-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0015 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Member còn hạn / không lọc / trang ngoài phạm vi [CON-READ-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests với Member còn hạn / không lọc / trang ngoài phạm vi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed > 50 contest (gồm 3001), page=9999&pageSize=100. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'trang ngoài phạm vi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: activeOnly omitted. Fixture/precondition: seed > 50 contest (gồm 3001), page=9999&pageSize=100. Route/action: GET /api/contests. |
| 8 | **Kết quả mong đợi** | Với Member còn hạn trên GET /api/contests (activeOnly omitted, trang ngoài phạm vi): trả HTTP 200 OK danh sách cuộc thi; paged clamp pageSize <= 50 và xử lý trang vượt biên an toàn không lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 16. CON-READ-0016 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Member còn hạn / chỉ contest active / DB rỗng [CON-READ-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0016 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Member còn hạn / chỉ contest active / DB rỗng [CON-READ-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests với Member còn hạn / chỉ contest active / DB rỗng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: không có contest/entry. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB rỗng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: activeOnly=true. Fixture/precondition: không có contest/entry. Route/action: GET /api/contests. |
| 8 | **Kết quả mong đợi** | Với Member còn hạn trên GET /api/contests (activeOnly=true, DB rỗng): trả HTTP 200 OK danh sách cuộc thi; danh sách trả [], summary trả 0, chi tiết ID cụ thể trả 404. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 17. CON-READ-0017 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Member còn hạn / chỉ contest active / một contest mở [CON-READ-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0017 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Member còn hạn / chỉ contest active / một contest mở [CON-READ-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests với Member còn hạn / chỉ contest active / một contest mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 active, chưa có winner. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'một contest mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: activeOnly=true. Fixture/precondition: ContestId=3001 active, chưa có winner. Route/action: GET /api/contests. |
| 8 | **Kết quả mong đợi** | Với Member còn hạn trên GET /api/contests (activeOnly=true, một contest mở): trả HTTP 200 OK danh sách cuộc thi; trả đúng contest 3001 với trạng thái active đang nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 18. CON-READ-0018 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Member còn hạn / chỉ contest active / contest đóng [CON-READ-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0018 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Member còn hạn / chỉ contest active / contest đóng [CON-READ-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests với Member còn hạn / chỉ contest active / contest đóng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate đã qua. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đóng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: activeOnly=true. Fixture/precondition: ContestId=3001 có EndDate đã qua. Route/action: GET /api/contests. |
| 8 | **Kết quả mong đợi** | Với Member còn hạn trên GET /api/contests (activeOnly=true, contest đóng): trả HTTP 200 OK danh sách cuộc thi; activeOnly=true loại record hết hạn khỏi danh sách; unfiltered vẫn phản ánh trạng thái đã đóng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 19. CON-READ-0019 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Member còn hạn / chỉ contest active / contest đã có winner [CON-READ-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0019 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Member còn hạn / chỉ contest active / contest đã có winner [CON-READ-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests với Member còn hạn / chỉ contest active / contest đã có winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có entry IsWinner=true. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã có winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: activeOnly=true. Fixture/precondition: ContestId=3001 có entry IsWinner=true. Route/action: GET /api/contests. |
| 8 | **Kết quả mong đợi** | Với Member còn hạn trên GET /api/contests (activeOnly=true, contest đã có winner): trả HTTP 200 OK danh sách cuộc thi; response phản ánh cuộc thi đã có người thắng và không còn mở nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 20. CON-READ-0020 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Member còn hạn / chỉ contest active / trang ngoài phạm vi [CON-READ-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0020 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Member còn hạn / chỉ contest active / trang ngoài phạm vi [CON-READ-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests với Member còn hạn / chỉ contest active / trang ngoài phạm vi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed > 50 contest (gồm 3001), page=9999&pageSize=100. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'trang ngoài phạm vi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: activeOnly=true. Fixture/precondition: seed > 50 contest (gồm 3001), page=9999&pageSize=100. Route/action: GET /api/contests. |
| 8 | **Kết quả mong đợi** | Với Member còn hạn trên GET /api/contests (activeOnly=true, trang ngoài phạm vi): trả HTTP 200 OK danh sách cuộc thi; paged clamp pageSize <= 50 và xử lý trang vượt biên an toàn không lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 21. CON-READ-0021 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Admin / không lọc / DB rỗng [CON-READ-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0021 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Admin / không lọc / DB rỗng [CON-READ-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests với Admin / không lọc / DB rỗng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: không có contest/entry. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB rỗng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: activeOnly omitted. Fixture/precondition: không có contest/entry. Route/action: GET /api/contests. |
| 8 | **Kết quả mong đợi** | Với Admin trên GET /api/contests (activeOnly omitted, DB rỗng): trả HTTP 200 OK danh sách cuộc thi; danh sách trả [], summary trả 0, chi tiết ID cụ thể trả 404. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 22. CON-READ-0022 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Admin / không lọc / một contest mở [CON-READ-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0022 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Admin / không lọc / một contest mở [CON-READ-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests với Admin / không lọc / một contest mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 active, chưa có winner. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'một contest mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: activeOnly omitted. Fixture/precondition: ContestId=3001 active, chưa có winner. Route/action: GET /api/contests. |
| 8 | **Kết quả mong đợi** | Với Admin trên GET /api/contests (activeOnly omitted, một contest mở): trả HTTP 200 OK danh sách cuộc thi; trả đúng contest 3001 với trạng thái active đang nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 23. CON-READ-0023 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Admin / không lọc / contest đóng [CON-READ-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0023 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Admin / không lọc / contest đóng [CON-READ-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests với Admin / không lọc / contest đóng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate đã qua. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đóng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: activeOnly omitted. Fixture/precondition: ContestId=3001 có EndDate đã qua. Route/action: GET /api/contests. |
| 8 | **Kết quả mong đợi** | Với Admin trên GET /api/contests (activeOnly omitted, contest đóng): trả HTTP 200 OK danh sách cuộc thi; activeOnly=true loại record hết hạn khỏi danh sách; unfiltered vẫn phản ánh trạng thái đã đóng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 24. CON-READ-0024 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Admin / không lọc / contest đã có winner [CON-READ-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0024 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Admin / không lọc / contest đã có winner [CON-READ-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests với Admin / không lọc / contest đã có winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có entry IsWinner=true. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã có winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: activeOnly omitted. Fixture/precondition: ContestId=3001 có entry IsWinner=true. Route/action: GET /api/contests. |
| 8 | **Kết quả mong đợi** | Với Admin trên GET /api/contests (activeOnly omitted, contest đã có winner): trả HTTP 200 OK danh sách cuộc thi; response phản ánh cuộc thi đã có người thắng và không còn mở nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 25. CON-READ-0025 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Admin / không lọc / trang ngoài phạm vi [CON-READ-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0025 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Admin / không lọc / trang ngoài phạm vi [CON-READ-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests với Admin / không lọc / trang ngoài phạm vi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed > 50 contest (gồm 3001), page=9999&pageSize=100. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'trang ngoài phạm vi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: activeOnly omitted. Fixture/precondition: seed > 50 contest (gồm 3001), page=9999&pageSize=100. Route/action: GET /api/contests. |
| 8 | **Kết quả mong đợi** | Với Admin trên GET /api/contests (activeOnly omitted, trang ngoài phạm vi): trả HTTP 200 OK danh sách cuộc thi; paged clamp pageSize <= 50 và xử lý trang vượt biên an toàn không lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 26. CON-READ-0026 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Admin / chỉ contest active / DB rỗng [CON-READ-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0026 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Admin / chỉ contest active / DB rỗng [CON-READ-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests với Admin / chỉ contest active / DB rỗng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: không có contest/entry. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB rỗng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: activeOnly=true. Fixture/precondition: không có contest/entry. Route/action: GET /api/contests. |
| 8 | **Kết quả mong đợi** | Với Admin trên GET /api/contests (activeOnly=true, DB rỗng): trả HTTP 200 OK danh sách cuộc thi; danh sách trả [], summary trả 0, chi tiết ID cụ thể trả 404. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 27. CON-READ-0027 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Admin / chỉ contest active / một contest mở [CON-READ-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0027 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Admin / chỉ contest active / một contest mở [CON-READ-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests với Admin / chỉ contest active / một contest mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 active, chưa có winner. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'một contest mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: activeOnly=true. Fixture/precondition: ContestId=3001 active, chưa có winner. Route/action: GET /api/contests. |
| 8 | **Kết quả mong đợi** | Với Admin trên GET /api/contests (activeOnly=true, một contest mở): trả HTTP 200 OK danh sách cuộc thi; trả đúng contest 3001 với trạng thái active đang nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 28. CON-READ-0028 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Admin / chỉ contest active / contest đóng [CON-READ-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0028 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Admin / chỉ contest active / contest đóng [CON-READ-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests với Admin / chỉ contest active / contest đóng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate đã qua. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đóng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: activeOnly=true. Fixture/precondition: ContestId=3001 có EndDate đã qua. Route/action: GET /api/contests. |
| 8 | **Kết quả mong đợi** | Với Admin trên GET /api/contests (activeOnly=true, contest đóng): trả HTTP 200 OK danh sách cuộc thi; activeOnly=true loại record hết hạn khỏi danh sách; unfiltered vẫn phản ánh trạng thái đã đóng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 29. CON-READ-0029 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Admin / chỉ contest active / contest đã có winner [CON-READ-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0029 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Admin / chỉ contest active / contest đã có winner [CON-READ-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests với Admin / chỉ contest active / contest đã có winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có entry IsWinner=true. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã có winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: activeOnly=true. Fixture/precondition: ContestId=3001 có entry IsWinner=true. Route/action: GET /api/contests. |
| 8 | **Kết quả mong đợi** | Với Admin trên GET /api/contests (activeOnly=true, contest đã có winner): trả HTTP 200 OK danh sách cuộc thi; response phản ánh cuộc thi đã có người thắng và không còn mở nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 30. CON-READ-0030 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Admin / chỉ contest active / trang ngoài phạm vi [CON-READ-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0030 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests] — Admin / chỉ contest active / trang ngoài phạm vi [CON-READ-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests với Admin / chỉ contest active / trang ngoài phạm vi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed > 50 contest (gồm 3001), page=9999&pageSize=100. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'trang ngoài phạm vi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: activeOnly=true. Fixture/precondition: seed > 50 contest (gồm 3001), page=9999&pageSize=100. Route/action: GET /api/contests. |
| 8 | **Kết quả mong đợi** | Với Admin trên GET /api/contests (activeOnly=true, trang ngoài phạm vi): trả HTTP 200 OK danh sách cuộc thi; paged clamp pageSize <= 50 và xử lý trang vượt biên an toàn không lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 31. CON-READ-0031 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Guest / không lọc / DB rỗng [CON-READ-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0031 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Guest / không lọc / DB rỗng [CON-READ-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/summary với Guest / không lọc / DB rỗng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: không có contest/entry. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/summary với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB rỗng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: activeOnly omitted. Fixture/precondition: không có contest/entry. Route/action: GET /api/contests/summary. |
| 8 | **Kết quả mong đợi** | Với Guest trên GET /api/contests/summary (activeOnly omitted, DB rỗng): trả HTTP 200 OK kèm tổng số cuộc thi/đang mở/bài dự thi; danh sách trả [], summary trả 0, chi tiết ID cụ thể trả 404. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 32. CON-READ-0032 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Guest / không lọc / một contest mở [CON-READ-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0032 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Guest / không lọc / một contest mở [CON-READ-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/summary với Guest / không lọc / một contest mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 active, chưa có winner. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/summary với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'một contest mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: activeOnly omitted. Fixture/precondition: ContestId=3001 active, chưa có winner. Route/action: GET /api/contests/summary. |
| 8 | **Kết quả mong đợi** | Với Guest trên GET /api/contests/summary (activeOnly omitted, một contest mở): trả HTTP 200 OK kèm tổng số cuộc thi/đang mở/bài dự thi; trả đúng contest 3001 với trạng thái active đang nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 33. CON-READ-0033 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Guest / không lọc / contest đóng [CON-READ-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0033 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Guest / không lọc / contest đóng [CON-READ-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/summary với Guest / không lọc / contest đóng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate đã qua. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/summary với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đóng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: activeOnly omitted. Fixture/precondition: ContestId=3001 có EndDate đã qua. Route/action: GET /api/contests/summary. |
| 8 | **Kết quả mong đợi** | Với Guest trên GET /api/contests/summary (activeOnly omitted, contest đóng): trả HTTP 200 OK kèm tổng số cuộc thi/đang mở/bài dự thi; activeOnly=true loại record hết hạn khỏi danh sách; unfiltered vẫn phản ánh trạng thái đã đóng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 34. CON-READ-0034 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Guest / không lọc / contest đã có winner [CON-READ-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0034 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Guest / không lọc / contest đã có winner [CON-READ-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/summary với Guest / không lọc / contest đã có winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có entry IsWinner=true. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/summary với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã có winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: activeOnly omitted. Fixture/precondition: ContestId=3001 có entry IsWinner=true. Route/action: GET /api/contests/summary. |
| 8 | **Kết quả mong đợi** | Với Guest trên GET /api/contests/summary (activeOnly omitted, contest đã có winner): trả HTTP 200 OK kèm tổng số cuộc thi/đang mở/bài dự thi; response phản ánh cuộc thi đã có người thắng và không còn mở nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 35. CON-READ-0035 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Guest / không lọc / trang ngoài phạm vi [CON-READ-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0035 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Guest / không lọc / trang ngoài phạm vi [CON-READ-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/summary với Guest / không lọc / trang ngoài phạm vi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed > 50 contest (gồm 3001), page=9999&pageSize=100. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/summary với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'trang ngoài phạm vi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: activeOnly omitted. Fixture/precondition: seed > 50 contest (gồm 3001), page=9999&pageSize=100. Route/action: GET /api/contests/summary. |
| 8 | **Kết quả mong đợi** | Với Guest trên GET /api/contests/summary (activeOnly omitted, trang ngoài phạm vi): trả HTTP 200 OK kèm tổng số cuộc thi/đang mở/bài dự thi; paged clamp pageSize <= 50 và xử lý trang vượt biên an toàn không lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 36. CON-READ-0036 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Guest / chỉ contest active / DB rỗng [CON-READ-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0036 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Guest / chỉ contest active / DB rỗng [CON-READ-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/summary với Guest / chỉ contest active / DB rỗng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: không có contest/entry. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/summary với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB rỗng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: activeOnly=true. Fixture/precondition: không có contest/entry. Route/action: GET /api/contests/summary. |
| 8 | **Kết quả mong đợi** | Với Guest trên GET /api/contests/summary (activeOnly=true, DB rỗng): trả HTTP 200 OK kèm tổng số cuộc thi/đang mở/bài dự thi; danh sách trả [], summary trả 0, chi tiết ID cụ thể trả 404. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 37. CON-READ-0037 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Guest / chỉ contest active / một contest mở [CON-READ-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0037 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Guest / chỉ contest active / một contest mở [CON-READ-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/summary với Guest / chỉ contest active / một contest mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 active, chưa có winner. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/summary với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'một contest mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: activeOnly=true. Fixture/precondition: ContestId=3001 active, chưa có winner. Route/action: GET /api/contests/summary. |
| 8 | **Kết quả mong đợi** | Với Guest trên GET /api/contests/summary (activeOnly=true, một contest mở): trả HTTP 200 OK kèm tổng số cuộc thi/đang mở/bài dự thi; trả đúng contest 3001 với trạng thái active đang nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 38. CON-READ-0038 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Guest / chỉ contest active / contest đóng [CON-READ-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0038 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Guest / chỉ contest active / contest đóng [CON-READ-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/summary với Guest / chỉ contest active / contest đóng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate đã qua. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/summary với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đóng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: activeOnly=true. Fixture/precondition: ContestId=3001 có EndDate đã qua. Route/action: GET /api/contests/summary. |
| 8 | **Kết quả mong đợi** | Với Guest trên GET /api/contests/summary (activeOnly=true, contest đóng): trả HTTP 200 OK kèm tổng số cuộc thi/đang mở/bài dự thi; activeOnly=true loại record hết hạn khỏi danh sách; unfiltered vẫn phản ánh trạng thái đã đóng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 39. CON-READ-0039 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Guest / chỉ contest active / contest đã có winner [CON-READ-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0039 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Guest / chỉ contest active / contest đã có winner [CON-READ-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/summary với Guest / chỉ contest active / contest đã có winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có entry IsWinner=true. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/summary với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã có winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: activeOnly=true. Fixture/precondition: ContestId=3001 có entry IsWinner=true. Route/action: GET /api/contests/summary. |
| 8 | **Kết quả mong đợi** | Với Guest trên GET /api/contests/summary (activeOnly=true, contest đã có winner): trả HTTP 200 OK kèm tổng số cuộc thi/đang mở/bài dự thi; response phản ánh cuộc thi đã có người thắng và không còn mở nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 40. CON-READ-0040 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Guest / chỉ contest active / trang ngoài phạm vi [CON-READ-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0040 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Guest / chỉ contest active / trang ngoài phạm vi [CON-READ-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/summary với Guest / chỉ contest active / trang ngoài phạm vi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed > 50 contest (gồm 3001), page=9999&pageSize=100. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/summary với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'trang ngoài phạm vi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: activeOnly=true. Fixture/precondition: seed > 50 contest (gồm 3001), page=9999&pageSize=100. Route/action: GET /api/contests/summary. |
| 8 | **Kết quả mong đợi** | Với Guest trên GET /api/contests/summary (activeOnly=true, trang ngoài phạm vi): trả HTTP 200 OK kèm tổng số cuộc thi/đang mở/bài dự thi; paged clamp pageSize <= 50 và xử lý trang vượt biên an toàn không lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 41. CON-READ-0041 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Member còn hạn / không lọc / DB rỗng [CON-READ-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0041 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Member còn hạn / không lọc / DB rỗng [CON-READ-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/summary với Member còn hạn / không lọc / DB rỗng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: không có contest/entry. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/summary với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB rỗng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: activeOnly omitted. Fixture/precondition: không có contest/entry. Route/action: GET /api/contests/summary. |
| 8 | **Kết quả mong đợi** | Với Member còn hạn trên GET /api/contests/summary (activeOnly omitted, DB rỗng): trả HTTP 200 OK kèm tổng số cuộc thi/đang mở/bài dự thi; danh sách trả [], summary trả 0, chi tiết ID cụ thể trả 404. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 42. CON-READ-0042 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Member còn hạn / không lọc / một contest mở [CON-READ-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0042 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Member còn hạn / không lọc / một contest mở [CON-READ-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/summary với Member còn hạn / không lọc / một contest mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 active, chưa có winner. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/summary với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'một contest mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: activeOnly omitted. Fixture/precondition: ContestId=3001 active, chưa có winner. Route/action: GET /api/contests/summary. |
| 8 | **Kết quả mong đợi** | Với Member còn hạn trên GET /api/contests/summary (activeOnly omitted, một contest mở): trả HTTP 200 OK kèm tổng số cuộc thi/đang mở/bài dự thi; trả đúng contest 3001 với trạng thái active đang nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 43. CON-READ-0043 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Member còn hạn / không lọc / contest đóng [CON-READ-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0043 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Member còn hạn / không lọc / contest đóng [CON-READ-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/summary với Member còn hạn / không lọc / contest đóng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate đã qua. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/summary với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đóng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: activeOnly omitted. Fixture/precondition: ContestId=3001 có EndDate đã qua. Route/action: GET /api/contests/summary. |
| 8 | **Kết quả mong đợi** | Với Member còn hạn trên GET /api/contests/summary (activeOnly omitted, contest đóng): trả HTTP 200 OK kèm tổng số cuộc thi/đang mở/bài dự thi; activeOnly=true loại record hết hạn khỏi danh sách; unfiltered vẫn phản ánh trạng thái đã đóng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 44. CON-READ-0044 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Member còn hạn / không lọc / contest đã có winner [CON-READ-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0044 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Member còn hạn / không lọc / contest đã có winner [CON-READ-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/summary với Member còn hạn / không lọc / contest đã có winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có entry IsWinner=true. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/summary với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã có winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: activeOnly omitted. Fixture/precondition: ContestId=3001 có entry IsWinner=true. Route/action: GET /api/contests/summary. |
| 8 | **Kết quả mong đợi** | Với Member còn hạn trên GET /api/contests/summary (activeOnly omitted, contest đã có winner): trả HTTP 200 OK kèm tổng số cuộc thi/đang mở/bài dự thi; response phản ánh cuộc thi đã có người thắng và không còn mở nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 45. CON-READ-0045 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Member còn hạn / không lọc / trang ngoài phạm vi [CON-READ-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0045 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Member còn hạn / không lọc / trang ngoài phạm vi [CON-READ-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/summary với Member còn hạn / không lọc / trang ngoài phạm vi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed > 50 contest (gồm 3001), page=9999&pageSize=100. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/summary với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'trang ngoài phạm vi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: activeOnly omitted. Fixture/precondition: seed > 50 contest (gồm 3001), page=9999&pageSize=100. Route/action: GET /api/contests/summary. |
| 8 | **Kết quả mong đợi** | Với Member còn hạn trên GET /api/contests/summary (activeOnly omitted, trang ngoài phạm vi): trả HTTP 200 OK kèm tổng số cuộc thi/đang mở/bài dự thi; paged clamp pageSize <= 50 và xử lý trang vượt biên an toàn không lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 46. CON-READ-0046 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Member còn hạn / chỉ contest active / DB rỗng [CON-READ-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0046 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Member còn hạn / chỉ contest active / DB rỗng [CON-READ-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/summary với Member còn hạn / chỉ contest active / DB rỗng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: không có contest/entry. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/summary với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB rỗng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: activeOnly=true. Fixture/precondition: không có contest/entry. Route/action: GET /api/contests/summary. |
| 8 | **Kết quả mong đợi** | Với Member còn hạn trên GET /api/contests/summary (activeOnly=true, DB rỗng): trả HTTP 200 OK kèm tổng số cuộc thi/đang mở/bài dự thi; danh sách trả [], summary trả 0, chi tiết ID cụ thể trả 404. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 47. CON-READ-0047 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Member còn hạn / chỉ contest active / một contest mở [CON-READ-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0047 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Member còn hạn / chỉ contest active / một contest mở [CON-READ-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/summary với Member còn hạn / chỉ contest active / một contest mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 active, chưa có winner. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/summary với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'một contest mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: activeOnly=true. Fixture/precondition: ContestId=3001 active, chưa có winner. Route/action: GET /api/contests/summary. |
| 8 | **Kết quả mong đợi** | Với Member còn hạn trên GET /api/contests/summary (activeOnly=true, một contest mở): trả HTTP 200 OK kèm tổng số cuộc thi/đang mở/bài dự thi; trả đúng contest 3001 với trạng thái active đang nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 48. CON-READ-0048 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Member còn hạn / chỉ contest active / contest đóng [CON-READ-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0048 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Member còn hạn / chỉ contest active / contest đóng [CON-READ-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/summary với Member còn hạn / chỉ contest active / contest đóng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate đã qua. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/summary với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đóng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: activeOnly=true. Fixture/precondition: ContestId=3001 có EndDate đã qua. Route/action: GET /api/contests/summary. |
| 8 | **Kết quả mong đợi** | Với Member còn hạn trên GET /api/contests/summary (activeOnly=true, contest đóng): trả HTTP 200 OK kèm tổng số cuộc thi/đang mở/bài dự thi; activeOnly=true loại record hết hạn khỏi danh sách; unfiltered vẫn phản ánh trạng thái đã đóng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 49. CON-READ-0049 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Member còn hạn / chỉ contest active / contest đã có winner [CON-READ-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0049 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Member còn hạn / chỉ contest active / contest đã có winner [CON-READ-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/summary với Member còn hạn / chỉ contest active / contest đã có winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có entry IsWinner=true. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/summary với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã có winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: activeOnly=true. Fixture/precondition: ContestId=3001 có entry IsWinner=true. Route/action: GET /api/contests/summary. |
| 8 | **Kết quả mong đợi** | Với Member còn hạn trên GET /api/contests/summary (activeOnly=true, contest đã có winner): trả HTTP 200 OK kèm tổng số cuộc thi/đang mở/bài dự thi; response phản ánh cuộc thi đã có người thắng và không còn mở nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 50. CON-READ-0050 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Member còn hạn / chỉ contest active / trang ngoài phạm vi [CON-READ-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0050 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Member còn hạn / chỉ contest active / trang ngoài phạm vi [CON-READ-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/summary với Member còn hạn / chỉ contest active / trang ngoài phạm vi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed > 50 contest (gồm 3001), page=9999&pageSize=100. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/summary với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'trang ngoài phạm vi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: activeOnly=true. Fixture/precondition: seed > 50 contest (gồm 3001), page=9999&pageSize=100. Route/action: GET /api/contests/summary. |
| 8 | **Kết quả mong đợi** | Với Member còn hạn trên GET /api/contests/summary (activeOnly=true, trang ngoài phạm vi): trả HTTP 200 OK kèm tổng số cuộc thi/đang mở/bài dự thi; paged clamp pageSize <= 50 và xử lý trang vượt biên an toàn không lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 51. CON-READ-0051 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Admin / không lọc / DB rỗng [CON-READ-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0051 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Admin / không lọc / DB rỗng [CON-READ-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/summary với Admin / không lọc / DB rỗng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: không có contest/entry. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/summary với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB rỗng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: activeOnly omitted. Fixture/precondition: không có contest/entry. Route/action: GET /api/contests/summary. |
| 8 | **Kết quả mong đợi** | Với Admin trên GET /api/contests/summary (activeOnly omitted, DB rỗng): trả HTTP 200 OK kèm tổng số cuộc thi/đang mở/bài dự thi; danh sách trả [], summary trả 0, chi tiết ID cụ thể trả 404. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 52. CON-READ-0052 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Admin / không lọc / một contest mở [CON-READ-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0052 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Admin / không lọc / một contest mở [CON-READ-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/summary với Admin / không lọc / một contest mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 active, chưa có winner. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/summary với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'một contest mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: activeOnly omitted. Fixture/precondition: ContestId=3001 active, chưa có winner. Route/action: GET /api/contests/summary. |
| 8 | **Kết quả mong đợi** | Với Admin trên GET /api/contests/summary (activeOnly omitted, một contest mở): trả HTTP 200 OK kèm tổng số cuộc thi/đang mở/bài dự thi; trả đúng contest 3001 với trạng thái active đang nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 53. CON-READ-0053 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Admin / không lọc / contest đóng [CON-READ-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0053 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Admin / không lọc / contest đóng [CON-READ-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/summary với Admin / không lọc / contest đóng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate đã qua. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/summary với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đóng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: activeOnly omitted. Fixture/precondition: ContestId=3001 có EndDate đã qua. Route/action: GET /api/contests/summary. |
| 8 | **Kết quả mong đợi** | Với Admin trên GET /api/contests/summary (activeOnly omitted, contest đóng): trả HTTP 200 OK kèm tổng số cuộc thi/đang mở/bài dự thi; activeOnly=true loại record hết hạn khỏi danh sách; unfiltered vẫn phản ánh trạng thái đã đóng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 54. CON-READ-0054 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Admin / không lọc / contest đã có winner [CON-READ-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0054 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Admin / không lọc / contest đã có winner [CON-READ-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/summary với Admin / không lọc / contest đã có winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có entry IsWinner=true. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/summary với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã có winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: activeOnly omitted. Fixture/precondition: ContestId=3001 có entry IsWinner=true. Route/action: GET /api/contests/summary. |
| 8 | **Kết quả mong đợi** | Với Admin trên GET /api/contests/summary (activeOnly omitted, contest đã có winner): trả HTTP 200 OK kèm tổng số cuộc thi/đang mở/bài dự thi; response phản ánh cuộc thi đã có người thắng và không còn mở nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 55. CON-READ-0055 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Admin / không lọc / trang ngoài phạm vi [CON-READ-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0055 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Admin / không lọc / trang ngoài phạm vi [CON-READ-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/summary với Admin / không lọc / trang ngoài phạm vi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed > 50 contest (gồm 3001), page=9999&pageSize=100. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/summary với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'trang ngoài phạm vi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: activeOnly omitted. Fixture/precondition: seed > 50 contest (gồm 3001), page=9999&pageSize=100. Route/action: GET /api/contests/summary. |
| 8 | **Kết quả mong đợi** | Với Admin trên GET /api/contests/summary (activeOnly omitted, trang ngoài phạm vi): trả HTTP 200 OK kèm tổng số cuộc thi/đang mở/bài dự thi; paged clamp pageSize <= 50 và xử lý trang vượt biên an toàn không lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 56. CON-READ-0056 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Admin / chỉ contest active / DB rỗng [CON-READ-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0056 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Admin / chỉ contest active / DB rỗng [CON-READ-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/summary với Admin / chỉ contest active / DB rỗng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: không có contest/entry. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/summary với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB rỗng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: activeOnly=true. Fixture/precondition: không có contest/entry. Route/action: GET /api/contests/summary. |
| 8 | **Kết quả mong đợi** | Với Admin trên GET /api/contests/summary (activeOnly=true, DB rỗng): trả HTTP 200 OK kèm tổng số cuộc thi/đang mở/bài dự thi; danh sách trả [], summary trả 0, chi tiết ID cụ thể trả 404. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 57. CON-READ-0057 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Admin / chỉ contest active / một contest mở [CON-READ-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0057 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Admin / chỉ contest active / một contest mở [CON-READ-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/summary với Admin / chỉ contest active / một contest mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 active, chưa có winner. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/summary với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'một contest mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: activeOnly=true. Fixture/precondition: ContestId=3001 active, chưa có winner. Route/action: GET /api/contests/summary. |
| 8 | **Kết quả mong đợi** | Với Admin trên GET /api/contests/summary (activeOnly=true, một contest mở): trả HTTP 200 OK kèm tổng số cuộc thi/đang mở/bài dự thi; trả đúng contest 3001 với trạng thái active đang nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 58. CON-READ-0058 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Admin / chỉ contest active / contest đóng [CON-READ-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0058 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Admin / chỉ contest active / contest đóng [CON-READ-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/summary với Admin / chỉ contest active / contest đóng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate đã qua. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/summary với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đóng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: activeOnly=true. Fixture/precondition: ContestId=3001 có EndDate đã qua. Route/action: GET /api/contests/summary. |
| 8 | **Kết quả mong đợi** | Với Admin trên GET /api/contests/summary (activeOnly=true, contest đóng): trả HTTP 200 OK kèm tổng số cuộc thi/đang mở/bài dự thi; activeOnly=true loại record hết hạn khỏi danh sách; unfiltered vẫn phản ánh trạng thái đã đóng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 59. CON-READ-0059 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Admin / chỉ contest active / contest đã có winner [CON-READ-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0059 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Admin / chỉ contest active / contest đã có winner [CON-READ-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/summary với Admin / chỉ contest active / contest đã có winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có entry IsWinner=true. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/summary với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã có winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: activeOnly=true. Fixture/precondition: ContestId=3001 có entry IsWinner=true. Route/action: GET /api/contests/summary. |
| 8 | **Kết quả mong đợi** | Với Admin trên GET /api/contests/summary (activeOnly=true, contest đã có winner): trả HTTP 200 OK kèm tổng số cuộc thi/đang mở/bài dự thi; response phản ánh cuộc thi đã có người thắng và không còn mở nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 60. CON-READ-0060 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Admin / chỉ contest active / trang ngoài phạm vi [CON-READ-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0060 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/summary] — Admin / chỉ contest active / trang ngoài phạm vi [CON-READ-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/summary với Admin / chỉ contest active / trang ngoài phạm vi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed > 50 contest (gồm 3001), page=9999&pageSize=100. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/summary với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'trang ngoài phạm vi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: activeOnly=true. Fixture/precondition: seed > 50 contest (gồm 3001), page=9999&pageSize=100. Route/action: GET /api/contests/summary. |
| 8 | **Kết quả mong đợi** | Với Admin trên GET /api/contests/summary (activeOnly=true, trang ngoài phạm vi): trả HTTP 200 OK kèm tổng số cuộc thi/đang mở/bài dự thi; paged clamp pageSize <= 50 và xử lý trang vượt biên an toàn không lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 61. CON-READ-0061 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Guest / không lọc / DB rỗng [CON-READ-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0061 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Guest / không lọc / DB rỗng [CON-READ-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/paged với Guest / không lọc / DB rỗng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: không có contest/entry. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/paged với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB rỗng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: activeOnly omitted. Fixture/precondition: không có contest/entry. Route/action: GET /api/contests/paged. |
| 8 | **Kết quả mong đợi** | Với Guest trên GET /api/contests/paged (activeOnly omitted, DB rỗng): trả HTTP 200 OK dạng PagedResult (clamp page >= 1, pageSize <= 50); danh sách trả [], summary trả 0, chi tiết ID cụ thể trả 404. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 62. CON-READ-0062 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Guest / không lọc / một contest mở [CON-READ-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0062 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Guest / không lọc / một contest mở [CON-READ-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/paged với Guest / không lọc / một contest mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 active, chưa có winner. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/paged với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'một contest mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: activeOnly omitted. Fixture/precondition: ContestId=3001 active, chưa có winner. Route/action: GET /api/contests/paged. |
| 8 | **Kết quả mong đợi** | Với Guest trên GET /api/contests/paged (activeOnly omitted, một contest mở): trả HTTP 200 OK dạng PagedResult (clamp page >= 1, pageSize <= 50); trả đúng contest 3001 với trạng thái active đang nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 63. CON-READ-0063 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Guest / không lọc / contest đóng [CON-READ-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0063 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Guest / không lọc / contest đóng [CON-READ-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/paged với Guest / không lọc / contest đóng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate đã qua. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/paged với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đóng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: activeOnly omitted. Fixture/precondition: ContestId=3001 có EndDate đã qua. Route/action: GET /api/contests/paged. |
| 8 | **Kết quả mong đợi** | Với Guest trên GET /api/contests/paged (activeOnly omitted, contest đóng): trả HTTP 200 OK dạng PagedResult (clamp page >= 1, pageSize <= 50); activeOnly=true loại record hết hạn khỏi danh sách; unfiltered vẫn phản ánh trạng thái đã đóng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 64. CON-READ-0064 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Guest / không lọc / contest đã có winner [CON-READ-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0064 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Guest / không lọc / contest đã có winner [CON-READ-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/paged với Guest / không lọc / contest đã có winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có entry IsWinner=true. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/paged với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã có winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: activeOnly omitted. Fixture/precondition: ContestId=3001 có entry IsWinner=true. Route/action: GET /api/contests/paged. |
| 8 | **Kết quả mong đợi** | Với Guest trên GET /api/contests/paged (activeOnly omitted, contest đã có winner): trả HTTP 200 OK dạng PagedResult (clamp page >= 1, pageSize <= 50); response phản ánh cuộc thi đã có người thắng và không còn mở nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 65. CON-READ-0065 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Guest / không lọc / trang ngoài phạm vi [CON-READ-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0065 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Guest / không lọc / trang ngoài phạm vi [CON-READ-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/paged với Guest / không lọc / trang ngoài phạm vi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed > 50 contest (gồm 3001), page=9999&pageSize=100. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/paged với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'trang ngoài phạm vi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: activeOnly omitted. Fixture/precondition: seed > 50 contest (gồm 3001), page=9999&pageSize=100. Route/action: GET /api/contests/paged. |
| 8 | **Kết quả mong đợi** | Với Guest trên GET /api/contests/paged (activeOnly omitted, trang ngoài phạm vi): trả HTTP 200 OK dạng PagedResult (clamp page >= 1, pageSize <= 50); paged clamp pageSize <= 50 và xử lý trang vượt biên an toàn không lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 66. CON-READ-0066 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Guest / chỉ contest active / DB rỗng [CON-READ-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0066 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Guest / chỉ contest active / DB rỗng [CON-READ-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/paged với Guest / chỉ contest active / DB rỗng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: không có contest/entry. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/paged với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB rỗng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: activeOnly=true. Fixture/precondition: không có contest/entry. Route/action: GET /api/contests/paged. |
| 8 | **Kết quả mong đợi** | Với Guest trên GET /api/contests/paged (activeOnly=true, DB rỗng): trả HTTP 200 OK dạng PagedResult (clamp page >= 1, pageSize <= 50); danh sách trả [], summary trả 0, chi tiết ID cụ thể trả 404. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 67. CON-READ-0067 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Guest / chỉ contest active / một contest mở [CON-READ-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0067 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Guest / chỉ contest active / một contest mở [CON-READ-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/paged với Guest / chỉ contest active / một contest mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 active, chưa có winner. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/paged với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'một contest mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: activeOnly=true. Fixture/precondition: ContestId=3001 active, chưa có winner. Route/action: GET /api/contests/paged. |
| 8 | **Kết quả mong đợi** | Với Guest trên GET /api/contests/paged (activeOnly=true, một contest mở): trả HTTP 200 OK dạng PagedResult (clamp page >= 1, pageSize <= 50); trả đúng contest 3001 với trạng thái active đang nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 68. CON-READ-0068 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Guest / chỉ contest active / contest đóng [CON-READ-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0068 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Guest / chỉ contest active / contest đóng [CON-READ-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/paged với Guest / chỉ contest active / contest đóng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate đã qua. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/paged với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đóng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: activeOnly=true. Fixture/precondition: ContestId=3001 có EndDate đã qua. Route/action: GET /api/contests/paged. |
| 8 | **Kết quả mong đợi** | Với Guest trên GET /api/contests/paged (activeOnly=true, contest đóng): trả HTTP 200 OK dạng PagedResult (clamp page >= 1, pageSize <= 50); activeOnly=true loại record hết hạn khỏi danh sách; unfiltered vẫn phản ánh trạng thái đã đóng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 69. CON-READ-0069 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Guest / chỉ contest active / contest đã có winner [CON-READ-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0069 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Guest / chỉ contest active / contest đã có winner [CON-READ-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/paged với Guest / chỉ contest active / contest đã có winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có entry IsWinner=true. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/paged với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã có winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: activeOnly=true. Fixture/precondition: ContestId=3001 có entry IsWinner=true. Route/action: GET /api/contests/paged. |
| 8 | **Kết quả mong đợi** | Với Guest trên GET /api/contests/paged (activeOnly=true, contest đã có winner): trả HTTP 200 OK dạng PagedResult (clamp page >= 1, pageSize <= 50); response phản ánh cuộc thi đã có người thắng và không còn mở nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 70. CON-READ-0070 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Guest / chỉ contest active / trang ngoài phạm vi [CON-READ-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0070 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Guest / chỉ contest active / trang ngoài phạm vi [CON-READ-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/paged với Guest / chỉ contest active / trang ngoài phạm vi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed > 50 contest (gồm 3001), page=9999&pageSize=100. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/paged với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'trang ngoài phạm vi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: activeOnly=true. Fixture/precondition: seed > 50 contest (gồm 3001), page=9999&pageSize=100. Route/action: GET /api/contests/paged. |
| 8 | **Kết quả mong đợi** | Với Guest trên GET /api/contests/paged (activeOnly=true, trang ngoài phạm vi): trả HTTP 200 OK dạng PagedResult (clamp page >= 1, pageSize <= 50); paged clamp pageSize <= 50 và xử lý trang vượt biên an toàn không lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 71. CON-READ-0071 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Member còn hạn / không lọc / DB rỗng [CON-READ-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0071 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Member còn hạn / không lọc / DB rỗng [CON-READ-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/paged với Member còn hạn / không lọc / DB rỗng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: không có contest/entry. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/paged với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB rỗng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: activeOnly omitted. Fixture/precondition: không có contest/entry. Route/action: GET /api/contests/paged. |
| 8 | **Kết quả mong đợi** | Với Member còn hạn trên GET /api/contests/paged (activeOnly omitted, DB rỗng): trả HTTP 200 OK dạng PagedResult (clamp page >= 1, pageSize <= 50); danh sách trả [], summary trả 0, chi tiết ID cụ thể trả 404. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 72. CON-READ-0072 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Member còn hạn / không lọc / một contest mở [CON-READ-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0072 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Member còn hạn / không lọc / một contest mở [CON-READ-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/paged với Member còn hạn / không lọc / một contest mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 active, chưa có winner. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/paged với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'một contest mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: activeOnly omitted. Fixture/precondition: ContestId=3001 active, chưa có winner. Route/action: GET /api/contests/paged. |
| 8 | **Kết quả mong đợi** | Với Member còn hạn trên GET /api/contests/paged (activeOnly omitted, một contest mở): trả HTTP 200 OK dạng PagedResult (clamp page >= 1, pageSize <= 50); trả đúng contest 3001 với trạng thái active đang nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 73. CON-READ-0073 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Member còn hạn / không lọc / contest đóng [CON-READ-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0073 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Member còn hạn / không lọc / contest đóng [CON-READ-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/paged với Member còn hạn / không lọc / contest đóng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate đã qua. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/paged với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đóng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: activeOnly omitted. Fixture/precondition: ContestId=3001 có EndDate đã qua. Route/action: GET /api/contests/paged. |
| 8 | **Kết quả mong đợi** | Với Member còn hạn trên GET /api/contests/paged (activeOnly omitted, contest đóng): trả HTTP 200 OK dạng PagedResult (clamp page >= 1, pageSize <= 50); activeOnly=true loại record hết hạn khỏi danh sách; unfiltered vẫn phản ánh trạng thái đã đóng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 74. CON-READ-0074 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Member còn hạn / không lọc / contest đã có winner [CON-READ-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0074 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Member còn hạn / không lọc / contest đã có winner [CON-READ-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/paged với Member còn hạn / không lọc / contest đã có winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có entry IsWinner=true. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/paged với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã có winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: activeOnly omitted. Fixture/precondition: ContestId=3001 có entry IsWinner=true. Route/action: GET /api/contests/paged. |
| 8 | **Kết quả mong đợi** | Với Member còn hạn trên GET /api/contests/paged (activeOnly omitted, contest đã có winner): trả HTTP 200 OK dạng PagedResult (clamp page >= 1, pageSize <= 50); response phản ánh cuộc thi đã có người thắng và không còn mở nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 75. CON-READ-0075 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Member còn hạn / không lọc / trang ngoài phạm vi [CON-READ-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0075 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Member còn hạn / không lọc / trang ngoài phạm vi [CON-READ-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/paged với Member còn hạn / không lọc / trang ngoài phạm vi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed > 50 contest (gồm 3001), page=9999&pageSize=100. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/paged với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'trang ngoài phạm vi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: activeOnly omitted. Fixture/precondition: seed > 50 contest (gồm 3001), page=9999&pageSize=100. Route/action: GET /api/contests/paged. |
| 8 | **Kết quả mong đợi** | Với Member còn hạn trên GET /api/contests/paged (activeOnly omitted, trang ngoài phạm vi): trả HTTP 200 OK dạng PagedResult (clamp page >= 1, pageSize <= 50); paged clamp pageSize <= 50 và xử lý trang vượt biên an toàn không lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 76. CON-READ-0076 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Member còn hạn / chỉ contest active / DB rỗng [CON-READ-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0076 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Member còn hạn / chỉ contest active / DB rỗng [CON-READ-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/paged với Member còn hạn / chỉ contest active / DB rỗng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: không có contest/entry. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/paged với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB rỗng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: activeOnly=true. Fixture/precondition: không có contest/entry. Route/action: GET /api/contests/paged. |
| 8 | **Kết quả mong đợi** | Với Member còn hạn trên GET /api/contests/paged (activeOnly=true, DB rỗng): trả HTTP 200 OK dạng PagedResult (clamp page >= 1, pageSize <= 50); danh sách trả [], summary trả 0, chi tiết ID cụ thể trả 404. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 77. CON-READ-0077 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Member còn hạn / chỉ contest active / một contest mở [CON-READ-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0077 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Member còn hạn / chỉ contest active / một contest mở [CON-READ-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/paged với Member còn hạn / chỉ contest active / một contest mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 active, chưa có winner. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/paged với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'một contest mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: activeOnly=true. Fixture/precondition: ContestId=3001 active, chưa có winner. Route/action: GET /api/contests/paged. |
| 8 | **Kết quả mong đợi** | Với Member còn hạn trên GET /api/contests/paged (activeOnly=true, một contest mở): trả HTTP 200 OK dạng PagedResult (clamp page >= 1, pageSize <= 50); trả đúng contest 3001 với trạng thái active đang nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 78. CON-READ-0078 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Member còn hạn / chỉ contest active / contest đóng [CON-READ-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0078 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Member còn hạn / chỉ contest active / contest đóng [CON-READ-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/paged với Member còn hạn / chỉ contest active / contest đóng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate đã qua. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/paged với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đóng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: activeOnly=true. Fixture/precondition: ContestId=3001 có EndDate đã qua. Route/action: GET /api/contests/paged. |
| 8 | **Kết quả mong đợi** | Với Member còn hạn trên GET /api/contests/paged (activeOnly=true, contest đóng): trả HTTP 200 OK dạng PagedResult (clamp page >= 1, pageSize <= 50); activeOnly=true loại record hết hạn khỏi danh sách; unfiltered vẫn phản ánh trạng thái đã đóng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 79. CON-READ-0079 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Member còn hạn / chỉ contest active / contest đã có winner [CON-READ-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0079 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Member còn hạn / chỉ contest active / contest đã có winner [CON-READ-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/paged với Member còn hạn / chỉ contest active / contest đã có winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có entry IsWinner=true. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/paged với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã có winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: activeOnly=true. Fixture/precondition: ContestId=3001 có entry IsWinner=true. Route/action: GET /api/contests/paged. |
| 8 | **Kết quả mong đợi** | Với Member còn hạn trên GET /api/contests/paged (activeOnly=true, contest đã có winner): trả HTTP 200 OK dạng PagedResult (clamp page >= 1, pageSize <= 50); response phản ánh cuộc thi đã có người thắng và không còn mở nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 80. CON-READ-0080 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Member còn hạn / chỉ contest active / trang ngoài phạm vi [CON-READ-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0080 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Member còn hạn / chỉ contest active / trang ngoài phạm vi [CON-READ-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/paged với Member còn hạn / chỉ contest active / trang ngoài phạm vi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed > 50 contest (gồm 3001), page=9999&pageSize=100. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/paged với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'trang ngoài phạm vi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: activeOnly=true. Fixture/precondition: seed > 50 contest (gồm 3001), page=9999&pageSize=100. Route/action: GET /api/contests/paged. |
| 8 | **Kết quả mong đợi** | Với Member còn hạn trên GET /api/contests/paged (activeOnly=true, trang ngoài phạm vi): trả HTTP 200 OK dạng PagedResult (clamp page >= 1, pageSize <= 50); paged clamp pageSize <= 50 và xử lý trang vượt biên an toàn không lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 81. CON-READ-0081 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Admin / không lọc / DB rỗng [CON-READ-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0081 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Admin / không lọc / DB rỗng [CON-READ-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/paged với Admin / không lọc / DB rỗng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: không có contest/entry. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/paged với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB rỗng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: activeOnly omitted. Fixture/precondition: không có contest/entry. Route/action: GET /api/contests/paged. |
| 8 | **Kết quả mong đợi** | Với Admin trên GET /api/contests/paged (activeOnly omitted, DB rỗng): trả HTTP 200 OK dạng PagedResult (clamp page >= 1, pageSize <= 50); danh sách trả [], summary trả 0, chi tiết ID cụ thể trả 404. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 82. CON-READ-0082 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Admin / không lọc / một contest mở [CON-READ-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0082 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Admin / không lọc / một contest mở [CON-READ-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/paged với Admin / không lọc / một contest mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 active, chưa có winner. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/paged với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'một contest mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: activeOnly omitted. Fixture/precondition: ContestId=3001 active, chưa có winner. Route/action: GET /api/contests/paged. |
| 8 | **Kết quả mong đợi** | Với Admin trên GET /api/contests/paged (activeOnly omitted, một contest mở): trả HTTP 200 OK dạng PagedResult (clamp page >= 1, pageSize <= 50); trả đúng contest 3001 với trạng thái active đang nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 83. CON-READ-0083 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Admin / không lọc / contest đóng [CON-READ-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0083 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Admin / không lọc / contest đóng [CON-READ-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/paged với Admin / không lọc / contest đóng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate đã qua. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/paged với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đóng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: activeOnly omitted. Fixture/precondition: ContestId=3001 có EndDate đã qua. Route/action: GET /api/contests/paged. |
| 8 | **Kết quả mong đợi** | Với Admin trên GET /api/contests/paged (activeOnly omitted, contest đóng): trả HTTP 200 OK dạng PagedResult (clamp page >= 1, pageSize <= 50); activeOnly=true loại record hết hạn khỏi danh sách; unfiltered vẫn phản ánh trạng thái đã đóng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 84. CON-READ-0084 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Admin / không lọc / contest đã có winner [CON-READ-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0084 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Admin / không lọc / contest đã có winner [CON-READ-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/paged với Admin / không lọc / contest đã có winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có entry IsWinner=true. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/paged với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã có winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: activeOnly omitted. Fixture/precondition: ContestId=3001 có entry IsWinner=true. Route/action: GET /api/contests/paged. |
| 8 | **Kết quả mong đợi** | Với Admin trên GET /api/contests/paged (activeOnly omitted, contest đã có winner): trả HTTP 200 OK dạng PagedResult (clamp page >= 1, pageSize <= 50); response phản ánh cuộc thi đã có người thắng và không còn mở nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 85. CON-READ-0085 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Admin / không lọc / trang ngoài phạm vi [CON-READ-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0085 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Admin / không lọc / trang ngoài phạm vi [CON-READ-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/paged với Admin / không lọc / trang ngoài phạm vi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed > 50 contest (gồm 3001), page=9999&pageSize=100. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/paged với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'trang ngoài phạm vi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: activeOnly omitted. Fixture/precondition: seed > 50 contest (gồm 3001), page=9999&pageSize=100. Route/action: GET /api/contests/paged. |
| 8 | **Kết quả mong đợi** | Với Admin trên GET /api/contests/paged (activeOnly omitted, trang ngoài phạm vi): trả HTTP 200 OK dạng PagedResult (clamp page >= 1, pageSize <= 50); paged clamp pageSize <= 50 và xử lý trang vượt biên an toàn không lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 86. CON-READ-0086 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Admin / chỉ contest active / DB rỗng [CON-READ-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0086 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Admin / chỉ contest active / DB rỗng [CON-READ-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/paged với Admin / chỉ contest active / DB rỗng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: không có contest/entry. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/paged với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB rỗng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: activeOnly=true. Fixture/precondition: không có contest/entry. Route/action: GET /api/contests/paged. |
| 8 | **Kết quả mong đợi** | Với Admin trên GET /api/contests/paged (activeOnly=true, DB rỗng): trả HTTP 200 OK dạng PagedResult (clamp page >= 1, pageSize <= 50); danh sách trả [], summary trả 0, chi tiết ID cụ thể trả 404. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 87. CON-READ-0087 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Admin / chỉ contest active / một contest mở [CON-READ-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0087 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Admin / chỉ contest active / một contest mở [CON-READ-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/paged với Admin / chỉ contest active / một contest mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 active, chưa có winner. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/paged với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'một contest mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: activeOnly=true. Fixture/precondition: ContestId=3001 active, chưa có winner. Route/action: GET /api/contests/paged. |
| 8 | **Kết quả mong đợi** | Với Admin trên GET /api/contests/paged (activeOnly=true, một contest mở): trả HTTP 200 OK dạng PagedResult (clamp page >= 1, pageSize <= 50); trả đúng contest 3001 với trạng thái active đang nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 88. CON-READ-0088 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Admin / chỉ contest active / contest đóng [CON-READ-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0088 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Admin / chỉ contest active / contest đóng [CON-READ-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/paged với Admin / chỉ contest active / contest đóng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate đã qua. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/paged với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đóng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: activeOnly=true. Fixture/precondition: ContestId=3001 có EndDate đã qua. Route/action: GET /api/contests/paged. |
| 8 | **Kết quả mong đợi** | Với Admin trên GET /api/contests/paged (activeOnly=true, contest đóng): trả HTTP 200 OK dạng PagedResult (clamp page >= 1, pageSize <= 50); activeOnly=true loại record hết hạn khỏi danh sách; unfiltered vẫn phản ánh trạng thái đã đóng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 89. CON-READ-0089 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Admin / chỉ contest active / contest đã có winner [CON-READ-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0089 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Admin / chỉ contest active / contest đã có winner [CON-READ-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/paged với Admin / chỉ contest active / contest đã có winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có entry IsWinner=true. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/paged với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã có winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: activeOnly=true. Fixture/precondition: ContestId=3001 có entry IsWinner=true. Route/action: GET /api/contests/paged. |
| 8 | **Kết quả mong đợi** | Với Admin trên GET /api/contests/paged (activeOnly=true, contest đã có winner): trả HTTP 200 OK dạng PagedResult (clamp page >= 1, pageSize <= 50); response phản ánh cuộc thi đã có người thắng và không còn mở nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 90. CON-READ-0090 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Admin / chỉ contest active / trang ngoài phạm vi [CON-READ-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0090 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/paged] — Admin / chỉ contest active / trang ngoài phạm vi [CON-READ-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/paged với Admin / chỉ contest active / trang ngoài phạm vi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed > 50 contest (gồm 3001), page=9999&pageSize=100. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/paged với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'trang ngoài phạm vi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: activeOnly=true. Fixture/precondition: seed > 50 contest (gồm 3001), page=9999&pageSize=100. Route/action: GET /api/contests/paged. |
| 8 | **Kết quả mong đợi** | Với Admin trên GET /api/contests/paged (activeOnly=true, trang ngoài phạm vi): trả HTTP 200 OK dạng PagedResult (clamp page >= 1, pageSize <= 50); paged clamp pageSize <= 50 và xử lý trang vượt biên an toàn không lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 91. CON-READ-0091 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Guest / không lọc / DB rỗng [CON-READ-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0091 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Guest / không lọc / DB rỗng [CON-READ-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/3001 với Guest / không lọc / DB rỗng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: không có contest/entry. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/3001 với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB rỗng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: activeOnly omitted. Fixture/precondition: không có contest/entry. Route/action: GET /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Với Guest khi DB rỗng: GET /api/contests/3001 trả HTTP 404 Not Found (tham số activeOnly omitted trên query không làm lỗi route); không văng 500. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 92. CON-READ-0092 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Guest / không lọc / một contest mở [CON-READ-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0092 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Guest / không lọc / một contest mở [CON-READ-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/3001 với Guest / không lọc / một contest mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 active, chưa có winner. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/3001 với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'một contest mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: activeOnly omitted. Fixture/precondition: ContestId=3001 active, chưa có winner. Route/action: GET /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Với Guest trên GET /api/contests/3001 (một contest mở): trả HTTP 200 OK kèm chi tiết Contest 3001; trả đúng contest 3001 với trạng thái active đang nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 93. CON-READ-0093 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Guest / không lọc / contest đóng [CON-READ-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0093 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Guest / không lọc / contest đóng [CON-READ-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/3001 với Guest / không lọc / contest đóng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate đã qua. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/3001 với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đóng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: activeOnly omitted. Fixture/precondition: ContestId=3001 có EndDate đã qua. Route/action: GET /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Với Guest trên GET /api/contests/3001 (contest đóng): trả HTTP 200 OK kèm chi tiết Contest 3001; activeOnly=true loại record hết hạn khỏi danh sách; unfiltered vẫn phản ánh trạng thái đã đóng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 94. CON-READ-0094 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Guest / không lọc / contest đã có winner [CON-READ-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0094 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Guest / không lọc / contest đã có winner [CON-READ-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/3001 với Guest / không lọc / contest đã có winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có entry IsWinner=true. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/3001 với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã có winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: activeOnly omitted. Fixture/precondition: ContestId=3001 có entry IsWinner=true. Route/action: GET /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Với Guest trên GET /api/contests/3001 (contest đã có winner): trả HTTP 200 OK kèm chi tiết Contest 3001; response phản ánh cuộc thi đã có người thắng và không còn mở nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 95. CON-READ-0095 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Guest / không lọc / trang ngoài phạm vi [CON-READ-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0095 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Guest / không lọc / trang ngoài phạm vi [CON-READ-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/3001 với Guest / không lọc / trang ngoài phạm vi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed > 50 contest (gồm 3001), page=9999&pageSize=100. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/3001 với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'trang ngoài phạm vi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: activeOnly omitted. Fixture/precondition: seed > 50 contest (gồm 3001), page=9999&pageSize=100. Route/action: GET /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Với Guest trên GET /api/contests/3001 (trang ngoài phạm vi): trả HTTP 200 OK kèm chi tiết Contest 3001; paged clamp pageSize <= 50 và xử lý trang vượt biên an toàn không lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 96. CON-READ-0096 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Guest / chỉ contest active / DB rỗng [CON-READ-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0096 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Guest / chỉ contest active / DB rỗng [CON-READ-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/3001 với Guest / chỉ contest active / DB rỗng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: không có contest/entry. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/3001 với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB rỗng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: activeOnly=true. Fixture/precondition: không có contest/entry. Route/action: GET /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Với Guest khi DB rỗng: GET /api/contests/3001 trả HTTP 404 Not Found (tham số activeOnly=true trên query không làm lỗi route); không văng 500. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 97. CON-READ-0097 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Guest / chỉ contest active / một contest mở [CON-READ-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0097 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Guest / chỉ contest active / một contest mở [CON-READ-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/3001 với Guest / chỉ contest active / một contest mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 active, chưa có winner. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/3001 với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'một contest mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: activeOnly=true. Fixture/precondition: ContestId=3001 active, chưa có winner. Route/action: GET /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Với Guest trên GET /api/contests/3001 (một contest mở): trả HTTP 200 OK kèm chi tiết Contest 3001; trả đúng contest 3001 với trạng thái active đang nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 98. CON-READ-0098 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Guest / chỉ contest active / contest đóng [CON-READ-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0098 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Guest / chỉ contest active / contest đóng [CON-READ-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/3001 với Guest / chỉ contest active / contest đóng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate đã qua. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/3001 với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đóng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: activeOnly=true. Fixture/precondition: ContestId=3001 có EndDate đã qua. Route/action: GET /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Với Guest trên GET /api/contests/3001 (contest đóng): trả HTTP 200 OK kèm chi tiết Contest 3001; activeOnly=true loại record hết hạn khỏi danh sách; unfiltered vẫn phản ánh trạng thái đã đóng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 99. CON-READ-0099 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Guest / chỉ contest active / contest đã có winner [CON-READ-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0099 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Guest / chỉ contest active / contest đã có winner [CON-READ-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/3001 với Guest / chỉ contest active / contest đã có winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có entry IsWinner=true. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/3001 với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã có winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: activeOnly=true. Fixture/precondition: ContestId=3001 có entry IsWinner=true. Route/action: GET /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Với Guest trên GET /api/contests/3001 (contest đã có winner): trả HTTP 200 OK kèm chi tiết Contest 3001; response phản ánh cuộc thi đã có người thắng và không còn mở nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 100. CON-READ-0100 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Guest / chỉ contest active / trang ngoài phạm vi [CON-READ-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0100 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Guest / chỉ contest active / trang ngoài phạm vi [CON-READ-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/3001 với Guest / chỉ contest active / trang ngoài phạm vi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed > 50 contest (gồm 3001), page=9999&pageSize=100. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/3001 với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'trang ngoài phạm vi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: activeOnly=true. Fixture/precondition: seed > 50 contest (gồm 3001), page=9999&pageSize=100. Route/action: GET /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Với Guest trên GET /api/contests/3001 (trang ngoài phạm vi): trả HTTP 200 OK kèm chi tiết Contest 3001; paged clamp pageSize <= 50 và xử lý trang vượt biên an toàn không lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 101. CON-READ-0101 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Member còn hạn / không lọc / DB rỗng [CON-READ-0101]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 101 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0101 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Member còn hạn / không lọc / DB rỗng [CON-READ-0101] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/3001 với Member còn hạn / không lọc / DB rỗng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: không có contest/entry. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/3001 với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB rỗng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: activeOnly omitted. Fixture/precondition: không có contest/entry. Route/action: GET /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Với Member còn hạn khi DB rỗng: GET /api/contests/3001 trả HTTP 404 Not Found (tham số activeOnly omitted trên query không làm lỗi route); không văng 500. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 102. CON-READ-0102 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Member còn hạn / không lọc / một contest mở [CON-READ-0102]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 102 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0102 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Member còn hạn / không lọc / một contest mở [CON-READ-0102] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/3001 với Member còn hạn / không lọc / một contest mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 active, chưa có winner. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/3001 với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'một contest mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: activeOnly omitted. Fixture/precondition: ContestId=3001 active, chưa có winner. Route/action: GET /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Với Member còn hạn trên GET /api/contests/3001 (một contest mở): trả HTTP 200 OK kèm chi tiết Contest 3001; trả đúng contest 3001 với trạng thái active đang nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 103. CON-READ-0103 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Member còn hạn / không lọc / contest đóng [CON-READ-0103]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 103 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0103 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Member còn hạn / không lọc / contest đóng [CON-READ-0103] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/3001 với Member còn hạn / không lọc / contest đóng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate đã qua. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/3001 với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đóng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: activeOnly omitted. Fixture/precondition: ContestId=3001 có EndDate đã qua. Route/action: GET /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Với Member còn hạn trên GET /api/contests/3001 (contest đóng): trả HTTP 200 OK kèm chi tiết Contest 3001; activeOnly=true loại record hết hạn khỏi danh sách; unfiltered vẫn phản ánh trạng thái đã đóng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 104. CON-READ-0104 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Member còn hạn / không lọc / contest đã có winner [CON-READ-0104]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 104 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0104 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Member còn hạn / không lọc / contest đã có winner [CON-READ-0104] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/3001 với Member còn hạn / không lọc / contest đã có winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có entry IsWinner=true. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/3001 với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã có winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: activeOnly omitted. Fixture/precondition: ContestId=3001 có entry IsWinner=true. Route/action: GET /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Với Member còn hạn trên GET /api/contests/3001 (contest đã có winner): trả HTTP 200 OK kèm chi tiết Contest 3001; response phản ánh cuộc thi đã có người thắng và không còn mở nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 105. CON-READ-0105 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Member còn hạn / không lọc / trang ngoài phạm vi [CON-READ-0105]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 105 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0105 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Member còn hạn / không lọc / trang ngoài phạm vi [CON-READ-0105] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/3001 với Member còn hạn / không lọc / trang ngoài phạm vi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed > 50 contest (gồm 3001), page=9999&pageSize=100. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/3001 với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'trang ngoài phạm vi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: activeOnly omitted. Fixture/precondition: seed > 50 contest (gồm 3001), page=9999&pageSize=100. Route/action: GET /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Với Member còn hạn trên GET /api/contests/3001 (trang ngoài phạm vi): trả HTTP 200 OK kèm chi tiết Contest 3001; paged clamp pageSize <= 50 và xử lý trang vượt biên an toàn không lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 106. CON-READ-0106 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Member còn hạn / chỉ contest active / DB rỗng [CON-READ-0106]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 106 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0106 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Member còn hạn / chỉ contest active / DB rỗng [CON-READ-0106] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/3001 với Member còn hạn / chỉ contest active / DB rỗng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: không có contest/entry. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/3001 với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB rỗng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: activeOnly=true. Fixture/precondition: không có contest/entry. Route/action: GET /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Với Member còn hạn khi DB rỗng: GET /api/contests/3001 trả HTTP 404 Not Found (tham số activeOnly=true trên query không làm lỗi route); không văng 500. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 107. CON-READ-0107 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Member còn hạn / chỉ contest active / một contest mở [CON-READ-0107]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 107 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0107 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Member còn hạn / chỉ contest active / một contest mở [CON-READ-0107] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/3001 với Member còn hạn / chỉ contest active / một contest mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 active, chưa có winner. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/3001 với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'một contest mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: activeOnly=true. Fixture/precondition: ContestId=3001 active, chưa có winner. Route/action: GET /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Với Member còn hạn trên GET /api/contests/3001 (một contest mở): trả HTTP 200 OK kèm chi tiết Contest 3001; trả đúng contest 3001 với trạng thái active đang nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 108. CON-READ-0108 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Member còn hạn / chỉ contest active / contest đóng [CON-READ-0108]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 108 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0108 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Member còn hạn / chỉ contest active / contest đóng [CON-READ-0108] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/3001 với Member còn hạn / chỉ contest active / contest đóng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate đã qua. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/3001 với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đóng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: activeOnly=true. Fixture/precondition: ContestId=3001 có EndDate đã qua. Route/action: GET /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Với Member còn hạn trên GET /api/contests/3001 (contest đóng): trả HTTP 200 OK kèm chi tiết Contest 3001; activeOnly=true loại record hết hạn khỏi danh sách; unfiltered vẫn phản ánh trạng thái đã đóng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 109. CON-READ-0109 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Member còn hạn / chỉ contest active / contest đã có winner [CON-READ-0109]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 109 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0109 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Member còn hạn / chỉ contest active / contest đã có winner [CON-READ-0109] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/3001 với Member còn hạn / chỉ contest active / contest đã có winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có entry IsWinner=true. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/3001 với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã có winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: activeOnly=true. Fixture/precondition: ContestId=3001 có entry IsWinner=true. Route/action: GET /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Với Member còn hạn trên GET /api/contests/3001 (contest đã có winner): trả HTTP 200 OK kèm chi tiết Contest 3001; response phản ánh cuộc thi đã có người thắng và không còn mở nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 110. CON-READ-0110 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Member còn hạn / chỉ contest active / trang ngoài phạm vi [CON-READ-0110]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 110 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0110 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Member còn hạn / chỉ contest active / trang ngoài phạm vi [CON-READ-0110] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/3001 với Member còn hạn / chỉ contest active / trang ngoài phạm vi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed > 50 contest (gồm 3001), page=9999&pageSize=100. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/3001 với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'trang ngoài phạm vi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: activeOnly=true. Fixture/precondition: seed > 50 contest (gồm 3001), page=9999&pageSize=100. Route/action: GET /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Với Member còn hạn trên GET /api/contests/3001 (trang ngoài phạm vi): trả HTTP 200 OK kèm chi tiết Contest 3001; paged clamp pageSize <= 50 và xử lý trang vượt biên an toàn không lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 111. CON-READ-0111 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Admin / không lọc / DB rỗng [CON-READ-0111]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 111 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0111 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Admin / không lọc / DB rỗng [CON-READ-0111] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/3001 với Admin / không lọc / DB rỗng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: không có contest/entry. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/3001 với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB rỗng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: activeOnly omitted. Fixture/precondition: không có contest/entry. Route/action: GET /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Với Admin khi DB rỗng: GET /api/contests/3001 trả HTTP 404 Not Found (tham số activeOnly omitted trên query không làm lỗi route); không văng 500. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 112. CON-READ-0112 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Admin / không lọc / một contest mở [CON-READ-0112]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 112 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0112 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Admin / không lọc / một contest mở [CON-READ-0112] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/3001 với Admin / không lọc / một contest mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 active, chưa có winner. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/3001 với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'một contest mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: activeOnly omitted. Fixture/precondition: ContestId=3001 active, chưa có winner. Route/action: GET /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Với Admin trên GET /api/contests/3001 (một contest mở): trả HTTP 200 OK kèm chi tiết Contest 3001; trả đúng contest 3001 với trạng thái active đang nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 113. CON-READ-0113 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Admin / không lọc / contest đóng [CON-READ-0113]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 113 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0113 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Admin / không lọc / contest đóng [CON-READ-0113] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/3001 với Admin / không lọc / contest đóng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate đã qua. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/3001 với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đóng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: activeOnly omitted. Fixture/precondition: ContestId=3001 có EndDate đã qua. Route/action: GET /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Với Admin trên GET /api/contests/3001 (contest đóng): trả HTTP 200 OK kèm chi tiết Contest 3001; activeOnly=true loại record hết hạn khỏi danh sách; unfiltered vẫn phản ánh trạng thái đã đóng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 114. CON-READ-0114 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Admin / không lọc / contest đã có winner [CON-READ-0114]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 114 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0114 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Admin / không lọc / contest đã có winner [CON-READ-0114] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/3001 với Admin / không lọc / contest đã có winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có entry IsWinner=true. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/3001 với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã có winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: activeOnly omitted. Fixture/precondition: ContestId=3001 có entry IsWinner=true. Route/action: GET /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Với Admin trên GET /api/contests/3001 (contest đã có winner): trả HTTP 200 OK kèm chi tiết Contest 3001; response phản ánh cuộc thi đã có người thắng và không còn mở nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 115. CON-READ-0115 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Admin / không lọc / trang ngoài phạm vi [CON-READ-0115]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 115 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0115 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Admin / không lọc / trang ngoài phạm vi [CON-READ-0115] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/3001 với Admin / không lọc / trang ngoài phạm vi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed > 50 contest (gồm 3001), page=9999&pageSize=100. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/3001 với vector 'không lọc': activeOnly omitted. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'trang ngoài phạm vi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: activeOnly omitted. Fixture/precondition: seed > 50 contest (gồm 3001), page=9999&pageSize=100. Route/action: GET /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Với Admin trên GET /api/contests/3001 (trang ngoài phạm vi): trả HTTP 200 OK kèm chi tiết Contest 3001; paged clamp pageSize <= 50 và xử lý trang vượt biên an toàn không lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 116. CON-READ-0116 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Admin / chỉ contest active / DB rỗng [CON-READ-0116]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 116 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0116 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Admin / chỉ contest active / DB rỗng [CON-READ-0116] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/3001 với Admin / chỉ contest active / DB rỗng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: không có contest/entry. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/3001 với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'DB rỗng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: activeOnly=true. Fixture/precondition: không có contest/entry. Route/action: GET /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Với Admin khi DB rỗng: GET /api/contests/3001 trả HTTP 404 Not Found (tham số activeOnly=true trên query không làm lỗi route); không văng 500. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 117. CON-READ-0117 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Admin / chỉ contest active / một contest mở [CON-READ-0117]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 117 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0117 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Admin / chỉ contest active / một contest mở [CON-READ-0117] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/3001 với Admin / chỉ contest active / một contest mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 active, chưa có winner. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/3001 với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'một contest mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: activeOnly=true. Fixture/precondition: ContestId=3001 active, chưa có winner. Route/action: GET /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Với Admin trên GET /api/contests/3001 (một contest mở): trả HTTP 200 OK kèm chi tiết Contest 3001; trả đúng contest 3001 với trạng thái active đang nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 118. CON-READ-0118 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Admin / chỉ contest active / contest đóng [CON-READ-0118]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 118 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0118 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Admin / chỉ contest active / contest đóng [CON-READ-0118] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/3001 với Admin / chỉ contest active / contest đóng. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate đã qua. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/3001 với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đóng'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: activeOnly=true. Fixture/precondition: ContestId=3001 có EndDate đã qua. Route/action: GET /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Với Admin trên GET /api/contests/3001 (contest đóng): trả HTTP 200 OK kèm chi tiết Contest 3001; activeOnly=true loại record hết hạn khỏi danh sách; unfiltered vẫn phản ánh trạng thái đã đóng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 119. CON-READ-0119 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Admin / chỉ contest active / contest đã có winner [CON-READ-0119]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 119 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0119 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Admin / chỉ contest active / contest đã có winner [CON-READ-0119] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/3001 với Admin / chỉ contest active / contest đã có winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có entry IsWinner=true. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/3001 với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã có winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: activeOnly=true. Fixture/precondition: ContestId=3001 có entry IsWinner=true. Route/action: GET /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Với Admin trên GET /api/contests/3001 (contest đã có winner): trả HTTP 200 OK kèm chi tiết Contest 3001; response phản ánh cuộc thi đã có người thắng và không còn mở nhận bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 120. CON-READ-0120 — Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Admin / chỉ contest active / trang ngoài phạm vi [CON-READ-0120]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 120 |
| 2 | **ID/Mã kiểm thử** | CON-READ-0120 |
| 3 | **Tên kiểm thử** | Đọc danh sách, summary, phân trang và chi tiết contest [GET /api/contests/3001] — Admin / chỉ contest active / trang ngoài phạm vi [CON-READ-0120] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Đọc danh sách, summary, phân trang và chi tiết contest tại GET /api/contests/3001 với Admin / chỉ contest active / trang ngoài phạm vi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: seed > 50 contest (gồm 3001), page=9999&pageSize=100. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi GET /api/contests/3001 với vector 'chỉ contest active': activeOnly=true. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'trang ngoài phạm vi'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: activeOnly=true. Fixture/precondition: seed > 50 contest (gồm 3001), page=9999&pageSize=100. Route/action: GET /api/contests/3001. |
| 8 | **Kết quả mong đợi** | Với Admin trên GET /api/contests/3001 (trang ngoài phạm vi): trả HTTP 200 OK kèm chi tiết Contest 3001; paged clamp pageSize <= 50 và xử lý trang vượt biên an toàn không lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.GetContestsAsync/GetSummaryAsync/GetPagedContestsAsync/GetContestAsync. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |
