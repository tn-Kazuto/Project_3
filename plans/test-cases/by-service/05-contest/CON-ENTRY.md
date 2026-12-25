# CON-ENTRY — Nộp bài thi

- **Service / Thư mục:** `05-contest` — Contest - Announcement
- **Mã nguồn đối chiếu:** `services/contest/`
- **Tổng số test case:** **180** (`Critical`: 0 · `Major`: 180 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `CON-ENTRY-0001` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Recipe đầy đủ / Recipe contest đang mở [CON-ENTRY-0001] | Major | Untested |
| 2 | `CON-ENTRY-0002` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Recipe đầy đủ / Tip contest đang mở [CON-ENTRY-0002] | Major | Untested |
| 3 | `CON-ENTRY-0003` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Recipe đầy đủ / contest chưa bắt đầu [CON-ENTRY-0003] | Major | Untested |
| 4 | `CON-ENTRY-0004` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Recipe đầy đủ / contest hết hạn [CON-ENTRY-0004] | Major | Untested |
| 5 | `CON-ENTRY-0005` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Recipe đầy đủ / contest đã công bố winner [CON-ENTRY-0005] | Major | Untested |
| 6 | `CON-ENTRY-0006` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Tip đầy đủ / Recipe contest đang mở [CON-ENTRY-0006] | Major | Untested |
| 7 | `CON-ENTRY-0007` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Tip đầy đủ / Tip contest đang mở [CON-ENTRY-0007] | Major | Untested |
| 8 | `CON-ENTRY-0008` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Tip đầy đủ / contest chưa bắt đầu [CON-ENTRY-0008] | Major | Untested |
| 9 | `CON-ENTRY-0009` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Tip đầy đủ / contest hết hạn [CON-ENTRY-0009] | Major | Untested |
| 10 | `CON-ENTRY-0010` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Tip đầy đủ / contest đã công bố winner [CON-ENTRY-0010] | Major | Untested |
| 11 | `CON-ENTRY-0011` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Email liên hệ sai định dạng & thiếu nội dung bài / Recipe contest đang mở [CON-ENTRY-0011] | Major | Untested |
| 12 | `CON-ENTRY-0012` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Email liên hệ sai định dạng & thiếu nội dung bài / Tip contest đang mở [CON-ENTRY-0012] | Major | Untested |
| 13 | `CON-ENTRY-0013` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Email liên hệ sai định dạng & thiếu nội dung bài / contest chưa bắt đầu [CON-ENTRY-0013] | Major | Untested |
| 14 | `CON-ENTRY-0014` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Email liên hệ sai định dạng & thiếu nội dung bài / contest hết hạn [CON-ENTRY-0014] | Major | Untested |
| 15 | `CON-ENTRY-0015` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Email liên hệ sai định dạng & thiếu nội dung bài / contest đã công bố winner [CON-ENTRY-0015] | Major | Untested |
| 16 | `CON-ENTRY-0016` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Recipe thiếu cookingProcedure / Recipe contest đang mở [CON-ENTRY-0016] | Major | Untested |
| 17 | `CON-ENTRY-0017` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Recipe thiếu cookingProcedure / Tip contest đang mở [CON-ENTRY-0017] | Major | Untested |
| 18 | `CON-ENTRY-0018` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Recipe thiếu cookingProcedure / contest chưa bắt đầu [CON-ENTRY-0018] | Major | Untested |
| 19 | `CON-ENTRY-0019` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Recipe thiếu cookingProcedure / contest hết hạn [CON-ENTRY-0019] | Major | Untested |
| 20 | `CON-ENTRY-0020` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Recipe thiếu cookingProcedure / contest đã công bố winner [CON-ENTRY-0020] | Major | Untested |
| 21 | `CON-ENTRY-0021` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Tiêu đề vượt 200 ký tự / Recipe contest đang mở [CON-ENTRY-0021] | Major | Untested |
| 22 | `CON-ENTRY-0022` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Tiêu đề vượt 200 ký tự / Tip contest đang mở [CON-ENTRY-0022] | Major | Untested |
| 23 | `CON-ENTRY-0023` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Tiêu đề vượt 200 ký tự / contest chưa bắt đầu [CON-ENTRY-0023] | Major | Untested |
| 24 | `CON-ENTRY-0024` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Tiêu đề vượt 200 ký tự / contest hết hạn [CON-ENTRY-0024] | Major | Untested |
| 25 | `CON-ENTRY-0025` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Tiêu đề vượt 200 ký tự / contest đã công bố winner [CON-ENTRY-0025] | Major | Untested |
| 26 | `CON-ENTRY-0026` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Gửi kèm guestName/guestEmail khác danh tính trong body / Recipe contest đang mở [CON-ENTRY-0026] | Major | Untested |
| 27 | `CON-ENTRY-0027` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Gửi kèm guestName/guestEmail khác danh tính trong body / Tip contest đang mở [CON-ENTRY-0027] | Major | Untested |
| 28 | `CON-ENTRY-0028` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Gửi kèm guestName/guestEmail khác danh tính trong body / contest chưa bắt đầu [CON-ENTRY-0028] | Major | Untested |
| 29 | `CON-ENTRY-0029` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Gửi kèm guestName/guestEmail khác danh tính trong body / contest hết hạn [CON-ENTRY-0029] | Major | Untested |
| 30 | `CON-ENTRY-0030` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Gửi kèm guestName/guestEmail khác danh tính trong body / contest đã công bố winner [CON-ENTRY-0030] | Major | Untested |
| 31 | `CON-ENTRY-0031` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Payload chứa chuỗi HTML/script sentinel / Recipe contest đang mở [CON-ENTRY-0031] | Major | Untested |
| 32 | `CON-ENTRY-0032` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Payload chứa chuỗi HTML/script sentinel / Tip contest đang mở [CON-ENTRY-0032] | Major | Untested |
| 33 | `CON-ENTRY-0033` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Payload chứa chuỗi HTML/script sentinel / contest chưa bắt đầu [CON-ENTRY-0033] | Major | Untested |
| 34 | `CON-ENTRY-0034` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Payload chứa chuỗi HTML/script sentinel / contest hết hạn [CON-ENTRY-0034] | Major | Untested |
| 35 | `CON-ENTRY-0035` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Payload chứa chuỗi HTML/script sentinel / contest đã công bố winner [CON-ENTRY-0035] | Major | Untested |
| 36 | `CON-ENTRY-0036` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / Recipe contest đang mở [CON-ENTRY-0036] | Major | Untested |
| 37 | `CON-ENTRY-0037` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / Tip contest đang mở [CON-ENTRY-0037] | Major | Untested |
| 38 | `CON-ENTRY-0038` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / contest chưa bắt đầu [CON-ENTRY-0038] | Major | Untested |
| 39 | `CON-ENTRY-0039` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / contest hết hạn [CON-ENTRY-0039] | Major | Untested |
| 40 | `CON-ENTRY-0040` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / contest đã công bố winner [CON-ENTRY-0040] | Major | Untested |
| 41 | `CON-ENTRY-0041` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Email liên hệ chữ hoa & khoảng trắng biên / Recipe contest đang mở [CON-ENTRY-0041] | Major | Untested |
| 42 | `CON-ENTRY-0042` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Email liên hệ chữ hoa & khoảng trắng biên / Tip contest đang mở [CON-ENTRY-0042] | Major | Untested |
| 43 | `CON-ENTRY-0043` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Email liên hệ chữ hoa & khoảng trắng biên / contest chưa bắt đầu [CON-ENTRY-0043] | Major | Untested |
| 44 | `CON-ENTRY-0044` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Email liên hệ chữ hoa & khoảng trắng biên / contest hết hạn [CON-ENTRY-0044] | Major | Untested |
| 45 | `CON-ENTRY-0045` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Email liên hệ chữ hoa & khoảng trắng biên / contest đã công bố winner [CON-ENTRY-0045] | Major | Untested |
| 46 | `CON-ENTRY-0046` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / Recipe contest đang mở [CON-ENTRY-0046] | Major | Untested |
| 47 | `CON-ENTRY-0047` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / Tip contest đang mở [CON-ENTRY-0047] | Major | Untested |
| 48 | `CON-ENTRY-0048` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / contest chưa bắt đầu [CON-ENTRY-0048] | Major | Untested |
| 49 | `CON-ENTRY-0049` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / contest hết hạn [CON-ENTRY-0049] | Major | Untested |
| 50 | `CON-ENTRY-0050` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / contest đã công bố winner [CON-ENTRY-0050] | Major | Untested |
| 51 | `CON-ENTRY-0051` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Bỏ trống tiêu đề (title rỗng) / Recipe contest đang mở [CON-ENTRY-0051] | Major | Untested |
| 52 | `CON-ENTRY-0052` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Bỏ trống tiêu đề (title rỗng) / Tip contest đang mở [CON-ENTRY-0052] | Major | Untested |
| 53 | `CON-ENTRY-0053` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Bỏ trống tiêu đề (title rỗng) / contest chưa bắt đầu [CON-ENTRY-0053] | Major | Untested |
| 54 | `CON-ENTRY-0054` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Bỏ trống tiêu đề (title rỗng) / contest hết hạn [CON-ENTRY-0054] | Major | Untested |
| 55 | `CON-ENTRY-0055` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Bỏ trống tiêu đề (title rỗng) / contest đã công bố winner [CON-ENTRY-0055] | Major | Untested |
| 56 | `CON-ENTRY-0056` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Không truyền guestName và guestEmail (null) kèm Recipe fields / Recipe contest đang mở [CON-ENTRY-0056] | Major | Untested |
| 57 | `CON-ENTRY-0057` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Không truyền guestName và guestEmail (null) kèm Recipe fields / Tip contest đang mở [CON-ENTRY-0057] | Major | Untested |
| 58 | `CON-ENTRY-0058` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Không truyền guestName và guestEmail (null) kèm Recipe fields / contest chưa bắt đầu [CON-ENTRY-0058] | Major | Untested |
| 59 | `CON-ENTRY-0059` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Không truyền guestName và guestEmail (null) kèm Recipe fields / contest hết hạn [CON-ENTRY-0059] | Major | Untested |
| 60 | `CON-ENTRY-0060` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Không truyền guestName và guestEmail (null) kèm Recipe fields / contest đã công bố winner [CON-ENTRY-0060] | Major | Untested |
| 61 | `CON-ENTRY-0061` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Recipe đầy đủ / Recipe contest đang mở [CON-ENTRY-0061] | Major | Untested |
| 62 | `CON-ENTRY-0062` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Recipe đầy đủ / Tip contest đang mở [CON-ENTRY-0062] | Major | Untested |
| 63 | `CON-ENTRY-0063` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Recipe đầy đủ / contest chưa bắt đầu [CON-ENTRY-0063] | Major | Untested |
| 64 | `CON-ENTRY-0064` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Recipe đầy đủ / contest hết hạn [CON-ENTRY-0064] | Major | Untested |
| 65 | `CON-ENTRY-0065` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Recipe đầy đủ / contest đã công bố winner [CON-ENTRY-0065] | Major | Untested |
| 66 | `CON-ENTRY-0066` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Tip đầy đủ / Recipe contest đang mở [CON-ENTRY-0066] | Major | Untested |
| 67 | `CON-ENTRY-0067` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Tip đầy đủ / Tip contest đang mở [CON-ENTRY-0067] | Major | Untested |
| 68 | `CON-ENTRY-0068` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Tip đầy đủ / contest chưa bắt đầu [CON-ENTRY-0068] | Major | Untested |
| 69 | `CON-ENTRY-0069` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Tip đầy đủ / contest hết hạn [CON-ENTRY-0069] | Major | Untested |
| 70 | `CON-ENTRY-0070` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Tip đầy đủ / contest đã công bố winner [CON-ENTRY-0070] | Major | Untested |
| 71 | `CON-ENTRY-0071` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Email liên hệ sai định dạng & thiếu nội dung bài / Recipe contest đang mở [CON-ENTRY-0071] | Major | Untested |
| 72 | `CON-ENTRY-0072` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Email liên hệ sai định dạng & thiếu nội dung bài / Tip contest đang mở [CON-ENTRY-0072] | Major | Untested |
| 73 | `CON-ENTRY-0073` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Email liên hệ sai định dạng & thiếu nội dung bài / contest chưa bắt đầu [CON-ENTRY-0073] | Major | Untested |
| 74 | `CON-ENTRY-0074` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Email liên hệ sai định dạng & thiếu nội dung bài / contest hết hạn [CON-ENTRY-0074] | Major | Untested |
| 75 | `CON-ENTRY-0075` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Email liên hệ sai định dạng & thiếu nội dung bài / contest đã công bố winner [CON-ENTRY-0075] | Major | Untested |
| 76 | `CON-ENTRY-0076` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Recipe thiếu cookingProcedure / Recipe contest đang mở [CON-ENTRY-0076] | Major | Untested |
| 77 | `CON-ENTRY-0077` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Recipe thiếu cookingProcedure / Tip contest đang mở [CON-ENTRY-0077] | Major | Untested |
| 78 | `CON-ENTRY-0078` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Recipe thiếu cookingProcedure / contest chưa bắt đầu [CON-ENTRY-0078] | Major | Untested |
| 79 | `CON-ENTRY-0079` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Recipe thiếu cookingProcedure / contest hết hạn [CON-ENTRY-0079] | Major | Untested |
| 80 | `CON-ENTRY-0080` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Recipe thiếu cookingProcedure / contest đã công bố winner [CON-ENTRY-0080] | Major | Untested |
| 81 | `CON-ENTRY-0081` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Tiêu đề vượt 200 ký tự / Recipe contest đang mở [CON-ENTRY-0081] | Major | Untested |
| 82 | `CON-ENTRY-0082` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Tiêu đề vượt 200 ký tự / Tip contest đang mở [CON-ENTRY-0082] | Major | Untested |
| 83 | `CON-ENTRY-0083` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Tiêu đề vượt 200 ký tự / contest chưa bắt đầu [CON-ENTRY-0083] | Major | Untested |
| 84 | `CON-ENTRY-0084` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Tiêu đề vượt 200 ký tự / contest hết hạn [CON-ENTRY-0084] | Major | Untested |
| 85 | `CON-ENTRY-0085` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Tiêu đề vượt 200 ký tự / contest đã công bố winner [CON-ENTRY-0085] | Major | Untested |
| 86 | `CON-ENTRY-0086` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Gửi kèm guestName/guestEmail khác danh tính trong body / Recipe contest đang mở [CON-ENTRY-0086] | Major | Untested |
| 87 | `CON-ENTRY-0087` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Gửi kèm guestName/guestEmail khác danh tính trong body / Tip contest đang mở [CON-ENTRY-0087] | Major | Untested |
| 88 | `CON-ENTRY-0088` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Gửi kèm guestName/guestEmail khác danh tính trong body / contest chưa bắt đầu [CON-ENTRY-0088] | Major | Untested |
| 89 | `CON-ENTRY-0089` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Gửi kèm guestName/guestEmail khác danh tính trong body / contest hết hạn [CON-ENTRY-0089] | Major | Untested |
| 90 | `CON-ENTRY-0090` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Gửi kèm guestName/guestEmail khác danh tính trong body / contest đã công bố winner [CON-ENTRY-0090] | Major | Untested |
| 91 | `CON-ENTRY-0091` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Payload chứa chuỗi HTML/script sentinel / Recipe contest đang mở [CON-ENTRY-0091] | Major | Untested |
| 92 | `CON-ENTRY-0092` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Payload chứa chuỗi HTML/script sentinel / Tip contest đang mở [CON-ENTRY-0092] | Major | Untested |
| 93 | `CON-ENTRY-0093` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Payload chứa chuỗi HTML/script sentinel / contest chưa bắt đầu [CON-ENTRY-0093] | Major | Untested |
| 94 | `CON-ENTRY-0094` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Payload chứa chuỗi HTML/script sentinel / contest hết hạn [CON-ENTRY-0094] | Major | Untested |
| 95 | `CON-ENTRY-0095` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Payload chứa chuỗi HTML/script sentinel / contest đã công bố winner [CON-ENTRY-0095] | Major | Untested |
| 96 | `CON-ENTRY-0096` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / Recipe contest đang mở [CON-ENTRY-0096] | Major | Untested |
| 97 | `CON-ENTRY-0097` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / Tip contest đang mở [CON-ENTRY-0097] | Major | Untested |
| 98 | `CON-ENTRY-0098` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / contest chưa bắt đầu [CON-ENTRY-0098] | Major | Untested |
| 99 | `CON-ENTRY-0099` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / contest hết hạn [CON-ENTRY-0099] | Major | Untested |
| 100 | `CON-ENTRY-0100` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / contest đã công bố winner [CON-ENTRY-0100] | Major | Untested |
| 101 | `CON-ENTRY-0101` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Email liên hệ chữ hoa & khoảng trắng biên / Recipe contest đang mở [CON-ENTRY-0101] | Major | Untested |
| 102 | `CON-ENTRY-0102` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Email liên hệ chữ hoa & khoảng trắng biên / Tip contest đang mở [CON-ENTRY-0102] | Major | Untested |
| 103 | `CON-ENTRY-0103` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Email liên hệ chữ hoa & khoảng trắng biên / contest chưa bắt đầu [CON-ENTRY-0103] | Major | Untested |
| 104 | `CON-ENTRY-0104` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Email liên hệ chữ hoa & khoảng trắng biên / contest hết hạn [CON-ENTRY-0104] | Major | Untested |
| 105 | `CON-ENTRY-0105` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Email liên hệ chữ hoa & khoảng trắng biên / contest đã công bố winner [CON-ENTRY-0105] | Major | Untested |
| 106 | `CON-ENTRY-0106` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / Recipe contest đang mở [CON-ENTRY-0106] | Major | Untested |
| 107 | `CON-ENTRY-0107` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / Tip contest đang mở [CON-ENTRY-0107] | Major | Untested |
| 108 | `CON-ENTRY-0108` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / contest chưa bắt đầu [CON-ENTRY-0108] | Major | Untested |
| 109 | `CON-ENTRY-0109` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / contest hết hạn [CON-ENTRY-0109] | Major | Untested |
| 110 | `CON-ENTRY-0110` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / contest đã công bố winner [CON-ENTRY-0110] | Major | Untested |
| 111 | `CON-ENTRY-0111` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Bỏ trống tiêu đề (title rỗng) / Recipe contest đang mở [CON-ENTRY-0111] | Major | Untested |
| 112 | `CON-ENTRY-0112` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Bỏ trống tiêu đề (title rỗng) / Tip contest đang mở [CON-ENTRY-0112] | Major | Untested |
| 113 | `CON-ENTRY-0113` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Bỏ trống tiêu đề (title rỗng) / contest chưa bắt đầu [CON-ENTRY-0113] | Major | Untested |
| 114 | `CON-ENTRY-0114` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Bỏ trống tiêu đề (title rỗng) / contest hết hạn [CON-ENTRY-0114] | Major | Untested |
| 115 | `CON-ENTRY-0115` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Bỏ trống tiêu đề (title rỗng) / contest đã công bố winner [CON-ENTRY-0115] | Major | Untested |
| 116 | `CON-ENTRY-0116` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Không truyền guestName và guestEmail (null) kèm Recipe fields / Recipe contest đang mở [CON-ENTRY-0116] | Major | Untested |
| 117 | `CON-ENTRY-0117` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Không truyền guestName và guestEmail (null) kèm Recipe fields / Tip contest đang mở [CON-ENTRY-0117] | Major | Untested |
| 118 | `CON-ENTRY-0118` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Không truyền guestName và guestEmail (null) kèm Recipe fields / contest chưa bắt đầu [CON-ENTRY-0118] | Major | Untested |
| 119 | `CON-ENTRY-0119` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Không truyền guestName và guestEmail (null) kèm Recipe fields / contest hết hạn [CON-ENTRY-0119] | Major | Untested |
| 120 | `CON-ENTRY-0120` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Không truyền guestName và guestEmail (null) kèm Recipe fields / contest đã công bố winner [CON-ENTRY-0120] | Major | Untested |
| 121 | `CON-ENTRY-0121` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Recipe đầy đủ / Recipe contest đang mở [CON-ENTRY-0121] | Major | Untested |
| 122 | `CON-ENTRY-0122` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Recipe đầy đủ / Tip contest đang mở [CON-ENTRY-0122] | Major | Untested |
| 123 | `CON-ENTRY-0123` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Recipe đầy đủ / contest chưa bắt đầu [CON-ENTRY-0123] | Major | Untested |
| 124 | `CON-ENTRY-0124` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Recipe đầy đủ / contest hết hạn [CON-ENTRY-0124] | Major | Untested |
| 125 | `CON-ENTRY-0125` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Recipe đầy đủ / contest đã công bố winner [CON-ENTRY-0125] | Major | Untested |
| 126 | `CON-ENTRY-0126` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Tip đầy đủ / Recipe contest đang mở [CON-ENTRY-0126] | Major | Untested |
| 127 | `CON-ENTRY-0127` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Tip đầy đủ / Tip contest đang mở [CON-ENTRY-0127] | Major | Untested |
| 128 | `CON-ENTRY-0128` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Tip đầy đủ / contest chưa bắt đầu [CON-ENTRY-0128] | Major | Untested |
| 129 | `CON-ENTRY-0129` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Tip đầy đủ / contest hết hạn [CON-ENTRY-0129] | Major | Untested |
| 130 | `CON-ENTRY-0130` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Tip đầy đủ / contest đã công bố winner [CON-ENTRY-0130] | Major | Untested |
| 131 | `CON-ENTRY-0131` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Email liên hệ sai định dạng & thiếu nội dung bài / Recipe contest đang mở [CON-ENTRY-0131] | Major | Untested |
| 132 | `CON-ENTRY-0132` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Email liên hệ sai định dạng & thiếu nội dung bài / Tip contest đang mở [CON-ENTRY-0132] | Major | Untested |
| 133 | `CON-ENTRY-0133` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Email liên hệ sai định dạng & thiếu nội dung bài / contest chưa bắt đầu [CON-ENTRY-0133] | Major | Untested |
| 134 | `CON-ENTRY-0134` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Email liên hệ sai định dạng & thiếu nội dung bài / contest hết hạn [CON-ENTRY-0134] | Major | Untested |
| 135 | `CON-ENTRY-0135` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Email liên hệ sai định dạng & thiếu nội dung bài / contest đã công bố winner [CON-ENTRY-0135] | Major | Untested |
| 136 | `CON-ENTRY-0136` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Recipe thiếu cookingProcedure / Recipe contest đang mở [CON-ENTRY-0136] | Major | Untested |
| 137 | `CON-ENTRY-0137` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Recipe thiếu cookingProcedure / Tip contest đang mở [CON-ENTRY-0137] | Major | Untested |
| 138 | `CON-ENTRY-0138` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Recipe thiếu cookingProcedure / contest chưa bắt đầu [CON-ENTRY-0138] | Major | Untested |
| 139 | `CON-ENTRY-0139` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Recipe thiếu cookingProcedure / contest hết hạn [CON-ENTRY-0139] | Major | Untested |
| 140 | `CON-ENTRY-0140` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Recipe thiếu cookingProcedure / contest đã công bố winner [CON-ENTRY-0140] | Major | Untested |
| 141 | `CON-ENTRY-0141` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Tiêu đề vượt 200 ký tự / Recipe contest đang mở [CON-ENTRY-0141] | Major | Untested |
| 142 | `CON-ENTRY-0142` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Tiêu đề vượt 200 ký tự / Tip contest đang mở [CON-ENTRY-0142] | Major | Untested |
| 143 | `CON-ENTRY-0143` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Tiêu đề vượt 200 ký tự / contest chưa bắt đầu [CON-ENTRY-0143] | Major | Untested |
| 144 | `CON-ENTRY-0144` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Tiêu đề vượt 200 ký tự / contest hết hạn [CON-ENTRY-0144] | Major | Untested |
| 145 | `CON-ENTRY-0145` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Tiêu đề vượt 200 ký tự / contest đã công bố winner [CON-ENTRY-0145] | Major | Untested |
| 146 | `CON-ENTRY-0146` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Gửi kèm guestName/guestEmail khác danh tính trong body / Recipe contest đang mở [CON-ENTRY-0146] | Major | Untested |
| 147 | `CON-ENTRY-0147` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Gửi kèm guestName/guestEmail khác danh tính trong body / Tip contest đang mở [CON-ENTRY-0147] | Major | Untested |
| 148 | `CON-ENTRY-0148` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Gửi kèm guestName/guestEmail khác danh tính trong body / contest chưa bắt đầu [CON-ENTRY-0148] | Major | Untested |
| 149 | `CON-ENTRY-0149` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Gửi kèm guestName/guestEmail khác danh tính trong body / contest hết hạn [CON-ENTRY-0149] | Major | Untested |
| 150 | `CON-ENTRY-0150` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Gửi kèm guestName/guestEmail khác danh tính trong body / contest đã công bố winner [CON-ENTRY-0150] | Major | Untested |
| 151 | `CON-ENTRY-0151` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Payload chứa chuỗi HTML/script sentinel / Recipe contest đang mở [CON-ENTRY-0151] | Major | Untested |
| 152 | `CON-ENTRY-0152` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Payload chứa chuỗi HTML/script sentinel / Tip contest đang mở [CON-ENTRY-0152] | Major | Untested |
| 153 | `CON-ENTRY-0153` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Payload chứa chuỗi HTML/script sentinel / contest chưa bắt đầu [CON-ENTRY-0153] | Major | Untested |
| 154 | `CON-ENTRY-0154` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Payload chứa chuỗi HTML/script sentinel / contest hết hạn [CON-ENTRY-0154] | Major | Untested |
| 155 | `CON-ENTRY-0155` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Payload chứa chuỗi HTML/script sentinel / contest đã công bố winner [CON-ENTRY-0155] | Major | Untested |
| 156 | `CON-ENTRY-0156` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / Recipe contest đang mở [CON-ENTRY-0156] | Major | Untested |
| 157 | `CON-ENTRY-0157` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / Tip contest đang mở [CON-ENTRY-0157] | Major | Untested |
| 158 | `CON-ENTRY-0158` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / contest chưa bắt đầu [CON-ENTRY-0158] | Major | Untested |
| 159 | `CON-ENTRY-0159` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / contest hết hạn [CON-ENTRY-0159] | Major | Untested |
| 160 | `CON-ENTRY-0160` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / contest đã công bố winner [CON-ENTRY-0160] | Major | Untested |
| 161 | `CON-ENTRY-0161` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Email liên hệ chữ hoa & khoảng trắng biên / Recipe contest đang mở [CON-ENTRY-0161] | Major | Untested |
| 162 | `CON-ENTRY-0162` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Email liên hệ chữ hoa & khoảng trắng biên / Tip contest đang mở [CON-ENTRY-0162] | Major | Untested |
| 163 | `CON-ENTRY-0163` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Email liên hệ chữ hoa & khoảng trắng biên / contest chưa bắt đầu [CON-ENTRY-0163] | Major | Untested |
| 164 | `CON-ENTRY-0164` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Email liên hệ chữ hoa & khoảng trắng biên / contest hết hạn [CON-ENTRY-0164] | Major | Untested |
| 165 | `CON-ENTRY-0165` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Email liên hệ chữ hoa & khoảng trắng biên / contest đã công bố winner [CON-ENTRY-0165] | Major | Untested |
| 166 | `CON-ENTRY-0166` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / Recipe contest đang mở [CON-ENTRY-0166] | Major | Untested |
| 167 | `CON-ENTRY-0167` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / Tip contest đang mở [CON-ENTRY-0167] | Major | Untested |
| 168 | `CON-ENTRY-0168` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / contest chưa bắt đầu [CON-ENTRY-0168] | Major | Untested |
| 169 | `CON-ENTRY-0169` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / contest hết hạn [CON-ENTRY-0169] | Major | Untested |
| 170 | `CON-ENTRY-0170` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / contest đã công bố winner [CON-ENTRY-0170] | Major | Untested |
| 171 | `CON-ENTRY-0171` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Bỏ trống tiêu đề (title rỗng) / Recipe contest đang mở [CON-ENTRY-0171] | Major | Untested |
| 172 | `CON-ENTRY-0172` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Bỏ trống tiêu đề (title rỗng) / Tip contest đang mở [CON-ENTRY-0172] | Major | Untested |
| 173 | `CON-ENTRY-0173` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Bỏ trống tiêu đề (title rỗng) / contest chưa bắt đầu [CON-ENTRY-0173] | Major | Untested |
| 174 | `CON-ENTRY-0174` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Bỏ trống tiêu đề (title rỗng) / contest hết hạn [CON-ENTRY-0174] | Major | Untested |
| 175 | `CON-ENTRY-0175` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Bỏ trống tiêu đề (title rỗng) / contest đã công bố winner [CON-ENTRY-0175] | Major | Untested |
| 176 | `CON-ENTRY-0176` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Không truyền guestName và guestEmail (null) kèm Recipe fields / Recipe contest đang mở [CON-ENTRY-0176] | Major | Untested |
| 177 | `CON-ENTRY-0177` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Không truyền guestName và guestEmail (null) kèm Recipe fields / Tip contest đang mở [CON-ENTRY-0177] | Major | Untested |
| 178 | `CON-ENTRY-0178` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Không truyền guestName và guestEmail (null) kèm Recipe fields / contest chưa bắt đầu [CON-ENTRY-0178] | Major | Untested |
| 179 | `CON-ENTRY-0179` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Không truyền guestName và guestEmail (null) kèm Recipe fields / contest hết hạn [CON-ENTRY-0179] | Major | Untested |
| 180 | `CON-ENTRY-0180` | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Không truyền guestName và guestEmail (null) kèm Recipe fields / contest đã công bố winner [CON-ENTRY-0180] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. CON-ENTRY-0001 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Recipe đầy đủ / Recipe contest đang mở [CON-ENTRY-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0001 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Recipe đầy đủ / Recipe contest đang mở [CON-ENTRY-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Recipe đầy đủ / Recipe contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Recipe đầy đủ': {"title":"QA recipe entry","ingredients":"tomato 2 pcs","cookingProcedure":"Bake 20 minutes","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Recipe contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"QA recipe entry","ingredients":"tomato 2 pcs","cookingProcedure":"Bake 20 minutes","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest nộp 'Recipe đầy đủ' vào 'Recipe contest đang mở': trả HTTP 201 Created, lưu định danh theo guestName/guestEmail (đã trim/chuẩn hóa) và ẩn email trên API công khai, dữ liệu HTML/script (nếu có) giữ dạng text thuần an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 2. CON-ENTRY-0002 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Recipe đầy đủ / Tip contest đang mở [CON-ENTRY-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0002 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Recipe đầy đủ / Tip contest đang mở [CON-ENTRY-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Recipe đầy đủ / Tip contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Recipe đầy đủ': {"title":"QA recipe entry","ingredients":"tomato 2 pcs","cookingProcedure":"Bake 20 minutes","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Tip contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"QA recipe entry","ingredients":"tomato 2 pcs","cookingProcedure":"Bake 20 minutes","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi bài chỉ có ingredients/cookingProcedure vào Tip contest đang mở: trả HTTP 400 Bad Request do thiếu tipContent; không tạo entry. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 3. CON-ENTRY-0003 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Recipe đầy đủ / contest chưa bắt đầu [CON-ENTRY-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0003 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Recipe đầy đủ / contest chưa bắt đầu [CON-ENTRY-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Recipe đầy đủ / contest chưa bắt đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có StartDate > fixed UTC now. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Recipe đầy đủ': {"title":"QA recipe entry","ingredients":"tomato 2 pcs","cookingProcedure":"Bake 20 minutes","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa bắt đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"QA recipe entry","ingredients":"tomato 2 pcs","cookingProcedure":"Bake 20 minutes","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 có StartDate > fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi POST /api/contests/3001/entries ('Recipe đầy đủ') khi 'contest chưa bắt đầu': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 4. CON-ENTRY-0004 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Recipe đầy đủ / contest hết hạn [CON-ENTRY-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0004 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Recipe đầy đủ / contest hết hạn [CON-ENTRY-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Recipe đầy đủ / contest hết hạn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate < fixed UTC now. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Recipe đầy đủ': {"title":"QA recipe entry","ingredients":"tomato 2 pcs","cookingProcedure":"Bake 20 minutes","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest hết hạn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"QA recipe entry","ingredients":"tomato 2 pcs","cookingProcedure":"Bake 20 minutes","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 có EndDate < fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi POST /api/contests/3001/entries ('Recipe đầy đủ') khi 'contest hết hạn': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 5. CON-ENTRY-0005 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Recipe đầy đủ / contest đã công bố winner [CON-ENTRY-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0005 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Recipe đầy đủ / contest đã công bố winner [CON-ENTRY-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Recipe đầy đủ / contest đã công bố winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đã có entry IsWinner=true. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Recipe đầy đủ': {"title":"QA recipe entry","ingredients":"tomato 2 pcs","cookingProcedure":"Bake 20 minutes","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã công bố winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"QA recipe entry","ingredients":"tomato 2 pcs","cookingProcedure":"Bake 20 minutes","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 đã có entry IsWinner=true. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi POST /api/contests/3001/entries ('Recipe đầy đủ') khi 'contest đã công bố winner': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 6. CON-ENTRY-0006 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Tip đầy đủ / Recipe contest đang mở [CON-ENTRY-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0006 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Tip đầy đủ / Recipe contest đang mở [CON-ENTRY-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Tip đầy đủ / Recipe contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Tip đầy đủ': {"title":"QA tip entry","tipContent":"Cool the pan before cleaning","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Recipe contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"QA tip entry","tipContent":"Cool the pan before cleaning","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi bài chỉ có tipContent ('Tip đầy đủ') vào Recipe contest đang mở: trả HTTP 400 Bad Request do thiếu ingredients/cookingProcedure; không tạo entry. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 7. CON-ENTRY-0007 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Tip đầy đủ / Tip contest đang mở [CON-ENTRY-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0007 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Tip đầy đủ / Tip contest đang mở [CON-ENTRY-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Tip đầy đủ / Tip contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Tip đầy đủ': {"title":"QA tip entry","tipContent":"Cool the pan before cleaning","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Tip contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"QA tip entry","tipContent":"Cool the pan before cleaning","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest nộp 'Tip đầy đủ' vào 'Tip contest đang mở': trả HTTP 201 Created, lưu định danh theo guestName/guestEmail (đã trim/chuẩn hóa) và ẩn email trên API công khai, dữ liệu HTML/script (nếu có) giữ dạng text thuần an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 8. CON-ENTRY-0008 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Tip đầy đủ / contest chưa bắt đầu [CON-ENTRY-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0008 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Tip đầy đủ / contest chưa bắt đầu [CON-ENTRY-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Tip đầy đủ / contest chưa bắt đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có StartDate > fixed UTC now. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Tip đầy đủ': {"title":"QA tip entry","tipContent":"Cool the pan before cleaning","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa bắt đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"QA tip entry","tipContent":"Cool the pan before cleaning","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 có StartDate > fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi POST /api/contests/3001/entries ('Tip đầy đủ') khi 'contest chưa bắt đầu': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 9. CON-ENTRY-0009 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Tip đầy đủ / contest hết hạn [CON-ENTRY-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0009 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Tip đầy đủ / contest hết hạn [CON-ENTRY-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Tip đầy đủ / contest hết hạn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate < fixed UTC now. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Tip đầy đủ': {"title":"QA tip entry","tipContent":"Cool the pan before cleaning","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest hết hạn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"QA tip entry","tipContent":"Cool the pan before cleaning","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 có EndDate < fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi POST /api/contests/3001/entries ('Tip đầy đủ') khi 'contest hết hạn': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 10. CON-ENTRY-0010 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Tip đầy đủ / contest đã công bố winner [CON-ENTRY-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0010 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Tip đầy đủ / contest đã công bố winner [CON-ENTRY-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Tip đầy đủ / contest đã công bố winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đã có entry IsWinner=true. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Tip đầy đủ': {"title":"QA tip entry","tipContent":"Cool the pan before cleaning","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã công bố winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"QA tip entry","tipContent":"Cool the pan before cleaning","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 đã có entry IsWinner=true. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi POST /api/contests/3001/entries ('Tip đầy đủ') khi 'contest đã công bố winner': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 11. CON-ENTRY-0011 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Email liên hệ sai định dạng & thiếu nội dung bài / Recipe contest đang mở [CON-ENTRY-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0011 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Email liên hệ sai định dạng & thiếu nội dung bài / Recipe contest đang mở [CON-ENTRY-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Email liên hệ sai định dạng & thiếu nội dung bài / Recipe contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Email liên hệ sai định dạng & thiếu nội dung bài': {"title":"QA entry","guestName":"An Nguyen","guestEmail":"bad-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Recipe contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"QA entry","guestName":"An Nguyen","guestEmail":"bad-email"}. Fixture/precondition: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi 'Email liên hệ sai định dạng & thiếu nội dung bài' vào 'Recipe contest đang mở': bị từ chối HTTP 400 Bad Request do vi phạm validation dữ liệu bài dự thi; bảng ContestEntries giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 12. CON-ENTRY-0012 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Email liên hệ sai định dạng & thiếu nội dung bài / Tip contest đang mở [CON-ENTRY-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0012 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Email liên hệ sai định dạng & thiếu nội dung bài / Tip contest đang mở [CON-ENTRY-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Email liên hệ sai định dạng & thiếu nội dung bài / Tip contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Email liên hệ sai định dạng & thiếu nội dung bài': {"title":"QA entry","guestName":"An Nguyen","guestEmail":"bad-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Tip contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"QA entry","guestName":"An Nguyen","guestEmail":"bad-email"}. Fixture/precondition: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi 'Email liên hệ sai định dạng & thiếu nội dung bài' vào 'Tip contest đang mở': bị từ chối HTTP 400 Bad Request do vi phạm validation dữ liệu bài dự thi; bảng ContestEntries giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 13. CON-ENTRY-0013 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Email liên hệ sai định dạng & thiếu nội dung bài / contest chưa bắt đầu [CON-ENTRY-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0013 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Email liên hệ sai định dạng & thiếu nội dung bài / contest chưa bắt đầu [CON-ENTRY-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Email liên hệ sai định dạng & thiếu nội dung bài / contest chưa bắt đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có StartDate > fixed UTC now. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Email liên hệ sai định dạng & thiếu nội dung bài': {"title":"QA entry","guestName":"An Nguyen","guestEmail":"bad-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa bắt đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"QA entry","guestName":"An Nguyen","guestEmail":"bad-email"}. Fixture/precondition: ContestId=3001 có StartDate > fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi POST /api/contests/3001/entries ('Email liên hệ sai định dạng & thiếu nội dung bài') khi 'contest chưa bắt đầu': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 14. CON-ENTRY-0014 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Email liên hệ sai định dạng & thiếu nội dung bài / contest hết hạn [CON-ENTRY-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0014 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Email liên hệ sai định dạng & thiếu nội dung bài / contest hết hạn [CON-ENTRY-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Email liên hệ sai định dạng & thiếu nội dung bài / contest hết hạn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate < fixed UTC now. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Email liên hệ sai định dạng & thiếu nội dung bài': {"title":"QA entry","guestName":"An Nguyen","guestEmail":"bad-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest hết hạn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"QA entry","guestName":"An Nguyen","guestEmail":"bad-email"}. Fixture/precondition: ContestId=3001 có EndDate < fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi POST /api/contests/3001/entries ('Email liên hệ sai định dạng & thiếu nội dung bài') khi 'contest hết hạn': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 15. CON-ENTRY-0015 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Email liên hệ sai định dạng & thiếu nội dung bài / contest đã công bố winner [CON-ENTRY-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0015 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Email liên hệ sai định dạng & thiếu nội dung bài / contest đã công bố winner [CON-ENTRY-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Email liên hệ sai định dạng & thiếu nội dung bài / contest đã công bố winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đã có entry IsWinner=true. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Email liên hệ sai định dạng & thiếu nội dung bài': {"title":"QA entry","guestName":"An Nguyen","guestEmail":"bad-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã công bố winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"QA entry","guestName":"An Nguyen","guestEmail":"bad-email"}. Fixture/precondition: ContestId=3001 đã có entry IsWinner=true. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi POST /api/contests/3001/entries ('Email liên hệ sai định dạng & thiếu nội dung bài') khi 'contest đã công bố winner': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 16. CON-ENTRY-0016 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Recipe thiếu cookingProcedure / Recipe contest đang mở [CON-ENTRY-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0016 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Recipe thiếu cookingProcedure / Recipe contest đang mở [CON-ENTRY-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Recipe thiếu cookingProcedure / Recipe contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Recipe thiếu cookingProcedure': {"title":"QA entry","ingredients":"tomato","cookingProcedure":"","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Recipe contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"QA entry","ingredients":"tomato","cookingProcedure":"","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi 'Recipe thiếu cookingProcedure' vào 'Recipe contest đang mở': bị từ chối HTTP 400 Bad Request do vi phạm validation dữ liệu bài dự thi; bảng ContestEntries giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 17. CON-ENTRY-0017 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Recipe thiếu cookingProcedure / Tip contest đang mở [CON-ENTRY-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0017 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Recipe thiếu cookingProcedure / Tip contest đang mở [CON-ENTRY-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Recipe thiếu cookingProcedure / Tip contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Recipe thiếu cookingProcedure': {"title":"QA entry","ingredients":"tomato","cookingProcedure":"","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Tip contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"QA entry","ingredients":"tomato","cookingProcedure":"","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi 'Recipe thiếu cookingProcedure' vào 'Tip contest đang mở': bị từ chối HTTP 400 Bad Request do vi phạm validation dữ liệu bài dự thi; bảng ContestEntries giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 18. CON-ENTRY-0018 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Recipe thiếu cookingProcedure / contest chưa bắt đầu [CON-ENTRY-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0018 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Recipe thiếu cookingProcedure / contest chưa bắt đầu [CON-ENTRY-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Recipe thiếu cookingProcedure / contest chưa bắt đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có StartDate > fixed UTC now. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Recipe thiếu cookingProcedure': {"title":"QA entry","ingredients":"tomato","cookingProcedure":"","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa bắt đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"QA entry","ingredients":"tomato","cookingProcedure":"","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 có StartDate > fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi POST /api/contests/3001/entries ('Recipe thiếu cookingProcedure') khi 'contest chưa bắt đầu': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 19. CON-ENTRY-0019 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Recipe thiếu cookingProcedure / contest hết hạn [CON-ENTRY-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0019 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Recipe thiếu cookingProcedure / contest hết hạn [CON-ENTRY-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Recipe thiếu cookingProcedure / contest hết hạn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate < fixed UTC now. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Recipe thiếu cookingProcedure': {"title":"QA entry","ingredients":"tomato","cookingProcedure":"","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest hết hạn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"QA entry","ingredients":"tomato","cookingProcedure":"","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 có EndDate < fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi POST /api/contests/3001/entries ('Recipe thiếu cookingProcedure') khi 'contest hết hạn': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 20. CON-ENTRY-0020 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Recipe thiếu cookingProcedure / contest đã công bố winner [CON-ENTRY-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0020 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Recipe thiếu cookingProcedure / contest đã công bố winner [CON-ENTRY-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Recipe thiếu cookingProcedure / contest đã công bố winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đã có entry IsWinner=true. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Recipe thiếu cookingProcedure': {"title":"QA entry","ingredients":"tomato","cookingProcedure":"","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã công bố winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"QA entry","ingredients":"tomato","cookingProcedure":"","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 đã có entry IsWinner=true. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi POST /api/contests/3001/entries ('Recipe thiếu cookingProcedure') khi 'contest đã công bố winner': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 21. CON-ENTRY-0021 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Tiêu đề vượt 200 ký tự / Recipe contest đang mở [CON-ENTRY-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0021 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Tiêu đề vượt 200 ký tự / Recipe contest đang mở [CON-ENTRY-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Tiêu đề vượt 200 ký tự / Recipe contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Tiêu đề vượt 200 ký tự': title=repeat("A",201) kèm nội dung phù hợp. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Recipe contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: title=repeat("A",201) kèm nội dung phù hợp. Fixture/precondition: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi 'Tiêu đề vượt 200 ký tự' vào 'Recipe contest đang mở': bị từ chối HTTP 400 Bad Request do vi phạm validation dữ liệu bài dự thi; bảng ContestEntries giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 22. CON-ENTRY-0022 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Tiêu đề vượt 200 ký tự / Tip contest đang mở [CON-ENTRY-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0022 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Tiêu đề vượt 200 ký tự / Tip contest đang mở [CON-ENTRY-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Tiêu đề vượt 200 ký tự / Tip contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Tiêu đề vượt 200 ký tự': title=repeat("A",201) kèm nội dung phù hợp. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Tip contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: title=repeat("A",201) kèm nội dung phù hợp. Fixture/precondition: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi 'Tiêu đề vượt 200 ký tự' vào 'Tip contest đang mở': bị từ chối HTTP 400 Bad Request do vi phạm validation dữ liệu bài dự thi; bảng ContestEntries giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 23. CON-ENTRY-0023 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Tiêu đề vượt 200 ký tự / contest chưa bắt đầu [CON-ENTRY-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0023 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Tiêu đề vượt 200 ký tự / contest chưa bắt đầu [CON-ENTRY-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Tiêu đề vượt 200 ký tự / contest chưa bắt đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có StartDate > fixed UTC now. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Tiêu đề vượt 200 ký tự': title=repeat("A",201) kèm nội dung phù hợp. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa bắt đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: title=repeat("A",201) kèm nội dung phù hợp. Fixture/precondition: ContestId=3001 có StartDate > fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi POST /api/contests/3001/entries ('Tiêu đề vượt 200 ký tự') khi 'contest chưa bắt đầu': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 24. CON-ENTRY-0024 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Tiêu đề vượt 200 ký tự / contest hết hạn [CON-ENTRY-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0024 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Tiêu đề vượt 200 ký tự / contest hết hạn [CON-ENTRY-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Tiêu đề vượt 200 ký tự / contest hết hạn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate < fixed UTC now. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Tiêu đề vượt 200 ký tự': title=repeat("A",201) kèm nội dung phù hợp. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest hết hạn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: title=repeat("A",201) kèm nội dung phù hợp. Fixture/precondition: ContestId=3001 có EndDate < fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi POST /api/contests/3001/entries ('Tiêu đề vượt 200 ký tự') khi 'contest hết hạn': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 25. CON-ENTRY-0025 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Tiêu đề vượt 200 ký tự / contest đã công bố winner [CON-ENTRY-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0025 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Tiêu đề vượt 200 ký tự / contest đã công bố winner [CON-ENTRY-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Tiêu đề vượt 200 ký tự / contest đã công bố winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đã có entry IsWinner=true. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Tiêu đề vượt 200 ký tự': title=repeat("A",201) kèm nội dung phù hợp. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã công bố winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: title=repeat("A",201) kèm nội dung phù hợp. Fixture/precondition: ContestId=3001 đã có entry IsWinner=true. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi POST /api/contests/3001/entries ('Tiêu đề vượt 200 ký tự') khi 'contest đã công bố winner': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 26. CON-ENTRY-0026 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Gửi kèm guestName/guestEmail khác danh tính trong body / Recipe contest đang mở [CON-ENTRY-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0026 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Gửi kèm guestName/guestEmail khác danh tính trong body / Recipe contest đang mở [CON-ENTRY-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Gửi kèm guestName/guestEmail khác danh tính trong body / Recipe contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Gửi kèm guestName/guestEmail khác danh tính trong body': {"title":"QA entry","ingredients":"beef","cookingProcedure":"grill","tipContent":"rest meat","guestName":"Spoof Name","guestEmail":"spoof@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Recipe contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"QA entry","ingredients":"beef","cookingProcedure":"grill","tipContent":"rest meat","guestName":"Spoof Name","guestEmail":"spoof@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest nộp 'Gửi kèm guestName/guestEmail khác danh tính trong body' vào 'Recipe contest đang mở': trả HTTP 201 Created, lưu định danh theo guestName/guestEmail (đã trim/chuẩn hóa) và ẩn email trên API công khai, dữ liệu HTML/script (nếu có) giữ dạng text thuần an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 27. CON-ENTRY-0027 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Gửi kèm guestName/guestEmail khác danh tính trong body / Tip contest đang mở [CON-ENTRY-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0027 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Gửi kèm guestName/guestEmail khác danh tính trong body / Tip contest đang mở [CON-ENTRY-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Gửi kèm guestName/guestEmail khác danh tính trong body / Tip contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Gửi kèm guestName/guestEmail khác danh tính trong body': {"title":"QA entry","ingredients":"beef","cookingProcedure":"grill","tipContent":"rest meat","guestName":"Spoof Name","guestEmail":"spoof@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Tip contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"QA entry","ingredients":"beef","cookingProcedure":"grill","tipContent":"rest meat","guestName":"Spoof Name","guestEmail":"spoof@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest nộp 'Gửi kèm guestName/guestEmail khác danh tính trong body' vào 'Tip contest đang mở': trả HTTP 201 Created, lưu định danh theo guestName/guestEmail (đã trim/chuẩn hóa) và ẩn email trên API công khai, dữ liệu HTML/script (nếu có) giữ dạng text thuần an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 28. CON-ENTRY-0028 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Gửi kèm guestName/guestEmail khác danh tính trong body / contest chưa bắt đầu [CON-ENTRY-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0028 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Gửi kèm guestName/guestEmail khác danh tính trong body / contest chưa bắt đầu [CON-ENTRY-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Gửi kèm guestName/guestEmail khác danh tính trong body / contest chưa bắt đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có StartDate > fixed UTC now. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Gửi kèm guestName/guestEmail khác danh tính trong body': {"title":"QA entry","ingredients":"beef","cookingProcedure":"grill","tipContent":"rest meat","guestName":"Spoof Name","guestEmail":"spoof@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa bắt đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"QA entry","ingredients":"beef","cookingProcedure":"grill","tipContent":"rest meat","guestName":"Spoof Name","guestEmail":"spoof@example.test"}. Fixture/precondition: ContestId=3001 có StartDate > fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi POST /api/contests/3001/entries ('Gửi kèm guestName/guestEmail khác danh tính trong body') khi 'contest chưa bắt đầu': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 29. CON-ENTRY-0029 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Gửi kèm guestName/guestEmail khác danh tính trong body / contest hết hạn [CON-ENTRY-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0029 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Gửi kèm guestName/guestEmail khác danh tính trong body / contest hết hạn [CON-ENTRY-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Gửi kèm guestName/guestEmail khác danh tính trong body / contest hết hạn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate < fixed UTC now. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Gửi kèm guestName/guestEmail khác danh tính trong body': {"title":"QA entry","ingredients":"beef","cookingProcedure":"grill","tipContent":"rest meat","guestName":"Spoof Name","guestEmail":"spoof@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest hết hạn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"QA entry","ingredients":"beef","cookingProcedure":"grill","tipContent":"rest meat","guestName":"Spoof Name","guestEmail":"spoof@example.test"}. Fixture/precondition: ContestId=3001 có EndDate < fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi POST /api/contests/3001/entries ('Gửi kèm guestName/guestEmail khác danh tính trong body') khi 'contest hết hạn': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 30. CON-ENTRY-0030 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Gửi kèm guestName/guestEmail khác danh tính trong body / contest đã công bố winner [CON-ENTRY-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0030 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Gửi kèm guestName/guestEmail khác danh tính trong body / contest đã công bố winner [CON-ENTRY-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Gửi kèm guestName/guestEmail khác danh tính trong body / contest đã công bố winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đã có entry IsWinner=true. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Gửi kèm guestName/guestEmail khác danh tính trong body': {"title":"QA entry","ingredients":"beef","cookingProcedure":"grill","tipContent":"rest meat","guestName":"Spoof Name","guestEmail":"spoof@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã công bố winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"QA entry","ingredients":"beef","cookingProcedure":"grill","tipContent":"rest meat","guestName":"Spoof Name","guestEmail":"spoof@example.test"}. Fixture/precondition: ContestId=3001 đã có entry IsWinner=true. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi POST /api/contests/3001/entries ('Gửi kèm guestName/guestEmail khác danh tính trong body') khi 'contest đã công bố winner': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 31. CON-ENTRY-0031 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Payload chứa chuỗi HTML/script sentinel / Recipe contest đang mở [CON-ENTRY-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0031 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Payload chứa chuỗi HTML/script sentinel / Recipe contest đang mở [CON-ENTRY-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Payload chứa chuỗi HTML/script sentinel / Recipe contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Payload chứa chuỗi HTML/script sentinel': {"title":"<script>alert(1)</script>","ingredients":"flour","cookingProcedure":"mix","tipContent":"sift flour","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Recipe contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"<script>alert(1)</script>","ingredients":"flour","cookingProcedure":"mix","tipContent":"sift flour","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest nộp 'Payload chứa chuỗi HTML/script sentinel' vào 'Recipe contest đang mở': trả HTTP 201 Created, lưu định danh theo guestName/guestEmail (đã trim/chuẩn hóa) và ẩn email trên API công khai, dữ liệu HTML/script (nếu có) giữ dạng text thuần an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 32. CON-ENTRY-0032 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Payload chứa chuỗi HTML/script sentinel / Tip contest đang mở [CON-ENTRY-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0032 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Payload chứa chuỗi HTML/script sentinel / Tip contest đang mở [CON-ENTRY-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Payload chứa chuỗi HTML/script sentinel / Tip contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Payload chứa chuỗi HTML/script sentinel': {"title":"<script>alert(1)</script>","ingredients":"flour","cookingProcedure":"mix","tipContent":"sift flour","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Tip contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"<script>alert(1)</script>","ingredients":"flour","cookingProcedure":"mix","tipContent":"sift flour","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest nộp 'Payload chứa chuỗi HTML/script sentinel' vào 'Tip contest đang mở': trả HTTP 201 Created, lưu định danh theo guestName/guestEmail (đã trim/chuẩn hóa) và ẩn email trên API công khai, dữ liệu HTML/script (nếu có) giữ dạng text thuần an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 33. CON-ENTRY-0033 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Payload chứa chuỗi HTML/script sentinel / contest chưa bắt đầu [CON-ENTRY-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0033 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Payload chứa chuỗi HTML/script sentinel / contest chưa bắt đầu [CON-ENTRY-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Payload chứa chuỗi HTML/script sentinel / contest chưa bắt đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có StartDate > fixed UTC now. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Payload chứa chuỗi HTML/script sentinel': {"title":"<script>alert(1)</script>","ingredients":"flour","cookingProcedure":"mix","tipContent":"sift flour","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa bắt đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"<script>alert(1)</script>","ingredients":"flour","cookingProcedure":"mix","tipContent":"sift flour","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 có StartDate > fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi POST /api/contests/3001/entries ('Payload chứa chuỗi HTML/script sentinel') khi 'contest chưa bắt đầu': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 34. CON-ENTRY-0034 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Payload chứa chuỗi HTML/script sentinel / contest hết hạn [CON-ENTRY-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0034 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Payload chứa chuỗi HTML/script sentinel / contest hết hạn [CON-ENTRY-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Payload chứa chuỗi HTML/script sentinel / contest hết hạn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate < fixed UTC now. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Payload chứa chuỗi HTML/script sentinel': {"title":"<script>alert(1)</script>","ingredients":"flour","cookingProcedure":"mix","tipContent":"sift flour","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest hết hạn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"<script>alert(1)</script>","ingredients":"flour","cookingProcedure":"mix","tipContent":"sift flour","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 có EndDate < fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi POST /api/contests/3001/entries ('Payload chứa chuỗi HTML/script sentinel') khi 'contest hết hạn': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 35. CON-ENTRY-0035 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Payload chứa chuỗi HTML/script sentinel / contest đã công bố winner [CON-ENTRY-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0035 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Payload chứa chuỗi HTML/script sentinel / contest đã công bố winner [CON-ENTRY-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Payload chứa chuỗi HTML/script sentinel / contest đã công bố winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đã có entry IsWinner=true. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Payload chứa chuỗi HTML/script sentinel': {"title":"<script>alert(1)</script>","ingredients":"flour","cookingProcedure":"mix","tipContent":"sift flour","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã công bố winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"<script>alert(1)</script>","ingredients":"flour","cookingProcedure":"mix","tipContent":"sift flour","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 đã có entry IsWinner=true. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi POST /api/contests/3001/entries ('Payload chứa chuỗi HTML/script sentinel') khi 'contest đã công bố winner': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 36. CON-ENTRY-0036 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / Recipe contest đang mở [CON-ENTRY-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0036 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / Recipe contest đang mở [CON-ENTRY-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / Recipe contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù)': gửi Ingredients/CookingProcedure vào contest TIP hoặc chỉ gửi TipContent vào contest RECIPE. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Recipe contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: gửi Ingredients/CookingProcedure vào contest TIP hoặc chỉ gửi TipContent vào contest RECIPE. Fixture/precondition: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi 'Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù)' vào 'Recipe contest đang mở': bị từ chối HTTP 400 Bad Request do vi phạm validation dữ liệu bài dự thi; bảng ContestEntries giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 37. CON-ENTRY-0037 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / Tip contest đang mở [CON-ENTRY-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0037 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / Tip contest đang mở [CON-ENTRY-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / Tip contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù)': gửi Ingredients/CookingProcedure vào contest TIP hoặc chỉ gửi TipContent vào contest RECIPE. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Tip contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: gửi Ingredients/CookingProcedure vào contest TIP hoặc chỉ gửi TipContent vào contest RECIPE. Fixture/precondition: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi 'Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù)' vào 'Tip contest đang mở': bị từ chối HTTP 400 Bad Request do vi phạm validation dữ liệu bài dự thi; bảng ContestEntries giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 38. CON-ENTRY-0038 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / contest chưa bắt đầu [CON-ENTRY-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0038 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / contest chưa bắt đầu [CON-ENTRY-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / contest chưa bắt đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có StartDate > fixed UTC now. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù)': gửi Ingredients/CookingProcedure vào contest TIP hoặc chỉ gửi TipContent vào contest RECIPE. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa bắt đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: gửi Ingredients/CookingProcedure vào contest TIP hoặc chỉ gửi TipContent vào contest RECIPE. Fixture/precondition: ContestId=3001 có StartDate > fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi POST /api/contests/3001/entries ('Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù)') khi 'contest chưa bắt đầu': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 39. CON-ENTRY-0039 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / contest hết hạn [CON-ENTRY-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0039 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / contest hết hạn [CON-ENTRY-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / contest hết hạn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate < fixed UTC now. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù)': gửi Ingredients/CookingProcedure vào contest TIP hoặc chỉ gửi TipContent vào contest RECIPE. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest hết hạn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: gửi Ingredients/CookingProcedure vào contest TIP hoặc chỉ gửi TipContent vào contest RECIPE. Fixture/precondition: ContestId=3001 có EndDate < fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi POST /api/contests/3001/entries ('Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù)') khi 'contest hết hạn': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 40. CON-ENTRY-0040 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / contest đã công bố winner [CON-ENTRY-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0040 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / contest đã công bố winner [CON-ENTRY-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / contest đã công bố winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đã có entry IsWinner=true. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù)': gửi Ingredients/CookingProcedure vào contest TIP hoặc chỉ gửi TipContent vào contest RECIPE. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã công bố winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: gửi Ingredients/CookingProcedure vào contest TIP hoặc chỉ gửi TipContent vào contest RECIPE. Fixture/precondition: ContestId=3001 đã có entry IsWinner=true. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi POST /api/contests/3001/entries ('Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù)') khi 'contest đã công bố winner': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 41. CON-ENTRY-0041 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Email liên hệ chữ hoa & khoảng trắng biên / Recipe contest đang mở [CON-ENTRY-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0041 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Email liên hệ chữ hoa & khoảng trắng biên / Recipe contest đang mở [CON-ENTRY-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Email liên hệ chữ hoa & khoảng trắng biên / Recipe contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Email liên hệ chữ hoa & khoảng trắng biên': {"title":"QA Normalized","ingredients":"salt","cookingProcedure":"boil","tipContent":"season early","guestName":"  An Nguyen  ","guestEmail":"  AN.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Recipe contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"QA Normalized","ingredients":"salt","cookingProcedure":"boil","tipContent":"season early","guestName":"  An Nguyen  ","guestEmail":"  AN.QA@EXAMPLE.TEST  "}. Fixture/precondition: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest nộp 'Email liên hệ chữ hoa & khoảng trắng biên' vào 'Recipe contest đang mở': trả HTTP 201 Created, lưu định danh theo guestName/guestEmail (đã trim/chuẩn hóa) và ẩn email trên API công khai, dữ liệu HTML/script (nếu có) giữ dạng text thuần an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 42. CON-ENTRY-0042 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Email liên hệ chữ hoa & khoảng trắng biên / Tip contest đang mở [CON-ENTRY-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0042 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Email liên hệ chữ hoa & khoảng trắng biên / Tip contest đang mở [CON-ENTRY-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Email liên hệ chữ hoa & khoảng trắng biên / Tip contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Email liên hệ chữ hoa & khoảng trắng biên': {"title":"QA Normalized","ingredients":"salt","cookingProcedure":"boil","tipContent":"season early","guestName":"  An Nguyen  ","guestEmail":"  AN.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Tip contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"QA Normalized","ingredients":"salt","cookingProcedure":"boil","tipContent":"season early","guestName":"  An Nguyen  ","guestEmail":"  AN.QA@EXAMPLE.TEST  "}. Fixture/precondition: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest nộp 'Email liên hệ chữ hoa & khoảng trắng biên' vào 'Tip contest đang mở': trả HTTP 201 Created, lưu định danh theo guestName/guestEmail (đã trim/chuẩn hóa) và ẩn email trên API công khai, dữ liệu HTML/script (nếu có) giữ dạng text thuần an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 43. CON-ENTRY-0043 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Email liên hệ chữ hoa & khoảng trắng biên / contest chưa bắt đầu [CON-ENTRY-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0043 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Email liên hệ chữ hoa & khoảng trắng biên / contest chưa bắt đầu [CON-ENTRY-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Email liên hệ chữ hoa & khoảng trắng biên / contest chưa bắt đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có StartDate > fixed UTC now. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Email liên hệ chữ hoa & khoảng trắng biên': {"title":"QA Normalized","ingredients":"salt","cookingProcedure":"boil","tipContent":"season early","guestName":"  An Nguyen  ","guestEmail":"  AN.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa bắt đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"QA Normalized","ingredients":"salt","cookingProcedure":"boil","tipContent":"season early","guestName":"  An Nguyen  ","guestEmail":"  AN.QA@EXAMPLE.TEST  "}. Fixture/precondition: ContestId=3001 có StartDate > fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi POST /api/contests/3001/entries ('Email liên hệ chữ hoa & khoảng trắng biên') khi 'contest chưa bắt đầu': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 44. CON-ENTRY-0044 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Email liên hệ chữ hoa & khoảng trắng biên / contest hết hạn [CON-ENTRY-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0044 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Email liên hệ chữ hoa & khoảng trắng biên / contest hết hạn [CON-ENTRY-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Email liên hệ chữ hoa & khoảng trắng biên / contest hết hạn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate < fixed UTC now. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Email liên hệ chữ hoa & khoảng trắng biên': {"title":"QA Normalized","ingredients":"salt","cookingProcedure":"boil","tipContent":"season early","guestName":"  An Nguyen  ","guestEmail":"  AN.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest hết hạn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"QA Normalized","ingredients":"salt","cookingProcedure":"boil","tipContent":"season early","guestName":"  An Nguyen  ","guestEmail":"  AN.QA@EXAMPLE.TEST  "}. Fixture/precondition: ContestId=3001 có EndDate < fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi POST /api/contests/3001/entries ('Email liên hệ chữ hoa & khoảng trắng biên') khi 'contest hết hạn': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 45. CON-ENTRY-0045 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Email liên hệ chữ hoa & khoảng trắng biên / contest đã công bố winner [CON-ENTRY-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0045 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Email liên hệ chữ hoa & khoảng trắng biên / contest đã công bố winner [CON-ENTRY-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Email liên hệ chữ hoa & khoảng trắng biên / contest đã công bố winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đã có entry IsWinner=true. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Email liên hệ chữ hoa & khoảng trắng biên': {"title":"QA Normalized","ingredients":"salt","cookingProcedure":"boil","tipContent":"season early","guestName":"  An Nguyen  ","guestEmail":"  AN.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã công bố winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"QA Normalized","ingredients":"salt","cookingProcedure":"boil","tipContent":"season early","guestName":"  An Nguyen  ","guestEmail":"  AN.QA@EXAMPLE.TEST  "}. Fixture/precondition: ContestId=3001 đã có entry IsWinner=true. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi POST /api/contests/3001/entries ('Email liên hệ chữ hoa & khoảng trắng biên') khi 'contest đã công bố winner': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 46. CON-ENTRY-0046 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / Recipe contest đang mở [CON-ENTRY-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0046 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / Recipe contest đang mở [CON-ENTRY-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / Recipe contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Bài dự thi tối thiểu chỉ có title & tipContent ngắn': {"title":"A","tipContent":"B","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Recipe contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"A","tipContent":"B","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi bài chỉ có tipContent ('Bài dự thi tối thiểu chỉ có title & tipContent ngắn') vào Recipe contest đang mở: trả HTTP 400 Bad Request do thiếu ingredients/cookingProcedure; không tạo entry. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 47. CON-ENTRY-0047 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / Tip contest đang mở [CON-ENTRY-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0047 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / Tip contest đang mở [CON-ENTRY-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / Tip contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Bài dự thi tối thiểu chỉ có title & tipContent ngắn': {"title":"A","tipContent":"B","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Tip contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"A","tipContent":"B","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest nộp 'Bài dự thi tối thiểu chỉ có title & tipContent ngắn' vào 'Tip contest đang mở': trả HTTP 201 Created, lưu định danh theo guestName/guestEmail (đã trim/chuẩn hóa) và ẩn email trên API công khai, dữ liệu HTML/script (nếu có) giữ dạng text thuần an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 48. CON-ENTRY-0048 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / contest chưa bắt đầu [CON-ENTRY-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0048 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / contest chưa bắt đầu [CON-ENTRY-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / contest chưa bắt đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có StartDate > fixed UTC now. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Bài dự thi tối thiểu chỉ có title & tipContent ngắn': {"title":"A","tipContent":"B","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa bắt đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"A","tipContent":"B","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 có StartDate > fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi POST /api/contests/3001/entries ('Bài dự thi tối thiểu chỉ có title & tipContent ngắn') khi 'contest chưa bắt đầu': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 49. CON-ENTRY-0049 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / contest hết hạn [CON-ENTRY-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0049 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / contest hết hạn [CON-ENTRY-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / contest hết hạn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate < fixed UTC now. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Bài dự thi tối thiểu chỉ có title & tipContent ngắn': {"title":"A","tipContent":"B","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest hết hạn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"A","tipContent":"B","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 có EndDate < fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi POST /api/contests/3001/entries ('Bài dự thi tối thiểu chỉ có title & tipContent ngắn') khi 'contest hết hạn': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 50. CON-ENTRY-0050 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / contest đã công bố winner [CON-ENTRY-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0050 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / contest đã công bố winner [CON-ENTRY-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / contest đã công bố winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đã có entry IsWinner=true. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Bài dự thi tối thiểu chỉ có title & tipContent ngắn': {"title":"A","tipContent":"B","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã công bố winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"A","tipContent":"B","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 đã có entry IsWinner=true. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi POST /api/contests/3001/entries ('Bài dự thi tối thiểu chỉ có title & tipContent ngắn') khi 'contest đã công bố winner': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 51. CON-ENTRY-0051 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Bỏ trống tiêu đề (title rỗng) / Recipe contest đang mở [CON-ENTRY-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0051 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Bỏ trống tiêu đề (title rỗng) / Recipe contest đang mở [CON-ENTRY-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Bỏ trống tiêu đề (title rỗng) / Recipe contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Bỏ trống tiêu đề (title rỗng)': {"title":"   ","ingredients":"tomato","cookingProcedure":"bake","tipContent":"tip","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Recipe contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"   ","ingredients":"tomato","cookingProcedure":"bake","tipContent":"tip","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi 'Bỏ trống tiêu đề (title rỗng)' vào 'Recipe contest đang mở': bị từ chối HTTP 400 Bad Request do vi phạm validation dữ liệu bài dự thi; bảng ContestEntries giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 52. CON-ENTRY-0052 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Bỏ trống tiêu đề (title rỗng) / Tip contest đang mở [CON-ENTRY-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0052 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Bỏ trống tiêu đề (title rỗng) / Tip contest đang mở [CON-ENTRY-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Bỏ trống tiêu đề (title rỗng) / Tip contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Bỏ trống tiêu đề (title rỗng)': {"title":"   ","ingredients":"tomato","cookingProcedure":"bake","tipContent":"tip","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Tip contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"   ","ingredients":"tomato","cookingProcedure":"bake","tipContent":"tip","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi 'Bỏ trống tiêu đề (title rỗng)' vào 'Tip contest đang mở': bị từ chối HTTP 400 Bad Request do vi phạm validation dữ liệu bài dự thi; bảng ContestEntries giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 53. CON-ENTRY-0053 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Bỏ trống tiêu đề (title rỗng) / contest chưa bắt đầu [CON-ENTRY-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0053 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Bỏ trống tiêu đề (title rỗng) / contest chưa bắt đầu [CON-ENTRY-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Bỏ trống tiêu đề (title rỗng) / contest chưa bắt đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có StartDate > fixed UTC now. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Bỏ trống tiêu đề (title rỗng)': {"title":"   ","ingredients":"tomato","cookingProcedure":"bake","tipContent":"tip","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa bắt đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"   ","ingredients":"tomato","cookingProcedure":"bake","tipContent":"tip","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 có StartDate > fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi POST /api/contests/3001/entries ('Bỏ trống tiêu đề (title rỗng)') khi 'contest chưa bắt đầu': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 54. CON-ENTRY-0054 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Bỏ trống tiêu đề (title rỗng) / contest hết hạn [CON-ENTRY-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0054 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Bỏ trống tiêu đề (title rỗng) / contest hết hạn [CON-ENTRY-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Bỏ trống tiêu đề (title rỗng) / contest hết hạn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate < fixed UTC now. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Bỏ trống tiêu đề (title rỗng)': {"title":"   ","ingredients":"tomato","cookingProcedure":"bake","tipContent":"tip","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest hết hạn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"   ","ingredients":"tomato","cookingProcedure":"bake","tipContent":"tip","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 có EndDate < fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi POST /api/contests/3001/entries ('Bỏ trống tiêu đề (title rỗng)') khi 'contest hết hạn': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 55. CON-ENTRY-0055 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Bỏ trống tiêu đề (title rỗng) / contest đã công bố winner [CON-ENTRY-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0055 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Bỏ trống tiêu đề (title rỗng) / contest đã công bố winner [CON-ENTRY-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Bỏ trống tiêu đề (title rỗng) / contest đã công bố winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đã có entry IsWinner=true. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Bỏ trống tiêu đề (title rỗng)': {"title":"   ","ingredients":"tomato","cookingProcedure":"bake","tipContent":"tip","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã công bố winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"   ","ingredients":"tomato","cookingProcedure":"bake","tipContent":"tip","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 đã có entry IsWinner=true. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi POST /api/contests/3001/entries ('Bỏ trống tiêu đề (title rỗng)') khi 'contest đã công bố winner': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 56. CON-ENTRY-0056 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Không truyền guestName và guestEmail (null) kèm Recipe fields / Recipe contest đang mở [CON-ENTRY-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0056 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Không truyền guestName và guestEmail (null) kèm Recipe fields / Recipe contest đang mở [CON-ENTRY-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Không truyền guestName và guestEmail (null) kèm Recipe fields / Recipe contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Không truyền guestName và guestEmail (null) kèm Recipe fields': {"title":"QA Auth Recipe","ingredients":"butter","cookingProcedure":"sear","guestName":null,"guestEmail":null}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Recipe contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"QA Auth Recipe","ingredients":"butter","cookingProcedure":"sear","guestName":null,"guestEmail":null}. Fixture/precondition: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest không đăng nhập gửi guestName=null, guestEmail=null vào 'Recipe contest đang mở': bị từ chối HTTP 400 Bad Request (bắt buộc nhập tên & email khách); không tạo entry. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 57. CON-ENTRY-0057 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Không truyền guestName và guestEmail (null) kèm Recipe fields / Tip contest đang mở [CON-ENTRY-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0057 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Không truyền guestName và guestEmail (null) kèm Recipe fields / Tip contest đang mở [CON-ENTRY-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Không truyền guestName và guestEmail (null) kèm Recipe fields / Tip contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Không truyền guestName và guestEmail (null) kèm Recipe fields': {"title":"QA Auth Recipe","ingredients":"butter","cookingProcedure":"sear","guestName":null,"guestEmail":null}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Tip contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"QA Auth Recipe","ingredients":"butter","cookingProcedure":"sear","guestName":null,"guestEmail":null}. Fixture/precondition: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest không đăng nhập gửi guestName=null, guestEmail=null vào 'Tip contest đang mở': bị từ chối HTTP 400 Bad Request (bắt buộc nhập tên & email khách); không tạo entry. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 58. CON-ENTRY-0058 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Không truyền guestName và guestEmail (null) kèm Recipe fields / contest chưa bắt đầu [CON-ENTRY-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0058 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Không truyền guestName và guestEmail (null) kèm Recipe fields / contest chưa bắt đầu [CON-ENTRY-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Không truyền guestName và guestEmail (null) kèm Recipe fields / contest chưa bắt đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có StartDate > fixed UTC now. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Không truyền guestName và guestEmail (null) kèm Recipe fields': {"title":"QA Auth Recipe","ingredients":"butter","cookingProcedure":"sear","guestName":null,"guestEmail":null}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa bắt đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"QA Auth Recipe","ingredients":"butter","cookingProcedure":"sear","guestName":null,"guestEmail":null}. Fixture/precondition: ContestId=3001 có StartDate > fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi POST /api/contests/3001/entries ('Không truyền guestName và guestEmail (null) kèm Recipe fields') khi 'contest chưa bắt đầu': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 59. CON-ENTRY-0059 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Không truyền guestName và guestEmail (null) kèm Recipe fields / contest hết hạn [CON-ENTRY-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0059 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Không truyền guestName và guestEmail (null) kèm Recipe fields / contest hết hạn [CON-ENTRY-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Không truyền guestName và guestEmail (null) kèm Recipe fields / contest hết hạn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate < fixed UTC now. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Không truyền guestName và guestEmail (null) kèm Recipe fields': {"title":"QA Auth Recipe","ingredients":"butter","cookingProcedure":"sear","guestName":null,"guestEmail":null}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest hết hạn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"QA Auth Recipe","ingredients":"butter","cookingProcedure":"sear","guestName":null,"guestEmail":null}. Fixture/precondition: ContestId=3001 có EndDate < fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi POST /api/contests/3001/entries ('Không truyền guestName và guestEmail (null) kèm Recipe fields') khi 'contest hết hạn': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 60. CON-ENTRY-0060 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Không truyền guestName và guestEmail (null) kèm Recipe fields / contest đã công bố winner [CON-ENTRY-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0060 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Guest / Không truyền guestName và guestEmail (null) kèm Recipe fields / contest đã công bố winner [CON-ENTRY-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Guest / Không truyền guestName và guestEmail (null) kèm Recipe fields / contest đã công bố winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đã có entry IsWinner=true. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Không truyền guestName và guestEmail (null) kèm Recipe fields': {"title":"QA Auth Recipe","ingredients":"butter","cookingProcedure":"sear","guestName":null,"guestEmail":null}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã công bố winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"title":"QA Auth Recipe","ingredients":"butter","cookingProcedure":"sear","guestName":null,"guestEmail":null}. Fixture/precondition: ContestId=3001 đã có entry IsWinner=true. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Guest gửi POST /api/contests/3001/entries ('Không truyền guestName và guestEmail (null) kèm Recipe fields') khi 'contest đã công bố winner': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 61. CON-ENTRY-0061 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Recipe đầy đủ / Recipe contest đang mở [CON-ENTRY-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0061 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Recipe đầy đủ / Recipe contest đang mở [CON-ENTRY-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Recipe đầy đủ / Recipe contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Recipe đầy đủ': {"title":"QA recipe entry","ingredients":"tomato 2 pcs","cookingProcedure":"Bake 20 minutes","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Recipe contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA recipe entry","ingredients":"tomato 2 pcs","cookingProcedure":"Bake 20 minutes","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn nộp 'Recipe đầy đủ' vào 'Recipe contest đang mở': trả HTTP 201 Created, lấy UserId/danh tính trực tiếp từ JWT claims của Member còn hạn (không bị ghi đè bởi guestName/guestEmail trong body), dữ liệu HTML/script (nếu có) giữ dạng text thuần an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 62. CON-ENTRY-0062 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Recipe đầy đủ / Tip contest đang mở [CON-ENTRY-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0062 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Recipe đầy đủ / Tip contest đang mở [CON-ENTRY-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Recipe đầy đủ / Tip contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Recipe đầy đủ': {"title":"QA recipe entry","ingredients":"tomato 2 pcs","cookingProcedure":"Bake 20 minutes","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Tip contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA recipe entry","ingredients":"tomato 2 pcs","cookingProcedure":"Bake 20 minutes","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi bài chỉ có ingredients/cookingProcedure vào Tip contest đang mở: trả HTTP 400 Bad Request do thiếu tipContent; không tạo entry. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 63. CON-ENTRY-0063 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Recipe đầy đủ / contest chưa bắt đầu [CON-ENTRY-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0063 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Recipe đầy đủ / contest chưa bắt đầu [CON-ENTRY-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Recipe đầy đủ / contest chưa bắt đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có StartDate > fixed UTC now. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Recipe đầy đủ': {"title":"QA recipe entry","ingredients":"tomato 2 pcs","cookingProcedure":"Bake 20 minutes","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa bắt đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA recipe entry","ingredients":"tomato 2 pcs","cookingProcedure":"Bake 20 minutes","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 có StartDate > fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi POST /api/contests/3001/entries ('Recipe đầy đủ') khi 'contest chưa bắt đầu': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 64. CON-ENTRY-0064 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Recipe đầy đủ / contest hết hạn [CON-ENTRY-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0064 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Recipe đầy đủ / contest hết hạn [CON-ENTRY-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Recipe đầy đủ / contest hết hạn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate < fixed UTC now. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Recipe đầy đủ': {"title":"QA recipe entry","ingredients":"tomato 2 pcs","cookingProcedure":"Bake 20 minutes","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest hết hạn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA recipe entry","ingredients":"tomato 2 pcs","cookingProcedure":"Bake 20 minutes","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 có EndDate < fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi POST /api/contests/3001/entries ('Recipe đầy đủ') khi 'contest hết hạn': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 65. CON-ENTRY-0065 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Recipe đầy đủ / contest đã công bố winner [CON-ENTRY-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0065 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Recipe đầy đủ / contest đã công bố winner [CON-ENTRY-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Recipe đầy đủ / contest đã công bố winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đã có entry IsWinner=true. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Recipe đầy đủ': {"title":"QA recipe entry","ingredients":"tomato 2 pcs","cookingProcedure":"Bake 20 minutes","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã công bố winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA recipe entry","ingredients":"tomato 2 pcs","cookingProcedure":"Bake 20 minutes","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 đã có entry IsWinner=true. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi POST /api/contests/3001/entries ('Recipe đầy đủ') khi 'contest đã công bố winner': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 66. CON-ENTRY-0066 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Tip đầy đủ / Recipe contest đang mở [CON-ENTRY-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0066 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Tip đầy đủ / Recipe contest đang mở [CON-ENTRY-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Tip đầy đủ / Recipe contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Tip đầy đủ': {"title":"QA tip entry","tipContent":"Cool the pan before cleaning","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Recipe contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA tip entry","tipContent":"Cool the pan before cleaning","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi bài chỉ có tipContent ('Tip đầy đủ') vào Recipe contest đang mở: trả HTTP 400 Bad Request do thiếu ingredients/cookingProcedure; không tạo entry. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 67. CON-ENTRY-0067 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Tip đầy đủ / Tip contest đang mở [CON-ENTRY-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0067 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Tip đầy đủ / Tip contest đang mở [CON-ENTRY-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Tip đầy đủ / Tip contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Tip đầy đủ': {"title":"QA tip entry","tipContent":"Cool the pan before cleaning","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Tip contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA tip entry","tipContent":"Cool the pan before cleaning","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn nộp 'Tip đầy đủ' vào 'Tip contest đang mở': trả HTTP 201 Created, lấy UserId/danh tính trực tiếp từ JWT claims của Member còn hạn (không bị ghi đè bởi guestName/guestEmail trong body), dữ liệu HTML/script (nếu có) giữ dạng text thuần an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 68. CON-ENTRY-0068 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Tip đầy đủ / contest chưa bắt đầu [CON-ENTRY-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0068 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Tip đầy đủ / contest chưa bắt đầu [CON-ENTRY-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Tip đầy đủ / contest chưa bắt đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có StartDate > fixed UTC now. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Tip đầy đủ': {"title":"QA tip entry","tipContent":"Cool the pan before cleaning","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa bắt đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA tip entry","tipContent":"Cool the pan before cleaning","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 có StartDate > fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi POST /api/contests/3001/entries ('Tip đầy đủ') khi 'contest chưa bắt đầu': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 69. CON-ENTRY-0069 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Tip đầy đủ / contest hết hạn [CON-ENTRY-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0069 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Tip đầy đủ / contest hết hạn [CON-ENTRY-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Tip đầy đủ / contest hết hạn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate < fixed UTC now. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Tip đầy đủ': {"title":"QA tip entry","tipContent":"Cool the pan before cleaning","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest hết hạn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA tip entry","tipContent":"Cool the pan before cleaning","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 có EndDate < fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi POST /api/contests/3001/entries ('Tip đầy đủ') khi 'contest hết hạn': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 70. CON-ENTRY-0070 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Tip đầy đủ / contest đã công bố winner [CON-ENTRY-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0070 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Tip đầy đủ / contest đã công bố winner [CON-ENTRY-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Tip đầy đủ / contest đã công bố winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đã có entry IsWinner=true. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Tip đầy đủ': {"title":"QA tip entry","tipContent":"Cool the pan before cleaning","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã công bố winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA tip entry","tipContent":"Cool the pan before cleaning","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 đã có entry IsWinner=true. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi POST /api/contests/3001/entries ('Tip đầy đủ') khi 'contest đã công bố winner': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 71. CON-ENTRY-0071 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Email liên hệ sai định dạng & thiếu nội dung bài / Recipe contest đang mở [CON-ENTRY-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0071 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Email liên hệ sai định dạng & thiếu nội dung bài / Recipe contest đang mở [CON-ENTRY-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Email liên hệ sai định dạng & thiếu nội dung bài / Recipe contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Email liên hệ sai định dạng & thiếu nội dung bài': {"title":"QA entry","guestName":"An Nguyen","guestEmail":"bad-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Recipe contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA entry","guestName":"An Nguyen","guestEmail":"bad-email"}. Fixture/precondition: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi 'Email liên hệ sai định dạng & thiếu nội dung bài' vào 'Recipe contest đang mở': bị từ chối HTTP 400 Bad Request do vi phạm validation dữ liệu bài dự thi; bảng ContestEntries giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 72. CON-ENTRY-0072 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Email liên hệ sai định dạng & thiếu nội dung bài / Tip contest đang mở [CON-ENTRY-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0072 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Email liên hệ sai định dạng & thiếu nội dung bài / Tip contest đang mở [CON-ENTRY-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Email liên hệ sai định dạng & thiếu nội dung bài / Tip contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Email liên hệ sai định dạng & thiếu nội dung bài': {"title":"QA entry","guestName":"An Nguyen","guestEmail":"bad-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Tip contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA entry","guestName":"An Nguyen","guestEmail":"bad-email"}. Fixture/precondition: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi 'Email liên hệ sai định dạng & thiếu nội dung bài' vào 'Tip contest đang mở': bị từ chối HTTP 400 Bad Request do vi phạm validation dữ liệu bài dự thi; bảng ContestEntries giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 73. CON-ENTRY-0073 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Email liên hệ sai định dạng & thiếu nội dung bài / contest chưa bắt đầu [CON-ENTRY-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0073 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Email liên hệ sai định dạng & thiếu nội dung bài / contest chưa bắt đầu [CON-ENTRY-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Email liên hệ sai định dạng & thiếu nội dung bài / contest chưa bắt đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có StartDate > fixed UTC now. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Email liên hệ sai định dạng & thiếu nội dung bài': {"title":"QA entry","guestName":"An Nguyen","guestEmail":"bad-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa bắt đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA entry","guestName":"An Nguyen","guestEmail":"bad-email"}. Fixture/precondition: ContestId=3001 có StartDate > fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi POST /api/contests/3001/entries ('Email liên hệ sai định dạng & thiếu nội dung bài') khi 'contest chưa bắt đầu': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 74. CON-ENTRY-0074 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Email liên hệ sai định dạng & thiếu nội dung bài / contest hết hạn [CON-ENTRY-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0074 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Email liên hệ sai định dạng & thiếu nội dung bài / contest hết hạn [CON-ENTRY-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Email liên hệ sai định dạng & thiếu nội dung bài / contest hết hạn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate < fixed UTC now. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Email liên hệ sai định dạng & thiếu nội dung bài': {"title":"QA entry","guestName":"An Nguyen","guestEmail":"bad-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest hết hạn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA entry","guestName":"An Nguyen","guestEmail":"bad-email"}. Fixture/precondition: ContestId=3001 có EndDate < fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi POST /api/contests/3001/entries ('Email liên hệ sai định dạng & thiếu nội dung bài') khi 'contest hết hạn': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 75. CON-ENTRY-0075 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Email liên hệ sai định dạng & thiếu nội dung bài / contest đã công bố winner [CON-ENTRY-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0075 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Email liên hệ sai định dạng & thiếu nội dung bài / contest đã công bố winner [CON-ENTRY-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Email liên hệ sai định dạng & thiếu nội dung bài / contest đã công bố winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đã có entry IsWinner=true. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Email liên hệ sai định dạng & thiếu nội dung bài': {"title":"QA entry","guestName":"An Nguyen","guestEmail":"bad-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã công bố winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA entry","guestName":"An Nguyen","guestEmail":"bad-email"}. Fixture/precondition: ContestId=3001 đã có entry IsWinner=true. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi POST /api/contests/3001/entries ('Email liên hệ sai định dạng & thiếu nội dung bài') khi 'contest đã công bố winner': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 76. CON-ENTRY-0076 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Recipe thiếu cookingProcedure / Recipe contest đang mở [CON-ENTRY-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0076 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Recipe thiếu cookingProcedure / Recipe contest đang mở [CON-ENTRY-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Recipe thiếu cookingProcedure / Recipe contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Recipe thiếu cookingProcedure': {"title":"QA entry","ingredients":"tomato","cookingProcedure":"","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Recipe contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA entry","ingredients":"tomato","cookingProcedure":"","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi 'Recipe thiếu cookingProcedure' vào 'Recipe contest đang mở': bị từ chối HTTP 400 Bad Request do vi phạm validation dữ liệu bài dự thi; bảng ContestEntries giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 77. CON-ENTRY-0077 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Recipe thiếu cookingProcedure / Tip contest đang mở [CON-ENTRY-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0077 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Recipe thiếu cookingProcedure / Tip contest đang mở [CON-ENTRY-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Recipe thiếu cookingProcedure / Tip contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Recipe thiếu cookingProcedure': {"title":"QA entry","ingredients":"tomato","cookingProcedure":"","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Tip contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA entry","ingredients":"tomato","cookingProcedure":"","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi 'Recipe thiếu cookingProcedure' vào 'Tip contest đang mở': bị từ chối HTTP 400 Bad Request do vi phạm validation dữ liệu bài dự thi; bảng ContestEntries giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 78. CON-ENTRY-0078 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Recipe thiếu cookingProcedure / contest chưa bắt đầu [CON-ENTRY-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0078 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Recipe thiếu cookingProcedure / contest chưa bắt đầu [CON-ENTRY-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Recipe thiếu cookingProcedure / contest chưa bắt đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có StartDate > fixed UTC now. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Recipe thiếu cookingProcedure': {"title":"QA entry","ingredients":"tomato","cookingProcedure":"","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa bắt đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA entry","ingredients":"tomato","cookingProcedure":"","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 có StartDate > fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi POST /api/contests/3001/entries ('Recipe thiếu cookingProcedure') khi 'contest chưa bắt đầu': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 79. CON-ENTRY-0079 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Recipe thiếu cookingProcedure / contest hết hạn [CON-ENTRY-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0079 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Recipe thiếu cookingProcedure / contest hết hạn [CON-ENTRY-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Recipe thiếu cookingProcedure / contest hết hạn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate < fixed UTC now. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Recipe thiếu cookingProcedure': {"title":"QA entry","ingredients":"tomato","cookingProcedure":"","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest hết hạn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA entry","ingredients":"tomato","cookingProcedure":"","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 có EndDate < fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi POST /api/contests/3001/entries ('Recipe thiếu cookingProcedure') khi 'contest hết hạn': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 80. CON-ENTRY-0080 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Recipe thiếu cookingProcedure / contest đã công bố winner [CON-ENTRY-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0080 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Recipe thiếu cookingProcedure / contest đã công bố winner [CON-ENTRY-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Recipe thiếu cookingProcedure / contest đã công bố winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đã có entry IsWinner=true. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Recipe thiếu cookingProcedure': {"title":"QA entry","ingredients":"tomato","cookingProcedure":"","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã công bố winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA entry","ingredients":"tomato","cookingProcedure":"","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 đã có entry IsWinner=true. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi POST /api/contests/3001/entries ('Recipe thiếu cookingProcedure') khi 'contest đã công bố winner': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 81. CON-ENTRY-0081 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Tiêu đề vượt 200 ký tự / Recipe contest đang mở [CON-ENTRY-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0081 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Tiêu đề vượt 200 ký tự / Recipe contest đang mở [CON-ENTRY-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Tiêu đề vượt 200 ký tự / Recipe contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Tiêu đề vượt 200 ký tự': title=repeat("A",201) kèm nội dung phù hợp. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Recipe contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: title=repeat("A",201) kèm nội dung phù hợp. Fixture/precondition: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi 'Tiêu đề vượt 200 ký tự' vào 'Recipe contest đang mở': bị từ chối HTTP 400 Bad Request do vi phạm validation dữ liệu bài dự thi; bảng ContestEntries giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 82. CON-ENTRY-0082 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Tiêu đề vượt 200 ký tự / Tip contest đang mở [CON-ENTRY-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0082 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Tiêu đề vượt 200 ký tự / Tip contest đang mở [CON-ENTRY-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Tiêu đề vượt 200 ký tự / Tip contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Tiêu đề vượt 200 ký tự': title=repeat("A",201) kèm nội dung phù hợp. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Tip contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: title=repeat("A",201) kèm nội dung phù hợp. Fixture/precondition: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi 'Tiêu đề vượt 200 ký tự' vào 'Tip contest đang mở': bị từ chối HTTP 400 Bad Request do vi phạm validation dữ liệu bài dự thi; bảng ContestEntries giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 83. CON-ENTRY-0083 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Tiêu đề vượt 200 ký tự / contest chưa bắt đầu [CON-ENTRY-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0083 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Tiêu đề vượt 200 ký tự / contest chưa bắt đầu [CON-ENTRY-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Tiêu đề vượt 200 ký tự / contest chưa bắt đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có StartDate > fixed UTC now. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Tiêu đề vượt 200 ký tự': title=repeat("A",201) kèm nội dung phù hợp. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa bắt đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: title=repeat("A",201) kèm nội dung phù hợp. Fixture/precondition: ContestId=3001 có StartDate > fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi POST /api/contests/3001/entries ('Tiêu đề vượt 200 ký tự') khi 'contest chưa bắt đầu': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 84. CON-ENTRY-0084 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Tiêu đề vượt 200 ký tự / contest hết hạn [CON-ENTRY-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0084 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Tiêu đề vượt 200 ký tự / contest hết hạn [CON-ENTRY-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Tiêu đề vượt 200 ký tự / contest hết hạn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate < fixed UTC now. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Tiêu đề vượt 200 ký tự': title=repeat("A",201) kèm nội dung phù hợp. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest hết hạn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: title=repeat("A",201) kèm nội dung phù hợp. Fixture/precondition: ContestId=3001 có EndDate < fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi POST /api/contests/3001/entries ('Tiêu đề vượt 200 ký tự') khi 'contest hết hạn': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 85. CON-ENTRY-0085 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Tiêu đề vượt 200 ký tự / contest đã công bố winner [CON-ENTRY-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0085 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Tiêu đề vượt 200 ký tự / contest đã công bố winner [CON-ENTRY-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Tiêu đề vượt 200 ký tự / contest đã công bố winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đã có entry IsWinner=true. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Tiêu đề vượt 200 ký tự': title=repeat("A",201) kèm nội dung phù hợp. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã công bố winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: title=repeat("A",201) kèm nội dung phù hợp. Fixture/precondition: ContestId=3001 đã có entry IsWinner=true. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi POST /api/contests/3001/entries ('Tiêu đề vượt 200 ký tự') khi 'contest đã công bố winner': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 86. CON-ENTRY-0086 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Gửi kèm guestName/guestEmail khác danh tính trong body / Recipe contest đang mở [CON-ENTRY-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0086 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Gửi kèm guestName/guestEmail khác danh tính trong body / Recipe contest đang mở [CON-ENTRY-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Gửi kèm guestName/guestEmail khác danh tính trong body / Recipe contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Gửi kèm guestName/guestEmail khác danh tính trong body': {"title":"QA entry","ingredients":"beef","cookingProcedure":"grill","tipContent":"rest meat","guestName":"Spoof Name","guestEmail":"spoof@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Recipe contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA entry","ingredients":"beef","cookingProcedure":"grill","tipContent":"rest meat","guestName":"Spoof Name","guestEmail":"spoof@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn nộp 'Gửi kèm guestName/guestEmail khác danh tính trong body' vào 'Recipe contest đang mở': trả HTTP 201 Created, lấy UserId/danh tính trực tiếp từ JWT claims của Member còn hạn (không bị ghi đè bởi guestName/guestEmail trong body), dữ liệu HTML/script (nếu có) giữ dạng text thuần an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 87. CON-ENTRY-0087 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Gửi kèm guestName/guestEmail khác danh tính trong body / Tip contest đang mở [CON-ENTRY-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0087 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Gửi kèm guestName/guestEmail khác danh tính trong body / Tip contest đang mở [CON-ENTRY-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Gửi kèm guestName/guestEmail khác danh tính trong body / Tip contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Gửi kèm guestName/guestEmail khác danh tính trong body': {"title":"QA entry","ingredients":"beef","cookingProcedure":"grill","tipContent":"rest meat","guestName":"Spoof Name","guestEmail":"spoof@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Tip contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA entry","ingredients":"beef","cookingProcedure":"grill","tipContent":"rest meat","guestName":"Spoof Name","guestEmail":"spoof@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn nộp 'Gửi kèm guestName/guestEmail khác danh tính trong body' vào 'Tip contest đang mở': trả HTTP 201 Created, lấy UserId/danh tính trực tiếp từ JWT claims của Member còn hạn (không bị ghi đè bởi guestName/guestEmail trong body), dữ liệu HTML/script (nếu có) giữ dạng text thuần an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 88. CON-ENTRY-0088 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Gửi kèm guestName/guestEmail khác danh tính trong body / contest chưa bắt đầu [CON-ENTRY-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0088 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Gửi kèm guestName/guestEmail khác danh tính trong body / contest chưa bắt đầu [CON-ENTRY-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Gửi kèm guestName/guestEmail khác danh tính trong body / contest chưa bắt đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có StartDate > fixed UTC now. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Gửi kèm guestName/guestEmail khác danh tính trong body': {"title":"QA entry","ingredients":"beef","cookingProcedure":"grill","tipContent":"rest meat","guestName":"Spoof Name","guestEmail":"spoof@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa bắt đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA entry","ingredients":"beef","cookingProcedure":"grill","tipContent":"rest meat","guestName":"Spoof Name","guestEmail":"spoof@example.test"}. Fixture/precondition: ContestId=3001 có StartDate > fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi POST /api/contests/3001/entries ('Gửi kèm guestName/guestEmail khác danh tính trong body') khi 'contest chưa bắt đầu': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 89. CON-ENTRY-0089 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Gửi kèm guestName/guestEmail khác danh tính trong body / contest hết hạn [CON-ENTRY-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0089 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Gửi kèm guestName/guestEmail khác danh tính trong body / contest hết hạn [CON-ENTRY-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Gửi kèm guestName/guestEmail khác danh tính trong body / contest hết hạn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate < fixed UTC now. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Gửi kèm guestName/guestEmail khác danh tính trong body': {"title":"QA entry","ingredients":"beef","cookingProcedure":"grill","tipContent":"rest meat","guestName":"Spoof Name","guestEmail":"spoof@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest hết hạn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA entry","ingredients":"beef","cookingProcedure":"grill","tipContent":"rest meat","guestName":"Spoof Name","guestEmail":"spoof@example.test"}. Fixture/precondition: ContestId=3001 có EndDate < fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi POST /api/contests/3001/entries ('Gửi kèm guestName/guestEmail khác danh tính trong body') khi 'contest hết hạn': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 90. CON-ENTRY-0090 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Gửi kèm guestName/guestEmail khác danh tính trong body / contest đã công bố winner [CON-ENTRY-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0090 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Gửi kèm guestName/guestEmail khác danh tính trong body / contest đã công bố winner [CON-ENTRY-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Gửi kèm guestName/guestEmail khác danh tính trong body / contest đã công bố winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đã có entry IsWinner=true. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Gửi kèm guestName/guestEmail khác danh tính trong body': {"title":"QA entry","ingredients":"beef","cookingProcedure":"grill","tipContent":"rest meat","guestName":"Spoof Name","guestEmail":"spoof@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã công bố winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA entry","ingredients":"beef","cookingProcedure":"grill","tipContent":"rest meat","guestName":"Spoof Name","guestEmail":"spoof@example.test"}. Fixture/precondition: ContestId=3001 đã có entry IsWinner=true. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi POST /api/contests/3001/entries ('Gửi kèm guestName/guestEmail khác danh tính trong body') khi 'contest đã công bố winner': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 91. CON-ENTRY-0091 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Payload chứa chuỗi HTML/script sentinel / Recipe contest đang mở [CON-ENTRY-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0091 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Payload chứa chuỗi HTML/script sentinel / Recipe contest đang mở [CON-ENTRY-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Payload chứa chuỗi HTML/script sentinel / Recipe contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Payload chứa chuỗi HTML/script sentinel': {"title":"<script>alert(1)</script>","ingredients":"flour","cookingProcedure":"mix","tipContent":"sift flour","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Recipe contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"<script>alert(1)</script>","ingredients":"flour","cookingProcedure":"mix","tipContent":"sift flour","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn nộp 'Payload chứa chuỗi HTML/script sentinel' vào 'Recipe contest đang mở': trả HTTP 201 Created, lấy UserId/danh tính trực tiếp từ JWT claims của Member còn hạn (không bị ghi đè bởi guestName/guestEmail trong body), dữ liệu HTML/script (nếu có) giữ dạng text thuần an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 92. CON-ENTRY-0092 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Payload chứa chuỗi HTML/script sentinel / Tip contest đang mở [CON-ENTRY-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0092 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Payload chứa chuỗi HTML/script sentinel / Tip contest đang mở [CON-ENTRY-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Payload chứa chuỗi HTML/script sentinel / Tip contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Payload chứa chuỗi HTML/script sentinel': {"title":"<script>alert(1)</script>","ingredients":"flour","cookingProcedure":"mix","tipContent":"sift flour","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Tip contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"<script>alert(1)</script>","ingredients":"flour","cookingProcedure":"mix","tipContent":"sift flour","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn nộp 'Payload chứa chuỗi HTML/script sentinel' vào 'Tip contest đang mở': trả HTTP 201 Created, lấy UserId/danh tính trực tiếp từ JWT claims của Member còn hạn (không bị ghi đè bởi guestName/guestEmail trong body), dữ liệu HTML/script (nếu có) giữ dạng text thuần an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 93. CON-ENTRY-0093 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Payload chứa chuỗi HTML/script sentinel / contest chưa bắt đầu [CON-ENTRY-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0093 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Payload chứa chuỗi HTML/script sentinel / contest chưa bắt đầu [CON-ENTRY-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Payload chứa chuỗi HTML/script sentinel / contest chưa bắt đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có StartDate > fixed UTC now. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Payload chứa chuỗi HTML/script sentinel': {"title":"<script>alert(1)</script>","ingredients":"flour","cookingProcedure":"mix","tipContent":"sift flour","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa bắt đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"<script>alert(1)</script>","ingredients":"flour","cookingProcedure":"mix","tipContent":"sift flour","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 có StartDate > fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi POST /api/contests/3001/entries ('Payload chứa chuỗi HTML/script sentinel') khi 'contest chưa bắt đầu': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 94. CON-ENTRY-0094 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Payload chứa chuỗi HTML/script sentinel / contest hết hạn [CON-ENTRY-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0094 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Payload chứa chuỗi HTML/script sentinel / contest hết hạn [CON-ENTRY-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Payload chứa chuỗi HTML/script sentinel / contest hết hạn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate < fixed UTC now. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Payload chứa chuỗi HTML/script sentinel': {"title":"<script>alert(1)</script>","ingredients":"flour","cookingProcedure":"mix","tipContent":"sift flour","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest hết hạn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"<script>alert(1)</script>","ingredients":"flour","cookingProcedure":"mix","tipContent":"sift flour","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 có EndDate < fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi POST /api/contests/3001/entries ('Payload chứa chuỗi HTML/script sentinel') khi 'contest hết hạn': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 95. CON-ENTRY-0095 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Payload chứa chuỗi HTML/script sentinel / contest đã công bố winner [CON-ENTRY-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0095 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Payload chứa chuỗi HTML/script sentinel / contest đã công bố winner [CON-ENTRY-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Payload chứa chuỗi HTML/script sentinel / contest đã công bố winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đã có entry IsWinner=true. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Payload chứa chuỗi HTML/script sentinel': {"title":"<script>alert(1)</script>","ingredients":"flour","cookingProcedure":"mix","tipContent":"sift flour","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã công bố winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"<script>alert(1)</script>","ingredients":"flour","cookingProcedure":"mix","tipContent":"sift flour","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 đã có entry IsWinner=true. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi POST /api/contests/3001/entries ('Payload chứa chuỗi HTML/script sentinel') khi 'contest đã công bố winner': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 96. CON-ENTRY-0096 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / Recipe contest đang mở [CON-ENTRY-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0096 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / Recipe contest đang mở [CON-ENTRY-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / Recipe contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù)': gửi Ingredients/CookingProcedure vào contest TIP hoặc chỉ gửi TipContent vào contest RECIPE. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Recipe contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: gửi Ingredients/CookingProcedure vào contest TIP hoặc chỉ gửi TipContent vào contest RECIPE. Fixture/precondition: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi 'Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù)' vào 'Recipe contest đang mở': bị từ chối HTTP 400 Bad Request do vi phạm validation dữ liệu bài dự thi; bảng ContestEntries giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 97. CON-ENTRY-0097 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / Tip contest đang mở [CON-ENTRY-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0097 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / Tip contest đang mở [CON-ENTRY-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / Tip contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù)': gửi Ingredients/CookingProcedure vào contest TIP hoặc chỉ gửi TipContent vào contest RECIPE. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Tip contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: gửi Ingredients/CookingProcedure vào contest TIP hoặc chỉ gửi TipContent vào contest RECIPE. Fixture/precondition: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi 'Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù)' vào 'Tip contest đang mở': bị từ chối HTTP 400 Bad Request do vi phạm validation dữ liệu bài dự thi; bảng ContestEntries giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 98. CON-ENTRY-0098 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / contest chưa bắt đầu [CON-ENTRY-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0098 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / contest chưa bắt đầu [CON-ENTRY-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / contest chưa bắt đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có StartDate > fixed UTC now. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù)': gửi Ingredients/CookingProcedure vào contest TIP hoặc chỉ gửi TipContent vào contest RECIPE. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa bắt đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: gửi Ingredients/CookingProcedure vào contest TIP hoặc chỉ gửi TipContent vào contest RECIPE. Fixture/precondition: ContestId=3001 có StartDate > fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi POST /api/contests/3001/entries ('Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù)') khi 'contest chưa bắt đầu': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 99. CON-ENTRY-0099 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / contest hết hạn [CON-ENTRY-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0099 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / contest hết hạn [CON-ENTRY-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / contest hết hạn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate < fixed UTC now. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù)': gửi Ingredients/CookingProcedure vào contest TIP hoặc chỉ gửi TipContent vào contest RECIPE. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest hết hạn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: gửi Ingredients/CookingProcedure vào contest TIP hoặc chỉ gửi TipContent vào contest RECIPE. Fixture/precondition: ContestId=3001 có EndDate < fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi POST /api/contests/3001/entries ('Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù)') khi 'contest hết hạn': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 100. CON-ENTRY-0100 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / contest đã công bố winner [CON-ENTRY-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0100 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / contest đã công bố winner [CON-ENTRY-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / contest đã công bố winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đã có entry IsWinner=true. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù)': gửi Ingredients/CookingProcedure vào contest TIP hoặc chỉ gửi TipContent vào contest RECIPE. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã công bố winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: gửi Ingredients/CookingProcedure vào contest TIP hoặc chỉ gửi TipContent vào contest RECIPE. Fixture/precondition: ContestId=3001 đã có entry IsWinner=true. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi POST /api/contests/3001/entries ('Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù)') khi 'contest đã công bố winner': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 101. CON-ENTRY-0101 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Email liên hệ chữ hoa & khoảng trắng biên / Recipe contest đang mở [CON-ENTRY-0101]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 101 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0101 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Email liên hệ chữ hoa & khoảng trắng biên / Recipe contest đang mở [CON-ENTRY-0101] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Email liên hệ chữ hoa & khoảng trắng biên / Recipe contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Email liên hệ chữ hoa & khoảng trắng biên': {"title":"QA Normalized","ingredients":"salt","cookingProcedure":"boil","tipContent":"season early","guestName":"  An Nguyen  ","guestEmail":"  AN.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Recipe contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA Normalized","ingredients":"salt","cookingProcedure":"boil","tipContent":"season early","guestName":"  An Nguyen  ","guestEmail":"  AN.QA@EXAMPLE.TEST  "}. Fixture/precondition: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn nộp 'Email liên hệ chữ hoa & khoảng trắng biên' vào 'Recipe contest đang mở': trả HTTP 201 Created, lấy UserId/danh tính trực tiếp từ JWT claims của Member còn hạn (không bị ghi đè bởi guestName/guestEmail trong body), dữ liệu HTML/script (nếu có) giữ dạng text thuần an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 102. CON-ENTRY-0102 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Email liên hệ chữ hoa & khoảng trắng biên / Tip contest đang mở [CON-ENTRY-0102]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 102 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0102 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Email liên hệ chữ hoa & khoảng trắng biên / Tip contest đang mở [CON-ENTRY-0102] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Email liên hệ chữ hoa & khoảng trắng biên / Tip contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Email liên hệ chữ hoa & khoảng trắng biên': {"title":"QA Normalized","ingredients":"salt","cookingProcedure":"boil","tipContent":"season early","guestName":"  An Nguyen  ","guestEmail":"  AN.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Tip contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA Normalized","ingredients":"salt","cookingProcedure":"boil","tipContent":"season early","guestName":"  An Nguyen  ","guestEmail":"  AN.QA@EXAMPLE.TEST  "}. Fixture/precondition: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn nộp 'Email liên hệ chữ hoa & khoảng trắng biên' vào 'Tip contest đang mở': trả HTTP 201 Created, lấy UserId/danh tính trực tiếp từ JWT claims của Member còn hạn (không bị ghi đè bởi guestName/guestEmail trong body), dữ liệu HTML/script (nếu có) giữ dạng text thuần an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 103. CON-ENTRY-0103 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Email liên hệ chữ hoa & khoảng trắng biên / contest chưa bắt đầu [CON-ENTRY-0103]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 103 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0103 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Email liên hệ chữ hoa & khoảng trắng biên / contest chưa bắt đầu [CON-ENTRY-0103] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Email liên hệ chữ hoa & khoảng trắng biên / contest chưa bắt đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có StartDate > fixed UTC now. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Email liên hệ chữ hoa & khoảng trắng biên': {"title":"QA Normalized","ingredients":"salt","cookingProcedure":"boil","tipContent":"season early","guestName":"  An Nguyen  ","guestEmail":"  AN.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa bắt đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA Normalized","ingredients":"salt","cookingProcedure":"boil","tipContent":"season early","guestName":"  An Nguyen  ","guestEmail":"  AN.QA@EXAMPLE.TEST  "}. Fixture/precondition: ContestId=3001 có StartDate > fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi POST /api/contests/3001/entries ('Email liên hệ chữ hoa & khoảng trắng biên') khi 'contest chưa bắt đầu': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 104. CON-ENTRY-0104 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Email liên hệ chữ hoa & khoảng trắng biên / contest hết hạn [CON-ENTRY-0104]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 104 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0104 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Email liên hệ chữ hoa & khoảng trắng biên / contest hết hạn [CON-ENTRY-0104] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Email liên hệ chữ hoa & khoảng trắng biên / contest hết hạn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate < fixed UTC now. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Email liên hệ chữ hoa & khoảng trắng biên': {"title":"QA Normalized","ingredients":"salt","cookingProcedure":"boil","tipContent":"season early","guestName":"  An Nguyen  ","guestEmail":"  AN.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest hết hạn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA Normalized","ingredients":"salt","cookingProcedure":"boil","tipContent":"season early","guestName":"  An Nguyen  ","guestEmail":"  AN.QA@EXAMPLE.TEST  "}. Fixture/precondition: ContestId=3001 có EndDate < fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi POST /api/contests/3001/entries ('Email liên hệ chữ hoa & khoảng trắng biên') khi 'contest hết hạn': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 105. CON-ENTRY-0105 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Email liên hệ chữ hoa & khoảng trắng biên / contest đã công bố winner [CON-ENTRY-0105]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 105 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0105 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Email liên hệ chữ hoa & khoảng trắng biên / contest đã công bố winner [CON-ENTRY-0105] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Email liên hệ chữ hoa & khoảng trắng biên / contest đã công bố winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đã có entry IsWinner=true. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Email liên hệ chữ hoa & khoảng trắng biên': {"title":"QA Normalized","ingredients":"salt","cookingProcedure":"boil","tipContent":"season early","guestName":"  An Nguyen  ","guestEmail":"  AN.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã công bố winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA Normalized","ingredients":"salt","cookingProcedure":"boil","tipContent":"season early","guestName":"  An Nguyen  ","guestEmail":"  AN.QA@EXAMPLE.TEST  "}. Fixture/precondition: ContestId=3001 đã có entry IsWinner=true. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi POST /api/contests/3001/entries ('Email liên hệ chữ hoa & khoảng trắng biên') khi 'contest đã công bố winner': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 106. CON-ENTRY-0106 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / Recipe contest đang mở [CON-ENTRY-0106]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 106 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0106 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / Recipe contest đang mở [CON-ENTRY-0106] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / Recipe contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Bài dự thi tối thiểu chỉ có title & tipContent ngắn': {"title":"A","tipContent":"B","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Recipe contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"A","tipContent":"B","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi bài chỉ có tipContent ('Bài dự thi tối thiểu chỉ có title & tipContent ngắn') vào Recipe contest đang mở: trả HTTP 400 Bad Request do thiếu ingredients/cookingProcedure; không tạo entry. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 107. CON-ENTRY-0107 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / Tip contest đang mở [CON-ENTRY-0107]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 107 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0107 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / Tip contest đang mở [CON-ENTRY-0107] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / Tip contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Bài dự thi tối thiểu chỉ có title & tipContent ngắn': {"title":"A","tipContent":"B","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Tip contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"A","tipContent":"B","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn nộp 'Bài dự thi tối thiểu chỉ có title & tipContent ngắn' vào 'Tip contest đang mở': trả HTTP 201 Created, lấy UserId/danh tính trực tiếp từ JWT claims của Member còn hạn (không bị ghi đè bởi guestName/guestEmail trong body), dữ liệu HTML/script (nếu có) giữ dạng text thuần an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 108. CON-ENTRY-0108 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / contest chưa bắt đầu [CON-ENTRY-0108]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 108 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0108 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / contest chưa bắt đầu [CON-ENTRY-0108] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / contest chưa bắt đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có StartDate > fixed UTC now. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Bài dự thi tối thiểu chỉ có title & tipContent ngắn': {"title":"A","tipContent":"B","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa bắt đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"A","tipContent":"B","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 có StartDate > fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi POST /api/contests/3001/entries ('Bài dự thi tối thiểu chỉ có title & tipContent ngắn') khi 'contest chưa bắt đầu': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 109. CON-ENTRY-0109 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / contest hết hạn [CON-ENTRY-0109]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 109 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0109 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / contest hết hạn [CON-ENTRY-0109] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / contest hết hạn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate < fixed UTC now. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Bài dự thi tối thiểu chỉ có title & tipContent ngắn': {"title":"A","tipContent":"B","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest hết hạn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"A","tipContent":"B","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 có EndDate < fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi POST /api/contests/3001/entries ('Bài dự thi tối thiểu chỉ có title & tipContent ngắn') khi 'contest hết hạn': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 110. CON-ENTRY-0110 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / contest đã công bố winner [CON-ENTRY-0110]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 110 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0110 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / contest đã công bố winner [CON-ENTRY-0110] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / contest đã công bố winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đã có entry IsWinner=true. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Bài dự thi tối thiểu chỉ có title & tipContent ngắn': {"title":"A","tipContent":"B","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã công bố winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"A","tipContent":"B","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 đã có entry IsWinner=true. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi POST /api/contests/3001/entries ('Bài dự thi tối thiểu chỉ có title & tipContent ngắn') khi 'contest đã công bố winner': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 111. CON-ENTRY-0111 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Bỏ trống tiêu đề (title rỗng) / Recipe contest đang mở [CON-ENTRY-0111]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 111 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0111 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Bỏ trống tiêu đề (title rỗng) / Recipe contest đang mở [CON-ENTRY-0111] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Bỏ trống tiêu đề (title rỗng) / Recipe contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Bỏ trống tiêu đề (title rỗng)': {"title":"   ","ingredients":"tomato","cookingProcedure":"bake","tipContent":"tip","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Recipe contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"   ","ingredients":"tomato","cookingProcedure":"bake","tipContent":"tip","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi 'Bỏ trống tiêu đề (title rỗng)' vào 'Recipe contest đang mở': bị từ chối HTTP 400 Bad Request do vi phạm validation dữ liệu bài dự thi; bảng ContestEntries giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 112. CON-ENTRY-0112 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Bỏ trống tiêu đề (title rỗng) / Tip contest đang mở [CON-ENTRY-0112]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 112 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0112 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Bỏ trống tiêu đề (title rỗng) / Tip contest đang mở [CON-ENTRY-0112] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Bỏ trống tiêu đề (title rỗng) / Tip contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Bỏ trống tiêu đề (title rỗng)': {"title":"   ","ingredients":"tomato","cookingProcedure":"bake","tipContent":"tip","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Tip contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"   ","ingredients":"tomato","cookingProcedure":"bake","tipContent":"tip","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi 'Bỏ trống tiêu đề (title rỗng)' vào 'Tip contest đang mở': bị từ chối HTTP 400 Bad Request do vi phạm validation dữ liệu bài dự thi; bảng ContestEntries giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 113. CON-ENTRY-0113 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Bỏ trống tiêu đề (title rỗng) / contest chưa bắt đầu [CON-ENTRY-0113]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 113 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0113 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Bỏ trống tiêu đề (title rỗng) / contest chưa bắt đầu [CON-ENTRY-0113] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Bỏ trống tiêu đề (title rỗng) / contest chưa bắt đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có StartDate > fixed UTC now. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Bỏ trống tiêu đề (title rỗng)': {"title":"   ","ingredients":"tomato","cookingProcedure":"bake","tipContent":"tip","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa bắt đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"   ","ingredients":"tomato","cookingProcedure":"bake","tipContent":"tip","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 có StartDate > fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi POST /api/contests/3001/entries ('Bỏ trống tiêu đề (title rỗng)') khi 'contest chưa bắt đầu': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 114. CON-ENTRY-0114 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Bỏ trống tiêu đề (title rỗng) / contest hết hạn [CON-ENTRY-0114]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 114 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0114 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Bỏ trống tiêu đề (title rỗng) / contest hết hạn [CON-ENTRY-0114] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Bỏ trống tiêu đề (title rỗng) / contest hết hạn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate < fixed UTC now. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Bỏ trống tiêu đề (title rỗng)': {"title":"   ","ingredients":"tomato","cookingProcedure":"bake","tipContent":"tip","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest hết hạn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"   ","ingredients":"tomato","cookingProcedure":"bake","tipContent":"tip","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 có EndDate < fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi POST /api/contests/3001/entries ('Bỏ trống tiêu đề (title rỗng)') khi 'contest hết hạn': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 115. CON-ENTRY-0115 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Bỏ trống tiêu đề (title rỗng) / contest đã công bố winner [CON-ENTRY-0115]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 115 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0115 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Bỏ trống tiêu đề (title rỗng) / contest đã công bố winner [CON-ENTRY-0115] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Bỏ trống tiêu đề (title rỗng) / contest đã công bố winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đã có entry IsWinner=true. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Bỏ trống tiêu đề (title rỗng)': {"title":"   ","ingredients":"tomato","cookingProcedure":"bake","tipContent":"tip","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã công bố winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"   ","ingredients":"tomato","cookingProcedure":"bake","tipContent":"tip","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 đã có entry IsWinner=true. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi POST /api/contests/3001/entries ('Bỏ trống tiêu đề (title rỗng)') khi 'contest đã công bố winner': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 116. CON-ENTRY-0116 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Không truyền guestName và guestEmail (null) kèm Recipe fields / Recipe contest đang mở [CON-ENTRY-0116]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 116 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0116 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Không truyền guestName và guestEmail (null) kèm Recipe fields / Recipe contest đang mở [CON-ENTRY-0116] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Không truyền guestName và guestEmail (null) kèm Recipe fields / Recipe contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Không truyền guestName và guestEmail (null) kèm Recipe fields': {"title":"QA Auth Recipe","ingredients":"butter","cookingProcedure":"sear","guestName":null,"guestEmail":null}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Recipe contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA Auth Recipe","ingredients":"butter","cookingProcedure":"sear","guestName":null,"guestEmail":null}. Fixture/precondition: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn (đã xác thực JWT) gửi guestName=null, guestEmail=null kèm Recipe fields vào Recipe contest đang mở: trả HTTP 201 Created và gắn bài dự thi theo UserId từ JWT claims. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 117. CON-ENTRY-0117 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Không truyền guestName và guestEmail (null) kèm Recipe fields / Tip contest đang mở [CON-ENTRY-0117]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 117 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0117 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Không truyền guestName và guestEmail (null) kèm Recipe fields / Tip contest đang mở [CON-ENTRY-0117] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Không truyền guestName và guestEmail (null) kèm Recipe fields / Tip contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Không truyền guestName và guestEmail (null) kèm Recipe fields': {"title":"QA Auth Recipe","ingredients":"butter","cookingProcedure":"sear","guestName":null,"guestEmail":null}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Tip contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA Auth Recipe","ingredients":"butter","cookingProcedure":"sear","guestName":null,"guestEmail":null}. Fixture/precondition: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi bài chỉ có Recipe fields vào Tip contest đang mở: bị từ chối HTTP 400 Bad Request (thiếu tipContent); không tạo entry. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 118. CON-ENTRY-0118 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Không truyền guestName và guestEmail (null) kèm Recipe fields / contest chưa bắt đầu [CON-ENTRY-0118]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 118 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0118 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Không truyền guestName và guestEmail (null) kèm Recipe fields / contest chưa bắt đầu [CON-ENTRY-0118] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Không truyền guestName và guestEmail (null) kèm Recipe fields / contest chưa bắt đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có StartDate > fixed UTC now. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Không truyền guestName và guestEmail (null) kèm Recipe fields': {"title":"QA Auth Recipe","ingredients":"butter","cookingProcedure":"sear","guestName":null,"guestEmail":null}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa bắt đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA Auth Recipe","ingredients":"butter","cookingProcedure":"sear","guestName":null,"guestEmail":null}. Fixture/precondition: ContestId=3001 có StartDate > fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi POST /api/contests/3001/entries ('Không truyền guestName và guestEmail (null) kèm Recipe fields') khi 'contest chưa bắt đầu': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 119. CON-ENTRY-0119 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Không truyền guestName và guestEmail (null) kèm Recipe fields / contest hết hạn [CON-ENTRY-0119]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 119 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0119 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Không truyền guestName và guestEmail (null) kèm Recipe fields / contest hết hạn [CON-ENTRY-0119] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Không truyền guestName và guestEmail (null) kèm Recipe fields / contest hết hạn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate < fixed UTC now. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Không truyền guestName và guestEmail (null) kèm Recipe fields': {"title":"QA Auth Recipe","ingredients":"butter","cookingProcedure":"sear","guestName":null,"guestEmail":null}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest hết hạn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA Auth Recipe","ingredients":"butter","cookingProcedure":"sear","guestName":null,"guestEmail":null}. Fixture/precondition: ContestId=3001 có EndDate < fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi POST /api/contests/3001/entries ('Không truyền guestName và guestEmail (null) kèm Recipe fields') khi 'contest hết hạn': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 120. CON-ENTRY-0120 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Không truyền guestName và guestEmail (null) kèm Recipe fields / contest đã công bố winner [CON-ENTRY-0120]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 120 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0120 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Member còn hạn / Không truyền guestName và guestEmail (null) kèm Recipe fields / contest đã công bố winner [CON-ENTRY-0120] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Member còn hạn / Không truyền guestName và guestEmail (null) kèm Recipe fields / contest đã công bố winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đã có entry IsWinner=true. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Không truyền guestName và guestEmail (null) kèm Recipe fields': {"title":"QA Auth Recipe","ingredients":"butter","cookingProcedure":"sear","guestName":null,"guestEmail":null}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã công bố winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"title":"QA Auth Recipe","ingredients":"butter","cookingProcedure":"sear","guestName":null,"guestEmail":null}. Fixture/precondition: ContestId=3001 đã có entry IsWinner=true. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi POST /api/contests/3001/entries ('Không truyền guestName và guestEmail (null) kèm Recipe fields') khi 'contest đã công bố winner': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 121. CON-ENTRY-0121 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Recipe đầy đủ / Recipe contest đang mở [CON-ENTRY-0121]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 121 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0121 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Recipe đầy đủ / Recipe contest đang mở [CON-ENTRY-0121] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Recipe đầy đủ / Recipe contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Recipe đầy đủ': {"title":"QA recipe entry","ingredients":"tomato 2 pcs","cookingProcedure":"Bake 20 minutes","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Recipe contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA recipe entry","ingredients":"tomato 2 pcs","cookingProcedure":"Bake 20 minutes","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin nộp 'Recipe đầy đủ' vào 'Recipe contest đang mở': trả HTTP 201 Created, lấy UserId/danh tính trực tiếp từ JWT claims của Admin (không bị ghi đè bởi guestName/guestEmail trong body), dữ liệu HTML/script (nếu có) giữ dạng text thuần an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 122. CON-ENTRY-0122 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Recipe đầy đủ / Tip contest đang mở [CON-ENTRY-0122]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 122 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0122 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Recipe đầy đủ / Tip contest đang mở [CON-ENTRY-0122] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Recipe đầy đủ / Tip contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Recipe đầy đủ': {"title":"QA recipe entry","ingredients":"tomato 2 pcs","cookingProcedure":"Bake 20 minutes","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Tip contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA recipe entry","ingredients":"tomato 2 pcs","cookingProcedure":"Bake 20 minutes","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi bài chỉ có ingredients/cookingProcedure vào Tip contest đang mở: trả HTTP 400 Bad Request do thiếu tipContent; không tạo entry. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 123. CON-ENTRY-0123 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Recipe đầy đủ / contest chưa bắt đầu [CON-ENTRY-0123]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 123 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0123 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Recipe đầy đủ / contest chưa bắt đầu [CON-ENTRY-0123] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Recipe đầy đủ / contest chưa bắt đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có StartDate > fixed UTC now. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Recipe đầy đủ': {"title":"QA recipe entry","ingredients":"tomato 2 pcs","cookingProcedure":"Bake 20 minutes","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa bắt đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA recipe entry","ingredients":"tomato 2 pcs","cookingProcedure":"Bake 20 minutes","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 có StartDate > fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi POST /api/contests/3001/entries ('Recipe đầy đủ') khi 'contest chưa bắt đầu': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 124. CON-ENTRY-0124 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Recipe đầy đủ / contest hết hạn [CON-ENTRY-0124]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 124 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0124 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Recipe đầy đủ / contest hết hạn [CON-ENTRY-0124] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Recipe đầy đủ / contest hết hạn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate < fixed UTC now. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Recipe đầy đủ': {"title":"QA recipe entry","ingredients":"tomato 2 pcs","cookingProcedure":"Bake 20 minutes","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest hết hạn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA recipe entry","ingredients":"tomato 2 pcs","cookingProcedure":"Bake 20 minutes","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 có EndDate < fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi POST /api/contests/3001/entries ('Recipe đầy đủ') khi 'contest hết hạn': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 125. CON-ENTRY-0125 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Recipe đầy đủ / contest đã công bố winner [CON-ENTRY-0125]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 125 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0125 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Recipe đầy đủ / contest đã công bố winner [CON-ENTRY-0125] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Recipe đầy đủ / contest đã công bố winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đã có entry IsWinner=true. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Recipe đầy đủ': {"title":"QA recipe entry","ingredients":"tomato 2 pcs","cookingProcedure":"Bake 20 minutes","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã công bố winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA recipe entry","ingredients":"tomato 2 pcs","cookingProcedure":"Bake 20 minutes","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 đã có entry IsWinner=true. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi POST /api/contests/3001/entries ('Recipe đầy đủ') khi 'contest đã công bố winner': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 126. CON-ENTRY-0126 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Tip đầy đủ / Recipe contest đang mở [CON-ENTRY-0126]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 126 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0126 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Tip đầy đủ / Recipe contest đang mở [CON-ENTRY-0126] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Tip đầy đủ / Recipe contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Tip đầy đủ': {"title":"QA tip entry","tipContent":"Cool the pan before cleaning","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Recipe contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA tip entry","tipContent":"Cool the pan before cleaning","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi bài chỉ có tipContent ('Tip đầy đủ') vào Recipe contest đang mở: trả HTTP 400 Bad Request do thiếu ingredients/cookingProcedure; không tạo entry. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 127. CON-ENTRY-0127 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Tip đầy đủ / Tip contest đang mở [CON-ENTRY-0127]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 127 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0127 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Tip đầy đủ / Tip contest đang mở [CON-ENTRY-0127] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Tip đầy đủ / Tip contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Tip đầy đủ': {"title":"QA tip entry","tipContent":"Cool the pan before cleaning","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Tip contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA tip entry","tipContent":"Cool the pan before cleaning","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin nộp 'Tip đầy đủ' vào 'Tip contest đang mở': trả HTTP 201 Created, lấy UserId/danh tính trực tiếp từ JWT claims của Admin (không bị ghi đè bởi guestName/guestEmail trong body), dữ liệu HTML/script (nếu có) giữ dạng text thuần an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 128. CON-ENTRY-0128 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Tip đầy đủ / contest chưa bắt đầu [CON-ENTRY-0128]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 128 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0128 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Tip đầy đủ / contest chưa bắt đầu [CON-ENTRY-0128] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Tip đầy đủ / contest chưa bắt đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có StartDate > fixed UTC now. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Tip đầy đủ': {"title":"QA tip entry","tipContent":"Cool the pan before cleaning","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa bắt đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA tip entry","tipContent":"Cool the pan before cleaning","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 có StartDate > fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi POST /api/contests/3001/entries ('Tip đầy đủ') khi 'contest chưa bắt đầu': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 129. CON-ENTRY-0129 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Tip đầy đủ / contest hết hạn [CON-ENTRY-0129]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 129 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0129 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Tip đầy đủ / contest hết hạn [CON-ENTRY-0129] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Tip đầy đủ / contest hết hạn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate < fixed UTC now. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Tip đầy đủ': {"title":"QA tip entry","tipContent":"Cool the pan before cleaning","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest hết hạn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA tip entry","tipContent":"Cool the pan before cleaning","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 có EndDate < fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi POST /api/contests/3001/entries ('Tip đầy đủ') khi 'contest hết hạn': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 130. CON-ENTRY-0130 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Tip đầy đủ / contest đã công bố winner [CON-ENTRY-0130]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 130 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0130 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Tip đầy đủ / contest đã công bố winner [CON-ENTRY-0130] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Tip đầy đủ / contest đã công bố winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đã có entry IsWinner=true. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Tip đầy đủ': {"title":"QA tip entry","tipContent":"Cool the pan before cleaning","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã công bố winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA tip entry","tipContent":"Cool the pan before cleaning","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 đã có entry IsWinner=true. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi POST /api/contests/3001/entries ('Tip đầy đủ') khi 'contest đã công bố winner': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 131. CON-ENTRY-0131 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Email liên hệ sai định dạng & thiếu nội dung bài / Recipe contest đang mở [CON-ENTRY-0131]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 131 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0131 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Email liên hệ sai định dạng & thiếu nội dung bài / Recipe contest đang mở [CON-ENTRY-0131] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Email liên hệ sai định dạng & thiếu nội dung bài / Recipe contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Email liên hệ sai định dạng & thiếu nội dung bài': {"title":"QA entry","guestName":"An Nguyen","guestEmail":"bad-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Recipe contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA entry","guestName":"An Nguyen","guestEmail":"bad-email"}. Fixture/precondition: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi 'Email liên hệ sai định dạng & thiếu nội dung bài' vào 'Recipe contest đang mở': bị từ chối HTTP 400 Bad Request do vi phạm validation dữ liệu bài dự thi; bảng ContestEntries giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 132. CON-ENTRY-0132 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Email liên hệ sai định dạng & thiếu nội dung bài / Tip contest đang mở [CON-ENTRY-0132]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 132 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0132 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Email liên hệ sai định dạng & thiếu nội dung bài / Tip contest đang mở [CON-ENTRY-0132] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Email liên hệ sai định dạng & thiếu nội dung bài / Tip contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Email liên hệ sai định dạng & thiếu nội dung bài': {"title":"QA entry","guestName":"An Nguyen","guestEmail":"bad-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Tip contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA entry","guestName":"An Nguyen","guestEmail":"bad-email"}. Fixture/precondition: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi 'Email liên hệ sai định dạng & thiếu nội dung bài' vào 'Tip contest đang mở': bị từ chối HTTP 400 Bad Request do vi phạm validation dữ liệu bài dự thi; bảng ContestEntries giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 133. CON-ENTRY-0133 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Email liên hệ sai định dạng & thiếu nội dung bài / contest chưa bắt đầu [CON-ENTRY-0133]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 133 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0133 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Email liên hệ sai định dạng & thiếu nội dung bài / contest chưa bắt đầu [CON-ENTRY-0133] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Email liên hệ sai định dạng & thiếu nội dung bài / contest chưa bắt đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có StartDate > fixed UTC now. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Email liên hệ sai định dạng & thiếu nội dung bài': {"title":"QA entry","guestName":"An Nguyen","guestEmail":"bad-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa bắt đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA entry","guestName":"An Nguyen","guestEmail":"bad-email"}. Fixture/precondition: ContestId=3001 có StartDate > fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi POST /api/contests/3001/entries ('Email liên hệ sai định dạng & thiếu nội dung bài') khi 'contest chưa bắt đầu': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 134. CON-ENTRY-0134 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Email liên hệ sai định dạng & thiếu nội dung bài / contest hết hạn [CON-ENTRY-0134]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 134 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0134 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Email liên hệ sai định dạng & thiếu nội dung bài / contest hết hạn [CON-ENTRY-0134] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Email liên hệ sai định dạng & thiếu nội dung bài / contest hết hạn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate < fixed UTC now. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Email liên hệ sai định dạng & thiếu nội dung bài': {"title":"QA entry","guestName":"An Nguyen","guestEmail":"bad-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest hết hạn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA entry","guestName":"An Nguyen","guestEmail":"bad-email"}. Fixture/precondition: ContestId=3001 có EndDate < fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi POST /api/contests/3001/entries ('Email liên hệ sai định dạng & thiếu nội dung bài') khi 'contest hết hạn': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 135. CON-ENTRY-0135 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Email liên hệ sai định dạng & thiếu nội dung bài / contest đã công bố winner [CON-ENTRY-0135]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 135 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0135 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Email liên hệ sai định dạng & thiếu nội dung bài / contest đã công bố winner [CON-ENTRY-0135] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Email liên hệ sai định dạng & thiếu nội dung bài / contest đã công bố winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đã có entry IsWinner=true. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Email liên hệ sai định dạng & thiếu nội dung bài': {"title":"QA entry","guestName":"An Nguyen","guestEmail":"bad-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã công bố winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA entry","guestName":"An Nguyen","guestEmail":"bad-email"}. Fixture/precondition: ContestId=3001 đã có entry IsWinner=true. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi POST /api/contests/3001/entries ('Email liên hệ sai định dạng & thiếu nội dung bài') khi 'contest đã công bố winner': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 136. CON-ENTRY-0136 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Recipe thiếu cookingProcedure / Recipe contest đang mở [CON-ENTRY-0136]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 136 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0136 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Recipe thiếu cookingProcedure / Recipe contest đang mở [CON-ENTRY-0136] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Recipe thiếu cookingProcedure / Recipe contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Recipe thiếu cookingProcedure': {"title":"QA entry","ingredients":"tomato","cookingProcedure":"","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Recipe contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA entry","ingredients":"tomato","cookingProcedure":"","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi 'Recipe thiếu cookingProcedure' vào 'Recipe contest đang mở': bị từ chối HTTP 400 Bad Request do vi phạm validation dữ liệu bài dự thi; bảng ContestEntries giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 137. CON-ENTRY-0137 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Recipe thiếu cookingProcedure / Tip contest đang mở [CON-ENTRY-0137]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 137 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0137 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Recipe thiếu cookingProcedure / Tip contest đang mở [CON-ENTRY-0137] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Recipe thiếu cookingProcedure / Tip contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Recipe thiếu cookingProcedure': {"title":"QA entry","ingredients":"tomato","cookingProcedure":"","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Tip contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA entry","ingredients":"tomato","cookingProcedure":"","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi 'Recipe thiếu cookingProcedure' vào 'Tip contest đang mở': bị từ chối HTTP 400 Bad Request do vi phạm validation dữ liệu bài dự thi; bảng ContestEntries giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 138. CON-ENTRY-0138 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Recipe thiếu cookingProcedure / contest chưa bắt đầu [CON-ENTRY-0138]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 138 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0138 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Recipe thiếu cookingProcedure / contest chưa bắt đầu [CON-ENTRY-0138] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Recipe thiếu cookingProcedure / contest chưa bắt đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có StartDate > fixed UTC now. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Recipe thiếu cookingProcedure': {"title":"QA entry","ingredients":"tomato","cookingProcedure":"","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa bắt đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA entry","ingredients":"tomato","cookingProcedure":"","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 có StartDate > fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi POST /api/contests/3001/entries ('Recipe thiếu cookingProcedure') khi 'contest chưa bắt đầu': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 139. CON-ENTRY-0139 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Recipe thiếu cookingProcedure / contest hết hạn [CON-ENTRY-0139]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 139 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0139 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Recipe thiếu cookingProcedure / contest hết hạn [CON-ENTRY-0139] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Recipe thiếu cookingProcedure / contest hết hạn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate < fixed UTC now. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Recipe thiếu cookingProcedure': {"title":"QA entry","ingredients":"tomato","cookingProcedure":"","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest hết hạn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA entry","ingredients":"tomato","cookingProcedure":"","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 có EndDate < fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi POST /api/contests/3001/entries ('Recipe thiếu cookingProcedure') khi 'contest hết hạn': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 140. CON-ENTRY-0140 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Recipe thiếu cookingProcedure / contest đã công bố winner [CON-ENTRY-0140]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 140 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0140 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Recipe thiếu cookingProcedure / contest đã công bố winner [CON-ENTRY-0140] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Recipe thiếu cookingProcedure / contest đã công bố winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đã có entry IsWinner=true. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Recipe thiếu cookingProcedure': {"title":"QA entry","ingredients":"tomato","cookingProcedure":"","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã công bố winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA entry","ingredients":"tomato","cookingProcedure":"","guestName":"An Nguyen","guestEmail":"an.qa@example.test"}. Fixture/precondition: ContestId=3001 đã có entry IsWinner=true. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi POST /api/contests/3001/entries ('Recipe thiếu cookingProcedure') khi 'contest đã công bố winner': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 141. CON-ENTRY-0141 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Tiêu đề vượt 200 ký tự / Recipe contest đang mở [CON-ENTRY-0141]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 141 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0141 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Tiêu đề vượt 200 ký tự / Recipe contest đang mở [CON-ENTRY-0141] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Tiêu đề vượt 200 ký tự / Recipe contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Tiêu đề vượt 200 ký tự': title=repeat("A",201) kèm nội dung phù hợp. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Recipe contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: title=repeat("A",201) kèm nội dung phù hợp. Fixture/precondition: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi 'Tiêu đề vượt 200 ký tự' vào 'Recipe contest đang mở': bị từ chối HTTP 400 Bad Request do vi phạm validation dữ liệu bài dự thi; bảng ContestEntries giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 142. CON-ENTRY-0142 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Tiêu đề vượt 200 ký tự / Tip contest đang mở [CON-ENTRY-0142]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 142 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0142 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Tiêu đề vượt 200 ký tự / Tip contest đang mở [CON-ENTRY-0142] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Tiêu đề vượt 200 ký tự / Tip contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Tiêu đề vượt 200 ký tự': title=repeat("A",201) kèm nội dung phù hợp. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Tip contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: title=repeat("A",201) kèm nội dung phù hợp. Fixture/precondition: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi 'Tiêu đề vượt 200 ký tự' vào 'Tip contest đang mở': bị từ chối HTTP 400 Bad Request do vi phạm validation dữ liệu bài dự thi; bảng ContestEntries giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 143. CON-ENTRY-0143 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Tiêu đề vượt 200 ký tự / contest chưa bắt đầu [CON-ENTRY-0143]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 143 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0143 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Tiêu đề vượt 200 ký tự / contest chưa bắt đầu [CON-ENTRY-0143] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Tiêu đề vượt 200 ký tự / contest chưa bắt đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có StartDate > fixed UTC now. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Tiêu đề vượt 200 ký tự': title=repeat("A",201) kèm nội dung phù hợp. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa bắt đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: title=repeat("A",201) kèm nội dung phù hợp. Fixture/precondition: ContestId=3001 có StartDate > fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi POST /api/contests/3001/entries ('Tiêu đề vượt 200 ký tự') khi 'contest chưa bắt đầu': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 144. CON-ENTRY-0144 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Tiêu đề vượt 200 ký tự / contest hết hạn [CON-ENTRY-0144]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 144 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0144 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Tiêu đề vượt 200 ký tự / contest hết hạn [CON-ENTRY-0144] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Tiêu đề vượt 200 ký tự / contest hết hạn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate < fixed UTC now. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Tiêu đề vượt 200 ký tự': title=repeat("A",201) kèm nội dung phù hợp. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest hết hạn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: title=repeat("A",201) kèm nội dung phù hợp. Fixture/precondition: ContestId=3001 có EndDate < fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi POST /api/contests/3001/entries ('Tiêu đề vượt 200 ký tự') khi 'contest hết hạn': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 145. CON-ENTRY-0145 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Tiêu đề vượt 200 ký tự / contest đã công bố winner [CON-ENTRY-0145]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 145 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0145 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Tiêu đề vượt 200 ký tự / contest đã công bố winner [CON-ENTRY-0145] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Tiêu đề vượt 200 ký tự / contest đã công bố winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đã có entry IsWinner=true. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Tiêu đề vượt 200 ký tự': title=repeat("A",201) kèm nội dung phù hợp. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã công bố winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: title=repeat("A",201) kèm nội dung phù hợp. Fixture/precondition: ContestId=3001 đã có entry IsWinner=true. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi POST /api/contests/3001/entries ('Tiêu đề vượt 200 ký tự') khi 'contest đã công bố winner': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 146. CON-ENTRY-0146 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Gửi kèm guestName/guestEmail khác danh tính trong body / Recipe contest đang mở [CON-ENTRY-0146]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 146 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0146 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Gửi kèm guestName/guestEmail khác danh tính trong body / Recipe contest đang mở [CON-ENTRY-0146] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Gửi kèm guestName/guestEmail khác danh tính trong body / Recipe contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Gửi kèm guestName/guestEmail khác danh tính trong body': {"title":"QA entry","ingredients":"beef","cookingProcedure":"grill","tipContent":"rest meat","guestName":"Spoof Name","guestEmail":"spoof@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Recipe contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA entry","ingredients":"beef","cookingProcedure":"grill","tipContent":"rest meat","guestName":"Spoof Name","guestEmail":"spoof@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin nộp 'Gửi kèm guestName/guestEmail khác danh tính trong body' vào 'Recipe contest đang mở': trả HTTP 201 Created, lấy UserId/danh tính trực tiếp từ JWT claims của Admin (không bị ghi đè bởi guestName/guestEmail trong body), dữ liệu HTML/script (nếu có) giữ dạng text thuần an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 147. CON-ENTRY-0147 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Gửi kèm guestName/guestEmail khác danh tính trong body / Tip contest đang mở [CON-ENTRY-0147]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 147 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0147 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Gửi kèm guestName/guestEmail khác danh tính trong body / Tip contest đang mở [CON-ENTRY-0147] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Gửi kèm guestName/guestEmail khác danh tính trong body / Tip contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Gửi kèm guestName/guestEmail khác danh tính trong body': {"title":"QA entry","ingredients":"beef","cookingProcedure":"grill","tipContent":"rest meat","guestName":"Spoof Name","guestEmail":"spoof@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Tip contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA entry","ingredients":"beef","cookingProcedure":"grill","tipContent":"rest meat","guestName":"Spoof Name","guestEmail":"spoof@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin nộp 'Gửi kèm guestName/guestEmail khác danh tính trong body' vào 'Tip contest đang mở': trả HTTP 201 Created, lấy UserId/danh tính trực tiếp từ JWT claims của Admin (không bị ghi đè bởi guestName/guestEmail trong body), dữ liệu HTML/script (nếu có) giữ dạng text thuần an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 148. CON-ENTRY-0148 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Gửi kèm guestName/guestEmail khác danh tính trong body / contest chưa bắt đầu [CON-ENTRY-0148]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 148 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0148 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Gửi kèm guestName/guestEmail khác danh tính trong body / contest chưa bắt đầu [CON-ENTRY-0148] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Gửi kèm guestName/guestEmail khác danh tính trong body / contest chưa bắt đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có StartDate > fixed UTC now. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Gửi kèm guestName/guestEmail khác danh tính trong body': {"title":"QA entry","ingredients":"beef","cookingProcedure":"grill","tipContent":"rest meat","guestName":"Spoof Name","guestEmail":"spoof@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa bắt đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA entry","ingredients":"beef","cookingProcedure":"grill","tipContent":"rest meat","guestName":"Spoof Name","guestEmail":"spoof@example.test"}. Fixture/precondition: ContestId=3001 có StartDate > fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi POST /api/contests/3001/entries ('Gửi kèm guestName/guestEmail khác danh tính trong body') khi 'contest chưa bắt đầu': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 149. CON-ENTRY-0149 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Gửi kèm guestName/guestEmail khác danh tính trong body / contest hết hạn [CON-ENTRY-0149]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 149 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0149 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Gửi kèm guestName/guestEmail khác danh tính trong body / contest hết hạn [CON-ENTRY-0149] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Gửi kèm guestName/guestEmail khác danh tính trong body / contest hết hạn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate < fixed UTC now. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Gửi kèm guestName/guestEmail khác danh tính trong body': {"title":"QA entry","ingredients":"beef","cookingProcedure":"grill","tipContent":"rest meat","guestName":"Spoof Name","guestEmail":"spoof@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest hết hạn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA entry","ingredients":"beef","cookingProcedure":"grill","tipContent":"rest meat","guestName":"Spoof Name","guestEmail":"spoof@example.test"}. Fixture/precondition: ContestId=3001 có EndDate < fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi POST /api/contests/3001/entries ('Gửi kèm guestName/guestEmail khác danh tính trong body') khi 'contest hết hạn': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 150. CON-ENTRY-0150 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Gửi kèm guestName/guestEmail khác danh tính trong body / contest đã công bố winner [CON-ENTRY-0150]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 150 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0150 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Gửi kèm guestName/guestEmail khác danh tính trong body / contest đã công bố winner [CON-ENTRY-0150] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Gửi kèm guestName/guestEmail khác danh tính trong body / contest đã công bố winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đã có entry IsWinner=true. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Gửi kèm guestName/guestEmail khác danh tính trong body': {"title":"QA entry","ingredients":"beef","cookingProcedure":"grill","tipContent":"rest meat","guestName":"Spoof Name","guestEmail":"spoof@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã công bố winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA entry","ingredients":"beef","cookingProcedure":"grill","tipContent":"rest meat","guestName":"Spoof Name","guestEmail":"spoof@example.test"}. Fixture/precondition: ContestId=3001 đã có entry IsWinner=true. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi POST /api/contests/3001/entries ('Gửi kèm guestName/guestEmail khác danh tính trong body') khi 'contest đã công bố winner': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 151. CON-ENTRY-0151 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Payload chứa chuỗi HTML/script sentinel / Recipe contest đang mở [CON-ENTRY-0151]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 151 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0151 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Payload chứa chuỗi HTML/script sentinel / Recipe contest đang mở [CON-ENTRY-0151] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Payload chứa chuỗi HTML/script sentinel / Recipe contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Payload chứa chuỗi HTML/script sentinel': {"title":"<script>alert(1)</script>","ingredients":"flour","cookingProcedure":"mix","tipContent":"sift flour","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Recipe contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"<script>alert(1)</script>","ingredients":"flour","cookingProcedure":"mix","tipContent":"sift flour","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin nộp 'Payload chứa chuỗi HTML/script sentinel' vào 'Recipe contest đang mở': trả HTTP 201 Created, lấy UserId/danh tính trực tiếp từ JWT claims của Admin (không bị ghi đè bởi guestName/guestEmail trong body), dữ liệu HTML/script (nếu có) giữ dạng text thuần an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 152. CON-ENTRY-0152 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Payload chứa chuỗi HTML/script sentinel / Tip contest đang mở [CON-ENTRY-0152]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 152 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0152 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Payload chứa chuỗi HTML/script sentinel / Tip contest đang mở [CON-ENTRY-0152] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Payload chứa chuỗi HTML/script sentinel / Tip contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Payload chứa chuỗi HTML/script sentinel': {"title":"<script>alert(1)</script>","ingredients":"flour","cookingProcedure":"mix","tipContent":"sift flour","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Tip contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"<script>alert(1)</script>","ingredients":"flour","cookingProcedure":"mix","tipContent":"sift flour","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin nộp 'Payload chứa chuỗi HTML/script sentinel' vào 'Tip contest đang mở': trả HTTP 201 Created, lấy UserId/danh tính trực tiếp từ JWT claims của Admin (không bị ghi đè bởi guestName/guestEmail trong body), dữ liệu HTML/script (nếu có) giữ dạng text thuần an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 153. CON-ENTRY-0153 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Payload chứa chuỗi HTML/script sentinel / contest chưa bắt đầu [CON-ENTRY-0153]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 153 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0153 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Payload chứa chuỗi HTML/script sentinel / contest chưa bắt đầu [CON-ENTRY-0153] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Payload chứa chuỗi HTML/script sentinel / contest chưa bắt đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có StartDate > fixed UTC now. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Payload chứa chuỗi HTML/script sentinel': {"title":"<script>alert(1)</script>","ingredients":"flour","cookingProcedure":"mix","tipContent":"sift flour","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa bắt đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"<script>alert(1)</script>","ingredients":"flour","cookingProcedure":"mix","tipContent":"sift flour","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 có StartDate > fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi POST /api/contests/3001/entries ('Payload chứa chuỗi HTML/script sentinel') khi 'contest chưa bắt đầu': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 154. CON-ENTRY-0154 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Payload chứa chuỗi HTML/script sentinel / contest hết hạn [CON-ENTRY-0154]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 154 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0154 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Payload chứa chuỗi HTML/script sentinel / contest hết hạn [CON-ENTRY-0154] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Payload chứa chuỗi HTML/script sentinel / contest hết hạn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate < fixed UTC now. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Payload chứa chuỗi HTML/script sentinel': {"title":"<script>alert(1)</script>","ingredients":"flour","cookingProcedure":"mix","tipContent":"sift flour","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest hết hạn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"<script>alert(1)</script>","ingredients":"flour","cookingProcedure":"mix","tipContent":"sift flour","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 có EndDate < fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi POST /api/contests/3001/entries ('Payload chứa chuỗi HTML/script sentinel') khi 'contest hết hạn': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 155. CON-ENTRY-0155 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Payload chứa chuỗi HTML/script sentinel / contest đã công bố winner [CON-ENTRY-0155]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 155 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0155 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Payload chứa chuỗi HTML/script sentinel / contest đã công bố winner [CON-ENTRY-0155] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Payload chứa chuỗi HTML/script sentinel / contest đã công bố winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đã có entry IsWinner=true. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Payload chứa chuỗi HTML/script sentinel': {"title":"<script>alert(1)</script>","ingredients":"flour","cookingProcedure":"mix","tipContent":"sift flour","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã công bố winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"<script>alert(1)</script>","ingredients":"flour","cookingProcedure":"mix","tipContent":"sift flour","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 đã có entry IsWinner=true. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi POST /api/contests/3001/entries ('Payload chứa chuỗi HTML/script sentinel') khi 'contest đã công bố winner': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 156. CON-ENTRY-0156 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / Recipe contest đang mở [CON-ENTRY-0156]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 156 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0156 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / Recipe contest đang mở [CON-ENTRY-0156] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / Recipe contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù)': gửi Ingredients/CookingProcedure vào contest TIP hoặc chỉ gửi TipContent vào contest RECIPE. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Recipe contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: gửi Ingredients/CookingProcedure vào contest TIP hoặc chỉ gửi TipContent vào contest RECIPE. Fixture/precondition: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi 'Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù)' vào 'Recipe contest đang mở': bị từ chối HTTP 400 Bad Request do vi phạm validation dữ liệu bài dự thi; bảng ContestEntries giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 157. CON-ENTRY-0157 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / Tip contest đang mở [CON-ENTRY-0157]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 157 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0157 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / Tip contest đang mở [CON-ENTRY-0157] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / Tip contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù)': gửi Ingredients/CookingProcedure vào contest TIP hoặc chỉ gửi TipContent vào contest RECIPE. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Tip contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: gửi Ingredients/CookingProcedure vào contest TIP hoặc chỉ gửi TipContent vào contest RECIPE. Fixture/precondition: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi 'Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù)' vào 'Tip contest đang mở': bị từ chối HTTP 400 Bad Request do vi phạm validation dữ liệu bài dự thi; bảng ContestEntries giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 158. CON-ENTRY-0158 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / contest chưa bắt đầu [CON-ENTRY-0158]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 158 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0158 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / contest chưa bắt đầu [CON-ENTRY-0158] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / contest chưa bắt đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có StartDate > fixed UTC now. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù)': gửi Ingredients/CookingProcedure vào contest TIP hoặc chỉ gửi TipContent vào contest RECIPE. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa bắt đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: gửi Ingredients/CookingProcedure vào contest TIP hoặc chỉ gửi TipContent vào contest RECIPE. Fixture/precondition: ContestId=3001 có StartDate > fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi POST /api/contests/3001/entries ('Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù)') khi 'contest chưa bắt đầu': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 159. CON-ENTRY-0159 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / contest hết hạn [CON-ENTRY-0159]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 159 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0159 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / contest hết hạn [CON-ENTRY-0159] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / contest hết hạn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate < fixed UTC now. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù)': gửi Ingredients/CookingProcedure vào contest TIP hoặc chỉ gửi TipContent vào contest RECIPE. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest hết hạn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: gửi Ingredients/CookingProcedure vào contest TIP hoặc chỉ gửi TipContent vào contest RECIPE. Fixture/precondition: ContestId=3001 có EndDate < fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi POST /api/contests/3001/entries ('Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù)') khi 'contest hết hạn': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 160. CON-ENTRY-0160 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / contest đã công bố winner [CON-ENTRY-0160]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 160 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0160 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / contest đã công bố winner [CON-ENTRY-0160] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù) / contest đã công bố winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đã có entry IsWinner=true. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù)': gửi Ingredients/CookingProcedure vào contest TIP hoặc chỉ gửi TipContent vào contest RECIPE. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã công bố winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: gửi Ingredients/CookingProcedure vào contest TIP hoặc chỉ gửi TipContent vào contest RECIPE. Fixture/precondition: ContestId=3001 đã có entry IsWinner=true. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi POST /api/contests/3001/entries ('Nội dung không khớp loại cuộc thi (gửi thiếu trường đặc thù)') khi 'contest đã công bố winner': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 161. CON-ENTRY-0161 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Email liên hệ chữ hoa & khoảng trắng biên / Recipe contest đang mở [CON-ENTRY-0161]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 161 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0161 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Email liên hệ chữ hoa & khoảng trắng biên / Recipe contest đang mở [CON-ENTRY-0161] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Email liên hệ chữ hoa & khoảng trắng biên / Recipe contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Email liên hệ chữ hoa & khoảng trắng biên': {"title":"QA Normalized","ingredients":"salt","cookingProcedure":"boil","tipContent":"season early","guestName":"  An Nguyen  ","guestEmail":"  AN.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Recipe contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA Normalized","ingredients":"salt","cookingProcedure":"boil","tipContent":"season early","guestName":"  An Nguyen  ","guestEmail":"  AN.QA@EXAMPLE.TEST  "}. Fixture/precondition: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin nộp 'Email liên hệ chữ hoa & khoảng trắng biên' vào 'Recipe contest đang mở': trả HTTP 201 Created, lấy UserId/danh tính trực tiếp từ JWT claims của Admin (không bị ghi đè bởi guestName/guestEmail trong body), dữ liệu HTML/script (nếu có) giữ dạng text thuần an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 162. CON-ENTRY-0162 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Email liên hệ chữ hoa & khoảng trắng biên / Tip contest đang mở [CON-ENTRY-0162]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 162 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0162 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Email liên hệ chữ hoa & khoảng trắng biên / Tip contest đang mở [CON-ENTRY-0162] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Email liên hệ chữ hoa & khoảng trắng biên / Tip contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Email liên hệ chữ hoa & khoảng trắng biên': {"title":"QA Normalized","ingredients":"salt","cookingProcedure":"boil","tipContent":"season early","guestName":"  An Nguyen  ","guestEmail":"  AN.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Tip contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA Normalized","ingredients":"salt","cookingProcedure":"boil","tipContent":"season early","guestName":"  An Nguyen  ","guestEmail":"  AN.QA@EXAMPLE.TEST  "}. Fixture/precondition: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin nộp 'Email liên hệ chữ hoa & khoảng trắng biên' vào 'Tip contest đang mở': trả HTTP 201 Created, lấy UserId/danh tính trực tiếp từ JWT claims của Admin (không bị ghi đè bởi guestName/guestEmail trong body), dữ liệu HTML/script (nếu có) giữ dạng text thuần an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 163. CON-ENTRY-0163 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Email liên hệ chữ hoa & khoảng trắng biên / contest chưa bắt đầu [CON-ENTRY-0163]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 163 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0163 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Email liên hệ chữ hoa & khoảng trắng biên / contest chưa bắt đầu [CON-ENTRY-0163] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Email liên hệ chữ hoa & khoảng trắng biên / contest chưa bắt đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có StartDate > fixed UTC now. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Email liên hệ chữ hoa & khoảng trắng biên': {"title":"QA Normalized","ingredients":"salt","cookingProcedure":"boil","tipContent":"season early","guestName":"  An Nguyen  ","guestEmail":"  AN.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa bắt đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA Normalized","ingredients":"salt","cookingProcedure":"boil","tipContent":"season early","guestName":"  An Nguyen  ","guestEmail":"  AN.QA@EXAMPLE.TEST  "}. Fixture/precondition: ContestId=3001 có StartDate > fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi POST /api/contests/3001/entries ('Email liên hệ chữ hoa & khoảng trắng biên') khi 'contest chưa bắt đầu': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 164. CON-ENTRY-0164 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Email liên hệ chữ hoa & khoảng trắng biên / contest hết hạn [CON-ENTRY-0164]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 164 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0164 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Email liên hệ chữ hoa & khoảng trắng biên / contest hết hạn [CON-ENTRY-0164] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Email liên hệ chữ hoa & khoảng trắng biên / contest hết hạn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate < fixed UTC now. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Email liên hệ chữ hoa & khoảng trắng biên': {"title":"QA Normalized","ingredients":"salt","cookingProcedure":"boil","tipContent":"season early","guestName":"  An Nguyen  ","guestEmail":"  AN.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest hết hạn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA Normalized","ingredients":"salt","cookingProcedure":"boil","tipContent":"season early","guestName":"  An Nguyen  ","guestEmail":"  AN.QA@EXAMPLE.TEST  "}. Fixture/precondition: ContestId=3001 có EndDate < fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi POST /api/contests/3001/entries ('Email liên hệ chữ hoa & khoảng trắng biên') khi 'contest hết hạn': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 165. CON-ENTRY-0165 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Email liên hệ chữ hoa & khoảng trắng biên / contest đã công bố winner [CON-ENTRY-0165]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 165 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0165 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Email liên hệ chữ hoa & khoảng trắng biên / contest đã công bố winner [CON-ENTRY-0165] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Email liên hệ chữ hoa & khoảng trắng biên / contest đã công bố winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đã có entry IsWinner=true. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Email liên hệ chữ hoa & khoảng trắng biên': {"title":"QA Normalized","ingredients":"salt","cookingProcedure":"boil","tipContent":"season early","guestName":"  An Nguyen  ","guestEmail":"  AN.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã công bố winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA Normalized","ingredients":"salt","cookingProcedure":"boil","tipContent":"season early","guestName":"  An Nguyen  ","guestEmail":"  AN.QA@EXAMPLE.TEST  "}. Fixture/precondition: ContestId=3001 đã có entry IsWinner=true. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi POST /api/contests/3001/entries ('Email liên hệ chữ hoa & khoảng trắng biên') khi 'contest đã công bố winner': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 166. CON-ENTRY-0166 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / Recipe contest đang mở [CON-ENTRY-0166]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 166 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0166 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / Recipe contest đang mở [CON-ENTRY-0166] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / Recipe contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Bài dự thi tối thiểu chỉ có title & tipContent ngắn': {"title":"A","tipContent":"B","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Recipe contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"A","tipContent":"B","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi bài chỉ có tipContent ('Bài dự thi tối thiểu chỉ có title & tipContent ngắn') vào Recipe contest đang mở: trả HTTP 400 Bad Request do thiếu ingredients/cookingProcedure; không tạo entry. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 167. CON-ENTRY-0167 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / Tip contest đang mở [CON-ENTRY-0167]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 167 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0167 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / Tip contest đang mở [CON-ENTRY-0167] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / Tip contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Bài dự thi tối thiểu chỉ có title & tipContent ngắn': {"title":"A","tipContent":"B","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Tip contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"A","tipContent":"B","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin nộp 'Bài dự thi tối thiểu chỉ có title & tipContent ngắn' vào 'Tip contest đang mở': trả HTTP 201 Created, lấy UserId/danh tính trực tiếp từ JWT claims của Admin (không bị ghi đè bởi guestName/guestEmail trong body), dữ liệu HTML/script (nếu có) giữ dạng text thuần an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 168. CON-ENTRY-0168 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / contest chưa bắt đầu [CON-ENTRY-0168]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 168 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0168 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / contest chưa bắt đầu [CON-ENTRY-0168] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / contest chưa bắt đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có StartDate > fixed UTC now. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Bài dự thi tối thiểu chỉ có title & tipContent ngắn': {"title":"A","tipContent":"B","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa bắt đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"A","tipContent":"B","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 có StartDate > fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi POST /api/contests/3001/entries ('Bài dự thi tối thiểu chỉ có title & tipContent ngắn') khi 'contest chưa bắt đầu': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 169. CON-ENTRY-0169 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / contest hết hạn [CON-ENTRY-0169]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 169 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0169 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / contest hết hạn [CON-ENTRY-0169] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / contest hết hạn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate < fixed UTC now. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Bài dự thi tối thiểu chỉ có title & tipContent ngắn': {"title":"A","tipContent":"B","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest hết hạn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"A","tipContent":"B","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 có EndDate < fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi POST /api/contests/3001/entries ('Bài dự thi tối thiểu chỉ có title & tipContent ngắn') khi 'contest hết hạn': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 170. CON-ENTRY-0170 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / contest đã công bố winner [CON-ENTRY-0170]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 170 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0170 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / contest đã công bố winner [CON-ENTRY-0170] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Bài dự thi tối thiểu chỉ có title & tipContent ngắn / contest đã công bố winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đã có entry IsWinner=true. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Bài dự thi tối thiểu chỉ có title & tipContent ngắn': {"title":"A","tipContent":"B","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã công bố winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"A","tipContent":"B","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 đã có entry IsWinner=true. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi POST /api/contests/3001/entries ('Bài dự thi tối thiểu chỉ có title & tipContent ngắn') khi 'contest đã công bố winner': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 171. CON-ENTRY-0171 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Bỏ trống tiêu đề (title rỗng) / Recipe contest đang mở [CON-ENTRY-0171]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 171 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0171 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Bỏ trống tiêu đề (title rỗng) / Recipe contest đang mở [CON-ENTRY-0171] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Bỏ trống tiêu đề (title rỗng) / Recipe contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Bỏ trống tiêu đề (title rỗng)': {"title":"   ","ingredients":"tomato","cookingProcedure":"bake","tipContent":"tip","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Recipe contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"   ","ingredients":"tomato","cookingProcedure":"bake","tipContent":"tip","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi 'Bỏ trống tiêu đề (title rỗng)' vào 'Recipe contest đang mở': bị từ chối HTTP 400 Bad Request do vi phạm validation dữ liệu bài dự thi; bảng ContestEntries giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 172. CON-ENTRY-0172 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Bỏ trống tiêu đề (title rỗng) / Tip contest đang mở [CON-ENTRY-0172]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 172 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0172 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Bỏ trống tiêu đề (title rỗng) / Tip contest đang mở [CON-ENTRY-0172] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Bỏ trống tiêu đề (title rỗng) / Tip contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Bỏ trống tiêu đề (title rỗng)': {"title":"   ","ingredients":"tomato","cookingProcedure":"bake","tipContent":"tip","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Tip contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"   ","ingredients":"tomato","cookingProcedure":"bake","tipContent":"tip","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi 'Bỏ trống tiêu đề (title rỗng)' vào 'Tip contest đang mở': bị từ chối HTTP 400 Bad Request do vi phạm validation dữ liệu bài dự thi; bảng ContestEntries giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 173. CON-ENTRY-0173 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Bỏ trống tiêu đề (title rỗng) / contest chưa bắt đầu [CON-ENTRY-0173]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 173 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0173 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Bỏ trống tiêu đề (title rỗng) / contest chưa bắt đầu [CON-ENTRY-0173] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Bỏ trống tiêu đề (title rỗng) / contest chưa bắt đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có StartDate > fixed UTC now. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Bỏ trống tiêu đề (title rỗng)': {"title":"   ","ingredients":"tomato","cookingProcedure":"bake","tipContent":"tip","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa bắt đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"   ","ingredients":"tomato","cookingProcedure":"bake","tipContent":"tip","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 có StartDate > fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi POST /api/contests/3001/entries ('Bỏ trống tiêu đề (title rỗng)') khi 'contest chưa bắt đầu': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 174. CON-ENTRY-0174 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Bỏ trống tiêu đề (title rỗng) / contest hết hạn [CON-ENTRY-0174]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 174 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0174 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Bỏ trống tiêu đề (title rỗng) / contest hết hạn [CON-ENTRY-0174] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Bỏ trống tiêu đề (title rỗng) / contest hết hạn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate < fixed UTC now. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Bỏ trống tiêu đề (title rỗng)': {"title":"   ","ingredients":"tomato","cookingProcedure":"bake","tipContent":"tip","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest hết hạn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"   ","ingredients":"tomato","cookingProcedure":"bake","tipContent":"tip","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 có EndDate < fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi POST /api/contests/3001/entries ('Bỏ trống tiêu đề (title rỗng)') khi 'contest hết hạn': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 175. CON-ENTRY-0175 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Bỏ trống tiêu đề (title rỗng) / contest đã công bố winner [CON-ENTRY-0175]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 175 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0175 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Bỏ trống tiêu đề (title rỗng) / contest đã công bố winner [CON-ENTRY-0175] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Bỏ trống tiêu đề (title rỗng) / contest đã công bố winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đã có entry IsWinner=true. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Bỏ trống tiêu đề (title rỗng)': {"title":"   ","ingredients":"tomato","cookingProcedure":"bake","tipContent":"tip","guestName":"An","guestEmail":"an@example.test"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã công bố winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"   ","ingredients":"tomato","cookingProcedure":"bake","tipContent":"tip","guestName":"An","guestEmail":"an@example.test"}. Fixture/precondition: ContestId=3001 đã có entry IsWinner=true. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi POST /api/contests/3001/entries ('Bỏ trống tiêu đề (title rỗng)') khi 'contest đã công bố winner': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 176. CON-ENTRY-0176 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Không truyền guestName và guestEmail (null) kèm Recipe fields / Recipe contest đang mở [CON-ENTRY-0176]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 176 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0176 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Không truyền guestName và guestEmail (null) kèm Recipe fields / Recipe contest đang mở [CON-ENTRY-0176] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Không truyền guestName và guestEmail (null) kèm Recipe fields / Recipe contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Không truyền guestName và guestEmail (null) kèm Recipe fields': {"title":"QA Auth Recipe","ingredients":"butter","cookingProcedure":"sear","guestName":null,"guestEmail":null}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Recipe contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA Auth Recipe","ingredients":"butter","cookingProcedure":"sear","guestName":null,"guestEmail":null}. Fixture/precondition: ContestId=3001 có ContestType=RECIPE, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin (đã xác thực JWT) gửi guestName=null, guestEmail=null kèm Recipe fields vào Recipe contest đang mở: trả HTTP 201 Created và gắn bài dự thi theo UserId từ JWT claims. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 177. CON-ENTRY-0177 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Không truyền guestName và guestEmail (null) kèm Recipe fields / Tip contest đang mở [CON-ENTRY-0177]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 177 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0177 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Không truyền guestName và guestEmail (null) kèm Recipe fields / Tip contest đang mở [CON-ENTRY-0177] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Không truyền guestName và guestEmail (null) kèm Recipe fields / Tip contest đang mở. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Không truyền guestName và guestEmail (null) kèm Recipe fields': {"title":"QA Auth Recipe","ingredients":"butter","cookingProcedure":"sear","guestName":null,"guestEmail":null}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'Tip contest đang mở'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA Auth Recipe","ingredients":"butter","cookingProcedure":"sear","guestName":null,"guestEmail":null}. Fixture/precondition: ContestId=3001 có ContestType=TIP, IsActive=true, StartDate<=now<EndDate, chưa có winner. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi bài chỉ có Recipe fields vào Tip contest đang mở: bị từ chối HTTP 400 Bad Request (thiếu tipContent); không tạo entry. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 178. CON-ENTRY-0178 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Không truyền guestName và guestEmail (null) kèm Recipe fields / contest chưa bắt đầu [CON-ENTRY-0178]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 178 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0178 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Không truyền guestName và guestEmail (null) kèm Recipe fields / contest chưa bắt đầu [CON-ENTRY-0178] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Không truyền guestName và guestEmail (null) kèm Recipe fields / contest chưa bắt đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có StartDate > fixed UTC now. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Không truyền guestName và guestEmail (null) kèm Recipe fields': {"title":"QA Auth Recipe","ingredients":"butter","cookingProcedure":"sear","guestName":null,"guestEmail":null}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest chưa bắt đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA Auth Recipe","ingredients":"butter","cookingProcedure":"sear","guestName":null,"guestEmail":null}. Fixture/precondition: ContestId=3001 có StartDate > fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi POST /api/contests/3001/entries ('Không truyền guestName và guestEmail (null) kèm Recipe fields') khi 'contest chưa bắt đầu': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 179. CON-ENTRY-0179 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Không truyền guestName và guestEmail (null) kèm Recipe fields / contest hết hạn [CON-ENTRY-0179]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 179 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0179 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Không truyền guestName và guestEmail (null) kèm Recipe fields / contest hết hạn [CON-ENTRY-0179] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Không truyền guestName và guestEmail (null) kèm Recipe fields / contest hết hạn. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 có EndDate < fixed UTC now. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Không truyền guestName và guestEmail (null) kèm Recipe fields': {"title":"QA Auth Recipe","ingredients":"butter","cookingProcedure":"sear","guestName":null,"guestEmail":null}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest hết hạn'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA Auth Recipe","ingredients":"butter","cookingProcedure":"sear","guestName":null,"guestEmail":null}. Fixture/precondition: ContestId=3001 có EndDate < fixed UTC now. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi POST /api/contests/3001/entries ('Không truyền guestName và guestEmail (null) kèm Recipe fields') khi 'contest hết hạn': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 180. CON-ENTRY-0180 — Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Không truyền guestName và guestEmail (null) kèm Recipe fields / contest đã công bố winner [CON-ENTRY-0180]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 180 |
| 2 | **ID/Mã kiểm thử** | CON-ENTRY-0180 |
| 3 | **Tên kiểm thử** | Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập [POST /api/contests/3001/entries] — Admin / Không truyền guestName và guestEmail (null) kèm Recipe fields / contest đã công bố winner [CON-ENTRY-0180] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Nộp bài thi Recipe/Tip bằng Guest và tài khoản đã đăng nhập tại POST /api/contests/3001/entries với Admin / Không truyền guestName và guestEmail (null) kèm Recipe fields / contest đã công bố winner. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: ContestId=3001 đã có entry IsWinner=true. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/3001/entries với vector 'Không truyền guestName và guestEmail (null) kèm Recipe fields': {"title":"QA Auth Recipe","ingredients":"butter","cookingProcedure":"sear","guestName":null,"guestEmail":null}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã công bố winner'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: {"title":"QA Auth Recipe","ingredients":"butter","cookingProcedure":"sear","guestName":null,"guestEmail":null}. Fixture/precondition: ContestId=3001 đã có entry IsWinner=true. Route/action: POST /api/contests/3001/entries. |
| 8 | **Kết quả mong đợi** | Admin gửi POST /api/contests/3001/entries ('Không truyền guestName và guestEmail (null) kèm Recipe fields') khi 'contest đã công bố winner': bị từ chối HTTP 400 Bad Request do cuộc thi không nằm trong cửa sổ nhận bài; 0 dòng ContestEntries được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.SubmitEntryAsync/ValidateSubmission; SubmitEntryRequest. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |
