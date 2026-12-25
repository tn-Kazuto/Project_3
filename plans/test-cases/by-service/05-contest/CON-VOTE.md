# CON-VOTE — Bình chọn và chống vote trùng

- **Service / Thư mục:** `05-contest` — Contest - Announcement
- **Mã nguồn đối chiếu:** `services/contest/`
- **Tổng số test case:** **180** (`Critical`: 180 · `Major`: 0 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `CON-VOTE-0001` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / entry mở / lần đầu [CON-VOTE-0001] | Critical | Untested |
| 2 | `CON-VOTE-0002` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / entry mở / replay cùng identity [CON-VOTE-0002] | Critical | Untested |
| 3 | `CON-VOTE-0003` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / entry mở / cookie mới nhưng trùng email [CON-VOTE-0003] | Critical | Untested |
| 4 | `CON-VOTE-0004` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / entry mở / đổi địa chỉ IP client [CON-VOTE-0004] | Critical | Untested |
| 5 | `CON-VOTE-0005` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / entry mở / 2 request đồng thời [CON-VOTE-0005] | Critical | Untested |
| 6 | `CON-VOTE-0006` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / entry không tồn tại / lần đầu [CON-VOTE-0006] | Critical | Untested |
| 7 | `CON-VOTE-0007` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / entry không tồn tại / replay cùng identity [CON-VOTE-0007] | Critical | Untested |
| 8 | `CON-VOTE-0008` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / entry không tồn tại / cookie mới nhưng trùng email [CON-VOTE-0008] | Critical | Untested |
| 9 | `CON-VOTE-0009` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / entry không tồn tại / đổi địa chỉ IP client [CON-VOTE-0009] | Critical | Untested |
| 10 | `CON-VOTE-0010` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / entry không tồn tại / 2 request đồng thời [CON-VOTE-0010] | Critical | Untested |
| 11 | `CON-VOTE-0011` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / contest đã kết thúc / lần đầu [CON-VOTE-0011] | Critical | Untested |
| 12 | `CON-VOTE-0012` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / contest đã kết thúc / replay cùng identity [CON-VOTE-0012] | Critical | Untested |
| 13 | `CON-VOTE-0013` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / contest đã kết thúc / cookie mới nhưng trùng email [CON-VOTE-0013] | Critical | Untested |
| 14 | `CON-VOTE-0014` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / contest đã kết thúc / đổi địa chỉ IP client [CON-VOTE-0014] | Critical | Untested |
| 15 | `CON-VOTE-0015` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / contest đã kết thúc / 2 request đồng thời [CON-VOTE-0015] | Critical | Untested |
| 16 | `CON-VOTE-0016` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / entry mở / lần đầu [CON-VOTE-0016] | Critical | Untested |
| 17 | `CON-VOTE-0017` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / entry mở / replay cùng identity [CON-VOTE-0017] | Critical | Untested |
| 18 | `CON-VOTE-0018` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / entry mở / cookie mới nhưng trùng email [CON-VOTE-0018] | Critical | Untested |
| 19 | `CON-VOTE-0019` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / entry mở / đổi địa chỉ IP client [CON-VOTE-0019] | Critical | Untested |
| 20 | `CON-VOTE-0020` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / entry mở / 2 request đồng thời [CON-VOTE-0020] | Critical | Untested |
| 21 | `CON-VOTE-0021` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / entry không tồn tại / lần đầu [CON-VOTE-0021] | Critical | Untested |
| 22 | `CON-VOTE-0022` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / entry không tồn tại / replay cùng identity [CON-VOTE-0022] | Critical | Untested |
| 23 | `CON-VOTE-0023` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / entry không tồn tại / cookie mới nhưng trùng email [CON-VOTE-0023] | Critical | Untested |
| 24 | `CON-VOTE-0024` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / entry không tồn tại / đổi địa chỉ IP client [CON-VOTE-0024] | Critical | Untested |
| 25 | `CON-VOTE-0025` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / entry không tồn tại / 2 request đồng thời [CON-VOTE-0025] | Critical | Untested |
| 26 | `CON-VOTE-0026` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / contest đã kết thúc / lần đầu [CON-VOTE-0026] | Critical | Untested |
| 27 | `CON-VOTE-0027` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / contest đã kết thúc / replay cùng identity [CON-VOTE-0027] | Critical | Untested |
| 28 | `CON-VOTE-0028` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / contest đã kết thúc / cookie mới nhưng trùng email [CON-VOTE-0028] | Critical | Untested |
| 29 | `CON-VOTE-0029` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / contest đã kết thúc / đổi địa chỉ IP client [CON-VOTE-0029] | Critical | Untested |
| 30 | `CON-VOTE-0030` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / contest đã kết thúc / 2 request đồng thời [CON-VOTE-0030] | Critical | Untested |
| 31 | `CON-VOTE-0031` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / entry mở / lần đầu [CON-VOTE-0031] | Critical | Untested |
| 32 | `CON-VOTE-0032` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / entry mở / replay cùng identity [CON-VOTE-0032] | Critical | Untested |
| 33 | `CON-VOTE-0033` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / entry mở / cookie mới nhưng trùng email [CON-VOTE-0033] | Critical | Untested |
| 34 | `CON-VOTE-0034` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / entry mở / đổi địa chỉ IP client [CON-VOTE-0034] | Critical | Untested |
| 35 | `CON-VOTE-0035` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / entry mở / 2 request đồng thời [CON-VOTE-0035] | Critical | Untested |
| 36 | `CON-VOTE-0036` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / entry không tồn tại / lần đầu [CON-VOTE-0036] | Critical | Untested |
| 37 | `CON-VOTE-0037` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / entry không tồn tại / replay cùng identity [CON-VOTE-0037] | Critical | Untested |
| 38 | `CON-VOTE-0038` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / entry không tồn tại / cookie mới nhưng trùng email [CON-VOTE-0038] | Critical | Untested |
| 39 | `CON-VOTE-0039` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / entry không tồn tại / đổi địa chỉ IP client [CON-VOTE-0039] | Critical | Untested |
| 40 | `CON-VOTE-0040` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / entry không tồn tại / 2 request đồng thời [CON-VOTE-0040] | Critical | Untested |
| 41 | `CON-VOTE-0041` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / contest đã kết thúc / lần đầu [CON-VOTE-0041] | Critical | Untested |
| 42 | `CON-VOTE-0042` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / contest đã kết thúc / replay cùng identity [CON-VOTE-0042] | Critical | Untested |
| 43 | `CON-VOTE-0043` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / contest đã kết thúc / cookie mới nhưng trùng email [CON-VOTE-0043] | Critical | Untested |
| 44 | `CON-VOTE-0044` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / contest đã kết thúc / đổi địa chỉ IP client [CON-VOTE-0044] | Critical | Untested |
| 45 | `CON-VOTE-0045` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / contest đã kết thúc / 2 request đồng thời [CON-VOTE-0045] | Critical | Untested |
| 46 | `CON-VOTE-0046` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry mở / lần đầu [CON-VOTE-0046] | Critical | Untested |
| 47 | `CON-VOTE-0047` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry mở / replay cùng identity [CON-VOTE-0047] | Critical | Untested |
| 48 | `CON-VOTE-0048` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry mở / cookie mới nhưng trùng email [CON-VOTE-0048] | Critical | Untested |
| 49 | `CON-VOTE-0049` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry mở / đổi địa chỉ IP client [CON-VOTE-0049] | Critical | Untested |
| 50 | `CON-VOTE-0050` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry mở / 2 request đồng thời [CON-VOTE-0050] | Critical | Untested |
| 51 | `CON-VOTE-0051` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry không tồn tại / lần đầu [CON-VOTE-0051] | Critical | Untested |
| 52 | `CON-VOTE-0052` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry không tồn tại / replay cùng identity [CON-VOTE-0052] | Critical | Untested |
| 53 | `CON-VOTE-0053` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry không tồn tại / cookie mới nhưng trùng email [CON-VOTE-0053] | Critical | Untested |
| 54 | `CON-VOTE-0054` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry không tồn tại / đổi địa chỉ IP client [CON-VOTE-0054] | Critical | Untested |
| 55 | `CON-VOTE-0055` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry không tồn tại / 2 request đồng thời [CON-VOTE-0055] | Critical | Untested |
| 56 | `CON-VOTE-0056` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / contest đã kết thúc / lần đầu [CON-VOTE-0056] | Critical | Untested |
| 57 | `CON-VOTE-0057` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / contest đã kết thúc / replay cùng identity [CON-VOTE-0057] | Critical | Untested |
| 58 | `CON-VOTE-0058` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / contest đã kết thúc / cookie mới nhưng trùng email [CON-VOTE-0058] | Critical | Untested |
| 59 | `CON-VOTE-0059` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / contest đã kết thúc / đổi địa chỉ IP client [CON-VOTE-0059] | Critical | Untested |
| 60 | `CON-VOTE-0060` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / contest đã kết thúc / 2 request đồng thời [CON-VOTE-0060] | Critical | Untested |
| 61 | `CON-VOTE-0061` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / entry mở / lần đầu [CON-VOTE-0061] | Critical | Untested |
| 62 | `CON-VOTE-0062` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / entry mở / replay cùng identity [CON-VOTE-0062] | Critical | Untested |
| 63 | `CON-VOTE-0063` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / entry mở / cookie mới nhưng trùng email [CON-VOTE-0063] | Critical | Untested |
| 64 | `CON-VOTE-0064` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / entry mở / đổi địa chỉ IP client [CON-VOTE-0064] | Critical | Untested |
| 65 | `CON-VOTE-0065` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / entry mở / 2 request đồng thời [CON-VOTE-0065] | Critical | Untested |
| 66 | `CON-VOTE-0066` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / entry không tồn tại / lần đầu [CON-VOTE-0066] | Critical | Untested |
| 67 | `CON-VOTE-0067` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / entry không tồn tại / replay cùng identity [CON-VOTE-0067] | Critical | Untested |
| 68 | `CON-VOTE-0068` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / entry không tồn tại / cookie mới nhưng trùng email [CON-VOTE-0068] | Critical | Untested |
| 69 | `CON-VOTE-0069` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / entry không tồn tại / đổi địa chỉ IP client [CON-VOTE-0069] | Critical | Untested |
| 70 | `CON-VOTE-0070` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / entry không tồn tại / 2 request đồng thời [CON-VOTE-0070] | Critical | Untested |
| 71 | `CON-VOTE-0071` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / contest đã kết thúc / lần đầu [CON-VOTE-0071] | Critical | Untested |
| 72 | `CON-VOTE-0072` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / contest đã kết thúc / replay cùng identity [CON-VOTE-0072] | Critical | Untested |
| 73 | `CON-VOTE-0073` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / contest đã kết thúc / cookie mới nhưng trùng email [CON-VOTE-0073] | Critical | Untested |
| 74 | `CON-VOTE-0074` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / contest đã kết thúc / đổi địa chỉ IP client [CON-VOTE-0074] | Critical | Untested |
| 75 | `CON-VOTE-0075` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / contest đã kết thúc / 2 request đồng thời [CON-VOTE-0075] | Critical | Untested |
| 76 | `CON-VOTE-0076` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / entry mở / lần đầu [CON-VOTE-0076] | Critical | Untested |
| 77 | `CON-VOTE-0077` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / entry mở / replay cùng identity [CON-VOTE-0077] | Critical | Untested |
| 78 | `CON-VOTE-0078` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / entry mở / cookie mới nhưng trùng email [CON-VOTE-0078] | Critical | Untested |
| 79 | `CON-VOTE-0079` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / entry mở / đổi địa chỉ IP client [CON-VOTE-0079] | Critical | Untested |
| 80 | `CON-VOTE-0080` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / entry mở / 2 request đồng thời [CON-VOTE-0080] | Critical | Untested |
| 81 | `CON-VOTE-0081` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / entry không tồn tại / lần đầu [CON-VOTE-0081] | Critical | Untested |
| 82 | `CON-VOTE-0082` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / entry không tồn tại / replay cùng identity [CON-VOTE-0082] | Critical | Untested |
| 83 | `CON-VOTE-0083` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / entry không tồn tại / cookie mới nhưng trùng email [CON-VOTE-0083] | Critical | Untested |
| 84 | `CON-VOTE-0084` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / entry không tồn tại / đổi địa chỉ IP client [CON-VOTE-0084] | Critical | Untested |
| 85 | `CON-VOTE-0085` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / entry không tồn tại / 2 request đồng thời [CON-VOTE-0085] | Critical | Untested |
| 86 | `CON-VOTE-0086` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / contest đã kết thúc / lần đầu [CON-VOTE-0086] | Critical | Untested |
| 87 | `CON-VOTE-0087` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / contest đã kết thúc / replay cùng identity [CON-VOTE-0087] | Critical | Untested |
| 88 | `CON-VOTE-0088` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / contest đã kết thúc / cookie mới nhưng trùng email [CON-VOTE-0088] | Critical | Untested |
| 89 | `CON-VOTE-0089` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / contest đã kết thúc / đổi địa chỉ IP client [CON-VOTE-0089] | Critical | Untested |
| 90 | `CON-VOTE-0090` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / contest đã kết thúc / 2 request đồng thời [CON-VOTE-0090] | Critical | Untested |
| 91 | `CON-VOTE-0091` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / entry mở / lần đầu [CON-VOTE-0091] | Critical | Untested |
| 92 | `CON-VOTE-0092` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / entry mở / replay cùng identity [CON-VOTE-0092] | Critical | Untested |
| 93 | `CON-VOTE-0093` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / entry mở / cookie mới nhưng trùng email [CON-VOTE-0093] | Critical | Untested |
| 94 | `CON-VOTE-0094` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / entry mở / đổi địa chỉ IP client [CON-VOTE-0094] | Critical | Untested |
| 95 | `CON-VOTE-0095` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / entry mở / 2 request đồng thời [CON-VOTE-0095] | Critical | Untested |
| 96 | `CON-VOTE-0096` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / entry không tồn tại / lần đầu [CON-VOTE-0096] | Critical | Untested |
| 97 | `CON-VOTE-0097` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / entry không tồn tại / replay cùng identity [CON-VOTE-0097] | Critical | Untested |
| 98 | `CON-VOTE-0098` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / entry không tồn tại / cookie mới nhưng trùng email [CON-VOTE-0098] | Critical | Untested |
| 99 | `CON-VOTE-0099` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / entry không tồn tại / đổi địa chỉ IP client [CON-VOTE-0099] | Critical | Untested |
| 100 | `CON-VOTE-0100` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / entry không tồn tại / 2 request đồng thời [CON-VOTE-0100] | Critical | Untested |
| 101 | `CON-VOTE-0101` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / contest đã kết thúc / lần đầu [CON-VOTE-0101] | Critical | Untested |
| 102 | `CON-VOTE-0102` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / contest đã kết thúc / replay cùng identity [CON-VOTE-0102] | Critical | Untested |
| 103 | `CON-VOTE-0103` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / contest đã kết thúc / cookie mới nhưng trùng email [CON-VOTE-0103] | Critical | Untested |
| 104 | `CON-VOTE-0104` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / contest đã kết thúc / đổi địa chỉ IP client [CON-VOTE-0104] | Critical | Untested |
| 105 | `CON-VOTE-0105` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / contest đã kết thúc / 2 request đồng thời [CON-VOTE-0105] | Critical | Untested |
| 106 | `CON-VOTE-0106` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / entry mở / lần đầu [CON-VOTE-0106] | Critical | Untested |
| 107 | `CON-VOTE-0107` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / entry mở / replay cùng identity [CON-VOTE-0107] | Critical | Untested |
| 108 | `CON-VOTE-0108` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / entry mở / cookie mới nhưng trùng email [CON-VOTE-0108] | Critical | Untested |
| 109 | `CON-VOTE-0109` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / entry mở / đổi địa chỉ IP client [CON-VOTE-0109] | Critical | Untested |
| 110 | `CON-VOTE-0110` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / entry mở / 2 request đồng thời [CON-VOTE-0110] | Critical | Untested |
| 111 | `CON-VOTE-0111` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / entry không tồn tại / lần đầu [CON-VOTE-0111] | Critical | Untested |
| 112 | `CON-VOTE-0112` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / entry không tồn tại / replay cùng identity [CON-VOTE-0112] | Critical | Untested |
| 113 | `CON-VOTE-0113` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / entry không tồn tại / cookie mới nhưng trùng email [CON-VOTE-0113] | Critical | Untested |
| 114 | `CON-VOTE-0114` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / entry không tồn tại / đổi địa chỉ IP client [CON-VOTE-0114] | Critical | Untested |
| 115 | `CON-VOTE-0115` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / entry không tồn tại / 2 request đồng thời [CON-VOTE-0115] | Critical | Untested |
| 116 | `CON-VOTE-0116` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / contest đã kết thúc / lần đầu [CON-VOTE-0116] | Critical | Untested |
| 117 | `CON-VOTE-0117` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / contest đã kết thúc / replay cùng identity [CON-VOTE-0117] | Critical | Untested |
| 118 | `CON-VOTE-0118` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / contest đã kết thúc / cookie mới nhưng trùng email [CON-VOTE-0118] | Critical | Untested |
| 119 | `CON-VOTE-0119` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / contest đã kết thúc / đổi địa chỉ IP client [CON-VOTE-0119] | Critical | Untested |
| 120 | `CON-VOTE-0120` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / contest đã kết thúc / 2 request đồng thời [CON-VOTE-0120] | Critical | Untested |
| 121 | `CON-VOTE-0121` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / entry mở / lần đầu [CON-VOTE-0121] | Critical | Untested |
| 122 | `CON-VOTE-0122` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / entry mở / replay cùng identity [CON-VOTE-0122] | Critical | Untested |
| 123 | `CON-VOTE-0123` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / entry mở / cookie mới nhưng trùng email [CON-VOTE-0123] | Critical | Untested |
| 124 | `CON-VOTE-0124` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / entry mở / đổi địa chỉ IP client [CON-VOTE-0124] | Critical | Untested |
| 125 | `CON-VOTE-0125` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / entry mở / 2 request đồng thời [CON-VOTE-0125] | Critical | Untested |
| 126 | `CON-VOTE-0126` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / entry không tồn tại / lần đầu [CON-VOTE-0126] | Critical | Untested |
| 127 | `CON-VOTE-0127` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / entry không tồn tại / replay cùng identity [CON-VOTE-0127] | Critical | Untested |
| 128 | `CON-VOTE-0128` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / entry không tồn tại / cookie mới nhưng trùng email [CON-VOTE-0128] | Critical | Untested |
| 129 | `CON-VOTE-0129` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / entry không tồn tại / đổi địa chỉ IP client [CON-VOTE-0129] | Critical | Untested |
| 130 | `CON-VOTE-0130` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / entry không tồn tại / 2 request đồng thời [CON-VOTE-0130] | Critical | Untested |
| 131 | `CON-VOTE-0131` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / contest đã kết thúc / lần đầu [CON-VOTE-0131] | Critical | Untested |
| 132 | `CON-VOTE-0132` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / contest đã kết thúc / replay cùng identity [CON-VOTE-0132] | Critical | Untested |
| 133 | `CON-VOTE-0133` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / contest đã kết thúc / cookie mới nhưng trùng email [CON-VOTE-0133] | Critical | Untested |
| 134 | `CON-VOTE-0134` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / contest đã kết thúc / đổi địa chỉ IP client [CON-VOTE-0134] | Critical | Untested |
| 135 | `CON-VOTE-0135` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / contest đã kết thúc / 2 request đồng thời [CON-VOTE-0135] | Critical | Untested |
| 136 | `CON-VOTE-0136` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry mở / lần đầu [CON-VOTE-0136] | Critical | Untested |
| 137 | `CON-VOTE-0137` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry mở / replay cùng identity [CON-VOTE-0137] | Critical | Untested |
| 138 | `CON-VOTE-0138` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry mở / cookie mới nhưng trùng email [CON-VOTE-0138] | Critical | Untested |
| 139 | `CON-VOTE-0139` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry mở / đổi địa chỉ IP client [CON-VOTE-0139] | Critical | Untested |
| 140 | `CON-VOTE-0140` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry mở / 2 request đồng thời [CON-VOTE-0140] | Critical | Untested |
| 141 | `CON-VOTE-0141` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry không tồn tại / lần đầu [CON-VOTE-0141] | Critical | Untested |
| 142 | `CON-VOTE-0142` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry không tồn tại / replay cùng identity [CON-VOTE-0142] | Critical | Untested |
| 143 | `CON-VOTE-0143` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry không tồn tại / cookie mới nhưng trùng email [CON-VOTE-0143] | Critical | Untested |
| 144 | `CON-VOTE-0144` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry không tồn tại / đổi địa chỉ IP client [CON-VOTE-0144] | Critical | Untested |
| 145 | `CON-VOTE-0145` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry không tồn tại / 2 request đồng thời [CON-VOTE-0145] | Critical | Untested |
| 146 | `CON-VOTE-0146` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / contest đã kết thúc / lần đầu [CON-VOTE-0146] | Critical | Untested |
| 147 | `CON-VOTE-0147` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / contest đã kết thúc / replay cùng identity [CON-VOTE-0147] | Critical | Untested |
| 148 | `CON-VOTE-0148` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / contest đã kết thúc / cookie mới nhưng trùng email [CON-VOTE-0148] | Critical | Untested |
| 149 | `CON-VOTE-0149` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / contest đã kết thúc / đổi địa chỉ IP client [CON-VOTE-0149] | Critical | Untested |
| 150 | `CON-VOTE-0150` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / contest đã kết thúc / 2 request đồng thời [CON-VOTE-0150] | Critical | Untested |
| 151 | `CON-VOTE-0151` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / entry mở / lần đầu [CON-VOTE-0151] | Critical | Untested |
| 152 | `CON-VOTE-0152` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / entry mở / replay cùng identity [CON-VOTE-0152] | Critical | Untested |
| 153 | `CON-VOTE-0153` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / entry mở / cookie mới nhưng trùng email [CON-VOTE-0153] | Critical | Untested |
| 154 | `CON-VOTE-0154` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / entry mở / đổi địa chỉ IP client [CON-VOTE-0154] | Critical | Untested |
| 155 | `CON-VOTE-0155` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / entry mở / 2 request đồng thời [CON-VOTE-0155] | Critical | Untested |
| 156 | `CON-VOTE-0156` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / entry không tồn tại / lần đầu [CON-VOTE-0156] | Critical | Untested |
| 157 | `CON-VOTE-0157` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / entry không tồn tại / replay cùng identity [CON-VOTE-0157] | Critical | Untested |
| 158 | `CON-VOTE-0158` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / entry không tồn tại / cookie mới nhưng trùng email [CON-VOTE-0158] | Critical | Untested |
| 159 | `CON-VOTE-0159` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / entry không tồn tại / đổi địa chỉ IP client [CON-VOTE-0159] | Critical | Untested |
| 160 | `CON-VOTE-0160` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / entry không tồn tại / 2 request đồng thời [CON-VOTE-0160] | Critical | Untested |
| 161 | `CON-VOTE-0161` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / contest đã kết thúc / lần đầu [CON-VOTE-0161] | Critical | Untested |
| 162 | `CON-VOTE-0162` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / contest đã kết thúc / replay cùng identity [CON-VOTE-0162] | Critical | Untested |
| 163 | `CON-VOTE-0163` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / contest đã kết thúc / cookie mới nhưng trùng email [CON-VOTE-0163] | Critical | Untested |
| 164 | `CON-VOTE-0164` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / contest đã kết thúc / đổi địa chỉ IP client [CON-VOTE-0164] | Critical | Untested |
| 165 | `CON-VOTE-0165` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / contest đã kết thúc / 2 request đồng thời [CON-VOTE-0165] | Critical | Untested |
| 166 | `CON-VOTE-0166` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / entry mở / lần đầu [CON-VOTE-0166] | Critical | Untested |
| 167 | `CON-VOTE-0167` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / entry mở / replay cùng identity [CON-VOTE-0167] | Critical | Untested |
| 168 | `CON-VOTE-0168` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / entry mở / cookie mới nhưng trùng email [CON-VOTE-0168] | Critical | Untested |
| 169 | `CON-VOTE-0169` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / entry mở / đổi địa chỉ IP client [CON-VOTE-0169] | Critical | Untested |
| 170 | `CON-VOTE-0170` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / entry mở / 2 request đồng thời [CON-VOTE-0170] | Critical | Untested |
| 171 | `CON-VOTE-0171` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / entry không tồn tại / lần đầu [CON-VOTE-0171] | Critical | Untested |
| 172 | `CON-VOTE-0172` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / entry không tồn tại / replay cùng identity [CON-VOTE-0172] | Critical | Untested |
| 173 | `CON-VOTE-0173` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / entry không tồn tại / cookie mới nhưng trùng email [CON-VOTE-0173] | Critical | Untested |
| 174 | `CON-VOTE-0174` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / entry không tồn tại / đổi địa chỉ IP client [CON-VOTE-0174] | Critical | Untested |
| 175 | `CON-VOTE-0175` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / entry không tồn tại / 2 request đồng thời [CON-VOTE-0175] | Critical | Untested |
| 176 | `CON-VOTE-0176` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / contest đã kết thúc / lần đầu [CON-VOTE-0176] | Critical | Untested |
| 177 | `CON-VOTE-0177` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / contest đã kết thúc / replay cùng identity [CON-VOTE-0177] | Critical | Untested |
| 178 | `CON-VOTE-0178` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / contest đã kết thúc / cookie mới nhưng trùng email [CON-VOTE-0178] | Critical | Untested |
| 179 | `CON-VOTE-0179` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / contest đã kết thúc / đổi địa chỉ IP client [CON-VOTE-0179] | Critical | Untested |
| 180 | `CON-VOTE-0180` | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / contest đã kết thúc / 2 request đồng thời [CON-VOTE-0180] | Critical | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. CON-VOTE-0001 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / entry mở / lần đầu [CON-VOTE-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0001 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / entry mở / lần đầu [CON-VOTE-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Payload bình chọn chuẩn theo vai trò / entry mở / lần đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload bình chọn chuẩn theo vai trò': Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / lần đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest bình chọn hợp lệ ('Payload bình chọn chuẩn theo vai trò', 'lần đầu') trên entry đang mở: trả HTTP 200 OK, ghi nhận phiếu đúng định danh (email/cookie Guest), tăng VoteCount +1 và phát 1 sự kiện contest.vote.casted. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 2. CON-VOTE-0002 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / entry mở / replay cùng identity [CON-VOTE-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0002 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / entry mở / replay cùng identity [CON-VOTE-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Payload bình chọn chuẩn theo vai trò / entry mở / replay cùng identity. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload bình chọn chuẩn theo vai trò': Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / replay cùng identity'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest bình chọn trên entry đang mở nhưng rơi vào 'replay cùng identity' ('Payload bình chọn chuẩn theo vai trò'): RedisVoteGuard + SQL Unique Index chặn phiếu trùng (HTTP 409/400), VoteCount tuyệt đối không cộng lần 2. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 3. CON-VOTE-0003 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / entry mở / cookie mới nhưng trùng email [CON-VOTE-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0003 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / entry mở / cookie mới nhưng trùng email [CON-VOTE-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Payload bình chọn chuẩn theo vai trò / entry mở / cookie mới nhưng trùng email. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload bình chọn chuẩn theo vai trò': Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / cookie mới nhưng trùng email'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest bình chọn trên entry đang mở nhưng rơi vào 'cookie mới nhưng trùng email' ('Payload bình chọn chuẩn theo vai trò'): RedisVoteGuard + SQL Unique Index chặn phiếu trùng (HTTP 409/400), VoteCount tuyệt đối không cộng lần 2. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 4. CON-VOTE-0004 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / entry mở / đổi địa chỉ IP client [CON-VOTE-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0004 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / entry mở / đổi địa chỉ IP client [CON-VOTE-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Payload bình chọn chuẩn theo vai trò / entry mở / đổi địa chỉ IP client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng định danh người bình chọn nhưng đổi sang IP mạng khác. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload bình chọn chuẩn theo vai trò': Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / đổi địa chỉ IP client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng định danh người bình chọn nhưng đổi sang IP mạng khác. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest bình chọn hợp lệ ('Payload bình chọn chuẩn theo vai trò', 'đổi địa chỉ IP client') trên entry đang mở: trả HTTP 200 OK, ghi nhận phiếu đúng định danh (email/cookie Guest), tăng VoteCount +1 và phát 1 sự kiện contest.vote.casted. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 5. CON-VOTE-0005 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / entry mở / 2 request đồng thời [CON-VOTE-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0005 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / entry mở / 2 request đồng thời [CON-VOTE-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Payload bình chọn chuẩn theo vai trò / entry mở / 2 request đồng thời. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload bình chọn chuẩn theo vai trò': Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / 2 request đồng thời'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gửi 2 request song song ('Payload bình chọn chuẩn theo vai trò') trên entry đang mở: khóa nguyên tử Redis + Unique Constraint SQL chỉ cho phép tối đa 1 request thành công (+1 phiếu, 1 ContestVoteCasted outbox), request còn lại bị từ chối sạch. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 6. CON-VOTE-0006 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / entry không tồn tại / lần đầu [CON-VOTE-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0006 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / entry không tồn tại / lần đầu [CON-VOTE-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Payload bình chọn chuẩn theo vai trò / entry không tồn tại / lần đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload bình chọn chuẩn theo vai trò': Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / lần đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/999999/vote ('Payload bình chọn chuẩn theo vai trò', 'lần đầu'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 7. CON-VOTE-0007 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / entry không tồn tại / replay cùng identity [CON-VOTE-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0007 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / entry không tồn tại / replay cùng identity [CON-VOTE-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Payload bình chọn chuẩn theo vai trò / entry không tồn tại / replay cùng identity. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload bình chọn chuẩn theo vai trò': Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / replay cùng identity'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/999999/vote ('Payload bình chọn chuẩn theo vai trò', 'replay cùng identity'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 8. CON-VOTE-0008 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / entry không tồn tại / cookie mới nhưng trùng email [CON-VOTE-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0008 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / entry không tồn tại / cookie mới nhưng trùng email [CON-VOTE-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Payload bình chọn chuẩn theo vai trò / entry không tồn tại / cookie mới nhưng trùng email. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload bình chọn chuẩn theo vai trò': Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / cookie mới nhưng trùng email'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/999999/vote ('Payload bình chọn chuẩn theo vai trò', 'cookie mới nhưng trùng email'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 9. CON-VOTE-0009 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / entry không tồn tại / đổi địa chỉ IP client [CON-VOTE-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0009 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / entry không tồn tại / đổi địa chỉ IP client [CON-VOTE-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Payload bình chọn chuẩn theo vai trò / entry không tồn tại / đổi địa chỉ IP client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload bình chọn chuẩn theo vai trò': Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / đổi địa chỉ IP client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/999999/vote ('Payload bình chọn chuẩn theo vai trò', 'đổi địa chỉ IP client'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 10. CON-VOTE-0010 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / entry không tồn tại / 2 request đồng thời [CON-VOTE-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0010 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / entry không tồn tại / 2 request đồng thời [CON-VOTE-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Payload bình chọn chuẩn theo vai trò / entry không tồn tại / 2 request đồng thời. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload bình chọn chuẩn theo vai trò': Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / 2 request đồng thời'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/999999/vote ('Payload bình chọn chuẩn theo vai trò', '2 request đồng thời'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 11. CON-VOTE-0011 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / contest đã kết thúc / lần đầu [CON-VOTE-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0011 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / contest đã kết thúc / lần đầu [CON-VOTE-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Payload bình chọn chuẩn theo vai trò / contest đã kết thúc / lần đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload bình chọn chuẩn theo vai trò': Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / lần đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/4001/vote ('Payload bình chọn chuẩn theo vai trò', 'lần đầu') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 12. CON-VOTE-0012 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / contest đã kết thúc / replay cùng identity [CON-VOTE-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0012 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / contest đã kết thúc / replay cùng identity [CON-VOTE-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Payload bình chọn chuẩn theo vai trò / contest đã kết thúc / replay cùng identity. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload bình chọn chuẩn theo vai trò': Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / replay cùng identity'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/4001/vote ('Payload bình chọn chuẩn theo vai trò', 'replay cùng identity') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 13. CON-VOTE-0013 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / contest đã kết thúc / cookie mới nhưng trùng email [CON-VOTE-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0013 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / contest đã kết thúc / cookie mới nhưng trùng email [CON-VOTE-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Payload bình chọn chuẩn theo vai trò / contest đã kết thúc / cookie mới nhưng trùng email. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload bình chọn chuẩn theo vai trò': Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / cookie mới nhưng trùng email'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/4001/vote ('Payload bình chọn chuẩn theo vai trò', 'cookie mới nhưng trùng email') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 14. CON-VOTE-0014 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / contest đã kết thúc / đổi địa chỉ IP client [CON-VOTE-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0014 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / contest đã kết thúc / đổi địa chỉ IP client [CON-VOTE-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Payload bình chọn chuẩn theo vai trò / contest đã kết thúc / đổi địa chỉ IP client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload bình chọn chuẩn theo vai trò': Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / đổi địa chỉ IP client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/4001/vote ('Payload bình chọn chuẩn theo vai trò', 'đổi địa chỉ IP client') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 15. CON-VOTE-0015 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / contest đã kết thúc / 2 request đồng thời [CON-VOTE-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0015 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload bình chọn chuẩn theo vai trò / contest đã kết thúc / 2 request đồng thời [CON-VOTE-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Payload bình chọn chuẩn theo vai trò / contest đã kết thúc / 2 request đồng thời. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload bình chọn chuẩn theo vai trò': Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / 2 request đồng thời'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/4001/vote ('Payload bình chọn chuẩn theo vai trò', '2 request đồng thời') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 16. CON-VOTE-0016 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / entry mở / lần đầu [CON-VOTE-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0016 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / entry mở / lần đầu [CON-VOTE-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Payload kèm email viết hoa & khoảng trắng biên / entry mở / lần đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload kèm email viết hoa & khoảng trắng biên': {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / lần đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest bình chọn hợp lệ ('Payload kèm email viết hoa & khoảng trắng biên', 'lần đầu') trên entry đang mở: trả HTTP 200 OK, ghi nhận phiếu đúng định danh (email/cookie Guest), tăng VoteCount +1 và phát 1 sự kiện contest.vote.casted. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 17. CON-VOTE-0017 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / entry mở / replay cùng identity [CON-VOTE-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0017 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / entry mở / replay cùng identity [CON-VOTE-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Payload kèm email viết hoa & khoảng trắng biên / entry mở / replay cùng identity. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload kèm email viết hoa & khoảng trắng biên': {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / replay cùng identity'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest bình chọn trên entry đang mở nhưng rơi vào 'replay cùng identity' ('Payload kèm email viết hoa & khoảng trắng biên'): RedisVoteGuard + SQL Unique Index chặn phiếu trùng (HTTP 409/400), VoteCount tuyệt đối không cộng lần 2. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 18. CON-VOTE-0018 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / entry mở / cookie mới nhưng trùng email [CON-VOTE-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0018 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / entry mở / cookie mới nhưng trùng email [CON-VOTE-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Payload kèm email viết hoa & khoảng trắng biên / entry mở / cookie mới nhưng trùng email. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload kèm email viết hoa & khoảng trắng biên': {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / cookie mới nhưng trùng email'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest bình chọn trên entry đang mở nhưng rơi vào 'cookie mới nhưng trùng email' ('Payload kèm email viết hoa & khoảng trắng biên'): RedisVoteGuard + SQL Unique Index chặn phiếu trùng (HTTP 409/400), VoteCount tuyệt đối không cộng lần 2. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 19. CON-VOTE-0019 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / entry mở / đổi địa chỉ IP client [CON-VOTE-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0019 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / entry mở / đổi địa chỉ IP client [CON-VOTE-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Payload kèm email viết hoa & khoảng trắng biên / entry mở / đổi địa chỉ IP client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng định danh người bình chọn nhưng đổi sang IP mạng khác. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload kèm email viết hoa & khoảng trắng biên': {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / đổi địa chỉ IP client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng định danh người bình chọn nhưng đổi sang IP mạng khác. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest bình chọn hợp lệ ('Payload kèm email viết hoa & khoảng trắng biên', 'đổi địa chỉ IP client') trên entry đang mở: trả HTTP 200 OK, ghi nhận phiếu đúng định danh (email/cookie Guest), tăng VoteCount +1 và phát 1 sự kiện contest.vote.casted. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 20. CON-VOTE-0020 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / entry mở / 2 request đồng thời [CON-VOTE-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0020 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / entry mở / 2 request đồng thời [CON-VOTE-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Payload kèm email viết hoa & khoảng trắng biên / entry mở / 2 request đồng thời. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload kèm email viết hoa & khoảng trắng biên': {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / 2 request đồng thời'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gửi 2 request song song ('Payload kèm email viết hoa & khoảng trắng biên') trên entry đang mở: khóa nguyên tử Redis + Unique Constraint SQL chỉ cho phép tối đa 1 request thành công (+1 phiếu, 1 ContestVoteCasted outbox), request còn lại bị từ chối sạch. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 21. CON-VOTE-0021 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / entry không tồn tại / lần đầu [CON-VOTE-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0021 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / entry không tồn tại / lần đầu [CON-VOTE-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Payload kèm email viết hoa & khoảng trắng biên / entry không tồn tại / lần đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload kèm email viết hoa & khoảng trắng biên': {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / lần đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/999999/vote ('Payload kèm email viết hoa & khoảng trắng biên', 'lần đầu'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 22. CON-VOTE-0022 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / entry không tồn tại / replay cùng identity [CON-VOTE-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0022 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / entry không tồn tại / replay cùng identity [CON-VOTE-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Payload kèm email viết hoa & khoảng trắng biên / entry không tồn tại / replay cùng identity. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload kèm email viết hoa & khoảng trắng biên': {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / replay cùng identity'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/999999/vote ('Payload kèm email viết hoa & khoảng trắng biên', 'replay cùng identity'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 23. CON-VOTE-0023 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / entry không tồn tại / cookie mới nhưng trùng email [CON-VOTE-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0023 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / entry không tồn tại / cookie mới nhưng trùng email [CON-VOTE-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Payload kèm email viết hoa & khoảng trắng biên / entry không tồn tại / cookie mới nhưng trùng email. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload kèm email viết hoa & khoảng trắng biên': {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / cookie mới nhưng trùng email'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/999999/vote ('Payload kèm email viết hoa & khoảng trắng biên', 'cookie mới nhưng trùng email'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 24. CON-VOTE-0024 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / entry không tồn tại / đổi địa chỉ IP client [CON-VOTE-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0024 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / entry không tồn tại / đổi địa chỉ IP client [CON-VOTE-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Payload kèm email viết hoa & khoảng trắng biên / entry không tồn tại / đổi địa chỉ IP client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload kèm email viết hoa & khoảng trắng biên': {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / đổi địa chỉ IP client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/999999/vote ('Payload kèm email viết hoa & khoảng trắng biên', 'đổi địa chỉ IP client'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 25. CON-VOTE-0025 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / entry không tồn tại / 2 request đồng thời [CON-VOTE-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0025 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / entry không tồn tại / 2 request đồng thời [CON-VOTE-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Payload kèm email viết hoa & khoảng trắng biên / entry không tồn tại / 2 request đồng thời. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload kèm email viết hoa & khoảng trắng biên': {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / 2 request đồng thời'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/999999/vote ('Payload kèm email viết hoa & khoảng trắng biên', '2 request đồng thời'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 26. CON-VOTE-0026 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / contest đã kết thúc / lần đầu [CON-VOTE-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0026 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / contest đã kết thúc / lần đầu [CON-VOTE-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Payload kèm email viết hoa & khoảng trắng biên / contest đã kết thúc / lần đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload kèm email viết hoa & khoảng trắng biên': {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / lần đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/4001/vote ('Payload kèm email viết hoa & khoảng trắng biên', 'lần đầu') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 27. CON-VOTE-0027 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / contest đã kết thúc / replay cùng identity [CON-VOTE-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0027 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / contest đã kết thúc / replay cùng identity [CON-VOTE-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Payload kèm email viết hoa & khoảng trắng biên / contest đã kết thúc / replay cùng identity. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload kèm email viết hoa & khoảng trắng biên': {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / replay cùng identity'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/4001/vote ('Payload kèm email viết hoa & khoảng trắng biên', 'replay cùng identity') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 28. CON-VOTE-0028 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / contest đã kết thúc / cookie mới nhưng trùng email [CON-VOTE-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0028 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / contest đã kết thúc / cookie mới nhưng trùng email [CON-VOTE-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Payload kèm email viết hoa & khoảng trắng biên / contest đã kết thúc / cookie mới nhưng trùng email. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload kèm email viết hoa & khoảng trắng biên': {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / cookie mới nhưng trùng email'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/4001/vote ('Payload kèm email viết hoa & khoảng trắng biên', 'cookie mới nhưng trùng email') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 29. CON-VOTE-0029 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / contest đã kết thúc / đổi địa chỉ IP client [CON-VOTE-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0029 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / contest đã kết thúc / đổi địa chỉ IP client [CON-VOTE-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Payload kèm email viết hoa & khoảng trắng biên / contest đã kết thúc / đổi địa chỉ IP client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload kèm email viết hoa & khoảng trắng biên': {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / đổi địa chỉ IP client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/4001/vote ('Payload kèm email viết hoa & khoảng trắng biên', 'đổi địa chỉ IP client') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 30. CON-VOTE-0030 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / contest đã kết thúc / 2 request đồng thời [CON-VOTE-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0030 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Payload kèm email viết hoa & khoảng trắng biên / contest đã kết thúc / 2 request đồng thời [CON-VOTE-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Payload kèm email viết hoa & khoảng trắng biên / contest đã kết thúc / 2 request đồng thời. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload kèm email viết hoa & khoảng trắng biên': {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / 2 request đồng thời'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/4001/vote ('Payload kèm email viết hoa & khoảng trắng biên', '2 request đồng thời') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 31. CON-VOTE-0031 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / entry mở / lần đầu [CON-VOTE-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0031 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / entry mở / lần đầu [CON-VOTE-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / entry mở / lần đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request đi qua proxy có header X-Forwarded-For chuẩn': Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / lần đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest bình chọn hợp lệ ('Request đi qua proxy có header X-Forwarded-For chuẩn', 'lần đầu') trên entry đang mở: trả HTTP 200 OK, ghi nhận phiếu đúng định danh (email/cookie Guest), tăng VoteCount +1 và phát 1 sự kiện contest.vote.casted. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 32. CON-VOTE-0032 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / entry mở / replay cùng identity [CON-VOTE-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0032 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / entry mở / replay cùng identity [CON-VOTE-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / entry mở / replay cùng identity. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request đi qua proxy có header X-Forwarded-For chuẩn': Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / replay cùng identity'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest bình chọn trên entry đang mở nhưng rơi vào 'replay cùng identity' ('Request đi qua proxy có header X-Forwarded-For chuẩn'): RedisVoteGuard + SQL Unique Index chặn phiếu trùng (HTTP 409/400), VoteCount tuyệt đối không cộng lần 2. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 33. CON-VOTE-0033 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / entry mở / cookie mới nhưng trùng email [CON-VOTE-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0033 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / entry mở / cookie mới nhưng trùng email [CON-VOTE-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / entry mở / cookie mới nhưng trùng email. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request đi qua proxy có header X-Forwarded-For chuẩn': Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / cookie mới nhưng trùng email'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest bình chọn trên entry đang mở nhưng rơi vào 'cookie mới nhưng trùng email' ('Request đi qua proxy có header X-Forwarded-For chuẩn'): RedisVoteGuard + SQL Unique Index chặn phiếu trùng (HTTP 409/400), VoteCount tuyệt đối không cộng lần 2. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 34. CON-VOTE-0034 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / entry mở / đổi địa chỉ IP client [CON-VOTE-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0034 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / entry mở / đổi địa chỉ IP client [CON-VOTE-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / entry mở / đổi địa chỉ IP client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng định danh người bình chọn nhưng đổi sang IP mạng khác. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request đi qua proxy có header X-Forwarded-For chuẩn': Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / đổi địa chỉ IP client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng định danh người bình chọn nhưng đổi sang IP mạng khác. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest bình chọn hợp lệ ('Request đi qua proxy có header X-Forwarded-For chuẩn', 'đổi địa chỉ IP client') trên entry đang mở: trả HTTP 200 OK, ghi nhận phiếu đúng định danh (email/cookie Guest), tăng VoteCount +1 và phát 1 sự kiện contest.vote.casted. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 35. CON-VOTE-0035 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / entry mở / 2 request đồng thời [CON-VOTE-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0035 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / entry mở / 2 request đồng thời [CON-VOTE-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / entry mở / 2 request đồng thời. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request đi qua proxy có header X-Forwarded-For chuẩn': Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / 2 request đồng thời'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gửi 2 request song song ('Request đi qua proxy có header X-Forwarded-For chuẩn') trên entry đang mở: khóa nguyên tử Redis + Unique Constraint SQL chỉ cho phép tối đa 1 request thành công (+1 phiếu, 1 ContestVoteCasted outbox), request còn lại bị từ chối sạch. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 36. CON-VOTE-0036 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / entry không tồn tại / lần đầu [CON-VOTE-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0036 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / entry không tồn tại / lần đầu [CON-VOTE-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / entry không tồn tại / lần đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request đi qua proxy có header X-Forwarded-For chuẩn': Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / lần đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/999999/vote ('Request đi qua proxy có header X-Forwarded-For chuẩn', 'lần đầu'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 37. CON-VOTE-0037 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / entry không tồn tại / replay cùng identity [CON-VOTE-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0037 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / entry không tồn tại / replay cùng identity [CON-VOTE-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / entry không tồn tại / replay cùng identity. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request đi qua proxy có header X-Forwarded-For chuẩn': Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / replay cùng identity'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/999999/vote ('Request đi qua proxy có header X-Forwarded-For chuẩn', 'replay cùng identity'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 38. CON-VOTE-0038 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / entry không tồn tại / cookie mới nhưng trùng email [CON-VOTE-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0038 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / entry không tồn tại / cookie mới nhưng trùng email [CON-VOTE-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / entry không tồn tại / cookie mới nhưng trùng email. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request đi qua proxy có header X-Forwarded-For chuẩn': Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / cookie mới nhưng trùng email'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/999999/vote ('Request đi qua proxy có header X-Forwarded-For chuẩn', 'cookie mới nhưng trùng email'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 39. CON-VOTE-0039 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / entry không tồn tại / đổi địa chỉ IP client [CON-VOTE-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0039 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / entry không tồn tại / đổi địa chỉ IP client [CON-VOTE-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / entry không tồn tại / đổi địa chỉ IP client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request đi qua proxy có header X-Forwarded-For chuẩn': Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / đổi địa chỉ IP client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/999999/vote ('Request đi qua proxy có header X-Forwarded-For chuẩn', 'đổi địa chỉ IP client'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 40. CON-VOTE-0040 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / entry không tồn tại / 2 request đồng thời [CON-VOTE-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0040 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / entry không tồn tại / 2 request đồng thời [CON-VOTE-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / entry không tồn tại / 2 request đồng thời. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request đi qua proxy có header X-Forwarded-For chuẩn': Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / 2 request đồng thời'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/999999/vote ('Request đi qua proxy có header X-Forwarded-For chuẩn', '2 request đồng thời'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 41. CON-VOTE-0041 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / contest đã kết thúc / lần đầu [CON-VOTE-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0041 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / contest đã kết thúc / lần đầu [CON-VOTE-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / contest đã kết thúc / lần đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request đi qua proxy có header X-Forwarded-For chuẩn': Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / lần đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/4001/vote ('Request đi qua proxy có header X-Forwarded-For chuẩn', 'lần đầu') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 42. CON-VOTE-0042 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / contest đã kết thúc / replay cùng identity [CON-VOTE-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0042 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / contest đã kết thúc / replay cùng identity [CON-VOTE-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / contest đã kết thúc / replay cùng identity. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request đi qua proxy có header X-Forwarded-For chuẩn': Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / replay cùng identity'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/4001/vote ('Request đi qua proxy có header X-Forwarded-For chuẩn', 'replay cùng identity') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 43. CON-VOTE-0043 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / contest đã kết thúc / cookie mới nhưng trùng email [CON-VOTE-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0043 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / contest đã kết thúc / cookie mới nhưng trùng email [CON-VOTE-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / contest đã kết thúc / cookie mới nhưng trùng email. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request đi qua proxy có header X-Forwarded-For chuẩn': Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / cookie mới nhưng trùng email'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/4001/vote ('Request đi qua proxy có header X-Forwarded-For chuẩn', 'cookie mới nhưng trùng email') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 44. CON-VOTE-0044 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / contest đã kết thúc / đổi địa chỉ IP client [CON-VOTE-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0044 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / contest đã kết thúc / đổi địa chỉ IP client [CON-VOTE-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / contest đã kết thúc / đổi địa chỉ IP client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request đi qua proxy có header X-Forwarded-For chuẩn': Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / đổi địa chỉ IP client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/4001/vote ('Request đi qua proxy có header X-Forwarded-For chuẩn', 'đổi địa chỉ IP client') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 45. CON-VOTE-0045 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / contest đã kết thúc / 2 request đồng thời [CON-VOTE-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0045 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / contest đã kết thúc / 2 request đồng thời [CON-VOTE-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Request đi qua proxy có header X-Forwarded-For chuẩn / contest đã kết thúc / 2 request đồng thời. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request đi qua proxy có header X-Forwarded-For chuẩn': Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / 2 request đồng thời'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/4001/vote ('Request đi qua proxy có header X-Forwarded-For chuẩn', '2 request đồng thời') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 46. CON-VOTE-0046 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry mở / lần đầu [CON-VOTE-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0046 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry mở / lần đầu [CON-VOTE-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry mở / lần đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request từ trình duyệt Mobile kèm User-Agent & cookie phiên': Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / lần đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest bình chọn hợp lệ ('Request từ trình duyệt Mobile kèm User-Agent & cookie phiên', 'lần đầu') trên entry đang mở: trả HTTP 200 OK, ghi nhận phiếu đúng định danh (email/cookie Guest), tăng VoteCount +1 và phát 1 sự kiện contest.vote.casted. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 47. CON-VOTE-0047 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry mở / replay cùng identity [CON-VOTE-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0047 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry mở / replay cùng identity [CON-VOTE-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry mở / replay cùng identity. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request từ trình duyệt Mobile kèm User-Agent & cookie phiên': Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / replay cùng identity'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest bình chọn trên entry đang mở nhưng rơi vào 'replay cùng identity' ('Request từ trình duyệt Mobile kèm User-Agent & cookie phiên'): RedisVoteGuard + SQL Unique Index chặn phiếu trùng (HTTP 409/400), VoteCount tuyệt đối không cộng lần 2. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 48. CON-VOTE-0048 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry mở / cookie mới nhưng trùng email [CON-VOTE-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0048 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry mở / cookie mới nhưng trùng email [CON-VOTE-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry mở / cookie mới nhưng trùng email. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request từ trình duyệt Mobile kèm User-Agent & cookie phiên': Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / cookie mới nhưng trùng email'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest bình chọn trên entry đang mở nhưng rơi vào 'cookie mới nhưng trùng email' ('Request từ trình duyệt Mobile kèm User-Agent & cookie phiên'): RedisVoteGuard + SQL Unique Index chặn phiếu trùng (HTTP 409/400), VoteCount tuyệt đối không cộng lần 2. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 49. CON-VOTE-0049 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry mở / đổi địa chỉ IP client [CON-VOTE-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0049 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry mở / đổi địa chỉ IP client [CON-VOTE-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry mở / đổi địa chỉ IP client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng định danh người bình chọn nhưng đổi sang IP mạng khác. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request từ trình duyệt Mobile kèm User-Agent & cookie phiên': Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / đổi địa chỉ IP client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng định danh người bình chọn nhưng đổi sang IP mạng khác. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest bình chọn hợp lệ ('Request từ trình duyệt Mobile kèm User-Agent & cookie phiên', 'đổi địa chỉ IP client') trên entry đang mở: trả HTTP 200 OK, ghi nhận phiếu đúng định danh (email/cookie Guest), tăng VoteCount +1 và phát 1 sự kiện contest.vote.casted. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 50. CON-VOTE-0050 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry mở / 2 request đồng thời [CON-VOTE-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0050 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry mở / 2 request đồng thời [CON-VOTE-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry mở / 2 request đồng thời. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request từ trình duyệt Mobile kèm User-Agent & cookie phiên': Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / 2 request đồng thời'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gửi 2 request song song ('Request từ trình duyệt Mobile kèm User-Agent & cookie phiên') trên entry đang mở: khóa nguyên tử Redis + Unique Constraint SQL chỉ cho phép tối đa 1 request thành công (+1 phiếu, 1 ContestVoteCasted outbox), request còn lại bị từ chối sạch. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 51. CON-VOTE-0051 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry không tồn tại / lần đầu [CON-VOTE-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0051 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry không tồn tại / lần đầu [CON-VOTE-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry không tồn tại / lần đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request từ trình duyệt Mobile kèm User-Agent & cookie phiên': Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / lần đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/999999/vote ('Request từ trình duyệt Mobile kèm User-Agent & cookie phiên', 'lần đầu'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 52. CON-VOTE-0052 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry không tồn tại / replay cùng identity [CON-VOTE-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0052 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry không tồn tại / replay cùng identity [CON-VOTE-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry không tồn tại / replay cùng identity. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request từ trình duyệt Mobile kèm User-Agent & cookie phiên': Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / replay cùng identity'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/999999/vote ('Request từ trình duyệt Mobile kèm User-Agent & cookie phiên', 'replay cùng identity'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 53. CON-VOTE-0053 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry không tồn tại / cookie mới nhưng trùng email [CON-VOTE-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0053 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry không tồn tại / cookie mới nhưng trùng email [CON-VOTE-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry không tồn tại / cookie mới nhưng trùng email. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request từ trình duyệt Mobile kèm User-Agent & cookie phiên': Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / cookie mới nhưng trùng email'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/999999/vote ('Request từ trình duyệt Mobile kèm User-Agent & cookie phiên', 'cookie mới nhưng trùng email'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 54. CON-VOTE-0054 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry không tồn tại / đổi địa chỉ IP client [CON-VOTE-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0054 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry không tồn tại / đổi địa chỉ IP client [CON-VOTE-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry không tồn tại / đổi địa chỉ IP client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request từ trình duyệt Mobile kèm User-Agent & cookie phiên': Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / đổi địa chỉ IP client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/999999/vote ('Request từ trình duyệt Mobile kèm User-Agent & cookie phiên', 'đổi địa chỉ IP client'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 55. CON-VOTE-0055 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry không tồn tại / 2 request đồng thời [CON-VOTE-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0055 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry không tồn tại / 2 request đồng thời [CON-VOTE-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry không tồn tại / 2 request đồng thời. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request từ trình duyệt Mobile kèm User-Agent & cookie phiên': Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / 2 request đồng thời'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/999999/vote ('Request từ trình duyệt Mobile kèm User-Agent & cookie phiên', '2 request đồng thời'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 56. CON-VOTE-0056 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / contest đã kết thúc / lần đầu [CON-VOTE-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0056 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / contest đã kết thúc / lần đầu [CON-VOTE-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / contest đã kết thúc / lần đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request từ trình duyệt Mobile kèm User-Agent & cookie phiên': Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / lần đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/4001/vote ('Request từ trình duyệt Mobile kèm User-Agent & cookie phiên', 'lần đầu') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 57. CON-VOTE-0057 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / contest đã kết thúc / replay cùng identity [CON-VOTE-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0057 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / contest đã kết thúc / replay cùng identity [CON-VOTE-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / contest đã kết thúc / replay cùng identity. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request từ trình duyệt Mobile kèm User-Agent & cookie phiên': Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / replay cùng identity'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/4001/vote ('Request từ trình duyệt Mobile kèm User-Agent & cookie phiên', 'replay cùng identity') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 58. CON-VOTE-0058 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / contest đã kết thúc / cookie mới nhưng trùng email [CON-VOTE-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0058 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / contest đã kết thúc / cookie mới nhưng trùng email [CON-VOTE-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / contest đã kết thúc / cookie mới nhưng trùng email. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request từ trình duyệt Mobile kèm User-Agent & cookie phiên': Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / cookie mới nhưng trùng email'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/4001/vote ('Request từ trình duyệt Mobile kèm User-Agent & cookie phiên', 'cookie mới nhưng trùng email') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 59. CON-VOTE-0059 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / contest đã kết thúc / đổi địa chỉ IP client [CON-VOTE-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0059 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / contest đã kết thúc / đổi địa chỉ IP client [CON-VOTE-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / contest đã kết thúc / đổi địa chỉ IP client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request từ trình duyệt Mobile kèm User-Agent & cookie phiên': Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / đổi địa chỉ IP client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/4001/vote ('Request từ trình duyệt Mobile kèm User-Agent & cookie phiên', 'đổi địa chỉ IP client') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 60. CON-VOTE-0060 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / contest đã kết thúc / 2 request đồng thời [CON-VOTE-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0060 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / contest đã kết thúc / 2 request đồng thời [CON-VOTE-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / contest đã kết thúc / 2 request đồng thời. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request từ trình duyệt Mobile kèm User-Agent & cookie phiên': Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / 2 request đồng thời'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/4001/vote ('Request từ trình duyệt Mobile kèm User-Agent & cookie phiên', '2 request đồng thời') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 61. CON-VOTE-0061 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / entry mở / lần đầu [CON-VOTE-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0061 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / entry mở / lần đầu [CON-VOTE-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Trường guestEmail sai định dạng ('not-an-email') / entry mở / lần đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Trường guestEmail sai định dạng ('not-an-email')': {"guestEmail":"not-an-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / lần đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"guestEmail":"not-an-email"}. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/4001/vote với guestEmail='not-an-email' (entry mở / lần đầu): bị chặn HTTP 400 Bad Request do sai định dạng email; VoteCount và ContestVotes không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 62. CON-VOTE-0062 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / entry mở / replay cùng identity [CON-VOTE-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0062 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / entry mở / replay cùng identity [CON-VOTE-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Trường guestEmail sai định dạng ('not-an-email') / entry mở / replay cùng identity. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Trường guestEmail sai định dạng ('not-an-email')': {"guestEmail":"not-an-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / replay cùng identity'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"guestEmail":"not-an-email"}. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/4001/vote với guestEmail='not-an-email' (entry mở / replay cùng identity): bị chặn HTTP 400 Bad Request do sai định dạng email; VoteCount và ContestVotes không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 63. CON-VOTE-0063 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / entry mở / cookie mới nhưng trùng email [CON-VOTE-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0063 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / entry mở / cookie mới nhưng trùng email [CON-VOTE-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Trường guestEmail sai định dạng ('not-an-email') / entry mở / cookie mới nhưng trùng email. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Trường guestEmail sai định dạng ('not-an-email')': {"guestEmail":"not-an-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / cookie mới nhưng trùng email'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"guestEmail":"not-an-email"}. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/4001/vote với guestEmail='not-an-email' (entry mở / cookie mới nhưng trùng email): bị chặn HTTP 400 Bad Request do sai định dạng email; VoteCount và ContestVotes không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 64. CON-VOTE-0064 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / entry mở / đổi địa chỉ IP client [CON-VOTE-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0064 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / entry mở / đổi địa chỉ IP client [CON-VOTE-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Trường guestEmail sai định dạng ('not-an-email') / entry mở / đổi địa chỉ IP client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng định danh người bình chọn nhưng đổi sang IP mạng khác. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Trường guestEmail sai định dạng ('not-an-email')': {"guestEmail":"not-an-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / đổi địa chỉ IP client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"guestEmail":"not-an-email"}. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng định danh người bình chọn nhưng đổi sang IP mạng khác. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/4001/vote với guestEmail='not-an-email' (entry mở / đổi địa chỉ IP client): bị chặn HTTP 400 Bad Request do sai định dạng email; VoteCount và ContestVotes không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 65. CON-VOTE-0065 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / entry mở / 2 request đồng thời [CON-VOTE-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0065 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / entry mở / 2 request đồng thời [CON-VOTE-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Trường guestEmail sai định dạng ('not-an-email') / entry mở / 2 request đồng thời. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Trường guestEmail sai định dạng ('not-an-email')': {"guestEmail":"not-an-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / 2 request đồng thời'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"guestEmail":"not-an-email"}. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/4001/vote với guestEmail='not-an-email' (entry mở / 2 request đồng thời): bị chặn HTTP 400 Bad Request do sai định dạng email; VoteCount và ContestVotes không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 66. CON-VOTE-0066 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / entry không tồn tại / lần đầu [CON-VOTE-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0066 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / entry không tồn tại / lần đầu [CON-VOTE-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Trường guestEmail sai định dạng ('not-an-email') / entry không tồn tại / lần đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Trường guestEmail sai định dạng ('not-an-email')': {"guestEmail":"not-an-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / lần đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"guestEmail":"not-an-email"}. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/4001/vote với guestEmail='not-an-email' (entry không tồn tại / lần đầu): bị chặn HTTP 400 Bad Request do sai định dạng email; VoteCount và ContestVotes không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 67. CON-VOTE-0067 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / entry không tồn tại / replay cùng identity [CON-VOTE-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0067 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / entry không tồn tại / replay cùng identity [CON-VOTE-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Trường guestEmail sai định dạng ('not-an-email') / entry không tồn tại / replay cùng identity. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Trường guestEmail sai định dạng ('not-an-email')': {"guestEmail":"not-an-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / replay cùng identity'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"guestEmail":"not-an-email"}. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/4001/vote với guestEmail='not-an-email' (entry không tồn tại / replay cùng identity): bị chặn HTTP 400 Bad Request do sai định dạng email; VoteCount và ContestVotes không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 68. CON-VOTE-0068 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / entry không tồn tại / cookie mới nhưng trùng email [CON-VOTE-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0068 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / entry không tồn tại / cookie mới nhưng trùng email [CON-VOTE-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Trường guestEmail sai định dạng ('not-an-email') / entry không tồn tại / cookie mới nhưng trùng email. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Trường guestEmail sai định dạng ('not-an-email')': {"guestEmail":"not-an-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / cookie mới nhưng trùng email'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"guestEmail":"not-an-email"}. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/4001/vote với guestEmail='not-an-email' (entry không tồn tại / cookie mới nhưng trùng email): bị chặn HTTP 400 Bad Request do sai định dạng email; VoteCount và ContestVotes không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 69. CON-VOTE-0069 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / entry không tồn tại / đổi địa chỉ IP client [CON-VOTE-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0069 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / entry không tồn tại / đổi địa chỉ IP client [CON-VOTE-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Trường guestEmail sai định dạng ('not-an-email') / entry không tồn tại / đổi địa chỉ IP client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Trường guestEmail sai định dạng ('not-an-email')': {"guestEmail":"not-an-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / đổi địa chỉ IP client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"guestEmail":"not-an-email"}. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/4001/vote với guestEmail='not-an-email' (entry không tồn tại / đổi địa chỉ IP client): bị chặn HTTP 400 Bad Request do sai định dạng email; VoteCount và ContestVotes không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 70. CON-VOTE-0070 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / entry không tồn tại / 2 request đồng thời [CON-VOTE-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0070 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / entry không tồn tại / 2 request đồng thời [CON-VOTE-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Trường guestEmail sai định dạng ('not-an-email') / entry không tồn tại / 2 request đồng thời. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Trường guestEmail sai định dạng ('not-an-email')': {"guestEmail":"not-an-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / 2 request đồng thời'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"guestEmail":"not-an-email"}. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/4001/vote với guestEmail='not-an-email' (entry không tồn tại / 2 request đồng thời): bị chặn HTTP 400 Bad Request do sai định dạng email; VoteCount và ContestVotes không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 71. CON-VOTE-0071 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / contest đã kết thúc / lần đầu [CON-VOTE-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0071 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / contest đã kết thúc / lần đầu [CON-VOTE-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Trường guestEmail sai định dạng ('not-an-email') / contest đã kết thúc / lần đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Trường guestEmail sai định dạng ('not-an-email')': {"guestEmail":"not-an-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / lần đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"guestEmail":"not-an-email"}. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/4001/vote với guestEmail='not-an-email' (contest đã kết thúc / lần đầu): bị chặn HTTP 400 Bad Request do sai định dạng email; VoteCount và ContestVotes không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 72. CON-VOTE-0072 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / contest đã kết thúc / replay cùng identity [CON-VOTE-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0072 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / contest đã kết thúc / replay cùng identity [CON-VOTE-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Trường guestEmail sai định dạng ('not-an-email') / contest đã kết thúc / replay cùng identity. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Trường guestEmail sai định dạng ('not-an-email')': {"guestEmail":"not-an-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / replay cùng identity'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"guestEmail":"not-an-email"}. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/4001/vote với guestEmail='not-an-email' (contest đã kết thúc / replay cùng identity): bị chặn HTTP 400 Bad Request do sai định dạng email; VoteCount và ContestVotes không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 73. CON-VOTE-0073 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / contest đã kết thúc / cookie mới nhưng trùng email [CON-VOTE-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0073 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / contest đã kết thúc / cookie mới nhưng trùng email [CON-VOTE-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Trường guestEmail sai định dạng ('not-an-email') / contest đã kết thúc / cookie mới nhưng trùng email. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Trường guestEmail sai định dạng ('not-an-email')': {"guestEmail":"not-an-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / cookie mới nhưng trùng email'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"guestEmail":"not-an-email"}. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/4001/vote với guestEmail='not-an-email' (contest đã kết thúc / cookie mới nhưng trùng email): bị chặn HTTP 400 Bad Request do sai định dạng email; VoteCount và ContestVotes không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 74. CON-VOTE-0074 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / contest đã kết thúc / đổi địa chỉ IP client [CON-VOTE-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0074 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / contest đã kết thúc / đổi địa chỉ IP client [CON-VOTE-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Trường guestEmail sai định dạng ('not-an-email') / contest đã kết thúc / đổi địa chỉ IP client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Trường guestEmail sai định dạng ('not-an-email')': {"guestEmail":"not-an-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / đổi địa chỉ IP client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"guestEmail":"not-an-email"}. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/4001/vote với guestEmail='not-an-email' (contest đã kết thúc / đổi địa chỉ IP client): bị chặn HTTP 400 Bad Request do sai định dạng email; VoteCount và ContestVotes không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 75. CON-VOTE-0075 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / contest đã kết thúc / 2 request đồng thời [CON-VOTE-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0075 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Trường guestEmail sai định dạng ('not-an-email') / contest đã kết thúc / 2 request đồng thời [CON-VOTE-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Trường guestEmail sai định dạng ('not-an-email') / contest đã kết thúc / 2 request đồng thời. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Trường guestEmail sai định dạng ('not-an-email')': {"guestEmail":"not-an-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / 2 request đồng thời'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: {"guestEmail":"not-an-email"}. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/4001/vote với guestEmail='not-an-email' (contest đã kết thúc / 2 request đồng thời): bị chặn HTTP 400 Bad Request do sai định dạng email; VoteCount và ContestVotes không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 76. CON-VOTE-0076 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / entry mở / lần đầu [CON-VOTE-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0076 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / entry mở / lần đầu [CON-VOTE-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Body rỗng hoàn toàn (empty/null JSON) / entry mở / lần đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Body rỗng hoàn toàn (empty/null JSON)': body={} (không truyền guestEmail). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / lần đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: body={} (không truyền guestEmail). Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest không gửi guestEmail trong body ('lần đầu'): nếu chưa có định danh hợp lệ theo policy Guest vote thì từ chối 400, hoặc nếu định danh qua cookie jamesthew_guest_vote thì tuân thủ chặt chống vote trùng (cho phép kiểm tra tiếp điều kiện chống trùng của người bình chọn; chấp nhận phiếu hợp lệ và tăng VoteCount đúng +1). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 77. CON-VOTE-0077 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / entry mở / replay cùng identity [CON-VOTE-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0077 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / entry mở / replay cùng identity [CON-VOTE-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Body rỗng hoàn toàn (empty/null JSON) / entry mở / replay cùng identity. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Body rỗng hoàn toàn (empty/null JSON)': body={} (không truyền guestEmail). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / replay cùng identity'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: body={} (không truyền guestEmail). Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest không gửi guestEmail trong body ('replay cùng identity'): nếu chưa có định danh hợp lệ theo policy Guest vote thì từ chối 400, hoặc nếu định danh qua cookie jamesthew_guest_vote thì tuân thủ chặt chống vote trùng (cho phép kiểm tra tiếp điều kiện chống trùng của người bình chọn; chặn bình chọn trùng (HTTP 409/400), không cộng thêm VoteCount). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 78. CON-VOTE-0078 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / entry mở / cookie mới nhưng trùng email [CON-VOTE-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0078 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / entry mở / cookie mới nhưng trùng email [CON-VOTE-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Body rỗng hoàn toàn (empty/null JSON) / entry mở / cookie mới nhưng trùng email. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Body rỗng hoàn toàn (empty/null JSON)': body={} (không truyền guestEmail). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / cookie mới nhưng trùng email'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: body={} (không truyền guestEmail). Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest không gửi guestEmail trong body ('cookie mới nhưng trùng email'): nếu chưa có định danh hợp lệ theo policy Guest vote thì từ chối 400, hoặc nếu định danh qua cookie jamesthew_guest_vote thì tuân thủ chặt chống vote trùng (cho phép kiểm tra tiếp điều kiện chống trùng của người bình chọn; RedisVoteGuard/SQL phát hiện trùng định danh và không cho cộng đúp phiếu). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 79. CON-VOTE-0079 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / entry mở / đổi địa chỉ IP client [CON-VOTE-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0079 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / entry mở / đổi địa chỉ IP client [CON-VOTE-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Body rỗng hoàn toàn (empty/null JSON) / entry mở / đổi địa chỉ IP client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng định danh người bình chọn nhưng đổi sang IP mạng khác. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Body rỗng hoàn toàn (empty/null JSON)': body={} (không truyền guestEmail). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / đổi địa chỉ IP client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: body={} (không truyền guestEmail). Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng định danh người bình chọn nhưng đổi sang IP mạng khác. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest không gửi guestEmail trong body ('đổi địa chỉ IP client'): nếu chưa có định danh hợp lệ theo policy Guest vote thì từ chối 400, hoặc nếu định danh qua cookie jamesthew_guest_vote thì tuân thủ chặt chống vote trùng (cho phép kiểm tra tiếp điều kiện chống trùng của người bình chọn; định danh người bình chọn vẫn bị nhận diện chính xác theo policy chống gian lận). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 80. CON-VOTE-0080 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / entry mở / 2 request đồng thời [CON-VOTE-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0080 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / entry mở / 2 request đồng thời [CON-VOTE-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Body rỗng hoàn toàn (empty/null JSON) / entry mở / 2 request đồng thời. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Body rỗng hoàn toàn (empty/null JSON)': body={} (không truyền guestEmail). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / 2 request đồng thời'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: body={} (không truyền guestEmail). Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest không gửi guestEmail trong body ('2 request đồng thời'): nếu chưa có định danh hợp lệ theo policy Guest vote thì từ chối 400, hoặc nếu định danh qua cookie jamesthew_guest_vote thì tuân thủ chặt chống vote trùng (cho phép kiểm tra tiếp điều kiện chống trùng của người bình chọn; khóa nguyên tử Redis + Unique Index SQL đảm bảo tối đa chỉ 1 phiếu được tính). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 81. CON-VOTE-0081 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / entry không tồn tại / lần đầu [CON-VOTE-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0081 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / entry không tồn tại / lần đầu [CON-VOTE-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Body rỗng hoàn toàn (empty/null JSON) / entry không tồn tại / lần đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Body rỗng hoàn toàn (empty/null JSON)': body={} (không truyền guestEmail). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / lần đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: body={} (không truyền guestEmail). Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/999999/vote ('Body rỗng hoàn toàn (empty/null JSON)', 'lần đầu'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 82. CON-VOTE-0082 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / entry không tồn tại / replay cùng identity [CON-VOTE-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0082 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / entry không tồn tại / replay cùng identity [CON-VOTE-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Body rỗng hoàn toàn (empty/null JSON) / entry không tồn tại / replay cùng identity. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Body rỗng hoàn toàn (empty/null JSON)': body={} (không truyền guestEmail). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / replay cùng identity'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: body={} (không truyền guestEmail). Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/999999/vote ('Body rỗng hoàn toàn (empty/null JSON)', 'replay cùng identity'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 83. CON-VOTE-0083 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / entry không tồn tại / cookie mới nhưng trùng email [CON-VOTE-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0083 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / entry không tồn tại / cookie mới nhưng trùng email [CON-VOTE-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Body rỗng hoàn toàn (empty/null JSON) / entry không tồn tại / cookie mới nhưng trùng email. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Body rỗng hoàn toàn (empty/null JSON)': body={} (không truyền guestEmail). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / cookie mới nhưng trùng email'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: body={} (không truyền guestEmail). Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/999999/vote ('Body rỗng hoàn toàn (empty/null JSON)', 'cookie mới nhưng trùng email'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 84. CON-VOTE-0084 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / entry không tồn tại / đổi địa chỉ IP client [CON-VOTE-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0084 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / entry không tồn tại / đổi địa chỉ IP client [CON-VOTE-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Body rỗng hoàn toàn (empty/null JSON) / entry không tồn tại / đổi địa chỉ IP client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Body rỗng hoàn toàn (empty/null JSON)': body={} (không truyền guestEmail). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / đổi địa chỉ IP client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: body={} (không truyền guestEmail). Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/999999/vote ('Body rỗng hoàn toàn (empty/null JSON)', 'đổi địa chỉ IP client'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 85. CON-VOTE-0085 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / entry không tồn tại / 2 request đồng thời [CON-VOTE-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0085 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / entry không tồn tại / 2 request đồng thời [CON-VOTE-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Body rỗng hoàn toàn (empty/null JSON) / entry không tồn tại / 2 request đồng thời. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Body rỗng hoàn toàn (empty/null JSON)': body={} (không truyền guestEmail). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / 2 request đồng thời'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: body={} (không truyền guestEmail). Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/999999/vote ('Body rỗng hoàn toàn (empty/null JSON)', '2 request đồng thời'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 86. CON-VOTE-0086 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / contest đã kết thúc / lần đầu [CON-VOTE-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0086 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / contest đã kết thúc / lần đầu [CON-VOTE-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Body rỗng hoàn toàn (empty/null JSON) / contest đã kết thúc / lần đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Body rỗng hoàn toàn (empty/null JSON)': body={} (không truyền guestEmail). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / lần đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: body={} (không truyền guestEmail). Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/4001/vote ('Body rỗng hoàn toàn (empty/null JSON)', 'lần đầu') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 87. CON-VOTE-0087 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / contest đã kết thúc / replay cùng identity [CON-VOTE-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0087 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / contest đã kết thúc / replay cùng identity [CON-VOTE-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Body rỗng hoàn toàn (empty/null JSON) / contest đã kết thúc / replay cùng identity. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Body rỗng hoàn toàn (empty/null JSON)': body={} (không truyền guestEmail). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / replay cùng identity'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: body={} (không truyền guestEmail). Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/4001/vote ('Body rỗng hoàn toàn (empty/null JSON)', 'replay cùng identity') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 88. CON-VOTE-0088 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / contest đã kết thúc / cookie mới nhưng trùng email [CON-VOTE-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0088 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / contest đã kết thúc / cookie mới nhưng trùng email [CON-VOTE-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Body rỗng hoàn toàn (empty/null JSON) / contest đã kết thúc / cookie mới nhưng trùng email. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Body rỗng hoàn toàn (empty/null JSON)': body={} (không truyền guestEmail). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / cookie mới nhưng trùng email'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: body={} (không truyền guestEmail). Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/4001/vote ('Body rỗng hoàn toàn (empty/null JSON)', 'cookie mới nhưng trùng email') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 89. CON-VOTE-0089 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / contest đã kết thúc / đổi địa chỉ IP client [CON-VOTE-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0089 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / contest đã kết thúc / đổi địa chỉ IP client [CON-VOTE-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Body rỗng hoàn toàn (empty/null JSON) / contest đã kết thúc / đổi địa chỉ IP client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Body rỗng hoàn toàn (empty/null JSON)': body={} (không truyền guestEmail). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / đổi địa chỉ IP client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: body={} (không truyền guestEmail). Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/4001/vote ('Body rỗng hoàn toàn (empty/null JSON)', 'đổi địa chỉ IP client') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 90. CON-VOTE-0090 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / contest đã kết thúc / 2 request đồng thời [CON-VOTE-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0090 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Guest / Body rỗng hoàn toàn (empty/null JSON) / contest đã kết thúc / 2 request đồng thời [CON-VOTE-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Guest / Body rỗng hoàn toàn (empty/null JSON) / contest đã kết thúc / 2 request đồng thời. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. 2) Thiết lập xác thực cho 'Guest' (không gửi Authorization) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Body rỗng hoàn toàn (empty/null JSON)': body={} (không truyền guestEmail). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / 2 request đồng thời'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Guest; auth: không gửi Authorization. Request: body={} (không truyền guestEmail). Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Guest gọi POST /api/contests/entries/4001/vote ('Body rỗng hoàn toàn (empty/null JSON)', '2 request đồng thời') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 91. CON-VOTE-0091 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / entry mở / lần đầu [CON-VOTE-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0091 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / entry mở / lần đầu [CON-VOTE-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Payload bình chọn chuẩn theo vai trò / entry mở / lần đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload bình chọn chuẩn theo vai trò': Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / lần đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn bình chọn hợp lệ ('Payload bình chọn chuẩn theo vai trò', 'lần đầu') trên entry đang mở: trả HTTP 200 OK, ghi nhận phiếu đúng định danh (UserId từ JWT), tăng VoteCount +1 và phát 1 sự kiện contest.vote.casted. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 92. CON-VOTE-0092 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / entry mở / replay cùng identity [CON-VOTE-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0092 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / entry mở / replay cùng identity [CON-VOTE-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Payload bình chọn chuẩn theo vai trò / entry mở / replay cùng identity. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload bình chọn chuẩn theo vai trò': Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / replay cùng identity'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn bình chọn trên entry đang mở nhưng rơi vào 'replay cùng identity' ('Payload bình chọn chuẩn theo vai trò'): RedisVoteGuard + SQL Unique Index chặn phiếu trùng (HTTP 409/400), VoteCount tuyệt đối không cộng lần 2. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 93. CON-VOTE-0093 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / entry mở / cookie mới nhưng trùng email [CON-VOTE-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0093 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / entry mở / cookie mới nhưng trùng email [CON-VOTE-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Payload bình chọn chuẩn theo vai trò / entry mở / cookie mới nhưng trùng email. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload bình chọn chuẩn theo vai trò': Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / cookie mới nhưng trùng email'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn bình chọn trên entry đang mở nhưng rơi vào 'cookie mới nhưng trùng email' ('Payload bình chọn chuẩn theo vai trò'): RedisVoteGuard + SQL Unique Index chặn phiếu trùng (HTTP 409/400), VoteCount tuyệt đối không cộng lần 2. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 94. CON-VOTE-0094 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / entry mở / đổi địa chỉ IP client [CON-VOTE-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0094 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / entry mở / đổi địa chỉ IP client [CON-VOTE-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Payload bình chọn chuẩn theo vai trò / entry mở / đổi địa chỉ IP client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng định danh người bình chọn nhưng đổi sang IP mạng khác. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload bình chọn chuẩn theo vai trò': Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / đổi địa chỉ IP client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng định danh người bình chọn nhưng đổi sang IP mạng khác. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn bình chọn hợp lệ ('Payload bình chọn chuẩn theo vai trò', 'đổi địa chỉ IP client') trên entry đang mở: trả HTTP 200 OK, ghi nhận phiếu đúng định danh (UserId từ JWT), tăng VoteCount +1 và phát 1 sự kiện contest.vote.casted. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 95. CON-VOTE-0095 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / entry mở / 2 request đồng thời [CON-VOTE-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0095 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / entry mở / 2 request đồng thời [CON-VOTE-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Payload bình chọn chuẩn theo vai trò / entry mở / 2 request đồng thời. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload bình chọn chuẩn theo vai trò': Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / 2 request đồng thời'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi 2 request song song ('Payload bình chọn chuẩn theo vai trò') trên entry đang mở: khóa nguyên tử Redis + Unique Constraint SQL chỉ cho phép tối đa 1 request thành công (+1 phiếu, 1 ContestVoteCasted outbox), request còn lại bị từ chối sạch. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 96. CON-VOTE-0096 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / entry không tồn tại / lần đầu [CON-VOTE-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0096 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / entry không tồn tại / lần đầu [CON-VOTE-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Payload bình chọn chuẩn theo vai trò / entry không tồn tại / lần đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload bình chọn chuẩn theo vai trò': Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / lần đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/999999/vote ('Payload bình chọn chuẩn theo vai trò', 'lần đầu'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 97. CON-VOTE-0097 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / entry không tồn tại / replay cùng identity [CON-VOTE-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0097 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / entry không tồn tại / replay cùng identity [CON-VOTE-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Payload bình chọn chuẩn theo vai trò / entry không tồn tại / replay cùng identity. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload bình chọn chuẩn theo vai trò': Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / replay cùng identity'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/999999/vote ('Payload bình chọn chuẩn theo vai trò', 'replay cùng identity'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 98. CON-VOTE-0098 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / entry không tồn tại / cookie mới nhưng trùng email [CON-VOTE-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0098 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / entry không tồn tại / cookie mới nhưng trùng email [CON-VOTE-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Payload bình chọn chuẩn theo vai trò / entry không tồn tại / cookie mới nhưng trùng email. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload bình chọn chuẩn theo vai trò': Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / cookie mới nhưng trùng email'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/999999/vote ('Payload bình chọn chuẩn theo vai trò', 'cookie mới nhưng trùng email'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 99. CON-VOTE-0099 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / entry không tồn tại / đổi địa chỉ IP client [CON-VOTE-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0099 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / entry không tồn tại / đổi địa chỉ IP client [CON-VOTE-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Payload bình chọn chuẩn theo vai trò / entry không tồn tại / đổi địa chỉ IP client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload bình chọn chuẩn theo vai trò': Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / đổi địa chỉ IP client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/999999/vote ('Payload bình chọn chuẩn theo vai trò', 'đổi địa chỉ IP client'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 100. CON-VOTE-0100 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / entry không tồn tại / 2 request đồng thời [CON-VOTE-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0100 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / entry không tồn tại / 2 request đồng thời [CON-VOTE-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Payload bình chọn chuẩn theo vai trò / entry không tồn tại / 2 request đồng thời. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload bình chọn chuẩn theo vai trò': Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / 2 request đồng thời'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/999999/vote ('Payload bình chọn chuẩn theo vai trò', '2 request đồng thời'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 101. CON-VOTE-0101 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / contest đã kết thúc / lần đầu [CON-VOTE-0101]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 101 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0101 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / contest đã kết thúc / lần đầu [CON-VOTE-0101] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Payload bình chọn chuẩn theo vai trò / contest đã kết thúc / lần đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload bình chọn chuẩn theo vai trò': Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / lần đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/4001/vote ('Payload bình chọn chuẩn theo vai trò', 'lần đầu') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 102. CON-VOTE-0102 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / contest đã kết thúc / replay cùng identity [CON-VOTE-0102]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 102 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0102 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / contest đã kết thúc / replay cùng identity [CON-VOTE-0102] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Payload bình chọn chuẩn theo vai trò / contest đã kết thúc / replay cùng identity. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload bình chọn chuẩn theo vai trò': Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / replay cùng identity'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/4001/vote ('Payload bình chọn chuẩn theo vai trò', 'replay cùng identity') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 103. CON-VOTE-0103 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / contest đã kết thúc / cookie mới nhưng trùng email [CON-VOTE-0103]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 103 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0103 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / contest đã kết thúc / cookie mới nhưng trùng email [CON-VOTE-0103] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Payload bình chọn chuẩn theo vai trò / contest đã kết thúc / cookie mới nhưng trùng email. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload bình chọn chuẩn theo vai trò': Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / cookie mới nhưng trùng email'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/4001/vote ('Payload bình chọn chuẩn theo vai trò', 'cookie mới nhưng trùng email') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 104. CON-VOTE-0104 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / contest đã kết thúc / đổi địa chỉ IP client [CON-VOTE-0104]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 104 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0104 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / contest đã kết thúc / đổi địa chỉ IP client [CON-VOTE-0104] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Payload bình chọn chuẩn theo vai trò / contest đã kết thúc / đổi địa chỉ IP client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload bình chọn chuẩn theo vai trò': Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / đổi địa chỉ IP client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/4001/vote ('Payload bình chọn chuẩn theo vai trò', 'đổi địa chỉ IP client') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 105. CON-VOTE-0105 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / contest đã kết thúc / 2 request đồng thời [CON-VOTE-0105]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 105 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0105 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload bình chọn chuẩn theo vai trò / contest đã kết thúc / 2 request đồng thời [CON-VOTE-0105] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Payload bình chọn chuẩn theo vai trò / contest đã kết thúc / 2 request đồng thời. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload bình chọn chuẩn theo vai trò': Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / 2 request đồng thời'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Guest gửi {"guestEmail":"voter.qa@example.test"} + cookie jamesthew_guest_vote; Member gửi Bearer JWT + body {}. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/4001/vote ('Payload bình chọn chuẩn theo vai trò', '2 request đồng thời') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 106. CON-VOTE-0106 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / entry mở / lần đầu [CON-VOTE-0106]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 106 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0106 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / entry mở / lần đầu [CON-VOTE-0106] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / entry mở / lần đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload kèm email viết hoa & khoảng trắng biên': {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / lần đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn bình chọn hợp lệ ('Payload kèm email viết hoa & khoảng trắng biên', 'lần đầu') trên entry đang mở: trả HTTP 200 OK, ghi nhận phiếu đúng định danh (UserId từ JWT), tăng VoteCount +1 và phát 1 sự kiện contest.vote.casted. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 107. CON-VOTE-0107 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / entry mở / replay cùng identity [CON-VOTE-0107]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 107 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0107 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / entry mở / replay cùng identity [CON-VOTE-0107] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / entry mở / replay cùng identity. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload kèm email viết hoa & khoảng trắng biên': {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / replay cùng identity'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn bình chọn trên entry đang mở nhưng rơi vào 'replay cùng identity' ('Payload kèm email viết hoa & khoảng trắng biên'): RedisVoteGuard + SQL Unique Index chặn phiếu trùng (HTTP 409/400), VoteCount tuyệt đối không cộng lần 2. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 108. CON-VOTE-0108 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / entry mở / cookie mới nhưng trùng email [CON-VOTE-0108]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 108 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0108 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / entry mở / cookie mới nhưng trùng email [CON-VOTE-0108] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / entry mở / cookie mới nhưng trùng email. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload kèm email viết hoa & khoảng trắng biên': {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / cookie mới nhưng trùng email'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn bình chọn trên entry đang mở nhưng rơi vào 'cookie mới nhưng trùng email' ('Payload kèm email viết hoa & khoảng trắng biên'): RedisVoteGuard + SQL Unique Index chặn phiếu trùng (HTTP 409/400), VoteCount tuyệt đối không cộng lần 2. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 109. CON-VOTE-0109 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / entry mở / đổi địa chỉ IP client [CON-VOTE-0109]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 109 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0109 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / entry mở / đổi địa chỉ IP client [CON-VOTE-0109] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / entry mở / đổi địa chỉ IP client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng định danh người bình chọn nhưng đổi sang IP mạng khác. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload kèm email viết hoa & khoảng trắng biên': {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / đổi địa chỉ IP client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng định danh người bình chọn nhưng đổi sang IP mạng khác. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn bình chọn hợp lệ ('Payload kèm email viết hoa & khoảng trắng biên', 'đổi địa chỉ IP client') trên entry đang mở: trả HTTP 200 OK, ghi nhận phiếu đúng định danh (UserId từ JWT), tăng VoteCount +1 và phát 1 sự kiện contest.vote.casted. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 110. CON-VOTE-0110 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / entry mở / 2 request đồng thời [CON-VOTE-0110]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 110 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0110 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / entry mở / 2 request đồng thời [CON-VOTE-0110] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / entry mở / 2 request đồng thời. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload kèm email viết hoa & khoảng trắng biên': {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / 2 request đồng thời'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi 2 request song song ('Payload kèm email viết hoa & khoảng trắng biên') trên entry đang mở: khóa nguyên tử Redis + Unique Constraint SQL chỉ cho phép tối đa 1 request thành công (+1 phiếu, 1 ContestVoteCasted outbox), request còn lại bị từ chối sạch. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 111. CON-VOTE-0111 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / entry không tồn tại / lần đầu [CON-VOTE-0111]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 111 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0111 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / entry không tồn tại / lần đầu [CON-VOTE-0111] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / entry không tồn tại / lần đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload kèm email viết hoa & khoảng trắng biên': {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / lần đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/999999/vote ('Payload kèm email viết hoa & khoảng trắng biên', 'lần đầu'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 112. CON-VOTE-0112 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / entry không tồn tại / replay cùng identity [CON-VOTE-0112]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 112 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0112 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / entry không tồn tại / replay cùng identity [CON-VOTE-0112] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / entry không tồn tại / replay cùng identity. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload kèm email viết hoa & khoảng trắng biên': {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / replay cùng identity'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/999999/vote ('Payload kèm email viết hoa & khoảng trắng biên', 'replay cùng identity'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 113. CON-VOTE-0113 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / entry không tồn tại / cookie mới nhưng trùng email [CON-VOTE-0113]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 113 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0113 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / entry không tồn tại / cookie mới nhưng trùng email [CON-VOTE-0113] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / entry không tồn tại / cookie mới nhưng trùng email. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload kèm email viết hoa & khoảng trắng biên': {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / cookie mới nhưng trùng email'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/999999/vote ('Payload kèm email viết hoa & khoảng trắng biên', 'cookie mới nhưng trùng email'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 114. CON-VOTE-0114 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / entry không tồn tại / đổi địa chỉ IP client [CON-VOTE-0114]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 114 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0114 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / entry không tồn tại / đổi địa chỉ IP client [CON-VOTE-0114] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / entry không tồn tại / đổi địa chỉ IP client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload kèm email viết hoa & khoảng trắng biên': {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / đổi địa chỉ IP client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/999999/vote ('Payload kèm email viết hoa & khoảng trắng biên', 'đổi địa chỉ IP client'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 115. CON-VOTE-0115 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / entry không tồn tại / 2 request đồng thời [CON-VOTE-0115]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 115 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0115 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / entry không tồn tại / 2 request đồng thời [CON-VOTE-0115] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / entry không tồn tại / 2 request đồng thời. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload kèm email viết hoa & khoảng trắng biên': {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / 2 request đồng thời'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/999999/vote ('Payload kèm email viết hoa & khoảng trắng biên', '2 request đồng thời'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 116. CON-VOTE-0116 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / contest đã kết thúc / lần đầu [CON-VOTE-0116]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 116 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0116 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / contest đã kết thúc / lần đầu [CON-VOTE-0116] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / contest đã kết thúc / lần đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload kèm email viết hoa & khoảng trắng biên': {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / lần đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/4001/vote ('Payload kèm email viết hoa & khoảng trắng biên', 'lần đầu') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 117. CON-VOTE-0117 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / contest đã kết thúc / replay cùng identity [CON-VOTE-0117]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 117 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0117 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / contest đã kết thúc / replay cùng identity [CON-VOTE-0117] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / contest đã kết thúc / replay cùng identity. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload kèm email viết hoa & khoảng trắng biên': {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / replay cùng identity'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/4001/vote ('Payload kèm email viết hoa & khoảng trắng biên', 'replay cùng identity') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 118. CON-VOTE-0118 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / contest đã kết thúc / cookie mới nhưng trùng email [CON-VOTE-0118]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 118 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0118 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / contest đã kết thúc / cookie mới nhưng trùng email [CON-VOTE-0118] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / contest đã kết thúc / cookie mới nhưng trùng email. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload kèm email viết hoa & khoảng trắng biên': {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / cookie mới nhưng trùng email'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/4001/vote ('Payload kèm email viết hoa & khoảng trắng biên', 'cookie mới nhưng trùng email') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 119. CON-VOTE-0119 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / contest đã kết thúc / đổi địa chỉ IP client [CON-VOTE-0119]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 119 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0119 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / contest đã kết thúc / đổi địa chỉ IP client [CON-VOTE-0119] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / contest đã kết thúc / đổi địa chỉ IP client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload kèm email viết hoa & khoảng trắng biên': {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / đổi địa chỉ IP client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/4001/vote ('Payload kèm email viết hoa & khoảng trắng biên', 'đổi địa chỉ IP client') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 120. CON-VOTE-0120 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / contest đã kết thúc / 2 request đồng thời [CON-VOTE-0120]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 120 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0120 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / contest đã kết thúc / 2 request đồng thời [CON-VOTE-0120] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Payload kèm email viết hoa & khoảng trắng biên / contest đã kết thúc / 2 request đồng thời. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Payload kèm email viết hoa & khoảng trắng biên': {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / 2 request đồng thời'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"guestEmail":"  VOTER.QA@EXAMPLE.TEST  "}. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/4001/vote ('Payload kèm email viết hoa & khoảng trắng biên', '2 request đồng thời') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 121. CON-VOTE-0121 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / entry mở / lần đầu [CON-VOTE-0121]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 121 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0121 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / entry mở / lần đầu [CON-VOTE-0121] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / entry mở / lần đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request đi qua proxy có header X-Forwarded-For chuẩn': Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / lần đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn bình chọn hợp lệ ('Request đi qua proxy có header X-Forwarded-For chuẩn', 'lần đầu') trên entry đang mở: trả HTTP 200 OK, ghi nhận phiếu đúng định danh (UserId từ JWT), tăng VoteCount +1 và phát 1 sự kiện contest.vote.casted. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 122. CON-VOTE-0122 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / entry mở / replay cùng identity [CON-VOTE-0122]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 122 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0122 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / entry mở / replay cùng identity [CON-VOTE-0122] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / entry mở / replay cùng identity. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request đi qua proxy có header X-Forwarded-For chuẩn': Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / replay cùng identity'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn bình chọn trên entry đang mở nhưng rơi vào 'replay cùng identity' ('Request đi qua proxy có header X-Forwarded-For chuẩn'): RedisVoteGuard + SQL Unique Index chặn phiếu trùng (HTTP 409/400), VoteCount tuyệt đối không cộng lần 2. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 123. CON-VOTE-0123 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / entry mở / cookie mới nhưng trùng email [CON-VOTE-0123]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 123 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0123 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / entry mở / cookie mới nhưng trùng email [CON-VOTE-0123] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / entry mở / cookie mới nhưng trùng email. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request đi qua proxy có header X-Forwarded-For chuẩn': Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / cookie mới nhưng trùng email'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn bình chọn trên entry đang mở nhưng rơi vào 'cookie mới nhưng trùng email' ('Request đi qua proxy có header X-Forwarded-For chuẩn'): RedisVoteGuard + SQL Unique Index chặn phiếu trùng (HTTP 409/400), VoteCount tuyệt đối không cộng lần 2. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 124. CON-VOTE-0124 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / entry mở / đổi địa chỉ IP client [CON-VOTE-0124]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 124 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0124 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / entry mở / đổi địa chỉ IP client [CON-VOTE-0124] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / entry mở / đổi địa chỉ IP client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng định danh người bình chọn nhưng đổi sang IP mạng khác. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request đi qua proxy có header X-Forwarded-For chuẩn': Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / đổi địa chỉ IP client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng định danh người bình chọn nhưng đổi sang IP mạng khác. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn bình chọn hợp lệ ('Request đi qua proxy có header X-Forwarded-For chuẩn', 'đổi địa chỉ IP client') trên entry đang mở: trả HTTP 200 OK, ghi nhận phiếu đúng định danh (UserId từ JWT), tăng VoteCount +1 và phát 1 sự kiện contest.vote.casted. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 125. CON-VOTE-0125 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / entry mở / 2 request đồng thời [CON-VOTE-0125]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 125 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0125 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / entry mở / 2 request đồng thời [CON-VOTE-0125] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / entry mở / 2 request đồng thời. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request đi qua proxy có header X-Forwarded-For chuẩn': Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / 2 request đồng thời'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi 2 request song song ('Request đi qua proxy có header X-Forwarded-For chuẩn') trên entry đang mở: khóa nguyên tử Redis + Unique Constraint SQL chỉ cho phép tối đa 1 request thành công (+1 phiếu, 1 ContestVoteCasted outbox), request còn lại bị từ chối sạch. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 126. CON-VOTE-0126 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / entry không tồn tại / lần đầu [CON-VOTE-0126]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 126 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0126 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / entry không tồn tại / lần đầu [CON-VOTE-0126] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / entry không tồn tại / lần đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request đi qua proxy có header X-Forwarded-For chuẩn': Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / lần đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/999999/vote ('Request đi qua proxy có header X-Forwarded-For chuẩn', 'lần đầu'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 127. CON-VOTE-0127 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / entry không tồn tại / replay cùng identity [CON-VOTE-0127]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 127 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0127 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / entry không tồn tại / replay cùng identity [CON-VOTE-0127] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / entry không tồn tại / replay cùng identity. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request đi qua proxy có header X-Forwarded-For chuẩn': Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / replay cùng identity'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/999999/vote ('Request đi qua proxy có header X-Forwarded-For chuẩn', 'replay cùng identity'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 128. CON-VOTE-0128 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / entry không tồn tại / cookie mới nhưng trùng email [CON-VOTE-0128]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 128 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0128 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / entry không tồn tại / cookie mới nhưng trùng email [CON-VOTE-0128] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / entry không tồn tại / cookie mới nhưng trùng email. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request đi qua proxy có header X-Forwarded-For chuẩn': Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / cookie mới nhưng trùng email'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/999999/vote ('Request đi qua proxy có header X-Forwarded-For chuẩn', 'cookie mới nhưng trùng email'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 129. CON-VOTE-0129 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / entry không tồn tại / đổi địa chỉ IP client [CON-VOTE-0129]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 129 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0129 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / entry không tồn tại / đổi địa chỉ IP client [CON-VOTE-0129] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / entry không tồn tại / đổi địa chỉ IP client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request đi qua proxy có header X-Forwarded-For chuẩn': Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / đổi địa chỉ IP client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/999999/vote ('Request đi qua proxy có header X-Forwarded-For chuẩn', 'đổi địa chỉ IP client'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 130. CON-VOTE-0130 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / entry không tồn tại / 2 request đồng thời [CON-VOTE-0130]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 130 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0130 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / entry không tồn tại / 2 request đồng thời [CON-VOTE-0130] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / entry không tồn tại / 2 request đồng thời. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request đi qua proxy có header X-Forwarded-For chuẩn': Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / 2 request đồng thời'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/999999/vote ('Request đi qua proxy có header X-Forwarded-For chuẩn', '2 request đồng thời'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 131. CON-VOTE-0131 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / contest đã kết thúc / lần đầu [CON-VOTE-0131]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 131 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0131 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / contest đã kết thúc / lần đầu [CON-VOTE-0131] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / contest đã kết thúc / lần đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request đi qua proxy có header X-Forwarded-For chuẩn': Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / lần đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/4001/vote ('Request đi qua proxy có header X-Forwarded-For chuẩn', 'lần đầu') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 132. CON-VOTE-0132 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / contest đã kết thúc / replay cùng identity [CON-VOTE-0132]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 132 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0132 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / contest đã kết thúc / replay cùng identity [CON-VOTE-0132] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / contest đã kết thúc / replay cùng identity. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request đi qua proxy có header X-Forwarded-For chuẩn': Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / replay cùng identity'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/4001/vote ('Request đi qua proxy có header X-Forwarded-For chuẩn', 'replay cùng identity') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 133. CON-VOTE-0133 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / contest đã kết thúc / cookie mới nhưng trùng email [CON-VOTE-0133]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 133 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0133 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / contest đã kết thúc / cookie mới nhưng trùng email [CON-VOTE-0133] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / contest đã kết thúc / cookie mới nhưng trùng email. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request đi qua proxy có header X-Forwarded-For chuẩn': Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / cookie mới nhưng trùng email'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/4001/vote ('Request đi qua proxy có header X-Forwarded-For chuẩn', 'cookie mới nhưng trùng email') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 134. CON-VOTE-0134 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / contest đã kết thúc / đổi địa chỉ IP client [CON-VOTE-0134]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 134 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0134 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / contest đã kết thúc / đổi địa chỉ IP client [CON-VOTE-0134] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / contest đã kết thúc / đổi địa chỉ IP client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request đi qua proxy có header X-Forwarded-For chuẩn': Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / đổi địa chỉ IP client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/4001/vote ('Request đi qua proxy có header X-Forwarded-For chuẩn', 'đổi địa chỉ IP client') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 135. CON-VOTE-0135 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / contest đã kết thúc / 2 request đồng thời [CON-VOTE-0135]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 135 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0135 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / contest đã kết thúc / 2 request đồng thời [CON-VOTE-0135] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Request đi qua proxy có header X-Forwarded-For chuẩn / contest đã kết thúc / 2 request đồng thời. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request đi qua proxy có header X-Forwarded-For chuẩn': Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / 2 request đồng thời'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Header X-Forwarded-For: 203.0.113.15 kèm payload định danh hợp lệ. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/4001/vote ('Request đi qua proxy có header X-Forwarded-For chuẩn', '2 request đồng thời') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 136. CON-VOTE-0136 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry mở / lần đầu [CON-VOTE-0136]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 136 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0136 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry mở / lần đầu [CON-VOTE-0136] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry mở / lần đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request từ trình duyệt Mobile kèm User-Agent & cookie phiên': Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / lần đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn bình chọn hợp lệ ('Request từ trình duyệt Mobile kèm User-Agent & cookie phiên', 'lần đầu') trên entry đang mở: trả HTTP 200 OK, ghi nhận phiếu đúng định danh (UserId từ JWT), tăng VoteCount +1 và phát 1 sự kiện contest.vote.casted. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 137. CON-VOTE-0137 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry mở / replay cùng identity [CON-VOTE-0137]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 137 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0137 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry mở / replay cùng identity [CON-VOTE-0137] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry mở / replay cùng identity. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request từ trình duyệt Mobile kèm User-Agent & cookie phiên': Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / replay cùng identity'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn bình chọn trên entry đang mở nhưng rơi vào 'replay cùng identity' ('Request từ trình duyệt Mobile kèm User-Agent & cookie phiên'): RedisVoteGuard + SQL Unique Index chặn phiếu trùng (HTTP 409/400), VoteCount tuyệt đối không cộng lần 2. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 138. CON-VOTE-0138 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry mở / cookie mới nhưng trùng email [CON-VOTE-0138]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 138 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0138 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry mở / cookie mới nhưng trùng email [CON-VOTE-0138] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry mở / cookie mới nhưng trùng email. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request từ trình duyệt Mobile kèm User-Agent & cookie phiên': Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / cookie mới nhưng trùng email'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn bình chọn trên entry đang mở nhưng rơi vào 'cookie mới nhưng trùng email' ('Request từ trình duyệt Mobile kèm User-Agent & cookie phiên'): RedisVoteGuard + SQL Unique Index chặn phiếu trùng (HTTP 409/400), VoteCount tuyệt đối không cộng lần 2. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 139. CON-VOTE-0139 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry mở / đổi địa chỉ IP client [CON-VOTE-0139]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 139 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0139 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry mở / đổi địa chỉ IP client [CON-VOTE-0139] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry mở / đổi địa chỉ IP client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng định danh người bình chọn nhưng đổi sang IP mạng khác. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request từ trình duyệt Mobile kèm User-Agent & cookie phiên': Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / đổi địa chỉ IP client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng định danh người bình chọn nhưng đổi sang IP mạng khác. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn bình chọn hợp lệ ('Request từ trình duyệt Mobile kèm User-Agent & cookie phiên', 'đổi địa chỉ IP client') trên entry đang mở: trả HTTP 200 OK, ghi nhận phiếu đúng định danh (UserId từ JWT), tăng VoteCount +1 và phát 1 sự kiện contest.vote.casted. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 140. CON-VOTE-0140 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry mở / 2 request đồng thời [CON-VOTE-0140]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 140 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0140 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry mở / 2 request đồng thời [CON-VOTE-0140] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry mở / 2 request đồng thời. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request từ trình duyệt Mobile kèm User-Agent & cookie phiên': Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / 2 request đồng thời'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi 2 request song song ('Request từ trình duyệt Mobile kèm User-Agent & cookie phiên') trên entry đang mở: khóa nguyên tử Redis + Unique Constraint SQL chỉ cho phép tối đa 1 request thành công (+1 phiếu, 1 ContestVoteCasted outbox), request còn lại bị từ chối sạch. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 141. CON-VOTE-0141 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry không tồn tại / lần đầu [CON-VOTE-0141]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 141 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0141 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry không tồn tại / lần đầu [CON-VOTE-0141] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry không tồn tại / lần đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request từ trình duyệt Mobile kèm User-Agent & cookie phiên': Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / lần đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/999999/vote ('Request từ trình duyệt Mobile kèm User-Agent & cookie phiên', 'lần đầu'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 142. CON-VOTE-0142 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry không tồn tại / replay cùng identity [CON-VOTE-0142]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 142 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0142 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry không tồn tại / replay cùng identity [CON-VOTE-0142] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry không tồn tại / replay cùng identity. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request từ trình duyệt Mobile kèm User-Agent & cookie phiên': Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / replay cùng identity'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/999999/vote ('Request từ trình duyệt Mobile kèm User-Agent & cookie phiên', 'replay cùng identity'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 143. CON-VOTE-0143 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry không tồn tại / cookie mới nhưng trùng email [CON-VOTE-0143]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 143 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0143 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry không tồn tại / cookie mới nhưng trùng email [CON-VOTE-0143] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry không tồn tại / cookie mới nhưng trùng email. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request từ trình duyệt Mobile kèm User-Agent & cookie phiên': Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / cookie mới nhưng trùng email'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/999999/vote ('Request từ trình duyệt Mobile kèm User-Agent & cookie phiên', 'cookie mới nhưng trùng email'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 144. CON-VOTE-0144 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry không tồn tại / đổi địa chỉ IP client [CON-VOTE-0144]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 144 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0144 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry không tồn tại / đổi địa chỉ IP client [CON-VOTE-0144] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry không tồn tại / đổi địa chỉ IP client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request từ trình duyệt Mobile kèm User-Agent & cookie phiên': Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / đổi địa chỉ IP client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/999999/vote ('Request từ trình duyệt Mobile kèm User-Agent & cookie phiên', 'đổi địa chỉ IP client'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 145. CON-VOTE-0145 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry không tồn tại / 2 request đồng thời [CON-VOTE-0145]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 145 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0145 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry không tồn tại / 2 request đồng thời [CON-VOTE-0145] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / entry không tồn tại / 2 request đồng thời. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request từ trình duyệt Mobile kèm User-Agent & cookie phiên': Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / 2 request đồng thời'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/999999/vote ('Request từ trình duyệt Mobile kèm User-Agent & cookie phiên', '2 request đồng thời'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 146. CON-VOTE-0146 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / contest đã kết thúc / lần đầu [CON-VOTE-0146]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 146 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0146 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / contest đã kết thúc / lần đầu [CON-VOTE-0146] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / contest đã kết thúc / lần đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request từ trình duyệt Mobile kèm User-Agent & cookie phiên': Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / lần đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/4001/vote ('Request từ trình duyệt Mobile kèm User-Agent & cookie phiên', 'lần đầu') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 147. CON-VOTE-0147 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / contest đã kết thúc / replay cùng identity [CON-VOTE-0147]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 147 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0147 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / contest đã kết thúc / replay cùng identity [CON-VOTE-0147] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / contest đã kết thúc / replay cùng identity. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request từ trình duyệt Mobile kèm User-Agent & cookie phiên': Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / replay cùng identity'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/4001/vote ('Request từ trình duyệt Mobile kèm User-Agent & cookie phiên', 'replay cùng identity') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 148. CON-VOTE-0148 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / contest đã kết thúc / cookie mới nhưng trùng email [CON-VOTE-0148]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 148 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0148 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / contest đã kết thúc / cookie mới nhưng trùng email [CON-VOTE-0148] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / contest đã kết thúc / cookie mới nhưng trùng email. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request từ trình duyệt Mobile kèm User-Agent & cookie phiên': Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / cookie mới nhưng trùng email'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/4001/vote ('Request từ trình duyệt Mobile kèm User-Agent & cookie phiên', 'cookie mới nhưng trùng email') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 149. CON-VOTE-0149 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / contest đã kết thúc / đổi địa chỉ IP client [CON-VOTE-0149]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 149 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0149 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / contest đã kết thúc / đổi địa chỉ IP client [CON-VOTE-0149] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / contest đã kết thúc / đổi địa chỉ IP client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request từ trình duyệt Mobile kèm User-Agent & cookie phiên': Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / đổi địa chỉ IP client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/4001/vote ('Request từ trình duyệt Mobile kèm User-Agent & cookie phiên', 'đổi địa chỉ IP client') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 150. CON-VOTE-0150 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / contest đã kết thúc / 2 request đồng thời [CON-VOTE-0150]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 150 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0150 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / contest đã kết thúc / 2 request đồng thời [CON-VOTE-0150] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Request từ trình duyệt Mobile kèm User-Agent & cookie phiên / contest đã kết thúc / 2 request đồng thời. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Request từ trình duyệt Mobile kèm User-Agent & cookie phiên': Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / 2 request đồng thời'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: Header User-Agent: Mobile Safari kèm payload định danh hợp lệ. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/4001/vote ('Request từ trình duyệt Mobile kèm User-Agent & cookie phiên', '2 request đồng thời') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 151. CON-VOTE-0151 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / entry mở / lần đầu [CON-VOTE-0151]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 151 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0151 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / entry mở / lần đầu [CON-VOTE-0151] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / entry mở / lần đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Trường guestEmail sai định dạng ('not-an-email')': {"guestEmail":"not-an-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / lần đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"guestEmail":"not-an-email"}. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/4001/vote với guestEmail='not-an-email' (entry mở / lần đầu): bị chặn HTTP 400 Bad Request do sai định dạng email; VoteCount và ContestVotes không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 152. CON-VOTE-0152 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / entry mở / replay cùng identity [CON-VOTE-0152]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 152 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0152 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / entry mở / replay cùng identity [CON-VOTE-0152] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / entry mở / replay cùng identity. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Trường guestEmail sai định dạng ('not-an-email')': {"guestEmail":"not-an-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / replay cùng identity'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"guestEmail":"not-an-email"}. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/4001/vote với guestEmail='not-an-email' (entry mở / replay cùng identity): bị chặn HTTP 400 Bad Request do sai định dạng email; VoteCount và ContestVotes không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 153. CON-VOTE-0153 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / entry mở / cookie mới nhưng trùng email [CON-VOTE-0153]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 153 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0153 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / entry mở / cookie mới nhưng trùng email [CON-VOTE-0153] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / entry mở / cookie mới nhưng trùng email. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Trường guestEmail sai định dạng ('not-an-email')': {"guestEmail":"not-an-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / cookie mới nhưng trùng email'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"guestEmail":"not-an-email"}. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/4001/vote với guestEmail='not-an-email' (entry mở / cookie mới nhưng trùng email): bị chặn HTTP 400 Bad Request do sai định dạng email; VoteCount và ContestVotes không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 154. CON-VOTE-0154 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / entry mở / đổi địa chỉ IP client [CON-VOTE-0154]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 154 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0154 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / entry mở / đổi địa chỉ IP client [CON-VOTE-0154] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / entry mở / đổi địa chỉ IP client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng định danh người bình chọn nhưng đổi sang IP mạng khác. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Trường guestEmail sai định dạng ('not-an-email')': {"guestEmail":"not-an-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / đổi địa chỉ IP client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"guestEmail":"not-an-email"}. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng định danh người bình chọn nhưng đổi sang IP mạng khác. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/4001/vote với guestEmail='not-an-email' (entry mở / đổi địa chỉ IP client): bị chặn HTTP 400 Bad Request do sai định dạng email; VoteCount và ContestVotes không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 155. CON-VOTE-0155 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / entry mở / 2 request đồng thời [CON-VOTE-0155]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 155 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0155 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / entry mở / 2 request đồng thời [CON-VOTE-0155] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / entry mở / 2 request đồng thời. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Trường guestEmail sai định dạng ('not-an-email')': {"guestEmail":"not-an-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / 2 request đồng thời'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"guestEmail":"not-an-email"}. Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/4001/vote với guestEmail='not-an-email' (entry mở / 2 request đồng thời): bị chặn HTTP 400 Bad Request do sai định dạng email; VoteCount và ContestVotes không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 156. CON-VOTE-0156 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / entry không tồn tại / lần đầu [CON-VOTE-0156]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 156 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0156 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / entry không tồn tại / lần đầu [CON-VOTE-0156] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / entry không tồn tại / lần đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Trường guestEmail sai định dạng ('not-an-email')': {"guestEmail":"not-an-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / lần đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"guestEmail":"not-an-email"}. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/4001/vote với guestEmail='not-an-email' (entry không tồn tại / lần đầu): bị chặn HTTP 400 Bad Request do sai định dạng email; VoteCount và ContestVotes không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 157. CON-VOTE-0157 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / entry không tồn tại / replay cùng identity [CON-VOTE-0157]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 157 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0157 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / entry không tồn tại / replay cùng identity [CON-VOTE-0157] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / entry không tồn tại / replay cùng identity. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Trường guestEmail sai định dạng ('not-an-email')': {"guestEmail":"not-an-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / replay cùng identity'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"guestEmail":"not-an-email"}. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/4001/vote với guestEmail='not-an-email' (entry không tồn tại / replay cùng identity): bị chặn HTTP 400 Bad Request do sai định dạng email; VoteCount và ContestVotes không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 158. CON-VOTE-0158 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / entry không tồn tại / cookie mới nhưng trùng email [CON-VOTE-0158]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 158 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0158 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / entry không tồn tại / cookie mới nhưng trùng email [CON-VOTE-0158] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / entry không tồn tại / cookie mới nhưng trùng email. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Trường guestEmail sai định dạng ('not-an-email')': {"guestEmail":"not-an-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / cookie mới nhưng trùng email'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"guestEmail":"not-an-email"}. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/4001/vote với guestEmail='not-an-email' (entry không tồn tại / cookie mới nhưng trùng email): bị chặn HTTP 400 Bad Request do sai định dạng email; VoteCount và ContestVotes không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 159. CON-VOTE-0159 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / entry không tồn tại / đổi địa chỉ IP client [CON-VOTE-0159]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 159 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0159 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / entry không tồn tại / đổi địa chỉ IP client [CON-VOTE-0159] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / entry không tồn tại / đổi địa chỉ IP client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Trường guestEmail sai định dạng ('not-an-email')': {"guestEmail":"not-an-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / đổi địa chỉ IP client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"guestEmail":"not-an-email"}. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/4001/vote với guestEmail='not-an-email' (entry không tồn tại / đổi địa chỉ IP client): bị chặn HTTP 400 Bad Request do sai định dạng email; VoteCount và ContestVotes không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 160. CON-VOTE-0160 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / entry không tồn tại / 2 request đồng thời [CON-VOTE-0160]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 160 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0160 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / entry không tồn tại / 2 request đồng thời [CON-VOTE-0160] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / entry không tồn tại / 2 request đồng thời. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Trường guestEmail sai định dạng ('not-an-email')': {"guestEmail":"not-an-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / 2 request đồng thời'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"guestEmail":"not-an-email"}. Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/4001/vote với guestEmail='not-an-email' (entry không tồn tại / 2 request đồng thời): bị chặn HTTP 400 Bad Request do sai định dạng email; VoteCount và ContestVotes không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 161. CON-VOTE-0161 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / contest đã kết thúc / lần đầu [CON-VOTE-0161]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 161 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0161 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / contest đã kết thúc / lần đầu [CON-VOTE-0161] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / contest đã kết thúc / lần đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Trường guestEmail sai định dạng ('not-an-email')': {"guestEmail":"not-an-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / lần đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"guestEmail":"not-an-email"}. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/4001/vote với guestEmail='not-an-email' (contest đã kết thúc / lần đầu): bị chặn HTTP 400 Bad Request do sai định dạng email; VoteCount và ContestVotes không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 162. CON-VOTE-0162 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / contest đã kết thúc / replay cùng identity [CON-VOTE-0162]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 162 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0162 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / contest đã kết thúc / replay cùng identity [CON-VOTE-0162] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / contest đã kết thúc / replay cùng identity. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Trường guestEmail sai định dạng ('not-an-email')': {"guestEmail":"not-an-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / replay cùng identity'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"guestEmail":"not-an-email"}. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/4001/vote với guestEmail='not-an-email' (contest đã kết thúc / replay cùng identity): bị chặn HTTP 400 Bad Request do sai định dạng email; VoteCount và ContestVotes không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 163. CON-VOTE-0163 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / contest đã kết thúc / cookie mới nhưng trùng email [CON-VOTE-0163]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 163 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0163 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / contest đã kết thúc / cookie mới nhưng trùng email [CON-VOTE-0163] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / contest đã kết thúc / cookie mới nhưng trùng email. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Trường guestEmail sai định dạng ('not-an-email')': {"guestEmail":"not-an-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / cookie mới nhưng trùng email'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"guestEmail":"not-an-email"}. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/4001/vote với guestEmail='not-an-email' (contest đã kết thúc / cookie mới nhưng trùng email): bị chặn HTTP 400 Bad Request do sai định dạng email; VoteCount và ContestVotes không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 164. CON-VOTE-0164 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / contest đã kết thúc / đổi địa chỉ IP client [CON-VOTE-0164]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 164 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0164 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / contest đã kết thúc / đổi địa chỉ IP client [CON-VOTE-0164] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / contest đã kết thúc / đổi địa chỉ IP client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Trường guestEmail sai định dạng ('not-an-email')': {"guestEmail":"not-an-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / đổi địa chỉ IP client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"guestEmail":"not-an-email"}. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/4001/vote với guestEmail='not-an-email' (contest đã kết thúc / đổi địa chỉ IP client): bị chặn HTTP 400 Bad Request do sai định dạng email; VoteCount và ContestVotes không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 165. CON-VOTE-0165 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / contest đã kết thúc / 2 request đồng thời [CON-VOTE-0165]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 165 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0165 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / contest đã kết thúc / 2 request đồng thời [CON-VOTE-0165] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Trường guestEmail sai định dạng ('not-an-email') / contest đã kết thúc / 2 request đồng thời. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Trường guestEmail sai định dạng ('not-an-email')': {"guestEmail":"not-an-email"}. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / 2 request đồng thời'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: {"guestEmail":"not-an-email"}. Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/4001/vote với guestEmail='not-an-email' (contest đã kết thúc / 2 request đồng thời): bị chặn HTTP 400 Bad Request do sai định dạng email; VoteCount và ContestVotes không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 166. CON-VOTE-0166 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / entry mở / lần đầu [CON-VOTE-0166]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 166 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0166 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / entry mở / lần đầu [CON-VOTE-0166] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / entry mở / lần đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Body rỗng hoàn toàn (empty/null JSON)': body={} (không truyền guestEmail). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / lần đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: body={} (không truyền guestEmail). Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn bình chọn hợp lệ ('Body rỗng hoàn toàn (empty/null JSON)', 'lần đầu') trên entry đang mở: trả HTTP 200 OK, ghi nhận phiếu đúng định danh (UserId từ JWT), tăng VoteCount +1 và phát 1 sự kiện contest.vote.casted. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 167. CON-VOTE-0167 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / entry mở / replay cùng identity [CON-VOTE-0167]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 167 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0167 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / entry mở / replay cùng identity [CON-VOTE-0167] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / entry mở / replay cùng identity. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Body rỗng hoàn toàn (empty/null JSON)': body={} (không truyền guestEmail). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / replay cùng identity'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: body={} (không truyền guestEmail). Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn bình chọn trên entry đang mở nhưng rơi vào 'replay cùng identity' ('Body rỗng hoàn toàn (empty/null JSON)'): RedisVoteGuard + SQL Unique Index chặn phiếu trùng (HTTP 409/400), VoteCount tuyệt đối không cộng lần 2. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 168. CON-VOTE-0168 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / entry mở / cookie mới nhưng trùng email [CON-VOTE-0168]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 168 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0168 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / entry mở / cookie mới nhưng trùng email [CON-VOTE-0168] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / entry mở / cookie mới nhưng trùng email. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Body rỗng hoàn toàn (empty/null JSON)': body={} (không truyền guestEmail). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / cookie mới nhưng trùng email'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: body={} (không truyền guestEmail). Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn bình chọn trên entry đang mở nhưng rơi vào 'cookie mới nhưng trùng email' ('Body rỗng hoàn toàn (empty/null JSON)'): RedisVoteGuard + SQL Unique Index chặn phiếu trùng (HTTP 409/400), VoteCount tuyệt đối không cộng lần 2. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 169. CON-VOTE-0169 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / entry mở / đổi địa chỉ IP client [CON-VOTE-0169]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 169 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0169 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / entry mở / đổi địa chỉ IP client [CON-VOTE-0169] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / entry mở / đổi địa chỉ IP client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng định danh người bình chọn nhưng đổi sang IP mạng khác. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Body rỗng hoàn toàn (empty/null JSON)': body={} (không truyền guestEmail). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / đổi địa chỉ IP client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: body={} (không truyền guestEmail). Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); cùng định danh người bình chọn nhưng đổi sang IP mạng khác. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn bình chọn hợp lệ ('Body rỗng hoàn toàn (empty/null JSON)', 'đổi địa chỉ IP client') trên entry đang mở: trả HTTP 200 OK, ghi nhận phiếu đúng định danh (UserId từ JWT), tăng VoteCount +1 và phát 1 sự kiện contest.vote.casted. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 170. CON-VOTE-0170 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / entry mở / 2 request đồng thời [CON-VOTE-0170]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 170 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0170 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / entry mở / 2 request đồng thời [CON-VOTE-0170] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / entry mở / 2 request đồng thời. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Body rỗng hoàn toàn (empty/null JSON)': body={} (không truyền guestEmail). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry mở / 2 request đồng thời'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: body={} (không truyền guestEmail). Fixture/precondition: EntryId=4001 thuộc contest đang mở (IsActive=true, chưa hết hạn, chưa có winner); bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gửi 2 request song song ('Body rỗng hoàn toàn (empty/null JSON)') trên entry đang mở: khóa nguyên tử Redis + Unique Constraint SQL chỉ cho phép tối đa 1 request thành công (+1 phiếu, 1 ContestVoteCasted outbox), request còn lại bị từ chối sạch. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 171. CON-VOTE-0171 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / entry không tồn tại / lần đầu [CON-VOTE-0171]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 171 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0171 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / entry không tồn tại / lần đầu [CON-VOTE-0171] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / entry không tồn tại / lần đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Body rỗng hoàn toàn (empty/null JSON)': body={} (không truyền guestEmail). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / lần đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: body={} (không truyền guestEmail). Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/999999/vote ('Body rỗng hoàn toàn (empty/null JSON)', 'lần đầu'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 172. CON-VOTE-0172 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / entry không tồn tại / replay cùng identity [CON-VOTE-0172]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 172 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0172 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / entry không tồn tại / replay cùng identity [CON-VOTE-0172] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / entry không tồn tại / replay cùng identity. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Body rỗng hoàn toàn (empty/null JSON)': body={} (không truyền guestEmail). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / replay cùng identity'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: body={} (không truyền guestEmail). Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/999999/vote ('Body rỗng hoàn toàn (empty/null JSON)', 'replay cùng identity'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 173. CON-VOTE-0173 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / entry không tồn tại / cookie mới nhưng trùng email [CON-VOTE-0173]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 173 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0173 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / entry không tồn tại / cookie mới nhưng trùng email [CON-VOTE-0173] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / entry không tồn tại / cookie mới nhưng trùng email. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Body rỗng hoàn toàn (empty/null JSON)': body={} (không truyền guestEmail). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / cookie mới nhưng trùng email'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: body={} (không truyền guestEmail). Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/999999/vote ('Body rỗng hoàn toàn (empty/null JSON)', 'cookie mới nhưng trùng email'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 174. CON-VOTE-0174 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / entry không tồn tại / đổi địa chỉ IP client [CON-VOTE-0174]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 174 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0174 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / entry không tồn tại / đổi địa chỉ IP client [CON-VOTE-0174] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / entry không tồn tại / đổi địa chỉ IP client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Body rỗng hoàn toàn (empty/null JSON)': body={} (không truyền guestEmail). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / đổi địa chỉ IP client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: body={} (không truyền guestEmail). Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/999999/vote ('Body rỗng hoàn toàn (empty/null JSON)', 'đổi địa chỉ IP client'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 175. CON-VOTE-0175 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / entry không tồn tại / 2 request đồng thời [CON-VOTE-0175]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 175 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0175 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / entry không tồn tại / 2 request đồng thời [CON-VOTE-0175] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / entry không tồn tại / 2 request đồng thời. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: URL trỏ tới EntryId=999999 không có trong ContestEntries; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Body rỗng hoàn toàn (empty/null JSON)': body={} (không truyền guestEmail). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'entry không tồn tại / 2 request đồng thời'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: body={} (không truyền guestEmail). Fixture/precondition: URL trỏ tới EntryId=999999 không có trong ContestEntries; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/999999/vote ('Body rỗng hoàn toàn (empty/null JSON)', '2 request đồng thời'): trả HTTP 404 Not Found; không phát sinh phiếu bầu hay sự kiện Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 176. CON-VOTE-0176 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / contest đã kết thúc / lần đầu [CON-VOTE-0176]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 176 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0176 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / contest đã kết thúc / lần đầu [CON-VOTE-0176] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / contest đã kết thúc / lần đầu. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Body rỗng hoàn toàn (empty/null JSON)': body={} (không truyền guestEmail). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / lần đầu'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: body={} (không truyền guestEmail). Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; định danh người bình chọn (UserId hoặc cookie/email) chưa từng vote trong cuộc thi này. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/4001/vote ('Body rỗng hoàn toàn (empty/null JSON)', 'lần đầu') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 177. CON-VOTE-0177 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / contest đã kết thúc / replay cùng identity [CON-VOTE-0177]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 177 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0177 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / contest đã kết thúc / replay cùng identity [CON-VOTE-0177] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / contest đã kết thúc / replay cùng identity. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Body rỗng hoàn toàn (empty/null JSON)': body={} (không truyền guestEmail). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / replay cùng identity'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: body={} (không truyền guestEmail). Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng UserId hoặc cùng jamesthew_guest_vote/email đã bình chọn trước đó. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/4001/vote ('Body rỗng hoàn toàn (empty/null JSON)', 'replay cùng identity') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 178. CON-VOTE-0178 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / contest đã kết thúc / cookie mới nhưng trùng email [CON-VOTE-0178]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 178 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0178 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / contest đã kết thúc / cookie mới nhưng trùng email [CON-VOTE-0178] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / contest đã kết thúc / cookie mới nhưng trùng email. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Body rỗng hoàn toàn (empty/null JSON)': body={} (không truyền guestEmail). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / cookie mới nhưng trùng email'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: body={} (không truyền guestEmail). Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; xóa/đổi cookie mới nhưng dùng lại cùng địa chỉ email/UserId đã vote. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/4001/vote ('Body rỗng hoàn toàn (empty/null JSON)', 'cookie mới nhưng trùng email') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 179. CON-VOTE-0179 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / contest đã kết thúc / đổi địa chỉ IP client [CON-VOTE-0179]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 179 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0179 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / contest đã kết thúc / đổi địa chỉ IP client [CON-VOTE-0179] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / contest đã kết thúc / đổi địa chỉ IP client. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Body rỗng hoàn toàn (empty/null JSON)': body={} (không truyền guestEmail). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / đổi địa chỉ IP client'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: body={} (không truyền guestEmail). Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; cùng định danh người bình chọn nhưng đổi sang IP mạng khác. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/4001/vote ('Body rỗng hoàn toàn (empty/null JSON)', 'đổi địa chỉ IP client') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 180. CON-VOTE-0180 — Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / contest đã kết thúc / 2 request đồng thời [CON-VOTE-0180]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 180 |
| 2 | **ID/Mã kiểm thử** | CON-VOTE-0180 |
| 3 | **Tên kiểm thử** | Bình chọn, cookie Guest và chống vote trùng [POST /api/contests/entries/4001/vote] — Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / contest đã kết thúc / 2 request đồng thời [CON-VOTE-0180] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Bình chọn, cookie Guest và chống vote trùng tại POST /api/contests/entries/4001/vote với Member còn hạn / Body rỗng hoàn toàn (empty/null JSON) / contest đã kết thúc / 2 request đồng thời. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/contests/entries/4001/vote với vector 'Body rỗng hoàn toàn (empty/null JSON)': body={} (không truyền guestEmail). 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'contest đã kết thúc / 2 request đồng thời'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: body={} (không truyền guestEmail). Fixture/precondition: EntryId=4001 thuộc contest đã đóng hoặc quá EndDate; bắn 2 request POST /vote song song cùng 1 định danh vào cùng thời điểm. Route/action: POST /api/contests/entries/4001/vote. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/contests/entries/4001/vote ('Body rỗng hoàn toàn (empty/null JSON)', '2 request đồng thời') khi cuộc thi đã kết thúc: trả HTTP 400 Bad Request (hết thời hạn bình chọn); VoteCount giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Controllers/ContestsController.cs; ContestApplicationService.VoteAsync; RedisVoteGuard. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |
