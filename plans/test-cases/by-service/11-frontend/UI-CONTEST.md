# UI-CONTEST — Trang cuộc thi `/contests`, chi tiết `/contests/:id`, nộp bài, bình chọn & SignalR live vote

- **Service / Ứng dụng:** `11-frontend` — React 18 + Vite SPA (`frontend/src/`)
- **Phạm vi trang & thành phần:** `ContestsPage`, `ContestDetailPage`, `ContestSubmitModal`, `ContestVotingModal`, `ContestGuestVoteModal`, `subscribeToContestVotes`
- **Mã nguồn đối chiếu:** `frontend/src/pages/public/ContestsPage.jsx`, `frontend/src/pages/public/ContestDetailPage.jsx`, `frontend/src/pages/public/contests/*.jsx`
- **Fixture chuẩn:** Lọc trạng thái/loại/tìm kiếm, deep-link `?id=`, nộp bài RECIPE/TIP (Guest vs Member), chống vote trùng 409, sự kiện realtime `contestVoteUpdated` lọc đúng `contestId`.
- **Tổng số test case:** **200** (`Critical`: 100 · `Major`: 85 · `Minor`: 15)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `UI-CONTEST-0001` | /contests [Guest] — Tải danh sách cuộc thi (GET /api/contests) và làm giàu Hall of Fame từ /api/announcements [UI-CONTEST-0001] | Critical | Untested |
| 2 | `UI-CONTEST-0002` | /contests [Member active] — Tải danh sách cuộc thi (GET /api/contests) và làm giàu Hall of Fame từ /api/announcements [UI-CONTEST-0002] | Critical | Untested |
| 3 | `UI-CONTEST-0003` | /contests [Member expired] — Tải danh sách cuộc thi (GET /api/contests) và làm giàu Hall of Fame từ /api/announcements [UI-CONTEST-0003] | Critical | Untested |
| 4 | `UI-CONTEST-0004` | /contests [Chef] — Tải danh sách cuộc thi (GET /api/contests) và làm giàu Hall of Fame từ /api/announcements [UI-CONTEST-0004] | Critical | Untested |
| 5 | `UI-CONTEST-0005` | /contests [Admin] — Tải danh sách cuộc thi (GET /api/contests) và làm giàu Hall of Fame từ /api/announcements [UI-CONTEST-0005] | Critical | Untested |
| 6 | `UI-CONTEST-0006` | /contests [Guest] — Lỗi /api/announcements không làm sập trang /contests (optional Hall of Fame enrichment) [UI-CONTEST-0006] | Major | Untested |
| 7 | `UI-CONTEST-0007` | /contests [Member active] — Lỗi /api/announcements không làm sập trang /contests (optional Hall of Fame enrichment) [UI-CONTEST-0007] | Major | Untested |
| 8 | `UI-CONTEST-0008` | /contests [Member expired] — Lỗi /api/announcements không làm sập trang /contests (optional Hall of Fame enrichment) [UI-CONTEST-0008] | Major | Untested |
| 9 | `UI-CONTEST-0009` | /contests [Chef] — Lỗi /api/announcements không làm sập trang /contests (optional Hall of Fame enrichment) [UI-CONTEST-0009] | Major | Untested |
| 10 | `UI-CONTEST-0010` | /contests [Admin] — Lỗi /api/announcements không làm sập trang /contests (optional Hall of Fame enrichment) [UI-CONTEST-0010] | Major | Untested |
| 11 | `UI-CONTEST-0011` | /contests [Guest] — Lỗi GET /api/contests (500/offline) hiển thị lỗi thân thiện và tắt skeleton [UI-CONTEST-0011] | Critical | Untested |
| 12 | `UI-CONTEST-0012` | /contests [Member active] — Lỗi GET /api/contests (500/offline) hiển thị lỗi thân thiện và tắt skeleton [UI-CONTEST-0012] | Critical | Untested |
| 13 | `UI-CONTEST-0013` | /contests [Member expired] — Lỗi GET /api/contests (500/offline) hiển thị lỗi thân thiện và tắt skeleton [UI-CONTEST-0013] | Critical | Untested |
| 14 | `UI-CONTEST-0014` | /contests [Chef] — Lỗi GET /api/contests (500/offline) hiển thị lỗi thân thiện và tắt skeleton [UI-CONTEST-0014] | Critical | Untested |
| 15 | `UI-CONTEST-0015` | /contests [Admin] — Lỗi GET /api/contests (500/offline) hiển thị lỗi thân thiện và tắt skeleton [UI-CONTEST-0015] | Critical | Untested |
| 16 | `UI-CONTEST-0016` | /contests [Guest] — Danh sách cuộc thi rỗng [] hiển thị Empty State gọn gàng [UI-CONTEST-0016] | Major | Untested |
| 17 | `UI-CONTEST-0017` | /contests [Member active] — Danh sách cuộc thi rỗng [] hiển thị Empty State gọn gàng [UI-CONTEST-0017] | Major | Untested |
| 18 | `UI-CONTEST-0018` | /contests [Member expired] — Danh sách cuộc thi rỗng [] hiển thị Empty State gọn gàng [UI-CONTEST-0018] | Major | Untested |
| 19 | `UI-CONTEST-0019` | /contests [Chef] — Danh sách cuộc thi rỗng [] hiển thị Empty State gọn gàng [UI-CONTEST-0019] | Major | Untested |
| 20 | `UI-CONTEST-0020` | /contests [Admin] — Danh sách cuộc thi rỗng [] hiển thị Empty State gọn gàng [UI-CONTEST-0020] | Major | Untested |
| 21 | `UI-CONTEST-0021` | /contests [Guest] — Lọc theo trạng thái (ALL / ACTIVE / ENDED) và loại cuộc thi (ALL / RECIPE / TIP) [UI-CONTEST-0021] | Major | Untested |
| 22 | `UI-CONTEST-0022` | /contests [Member active] — Lọc theo trạng thái (ALL / ACTIVE / ENDED) và loại cuộc thi (ALL / RECIPE / TIP) [UI-CONTEST-0022] | Major | Untested |
| 23 | `UI-CONTEST-0023` | /contests [Member expired] — Lọc theo trạng thái (ALL / ACTIVE / ENDED) và loại cuộc thi (ALL / RECIPE / TIP) [UI-CONTEST-0023] | Major | Untested |
| 24 | `UI-CONTEST-0024` | /contests [Chef] — Lọc theo trạng thái (ALL / ACTIVE / ENDED) và loại cuộc thi (ALL / RECIPE / TIP) [UI-CONTEST-0024] | Major | Untested |
| 25 | `UI-CONTEST-0025` | /contests [Admin] — Lọc theo trạng thái (ALL / ACTIVE / ENDED) và loại cuộc thi (ALL / RECIPE / TIP) [UI-CONTEST-0025] | Major | Untested |
| 26 | `UI-CONTEST-0026` | /contests [Guest] — Tìm kiếm cuộc thi theo từ khóa tiêu đề/mô tả và sắp xếp (FEATURED / NEWEST / ENDING_SOON) [UI-CONTEST-0026] | Major | Untested |
| 27 | `UI-CONTEST-0027` | /contests [Member active] — Tìm kiếm cuộc thi theo từ khóa tiêu đề/mô tả và sắp xếp (FEATURED / NEWEST / ENDING_SOON) [UI-CONTEST-0027] | Major | Untested |
| 28 | `UI-CONTEST-0028` | /contests [Member expired] — Tìm kiếm cuộc thi theo từ khóa tiêu đề/mô tả và sắp xếp (FEATURED / NEWEST / ENDING_SOON) [UI-CONTEST-0028] | Major | Untested |
| 29 | `UI-CONTEST-0029` | /contests [Chef] — Tìm kiếm cuộc thi theo từ khóa tiêu đề/mô tả và sắp xếp (FEATURED / NEWEST / ENDING_SOON) [UI-CONTEST-0029] | Major | Untested |
| 30 | `UI-CONTEST-0030` | /contests [Admin] — Tìm kiếm cuộc thi theo từ khóa tiêu đề/mô tả và sắp xếp (FEATURED / NEWEST / ENDING_SOON) [UI-CONTEST-0030] | Major | Untested |
| 31 | `UI-CONTEST-0031` | /contests [Guest] — Tự động mở ContestSubmitModal khi truy cập /contests?id=3001 với cuộc thi đang active [UI-CONTEST-0031] | Major | Untested |
| 32 | `UI-CONTEST-0032` | /contests [Member active] — Tự động mở ContestSubmitModal khi truy cập /contests?id=3001 với cuộc thi đang active [UI-CONTEST-0032] | Major | Untested |
| 33 | `UI-CONTEST-0033` | /contests [Member expired] — Tự động mở ContestSubmitModal khi truy cập /contests?id=3001 với cuộc thi đang active [UI-CONTEST-0033] | Major | Untested |
| 34 | `UI-CONTEST-0034` | /contests [Chef] — Tự động mở ContestSubmitModal khi truy cập /contests?id=3001 với cuộc thi đang active [UI-CONTEST-0034] | Major | Untested |
| 35 | `UI-CONTEST-0035` | /contests [Admin] — Tự động mở ContestSubmitModal khi truy cập /contests?id=3001 với cuộc thi đang active [UI-CONTEST-0035] | Major | Untested |
| 36 | `UI-CONTEST-0036` | /contests [Guest] — Không tự mở modal nộp bài khi /contests?id=3002 trỏ tới cuộc thi đã kết thúc hoặc ID không tồn tại [UI-CONTEST-0036] | Minor | Untested |
| 37 | `UI-CONTEST-0037` | /contests [Member active] — Không tự mở modal nộp bài khi /contests?id=3002 trỏ tới cuộc thi đã kết thúc hoặc ID không tồn tại [UI-CONTEST-0037] | Minor | Untested |
| 38 | `UI-CONTEST-0038` | /contests [Member expired] — Không tự mở modal nộp bài khi /contests?id=3002 trỏ tới cuộc thi đã kết thúc hoặc ID không tồn tại [UI-CONTEST-0038] | Minor | Untested |
| 39 | `UI-CONTEST-0039` | /contests [Chef] — Không tự mở modal nộp bài khi /contests?id=3002 trỏ tới cuộc thi đã kết thúc hoặc ID không tồn tại [UI-CONTEST-0039] | Minor | Untested |
| 40 | `UI-CONTEST-0040` | /contests [Admin] — Không tự mở modal nộp bài khi /contests?id=3002 trỏ tới cuộc thi đã kết thúc hoặc ID không tồn tại [UI-CONTEST-0040] | Minor | Untested |
| 41 | `UI-CONTEST-0041` | /contests [Guest] — Nộp bài dự thi cuộc thi loại RECIPE thành công và tăng entryCount lạc quan (+1) [UI-CONTEST-0041] | Critical | Untested |
| 42 | `UI-CONTEST-0042` | /contests [Member active] — Nộp bài dự thi cuộc thi loại RECIPE thành công và tăng entryCount lạc quan (+1) [UI-CONTEST-0042] | Critical | Untested |
| 43 | `UI-CONTEST-0043` | /contests [Member expired] — Nộp bài dự thi cuộc thi loại RECIPE thành công và tăng entryCount lạc quan (+1) [UI-CONTEST-0043] | Critical | Untested |
| 44 | `UI-CONTEST-0044` | /contests [Chef] — Nộp bài dự thi cuộc thi loại RECIPE thành công và tăng entryCount lạc quan (+1) [UI-CONTEST-0044] | Critical | Untested |
| 45 | `UI-CONTEST-0045` | /contests [Admin] — Nộp bài dự thi cuộc thi loại RECIPE thành công và tăng entryCount lạc quan (+1) [UI-CONTEST-0045] | Critical | Untested |
| 46 | `UI-CONTEST-0046` | /contests [Guest] — Nộp bài dự thi cuộc thi loại TIP thành công với tipContent [UI-CONTEST-0046] | Critical | Untested |
| 47 | `UI-CONTEST-0047` | /contests [Member active] — Nộp bài dự thi cuộc thi loại TIP thành công với tipContent [UI-CONTEST-0047] | Critical | Untested |
| 48 | `UI-CONTEST-0048` | /contests [Member expired] — Nộp bài dự thi cuộc thi loại TIP thành công với tipContent [UI-CONTEST-0048] | Critical | Untested |
| 49 | `UI-CONTEST-0049` | /contests [Chef] — Nộp bài dự thi cuộc thi loại TIP thành công với tipContent [UI-CONTEST-0049] | Critical | Untested |
| 50 | `UI-CONTEST-0050` | /contests [Admin] — Nộp bài dự thi cuộc thi loại TIP thành công với tipContent [UI-CONTEST-0050] | Critical | Untested |
| 51 | `UI-CONTEST-0051` | /contests [Guest] — Validation nộp bài: chặn khi thiếu tiêu đề bài dự thi (title rỗng/khoảng trắng) [UI-CONTEST-0051] | Critical | Untested |
| 52 | `UI-CONTEST-0052` | /contests [Member active] — Validation nộp bài: chặn khi thiếu tiêu đề bài dự thi (title rỗng/khoảng trắng) [UI-CONTEST-0052] | Critical | Untested |
| 53 | `UI-CONTEST-0053` | /contests [Member expired] — Validation nộp bài: chặn khi thiếu tiêu đề bài dự thi (title rỗng/khoảng trắng) [UI-CONTEST-0053] | Critical | Untested |
| 54 | `UI-CONTEST-0054` | /contests [Chef] — Validation nộp bài: chặn khi thiếu tiêu đề bài dự thi (title rỗng/khoảng trắng) [UI-CONTEST-0054] | Critical | Untested |
| 55 | `UI-CONTEST-0055` | /contests [Admin] — Validation nộp bài: chặn khi thiếu tiêu đề bài dự thi (title rỗng/khoảng trắng) [UI-CONTEST-0055] | Critical | Untested |
| 56 | `UI-CONTEST-0056` | /contests [Guest] — Hiển thị và kiểm tra trường định danh người dự thi (guestName/guestEmail vs JWT user) trong ContestSubmitModal [UI-CONTEST-0056] | Critical | Untested |
| 57 | `UI-CONTEST-0057` | /contests [Member active] — Hiển thị và kiểm tra trường định danh người dự thi (guestName/guestEmail vs JWT user) trong ContestSubmitModal [UI-CONTEST-0057] | Critical | Untested |
| 58 | `UI-CONTEST-0058` | /contests [Member expired] — Hiển thị và kiểm tra trường định danh người dự thi (guestName/guestEmail vs JWT user) trong ContestSubmitModal [UI-CONTEST-0058] | Critical | Untested |
| 59 | `UI-CONTEST-0059` | /contests [Chef] — Hiển thị và kiểm tra trường định danh người dự thi (guestName/guestEmail vs JWT user) trong ContestSubmitModal [UI-CONTEST-0059] | Critical | Untested |
| 60 | `UI-CONTEST-0060` | /contests [Admin] — Hiển thị và kiểm tra trường định danh người dự thi (guestName/guestEmail vs JWT user) trong ContestSubmitModal [UI-CONTEST-0060] | Critical | Untested |
| 61 | `UI-CONTEST-0061` | /contests [Guest] — Validation nộp bài RECIPE: chặn khi thiếu ingredients hoặc cookingProcedure [UI-CONTEST-0061] | Critical | Untested |
| 62 | `UI-CONTEST-0062` | /contests [Member active] — Validation nộp bài RECIPE: chặn khi thiếu ingredients hoặc cookingProcedure [UI-CONTEST-0062] | Critical | Untested |
| 63 | `UI-CONTEST-0063` | /contests [Member expired] — Validation nộp bài RECIPE: chặn khi thiếu ingredients hoặc cookingProcedure [UI-CONTEST-0063] | Critical | Untested |
| 64 | `UI-CONTEST-0064` | /contests [Chef] — Validation nộp bài RECIPE: chặn khi thiếu ingredients hoặc cookingProcedure [UI-CONTEST-0064] | Critical | Untested |
| 65 | `UI-CONTEST-0065` | /contests [Admin] — Validation nộp bài RECIPE: chặn khi thiếu ingredients hoặc cookingProcedure [UI-CONTEST-0065] | Critical | Untested |
| 66 | `UI-CONTEST-0066` | /contests [Guest] — Validation nộp bài TIP: chặn khi thiếu tipContent [UI-CONTEST-0066] | Critical | Untested |
| 67 | `UI-CONTEST-0067` | /contests [Member active] — Validation nộp bài TIP: chặn khi thiếu tipContent [UI-CONTEST-0067] | Critical | Untested |
| 68 | `UI-CONTEST-0068` | /contests [Member expired] — Validation nộp bài TIP: chặn khi thiếu tipContent [UI-CONTEST-0068] | Critical | Untested |
| 69 | `UI-CONTEST-0069` | /contests [Chef] — Validation nộp bài TIP: chặn khi thiếu tipContent [UI-CONTEST-0069] | Critical | Untested |
| 70 | `UI-CONTEST-0070` | /contests [Admin] — Validation nộp bài TIP: chặn khi thiếu tipContent [UI-CONTEST-0070] | Critical | Untested |
| 71 | `UI-CONTEST-0071` | /contests [Guest] — Kiểm tra contract payload định danh khi gửi POST /api/contests/:id/entries lên backend [UI-CONTEST-0071] | Critical | Untested |
| 72 | `UI-CONTEST-0072` | /contests [Member active] — Kiểm tra contract payload định danh khi gửi POST /api/contests/:id/entries lên backend [UI-CONTEST-0072] | Critical | Untested |
| 73 | `UI-CONTEST-0073` | /contests [Member expired] — Kiểm tra contract payload định danh khi gửi POST /api/contests/:id/entries lên backend [UI-CONTEST-0073] | Critical | Untested |
| 74 | `UI-CONTEST-0074` | /contests [Chef] — Kiểm tra contract payload định danh khi gửi POST /api/contests/:id/entries lên backend [UI-CONTEST-0074] | Critical | Untested |
| 75 | `UI-CONTEST-0075` | /contests [Admin] — Kiểm tra contract payload định danh khi gửi POST /api/contests/:id/entries lên backend [UI-CONTEST-0075] | Critical | Untested |
| 76 | `UI-CONTEST-0076` | /contests [Guest] — API nộp bài trả 400/409 (cuộc thi vừa hết hạn hoặc trùng bài) hiển thị đúng lỗi server [UI-CONTEST-0076] | Major | Untested |
| 77 | `UI-CONTEST-0077` | /contests [Member active] — API nộp bài trả 400/409 (cuộc thi vừa hết hạn hoặc trùng bài) hiển thị đúng lỗi server [UI-CONTEST-0077] | Major | Untested |
| 78 | `UI-CONTEST-0078` | /contests [Member expired] — API nộp bài trả 400/409 (cuộc thi vừa hết hạn hoặc trùng bài) hiển thị đúng lỗi server [UI-CONTEST-0078] | Major | Untested |
| 79 | `UI-CONTEST-0079` | /contests [Chef] — API nộp bài trả 400/409 (cuộc thi vừa hết hạn hoặc trùng bài) hiển thị đúng lỗi server [UI-CONTEST-0079] | Major | Untested |
| 80 | `UI-CONTEST-0080` | /contests [Admin] — API nộp bài trả 400/409 (cuộc thi vừa hết hạn hoặc trùng bài) hiển thị đúng lỗi server [UI-CONTEST-0080] | Major | Untested |
| 81 | `UI-CONTEST-0081` | /contests [Guest] — Đóng ContestSubmitModal và ContestVotingModal bằng phím Escape trả focus về nút kích hoạt [UI-CONTEST-0081] | Major | Untested |
| 82 | `UI-CONTEST-0082` | /contests [Member active] — Đóng ContestSubmitModal và ContestVotingModal bằng phím Escape trả focus về nút kích hoạt [UI-CONTEST-0082] | Major | Untested |
| 83 | `UI-CONTEST-0083` | /contests [Member expired] — Đóng ContestSubmitModal và ContestVotingModal bằng phím Escape trả focus về nút kích hoạt [UI-CONTEST-0083] | Major | Untested |
| 84 | `UI-CONTEST-0084` | /contests [Chef] — Đóng ContestSubmitModal và ContestVotingModal bằng phím Escape trả focus về nút kích hoạt [UI-CONTEST-0084] | Major | Untested |
| 85 | `UI-CONTEST-0085` | /contests [Admin] — Đóng ContestSubmitModal và ContestVotingModal bằng phím Escape trả focus về nút kích hoạt [UI-CONTEST-0085] | Major | Untested |
| 86 | `UI-CONTEST-0086` | /contests [Guest] — Chống bấm đúp nút Submit Entry khi submitting=true [UI-CONTEST-0086] | Critical | Untested |
| 87 | `UI-CONTEST-0087` | /contests [Member active] — Chống bấm đúp nút Submit Entry khi submitting=true [UI-CONTEST-0087] | Critical | Untested |
| 88 | `UI-CONTEST-0088` | /contests [Member expired] — Chống bấm đúp nút Submit Entry khi submitting=true [UI-CONTEST-0088] | Critical | Untested |
| 89 | `UI-CONTEST-0089` | /contests [Chef] — Chống bấm đúp nút Submit Entry khi submitting=true [UI-CONTEST-0089] | Critical | Untested |
| 90 | `UI-CONTEST-0090` | /contests [Admin] — Chống bấm đúp nút Submit Entry khi submitting=true [UI-CONTEST-0090] | Critical | Untested |
| 91 | `UI-CONTEST-0091` | /contests [Guest] — Cuộc thi đã hết hạn (isContestEnded=true): khóa nộp bài mới và hiển thị người thắng cuộc (nếu có) [UI-CONTEST-0091] | Major | Untested |
| 92 | `UI-CONTEST-0092` | /contests [Member active] — Cuộc thi đã hết hạn (isContestEnded=true): khóa nộp bài mới và hiển thị người thắng cuộc (nếu có) [UI-CONTEST-0092] | Major | Untested |
| 93 | `UI-CONTEST-0093` | /contests [Member expired] — Cuộc thi đã hết hạn (isContestEnded=true): khóa nộp bài mới và hiển thị người thắng cuộc (nếu có) [UI-CONTEST-0093] | Major | Untested |
| 94 | `UI-CONTEST-0094` | /contests [Chef] — Cuộc thi đã hết hạn (isContestEnded=true): khóa nộp bài mới và hiển thị người thắng cuộc (nếu có) [UI-CONTEST-0094] | Major | Untested |
| 95 | `UI-CONTEST-0095` | /contests [Admin] — Cuộc thi đã hết hạn (isContestEnded=true): khóa nộp bài mới và hiển thị người thắng cuộc (nếu có) [UI-CONTEST-0095] | Major | Untested |
| 96 | `UI-CONTEST-0096` | /contests [Guest] — Hiển thị chuỗi XSS sentinel trong tên cuộc thi hoặc tên bài dự thi dưới dạng văn bản thuần [UI-CONTEST-0096] | Critical | Untested |
| 97 | `UI-CONTEST-0097` | /contests [Member active] — Hiển thị chuỗi XSS sentinel trong tên cuộc thi hoặc tên bài dự thi dưới dạng văn bản thuần [UI-CONTEST-0097] | Critical | Untested |
| 98 | `UI-CONTEST-0098` | /contests [Member expired] — Hiển thị chuỗi XSS sentinel trong tên cuộc thi hoặc tên bài dự thi dưới dạng văn bản thuần [UI-CONTEST-0098] | Critical | Untested |
| 99 | `UI-CONTEST-0099` | /contests [Chef] — Hiển thị chuỗi XSS sentinel trong tên cuộc thi hoặc tên bài dự thi dưới dạng văn bản thuần [UI-CONTEST-0099] | Critical | Untested |
| 100 | `UI-CONTEST-0100` | /contests [Admin] — Hiển thị chuỗi XSS sentinel trong tên cuộc thi hoặc tên bài dự thi dưới dạng văn bản thuần [UI-CONTEST-0100] | Critical | Untested |
| 101 | `UI-CONTEST-0101` | /contests/:id [Guest] — Tải đồng thời chi tiết cuộc thi và danh sách bài dự thi cộng đồng sắp xếp theo lượt bình chọn [UI-CONTEST-0101] | Critical | Untested |
| 102 | `UI-CONTEST-0102` | /contests/:id [Member active] — Tải đồng thời chi tiết cuộc thi và danh sách bài dự thi cộng đồng sắp xếp theo lượt bình chọn [UI-CONTEST-0102] | Critical | Untested |
| 103 | `UI-CONTEST-0103` | /contests/:id [Member expired] — Tải đồng thời chi tiết cuộc thi và danh sách bài dự thi cộng đồng sắp xếp theo lượt bình chọn [UI-CONTEST-0103] | Critical | Untested |
| 104 | `UI-CONTEST-0104` | /contests/:id [Chef] — Tải đồng thời chi tiết cuộc thi và danh sách bài dự thi cộng đồng sắp xếp theo lượt bình chọn [UI-CONTEST-0104] | Critical | Untested |
| 105 | `UI-CONTEST-0105` | /contests/:id [Admin] — Tải đồng thời chi tiết cuộc thi và danh sách bài dự thi cộng đồng sắp xếp theo lượt bình chọn [UI-CONTEST-0105] | Critical | Untested |
| 106 | `UI-CONTEST-0106` | /contests/:id [Guest] — Đảo chiều sắp xếp bài dự thi (Top Votes <-> Newest) qua handleToggleSort [UI-CONTEST-0106] | Major | Untested |
| 107 | `UI-CONTEST-0107` | /contests/:id [Member active] — Đảo chiều sắp xếp bài dự thi (Top Votes <-> Newest) qua handleToggleSort [UI-CONTEST-0107] | Major | Untested |
| 108 | `UI-CONTEST-0108` | /contests/:id [Member expired] — Đảo chiều sắp xếp bài dự thi (Top Votes <-> Newest) qua handleToggleSort [UI-CONTEST-0108] | Major | Untested |
| 109 | `UI-CONTEST-0109` | /contests/:id [Chef] — Đảo chiều sắp xếp bài dự thi (Top Votes <-> Newest) qua handleToggleSort [UI-CONTEST-0109] | Major | Untested |
| 110 | `UI-CONTEST-0110` | /contests/:id [Admin] — Đảo chiều sắp xếp bài dự thi (Top Votes <-> Newest) qua handleToggleSort [UI-CONTEST-0110] | Major | Untested |
| 111 | `UI-CONTEST-0111` | /contests/:id [Guest] — Lỗi mạng khi đảo chiều sắp xếp hiển thị voteMessage type='danger' mà không xóa danh sách cũ [UI-CONTEST-0111] | Major | Untested |
| 112 | `UI-CONTEST-0112` | /contests/:id [Member active] — Lỗi mạng khi đảo chiều sắp xếp hiển thị voteMessage type='danger' mà không xóa danh sách cũ [UI-CONTEST-0112] | Major | Untested |
| 113 | `UI-CONTEST-0113` | /contests/:id [Member expired] — Lỗi mạng khi đảo chiều sắp xếp hiển thị voteMessage type='danger' mà không xóa danh sách cũ [UI-CONTEST-0113] | Major | Untested |
| 114 | `UI-CONTEST-0114` | /contests/:id [Chef] — Lỗi mạng khi đảo chiều sắp xếp hiển thị voteMessage type='danger' mà không xóa danh sách cũ [UI-CONTEST-0114] | Major | Untested |
| 115 | `UI-CONTEST-0115` | /contests/:id [Admin] — Lỗi mạng khi đảo chiều sắp xếp hiển thị voteMessage type='danger' mà không xóa danh sách cũ [UI-CONTEST-0115] | Major | Untested |
| 116 | `UI-CONTEST-0116` | /contests/:id [Guest] — Luồng bình chọn bài dự thi hợp lệ (POST /api/contests/entries/:entryId/vote) [UI-CONTEST-0116] | Critical | Untested |
| 117 | `UI-CONTEST-0117` | /contests/:id [Member active] — Luồng bình chọn bài dự thi hợp lệ (POST /api/contests/entries/:entryId/vote) [UI-CONTEST-0117] | Critical | Untested |
| 118 | `UI-CONTEST-0118` | /contests/:id [Member expired] — Luồng bình chọn bài dự thi hợp lệ (POST /api/contests/entries/:entryId/vote) [UI-CONTEST-0118] | Critical | Untested |
| 119 | `UI-CONTEST-0119` | /contests/:id [Chef] — Luồng bình chọn bài dự thi hợp lệ (POST /api/contests/entries/:entryId/vote) [UI-CONTEST-0119] | Critical | Untested |
| 120 | `UI-CONTEST-0120` | /contests/:id [Admin] — Luồng bình chọn bài dự thi hợp lệ (POST /api/contests/entries/:entryId/vote) [UI-CONTEST-0120] | Critical | Untested |
| 121 | `UI-CONTEST-0121` | /contests/:id [Guest] — Kiểm tra cơ chế xác thực người bình chọn khi bấm nút Vote trên bài dự thi [UI-CONTEST-0121] | Critical | Untested |
| 122 | `UI-CONTEST-0122` | /contests/:id [Member active] — Kiểm tra cơ chế xác thực người bình chọn khi bấm nút Vote trên bài dự thi [UI-CONTEST-0122] | Critical | Untested |
| 123 | `UI-CONTEST-0123` | /contests/:id [Member expired] — Kiểm tra cơ chế xác thực người bình chọn khi bấm nút Vote trên bài dự thi [UI-CONTEST-0123] | Critical | Untested |
| 124 | `UI-CONTEST-0124` | /contests/:id [Chef] — Kiểm tra cơ chế xác thực người bình chọn khi bấm nút Vote trên bài dự thi [UI-CONTEST-0124] | Critical | Untested |
| 125 | `UI-CONTEST-0125` | /contests/:id [Admin] — Kiểm tra cơ chế xác thực người bình chọn khi bấm nút Vote trên bài dự thi [UI-CONTEST-0125] | Critical | Untested |
| 126 | `UI-CONTEST-0126` | /contests/:id [Guest] — Chống bình chọn trùng (API trả 409 Already Voted): giữ nguyên voteCount và báo cảnh báo [UI-CONTEST-0126] | Critical | Untested |
| 127 | `UI-CONTEST-0127` | /contests/:id [Member active] — Chống bình chọn trùng (API trả 409 Already Voted): giữ nguyên voteCount và báo cảnh báo [UI-CONTEST-0127] | Critical | Untested |
| 128 | `UI-CONTEST-0128` | /contests/:id [Member expired] — Chống bình chọn trùng (API trả 409 Already Voted): giữ nguyên voteCount và báo cảnh báo [UI-CONTEST-0128] | Critical | Untested |
| 129 | `UI-CONTEST-0129` | /contests/:id [Chef] — Chống bình chọn trùng (API trả 409 Already Voted): giữ nguyên voteCount và báo cảnh báo [UI-CONTEST-0129] | Critical | Untested |
| 130 | `UI-CONTEST-0130` | /contests/:id [Admin] — Chống bình chọn trùng (API trả 409 Already Voted): giữ nguyên voteCount và báo cảnh báo [UI-CONTEST-0130] | Critical | Untested |
| 131 | `UI-CONTEST-0131` | /contests/:id [Guest] — Bình chọn cho cuộc thi đã kết thúc (EndDate đã qua) bị khóa hoặc báo lỗi rõ ràng [UI-CONTEST-0131] | Major | Untested |
| 132 | `UI-CONTEST-0132` | /contests/:id [Member active] — Bình chọn cho cuộc thi đã kết thúc (EndDate đã qua) bị khóa hoặc báo lỗi rõ ràng [UI-CONTEST-0132] | Major | Untested |
| 133 | `UI-CONTEST-0133` | /contests/:id [Member expired] — Bình chọn cho cuộc thi đã kết thúc (EndDate đã qua) bị khóa hoặc báo lỗi rõ ràng [UI-CONTEST-0133] | Major | Untested |
| 134 | `UI-CONTEST-0134` | /contests/:id [Chef] — Bình chọn cho cuộc thi đã kết thúc (EndDate đã qua) bị khóa hoặc báo lỗi rõ ràng [UI-CONTEST-0134] | Major | Untested |
| 135 | `UI-CONTEST-0135` | /contests/:id [Admin] — Bình chọn cho cuộc thi đã kết thúc (EndDate đã qua) bị khóa hoặc báo lỗi rõ ràng [UI-CONTEST-0135] | Major | Untested |
| 136 | `UI-CONTEST-0136` | /contests/:id [Guest] — Nhận sự kiện realtime contestVoteUpdated qua SignalR /hub/contests cập nhật voteCount và thứ hạng [UI-CONTEST-0136] | Critical | Untested |
| 137 | `UI-CONTEST-0137` | /contests/:id [Member active] — Nhận sự kiện realtime contestVoteUpdated qua SignalR /hub/contests cập nhật voteCount và thứ hạng [UI-CONTEST-0137] | Critical | Untested |
| 138 | `UI-CONTEST-0138` | /contests/:id [Member expired] — Nhận sự kiện realtime contestVoteUpdated qua SignalR /hub/contests cập nhật voteCount và thứ hạng [UI-CONTEST-0138] | Critical | Untested |
| 139 | `UI-CONTEST-0139` | /contests/:id [Chef] — Nhận sự kiện realtime contestVoteUpdated qua SignalR /hub/contests cập nhật voteCount và thứ hạng [UI-CONTEST-0139] | Critical | Untested |
| 140 | `UI-CONTEST-0140` | /contests/:id [Admin] — Nhận sự kiện realtime contestVoteUpdated qua SignalR /hub/contests cập nhật voteCount và thứ hạng [UI-CONTEST-0140] | Critical | Untested |
| 141 | `UI-CONTEST-0141` | /contests/:id [Guest] — Bỏ qua sự kiện contestVoteUpdated của cuộc thi khác (eventContestId !== contestId) [UI-CONTEST-0141] | Critical | Untested |
| 142 | `UI-CONTEST-0142` | /contests/:id [Member active] — Bỏ qua sự kiện contestVoteUpdated của cuộc thi khác (eventContestId !== contestId) [UI-CONTEST-0142] | Critical | Untested |
| 143 | `UI-CONTEST-0143` | /contests/:id [Member expired] — Bỏ qua sự kiện contestVoteUpdated của cuộc thi khác (eventContestId !== contestId) [UI-CONTEST-0143] | Critical | Untested |
| 144 | `UI-CONTEST-0144` | /contests/:id [Chef] — Bỏ qua sự kiện contestVoteUpdated của cuộc thi khác (eventContestId !== contestId) [UI-CONTEST-0144] | Critical | Untested |
| 145 | `UI-CONTEST-0145` | /contests/:id [Admin] — Bỏ qua sự kiện contestVoteUpdated của cuộc thi khác (eventContestId !== contestId) [UI-CONTEST-0145] | Critical | Untested |
| 146 | `UI-CONTEST-0146` | /contests/:id [Guest] — Mất kết nối và tự kết nối lại SignalR /hub/contests: cập nhật liveVoteFeedActive và gọi lại JoinContestChannel [UI-CONTEST-0146] | Major | Untested |
| 147 | `UI-CONTEST-0147` | /contests/:id [Member active] — Mất kết nối và tự kết nối lại SignalR /hub/contests: cập nhật liveVoteFeedActive và gọi lại JoinContestChannel [UI-CONTEST-0147] | Major | Untested |
| 148 | `UI-CONTEST-0148` | /contests/:id [Member expired] — Mất kết nối và tự kết nối lại SignalR /hub/contests: cập nhật liveVoteFeedActive và gọi lại JoinContestChannel [UI-CONTEST-0148] | Major | Untested |
| 149 | `UI-CONTEST-0149` | /contests/:id [Chef] — Mất kết nối và tự kết nối lại SignalR /hub/contests: cập nhật liveVoteFeedActive và gọi lại JoinContestChannel [UI-CONTEST-0149] | Major | Untested |
| 150 | `UI-CONTEST-0150` | /contests/:id [Admin] — Mất kết nối và tự kết nối lại SignalR /hub/contests: cập nhật liveVoteFeedActive và gọi lại JoinContestChannel [UI-CONTEST-0150] | Major | Untested |
| 151 | `UI-CONTEST-0151` | /contests/:id [Guest] — Rời trang /contests/:id (unmount) gọi LeaveContestChannel và connection.stop() [UI-CONTEST-0151] | Major | Untested |
| 152 | `UI-CONTEST-0152` | /contests/:id [Member active] — Rời trang /contests/:id (unmount) gọi LeaveContestChannel và connection.stop() [UI-CONTEST-0152] | Major | Untested |
| 153 | `UI-CONTEST-0153` | /contests/:id [Member expired] — Rời trang /contests/:id (unmount) gọi LeaveContestChannel và connection.stop() [UI-CONTEST-0153] | Major | Untested |
| 154 | `UI-CONTEST-0154` | /contests/:id [Chef] — Rời trang /contests/:id (unmount) gọi LeaveContestChannel và connection.stop() [UI-CONTEST-0154] | Major | Untested |
| 155 | `UI-CONTEST-0155` | /contests/:id [Admin] — Rời trang /contests/:id (unmount) gọi LeaveContestChannel và connection.stop() [UI-CONTEST-0155] | Major | Untested |
| 156 | `UI-CONTEST-0156` | /contests/:id [Guest] — Nộp bài dự thi mới trực tiếp ngay từ trang chi tiết /contests/:id [UI-CONTEST-0156] | Critical | Untested |
| 157 | `UI-CONTEST-0157` | /contests/:id [Member active] — Nộp bài dự thi mới trực tiếp ngay từ trang chi tiết /contests/:id [UI-CONTEST-0157] | Critical | Untested |
| 158 | `UI-CONTEST-0158` | /contests/:id [Member expired] — Nộp bài dự thi mới trực tiếp ngay từ trang chi tiết /contests/:id [UI-CONTEST-0158] | Critical | Untested |
| 159 | `UI-CONTEST-0159` | /contests/:id [Chef] — Nộp bài dự thi mới trực tiếp ngay từ trang chi tiết /contests/:id [UI-CONTEST-0159] | Critical | Untested |
| 160 | `UI-CONTEST-0160` | /contests/:id [Admin] — Nộp bài dự thi mới trực tiếp ngay từ trang chi tiết /contests/:id [UI-CONTEST-0160] | Critical | Untested |
| 161 | `UI-CONTEST-0161` | /contests/:id [Guest] — Hiển thị banner vinh danh người chiến thắng (winnerAnnouncement) khớp contestId [UI-CONTEST-0161] | Major | Untested |
| 162 | `UI-CONTEST-0162` | /contests/:id [Member active] — Hiển thị banner vinh danh người chiến thắng (winnerAnnouncement) khớp contestId [UI-CONTEST-0162] | Major | Untested |
| 163 | `UI-CONTEST-0163` | /contests/:id [Member expired] — Hiển thị banner vinh danh người chiến thắng (winnerAnnouncement) khớp contestId [UI-CONTEST-0163] | Major | Untested |
| 164 | `UI-CONTEST-0164` | /contests/:id [Chef] — Hiển thị banner vinh danh người chiến thắng (winnerAnnouncement) khớp contestId [UI-CONTEST-0164] | Major | Untested |
| 165 | `UI-CONTEST-0165` | /contests/:id [Admin] — Hiển thị banner vinh danh người chiến thắng (winnerAnnouncement) khớp contestId [UI-CONTEST-0165] | Major | Untested |
| 166 | `UI-CONTEST-0166` | /contests/:id [Guest] — Truy cập cuộc thi không tồn tại (/contests/999999) hiển thị trạng thái lỗi an toàn [UI-CONTEST-0166] | Major | Untested |
| 167 | `UI-CONTEST-0167` | /contests/:id [Member active] — Truy cập cuộc thi không tồn tại (/contests/999999) hiển thị trạng thái lỗi an toàn [UI-CONTEST-0167] | Major | Untested |
| 168 | `UI-CONTEST-0168` | /contests/:id [Member expired] — Truy cập cuộc thi không tồn tại (/contests/999999) hiển thị trạng thái lỗi an toàn [UI-CONTEST-0168] | Major | Untested |
| 169 | `UI-CONTEST-0169` | /contests/:id [Chef] — Truy cập cuộc thi không tồn tại (/contests/999999) hiển thị trạng thái lỗi an toàn [UI-CONTEST-0169] | Major | Untested |
| 170 | `UI-CONTEST-0170` | /contests/:id [Admin] — Truy cập cuộc thi không tồn tại (/contests/999999) hiển thị trạng thái lỗi an toàn [UI-CONTEST-0170] | Major | Untested |
| 171 | `UI-CONTEST-0171` | /contests/:id [Guest] — Ảnh bìa cuộc thi đi qua getSafeMediaUrl và fallback DEFAULT_COVER_BY_TYPE khi URL độc hại [UI-CONTEST-0171] | Critical | Untested |
| 172 | `UI-CONTEST-0172` | /contests/:id [Member active] — Ảnh bìa cuộc thi đi qua getSafeMediaUrl và fallback DEFAULT_COVER_BY_TYPE khi URL độc hại [UI-CONTEST-0172] | Critical | Untested |
| 173 | `UI-CONTEST-0173` | /contests/:id [Member expired] — Ảnh bìa cuộc thi đi qua getSafeMediaUrl và fallback DEFAULT_COVER_BY_TYPE khi URL độc hại [UI-CONTEST-0173] | Critical | Untested |
| 174 | `UI-CONTEST-0174` | /contests/:id [Chef] — Ảnh bìa cuộc thi đi qua getSafeMediaUrl và fallback DEFAULT_COVER_BY_TYPE khi URL độc hại [UI-CONTEST-0174] | Critical | Untested |
| 175 | `UI-CONTEST-0175` | /contests/:id [Admin] — Ảnh bìa cuộc thi đi qua getSafeMediaUrl và fallback DEFAULT_COVER_BY_TYPE khi URL độc hại [UI-CONTEST-0175] | Critical | Untested |
| 176 | `UI-CONTEST-0176` | /contests/:id [Guest] — Chống bấm đúp nút Vote khi request bình chọn đang xử lý (submittingVote=true) [UI-CONTEST-0176] | Critical | Untested |
| 177 | `UI-CONTEST-0177` | /contests/:id [Member active] — Chống bấm đúp nút Vote khi request bình chọn đang xử lý (submittingVote=true) [UI-CONTEST-0177] | Critical | Untested |
| 178 | `UI-CONTEST-0178` | /contests/:id [Member expired] — Chống bấm đúp nút Vote khi request bình chọn đang xử lý (submittingVote=true) [UI-CONTEST-0178] | Critical | Untested |
| 179 | `UI-CONTEST-0179` | /contests/:id [Chef] — Chống bấm đúp nút Vote khi request bình chọn đang xử lý (submittingVote=true) [UI-CONTEST-0179] | Critical | Untested |
| 180 | `UI-CONTEST-0180` | /contests/:id [Admin] — Chống bấm đúp nút Vote khi request bình chọn đang xử lý (submittingVote=true) [UI-CONTEST-0180] | Critical | Untested |
| 181 | `UI-CONTEST-0181` | /contests/:id [Guest] — Đóng modal tương tác trên /contests/:id bằng phím Escape trả focus về đúng nút kích hoạt [UI-CONTEST-0181] | Major | Untested |
| 182 | `UI-CONTEST-0182` | /contests/:id [Member active] — Đóng modal tương tác trên /contests/:id bằng phím Escape trả focus về đúng nút kích hoạt [UI-CONTEST-0182] | Major | Untested |
| 183 | `UI-CONTEST-0183` | /contests/:id [Member expired] — Đóng modal tương tác trên /contests/:id bằng phím Escape trả focus về đúng nút kích hoạt [UI-CONTEST-0183] | Major | Untested |
| 184 | `UI-CONTEST-0184` | /contests/:id [Chef] — Đóng modal tương tác trên /contests/:id bằng phím Escape trả focus về đúng nút kích hoạt [UI-CONTEST-0184] | Major | Untested |
| 185 | `UI-CONTEST-0185` | /contests/:id [Admin] — Đóng modal tương tác trên /contests/:id bằng phím Escape trả focus về đúng nút kích hoạt [UI-CONTEST-0185] | Major | Untested |
| 186 | `UI-CONTEST-0186` | /contests/:id [Guest] — Cuộc thi đang mở nhưng chưa có bài dự thi nào (entries=[]) hiển thị Empty State mời tham gia [UI-CONTEST-0186] | Minor | Untested |
| 187 | `UI-CONTEST-0187` | /contests/:id [Member active] — Cuộc thi đang mở nhưng chưa có bài dự thi nào (entries=[]) hiển thị Empty State mời tham gia [UI-CONTEST-0187] | Minor | Untested |
| 188 | `UI-CONTEST-0188` | /contests/:id [Member expired] — Cuộc thi đang mở nhưng chưa có bài dự thi nào (entries=[]) hiển thị Empty State mời tham gia [UI-CONTEST-0188] | Minor | Untested |
| 189 | `UI-CONTEST-0189` | /contests/:id [Chef] — Cuộc thi đang mở nhưng chưa có bài dự thi nào (entries=[]) hiển thị Empty State mời tham gia [UI-CONTEST-0189] | Minor | Untested |
| 190 | `UI-CONTEST-0190` | /contests/:id [Admin] — Cuộc thi đang mở nhưng chưa có bài dự thi nào (entries=[]) hiển thị Empty State mời tham gia [UI-CONTEST-0190] | Minor | Untested |
| 191 | `UI-CONTEST-0191` | /contests/:id [Guest] — Đồng hồ đếm ngược (getCountdownLabel) tính đúng thời gian còn lại hoặc nhãn Ended [UI-CONTEST-0191] | Minor | Untested |
| 192 | `UI-CONTEST-0192` | /contests/:id [Member active] — Đồng hồ đếm ngược (getCountdownLabel) tính đúng thời gian còn lại hoặc nhãn Ended [UI-CONTEST-0192] | Minor | Untested |
| 193 | `UI-CONTEST-0193` | /contests/:id [Member expired] — Đồng hồ đếm ngược (getCountdownLabel) tính đúng thời gian còn lại hoặc nhãn Ended [UI-CONTEST-0193] | Minor | Untested |
| 194 | `UI-CONTEST-0194` | /contests/:id [Chef] — Đồng hồ đếm ngược (getCountdownLabel) tính đúng thời gian còn lại hoặc nhãn Ended [UI-CONTEST-0194] | Minor | Untested |
| 195 | `UI-CONTEST-0195` | /contests/:id [Admin] — Đồng hồ đếm ngược (getCountdownLabel) tính đúng thời gian còn lại hoặc nhãn Ended [UI-CONTEST-0195] | Minor | Untested |
| 196 | `UI-CONTEST-0196` | /contests/:id [Guest] — Hiển thị responsive trang /contests/:id ở các khung nhìn 360px / 768px / 1280px [UI-CONTEST-0196] | Major | Untested |
| 197 | `UI-CONTEST-0197` | /contests/:id [Member active] — Hiển thị responsive trang /contests/:id ở các khung nhìn 360px / 768px / 1280px [UI-CONTEST-0197] | Major | Untested |
| 198 | `UI-CONTEST-0198` | /contests/:id [Member expired] — Hiển thị responsive trang /contests/:id ở các khung nhìn 360px / 768px / 1280px [UI-CONTEST-0198] | Major | Untested |
| 199 | `UI-CONTEST-0199` | /contests/:id [Chef] — Hiển thị responsive trang /contests/:id ở các khung nhìn 360px / 768px / 1280px [UI-CONTEST-0199] | Major | Untested |
| 200 | `UI-CONTEST-0200` | /contests/:id [Admin] — Hiển thị responsive trang /contests/:id ở các khung nhìn 360px / 768px / 1280px [UI-CONTEST-0200] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. UI-CONTEST-0001 — /contests [Guest] — Tải danh sách cuộc thi (GET /api/contests) và làm giàu Hall of Fame từ /api/announcements [UI-CONTEST-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0001 |
| 3 | **Tên kiểm thử** | /contests [Guest] — Tải danh sách cuộc thi (GET /api/contests) và làm giàu Hall of Fame từ /api/announcements [UI-CONTEST-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho khách vãng lai (không có JWT; nộp bài/bình chọn qua trường định danh Guest): Tải danh sách cuộc thi (GET /api/contests) và làm giàu Hall of Fame từ /api/announcements. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản 'Tải danh sách cuộc thi (GET /api/contests) và làm giàu Hall of Fame từ /api/announcements' dưới vai trò Guest.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Guest'; isAuthenticated=False; GET /contests 200; GET /announcements 200 |
| 8 | **Kết quả mong đợi** | Hiển thị thẻ cuộc thi, bộ lọc và podium 3 nhà vô địch gần nhất. Phiên Guest thao tác công khai không cần token (điền guestName/guestEmail khi nộp bài). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 2. UI-CONTEST-0002 — /contests [Member active] — Tải danh sách cuộc thi (GET /api/contests) và làm giàu Hall of Fame từ /api/announcements [UI-CONTEST-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0002 |
| 3 | **Tên kiểm thử** | /contests [Member active] — Tải danh sách cuộc thi (GET /api/contests) và làm giàu Hall of Fame từ /api/announcements [UI-CONTEST-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho hội viên còn hạn (JWT MEMBER active; định danh tự động từ AuthContext): Tải danh sách cuộc thi (GET /api/contests) và làm giàu Hall of Fame từ /api/announcements. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Tải danh sách cuộc thi (GET /api/contests) và làm giàu Hall of Fame từ /api/announcements' dưới vai trò Member active.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Member active'; isAuthenticated=True; GET /contests 200; GET /announcements 200 |
| 8 | **Kết quả mong đợi** | Hiển thị thẻ cuộc thi, bộ lọc và podium 3 nhà vô địch gần nhất. Phiên Member active giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Member active, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 3. UI-CONTEST-0003 — /contests [Member expired] — Tải danh sách cuộc thi (GET /api/contests) và làm giàu Hall of Fame từ /api/announcements [UI-CONTEST-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0003 |
| 3 | **Tên kiểm thử** | /contests [Member expired] — Tải danh sách cuộc thi (GET /api/contests) và làm giàu Hall of Fame từ /api/announcements [UI-CONTEST-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho hội viên hết hạn gói (JWT MEMBER expired; vẫn được thi và vote miễn phí theo SRS): Tải danh sách cuộc thi (GET /api/contests) và làm giàu Hall of Fame từ /api/announcements. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Tải danh sách cuộc thi (GET /api/contests) và làm giàu Hall of Fame từ /api/announcements' dưới vai trò Member expired.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Member expired'; isAuthenticated=True; GET /contests 200; GET /announcements 200 |
| 8 | **Kết quả mong đợi** | Hiển thị thẻ cuộc thi, bộ lọc và podium 3 nhà vô địch gần nhất. Phiên Member expired giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Member expired, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 4. UI-CONTEST-0004 — /contests [Chef] — Tải danh sách cuộc thi (GET /api/contests) và làm giàu Hall of Fame từ /api/announcements [UI-CONTEST-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0004 |
| 3 | **Tên kiểm thử** | /contests [Chef] — Tải danh sách cuộc thi (GET /api/contests) và làm giàu Hall of Fame từ /api/announcements [UI-CONTEST-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho đầu bếp Resident Chef (JWT CHEF; định danh tự động từ AuthContext): Tải danh sách cuộc thi (GET /api/contests) và làm giàu Hall of Fame từ /api/announcements. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Tải danh sách cuộc thi (GET /api/contests) và làm giàu Hall of Fame từ /api/announcements' dưới vai trò Chef.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Chef'; isAuthenticated=True; GET /contests 200; GET /announcements 200 |
| 8 | **Kết quả mong đợi** | Hiển thị thẻ cuộc thi, bộ lọc và podium 3 nhà vô địch gần nhất. Phiên Chef giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Chef, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 5. UI-CONTEST-0005 — /contests [Admin] — Tải danh sách cuộc thi (GET /api/contests) và làm giàu Hall of Fame từ /api/announcements [UI-CONTEST-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0005 |
| 3 | **Tên kiểm thử** | /contests [Admin] — Tải danh sách cuộc thi (GET /api/contests) và làm giàu Hall of Fame từ /api/announcements [UI-CONTEST-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho quản trị viên (JWT ADMIN; định danh tự động từ AuthContext, có quyền đối chiếu /admin?tab=contests): Tải danh sách cuộc thi (GET /api/contests) và làm giàu Hall of Fame từ /api/announcements. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Tải danh sách cuộc thi (GET /api/contests) và làm giàu Hall of Fame từ /api/announcements' dưới vai trò Admin.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Admin'; isAuthenticated=True; GET /contests 200; GET /announcements 200 |
| 8 | **Kết quả mong đợi** | Hiển thị thẻ cuộc thi, bộ lọc và podium 3 nhà vô địch gần nhất. Phiên Admin giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Admin, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 6. UI-CONTEST-0006 — /contests [Guest] — Lỗi /api/announcements không làm sập trang /contests (optional Hall of Fame enrichment) [UI-CONTEST-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0006 |
| 3 | **Tên kiểm thử** | /contests [Guest] — Lỗi /api/announcements không làm sập trang /contests (optional Hall of Fame enrichment) [UI-CONTEST-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho khách vãng lai (không có JWT; nộp bài/bình chọn qua trường định danh Guest): Lỗi /api/announcements không làm sập trang /contests (optional Hall of Fame enrichment). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản 'Lỗi /api/announcements không làm sập trang /contests (optional Hall of Fame enrichment)' dưới vai trò Guest.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Guest'; isAuthenticated=False; GET /contests 200; GET /announcements 500 |
| 8 | **Kết quả mong đợi** | Danh sách cuộc thi vẫn hiển thị đầy đủ; lỗi phụ announcements được bỏ qua êm ái. Phiên Guest thao tác công khai không cần token (điền guestName/guestEmail khi nộp bài). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 7. UI-CONTEST-0007 — /contests [Member active] — Lỗi /api/announcements không làm sập trang /contests (optional Hall of Fame enrichment) [UI-CONTEST-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0007 |
| 3 | **Tên kiểm thử** | /contests [Member active] — Lỗi /api/announcements không làm sập trang /contests (optional Hall of Fame enrichment) [UI-CONTEST-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho hội viên còn hạn (JWT MEMBER active; định danh tự động từ AuthContext): Lỗi /api/announcements không làm sập trang /contests (optional Hall of Fame enrichment). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Lỗi /api/announcements không làm sập trang /contests (optional Hall of Fame enrichment)' dưới vai trò Member active.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Member active'; isAuthenticated=True; GET /contests 200; GET /announcements 500 |
| 8 | **Kết quả mong đợi** | Danh sách cuộc thi vẫn hiển thị đầy đủ; lỗi phụ announcements được bỏ qua êm ái. Phiên Member active giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Member active, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 8. UI-CONTEST-0008 — /contests [Member expired] — Lỗi /api/announcements không làm sập trang /contests (optional Hall of Fame enrichment) [UI-CONTEST-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0008 |
| 3 | **Tên kiểm thử** | /contests [Member expired] — Lỗi /api/announcements không làm sập trang /contests (optional Hall of Fame enrichment) [UI-CONTEST-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho hội viên hết hạn gói (JWT MEMBER expired; vẫn được thi và vote miễn phí theo SRS): Lỗi /api/announcements không làm sập trang /contests (optional Hall of Fame enrichment). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Lỗi /api/announcements không làm sập trang /contests (optional Hall of Fame enrichment)' dưới vai trò Member expired.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Member expired'; isAuthenticated=True; GET /contests 200; GET /announcements 500 |
| 8 | **Kết quả mong đợi** | Danh sách cuộc thi vẫn hiển thị đầy đủ; lỗi phụ announcements được bỏ qua êm ái. Phiên Member expired giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Member expired, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 9. UI-CONTEST-0009 — /contests [Chef] — Lỗi /api/announcements không làm sập trang /contests (optional Hall of Fame enrichment) [UI-CONTEST-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0009 |
| 3 | **Tên kiểm thử** | /contests [Chef] — Lỗi /api/announcements không làm sập trang /contests (optional Hall of Fame enrichment) [UI-CONTEST-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho đầu bếp Resident Chef (JWT CHEF; định danh tự động từ AuthContext): Lỗi /api/announcements không làm sập trang /contests (optional Hall of Fame enrichment). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Lỗi /api/announcements không làm sập trang /contests (optional Hall of Fame enrichment)' dưới vai trò Chef.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Chef'; isAuthenticated=True; GET /contests 200; GET /announcements 500 |
| 8 | **Kết quả mong đợi** | Danh sách cuộc thi vẫn hiển thị đầy đủ; lỗi phụ announcements được bỏ qua êm ái. Phiên Chef giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Chef, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 10. UI-CONTEST-0010 — /contests [Admin] — Lỗi /api/announcements không làm sập trang /contests (optional Hall of Fame enrichment) [UI-CONTEST-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0010 |
| 3 | **Tên kiểm thử** | /contests [Admin] — Lỗi /api/announcements không làm sập trang /contests (optional Hall of Fame enrichment) [UI-CONTEST-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho quản trị viên (JWT ADMIN; định danh tự động từ AuthContext, có quyền đối chiếu /admin?tab=contests): Lỗi /api/announcements không làm sập trang /contests (optional Hall of Fame enrichment). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Lỗi /api/announcements không làm sập trang /contests (optional Hall of Fame enrichment)' dưới vai trò Admin.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Admin'; isAuthenticated=True; GET /contests 200; GET /announcements 500 |
| 8 | **Kết quả mong đợi** | Danh sách cuộc thi vẫn hiển thị đầy đủ; lỗi phụ announcements được bỏ qua êm ái. Phiên Admin giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Admin, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 11. UI-CONTEST-0011 — /contests [Guest] — Lỗi GET /api/contests (500/offline) hiển thị lỗi thân thiện và tắt skeleton [UI-CONTEST-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0011 |
| 3 | **Tên kiểm thử** | /contests [Guest] — Lỗi GET /api/contests (500/offline) hiển thị lỗi thân thiện và tắt skeleton [UI-CONTEST-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho khách vãng lai (không có JWT; nộp bài/bình chọn qua trường định danh Guest): Lỗi GET /api/contests (500/offline) hiển thị lỗi thân thiện và tắt skeleton. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản 'Lỗi GET /api/contests (500/offline) hiển thị lỗi thân thiện và tắt skeleton' dưới vai trò Guest.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Guest'; isAuthenticated=False; GET /contests -> 500 |
| 8 | **Kết quả mong đợi** | Hiện 'Failed to load culinary contests. Please try again later.'; không treo màn hình. Phiên Guest thao tác công khai không cần token (điền guestName/guestEmail khi nộp bài). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 12. UI-CONTEST-0012 — /contests [Member active] — Lỗi GET /api/contests (500/offline) hiển thị lỗi thân thiện và tắt skeleton [UI-CONTEST-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0012 |
| 3 | **Tên kiểm thử** | /contests [Member active] — Lỗi GET /api/contests (500/offline) hiển thị lỗi thân thiện và tắt skeleton [UI-CONTEST-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho hội viên còn hạn (JWT MEMBER active; định danh tự động từ AuthContext): Lỗi GET /api/contests (500/offline) hiển thị lỗi thân thiện và tắt skeleton. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Lỗi GET /api/contests (500/offline) hiển thị lỗi thân thiện và tắt skeleton' dưới vai trò Member active.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Member active'; isAuthenticated=True; GET /contests -> 500 |
| 8 | **Kết quả mong đợi** | Hiện 'Failed to load culinary contests. Please try again later.'; không treo màn hình. Phiên Member active giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Member active, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 13. UI-CONTEST-0013 — /contests [Member expired] — Lỗi GET /api/contests (500/offline) hiển thị lỗi thân thiện và tắt skeleton [UI-CONTEST-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0013 |
| 3 | **Tên kiểm thử** | /contests [Member expired] — Lỗi GET /api/contests (500/offline) hiển thị lỗi thân thiện và tắt skeleton [UI-CONTEST-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho hội viên hết hạn gói (JWT MEMBER expired; vẫn được thi và vote miễn phí theo SRS): Lỗi GET /api/contests (500/offline) hiển thị lỗi thân thiện và tắt skeleton. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Lỗi GET /api/contests (500/offline) hiển thị lỗi thân thiện và tắt skeleton' dưới vai trò Member expired.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Member expired'; isAuthenticated=True; GET /contests -> 500 |
| 8 | **Kết quả mong đợi** | Hiện 'Failed to load culinary contests. Please try again later.'; không treo màn hình. Phiên Member expired giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Member expired, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 14. UI-CONTEST-0014 — /contests [Chef] — Lỗi GET /api/contests (500/offline) hiển thị lỗi thân thiện và tắt skeleton [UI-CONTEST-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0014 |
| 3 | **Tên kiểm thử** | /contests [Chef] — Lỗi GET /api/contests (500/offline) hiển thị lỗi thân thiện và tắt skeleton [UI-CONTEST-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho đầu bếp Resident Chef (JWT CHEF; định danh tự động từ AuthContext): Lỗi GET /api/contests (500/offline) hiển thị lỗi thân thiện và tắt skeleton. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Lỗi GET /api/contests (500/offline) hiển thị lỗi thân thiện và tắt skeleton' dưới vai trò Chef.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Chef'; isAuthenticated=True; GET /contests -> 500 |
| 8 | **Kết quả mong đợi** | Hiện 'Failed to load culinary contests. Please try again later.'; không treo màn hình. Phiên Chef giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Chef, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 15. UI-CONTEST-0015 — /contests [Admin] — Lỗi GET /api/contests (500/offline) hiển thị lỗi thân thiện và tắt skeleton [UI-CONTEST-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0015 |
| 3 | **Tên kiểm thử** | /contests [Admin] — Lỗi GET /api/contests (500/offline) hiển thị lỗi thân thiện và tắt skeleton [UI-CONTEST-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho quản trị viên (JWT ADMIN; định danh tự động từ AuthContext, có quyền đối chiếu /admin?tab=contests): Lỗi GET /api/contests (500/offline) hiển thị lỗi thân thiện và tắt skeleton. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Lỗi GET /api/contests (500/offline) hiển thị lỗi thân thiện và tắt skeleton' dưới vai trò Admin.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Admin'; isAuthenticated=True; GET /contests -> 500 |
| 8 | **Kết quả mong đợi** | Hiện 'Failed to load culinary contests. Please try again later.'; không treo màn hình. Phiên Admin giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Admin, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 16. UI-CONTEST-0016 — /contests [Guest] — Danh sách cuộc thi rỗng [] hiển thị Empty State gọn gàng [UI-CONTEST-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0016 |
| 3 | **Tên kiểm thử** | /contests [Guest] — Danh sách cuộc thi rỗng [] hiển thị Empty State gọn gàng [UI-CONTEST-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho khách vãng lai (không có JWT; nộp bài/bình chọn qua trường định danh Guest): Danh sách cuộc thi rỗng [] hiển thị Empty State gọn gàng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản 'Danh sách cuộc thi rỗng [] hiển thị Empty State gọn gàng' dưới vai trò Guest.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Guest'; isAuthenticated=False; GET /contests -> [] |
| 8 | **Kết quả mong đợi** | Hiển thị thông điệp chưa có cuộc thi đang mở, bố cục không vỡ. Phiên Guest thao tác công khai không cần token (điền guestName/guestEmail khi nộp bài). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 17. UI-CONTEST-0017 — /contests [Member active] — Danh sách cuộc thi rỗng [] hiển thị Empty State gọn gàng [UI-CONTEST-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0017 |
| 3 | **Tên kiểm thử** | /contests [Member active] — Danh sách cuộc thi rỗng [] hiển thị Empty State gọn gàng [UI-CONTEST-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho hội viên còn hạn (JWT MEMBER active; định danh tự động từ AuthContext): Danh sách cuộc thi rỗng [] hiển thị Empty State gọn gàng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Danh sách cuộc thi rỗng [] hiển thị Empty State gọn gàng' dưới vai trò Member active.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Member active'; isAuthenticated=True; GET /contests -> [] |
| 8 | **Kết quả mong đợi** | Hiển thị thông điệp chưa có cuộc thi đang mở, bố cục không vỡ. Phiên Member active giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Member active, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 18. UI-CONTEST-0018 — /contests [Member expired] — Danh sách cuộc thi rỗng [] hiển thị Empty State gọn gàng [UI-CONTEST-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0018 |
| 3 | **Tên kiểm thử** | /contests [Member expired] — Danh sách cuộc thi rỗng [] hiển thị Empty State gọn gàng [UI-CONTEST-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho hội viên hết hạn gói (JWT MEMBER expired; vẫn được thi và vote miễn phí theo SRS): Danh sách cuộc thi rỗng [] hiển thị Empty State gọn gàng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Danh sách cuộc thi rỗng [] hiển thị Empty State gọn gàng' dưới vai trò Member expired.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Member expired'; isAuthenticated=True; GET /contests -> [] |
| 8 | **Kết quả mong đợi** | Hiển thị thông điệp chưa có cuộc thi đang mở, bố cục không vỡ. Phiên Member expired giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Member expired, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 19. UI-CONTEST-0019 — /contests [Chef] — Danh sách cuộc thi rỗng [] hiển thị Empty State gọn gàng [UI-CONTEST-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0019 |
| 3 | **Tên kiểm thử** | /contests [Chef] — Danh sách cuộc thi rỗng [] hiển thị Empty State gọn gàng [UI-CONTEST-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho đầu bếp Resident Chef (JWT CHEF; định danh tự động từ AuthContext): Danh sách cuộc thi rỗng [] hiển thị Empty State gọn gàng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Danh sách cuộc thi rỗng [] hiển thị Empty State gọn gàng' dưới vai trò Chef.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Chef'; isAuthenticated=True; GET /contests -> [] |
| 8 | **Kết quả mong đợi** | Hiển thị thông điệp chưa có cuộc thi đang mở, bố cục không vỡ. Phiên Chef giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Chef, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 20. UI-CONTEST-0020 — /contests [Admin] — Danh sách cuộc thi rỗng [] hiển thị Empty State gọn gàng [UI-CONTEST-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0020 |
| 3 | **Tên kiểm thử** | /contests [Admin] — Danh sách cuộc thi rỗng [] hiển thị Empty State gọn gàng [UI-CONTEST-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho quản trị viên (JWT ADMIN; định danh tự động từ AuthContext, có quyền đối chiếu /admin?tab=contests): Danh sách cuộc thi rỗng [] hiển thị Empty State gọn gàng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Danh sách cuộc thi rỗng [] hiển thị Empty State gọn gàng' dưới vai trò Admin.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Admin'; isAuthenticated=True; GET /contests -> [] |
| 8 | **Kết quả mong đợi** | Hiển thị thông điệp chưa có cuộc thi đang mở, bố cục không vỡ. Phiên Admin giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Admin, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 21. UI-CONTEST-0021 — /contests [Guest] — Lọc theo trạng thái (ALL / ACTIVE / ENDED) và loại cuộc thi (ALL / RECIPE / TIP) [UI-CONTEST-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0021 |
| 3 | **Tên kiểm thử** | /contests [Guest] — Lọc theo trạng thái (ALL / ACTIVE / ENDED) và loại cuộc thi (ALL / RECIPE / TIP) [UI-CONTEST-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho khách vãng lai (không có JWT; nộp bài/bình chọn qua trường định danh Guest): Lọc theo trạng thái (ALL / ACTIVE / ENDED) và loại cuộc thi (ALL / RECIPE / TIP). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản 'Lọc theo trạng thái (ALL / ACTIVE / ENDED) và loại cuộc thi (ALL / RECIPE / TIP)' dưới vai trò Guest.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Guest'; isAuthenticated=False; statusFilter='ACTIVE', typeFilter='RECIPE' |
| 8 | **Kết quả mong đợi** | Chỉ các cuộc thi khớp đúng cả trạng thái lẫn loại được hiển thị; bộ đếm cập nhật chính xác. Phiên Guest thao tác công khai không cần token (điền guestName/guestEmail khi nộp bài). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 22. UI-CONTEST-0022 — /contests [Member active] — Lọc theo trạng thái (ALL / ACTIVE / ENDED) và loại cuộc thi (ALL / RECIPE / TIP) [UI-CONTEST-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0022 |
| 3 | **Tên kiểm thử** | /contests [Member active] — Lọc theo trạng thái (ALL / ACTIVE / ENDED) và loại cuộc thi (ALL / RECIPE / TIP) [UI-CONTEST-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho hội viên còn hạn (JWT MEMBER active; định danh tự động từ AuthContext): Lọc theo trạng thái (ALL / ACTIVE / ENDED) và loại cuộc thi (ALL / RECIPE / TIP). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Lọc theo trạng thái (ALL / ACTIVE / ENDED) và loại cuộc thi (ALL / RECIPE / TIP)' dưới vai trò Member active.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Member active'; isAuthenticated=True; statusFilter='ACTIVE', typeFilter='RECIPE' |
| 8 | **Kết quả mong đợi** | Chỉ các cuộc thi khớp đúng cả trạng thái lẫn loại được hiển thị; bộ đếm cập nhật chính xác. Phiên Member active giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Member active, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 23. UI-CONTEST-0023 — /contests [Member expired] — Lọc theo trạng thái (ALL / ACTIVE / ENDED) và loại cuộc thi (ALL / RECIPE / TIP) [UI-CONTEST-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0023 |
| 3 | **Tên kiểm thử** | /contests [Member expired] — Lọc theo trạng thái (ALL / ACTIVE / ENDED) và loại cuộc thi (ALL / RECIPE / TIP) [UI-CONTEST-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho hội viên hết hạn gói (JWT MEMBER expired; vẫn được thi và vote miễn phí theo SRS): Lọc theo trạng thái (ALL / ACTIVE / ENDED) và loại cuộc thi (ALL / RECIPE / TIP). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Lọc theo trạng thái (ALL / ACTIVE / ENDED) và loại cuộc thi (ALL / RECIPE / TIP)' dưới vai trò Member expired.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Member expired'; isAuthenticated=True; statusFilter='ACTIVE', typeFilter='RECIPE' |
| 8 | **Kết quả mong đợi** | Chỉ các cuộc thi khớp đúng cả trạng thái lẫn loại được hiển thị; bộ đếm cập nhật chính xác. Phiên Member expired giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Member expired, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 24. UI-CONTEST-0024 — /contests [Chef] — Lọc theo trạng thái (ALL / ACTIVE / ENDED) và loại cuộc thi (ALL / RECIPE / TIP) [UI-CONTEST-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0024 |
| 3 | **Tên kiểm thử** | /contests [Chef] — Lọc theo trạng thái (ALL / ACTIVE / ENDED) và loại cuộc thi (ALL / RECIPE / TIP) [UI-CONTEST-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho đầu bếp Resident Chef (JWT CHEF; định danh tự động từ AuthContext): Lọc theo trạng thái (ALL / ACTIVE / ENDED) và loại cuộc thi (ALL / RECIPE / TIP). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Lọc theo trạng thái (ALL / ACTIVE / ENDED) và loại cuộc thi (ALL / RECIPE / TIP)' dưới vai trò Chef.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Chef'; isAuthenticated=True; statusFilter='ACTIVE', typeFilter='RECIPE' |
| 8 | **Kết quả mong đợi** | Chỉ các cuộc thi khớp đúng cả trạng thái lẫn loại được hiển thị; bộ đếm cập nhật chính xác. Phiên Chef giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Chef, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 25. UI-CONTEST-0025 — /contests [Admin] — Lọc theo trạng thái (ALL / ACTIVE / ENDED) và loại cuộc thi (ALL / RECIPE / TIP) [UI-CONTEST-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0025 |
| 3 | **Tên kiểm thử** | /contests [Admin] — Lọc theo trạng thái (ALL / ACTIVE / ENDED) và loại cuộc thi (ALL / RECIPE / TIP) [UI-CONTEST-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho quản trị viên (JWT ADMIN; định danh tự động từ AuthContext, có quyền đối chiếu /admin?tab=contests): Lọc theo trạng thái (ALL / ACTIVE / ENDED) và loại cuộc thi (ALL / RECIPE / TIP). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Lọc theo trạng thái (ALL / ACTIVE / ENDED) và loại cuộc thi (ALL / RECIPE / TIP)' dưới vai trò Admin.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Admin'; isAuthenticated=True; statusFilter='ACTIVE', typeFilter='RECIPE' |
| 8 | **Kết quả mong đợi** | Chỉ các cuộc thi khớp đúng cả trạng thái lẫn loại được hiển thị; bộ đếm cập nhật chính xác. Phiên Admin giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Admin, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 26. UI-CONTEST-0026 — /contests [Guest] — Tìm kiếm cuộc thi theo từ khóa tiêu đề/mô tả và sắp xếp (FEATURED / NEWEST / ENDING_SOON) [UI-CONTEST-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0026 |
| 3 | **Tên kiểm thử** | /contests [Guest] — Tìm kiếm cuộc thi theo từ khóa tiêu đề/mô tả và sắp xếp (FEATURED / NEWEST / ENDING_SOON) [UI-CONTEST-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho khách vãng lai (không có JWT; nộp bài/bình chọn qua trường định danh Guest): Tìm kiếm cuộc thi theo từ khóa tiêu đề/mô tả và sắp xếp (FEATURED / NEWEST / ENDING_SOON). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản 'Tìm kiếm cuộc thi theo từ khóa tiêu đề/mô tả và sắp xếp (FEATURED / NEWEST / ENDING_SOON)' dưới vai trò Guest.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Guest'; isAuthenticated=False; searchQuery='Pastry', sortBy='ENDING_SOON' |
| 8 | **Kết quả mong đợi** | Danh sách lọc theo từ khóa và sắp xếp đúng hạn chót gần nhất lên trước. Phiên Guest thao tác công khai không cần token (điền guestName/guestEmail khi nộp bài). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 27. UI-CONTEST-0027 — /contests [Member active] — Tìm kiếm cuộc thi theo từ khóa tiêu đề/mô tả và sắp xếp (FEATURED / NEWEST / ENDING_SOON) [UI-CONTEST-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0027 |
| 3 | **Tên kiểm thử** | /contests [Member active] — Tìm kiếm cuộc thi theo từ khóa tiêu đề/mô tả và sắp xếp (FEATURED / NEWEST / ENDING_SOON) [UI-CONTEST-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho hội viên còn hạn (JWT MEMBER active; định danh tự động từ AuthContext): Tìm kiếm cuộc thi theo từ khóa tiêu đề/mô tả và sắp xếp (FEATURED / NEWEST / ENDING_SOON). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Tìm kiếm cuộc thi theo từ khóa tiêu đề/mô tả và sắp xếp (FEATURED / NEWEST / ENDING_SOON)' dưới vai trò Member active.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Member active'; isAuthenticated=True; searchQuery='Pastry', sortBy='ENDING_SOON' |
| 8 | **Kết quả mong đợi** | Danh sách lọc theo từ khóa và sắp xếp đúng hạn chót gần nhất lên trước. Phiên Member active giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Member active, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 28. UI-CONTEST-0028 — /contests [Member expired] — Tìm kiếm cuộc thi theo từ khóa tiêu đề/mô tả và sắp xếp (FEATURED / NEWEST / ENDING_SOON) [UI-CONTEST-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0028 |
| 3 | **Tên kiểm thử** | /contests [Member expired] — Tìm kiếm cuộc thi theo từ khóa tiêu đề/mô tả và sắp xếp (FEATURED / NEWEST / ENDING_SOON) [UI-CONTEST-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho hội viên hết hạn gói (JWT MEMBER expired; vẫn được thi và vote miễn phí theo SRS): Tìm kiếm cuộc thi theo từ khóa tiêu đề/mô tả và sắp xếp (FEATURED / NEWEST / ENDING_SOON). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Tìm kiếm cuộc thi theo từ khóa tiêu đề/mô tả và sắp xếp (FEATURED / NEWEST / ENDING_SOON)' dưới vai trò Member expired.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Member expired'; isAuthenticated=True; searchQuery='Pastry', sortBy='ENDING_SOON' |
| 8 | **Kết quả mong đợi** | Danh sách lọc theo từ khóa và sắp xếp đúng hạn chót gần nhất lên trước. Phiên Member expired giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Member expired, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 29. UI-CONTEST-0029 — /contests [Chef] — Tìm kiếm cuộc thi theo từ khóa tiêu đề/mô tả và sắp xếp (FEATURED / NEWEST / ENDING_SOON) [UI-CONTEST-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0029 |
| 3 | **Tên kiểm thử** | /contests [Chef] — Tìm kiếm cuộc thi theo từ khóa tiêu đề/mô tả và sắp xếp (FEATURED / NEWEST / ENDING_SOON) [UI-CONTEST-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho đầu bếp Resident Chef (JWT CHEF; định danh tự động từ AuthContext): Tìm kiếm cuộc thi theo từ khóa tiêu đề/mô tả và sắp xếp (FEATURED / NEWEST / ENDING_SOON). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Tìm kiếm cuộc thi theo từ khóa tiêu đề/mô tả và sắp xếp (FEATURED / NEWEST / ENDING_SOON)' dưới vai trò Chef.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Chef'; isAuthenticated=True; searchQuery='Pastry', sortBy='ENDING_SOON' |
| 8 | **Kết quả mong đợi** | Danh sách lọc theo từ khóa và sắp xếp đúng hạn chót gần nhất lên trước. Phiên Chef giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Chef, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 30. UI-CONTEST-0030 — /contests [Admin] — Tìm kiếm cuộc thi theo từ khóa tiêu đề/mô tả và sắp xếp (FEATURED / NEWEST / ENDING_SOON) [UI-CONTEST-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0030 |
| 3 | **Tên kiểm thử** | /contests [Admin] — Tìm kiếm cuộc thi theo từ khóa tiêu đề/mô tả và sắp xếp (FEATURED / NEWEST / ENDING_SOON) [UI-CONTEST-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho quản trị viên (JWT ADMIN; định danh tự động từ AuthContext, có quyền đối chiếu /admin?tab=contests): Tìm kiếm cuộc thi theo từ khóa tiêu đề/mô tả và sắp xếp (FEATURED / NEWEST / ENDING_SOON). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Tìm kiếm cuộc thi theo từ khóa tiêu đề/mô tả và sắp xếp (FEATURED / NEWEST / ENDING_SOON)' dưới vai trò Admin.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Admin'; isAuthenticated=True; searchQuery='Pastry', sortBy='ENDING_SOON' |
| 8 | **Kết quả mong đợi** | Danh sách lọc theo từ khóa và sắp xếp đúng hạn chót gần nhất lên trước. Phiên Admin giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Admin, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 31. UI-CONTEST-0031 — /contests [Guest] — Tự động mở ContestSubmitModal khi truy cập /contests?id=3001 với cuộc thi đang active [UI-CONTEST-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0031 |
| 3 | **Tên kiểm thử** | /contests [Guest] — Tự động mở ContestSubmitModal khi truy cập /contests?id=3001 với cuộc thi đang active [UI-CONTEST-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho khách vãng lai (không có JWT; nộp bài/bình chọn qua trường định danh Guest): Tự động mở ContestSubmitModal khi truy cập /contests?id=3001 với cuộc thi đang active. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản 'Tự động mở ContestSubmitModal khi truy cập /contests?id=3001 với cuộc thi đang active' dưới vai trò Guest.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Guest'; isAuthenticated=False; URL /contests?id=3001 (isActive=true) |
| 8 | **Kết quả mong đợi** | ContestsPage L120-128 tự mở ContestSubmitModal cho contest 3001 tương ứng với trạng thái đăng nhập. Phiên Guest thao tác công khai không cần token (điền guestName/guestEmail khi nộp bài). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 32. UI-CONTEST-0032 — /contests [Member active] — Tự động mở ContestSubmitModal khi truy cập /contests?id=3001 với cuộc thi đang active [UI-CONTEST-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0032 |
| 3 | **Tên kiểm thử** | /contests [Member active] — Tự động mở ContestSubmitModal khi truy cập /contests?id=3001 với cuộc thi đang active [UI-CONTEST-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho hội viên còn hạn (JWT MEMBER active; định danh tự động từ AuthContext): Tự động mở ContestSubmitModal khi truy cập /contests?id=3001 với cuộc thi đang active. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Tự động mở ContestSubmitModal khi truy cập /contests?id=3001 với cuộc thi đang active' dưới vai trò Member active.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Member active'; isAuthenticated=True; URL /contests?id=3001 (isActive=true) |
| 8 | **Kết quả mong đợi** | ContestsPage L120-128 tự mở ContestSubmitModal cho contest 3001 tương ứng với trạng thái đăng nhập. Phiên Member active giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Member active, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 33. UI-CONTEST-0033 — /contests [Member expired] — Tự động mở ContestSubmitModal khi truy cập /contests?id=3001 với cuộc thi đang active [UI-CONTEST-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0033 |
| 3 | **Tên kiểm thử** | /contests [Member expired] — Tự động mở ContestSubmitModal khi truy cập /contests?id=3001 với cuộc thi đang active [UI-CONTEST-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho hội viên hết hạn gói (JWT MEMBER expired; vẫn được thi và vote miễn phí theo SRS): Tự động mở ContestSubmitModal khi truy cập /contests?id=3001 với cuộc thi đang active. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Tự động mở ContestSubmitModal khi truy cập /contests?id=3001 với cuộc thi đang active' dưới vai trò Member expired.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Member expired'; isAuthenticated=True; URL /contests?id=3001 (isActive=true) |
| 8 | **Kết quả mong đợi** | ContestsPage L120-128 tự mở ContestSubmitModal cho contest 3001 tương ứng với trạng thái đăng nhập. Phiên Member expired giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Member expired, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 34. UI-CONTEST-0034 — /contests [Chef] — Tự động mở ContestSubmitModal khi truy cập /contests?id=3001 với cuộc thi đang active [UI-CONTEST-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0034 |
| 3 | **Tên kiểm thử** | /contests [Chef] — Tự động mở ContestSubmitModal khi truy cập /contests?id=3001 với cuộc thi đang active [UI-CONTEST-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho đầu bếp Resident Chef (JWT CHEF; định danh tự động từ AuthContext): Tự động mở ContestSubmitModal khi truy cập /contests?id=3001 với cuộc thi đang active. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Tự động mở ContestSubmitModal khi truy cập /contests?id=3001 với cuộc thi đang active' dưới vai trò Chef.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Chef'; isAuthenticated=True; URL /contests?id=3001 (isActive=true) |
| 8 | **Kết quả mong đợi** | ContestsPage L120-128 tự mở ContestSubmitModal cho contest 3001 tương ứng với trạng thái đăng nhập. Phiên Chef giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Chef, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 35. UI-CONTEST-0035 — /contests [Admin] — Tự động mở ContestSubmitModal khi truy cập /contests?id=3001 với cuộc thi đang active [UI-CONTEST-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0035 |
| 3 | **Tên kiểm thử** | /contests [Admin] — Tự động mở ContestSubmitModal khi truy cập /contests?id=3001 với cuộc thi đang active [UI-CONTEST-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho quản trị viên (JWT ADMIN; định danh tự động từ AuthContext, có quyền đối chiếu /admin?tab=contests): Tự động mở ContestSubmitModal khi truy cập /contests?id=3001 với cuộc thi đang active. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Tự động mở ContestSubmitModal khi truy cập /contests?id=3001 với cuộc thi đang active' dưới vai trò Admin.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Admin'; isAuthenticated=True; URL /contests?id=3001 (isActive=true) |
| 8 | **Kết quả mong đợi** | ContestsPage L120-128 tự mở ContestSubmitModal cho contest 3001 tương ứng với trạng thái đăng nhập. Phiên Admin giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Admin, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 36. UI-CONTEST-0036 — /contests [Guest] — Không tự mở modal nộp bài khi /contests?id=3002 trỏ tới cuộc thi đã kết thúc hoặc ID không tồn tại [UI-CONTEST-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0036 |
| 3 | **Tên kiểm thử** | /contests [Guest] — Không tự mở modal nộp bài khi /contests?id=3002 trỏ tới cuộc thi đã kết thúc hoặc ID không tồn tại [UI-CONTEST-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho khách vãng lai (không có JWT; nộp bài/bình chọn qua trường định danh Guest): Không tự mở modal nộp bài khi /contests?id=3002 trỏ tới cuộc thi đã kết thúc hoặc ID không tồn tại. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản 'Không tự mở modal nộp bài khi /contests?id=3002 trỏ tới cuộc thi đã kết thúc hoặc ID không tồn tại' dưới vai trò Guest.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Guest'; isAuthenticated=False; URL /contests?id=3002 (isActive=false) |
| 8 | **Kết quả mong đợi** | Trang hiển thị danh sách bình thường, không bật modal nộp bài cho cuộc thi đã đóng. Phiên Guest thao tác công khai không cần token (điền guestName/guestEmail khi nộp bài). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 37. UI-CONTEST-0037 — /contests [Member active] — Không tự mở modal nộp bài khi /contests?id=3002 trỏ tới cuộc thi đã kết thúc hoặc ID không tồn tại [UI-CONTEST-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0037 |
| 3 | **Tên kiểm thử** | /contests [Member active] — Không tự mở modal nộp bài khi /contests?id=3002 trỏ tới cuộc thi đã kết thúc hoặc ID không tồn tại [UI-CONTEST-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho hội viên còn hạn (JWT MEMBER active; định danh tự động từ AuthContext): Không tự mở modal nộp bài khi /contests?id=3002 trỏ tới cuộc thi đã kết thúc hoặc ID không tồn tại. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Không tự mở modal nộp bài khi /contests?id=3002 trỏ tới cuộc thi đã kết thúc hoặc ID không tồn tại' dưới vai trò Member active.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Member active'; isAuthenticated=True; URL /contests?id=3002 (isActive=false) |
| 8 | **Kết quả mong đợi** | Trang hiển thị danh sách bình thường, không bật modal nộp bài cho cuộc thi đã đóng. Phiên Member active giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Member active, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 38. UI-CONTEST-0038 — /contests [Member expired] — Không tự mở modal nộp bài khi /contests?id=3002 trỏ tới cuộc thi đã kết thúc hoặc ID không tồn tại [UI-CONTEST-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0038 |
| 3 | **Tên kiểm thử** | /contests [Member expired] — Không tự mở modal nộp bài khi /contests?id=3002 trỏ tới cuộc thi đã kết thúc hoặc ID không tồn tại [UI-CONTEST-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho hội viên hết hạn gói (JWT MEMBER expired; vẫn được thi và vote miễn phí theo SRS): Không tự mở modal nộp bài khi /contests?id=3002 trỏ tới cuộc thi đã kết thúc hoặc ID không tồn tại. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Không tự mở modal nộp bài khi /contests?id=3002 trỏ tới cuộc thi đã kết thúc hoặc ID không tồn tại' dưới vai trò Member expired.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Member expired'; isAuthenticated=True; URL /contests?id=3002 (isActive=false) |
| 8 | **Kết quả mong đợi** | Trang hiển thị danh sách bình thường, không bật modal nộp bài cho cuộc thi đã đóng. Phiên Member expired giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Member expired, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 39. UI-CONTEST-0039 — /contests [Chef] — Không tự mở modal nộp bài khi /contests?id=3002 trỏ tới cuộc thi đã kết thúc hoặc ID không tồn tại [UI-CONTEST-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0039 |
| 3 | **Tên kiểm thử** | /contests [Chef] — Không tự mở modal nộp bài khi /contests?id=3002 trỏ tới cuộc thi đã kết thúc hoặc ID không tồn tại [UI-CONTEST-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho đầu bếp Resident Chef (JWT CHEF; định danh tự động từ AuthContext): Không tự mở modal nộp bài khi /contests?id=3002 trỏ tới cuộc thi đã kết thúc hoặc ID không tồn tại. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Không tự mở modal nộp bài khi /contests?id=3002 trỏ tới cuộc thi đã kết thúc hoặc ID không tồn tại' dưới vai trò Chef.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Chef'; isAuthenticated=True; URL /contests?id=3002 (isActive=false) |
| 8 | **Kết quả mong đợi** | Trang hiển thị danh sách bình thường, không bật modal nộp bài cho cuộc thi đã đóng. Phiên Chef giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Chef, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 40. UI-CONTEST-0040 — /contests [Admin] — Không tự mở modal nộp bài khi /contests?id=3002 trỏ tới cuộc thi đã kết thúc hoặc ID không tồn tại [UI-CONTEST-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0040 |
| 3 | **Tên kiểm thử** | /contests [Admin] — Không tự mở modal nộp bài khi /contests?id=3002 trỏ tới cuộc thi đã kết thúc hoặc ID không tồn tại [UI-CONTEST-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho quản trị viên (JWT ADMIN; định danh tự động từ AuthContext, có quyền đối chiếu /admin?tab=contests): Không tự mở modal nộp bài khi /contests?id=3002 trỏ tới cuộc thi đã kết thúc hoặc ID không tồn tại. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Không tự mở modal nộp bài khi /contests?id=3002 trỏ tới cuộc thi đã kết thúc hoặc ID không tồn tại' dưới vai trò Admin.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Admin'; isAuthenticated=True; URL /contests?id=3002 (isActive=false) |
| 8 | **Kết quả mong đợi** | Trang hiển thị danh sách bình thường, không bật modal nộp bài cho cuộc thi đã đóng. Phiên Admin giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Admin, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 41. UI-CONTEST-0041 — /contests [Guest] — Nộp bài dự thi cuộc thi loại RECIPE thành công và tăng entryCount lạc quan (+1) [UI-CONTEST-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0041 |
| 3 | **Tên kiểm thử** | /contests [Guest] — Nộp bài dự thi cuộc thi loại RECIPE thành công và tăng entryCount lạc quan (+1) [UI-CONTEST-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho khách vãng lai (không có JWT; nộp bài/bình chọn qua trường định danh Guest): Nộp bài dự thi cuộc thi loại RECIPE thành công và tăng entryCount lạc quan (+1). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản 'Nộp bài dự thi cuộc thi loại RECIPE thành công và tăng entryCount lạc quan (+1)' dưới vai trò Guest.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Guest'; isAuthenticated=False; contestType='RECIPE'; POST /contests/3001/entries -> 201 |
| 8 | **Kết quả mong đợi** | Hiện thông báo 'Your contest entry has been submitted...'; entryCount trên thẻ cuộc thi 3001 tăng +1. Phiên Guest thao tác công khai không cần token (điền guestName/guestEmail khi nộp bài). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 42. UI-CONTEST-0042 — /contests [Member active] — Nộp bài dự thi cuộc thi loại RECIPE thành công và tăng entryCount lạc quan (+1) [UI-CONTEST-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0042 |
| 3 | **Tên kiểm thử** | /contests [Member active] — Nộp bài dự thi cuộc thi loại RECIPE thành công và tăng entryCount lạc quan (+1) [UI-CONTEST-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho hội viên còn hạn (JWT MEMBER active; định danh tự động từ AuthContext): Nộp bài dự thi cuộc thi loại RECIPE thành công và tăng entryCount lạc quan (+1). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Nộp bài dự thi cuộc thi loại RECIPE thành công và tăng entryCount lạc quan (+1)' dưới vai trò Member active.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Member active'; isAuthenticated=True; contestType='RECIPE'; POST /contests/3001/entries -> 201 |
| 8 | **Kết quả mong đợi** | Hiện thông báo 'Your contest entry has been submitted...'; entryCount trên thẻ cuộc thi 3001 tăng +1. Phiên Member active giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Member active, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 43. UI-CONTEST-0043 — /contests [Member expired] — Nộp bài dự thi cuộc thi loại RECIPE thành công và tăng entryCount lạc quan (+1) [UI-CONTEST-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0043 |
| 3 | **Tên kiểm thử** | /contests [Member expired] — Nộp bài dự thi cuộc thi loại RECIPE thành công và tăng entryCount lạc quan (+1) [UI-CONTEST-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho hội viên hết hạn gói (JWT MEMBER expired; vẫn được thi và vote miễn phí theo SRS): Nộp bài dự thi cuộc thi loại RECIPE thành công và tăng entryCount lạc quan (+1). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Nộp bài dự thi cuộc thi loại RECIPE thành công và tăng entryCount lạc quan (+1)' dưới vai trò Member expired.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Member expired'; isAuthenticated=True; contestType='RECIPE'; POST /contests/3001/entries -> 201 |
| 8 | **Kết quả mong đợi** | Hiện thông báo 'Your contest entry has been submitted...'; entryCount trên thẻ cuộc thi 3001 tăng +1. Phiên Member expired giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Member expired, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 44. UI-CONTEST-0044 — /contests [Chef] — Nộp bài dự thi cuộc thi loại RECIPE thành công và tăng entryCount lạc quan (+1) [UI-CONTEST-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0044 |
| 3 | **Tên kiểm thử** | /contests [Chef] — Nộp bài dự thi cuộc thi loại RECIPE thành công và tăng entryCount lạc quan (+1) [UI-CONTEST-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho đầu bếp Resident Chef (JWT CHEF; định danh tự động từ AuthContext): Nộp bài dự thi cuộc thi loại RECIPE thành công và tăng entryCount lạc quan (+1). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Nộp bài dự thi cuộc thi loại RECIPE thành công và tăng entryCount lạc quan (+1)' dưới vai trò Chef.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Chef'; isAuthenticated=True; contestType='RECIPE'; POST /contests/3001/entries -> 201 |
| 8 | **Kết quả mong đợi** | Hiện thông báo 'Your contest entry has been submitted...'; entryCount trên thẻ cuộc thi 3001 tăng +1. Phiên Chef giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Chef, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 45. UI-CONTEST-0045 — /contests [Admin] — Nộp bài dự thi cuộc thi loại RECIPE thành công và tăng entryCount lạc quan (+1) [UI-CONTEST-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0045 |
| 3 | **Tên kiểm thử** | /contests [Admin] — Nộp bài dự thi cuộc thi loại RECIPE thành công và tăng entryCount lạc quan (+1) [UI-CONTEST-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho quản trị viên (JWT ADMIN; định danh tự động từ AuthContext, có quyền đối chiếu /admin?tab=contests): Nộp bài dự thi cuộc thi loại RECIPE thành công và tăng entryCount lạc quan (+1). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Nộp bài dự thi cuộc thi loại RECIPE thành công và tăng entryCount lạc quan (+1)' dưới vai trò Admin.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Admin'; isAuthenticated=True; contestType='RECIPE'; POST /contests/3001/entries -> 201 |
| 8 | **Kết quả mong đợi** | Hiện thông báo 'Your contest entry has been submitted...'; entryCount trên thẻ cuộc thi 3001 tăng +1. Phiên Admin giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Admin, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 46. UI-CONTEST-0046 — /contests [Guest] — Nộp bài dự thi cuộc thi loại TIP thành công với tipContent [UI-CONTEST-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0046 |
| 3 | **Tên kiểm thử** | /contests [Guest] — Nộp bài dự thi cuộc thi loại TIP thành công với tipContent [UI-CONTEST-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho khách vãng lai (không có JWT; nộp bài/bình chọn qua trường định danh Guest): Nộp bài dự thi cuộc thi loại TIP thành công với tipContent. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản 'Nộp bài dự thi cuộc thi loại TIP thành công với tipContent' dưới vai trò Guest.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Guest'; isAuthenticated=False; contestType='TIP'; POST /contests/3002/entries -> 201 |
| 8 | **Kết quả mong đợi** | Payload gửi tipContent hợp lệ, ingredients=null, cookingProcedure=null; tạo đúng 1 bài dự thi. Phiên Guest thao tác công khai không cần token (điền guestName/guestEmail khi nộp bài). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 47. UI-CONTEST-0047 — /contests [Member active] — Nộp bài dự thi cuộc thi loại TIP thành công với tipContent [UI-CONTEST-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0047 |
| 3 | **Tên kiểm thử** | /contests [Member active] — Nộp bài dự thi cuộc thi loại TIP thành công với tipContent [UI-CONTEST-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho hội viên còn hạn (JWT MEMBER active; định danh tự động từ AuthContext): Nộp bài dự thi cuộc thi loại TIP thành công với tipContent. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Nộp bài dự thi cuộc thi loại TIP thành công với tipContent' dưới vai trò Member active.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Member active'; isAuthenticated=True; contestType='TIP'; POST /contests/3002/entries -> 201 |
| 8 | **Kết quả mong đợi** | Payload gửi tipContent hợp lệ, ingredients=null, cookingProcedure=null; tạo đúng 1 bài dự thi. Phiên Member active giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Member active, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 48. UI-CONTEST-0048 — /contests [Member expired] — Nộp bài dự thi cuộc thi loại TIP thành công với tipContent [UI-CONTEST-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0048 |
| 3 | **Tên kiểm thử** | /contests [Member expired] — Nộp bài dự thi cuộc thi loại TIP thành công với tipContent [UI-CONTEST-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho hội viên hết hạn gói (JWT MEMBER expired; vẫn được thi và vote miễn phí theo SRS): Nộp bài dự thi cuộc thi loại TIP thành công với tipContent. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Nộp bài dự thi cuộc thi loại TIP thành công với tipContent' dưới vai trò Member expired.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Member expired'; isAuthenticated=True; contestType='TIP'; POST /contests/3002/entries -> 201 |
| 8 | **Kết quả mong đợi** | Payload gửi tipContent hợp lệ, ingredients=null, cookingProcedure=null; tạo đúng 1 bài dự thi. Phiên Member expired giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Member expired, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 49. UI-CONTEST-0049 — /contests [Chef] — Nộp bài dự thi cuộc thi loại TIP thành công với tipContent [UI-CONTEST-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0049 |
| 3 | **Tên kiểm thử** | /contests [Chef] — Nộp bài dự thi cuộc thi loại TIP thành công với tipContent [UI-CONTEST-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho đầu bếp Resident Chef (JWT CHEF; định danh tự động từ AuthContext): Nộp bài dự thi cuộc thi loại TIP thành công với tipContent. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Nộp bài dự thi cuộc thi loại TIP thành công với tipContent' dưới vai trò Chef.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Chef'; isAuthenticated=True; contestType='TIP'; POST /contests/3002/entries -> 201 |
| 8 | **Kết quả mong đợi** | Payload gửi tipContent hợp lệ, ingredients=null, cookingProcedure=null; tạo đúng 1 bài dự thi. Phiên Chef giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Chef, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 50. UI-CONTEST-0050 — /contests [Admin] — Nộp bài dự thi cuộc thi loại TIP thành công với tipContent [UI-CONTEST-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0050 |
| 3 | **Tên kiểm thử** | /contests [Admin] — Nộp bài dự thi cuộc thi loại TIP thành công với tipContent [UI-CONTEST-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho quản trị viên (JWT ADMIN; định danh tự động từ AuthContext, có quyền đối chiếu /admin?tab=contests): Nộp bài dự thi cuộc thi loại TIP thành công với tipContent. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Nộp bài dự thi cuộc thi loại TIP thành công với tipContent' dưới vai trò Admin.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Admin'; isAuthenticated=True; contestType='TIP'; POST /contests/3002/entries -> 201 |
| 8 | **Kết quả mong đợi** | Payload gửi tipContent hợp lệ, ingredients=null, cookingProcedure=null; tạo đúng 1 bài dự thi. Phiên Admin giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Admin, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 51. UI-CONTEST-0051 — /contests [Guest] — Validation nộp bài: chặn khi thiếu tiêu đề bài dự thi (title rỗng/khoảng trắng) [UI-CONTEST-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0051 |
| 3 | **Tên kiểm thử** | /contests [Guest] — Validation nộp bài: chặn khi thiếu tiêu đề bài dự thi (title rỗng/khoảng trắng) [UI-CONTEST-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho khách vãng lai (không có JWT; nộp bài/bình chọn qua trường định danh Guest): Validation nộp bài: chặn khi thiếu tiêu đề bài dự thi (title rỗng/khoảng trắng). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản 'Validation nộp bài: chặn khi thiếu tiêu đề bài dự thi (title rỗng/khoảng trắng)' dưới vai trò Guest.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Guest'; isAuthenticated=False; title='   ' |
| 8 | **Kết quả mong đợi** | Hiện 'Please enter a submission title.'; không phát sinh request POST /entries. Phiên Guest thao tác công khai không cần token (điền guestName/guestEmail khi nộp bài). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 52. UI-CONTEST-0052 — /contests [Member active] — Validation nộp bài: chặn khi thiếu tiêu đề bài dự thi (title rỗng/khoảng trắng) [UI-CONTEST-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0052 |
| 3 | **Tên kiểm thử** | /contests [Member active] — Validation nộp bài: chặn khi thiếu tiêu đề bài dự thi (title rỗng/khoảng trắng) [UI-CONTEST-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho hội viên còn hạn (JWT MEMBER active; định danh tự động từ AuthContext): Validation nộp bài: chặn khi thiếu tiêu đề bài dự thi (title rỗng/khoảng trắng). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Validation nộp bài: chặn khi thiếu tiêu đề bài dự thi (title rỗng/khoảng trắng)' dưới vai trò Member active.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Member active'; isAuthenticated=True; title='   ' |
| 8 | **Kết quả mong đợi** | Hiện 'Please enter a submission title.'; không phát sinh request POST /entries. Phiên Member active giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Member active, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 53. UI-CONTEST-0053 — /contests [Member expired] — Validation nộp bài: chặn khi thiếu tiêu đề bài dự thi (title rỗng/khoảng trắng) [UI-CONTEST-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0053 |
| 3 | **Tên kiểm thử** | /contests [Member expired] — Validation nộp bài: chặn khi thiếu tiêu đề bài dự thi (title rỗng/khoảng trắng) [UI-CONTEST-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho hội viên hết hạn gói (JWT MEMBER expired; vẫn được thi và vote miễn phí theo SRS): Validation nộp bài: chặn khi thiếu tiêu đề bài dự thi (title rỗng/khoảng trắng). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Validation nộp bài: chặn khi thiếu tiêu đề bài dự thi (title rỗng/khoảng trắng)' dưới vai trò Member expired.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Member expired'; isAuthenticated=True; title='   ' |
| 8 | **Kết quả mong đợi** | Hiện 'Please enter a submission title.'; không phát sinh request POST /entries. Phiên Member expired giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Member expired, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 54. UI-CONTEST-0054 — /contests [Chef] — Validation nộp bài: chặn khi thiếu tiêu đề bài dự thi (title rỗng/khoảng trắng) [UI-CONTEST-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0054 |
| 3 | **Tên kiểm thử** | /contests [Chef] — Validation nộp bài: chặn khi thiếu tiêu đề bài dự thi (title rỗng/khoảng trắng) [UI-CONTEST-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho đầu bếp Resident Chef (JWT CHEF; định danh tự động từ AuthContext): Validation nộp bài: chặn khi thiếu tiêu đề bài dự thi (title rỗng/khoảng trắng). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Validation nộp bài: chặn khi thiếu tiêu đề bài dự thi (title rỗng/khoảng trắng)' dưới vai trò Chef.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Chef'; isAuthenticated=True; title='   ' |
| 8 | **Kết quả mong đợi** | Hiện 'Please enter a submission title.'; không phát sinh request POST /entries. Phiên Chef giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Chef, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 55. UI-CONTEST-0055 — /contests [Admin] — Validation nộp bài: chặn khi thiếu tiêu đề bài dự thi (title rỗng/khoảng trắng) [UI-CONTEST-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0055 |
| 3 | **Tên kiểm thử** | /contests [Admin] — Validation nộp bài: chặn khi thiếu tiêu đề bài dự thi (title rỗng/khoảng trắng) [UI-CONTEST-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho quản trị viên (JWT ADMIN; định danh tự động từ AuthContext, có quyền đối chiếu /admin?tab=contests): Validation nộp bài: chặn khi thiếu tiêu đề bài dự thi (title rỗng/khoảng trắng). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Validation nộp bài: chặn khi thiếu tiêu đề bài dự thi (title rỗng/khoảng trắng)' dưới vai trò Admin.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Admin'; isAuthenticated=True; title='   ' |
| 8 | **Kết quả mong đợi** | Hiện 'Please enter a submission title.'; không phát sinh request POST /entries. Phiên Admin giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Admin, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 56. UI-CONTEST-0056 — /contests [Guest] — Hiển thị và kiểm tra trường định danh người dự thi (guestName/guestEmail vs JWT user) trong ContestSubmitModal [UI-CONTEST-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0056 |
| 3 | **Tên kiểm thử** | /contests [Guest] — Hiển thị và kiểm tra trường định danh người dự thi (guestName/guestEmail vs JWT user) trong ContestSubmitModal [UI-CONTEST-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho khách vãng lai (không có JWT; nộp bài/bình chọn qua trường định danh Guest): Hiển thị và kiểm tra trường định danh người dự thi (guestName/guestEmail vs JWT user) trong ContestSubmitModal. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Guest (isAuthenticated=False).<br>2. Mở ContestSubmitModal ở chế độ Guest, để trống guestEmail và bấm Submit.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Guest'; isAuthenticated=False; Mở ContestSubmitModal cho contest 3001 |
| 8 | **Kết quả mong đợi** | Vì là Guest (isAuthenticated=false), modal hiển thị 2 ô bắt buộc Your Name & Your Email; nếu bỏ trống một trong hai ô và bấm Submit sẽ hiện 'Please provide your name and email as a guest participant.' và không gọi API. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 57. UI-CONTEST-0057 — /contests [Member active] — Hiển thị và kiểm tra trường định danh người dự thi (guestName/guestEmail vs JWT user) trong ContestSubmitModal [UI-CONTEST-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0057 |
| 3 | **Tên kiểm thử** | /contests [Member active] — Hiển thị và kiểm tra trường định danh người dự thi (guestName/guestEmail vs JWT user) trong ContestSubmitModal [UI-CONTEST-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho hội viên còn hạn (JWT MEMBER active; định danh tự động từ AuthContext): Hiển thị và kiểm tra trường định danh người dự thi (guestName/guestEmail vs JWT user) trong ContestSubmitModal. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Member active (isAuthenticated=True).<br>2. Mở ContestSubmitModal với phiên Member active và kiểm tra vùng thông tin người nộp.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Member active'; isAuthenticated=True; Mở ContestSubmitModal cho contest 3001 |
| 8 | **Kết quả mong đợi** | Vì đã đăng nhập (Member active, isAuthenticated=true), modal ẩn 2 ô guestName/guestEmail và sử dụng danh tính phiên Member active, không bắt người dùng nhập lại tên/email. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 58. UI-CONTEST-0058 — /contests [Member expired] — Hiển thị và kiểm tra trường định danh người dự thi (guestName/guestEmail vs JWT user) trong ContestSubmitModal [UI-CONTEST-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0058 |
| 3 | **Tên kiểm thử** | /contests [Member expired] — Hiển thị và kiểm tra trường định danh người dự thi (guestName/guestEmail vs JWT user) trong ContestSubmitModal [UI-CONTEST-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho hội viên hết hạn gói (JWT MEMBER expired; vẫn được thi và vote miễn phí theo SRS): Hiển thị và kiểm tra trường định danh người dự thi (guestName/guestEmail vs JWT user) trong ContestSubmitModal. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Member expired (isAuthenticated=True).<br>2. Mở ContestSubmitModal với phiên Member expired và kiểm tra vùng thông tin người nộp.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Member expired'; isAuthenticated=True; Mở ContestSubmitModal cho contest 3001 |
| 8 | **Kết quả mong đợi** | Vì đã đăng nhập (Member expired, isAuthenticated=true), modal ẩn 2 ô guestName/guestEmail và sử dụng danh tính phiên Member expired, không bắt người dùng nhập lại tên/email. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 59. UI-CONTEST-0059 — /contests [Chef] — Hiển thị và kiểm tra trường định danh người dự thi (guestName/guestEmail vs JWT user) trong ContestSubmitModal [UI-CONTEST-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0059 |
| 3 | **Tên kiểm thử** | /contests [Chef] — Hiển thị và kiểm tra trường định danh người dự thi (guestName/guestEmail vs JWT user) trong ContestSubmitModal [UI-CONTEST-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho đầu bếp Resident Chef (JWT CHEF; định danh tự động từ AuthContext): Hiển thị và kiểm tra trường định danh người dự thi (guestName/guestEmail vs JWT user) trong ContestSubmitModal. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Chef (isAuthenticated=True).<br>2. Mở ContestSubmitModal với phiên Chef và kiểm tra vùng thông tin người nộp.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Chef'; isAuthenticated=True; Mở ContestSubmitModal cho contest 3001 |
| 8 | **Kết quả mong đợi** | Vì đã đăng nhập (Chef, isAuthenticated=true), modal ẩn 2 ô guestName/guestEmail và sử dụng danh tính phiên Chef, không bắt người dùng nhập lại tên/email. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 60. UI-CONTEST-0060 — /contests [Admin] — Hiển thị và kiểm tra trường định danh người dự thi (guestName/guestEmail vs JWT user) trong ContestSubmitModal [UI-CONTEST-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0060 |
| 3 | **Tên kiểm thử** | /contests [Admin] — Hiển thị và kiểm tra trường định danh người dự thi (guestName/guestEmail vs JWT user) trong ContestSubmitModal [UI-CONTEST-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho quản trị viên (JWT ADMIN; định danh tự động từ AuthContext, có quyền đối chiếu /admin?tab=contests): Hiển thị và kiểm tra trường định danh người dự thi (guestName/guestEmail vs JWT user) trong ContestSubmitModal. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Admin (isAuthenticated=True).<br>2. Mở ContestSubmitModal với phiên Admin và kiểm tra vùng thông tin người nộp.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Admin'; isAuthenticated=True; Mở ContestSubmitModal cho contest 3001 |
| 8 | **Kết quả mong đợi** | Vì đã đăng nhập (Admin, isAuthenticated=true), modal ẩn 2 ô guestName/guestEmail và sử dụng danh tính phiên Admin, không bắt người dùng nhập lại tên/email. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 61. UI-CONTEST-0061 — /contests [Guest] — Validation nộp bài RECIPE: chặn khi thiếu ingredients hoặc cookingProcedure [UI-CONTEST-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0061 |
| 3 | **Tên kiểm thử** | /contests [Guest] — Validation nộp bài RECIPE: chặn khi thiếu ingredients hoặc cookingProcedure [UI-CONTEST-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho khách vãng lai (không có JWT; nộp bài/bình chọn qua trường định danh Guest): Validation nộp bài RECIPE: chặn khi thiếu ingredients hoặc cookingProcedure. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản 'Validation nộp bài RECIPE: chặn khi thiếu ingredients hoặc cookingProcedure' dưới vai trò Guest.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Guest'; isAuthenticated=False; contestType='RECIPE'; ingredients='' |
| 8 | **Kết quả mong đợi** | Hiện 'Recipe contests require ingredients and cooking procedure.'; không gọi API. Phiên Guest thao tác công khai không cần token (điền guestName/guestEmail khi nộp bài). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 62. UI-CONTEST-0062 — /contests [Member active] — Validation nộp bài RECIPE: chặn khi thiếu ingredients hoặc cookingProcedure [UI-CONTEST-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0062 |
| 3 | **Tên kiểm thử** | /contests [Member active] — Validation nộp bài RECIPE: chặn khi thiếu ingredients hoặc cookingProcedure [UI-CONTEST-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho hội viên còn hạn (JWT MEMBER active; định danh tự động từ AuthContext): Validation nộp bài RECIPE: chặn khi thiếu ingredients hoặc cookingProcedure. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Validation nộp bài RECIPE: chặn khi thiếu ingredients hoặc cookingProcedure' dưới vai trò Member active.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Member active'; isAuthenticated=True; contestType='RECIPE'; ingredients='' |
| 8 | **Kết quả mong đợi** | Hiện 'Recipe contests require ingredients and cooking procedure.'; không gọi API. Phiên Member active giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Member active, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 63. UI-CONTEST-0063 — /contests [Member expired] — Validation nộp bài RECIPE: chặn khi thiếu ingredients hoặc cookingProcedure [UI-CONTEST-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0063 |
| 3 | **Tên kiểm thử** | /contests [Member expired] — Validation nộp bài RECIPE: chặn khi thiếu ingredients hoặc cookingProcedure [UI-CONTEST-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho hội viên hết hạn gói (JWT MEMBER expired; vẫn được thi và vote miễn phí theo SRS): Validation nộp bài RECIPE: chặn khi thiếu ingredients hoặc cookingProcedure. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Validation nộp bài RECIPE: chặn khi thiếu ingredients hoặc cookingProcedure' dưới vai trò Member expired.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Member expired'; isAuthenticated=True; contestType='RECIPE'; ingredients='' |
| 8 | **Kết quả mong đợi** | Hiện 'Recipe contests require ingredients and cooking procedure.'; không gọi API. Phiên Member expired giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Member expired, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 64. UI-CONTEST-0064 — /contests [Chef] — Validation nộp bài RECIPE: chặn khi thiếu ingredients hoặc cookingProcedure [UI-CONTEST-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0064 |
| 3 | **Tên kiểm thử** | /contests [Chef] — Validation nộp bài RECIPE: chặn khi thiếu ingredients hoặc cookingProcedure [UI-CONTEST-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho đầu bếp Resident Chef (JWT CHEF; định danh tự động từ AuthContext): Validation nộp bài RECIPE: chặn khi thiếu ingredients hoặc cookingProcedure. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Validation nộp bài RECIPE: chặn khi thiếu ingredients hoặc cookingProcedure' dưới vai trò Chef.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Chef'; isAuthenticated=True; contestType='RECIPE'; ingredients='' |
| 8 | **Kết quả mong đợi** | Hiện 'Recipe contests require ingredients and cooking procedure.'; không gọi API. Phiên Chef giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Chef, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 65. UI-CONTEST-0065 — /contests [Admin] — Validation nộp bài RECIPE: chặn khi thiếu ingredients hoặc cookingProcedure [UI-CONTEST-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0065 |
| 3 | **Tên kiểm thử** | /contests [Admin] — Validation nộp bài RECIPE: chặn khi thiếu ingredients hoặc cookingProcedure [UI-CONTEST-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho quản trị viên (JWT ADMIN; định danh tự động từ AuthContext, có quyền đối chiếu /admin?tab=contests): Validation nộp bài RECIPE: chặn khi thiếu ingredients hoặc cookingProcedure. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Validation nộp bài RECIPE: chặn khi thiếu ingredients hoặc cookingProcedure' dưới vai trò Admin.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Admin'; isAuthenticated=True; contestType='RECIPE'; ingredients='' |
| 8 | **Kết quả mong đợi** | Hiện 'Recipe contests require ingredients and cooking procedure.'; không gọi API. Phiên Admin giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Admin, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 66. UI-CONTEST-0066 — /contests [Guest] — Validation nộp bài TIP: chặn khi thiếu tipContent [UI-CONTEST-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0066 |
| 3 | **Tên kiểm thử** | /contests [Guest] — Validation nộp bài TIP: chặn khi thiếu tipContent [UI-CONTEST-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho khách vãng lai (không có JWT; nộp bài/bình chọn qua trường định danh Guest): Validation nộp bài TIP: chặn khi thiếu tipContent. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản 'Validation nộp bài TIP: chặn khi thiếu tipContent' dưới vai trò Guest.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Guest'; isAuthenticated=False; contestType='TIP'; tipContent='   ' |
| 8 | **Kết quả mong đợi** | Hiện 'Tip contests require tip content.'; không gọi API. Phiên Guest thao tác công khai không cần token (điền guestName/guestEmail khi nộp bài). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 67. UI-CONTEST-0067 — /contests [Member active] — Validation nộp bài TIP: chặn khi thiếu tipContent [UI-CONTEST-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0067 |
| 3 | **Tên kiểm thử** | /contests [Member active] — Validation nộp bài TIP: chặn khi thiếu tipContent [UI-CONTEST-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho hội viên còn hạn (JWT MEMBER active; định danh tự động từ AuthContext): Validation nộp bài TIP: chặn khi thiếu tipContent. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Validation nộp bài TIP: chặn khi thiếu tipContent' dưới vai trò Member active.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Member active'; isAuthenticated=True; contestType='TIP'; tipContent='   ' |
| 8 | **Kết quả mong đợi** | Hiện 'Tip contests require tip content.'; không gọi API. Phiên Member active giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Member active, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 68. UI-CONTEST-0068 — /contests [Member expired] — Validation nộp bài TIP: chặn khi thiếu tipContent [UI-CONTEST-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0068 |
| 3 | **Tên kiểm thử** | /contests [Member expired] — Validation nộp bài TIP: chặn khi thiếu tipContent [UI-CONTEST-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho hội viên hết hạn gói (JWT MEMBER expired; vẫn được thi và vote miễn phí theo SRS): Validation nộp bài TIP: chặn khi thiếu tipContent. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Validation nộp bài TIP: chặn khi thiếu tipContent' dưới vai trò Member expired.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Member expired'; isAuthenticated=True; contestType='TIP'; tipContent='   ' |
| 8 | **Kết quả mong đợi** | Hiện 'Tip contests require tip content.'; không gọi API. Phiên Member expired giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Member expired, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 69. UI-CONTEST-0069 — /contests [Chef] — Validation nộp bài TIP: chặn khi thiếu tipContent [UI-CONTEST-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0069 |
| 3 | **Tên kiểm thử** | /contests [Chef] — Validation nộp bài TIP: chặn khi thiếu tipContent [UI-CONTEST-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho đầu bếp Resident Chef (JWT CHEF; định danh tự động từ AuthContext): Validation nộp bài TIP: chặn khi thiếu tipContent. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Validation nộp bài TIP: chặn khi thiếu tipContent' dưới vai trò Chef.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Chef'; isAuthenticated=True; contestType='TIP'; tipContent='   ' |
| 8 | **Kết quả mong đợi** | Hiện 'Tip contests require tip content.'; không gọi API. Phiên Chef giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Chef, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 70. UI-CONTEST-0070 — /contests [Admin] — Validation nộp bài TIP: chặn khi thiếu tipContent [UI-CONTEST-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0070 |
| 3 | **Tên kiểm thử** | /contests [Admin] — Validation nộp bài TIP: chặn khi thiếu tipContent [UI-CONTEST-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho quản trị viên (JWT ADMIN; định danh tự động từ AuthContext, có quyền đối chiếu /admin?tab=contests): Validation nộp bài TIP: chặn khi thiếu tipContent. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Validation nộp bài TIP: chặn khi thiếu tipContent' dưới vai trò Admin.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Admin'; isAuthenticated=True; contestType='TIP'; tipContent='   ' |
| 8 | **Kết quả mong đợi** | Hiện 'Tip contests require tip content.'; không gọi API. Phiên Admin giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Admin, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 71. UI-CONTEST-0071 — /contests [Guest] — Kiểm tra contract payload định danh khi gửi POST /api/contests/:id/entries lên backend [UI-CONTEST-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0071 |
| 3 | **Tên kiểm thử** | /contests [Guest] — Kiểm tra contract payload định danh khi gửi POST /api/contests/:id/entries lên backend [UI-CONTEST-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho khách vãng lai (không có JWT; nộp bài/bình chọn qua trường định danh Guest): Kiểm tra contract payload định danh khi gửi POST /api/contests/:id/entries lên backend. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Guest (isAuthenticated=False).<br>2. Điền guestName='Guest Chef', guestEmail='guest@qa.local' cùng bài dự thi và gửi form.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Guest'; isAuthenticated=False; Submit bài dự thi hợp lệ lên /contests/3001/entries |
| 8 | **Kết quả mong đợi** | Request POST /api/contests/3001/entries không đính kèm header Authorization và truyền đúng guestName + guestEmail đã trim trong JSON body. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 72. UI-CONTEST-0072 — /contests [Member active] — Kiểm tra contract payload định danh khi gửi POST /api/contests/:id/entries lên backend [UI-CONTEST-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0072 |
| 3 | **Tên kiểm thử** | /contests [Member active] — Kiểm tra contract payload định danh khi gửi POST /api/contests/:id/entries lên backend [UI-CONTEST-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho hội viên còn hạn (JWT MEMBER active; định danh tự động từ AuthContext): Kiểm tra contract payload định danh khi gửi POST /api/contests/:id/entries lên backend. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Member active (isAuthenticated=True).<br>2. Điền tiêu đề & nội dung bài thi dưới phiên Member active và gửi form.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Member active'; isAuthenticated=True; Submit bài dự thi hợp lệ lên /contests/3001/entries |
| 8 | **Kết quả mong đợi** | Request POST /api/contests/3001/entries đính kèm Authorization: Bearer <jwt Member active> và truyền guestName=null, guestEmail=null đúng contract ContestsPage.jsx L162-163. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 73. UI-CONTEST-0073 — /contests [Member expired] — Kiểm tra contract payload định danh khi gửi POST /api/contests/:id/entries lên backend [UI-CONTEST-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0073 |
| 3 | **Tên kiểm thử** | /contests [Member expired] — Kiểm tra contract payload định danh khi gửi POST /api/contests/:id/entries lên backend [UI-CONTEST-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho hội viên hết hạn gói (JWT MEMBER expired; vẫn được thi và vote miễn phí theo SRS): Kiểm tra contract payload định danh khi gửi POST /api/contests/:id/entries lên backend. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Member expired (isAuthenticated=True).<br>2. Điền tiêu đề & nội dung bài thi dưới phiên Member expired và gửi form.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Member expired'; isAuthenticated=True; Submit bài dự thi hợp lệ lên /contests/3001/entries |
| 8 | **Kết quả mong đợi** | Request POST /api/contests/3001/entries đính kèm Authorization: Bearer <jwt Member expired> và truyền guestName=null, guestEmail=null đúng contract ContestsPage.jsx L162-163. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 74. UI-CONTEST-0074 — /contests [Chef] — Kiểm tra contract payload định danh khi gửi POST /api/contests/:id/entries lên backend [UI-CONTEST-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0074 |
| 3 | **Tên kiểm thử** | /contests [Chef] — Kiểm tra contract payload định danh khi gửi POST /api/contests/:id/entries lên backend [UI-CONTEST-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho đầu bếp Resident Chef (JWT CHEF; định danh tự động từ AuthContext): Kiểm tra contract payload định danh khi gửi POST /api/contests/:id/entries lên backend. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Chef (isAuthenticated=True).<br>2. Điền tiêu đề & nội dung bài thi dưới phiên Chef và gửi form.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Chef'; isAuthenticated=True; Submit bài dự thi hợp lệ lên /contests/3001/entries |
| 8 | **Kết quả mong đợi** | Request POST /api/contests/3001/entries đính kèm Authorization: Bearer <jwt Chef> và truyền guestName=null, guestEmail=null đúng contract ContestsPage.jsx L162-163. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 75. UI-CONTEST-0075 — /contests [Admin] — Kiểm tra contract payload định danh khi gửi POST /api/contests/:id/entries lên backend [UI-CONTEST-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0075 |
| 3 | **Tên kiểm thử** | /contests [Admin] — Kiểm tra contract payload định danh khi gửi POST /api/contests/:id/entries lên backend [UI-CONTEST-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho quản trị viên (JWT ADMIN; định danh tự động từ AuthContext, có quyền đối chiếu /admin?tab=contests): Kiểm tra contract payload định danh khi gửi POST /api/contests/:id/entries lên backend. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Admin (isAuthenticated=True).<br>2. Điền tiêu đề & nội dung bài thi dưới phiên Admin và gửi form.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Admin'; isAuthenticated=True; Submit bài dự thi hợp lệ lên /contests/3001/entries |
| 8 | **Kết quả mong đợi** | Request POST /api/contests/3001/entries đính kèm Authorization: Bearer <jwt Admin> và truyền guestName=null, guestEmail=null đúng contract ContestsPage.jsx L162-163. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 76. UI-CONTEST-0076 — /contests [Guest] — API nộp bài trả 400/409 (cuộc thi vừa hết hạn hoặc trùng bài) hiển thị đúng lỗi server [UI-CONTEST-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0076 |
| 3 | **Tên kiểm thử** | /contests [Guest] — API nộp bài trả 400/409 (cuộc thi vừa hết hạn hoặc trùng bài) hiển thị đúng lỗi server [UI-CONTEST-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho khách vãng lai (không có JWT; nộp bài/bình chọn qua trường định danh Guest): API nộp bài trả 400/409 (cuộc thi vừa hết hạn hoặc trùng bài) hiển thị đúng lỗi server. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản 'API nộp bài trả 400/409 (cuộc thi vừa hết hạn hoặc trùng bài) hiển thị đúng lỗi server' dưới vai trò Guest.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Guest'; isAuthenticated=False; POST /contests/3001/entries -> 400 {message:'Contest submission window is closed'} |
| 8 | **Kết quả mong đợi** | Hiện submitError từ server ngay trong modal; giữ nguyên dữ liệu đã gõ để người dùng sao lưu. Phiên Guest thao tác công khai không cần token (điền guestName/guestEmail khi nộp bài). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 77. UI-CONTEST-0077 — /contests [Member active] — API nộp bài trả 400/409 (cuộc thi vừa hết hạn hoặc trùng bài) hiển thị đúng lỗi server [UI-CONTEST-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0077 |
| 3 | **Tên kiểm thử** | /contests [Member active] — API nộp bài trả 400/409 (cuộc thi vừa hết hạn hoặc trùng bài) hiển thị đúng lỗi server [UI-CONTEST-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho hội viên còn hạn (JWT MEMBER active; định danh tự động từ AuthContext): API nộp bài trả 400/409 (cuộc thi vừa hết hạn hoặc trùng bài) hiển thị đúng lỗi server. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản 'API nộp bài trả 400/409 (cuộc thi vừa hết hạn hoặc trùng bài) hiển thị đúng lỗi server' dưới vai trò Member active.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Member active'; isAuthenticated=True; POST /contests/3001/entries -> 400 {message:'Contest submission window is closed'} |
| 8 | **Kết quả mong đợi** | Hiện submitError từ server ngay trong modal; giữ nguyên dữ liệu đã gõ để người dùng sao lưu. Phiên Member active giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Member active, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 78. UI-CONTEST-0078 — /contests [Member expired] — API nộp bài trả 400/409 (cuộc thi vừa hết hạn hoặc trùng bài) hiển thị đúng lỗi server [UI-CONTEST-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0078 |
| 3 | **Tên kiểm thử** | /contests [Member expired] — API nộp bài trả 400/409 (cuộc thi vừa hết hạn hoặc trùng bài) hiển thị đúng lỗi server [UI-CONTEST-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho hội viên hết hạn gói (JWT MEMBER expired; vẫn được thi và vote miễn phí theo SRS): API nộp bài trả 400/409 (cuộc thi vừa hết hạn hoặc trùng bài) hiển thị đúng lỗi server. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản 'API nộp bài trả 400/409 (cuộc thi vừa hết hạn hoặc trùng bài) hiển thị đúng lỗi server' dưới vai trò Member expired.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Member expired'; isAuthenticated=True; POST /contests/3001/entries -> 400 {message:'Contest submission window is closed'} |
| 8 | **Kết quả mong đợi** | Hiện submitError từ server ngay trong modal; giữ nguyên dữ liệu đã gõ để người dùng sao lưu. Phiên Member expired giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Member expired, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 79. UI-CONTEST-0079 — /contests [Chef] — API nộp bài trả 400/409 (cuộc thi vừa hết hạn hoặc trùng bài) hiển thị đúng lỗi server [UI-CONTEST-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0079 |
| 3 | **Tên kiểm thử** | /contests [Chef] — API nộp bài trả 400/409 (cuộc thi vừa hết hạn hoặc trùng bài) hiển thị đúng lỗi server [UI-CONTEST-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho đầu bếp Resident Chef (JWT CHEF; định danh tự động từ AuthContext): API nộp bài trả 400/409 (cuộc thi vừa hết hạn hoặc trùng bài) hiển thị đúng lỗi server. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện kịch bản 'API nộp bài trả 400/409 (cuộc thi vừa hết hạn hoặc trùng bài) hiển thị đúng lỗi server' dưới vai trò Chef.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Chef'; isAuthenticated=True; POST /contests/3001/entries -> 400 {message:'Contest submission window is closed'} |
| 8 | **Kết quả mong đợi** | Hiện submitError từ server ngay trong modal; giữ nguyên dữ liệu đã gõ để người dùng sao lưu. Phiên Chef giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Chef, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 80. UI-CONTEST-0080 — /contests [Admin] — API nộp bài trả 400/409 (cuộc thi vừa hết hạn hoặc trùng bài) hiển thị đúng lỗi server [UI-CONTEST-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0080 |
| 3 | **Tên kiểm thử** | /contests [Admin] — API nộp bài trả 400/409 (cuộc thi vừa hết hạn hoặc trùng bài) hiển thị đúng lỗi server [UI-CONTEST-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho quản trị viên (JWT ADMIN; định danh tự động từ AuthContext, có quyền đối chiếu /admin?tab=contests): API nộp bài trả 400/409 (cuộc thi vừa hết hạn hoặc trùng bài) hiển thị đúng lỗi server. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện kịch bản 'API nộp bài trả 400/409 (cuộc thi vừa hết hạn hoặc trùng bài) hiển thị đúng lỗi server' dưới vai trò Admin.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Admin'; isAuthenticated=True; POST /contests/3001/entries -> 400 {message:'Contest submission window is closed'} |
| 8 | **Kết quả mong đợi** | Hiện submitError từ server ngay trong modal; giữ nguyên dữ liệu đã gõ để người dùng sao lưu. Phiên Admin giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Admin, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 81. UI-CONTEST-0081 — /contests [Guest] — Đóng ContestSubmitModal và ContestVotingModal bằng phím Escape trả focus về nút kích hoạt [UI-CONTEST-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0081 |
| 3 | **Tên kiểm thử** | /contests [Guest] — Đóng ContestSubmitModal và ContestVotingModal bằng phím Escape trả focus về nút kích hoạt [UI-CONTEST-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho khách vãng lai (không có JWT; nộp bài/bình chọn qua trường định danh Guest): Đóng ContestSubmitModal và ContestVotingModal bằng phím Escape trả focus về nút kích hoạt. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản 'Đóng ContestSubmitModal và ContestVotingModal bằng phím Escape trả focus về nút kích hoạt' dưới vai trò Guest.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Guest'; isAuthenticated=False; Mở modal -> nhấn Escape |
| 8 | **Kết quả mong đợi** | useDialogAccessibility đóng modal và trả document.activeElement về đúng nút trên thẻ cuộc thi. Phiên Guest thao tác công khai không cần token (điền guestName/guestEmail khi nộp bài). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 82. UI-CONTEST-0082 — /contests [Member active] — Đóng ContestSubmitModal và ContestVotingModal bằng phím Escape trả focus về nút kích hoạt [UI-CONTEST-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0082 |
| 3 | **Tên kiểm thử** | /contests [Member active] — Đóng ContestSubmitModal và ContestVotingModal bằng phím Escape trả focus về nút kích hoạt [UI-CONTEST-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho hội viên còn hạn (JWT MEMBER active; định danh tự động từ AuthContext): Đóng ContestSubmitModal và ContestVotingModal bằng phím Escape trả focus về nút kích hoạt. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Đóng ContestSubmitModal và ContestVotingModal bằng phím Escape trả focus về nút kích hoạt' dưới vai trò Member active.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Member active'; isAuthenticated=True; Mở modal -> nhấn Escape |
| 8 | **Kết quả mong đợi** | useDialogAccessibility đóng modal và trả document.activeElement về đúng nút trên thẻ cuộc thi. Phiên Member active giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Member active, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 83. UI-CONTEST-0083 — /contests [Member expired] — Đóng ContestSubmitModal và ContestVotingModal bằng phím Escape trả focus về nút kích hoạt [UI-CONTEST-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0083 |
| 3 | **Tên kiểm thử** | /contests [Member expired] — Đóng ContestSubmitModal và ContestVotingModal bằng phím Escape trả focus về nút kích hoạt [UI-CONTEST-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho hội viên hết hạn gói (JWT MEMBER expired; vẫn được thi và vote miễn phí theo SRS): Đóng ContestSubmitModal và ContestVotingModal bằng phím Escape trả focus về nút kích hoạt. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Đóng ContestSubmitModal và ContestVotingModal bằng phím Escape trả focus về nút kích hoạt' dưới vai trò Member expired.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Member expired'; isAuthenticated=True; Mở modal -> nhấn Escape |
| 8 | **Kết quả mong đợi** | useDialogAccessibility đóng modal và trả document.activeElement về đúng nút trên thẻ cuộc thi. Phiên Member expired giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Member expired, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 84. UI-CONTEST-0084 — /contests [Chef] — Đóng ContestSubmitModal và ContestVotingModal bằng phím Escape trả focus về nút kích hoạt [UI-CONTEST-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0084 |
| 3 | **Tên kiểm thử** | /contests [Chef] — Đóng ContestSubmitModal và ContestVotingModal bằng phím Escape trả focus về nút kích hoạt [UI-CONTEST-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho đầu bếp Resident Chef (JWT CHEF; định danh tự động từ AuthContext): Đóng ContestSubmitModal và ContestVotingModal bằng phím Escape trả focus về nút kích hoạt. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Đóng ContestSubmitModal và ContestVotingModal bằng phím Escape trả focus về nút kích hoạt' dưới vai trò Chef.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Chef'; isAuthenticated=True; Mở modal -> nhấn Escape |
| 8 | **Kết quả mong đợi** | useDialogAccessibility đóng modal và trả document.activeElement về đúng nút trên thẻ cuộc thi. Phiên Chef giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Chef, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 85. UI-CONTEST-0085 — /contests [Admin] — Đóng ContestSubmitModal và ContestVotingModal bằng phím Escape trả focus về nút kích hoạt [UI-CONTEST-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0085 |
| 3 | **Tên kiểm thử** | /contests [Admin] — Đóng ContestSubmitModal và ContestVotingModal bằng phím Escape trả focus về nút kích hoạt [UI-CONTEST-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho quản trị viên (JWT ADMIN; định danh tự động từ AuthContext, có quyền đối chiếu /admin?tab=contests): Đóng ContestSubmitModal và ContestVotingModal bằng phím Escape trả focus về nút kích hoạt. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Đóng ContestSubmitModal và ContestVotingModal bằng phím Escape trả focus về nút kích hoạt' dưới vai trò Admin.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Admin'; isAuthenticated=True; Mở modal -> nhấn Escape |
| 8 | **Kết quả mong đợi** | useDialogAccessibility đóng modal và trả document.activeElement về đúng nút trên thẻ cuộc thi. Phiên Admin giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Admin, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 86. UI-CONTEST-0086 — /contests [Guest] — Chống bấm đúp nút Submit Entry khi submitting=true [UI-CONTEST-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0086 |
| 3 | **Tên kiểm thử** | /contests [Guest] — Chống bấm đúp nút Submit Entry khi submitting=true [UI-CONTEST-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho khách vãng lai (không có JWT; nộp bài/bình chọn qua trường định danh Guest): Chống bấm đúp nút Submit Entry khi submitting=true. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản 'Chống bấm đúp nút Submit Entry khi submitting=true' dưới vai trò Guest.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Guest'; isAuthenticated=False; POST /entries trễ 1500ms -> double click |
| 8 | **Kết quả mong đợi** | Nút Submit bị disable ngay lần click đầu; chỉ phát sinh duy nhất 1 request POST /entries. Phiên Guest thao tác công khai không cần token (điền guestName/guestEmail khi nộp bài). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 87. UI-CONTEST-0087 — /contests [Member active] — Chống bấm đúp nút Submit Entry khi submitting=true [UI-CONTEST-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0087 |
| 3 | **Tên kiểm thử** | /contests [Member active] — Chống bấm đúp nút Submit Entry khi submitting=true [UI-CONTEST-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho hội viên còn hạn (JWT MEMBER active; định danh tự động từ AuthContext): Chống bấm đúp nút Submit Entry khi submitting=true. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Chống bấm đúp nút Submit Entry khi submitting=true' dưới vai trò Member active.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Member active'; isAuthenticated=True; POST /entries trễ 1500ms -> double click |
| 8 | **Kết quả mong đợi** | Nút Submit bị disable ngay lần click đầu; chỉ phát sinh duy nhất 1 request POST /entries. Phiên Member active giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Member active, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 88. UI-CONTEST-0088 — /contests [Member expired] — Chống bấm đúp nút Submit Entry khi submitting=true [UI-CONTEST-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0088 |
| 3 | **Tên kiểm thử** | /contests [Member expired] — Chống bấm đúp nút Submit Entry khi submitting=true [UI-CONTEST-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho hội viên hết hạn gói (JWT MEMBER expired; vẫn được thi và vote miễn phí theo SRS): Chống bấm đúp nút Submit Entry khi submitting=true. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Chống bấm đúp nút Submit Entry khi submitting=true' dưới vai trò Member expired.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Member expired'; isAuthenticated=True; POST /entries trễ 1500ms -> double click |
| 8 | **Kết quả mong đợi** | Nút Submit bị disable ngay lần click đầu; chỉ phát sinh duy nhất 1 request POST /entries. Phiên Member expired giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Member expired, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 89. UI-CONTEST-0089 — /contests [Chef] — Chống bấm đúp nút Submit Entry khi submitting=true [UI-CONTEST-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0089 |
| 3 | **Tên kiểm thử** | /contests [Chef] — Chống bấm đúp nút Submit Entry khi submitting=true [UI-CONTEST-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho đầu bếp Resident Chef (JWT CHEF; định danh tự động từ AuthContext): Chống bấm đúp nút Submit Entry khi submitting=true. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Chống bấm đúp nút Submit Entry khi submitting=true' dưới vai trò Chef.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Chef'; isAuthenticated=True; POST /entries trễ 1500ms -> double click |
| 8 | **Kết quả mong đợi** | Nút Submit bị disable ngay lần click đầu; chỉ phát sinh duy nhất 1 request POST /entries. Phiên Chef giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Chef, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 90. UI-CONTEST-0090 — /contests [Admin] — Chống bấm đúp nút Submit Entry khi submitting=true [UI-CONTEST-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0090 |
| 3 | **Tên kiểm thử** | /contests [Admin] — Chống bấm đúp nút Submit Entry khi submitting=true [UI-CONTEST-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho quản trị viên (JWT ADMIN; định danh tự động từ AuthContext, có quyền đối chiếu /admin?tab=contests): Chống bấm đúp nút Submit Entry khi submitting=true. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Chống bấm đúp nút Submit Entry khi submitting=true' dưới vai trò Admin.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Admin'; isAuthenticated=True; POST /entries trễ 1500ms -> double click |
| 8 | **Kết quả mong đợi** | Nút Submit bị disable ngay lần click đầu; chỉ phát sinh duy nhất 1 request POST /entries. Phiên Admin giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Admin, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 91. UI-CONTEST-0091 — /contests [Guest] — Cuộc thi đã hết hạn (isContestEnded=true): khóa nộp bài mới và hiển thị người thắng cuộc (nếu có) [UI-CONTEST-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0091 |
| 3 | **Tên kiểm thử** | /contests [Guest] — Cuộc thi đã hết hạn (isContestEnded=true): khóa nộp bài mới và hiển thị người thắng cuộc (nếu có) [UI-CONTEST-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho khách vãng lai (không có JWT; nộp bài/bình chọn qua trường định danh Guest): Cuộc thi đã hết hạn (isContestEnded=true): khóa nộp bài mới và hiển thị người thắng cuộc (nếu có). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản 'Cuộc thi đã hết hạn (isContestEnded=true): khóa nộp bài mới và hiển thị người thắng cuộc (nếu có)' dưới vai trò Guest.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Guest'; isAuthenticated=False; endDate trong quá khứ; winnerByContestId[3000] có dữ liệu |
| 8 | **Kết quả mong đợi** | Ẩn/khóa nút Submit Entry, hiện nhãn Ended và huy hiệu vinh danh người thắng cuộc. Phiên Guest thao tác công khai không cần token (điền guestName/guestEmail khi nộp bài). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 92. UI-CONTEST-0092 — /contests [Member active] — Cuộc thi đã hết hạn (isContestEnded=true): khóa nộp bài mới và hiển thị người thắng cuộc (nếu có) [UI-CONTEST-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0092 |
| 3 | **Tên kiểm thử** | /contests [Member active] — Cuộc thi đã hết hạn (isContestEnded=true): khóa nộp bài mới và hiển thị người thắng cuộc (nếu có) [UI-CONTEST-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho hội viên còn hạn (JWT MEMBER active; định danh tự động từ AuthContext): Cuộc thi đã hết hạn (isContestEnded=true): khóa nộp bài mới và hiển thị người thắng cuộc (nếu có). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Cuộc thi đã hết hạn (isContestEnded=true): khóa nộp bài mới và hiển thị người thắng cuộc (nếu có)' dưới vai trò Member active.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Member active'; isAuthenticated=True; endDate trong quá khứ; winnerByContestId[3000] có dữ liệu |
| 8 | **Kết quả mong đợi** | Ẩn/khóa nút Submit Entry, hiện nhãn Ended và huy hiệu vinh danh người thắng cuộc. Phiên Member active giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Member active, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 93. UI-CONTEST-0093 — /contests [Member expired] — Cuộc thi đã hết hạn (isContestEnded=true): khóa nộp bài mới và hiển thị người thắng cuộc (nếu có) [UI-CONTEST-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0093 |
| 3 | **Tên kiểm thử** | /contests [Member expired] — Cuộc thi đã hết hạn (isContestEnded=true): khóa nộp bài mới và hiển thị người thắng cuộc (nếu có) [UI-CONTEST-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho hội viên hết hạn gói (JWT MEMBER expired; vẫn được thi và vote miễn phí theo SRS): Cuộc thi đã hết hạn (isContestEnded=true): khóa nộp bài mới và hiển thị người thắng cuộc (nếu có). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Cuộc thi đã hết hạn (isContestEnded=true): khóa nộp bài mới và hiển thị người thắng cuộc (nếu có)' dưới vai trò Member expired.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Member expired'; isAuthenticated=True; endDate trong quá khứ; winnerByContestId[3000] có dữ liệu |
| 8 | **Kết quả mong đợi** | Ẩn/khóa nút Submit Entry, hiện nhãn Ended và huy hiệu vinh danh người thắng cuộc. Phiên Member expired giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Member expired, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 94. UI-CONTEST-0094 — /contests [Chef] — Cuộc thi đã hết hạn (isContestEnded=true): khóa nộp bài mới và hiển thị người thắng cuộc (nếu có) [UI-CONTEST-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0094 |
| 3 | **Tên kiểm thử** | /contests [Chef] — Cuộc thi đã hết hạn (isContestEnded=true): khóa nộp bài mới và hiển thị người thắng cuộc (nếu có) [UI-CONTEST-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho đầu bếp Resident Chef (JWT CHEF; định danh tự động từ AuthContext): Cuộc thi đã hết hạn (isContestEnded=true): khóa nộp bài mới và hiển thị người thắng cuộc (nếu có). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Cuộc thi đã hết hạn (isContestEnded=true): khóa nộp bài mới và hiển thị người thắng cuộc (nếu có)' dưới vai trò Chef.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Chef'; isAuthenticated=True; endDate trong quá khứ; winnerByContestId[3000] có dữ liệu |
| 8 | **Kết quả mong đợi** | Ẩn/khóa nút Submit Entry, hiện nhãn Ended và huy hiệu vinh danh người thắng cuộc. Phiên Chef giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Chef, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 95. UI-CONTEST-0095 — /contests [Admin] — Cuộc thi đã hết hạn (isContestEnded=true): khóa nộp bài mới và hiển thị người thắng cuộc (nếu có) [UI-CONTEST-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0095 |
| 3 | **Tên kiểm thử** | /contests [Admin] — Cuộc thi đã hết hạn (isContestEnded=true): khóa nộp bài mới và hiển thị người thắng cuộc (nếu có) [UI-CONTEST-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho quản trị viên (JWT ADMIN; định danh tự động từ AuthContext, có quyền đối chiếu /admin?tab=contests): Cuộc thi đã hết hạn (isContestEnded=true): khóa nộp bài mới và hiển thị người thắng cuộc (nếu có). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Cuộc thi đã hết hạn (isContestEnded=true): khóa nộp bài mới và hiển thị người thắng cuộc (nếu có)' dưới vai trò Admin.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Admin'; isAuthenticated=True; endDate trong quá khứ; winnerByContestId[3000] có dữ liệu |
| 8 | **Kết quả mong đợi** | Ẩn/khóa nút Submit Entry, hiện nhãn Ended và huy hiệu vinh danh người thắng cuộc. Phiên Admin giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Admin, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 96. UI-CONTEST-0096 — /contests [Guest] — Hiển thị chuỗi XSS sentinel trong tên cuộc thi hoặc tên bài dự thi dưới dạng văn bản thuần [UI-CONTEST-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0096 |
| 3 | **Tên kiểm thử** | /contests [Guest] — Hiển thị chuỗi XSS sentinel trong tên cuộc thi hoặc tên bài dự thi dưới dạng văn bản thuần [UI-CONTEST-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho khách vãng lai (không có JWT; nộp bài/bình chọn qua trường định danh Guest): Hiển thị chuỗi XSS sentinel trong tên cuộc thi hoặc tên bài dự thi dưới dạng văn bản thuần. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản 'Hiển thị chuỗi XSS sentinel trong tên cuộc thi hoặc tên bài dự thi dưới dạng văn bản thuần' dưới vai trò Guest.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Guest'; isAuthenticated=False; title='<script>alert(1)</script>' |
| 8 | **Kết quả mong đợi** | React escape thành text node an toàn; không thực thi script. Phiên Guest thao tác công khai không cần token (điền guestName/guestEmail khi nộp bài). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 97. UI-CONTEST-0097 — /contests [Member active] — Hiển thị chuỗi XSS sentinel trong tên cuộc thi hoặc tên bài dự thi dưới dạng văn bản thuần [UI-CONTEST-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0097 |
| 3 | **Tên kiểm thử** | /contests [Member active] — Hiển thị chuỗi XSS sentinel trong tên cuộc thi hoặc tên bài dự thi dưới dạng văn bản thuần [UI-CONTEST-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho hội viên còn hạn (JWT MEMBER active; định danh tự động từ AuthContext): Hiển thị chuỗi XSS sentinel trong tên cuộc thi hoặc tên bài dự thi dưới dạng văn bản thuần. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Hiển thị chuỗi XSS sentinel trong tên cuộc thi hoặc tên bài dự thi dưới dạng văn bản thuần' dưới vai trò Member active.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Member active'; isAuthenticated=True; title='<script>alert(1)</script>' |
| 8 | **Kết quả mong đợi** | React escape thành text node an toàn; không thực thi script. Phiên Member active giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Member active, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 98. UI-CONTEST-0098 — /contests [Member expired] — Hiển thị chuỗi XSS sentinel trong tên cuộc thi hoặc tên bài dự thi dưới dạng văn bản thuần [UI-CONTEST-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0098 |
| 3 | **Tên kiểm thử** | /contests [Member expired] — Hiển thị chuỗi XSS sentinel trong tên cuộc thi hoặc tên bài dự thi dưới dạng văn bản thuần [UI-CONTEST-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho hội viên hết hạn gói (JWT MEMBER expired; vẫn được thi và vote miễn phí theo SRS): Hiển thị chuỗi XSS sentinel trong tên cuộc thi hoặc tên bài dự thi dưới dạng văn bản thuần. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Hiển thị chuỗi XSS sentinel trong tên cuộc thi hoặc tên bài dự thi dưới dạng văn bản thuần' dưới vai trò Member expired.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Member expired'; isAuthenticated=True; title='<script>alert(1)</script>' |
| 8 | **Kết quả mong đợi** | React escape thành text node an toàn; không thực thi script. Phiên Member expired giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Member expired, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 99. UI-CONTEST-0099 — /contests [Chef] — Hiển thị chuỗi XSS sentinel trong tên cuộc thi hoặc tên bài dự thi dưới dạng văn bản thuần [UI-CONTEST-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0099 |
| 3 | **Tên kiểm thử** | /contests [Chef] — Hiển thị chuỗi XSS sentinel trong tên cuộc thi hoặc tên bài dự thi dưới dạng văn bản thuần [UI-CONTEST-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho đầu bếp Resident Chef (JWT CHEF; định danh tự động từ AuthContext): Hiển thị chuỗi XSS sentinel trong tên cuộc thi hoặc tên bài dự thi dưới dạng văn bản thuần. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Hiển thị chuỗi XSS sentinel trong tên cuộc thi hoặc tên bài dự thi dưới dạng văn bản thuần' dưới vai trò Chef.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Chef'; isAuthenticated=True; title='<script>alert(1)</script>' |
| 8 | **Kết quả mong đợi** | React escape thành text node an toàn; không thực thi script. Phiên Chef giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Chef, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 100. UI-CONTEST-0100 — /contests [Admin] — Hiển thị chuỗi XSS sentinel trong tên cuộc thi hoặc tên bài dự thi dưới dạng văn bản thuần [UI-CONTEST-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0100 |
| 3 | **Tên kiểm thử** | /contests [Admin] — Hiển thị chuỗi XSS sentinel trong tên cuộc thi hoặc tên bài dự thi dưới dạng văn bản thuần [UI-CONTEST-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang danh sách cuộc thi (/contests) cho quản trị viên (JWT ADMIN; định danh tự động từ AuthContext, có quyền đối chiếu /admin?tab=contests): Hiển thị chuỗi XSS sentinel trong tên cuộc thi hoặc tên bài dự thi dưới dạng văn bản thuần. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Hiển thị chuỗi XSS sentinel trong tên cuộc thi hoặc tên bài dự thi dưới dạng văn bản thuần' dưới vai trò Admin.<br>3. Kiểm tra API payload/headers, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; actor='Admin'; isAuthenticated=True; title='<script>alert(1)</script>' |
| 8 | **Kết quả mong đợi** | React escape thành text node an toàn; không thực thi script. Phiên Admin giữ nguyên trạng thái đăng nhập trên Navbar (gắn JWT của Admin, không cần nhập guest fields). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 101. UI-CONTEST-0101 — /contests/:id [Guest] — Tải đồng thời chi tiết cuộc thi và danh sách bài dự thi cộng đồng sắp xếp theo lượt bình chọn [UI-CONTEST-0101]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 101 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0101 |
| 3 | **Tên kiểm thử** | /contests/:id [Guest] — Tải đồng thời chi tiết cuộc thi và danh sách bài dự thi cộng đồng sắp xếp theo lượt bình chọn [UI-CONTEST-0101] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho khách vãng lai (không có JWT; nộp bài/bình chọn qua trường định danh Guest): Tải đồng thời chi tiết cuộc thi và danh sách bài dự thi cộng đồng sắp xếp theo lượt bình chọn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản 'Tải đồng thời chi tiết cuộc thi và danh sách bài dự thi cộng đồng sắp xếp theo lượt bình chọn' trên /contests/3001 với vai trò Guest.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Guest'; isAuthenticated=False; GET /contests/3001 + GET /contests/3001/community-entries?orderByVotes=true |
| 8 | **Kết quả mong đợi** | Hiển thị tiêu đề, thể lệ, giai đoạn cuộc thi và danh sách bài dự thi sắp xếp theo voteCount giảm dần. Trong phiên Guest, các thao tác bình chọn/nộp bài đi qua luồng định danh email khách. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 102. UI-CONTEST-0102 — /contests/:id [Member active] — Tải đồng thời chi tiết cuộc thi và danh sách bài dự thi cộng đồng sắp xếp theo lượt bình chọn [UI-CONTEST-0102]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 102 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0102 |
| 3 | **Tên kiểm thử** | /contests/:id [Member active] — Tải đồng thời chi tiết cuộc thi và danh sách bài dự thi cộng đồng sắp xếp theo lượt bình chọn [UI-CONTEST-0102] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho hội viên còn hạn (JWT MEMBER active; định danh tự động từ AuthContext): Tải đồng thời chi tiết cuộc thi và danh sách bài dự thi cộng đồng sắp xếp theo lượt bình chọn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Tải đồng thời chi tiết cuộc thi và danh sách bài dự thi cộng đồng sắp xếp theo lượt bình chọn' trên /contests/3001 với vai trò Member active.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Member active'; isAuthenticated=True; GET /contests/3001 + GET /contests/3001/community-entries?orderByVotes=true |
| 8 | **Kết quả mong đợi** | Hiển thị tiêu đề, thể lệ, giai đoạn cuộc thi và danh sách bài dự thi sắp xếp theo voteCount giảm dần. Trong phiên Member active, header Authorization gắn JWT của Member active và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 103. UI-CONTEST-0103 — /contests/:id [Member expired] — Tải đồng thời chi tiết cuộc thi và danh sách bài dự thi cộng đồng sắp xếp theo lượt bình chọn [UI-CONTEST-0103]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 103 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0103 |
| 3 | **Tên kiểm thử** | /contests/:id [Member expired] — Tải đồng thời chi tiết cuộc thi và danh sách bài dự thi cộng đồng sắp xếp theo lượt bình chọn [UI-CONTEST-0103] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho hội viên hết hạn gói (JWT MEMBER expired; vẫn được thi và vote miễn phí theo SRS): Tải đồng thời chi tiết cuộc thi và danh sách bài dự thi cộng đồng sắp xếp theo lượt bình chọn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Tải đồng thời chi tiết cuộc thi và danh sách bài dự thi cộng đồng sắp xếp theo lượt bình chọn' trên /contests/3001 với vai trò Member expired.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Member expired'; isAuthenticated=True; GET /contests/3001 + GET /contests/3001/community-entries?orderByVotes=true |
| 8 | **Kết quả mong đợi** | Hiển thị tiêu đề, thể lệ, giai đoạn cuộc thi và danh sách bài dự thi sắp xếp theo voteCount giảm dần. Trong phiên Member expired, header Authorization gắn JWT của Member expired và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 104. UI-CONTEST-0104 — /contests/:id [Chef] — Tải đồng thời chi tiết cuộc thi và danh sách bài dự thi cộng đồng sắp xếp theo lượt bình chọn [UI-CONTEST-0104]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 104 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0104 |
| 3 | **Tên kiểm thử** | /contests/:id [Chef] — Tải đồng thời chi tiết cuộc thi và danh sách bài dự thi cộng đồng sắp xếp theo lượt bình chọn [UI-CONTEST-0104] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho đầu bếp Resident Chef (JWT CHEF; định danh tự động từ AuthContext): Tải đồng thời chi tiết cuộc thi và danh sách bài dự thi cộng đồng sắp xếp theo lượt bình chọn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Tải đồng thời chi tiết cuộc thi và danh sách bài dự thi cộng đồng sắp xếp theo lượt bình chọn' trên /contests/3001 với vai trò Chef.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Chef'; isAuthenticated=True; GET /contests/3001 + GET /contests/3001/community-entries?orderByVotes=true |
| 8 | **Kết quả mong đợi** | Hiển thị tiêu đề, thể lệ, giai đoạn cuộc thi và danh sách bài dự thi sắp xếp theo voteCount giảm dần. Trong phiên Chef, header Authorization gắn JWT của Chef và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 105. UI-CONTEST-0105 — /contests/:id [Admin] — Tải đồng thời chi tiết cuộc thi và danh sách bài dự thi cộng đồng sắp xếp theo lượt bình chọn [UI-CONTEST-0105]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 105 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0105 |
| 3 | **Tên kiểm thử** | /contests/:id [Admin] — Tải đồng thời chi tiết cuộc thi và danh sách bài dự thi cộng đồng sắp xếp theo lượt bình chọn [UI-CONTEST-0105] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho quản trị viên (JWT ADMIN; định danh tự động từ AuthContext, có quyền đối chiếu /admin?tab=contests): Tải đồng thời chi tiết cuộc thi và danh sách bài dự thi cộng đồng sắp xếp theo lượt bình chọn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Tải đồng thời chi tiết cuộc thi và danh sách bài dự thi cộng đồng sắp xếp theo lượt bình chọn' trên /contests/3001 với vai trò Admin.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Admin'; isAuthenticated=True; GET /contests/3001 + GET /contests/3001/community-entries?orderByVotes=true |
| 8 | **Kết quả mong đợi** | Hiển thị tiêu đề, thể lệ, giai đoạn cuộc thi và danh sách bài dự thi sắp xếp theo voteCount giảm dần. Trong phiên Admin, header Authorization gắn JWT của Admin và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 106. UI-CONTEST-0106 — /contests/:id [Guest] — Đảo chiều sắp xếp bài dự thi (Top Votes <-> Newest) qua handleToggleSort [UI-CONTEST-0106]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 106 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0106 |
| 3 | **Tên kiểm thử** | /contests/:id [Guest] — Đảo chiều sắp xếp bài dự thi (Top Votes <-> Newest) qua handleToggleSort [UI-CONTEST-0106] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho khách vãng lai (không có JWT; nộp bài/bình chọn qua trường định danh Guest): Đảo chiều sắp xếp bài dự thi (Top Votes <-> Newest) qua handleToggleSort. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản 'Đảo chiều sắp xếp bài dự thi (Top Votes <-> Newest) qua handleToggleSort' trên /contests/3001 với vai trò Guest.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Guest'; isAuthenticated=False; Click nút sort -> orderByVotes=false |
| 8 | **Kết quả mong đợi** | Gọi GET /contests/3001/community-entries?orderByVotes=false; hiển thị loadingEntries ngắn rồi cập nhật thứ tự mới nhất. Trong phiên Guest, các thao tác bình chọn/nộp bài đi qua luồng định danh email khách. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 107. UI-CONTEST-0107 — /contests/:id [Member active] — Đảo chiều sắp xếp bài dự thi (Top Votes <-> Newest) qua handleToggleSort [UI-CONTEST-0107]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 107 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0107 |
| 3 | **Tên kiểm thử** | /contests/:id [Member active] — Đảo chiều sắp xếp bài dự thi (Top Votes <-> Newest) qua handleToggleSort [UI-CONTEST-0107] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho hội viên còn hạn (JWT MEMBER active; định danh tự động từ AuthContext): Đảo chiều sắp xếp bài dự thi (Top Votes <-> Newest) qua handleToggleSort. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Đảo chiều sắp xếp bài dự thi (Top Votes <-> Newest) qua handleToggleSort' trên /contests/3001 với vai trò Member active.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Member active'; isAuthenticated=True; Click nút sort -> orderByVotes=false |
| 8 | **Kết quả mong đợi** | Gọi GET /contests/3001/community-entries?orderByVotes=false; hiển thị loadingEntries ngắn rồi cập nhật thứ tự mới nhất. Trong phiên Member active, header Authorization gắn JWT của Member active và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 108. UI-CONTEST-0108 — /contests/:id [Member expired] — Đảo chiều sắp xếp bài dự thi (Top Votes <-> Newest) qua handleToggleSort [UI-CONTEST-0108]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 108 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0108 |
| 3 | **Tên kiểm thử** | /contests/:id [Member expired] — Đảo chiều sắp xếp bài dự thi (Top Votes <-> Newest) qua handleToggleSort [UI-CONTEST-0108] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho hội viên hết hạn gói (JWT MEMBER expired; vẫn được thi và vote miễn phí theo SRS): Đảo chiều sắp xếp bài dự thi (Top Votes <-> Newest) qua handleToggleSort. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Đảo chiều sắp xếp bài dự thi (Top Votes <-> Newest) qua handleToggleSort' trên /contests/3001 với vai trò Member expired.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Member expired'; isAuthenticated=True; Click nút sort -> orderByVotes=false |
| 8 | **Kết quả mong đợi** | Gọi GET /contests/3001/community-entries?orderByVotes=false; hiển thị loadingEntries ngắn rồi cập nhật thứ tự mới nhất. Trong phiên Member expired, header Authorization gắn JWT của Member expired và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 109. UI-CONTEST-0109 — /contests/:id [Chef] — Đảo chiều sắp xếp bài dự thi (Top Votes <-> Newest) qua handleToggleSort [UI-CONTEST-0109]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 109 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0109 |
| 3 | **Tên kiểm thử** | /contests/:id [Chef] — Đảo chiều sắp xếp bài dự thi (Top Votes <-> Newest) qua handleToggleSort [UI-CONTEST-0109] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho đầu bếp Resident Chef (JWT CHEF; định danh tự động từ AuthContext): Đảo chiều sắp xếp bài dự thi (Top Votes <-> Newest) qua handleToggleSort. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Đảo chiều sắp xếp bài dự thi (Top Votes <-> Newest) qua handleToggleSort' trên /contests/3001 với vai trò Chef.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Chef'; isAuthenticated=True; Click nút sort -> orderByVotes=false |
| 8 | **Kết quả mong đợi** | Gọi GET /contests/3001/community-entries?orderByVotes=false; hiển thị loadingEntries ngắn rồi cập nhật thứ tự mới nhất. Trong phiên Chef, header Authorization gắn JWT của Chef và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 110. UI-CONTEST-0110 — /contests/:id [Admin] — Đảo chiều sắp xếp bài dự thi (Top Votes <-> Newest) qua handleToggleSort [UI-CONTEST-0110]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 110 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0110 |
| 3 | **Tên kiểm thử** | /contests/:id [Admin] — Đảo chiều sắp xếp bài dự thi (Top Votes <-> Newest) qua handleToggleSort [UI-CONTEST-0110] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho quản trị viên (JWT ADMIN; định danh tự động từ AuthContext, có quyền đối chiếu /admin?tab=contests): Đảo chiều sắp xếp bài dự thi (Top Votes <-> Newest) qua handleToggleSort. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Đảo chiều sắp xếp bài dự thi (Top Votes <-> Newest) qua handleToggleSort' trên /contests/3001 với vai trò Admin.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Admin'; isAuthenticated=True; Click nút sort -> orderByVotes=false |
| 8 | **Kết quả mong đợi** | Gọi GET /contests/3001/community-entries?orderByVotes=false; hiển thị loadingEntries ngắn rồi cập nhật thứ tự mới nhất. Trong phiên Admin, header Authorization gắn JWT của Admin và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 111. UI-CONTEST-0111 — /contests/:id [Guest] — Lỗi mạng khi đảo chiều sắp xếp hiển thị voteMessage type='danger' mà không xóa danh sách cũ [UI-CONTEST-0111]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 111 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0111 |
| 3 | **Tên kiểm thử** | /contests/:id [Guest] — Lỗi mạng khi đảo chiều sắp xếp hiển thị voteMessage type='danger' mà không xóa danh sách cũ [UI-CONTEST-0111] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho khách vãng lai (không có JWT; nộp bài/bình chọn qua trường định danh Guest): Lỗi mạng khi đảo chiều sắp xếp hiển thị voteMessage type='danger' mà không xóa danh sách cũ. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản 'Lỗi mạng khi đảo chiều sắp xếp hiển thị voteMessage type='danger' mà không xóa danh sách cũ' trên /contests/3001 với vai trò Guest.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Guest'; isAuthenticated=False; GET /community-entries?orderByVotes=false -> 500 |
| 8 | **Kết quả mong đợi** | Hiện 'Failed to reorder submissions.'; giữ nguyên danh sách bài dự thi đang hiển thị. Trong phiên Guest, các thao tác bình chọn/nộp bài đi qua luồng định danh email khách. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 112. UI-CONTEST-0112 — /contests/:id [Member active] — Lỗi mạng khi đảo chiều sắp xếp hiển thị voteMessage type='danger' mà không xóa danh sách cũ [UI-CONTEST-0112]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 112 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0112 |
| 3 | **Tên kiểm thử** | /contests/:id [Member active] — Lỗi mạng khi đảo chiều sắp xếp hiển thị voteMessage type='danger' mà không xóa danh sách cũ [UI-CONTEST-0112] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho hội viên còn hạn (JWT MEMBER active; định danh tự động từ AuthContext): Lỗi mạng khi đảo chiều sắp xếp hiển thị voteMessage type='danger' mà không xóa danh sách cũ. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Lỗi mạng khi đảo chiều sắp xếp hiển thị voteMessage type='danger' mà không xóa danh sách cũ' trên /contests/3001 với vai trò Member active.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Member active'; isAuthenticated=True; GET /community-entries?orderByVotes=false -> 500 |
| 8 | **Kết quả mong đợi** | Hiện 'Failed to reorder submissions.'; giữ nguyên danh sách bài dự thi đang hiển thị. Trong phiên Member active, header Authorization gắn JWT của Member active và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 113. UI-CONTEST-0113 — /contests/:id [Member expired] — Lỗi mạng khi đảo chiều sắp xếp hiển thị voteMessage type='danger' mà không xóa danh sách cũ [UI-CONTEST-0113]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 113 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0113 |
| 3 | **Tên kiểm thử** | /contests/:id [Member expired] — Lỗi mạng khi đảo chiều sắp xếp hiển thị voteMessage type='danger' mà không xóa danh sách cũ [UI-CONTEST-0113] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho hội viên hết hạn gói (JWT MEMBER expired; vẫn được thi và vote miễn phí theo SRS): Lỗi mạng khi đảo chiều sắp xếp hiển thị voteMessage type='danger' mà không xóa danh sách cũ. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Lỗi mạng khi đảo chiều sắp xếp hiển thị voteMessage type='danger' mà không xóa danh sách cũ' trên /contests/3001 với vai trò Member expired.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Member expired'; isAuthenticated=True; GET /community-entries?orderByVotes=false -> 500 |
| 8 | **Kết quả mong đợi** | Hiện 'Failed to reorder submissions.'; giữ nguyên danh sách bài dự thi đang hiển thị. Trong phiên Member expired, header Authorization gắn JWT của Member expired và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 114. UI-CONTEST-0114 — /contests/:id [Chef] — Lỗi mạng khi đảo chiều sắp xếp hiển thị voteMessage type='danger' mà không xóa danh sách cũ [UI-CONTEST-0114]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 114 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0114 |
| 3 | **Tên kiểm thử** | /contests/:id [Chef] — Lỗi mạng khi đảo chiều sắp xếp hiển thị voteMessage type='danger' mà không xóa danh sách cũ [UI-CONTEST-0114] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho đầu bếp Resident Chef (JWT CHEF; định danh tự động từ AuthContext): Lỗi mạng khi đảo chiều sắp xếp hiển thị voteMessage type='danger' mà không xóa danh sách cũ. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Lỗi mạng khi đảo chiều sắp xếp hiển thị voteMessage type='danger' mà không xóa danh sách cũ' trên /contests/3001 với vai trò Chef.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Chef'; isAuthenticated=True; GET /community-entries?orderByVotes=false -> 500 |
| 8 | **Kết quả mong đợi** | Hiện 'Failed to reorder submissions.'; giữ nguyên danh sách bài dự thi đang hiển thị. Trong phiên Chef, header Authorization gắn JWT của Chef và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 115. UI-CONTEST-0115 — /contests/:id [Admin] — Lỗi mạng khi đảo chiều sắp xếp hiển thị voteMessage type='danger' mà không xóa danh sách cũ [UI-CONTEST-0115]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 115 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0115 |
| 3 | **Tên kiểm thử** | /contests/:id [Admin] — Lỗi mạng khi đảo chiều sắp xếp hiển thị voteMessage type='danger' mà không xóa danh sách cũ [UI-CONTEST-0115] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho quản trị viên (JWT ADMIN; định danh tự động từ AuthContext, có quyền đối chiếu /admin?tab=contests): Lỗi mạng khi đảo chiều sắp xếp hiển thị voteMessage type='danger' mà không xóa danh sách cũ. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Lỗi mạng khi đảo chiều sắp xếp hiển thị voteMessage type='danger' mà không xóa danh sách cũ' trên /contests/3001 với vai trò Admin.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Admin'; isAuthenticated=True; GET /community-entries?orderByVotes=false -> 500 |
| 8 | **Kết quả mong đợi** | Hiện 'Failed to reorder submissions.'; giữ nguyên danh sách bài dự thi đang hiển thị. Trong phiên Admin, header Authorization gắn JWT của Admin và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 116. UI-CONTEST-0116 — /contests/:id [Guest] — Luồng bình chọn bài dự thi hợp lệ (POST /api/contests/entries/:entryId/vote) [UI-CONTEST-0116]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 116 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0116 |
| 3 | **Tên kiểm thử** | /contests/:id [Guest] — Luồng bình chọn bài dự thi hợp lệ (POST /api/contests/entries/:entryId/vote) [UI-CONTEST-0116] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho khách vãng lai (không có JWT; nộp bài/bình chọn qua trường định danh Guest): Luồng bình chọn bài dự thi hợp lệ (POST /api/contests/entries/:entryId/vote). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Guest (isAuthenticated=False).<br>2. Click nút Vote trên entry 4001, nhập email hợp lệ vào ContestGuestVoteModal và xác nhận.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Guest'; isAuthenticated=False; entryId=4001 -> POST /vote -> 200 |
| 8 | **Kết quả mong đợi** | Guest bấm Vote mở ContestGuestVoteModal -> nhập voterEmail='guest.voter@qa.local' -> gọi POST /api/contests/entries/4001/vote kèm voterEmail -> đóng modal và tăng voteCount của entry 4001 thêm +1. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 117. UI-CONTEST-0117 — /contests/:id [Member active] — Luồng bình chọn bài dự thi hợp lệ (POST /api/contests/entries/:entryId/vote) [UI-CONTEST-0117]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 117 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0117 |
| 3 | **Tên kiểm thử** | /contests/:id [Member active] — Luồng bình chọn bài dự thi hợp lệ (POST /api/contests/entries/:entryId/vote) [UI-CONTEST-0117] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho hội viên còn hạn (JWT MEMBER active; định danh tự động từ AuthContext): Luồng bình chọn bài dự thi hợp lệ (POST /api/contests/entries/:entryId/vote). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Member active (isAuthenticated=True).<br>2. Click nút Vote trên entry 4001 dưới phiên Member active và quan sát network + số vote.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Member active'; isAuthenticated=True; entryId=4001 -> POST /vote -> 200 |
| 8 | **Kết quả mong đợi** | Member active đã đăng nhập bấm Vote gọi trực tiếp POST /api/contests/entries/4001/vote kèm Bearer JWT (KHÔNG mở ContestGuestVoteModal) -> tăng voteCount của entry 4001 thêm +1 và hiện thông báo thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 118. UI-CONTEST-0118 — /contests/:id [Member expired] — Luồng bình chọn bài dự thi hợp lệ (POST /api/contests/entries/:entryId/vote) [UI-CONTEST-0118]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 118 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0118 |
| 3 | **Tên kiểm thử** | /contests/:id [Member expired] — Luồng bình chọn bài dự thi hợp lệ (POST /api/contests/entries/:entryId/vote) [UI-CONTEST-0118] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho hội viên hết hạn gói (JWT MEMBER expired; vẫn được thi và vote miễn phí theo SRS): Luồng bình chọn bài dự thi hợp lệ (POST /api/contests/entries/:entryId/vote). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Member expired (isAuthenticated=True).<br>2. Click nút Vote trên entry 4001 dưới phiên Member expired và quan sát network + số vote.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Member expired'; isAuthenticated=True; entryId=4001 -> POST /vote -> 200 |
| 8 | **Kết quả mong đợi** | Member expired đã đăng nhập bấm Vote gọi trực tiếp POST /api/contests/entries/4001/vote kèm Bearer JWT (KHÔNG mở ContestGuestVoteModal) -> tăng voteCount của entry 4001 thêm +1 và hiện thông báo thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 119. UI-CONTEST-0119 — /contests/:id [Chef] — Luồng bình chọn bài dự thi hợp lệ (POST /api/contests/entries/:entryId/vote) [UI-CONTEST-0119]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 119 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0119 |
| 3 | **Tên kiểm thử** | /contests/:id [Chef] — Luồng bình chọn bài dự thi hợp lệ (POST /api/contests/entries/:entryId/vote) [UI-CONTEST-0119] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho đầu bếp Resident Chef (JWT CHEF; định danh tự động từ AuthContext): Luồng bình chọn bài dự thi hợp lệ (POST /api/contests/entries/:entryId/vote). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Chef (isAuthenticated=True).<br>2. Click nút Vote trên entry 4001 dưới phiên Chef và quan sát network + số vote.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Chef'; isAuthenticated=True; entryId=4001 -> POST /vote -> 200 |
| 8 | **Kết quả mong đợi** | Chef đã đăng nhập bấm Vote gọi trực tiếp POST /api/contests/entries/4001/vote kèm Bearer JWT (KHÔNG mở ContestGuestVoteModal) -> tăng voteCount của entry 4001 thêm +1 và hiện thông báo thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 120. UI-CONTEST-0120 — /contests/:id [Admin] — Luồng bình chọn bài dự thi hợp lệ (POST /api/contests/entries/:entryId/vote) [UI-CONTEST-0120]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 120 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0120 |
| 3 | **Tên kiểm thử** | /contests/:id [Admin] — Luồng bình chọn bài dự thi hợp lệ (POST /api/contests/entries/:entryId/vote) [UI-CONTEST-0120] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho quản trị viên (JWT ADMIN; định danh tự động từ AuthContext, có quyền đối chiếu /admin?tab=contests): Luồng bình chọn bài dự thi hợp lệ (POST /api/contests/entries/:entryId/vote). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Admin (isAuthenticated=True).<br>2. Click nút Vote trên entry 4001 dưới phiên Admin và quan sát network + số vote.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Admin'; isAuthenticated=True; entryId=4001 -> POST /vote -> 200 |
| 8 | **Kết quả mong đợi** | Admin đã đăng nhập bấm Vote gọi trực tiếp POST /api/contests/entries/4001/vote kèm Bearer JWT (KHÔNG mở ContestGuestVoteModal) -> tăng voteCount của entry 4001 thêm +1 và hiện thông báo thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 121. UI-CONTEST-0121 — /contests/:id [Guest] — Kiểm tra cơ chế xác thực người bình chọn khi bấm nút Vote trên bài dự thi [UI-CONTEST-0121]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 121 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0121 |
| 3 | **Tên kiểm thử** | /contests/:id [Guest] — Kiểm tra cơ chế xác thực người bình chọn khi bấm nút Vote trên bài dự thi [UI-CONTEST-0121] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho khách vãng lai (không có JWT; nộp bài/bình chọn qua trường định danh Guest): Kiểm tra cơ chế xác thực người bình chọn khi bấm nút Vote trên bài dự thi. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Guest (isAuthenticated=False).<br>2. Click Vote với vai trò Guest, nhập email sai định dạng vào ContestGuestVoteModal và bấm xác nhận.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Guest'; isAuthenticated=False; Click Vote trên entryId=4001 |
| 8 | **Kết quả mong đợi** | Với Guest, ContestGuestVoteModal bắt buộc kiểm tra định dạng email; nhập email rỗng hoặc sai định dạng ('abc@') bị chặn ngay tại modal và không gọi POST /vote. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 122. UI-CONTEST-0122 — /contests/:id [Member active] — Kiểm tra cơ chế xác thực người bình chọn khi bấm nút Vote trên bài dự thi [UI-CONTEST-0122]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 122 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0122 |
| 3 | **Tên kiểm thử** | /contests/:id [Member active] — Kiểm tra cơ chế xác thực người bình chọn khi bấm nút Vote trên bài dự thi [UI-CONTEST-0122] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho hội viên còn hạn (JWT MEMBER active; định danh tự động từ AuthContext): Kiểm tra cơ chế xác thực người bình chọn khi bấm nút Vote trên bài dự thi. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Member active (isAuthenticated=True).<br>2. Click Vote dưới phiên Member active và xác nhận không bật modal xin email khách.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Member active'; isAuthenticated=True; Click Vote trên entryId=4001 |
| 8 | **Kết quả mong đợi** | Với Member active (isAuthenticated=true), hệ thống bỏ qua hoàn toàn ContestGuestVoteModal và định danh lượt vote bằng userId trong JWT của Member active (kể cả khi gói thành viên hết hạn vẫn được bình chọn công khai). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 123. UI-CONTEST-0123 — /contests/:id [Member expired] — Kiểm tra cơ chế xác thực người bình chọn khi bấm nút Vote trên bài dự thi [UI-CONTEST-0123]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 123 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0123 |
| 3 | **Tên kiểm thử** | /contests/:id [Member expired] — Kiểm tra cơ chế xác thực người bình chọn khi bấm nút Vote trên bài dự thi [UI-CONTEST-0123] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho hội viên hết hạn gói (JWT MEMBER expired; vẫn được thi và vote miễn phí theo SRS): Kiểm tra cơ chế xác thực người bình chọn khi bấm nút Vote trên bài dự thi. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Member expired (isAuthenticated=True).<br>2. Click Vote dưới phiên Member expired và xác nhận không bật modal xin email khách.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Member expired'; isAuthenticated=True; Click Vote trên entryId=4001 |
| 8 | **Kết quả mong đợi** | Với Member expired (isAuthenticated=true), hệ thống bỏ qua hoàn toàn ContestGuestVoteModal và định danh lượt vote bằng userId trong JWT của Member expired (kể cả khi gói thành viên hết hạn vẫn được bình chọn công khai). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 124. UI-CONTEST-0124 — /contests/:id [Chef] — Kiểm tra cơ chế xác thực người bình chọn khi bấm nút Vote trên bài dự thi [UI-CONTEST-0124]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 124 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0124 |
| 3 | **Tên kiểm thử** | /contests/:id [Chef] — Kiểm tra cơ chế xác thực người bình chọn khi bấm nút Vote trên bài dự thi [UI-CONTEST-0124] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho đầu bếp Resident Chef (JWT CHEF; định danh tự động từ AuthContext): Kiểm tra cơ chế xác thực người bình chọn khi bấm nút Vote trên bài dự thi. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Chef (isAuthenticated=True).<br>2. Click Vote dưới phiên Chef và xác nhận không bật modal xin email khách.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Chef'; isAuthenticated=True; Click Vote trên entryId=4001 |
| 8 | **Kết quả mong đợi** | Với Chef (isAuthenticated=true), hệ thống bỏ qua hoàn toàn ContestGuestVoteModal và định danh lượt vote bằng userId trong JWT của Chef (kể cả khi gói thành viên hết hạn vẫn được bình chọn công khai). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 125. UI-CONTEST-0125 — /contests/:id [Admin] — Kiểm tra cơ chế xác thực người bình chọn khi bấm nút Vote trên bài dự thi [UI-CONTEST-0125]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 125 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0125 |
| 3 | **Tên kiểm thử** | /contests/:id [Admin] — Kiểm tra cơ chế xác thực người bình chọn khi bấm nút Vote trên bài dự thi [UI-CONTEST-0125] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho quản trị viên (JWT ADMIN; định danh tự động từ AuthContext, có quyền đối chiếu /admin?tab=contests): Kiểm tra cơ chế xác thực người bình chọn khi bấm nút Vote trên bài dự thi. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Admin (isAuthenticated=True).<br>2. Click Vote dưới phiên Admin và xác nhận không bật modal xin email khách.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Admin'; isAuthenticated=True; Click Vote trên entryId=4001 |
| 8 | **Kết quả mong đợi** | Với Admin (isAuthenticated=true), hệ thống bỏ qua hoàn toàn ContestGuestVoteModal và định danh lượt vote bằng userId trong JWT của Admin (kể cả khi gói thành viên hết hạn vẫn được bình chọn công khai). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 126. UI-CONTEST-0126 — /contests/:id [Guest] — Chống bình chọn trùng (API trả 409 Already Voted): giữ nguyên voteCount và báo cảnh báo [UI-CONTEST-0126]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 126 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0126 |
| 3 | **Tên kiểm thử** | /contests/:id [Guest] — Chống bình chọn trùng (API trả 409 Already Voted): giữ nguyên voteCount và báo cảnh báo [UI-CONTEST-0126] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho khách vãng lai (không có JWT; nộp bài/bình chọn qua trường định danh Guest): Chống bình chọn trùng (API trả 409 Already Voted): giữ nguyên voteCount và báo cảnh báo. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản 'Chống bình chọn trùng (API trả 409 Already Voted): giữ nguyên voteCount và báo cảnh báo' trên /contests/3001 với vai trò Guest.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Guest'; isAuthenticated=False; POST /contests/entries/4001/vote -> 409 {message:'You have already voted'} |
| 8 | **Kết quả mong đợi** | UI tuyệt đối KHÔNG cộng giả voteCount; hiển thị thông báo đã bình chọn cho cuộc thi này. Trong phiên Guest, các thao tác bình chọn/nộp bài đi qua luồng định danh email khách. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 127. UI-CONTEST-0127 — /contests/:id [Member active] — Chống bình chọn trùng (API trả 409 Already Voted): giữ nguyên voteCount và báo cảnh báo [UI-CONTEST-0127]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 127 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0127 |
| 3 | **Tên kiểm thử** | /contests/:id [Member active] — Chống bình chọn trùng (API trả 409 Already Voted): giữ nguyên voteCount và báo cảnh báo [UI-CONTEST-0127] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho hội viên còn hạn (JWT MEMBER active; định danh tự động từ AuthContext): Chống bình chọn trùng (API trả 409 Already Voted): giữ nguyên voteCount và báo cảnh báo. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Chống bình chọn trùng (API trả 409 Already Voted): giữ nguyên voteCount và báo cảnh báo' trên /contests/3001 với vai trò Member active.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Member active'; isAuthenticated=True; POST /contests/entries/4001/vote -> 409 {message:'You have already voted'} |
| 8 | **Kết quả mong đợi** | UI tuyệt đối KHÔNG cộng giả voteCount; hiển thị thông báo đã bình chọn cho cuộc thi này. Trong phiên Member active, header Authorization gắn JWT của Member active và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 128. UI-CONTEST-0128 — /contests/:id [Member expired] — Chống bình chọn trùng (API trả 409 Already Voted): giữ nguyên voteCount và báo cảnh báo [UI-CONTEST-0128]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 128 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0128 |
| 3 | **Tên kiểm thử** | /contests/:id [Member expired] — Chống bình chọn trùng (API trả 409 Already Voted): giữ nguyên voteCount và báo cảnh báo [UI-CONTEST-0128] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho hội viên hết hạn gói (JWT MEMBER expired; vẫn được thi và vote miễn phí theo SRS): Chống bình chọn trùng (API trả 409 Already Voted): giữ nguyên voteCount và báo cảnh báo. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Chống bình chọn trùng (API trả 409 Already Voted): giữ nguyên voteCount và báo cảnh báo' trên /contests/3001 với vai trò Member expired.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Member expired'; isAuthenticated=True; POST /contests/entries/4001/vote -> 409 {message:'You have already voted'} |
| 8 | **Kết quả mong đợi** | UI tuyệt đối KHÔNG cộng giả voteCount; hiển thị thông báo đã bình chọn cho cuộc thi này. Trong phiên Member expired, header Authorization gắn JWT của Member expired và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 129. UI-CONTEST-0129 — /contests/:id [Chef] — Chống bình chọn trùng (API trả 409 Already Voted): giữ nguyên voteCount và báo cảnh báo [UI-CONTEST-0129]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 129 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0129 |
| 3 | **Tên kiểm thử** | /contests/:id [Chef] — Chống bình chọn trùng (API trả 409 Already Voted): giữ nguyên voteCount và báo cảnh báo [UI-CONTEST-0129] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho đầu bếp Resident Chef (JWT CHEF; định danh tự động từ AuthContext): Chống bình chọn trùng (API trả 409 Already Voted): giữ nguyên voteCount và báo cảnh báo. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Chống bình chọn trùng (API trả 409 Already Voted): giữ nguyên voteCount và báo cảnh báo' trên /contests/3001 với vai trò Chef.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Chef'; isAuthenticated=True; POST /contests/entries/4001/vote -> 409 {message:'You have already voted'} |
| 8 | **Kết quả mong đợi** | UI tuyệt đối KHÔNG cộng giả voteCount; hiển thị thông báo đã bình chọn cho cuộc thi này. Trong phiên Chef, header Authorization gắn JWT của Chef và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 130. UI-CONTEST-0130 — /contests/:id [Admin] — Chống bình chọn trùng (API trả 409 Already Voted): giữ nguyên voteCount và báo cảnh báo [UI-CONTEST-0130]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 130 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0130 |
| 3 | **Tên kiểm thử** | /contests/:id [Admin] — Chống bình chọn trùng (API trả 409 Already Voted): giữ nguyên voteCount và báo cảnh báo [UI-CONTEST-0130] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho quản trị viên (JWT ADMIN; định danh tự động từ AuthContext, có quyền đối chiếu /admin?tab=contests): Chống bình chọn trùng (API trả 409 Already Voted): giữ nguyên voteCount và báo cảnh báo. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Chống bình chọn trùng (API trả 409 Already Voted): giữ nguyên voteCount và báo cảnh báo' trên /contests/3001 với vai trò Admin.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Admin'; isAuthenticated=True; POST /contests/entries/4001/vote -> 409 {message:'You have already voted'} |
| 8 | **Kết quả mong đợi** | UI tuyệt đối KHÔNG cộng giả voteCount; hiển thị thông báo đã bình chọn cho cuộc thi này. Trong phiên Admin, header Authorization gắn JWT của Admin và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 131. UI-CONTEST-0131 — /contests/:id [Guest] — Bình chọn cho cuộc thi đã kết thúc (EndDate đã qua) bị khóa hoặc báo lỗi rõ ràng [UI-CONTEST-0131]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 131 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0131 |
| 3 | **Tên kiểm thử** | /contests/:id [Guest] — Bình chọn cho cuộc thi đã kết thúc (EndDate đã qua) bị khóa hoặc báo lỗi rõ ràng [UI-CONTEST-0131] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho khách vãng lai (không có JWT; nộp bài/bình chọn qua trường định danh Guest): Bình chọn cho cuộc thi đã kết thúc (EndDate đã qua) bị khóa hoặc báo lỗi rõ ràng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản 'Bình chọn cho cuộc thi đã kết thúc (EndDate đã qua) bị khóa hoặc báo lỗi rõ ràng' trên /contests/3001 với vai trò Guest.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Guest'; isAuthenticated=False; contest.endDate='2025-01-01' |
| 8 | **Kết quả mong đợi** | Nút Vote bị vô hiệu hóa ở trạng thái Ended (hoặc hiển thị thông báo hết hạn bình chọn nếu gọi API). Trong phiên Guest, các thao tác bình chọn/nộp bài đi qua luồng định danh email khách. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 132. UI-CONTEST-0132 — /contests/:id [Member active] — Bình chọn cho cuộc thi đã kết thúc (EndDate đã qua) bị khóa hoặc báo lỗi rõ ràng [UI-CONTEST-0132]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 132 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0132 |
| 3 | **Tên kiểm thử** | /contests/:id [Member active] — Bình chọn cho cuộc thi đã kết thúc (EndDate đã qua) bị khóa hoặc báo lỗi rõ ràng [UI-CONTEST-0132] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho hội viên còn hạn (JWT MEMBER active; định danh tự động từ AuthContext): Bình chọn cho cuộc thi đã kết thúc (EndDate đã qua) bị khóa hoặc báo lỗi rõ ràng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Bình chọn cho cuộc thi đã kết thúc (EndDate đã qua) bị khóa hoặc báo lỗi rõ ràng' trên /contests/3001 với vai trò Member active.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Member active'; isAuthenticated=True; contest.endDate='2025-01-01' |
| 8 | **Kết quả mong đợi** | Nút Vote bị vô hiệu hóa ở trạng thái Ended (hoặc hiển thị thông báo hết hạn bình chọn nếu gọi API). Trong phiên Member active, header Authorization gắn JWT của Member active và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 133. UI-CONTEST-0133 — /contests/:id [Member expired] — Bình chọn cho cuộc thi đã kết thúc (EndDate đã qua) bị khóa hoặc báo lỗi rõ ràng [UI-CONTEST-0133]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 133 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0133 |
| 3 | **Tên kiểm thử** | /contests/:id [Member expired] — Bình chọn cho cuộc thi đã kết thúc (EndDate đã qua) bị khóa hoặc báo lỗi rõ ràng [UI-CONTEST-0133] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho hội viên hết hạn gói (JWT MEMBER expired; vẫn được thi và vote miễn phí theo SRS): Bình chọn cho cuộc thi đã kết thúc (EndDate đã qua) bị khóa hoặc báo lỗi rõ ràng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Bình chọn cho cuộc thi đã kết thúc (EndDate đã qua) bị khóa hoặc báo lỗi rõ ràng' trên /contests/3001 với vai trò Member expired.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Member expired'; isAuthenticated=True; contest.endDate='2025-01-01' |
| 8 | **Kết quả mong đợi** | Nút Vote bị vô hiệu hóa ở trạng thái Ended (hoặc hiển thị thông báo hết hạn bình chọn nếu gọi API). Trong phiên Member expired, header Authorization gắn JWT của Member expired và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 134. UI-CONTEST-0134 — /contests/:id [Chef] — Bình chọn cho cuộc thi đã kết thúc (EndDate đã qua) bị khóa hoặc báo lỗi rõ ràng [UI-CONTEST-0134]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 134 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0134 |
| 3 | **Tên kiểm thử** | /contests/:id [Chef] — Bình chọn cho cuộc thi đã kết thúc (EndDate đã qua) bị khóa hoặc báo lỗi rõ ràng [UI-CONTEST-0134] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho đầu bếp Resident Chef (JWT CHEF; định danh tự động từ AuthContext): Bình chọn cho cuộc thi đã kết thúc (EndDate đã qua) bị khóa hoặc báo lỗi rõ ràng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Bình chọn cho cuộc thi đã kết thúc (EndDate đã qua) bị khóa hoặc báo lỗi rõ ràng' trên /contests/3001 với vai trò Chef.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Chef'; isAuthenticated=True; contest.endDate='2025-01-01' |
| 8 | **Kết quả mong đợi** | Nút Vote bị vô hiệu hóa ở trạng thái Ended (hoặc hiển thị thông báo hết hạn bình chọn nếu gọi API). Trong phiên Chef, header Authorization gắn JWT của Chef và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 135. UI-CONTEST-0135 — /contests/:id [Admin] — Bình chọn cho cuộc thi đã kết thúc (EndDate đã qua) bị khóa hoặc báo lỗi rõ ràng [UI-CONTEST-0135]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 135 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0135 |
| 3 | **Tên kiểm thử** | /contests/:id [Admin] — Bình chọn cho cuộc thi đã kết thúc (EndDate đã qua) bị khóa hoặc báo lỗi rõ ràng [UI-CONTEST-0135] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho quản trị viên (JWT ADMIN; định danh tự động từ AuthContext, có quyền đối chiếu /admin?tab=contests): Bình chọn cho cuộc thi đã kết thúc (EndDate đã qua) bị khóa hoặc báo lỗi rõ ràng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Bình chọn cho cuộc thi đã kết thúc (EndDate đã qua) bị khóa hoặc báo lỗi rõ ràng' trên /contests/3001 với vai trò Admin.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Admin'; isAuthenticated=True; contest.endDate='2025-01-01' |
| 8 | **Kết quả mong đợi** | Nút Vote bị vô hiệu hóa ở trạng thái Ended (hoặc hiển thị thông báo hết hạn bình chọn nếu gọi API). Trong phiên Admin, header Authorization gắn JWT của Admin và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 136. UI-CONTEST-0136 — /contests/:id [Guest] — Nhận sự kiện realtime contestVoteUpdated qua SignalR /hub/contests cập nhật voteCount và thứ hạng [UI-CONTEST-0136]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 136 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0136 |
| 3 | **Tên kiểm thử** | /contests/:id [Guest] — Nhận sự kiện realtime contestVoteUpdated qua SignalR /hub/contests cập nhật voteCount và thứ hạng [UI-CONTEST-0136] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho khách vãng lai (không có JWT; nộp bài/bình chọn qua trường định danh Guest): Nhận sự kiện realtime contestVoteUpdated qua SignalR /hub/contests cập nhật voteCount và thứ hạng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản 'Nhận sự kiện realtime contestVoteUpdated qua SignalR /hub/contests cập nhật voteCount và thứ hạng' trên /contests/3001 với vai trò Guest.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Guest'; isAuthenticated=False; SignalR event {contestId:3001, entryId:4001, totalVotes:42} |
| 8 | **Kết quả mong đợi** | Cập nhật voteCount = Math.max(prev, 42); khi đang sort Top Votes bảng tự động sắp xếp lại thứ hạng. Trong phiên Guest, các thao tác bình chọn/nộp bài đi qua luồng định danh email khách. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 137. UI-CONTEST-0137 — /contests/:id [Member active] — Nhận sự kiện realtime contestVoteUpdated qua SignalR /hub/contests cập nhật voteCount và thứ hạng [UI-CONTEST-0137]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 137 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0137 |
| 3 | **Tên kiểm thử** | /contests/:id [Member active] — Nhận sự kiện realtime contestVoteUpdated qua SignalR /hub/contests cập nhật voteCount và thứ hạng [UI-CONTEST-0137] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho hội viên còn hạn (JWT MEMBER active; định danh tự động từ AuthContext): Nhận sự kiện realtime contestVoteUpdated qua SignalR /hub/contests cập nhật voteCount và thứ hạng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Nhận sự kiện realtime contestVoteUpdated qua SignalR /hub/contests cập nhật voteCount và thứ hạng' trên /contests/3001 với vai trò Member active.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Member active'; isAuthenticated=True; SignalR event {contestId:3001, entryId:4001, totalVotes:42} |
| 8 | **Kết quả mong đợi** | Cập nhật voteCount = Math.max(prev, 42); khi đang sort Top Votes bảng tự động sắp xếp lại thứ hạng. Trong phiên Member active, header Authorization gắn JWT của Member active và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 138. UI-CONTEST-0138 — /contests/:id [Member expired] — Nhận sự kiện realtime contestVoteUpdated qua SignalR /hub/contests cập nhật voteCount và thứ hạng [UI-CONTEST-0138]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 138 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0138 |
| 3 | **Tên kiểm thử** | /contests/:id [Member expired] — Nhận sự kiện realtime contestVoteUpdated qua SignalR /hub/contests cập nhật voteCount và thứ hạng [UI-CONTEST-0138] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho hội viên hết hạn gói (JWT MEMBER expired; vẫn được thi và vote miễn phí theo SRS): Nhận sự kiện realtime contestVoteUpdated qua SignalR /hub/contests cập nhật voteCount và thứ hạng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Nhận sự kiện realtime contestVoteUpdated qua SignalR /hub/contests cập nhật voteCount và thứ hạng' trên /contests/3001 với vai trò Member expired.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Member expired'; isAuthenticated=True; SignalR event {contestId:3001, entryId:4001, totalVotes:42} |
| 8 | **Kết quả mong đợi** | Cập nhật voteCount = Math.max(prev, 42); khi đang sort Top Votes bảng tự động sắp xếp lại thứ hạng. Trong phiên Member expired, header Authorization gắn JWT của Member expired và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 139. UI-CONTEST-0139 — /contests/:id [Chef] — Nhận sự kiện realtime contestVoteUpdated qua SignalR /hub/contests cập nhật voteCount và thứ hạng [UI-CONTEST-0139]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 139 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0139 |
| 3 | **Tên kiểm thử** | /contests/:id [Chef] — Nhận sự kiện realtime contestVoteUpdated qua SignalR /hub/contests cập nhật voteCount và thứ hạng [UI-CONTEST-0139] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho đầu bếp Resident Chef (JWT CHEF; định danh tự động từ AuthContext): Nhận sự kiện realtime contestVoteUpdated qua SignalR /hub/contests cập nhật voteCount và thứ hạng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Nhận sự kiện realtime contestVoteUpdated qua SignalR /hub/contests cập nhật voteCount và thứ hạng' trên /contests/3001 với vai trò Chef.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Chef'; isAuthenticated=True; SignalR event {contestId:3001, entryId:4001, totalVotes:42} |
| 8 | **Kết quả mong đợi** | Cập nhật voteCount = Math.max(prev, 42); khi đang sort Top Votes bảng tự động sắp xếp lại thứ hạng. Trong phiên Chef, header Authorization gắn JWT của Chef và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 140. UI-CONTEST-0140 — /contests/:id [Admin] — Nhận sự kiện realtime contestVoteUpdated qua SignalR /hub/contests cập nhật voteCount và thứ hạng [UI-CONTEST-0140]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 140 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0140 |
| 3 | **Tên kiểm thử** | /contests/:id [Admin] — Nhận sự kiện realtime contestVoteUpdated qua SignalR /hub/contests cập nhật voteCount và thứ hạng [UI-CONTEST-0140] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho quản trị viên (JWT ADMIN; định danh tự động từ AuthContext, có quyền đối chiếu /admin?tab=contests): Nhận sự kiện realtime contestVoteUpdated qua SignalR /hub/contests cập nhật voteCount và thứ hạng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Nhận sự kiện realtime contestVoteUpdated qua SignalR /hub/contests cập nhật voteCount và thứ hạng' trên /contests/3001 với vai trò Admin.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Admin'; isAuthenticated=True; SignalR event {contestId:3001, entryId:4001, totalVotes:42} |
| 8 | **Kết quả mong đợi** | Cập nhật voteCount = Math.max(prev, 42); khi đang sort Top Votes bảng tự động sắp xếp lại thứ hạng. Trong phiên Admin, header Authorization gắn JWT của Admin và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 141. UI-CONTEST-0141 — /contests/:id [Guest] — Bỏ qua sự kiện contestVoteUpdated của cuộc thi khác (eventContestId !== contestId) [UI-CONTEST-0141]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 141 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0141 |
| 3 | **Tên kiểm thử** | /contests/:id [Guest] — Bỏ qua sự kiện contestVoteUpdated của cuộc thi khác (eventContestId !== contestId) [UI-CONTEST-0141] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho khách vãng lai (không có JWT; nộp bài/bình chọn qua trường định danh Guest): Bỏ qua sự kiện contestVoteUpdated của cuộc thi khác (eventContestId !== contestId). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản 'Bỏ qua sự kiện contestVoteUpdated của cuộc thi khác (eventContestId !== contestId)' trên /contests/3001 với vai trò Guest.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Guest'; isAuthenticated=False; Đang mở contest 3001 nhận event {contestId:9999, entryId:4001, totalVotes:99} |
| 8 | **Kết quả mong đợi** | ContestDetailPage L114 lọc chặt eventContestId === 3001; số vote trên trang 3001 không bị biến đổi sai. Trong phiên Guest, các thao tác bình chọn/nộp bài đi qua luồng định danh email khách. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 142. UI-CONTEST-0142 — /contests/:id [Member active] — Bỏ qua sự kiện contestVoteUpdated của cuộc thi khác (eventContestId !== contestId) [UI-CONTEST-0142]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 142 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0142 |
| 3 | **Tên kiểm thử** | /contests/:id [Member active] — Bỏ qua sự kiện contestVoteUpdated của cuộc thi khác (eventContestId !== contestId) [UI-CONTEST-0142] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho hội viên còn hạn (JWT MEMBER active; định danh tự động từ AuthContext): Bỏ qua sự kiện contestVoteUpdated của cuộc thi khác (eventContestId !== contestId). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Bỏ qua sự kiện contestVoteUpdated của cuộc thi khác (eventContestId !== contestId)' trên /contests/3001 với vai trò Member active.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Member active'; isAuthenticated=True; Đang mở contest 3001 nhận event {contestId:9999, entryId:4001, totalVotes:99} |
| 8 | **Kết quả mong đợi** | ContestDetailPage L114 lọc chặt eventContestId === 3001; số vote trên trang 3001 không bị biến đổi sai. Trong phiên Member active, header Authorization gắn JWT của Member active và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 143. UI-CONTEST-0143 — /contests/:id [Member expired] — Bỏ qua sự kiện contestVoteUpdated của cuộc thi khác (eventContestId !== contestId) [UI-CONTEST-0143]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 143 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0143 |
| 3 | **Tên kiểm thử** | /contests/:id [Member expired] — Bỏ qua sự kiện contestVoteUpdated của cuộc thi khác (eventContestId !== contestId) [UI-CONTEST-0143] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho hội viên hết hạn gói (JWT MEMBER expired; vẫn được thi và vote miễn phí theo SRS): Bỏ qua sự kiện contestVoteUpdated của cuộc thi khác (eventContestId !== contestId). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Bỏ qua sự kiện contestVoteUpdated của cuộc thi khác (eventContestId !== contestId)' trên /contests/3001 với vai trò Member expired.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Member expired'; isAuthenticated=True; Đang mở contest 3001 nhận event {contestId:9999, entryId:4001, totalVotes:99} |
| 8 | **Kết quả mong đợi** | ContestDetailPage L114 lọc chặt eventContestId === 3001; số vote trên trang 3001 không bị biến đổi sai. Trong phiên Member expired, header Authorization gắn JWT của Member expired và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 144. UI-CONTEST-0144 — /contests/:id [Chef] — Bỏ qua sự kiện contestVoteUpdated của cuộc thi khác (eventContestId !== contestId) [UI-CONTEST-0144]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 144 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0144 |
| 3 | **Tên kiểm thử** | /contests/:id [Chef] — Bỏ qua sự kiện contestVoteUpdated của cuộc thi khác (eventContestId !== contestId) [UI-CONTEST-0144] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho đầu bếp Resident Chef (JWT CHEF; định danh tự động từ AuthContext): Bỏ qua sự kiện contestVoteUpdated của cuộc thi khác (eventContestId !== contestId). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Bỏ qua sự kiện contestVoteUpdated của cuộc thi khác (eventContestId !== contestId)' trên /contests/3001 với vai trò Chef.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Chef'; isAuthenticated=True; Đang mở contest 3001 nhận event {contestId:9999, entryId:4001, totalVotes:99} |
| 8 | **Kết quả mong đợi** | ContestDetailPage L114 lọc chặt eventContestId === 3001; số vote trên trang 3001 không bị biến đổi sai. Trong phiên Chef, header Authorization gắn JWT của Chef và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 145. UI-CONTEST-0145 — /contests/:id [Admin] — Bỏ qua sự kiện contestVoteUpdated của cuộc thi khác (eventContestId !== contestId) [UI-CONTEST-0145]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 145 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0145 |
| 3 | **Tên kiểm thử** | /contests/:id [Admin] — Bỏ qua sự kiện contestVoteUpdated của cuộc thi khác (eventContestId !== contestId) [UI-CONTEST-0145] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho quản trị viên (JWT ADMIN; định danh tự động từ AuthContext, có quyền đối chiếu /admin?tab=contests): Bỏ qua sự kiện contestVoteUpdated của cuộc thi khác (eventContestId !== contestId). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Bỏ qua sự kiện contestVoteUpdated của cuộc thi khác (eventContestId !== contestId)' trên /contests/3001 với vai trò Admin.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Admin'; isAuthenticated=True; Đang mở contest 3001 nhận event {contestId:9999, entryId:4001, totalVotes:99} |
| 8 | **Kết quả mong đợi** | ContestDetailPage L114 lọc chặt eventContestId === 3001; số vote trên trang 3001 không bị biến đổi sai. Trong phiên Admin, header Authorization gắn JWT của Admin và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 146. UI-CONTEST-0146 — /contests/:id [Guest] — Mất kết nối và tự kết nối lại SignalR /hub/contests: cập nhật liveVoteFeedActive và gọi lại JoinContestChannel [UI-CONTEST-0146]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 146 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0146 |
| 3 | **Tên kiểm thử** | /contests/:id [Guest] — Mất kết nối và tự kết nối lại SignalR /hub/contests: cập nhật liveVoteFeedActive và gọi lại JoinContestChannel [UI-CONTEST-0146] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho khách vãng lai (không có JWT; nộp bài/bình chọn qua trường định danh Guest): Mất kết nối và tự kết nối lại SignalR /hub/contests: cập nhật liveVoteFeedActive và gọi lại JoinContestChannel. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản 'Mất kết nối và tự kết nối lại SignalR /hub/contests: cập nhật liveVoteFeedActive và gọi lại JoinContestChannel' trên /contests/3001 với vai trò Guest.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Guest'; isAuthenticated=False; onreconnecting -> onreconnected trên contestId=3001 |
| 8 | **Kết quả mong đợi** | Chỉ báo live feed chuyển false -> true và tự động gọi lại JoinContestChannel(3001). Trong phiên Guest, các thao tác bình chọn/nộp bài đi qua luồng định danh email khách. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 147. UI-CONTEST-0147 — /contests/:id [Member active] — Mất kết nối và tự kết nối lại SignalR /hub/contests: cập nhật liveVoteFeedActive và gọi lại JoinContestChannel [UI-CONTEST-0147]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 147 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0147 |
| 3 | **Tên kiểm thử** | /contests/:id [Member active] — Mất kết nối và tự kết nối lại SignalR /hub/contests: cập nhật liveVoteFeedActive và gọi lại JoinContestChannel [UI-CONTEST-0147] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho hội viên còn hạn (JWT MEMBER active; định danh tự động từ AuthContext): Mất kết nối và tự kết nối lại SignalR /hub/contests: cập nhật liveVoteFeedActive và gọi lại JoinContestChannel. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Mất kết nối và tự kết nối lại SignalR /hub/contests: cập nhật liveVoteFeedActive và gọi lại JoinContestChannel' trên /contests/3001 với vai trò Member active.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Member active'; isAuthenticated=True; onreconnecting -> onreconnected trên contestId=3001 |
| 8 | **Kết quả mong đợi** | Chỉ báo live feed chuyển false -> true và tự động gọi lại JoinContestChannel(3001). Trong phiên Member active, header Authorization gắn JWT của Member active và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 148. UI-CONTEST-0148 — /contests/:id [Member expired] — Mất kết nối và tự kết nối lại SignalR /hub/contests: cập nhật liveVoteFeedActive và gọi lại JoinContestChannel [UI-CONTEST-0148]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 148 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0148 |
| 3 | **Tên kiểm thử** | /contests/:id [Member expired] — Mất kết nối và tự kết nối lại SignalR /hub/contests: cập nhật liveVoteFeedActive và gọi lại JoinContestChannel [UI-CONTEST-0148] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho hội viên hết hạn gói (JWT MEMBER expired; vẫn được thi và vote miễn phí theo SRS): Mất kết nối và tự kết nối lại SignalR /hub/contests: cập nhật liveVoteFeedActive và gọi lại JoinContestChannel. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Mất kết nối và tự kết nối lại SignalR /hub/contests: cập nhật liveVoteFeedActive và gọi lại JoinContestChannel' trên /contests/3001 với vai trò Member expired.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Member expired'; isAuthenticated=True; onreconnecting -> onreconnected trên contestId=3001 |
| 8 | **Kết quả mong đợi** | Chỉ báo live feed chuyển false -> true và tự động gọi lại JoinContestChannel(3001). Trong phiên Member expired, header Authorization gắn JWT của Member expired và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 149. UI-CONTEST-0149 — /contests/:id [Chef] — Mất kết nối và tự kết nối lại SignalR /hub/contests: cập nhật liveVoteFeedActive và gọi lại JoinContestChannel [UI-CONTEST-0149]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 149 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0149 |
| 3 | **Tên kiểm thử** | /contests/:id [Chef] — Mất kết nối và tự kết nối lại SignalR /hub/contests: cập nhật liveVoteFeedActive và gọi lại JoinContestChannel [UI-CONTEST-0149] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho đầu bếp Resident Chef (JWT CHEF; định danh tự động từ AuthContext): Mất kết nối và tự kết nối lại SignalR /hub/contests: cập nhật liveVoteFeedActive và gọi lại JoinContestChannel. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Mất kết nối và tự kết nối lại SignalR /hub/contests: cập nhật liveVoteFeedActive và gọi lại JoinContestChannel' trên /contests/3001 với vai trò Chef.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Chef'; isAuthenticated=True; onreconnecting -> onreconnected trên contestId=3001 |
| 8 | **Kết quả mong đợi** | Chỉ báo live feed chuyển false -> true và tự động gọi lại JoinContestChannel(3001). Trong phiên Chef, header Authorization gắn JWT của Chef và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 150. UI-CONTEST-0150 — /contests/:id [Admin] — Mất kết nối và tự kết nối lại SignalR /hub/contests: cập nhật liveVoteFeedActive và gọi lại JoinContestChannel [UI-CONTEST-0150]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 150 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0150 |
| 3 | **Tên kiểm thử** | /contests/:id [Admin] — Mất kết nối và tự kết nối lại SignalR /hub/contests: cập nhật liveVoteFeedActive và gọi lại JoinContestChannel [UI-CONTEST-0150] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho quản trị viên (JWT ADMIN; định danh tự động từ AuthContext, có quyền đối chiếu /admin?tab=contests): Mất kết nối và tự kết nối lại SignalR /hub/contests: cập nhật liveVoteFeedActive và gọi lại JoinContestChannel. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Mất kết nối và tự kết nối lại SignalR /hub/contests: cập nhật liveVoteFeedActive và gọi lại JoinContestChannel' trên /contests/3001 với vai trò Admin.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Admin'; isAuthenticated=True; onreconnecting -> onreconnected trên contestId=3001 |
| 8 | **Kết quả mong đợi** | Chỉ báo live feed chuyển false -> true và tự động gọi lại JoinContestChannel(3001). Trong phiên Admin, header Authorization gắn JWT của Admin và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 151. UI-CONTEST-0151 — /contests/:id [Guest] — Rời trang /contests/:id (unmount) gọi LeaveContestChannel và connection.stop() [UI-CONTEST-0151]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 151 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0151 |
| 3 | **Tên kiểm thử** | /contests/:id [Guest] — Rời trang /contests/:id (unmount) gọi LeaveContestChannel và connection.stop() [UI-CONTEST-0151] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho khách vãng lai (không có JWT; nộp bài/bình chọn qua trường định danh Guest): Rời trang /contests/:id (unmount) gọi LeaveContestChannel và connection.stop(). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản 'Rời trang /contests/:id (unmount) gọi LeaveContestChannel và connection.stop()' trên /contests/3001 với vai trò Guest.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Guest'; isAuthenticated=False; Navigate /contests/3001 -> /recipes |
| 8 | **Kết quả mong đợi** | Đóng sạch kết nối /hub/contests và hủy đăng ký listener, không rò rỉ bộ nhớ. Trong phiên Guest, các thao tác bình chọn/nộp bài đi qua luồng định danh email khách. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 152. UI-CONTEST-0152 — /contests/:id [Member active] — Rời trang /contests/:id (unmount) gọi LeaveContestChannel và connection.stop() [UI-CONTEST-0152]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 152 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0152 |
| 3 | **Tên kiểm thử** | /contests/:id [Member active] — Rời trang /contests/:id (unmount) gọi LeaveContestChannel và connection.stop() [UI-CONTEST-0152] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho hội viên còn hạn (JWT MEMBER active; định danh tự động từ AuthContext): Rời trang /contests/:id (unmount) gọi LeaveContestChannel và connection.stop(). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Rời trang /contests/:id (unmount) gọi LeaveContestChannel và connection.stop()' trên /contests/3001 với vai trò Member active.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Member active'; isAuthenticated=True; Navigate /contests/3001 -> /recipes |
| 8 | **Kết quả mong đợi** | Đóng sạch kết nối /hub/contests và hủy đăng ký listener, không rò rỉ bộ nhớ. Trong phiên Member active, header Authorization gắn JWT của Member active và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 153. UI-CONTEST-0153 — /contests/:id [Member expired] — Rời trang /contests/:id (unmount) gọi LeaveContestChannel và connection.stop() [UI-CONTEST-0153]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 153 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0153 |
| 3 | **Tên kiểm thử** | /contests/:id [Member expired] — Rời trang /contests/:id (unmount) gọi LeaveContestChannel và connection.stop() [UI-CONTEST-0153] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho hội viên hết hạn gói (JWT MEMBER expired; vẫn được thi và vote miễn phí theo SRS): Rời trang /contests/:id (unmount) gọi LeaveContestChannel và connection.stop(). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Rời trang /contests/:id (unmount) gọi LeaveContestChannel và connection.stop()' trên /contests/3001 với vai trò Member expired.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Member expired'; isAuthenticated=True; Navigate /contests/3001 -> /recipes |
| 8 | **Kết quả mong đợi** | Đóng sạch kết nối /hub/contests và hủy đăng ký listener, không rò rỉ bộ nhớ. Trong phiên Member expired, header Authorization gắn JWT của Member expired và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 154. UI-CONTEST-0154 — /contests/:id [Chef] — Rời trang /contests/:id (unmount) gọi LeaveContestChannel và connection.stop() [UI-CONTEST-0154]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 154 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0154 |
| 3 | **Tên kiểm thử** | /contests/:id [Chef] — Rời trang /contests/:id (unmount) gọi LeaveContestChannel và connection.stop() [UI-CONTEST-0154] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho đầu bếp Resident Chef (JWT CHEF; định danh tự động từ AuthContext): Rời trang /contests/:id (unmount) gọi LeaveContestChannel và connection.stop(). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Rời trang /contests/:id (unmount) gọi LeaveContestChannel và connection.stop()' trên /contests/3001 với vai trò Chef.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Chef'; isAuthenticated=True; Navigate /contests/3001 -> /recipes |
| 8 | **Kết quả mong đợi** | Đóng sạch kết nối /hub/contests và hủy đăng ký listener, không rò rỉ bộ nhớ. Trong phiên Chef, header Authorization gắn JWT của Chef và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 155. UI-CONTEST-0155 — /contests/:id [Admin] — Rời trang /contests/:id (unmount) gọi LeaveContestChannel và connection.stop() [UI-CONTEST-0155]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 155 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0155 |
| 3 | **Tên kiểm thử** | /contests/:id [Admin] — Rời trang /contests/:id (unmount) gọi LeaveContestChannel và connection.stop() [UI-CONTEST-0155] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho quản trị viên (JWT ADMIN; định danh tự động từ AuthContext, có quyền đối chiếu /admin?tab=contests): Rời trang /contests/:id (unmount) gọi LeaveContestChannel và connection.stop(). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Rời trang /contests/:id (unmount) gọi LeaveContestChannel và connection.stop()' trên /contests/3001 với vai trò Admin.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Admin'; isAuthenticated=True; Navigate /contests/3001 -> /recipes |
| 8 | **Kết quả mong đợi** | Đóng sạch kết nối /hub/contests và hủy đăng ký listener, không rò rỉ bộ nhớ. Trong phiên Admin, header Authorization gắn JWT của Admin và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 156. UI-CONTEST-0156 — /contests/:id [Guest] — Nộp bài dự thi mới trực tiếp ngay từ trang chi tiết /contests/:id [UI-CONTEST-0156]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 156 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0156 |
| 3 | **Tên kiểm thử** | /contests/:id [Guest] — Nộp bài dự thi mới trực tiếp ngay từ trang chi tiết /contests/:id [UI-CONTEST-0156] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho khách vãng lai (không có JWT; nộp bài/bình chọn qua trường định danh Guest): Nộp bài dự thi mới trực tiếp ngay từ trang chi tiết /contests/:id. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản 'Nộp bài dự thi mới trực tiếp ngay từ trang chi tiết /contests/:id' trên /contests/3001 với vai trò Guest.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Guest'; isAuthenticated=False; Click Submit Entry trên /contests/3001 -> POST /entries -> 201 |
| 8 | **Kết quả mong đợi** | Tạo bài dự thi thành công theo đúng cơ chế định danh của actor và làm mới danh sách entries. Trong phiên Guest, các thao tác bình chọn/nộp bài đi qua luồng định danh email khách. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 157. UI-CONTEST-0157 — /contests/:id [Member active] — Nộp bài dự thi mới trực tiếp ngay từ trang chi tiết /contests/:id [UI-CONTEST-0157]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 157 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0157 |
| 3 | **Tên kiểm thử** | /contests/:id [Member active] — Nộp bài dự thi mới trực tiếp ngay từ trang chi tiết /contests/:id [UI-CONTEST-0157] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho hội viên còn hạn (JWT MEMBER active; định danh tự động từ AuthContext): Nộp bài dự thi mới trực tiếp ngay từ trang chi tiết /contests/:id. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Nộp bài dự thi mới trực tiếp ngay từ trang chi tiết /contests/:id' trên /contests/3001 với vai trò Member active.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Member active'; isAuthenticated=True; Click Submit Entry trên /contests/3001 -> POST /entries -> 201 |
| 8 | **Kết quả mong đợi** | Tạo bài dự thi thành công theo đúng cơ chế định danh của actor và làm mới danh sách entries. Trong phiên Member active, header Authorization gắn JWT của Member active và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 158. UI-CONTEST-0158 — /contests/:id [Member expired] — Nộp bài dự thi mới trực tiếp ngay từ trang chi tiết /contests/:id [UI-CONTEST-0158]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 158 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0158 |
| 3 | **Tên kiểm thử** | /contests/:id [Member expired] — Nộp bài dự thi mới trực tiếp ngay từ trang chi tiết /contests/:id [UI-CONTEST-0158] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho hội viên hết hạn gói (JWT MEMBER expired; vẫn được thi và vote miễn phí theo SRS): Nộp bài dự thi mới trực tiếp ngay từ trang chi tiết /contests/:id. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Nộp bài dự thi mới trực tiếp ngay từ trang chi tiết /contests/:id' trên /contests/3001 với vai trò Member expired.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Member expired'; isAuthenticated=True; Click Submit Entry trên /contests/3001 -> POST /entries -> 201 |
| 8 | **Kết quả mong đợi** | Tạo bài dự thi thành công theo đúng cơ chế định danh của actor và làm mới danh sách entries. Trong phiên Member expired, header Authorization gắn JWT của Member expired và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 159. UI-CONTEST-0159 — /contests/:id [Chef] — Nộp bài dự thi mới trực tiếp ngay từ trang chi tiết /contests/:id [UI-CONTEST-0159]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 159 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0159 |
| 3 | **Tên kiểm thử** | /contests/:id [Chef] — Nộp bài dự thi mới trực tiếp ngay từ trang chi tiết /contests/:id [UI-CONTEST-0159] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho đầu bếp Resident Chef (JWT CHEF; định danh tự động từ AuthContext): Nộp bài dự thi mới trực tiếp ngay từ trang chi tiết /contests/:id. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Nộp bài dự thi mới trực tiếp ngay từ trang chi tiết /contests/:id' trên /contests/3001 với vai trò Chef.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Chef'; isAuthenticated=True; Click Submit Entry trên /contests/3001 -> POST /entries -> 201 |
| 8 | **Kết quả mong đợi** | Tạo bài dự thi thành công theo đúng cơ chế định danh của actor và làm mới danh sách entries. Trong phiên Chef, header Authorization gắn JWT của Chef và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 160. UI-CONTEST-0160 — /contests/:id [Admin] — Nộp bài dự thi mới trực tiếp ngay từ trang chi tiết /contests/:id [UI-CONTEST-0160]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 160 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0160 |
| 3 | **Tên kiểm thử** | /contests/:id [Admin] — Nộp bài dự thi mới trực tiếp ngay từ trang chi tiết /contests/:id [UI-CONTEST-0160] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho quản trị viên (JWT ADMIN; định danh tự động từ AuthContext, có quyền đối chiếu /admin?tab=contests): Nộp bài dự thi mới trực tiếp ngay từ trang chi tiết /contests/:id. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Nộp bài dự thi mới trực tiếp ngay từ trang chi tiết /contests/:id' trên /contests/3001 với vai trò Admin.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Admin'; isAuthenticated=True; Click Submit Entry trên /contests/3001 -> POST /entries -> 201 |
| 8 | **Kết quả mong đợi** | Tạo bài dự thi thành công theo đúng cơ chế định danh của actor và làm mới danh sách entries. Trong phiên Admin, header Authorization gắn JWT của Admin và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 161. UI-CONTEST-0161 — /contests/:id [Guest] — Hiển thị banner vinh danh người chiến thắng (winnerAnnouncement) khớp contestId [UI-CONTEST-0161]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 161 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0161 |
| 3 | **Tên kiểm thử** | /contests/:id [Guest] — Hiển thị banner vinh danh người chiến thắng (winnerAnnouncement) khớp contestId [UI-CONTEST-0161] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho khách vãng lai (không có JWT; nộp bài/bình chọn qua trường định danh Guest): Hiển thị banner vinh danh người chiến thắng (winnerAnnouncement) khớp contestId. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản 'Hiển thị banner vinh danh người chiến thắng (winnerAnnouncement) khớp contestId' trên /contests/3001 với vai trò Guest.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Guest'; isAuthenticated=False; GET /announcements có bản ghi contestId=3001 |
| 8 | **Kết quả mong đợi** | Hiển thị nổi bật tên người thắng cuộc và tác phẩm chiến thắng ngay đầu trang chi tiết. Trong phiên Guest, các thao tác bình chọn/nộp bài đi qua luồng định danh email khách. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 162. UI-CONTEST-0162 — /contests/:id [Member active] — Hiển thị banner vinh danh người chiến thắng (winnerAnnouncement) khớp contestId [UI-CONTEST-0162]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 162 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0162 |
| 3 | **Tên kiểm thử** | /contests/:id [Member active] — Hiển thị banner vinh danh người chiến thắng (winnerAnnouncement) khớp contestId [UI-CONTEST-0162] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho hội viên còn hạn (JWT MEMBER active; định danh tự động từ AuthContext): Hiển thị banner vinh danh người chiến thắng (winnerAnnouncement) khớp contestId. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Hiển thị banner vinh danh người chiến thắng (winnerAnnouncement) khớp contestId' trên /contests/3001 với vai trò Member active.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Member active'; isAuthenticated=True; GET /announcements có bản ghi contestId=3001 |
| 8 | **Kết quả mong đợi** | Hiển thị nổi bật tên người thắng cuộc và tác phẩm chiến thắng ngay đầu trang chi tiết. Trong phiên Member active, header Authorization gắn JWT của Member active và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 163. UI-CONTEST-0163 — /contests/:id [Member expired] — Hiển thị banner vinh danh người chiến thắng (winnerAnnouncement) khớp contestId [UI-CONTEST-0163]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 163 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0163 |
| 3 | **Tên kiểm thử** | /contests/:id [Member expired] — Hiển thị banner vinh danh người chiến thắng (winnerAnnouncement) khớp contestId [UI-CONTEST-0163] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho hội viên hết hạn gói (JWT MEMBER expired; vẫn được thi và vote miễn phí theo SRS): Hiển thị banner vinh danh người chiến thắng (winnerAnnouncement) khớp contestId. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Hiển thị banner vinh danh người chiến thắng (winnerAnnouncement) khớp contestId' trên /contests/3001 với vai trò Member expired.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Member expired'; isAuthenticated=True; GET /announcements có bản ghi contestId=3001 |
| 8 | **Kết quả mong đợi** | Hiển thị nổi bật tên người thắng cuộc và tác phẩm chiến thắng ngay đầu trang chi tiết. Trong phiên Member expired, header Authorization gắn JWT của Member expired và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 164. UI-CONTEST-0164 — /contests/:id [Chef] — Hiển thị banner vinh danh người chiến thắng (winnerAnnouncement) khớp contestId [UI-CONTEST-0164]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 164 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0164 |
| 3 | **Tên kiểm thử** | /contests/:id [Chef] — Hiển thị banner vinh danh người chiến thắng (winnerAnnouncement) khớp contestId [UI-CONTEST-0164] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho đầu bếp Resident Chef (JWT CHEF; định danh tự động từ AuthContext): Hiển thị banner vinh danh người chiến thắng (winnerAnnouncement) khớp contestId. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Hiển thị banner vinh danh người chiến thắng (winnerAnnouncement) khớp contestId' trên /contests/3001 với vai trò Chef.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Chef'; isAuthenticated=True; GET /announcements có bản ghi contestId=3001 |
| 8 | **Kết quả mong đợi** | Hiển thị nổi bật tên người thắng cuộc và tác phẩm chiến thắng ngay đầu trang chi tiết. Trong phiên Chef, header Authorization gắn JWT của Chef và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 165. UI-CONTEST-0165 — /contests/:id [Admin] — Hiển thị banner vinh danh người chiến thắng (winnerAnnouncement) khớp contestId [UI-CONTEST-0165]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 165 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0165 |
| 3 | **Tên kiểm thử** | /contests/:id [Admin] — Hiển thị banner vinh danh người chiến thắng (winnerAnnouncement) khớp contestId [UI-CONTEST-0165] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho quản trị viên (JWT ADMIN; định danh tự động từ AuthContext, có quyền đối chiếu /admin?tab=contests): Hiển thị banner vinh danh người chiến thắng (winnerAnnouncement) khớp contestId. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Hiển thị banner vinh danh người chiến thắng (winnerAnnouncement) khớp contestId' trên /contests/3001 với vai trò Admin.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Admin'; isAuthenticated=True; GET /announcements có bản ghi contestId=3001 |
| 8 | **Kết quả mong đợi** | Hiển thị nổi bật tên người thắng cuộc và tác phẩm chiến thắng ngay đầu trang chi tiết. Trong phiên Admin, header Authorization gắn JWT của Admin và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 166. UI-CONTEST-0166 — /contests/:id [Guest] — Truy cập cuộc thi không tồn tại (/contests/999999) hiển thị trạng thái lỗi an toàn [UI-CONTEST-0166]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 166 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0166 |
| 3 | **Tên kiểm thử** | /contests/:id [Guest] — Truy cập cuộc thi không tồn tại (/contests/999999) hiển thị trạng thái lỗi an toàn [UI-CONTEST-0166] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho khách vãng lai (không có JWT; nộp bài/bình chọn qua trường định danh Guest): Truy cập cuộc thi không tồn tại (/contests/999999) hiển thị trạng thái lỗi an toàn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản 'Truy cập cuộc thi không tồn tại (/contests/999999) hiển thị trạng thái lỗi an toàn' trên /contests/3001 với vai trò Guest.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Guest'; isAuthenticated=False; GET /contests/999999 -> 404 |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo không tìm thấy cuộc thi kèm liên kết quay lại /contests. Trong phiên Guest, các thao tác bình chọn/nộp bài đi qua luồng định danh email khách. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 167. UI-CONTEST-0167 — /contests/:id [Member active] — Truy cập cuộc thi không tồn tại (/contests/999999) hiển thị trạng thái lỗi an toàn [UI-CONTEST-0167]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 167 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0167 |
| 3 | **Tên kiểm thử** | /contests/:id [Member active] — Truy cập cuộc thi không tồn tại (/contests/999999) hiển thị trạng thái lỗi an toàn [UI-CONTEST-0167] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho hội viên còn hạn (JWT MEMBER active; định danh tự động từ AuthContext): Truy cập cuộc thi không tồn tại (/contests/999999) hiển thị trạng thái lỗi an toàn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Truy cập cuộc thi không tồn tại (/contests/999999) hiển thị trạng thái lỗi an toàn' trên /contests/3001 với vai trò Member active.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Member active'; isAuthenticated=True; GET /contests/999999 -> 404 |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo không tìm thấy cuộc thi kèm liên kết quay lại /contests. Trong phiên Member active, header Authorization gắn JWT của Member active và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 168. UI-CONTEST-0168 — /contests/:id [Member expired] — Truy cập cuộc thi không tồn tại (/contests/999999) hiển thị trạng thái lỗi an toàn [UI-CONTEST-0168]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 168 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0168 |
| 3 | **Tên kiểm thử** | /contests/:id [Member expired] — Truy cập cuộc thi không tồn tại (/contests/999999) hiển thị trạng thái lỗi an toàn [UI-CONTEST-0168] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho hội viên hết hạn gói (JWT MEMBER expired; vẫn được thi và vote miễn phí theo SRS): Truy cập cuộc thi không tồn tại (/contests/999999) hiển thị trạng thái lỗi an toàn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Truy cập cuộc thi không tồn tại (/contests/999999) hiển thị trạng thái lỗi an toàn' trên /contests/3001 với vai trò Member expired.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Member expired'; isAuthenticated=True; GET /contests/999999 -> 404 |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo không tìm thấy cuộc thi kèm liên kết quay lại /contests. Trong phiên Member expired, header Authorization gắn JWT của Member expired và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 169. UI-CONTEST-0169 — /contests/:id [Chef] — Truy cập cuộc thi không tồn tại (/contests/999999) hiển thị trạng thái lỗi an toàn [UI-CONTEST-0169]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 169 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0169 |
| 3 | **Tên kiểm thử** | /contests/:id [Chef] — Truy cập cuộc thi không tồn tại (/contests/999999) hiển thị trạng thái lỗi an toàn [UI-CONTEST-0169] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho đầu bếp Resident Chef (JWT CHEF; định danh tự động từ AuthContext): Truy cập cuộc thi không tồn tại (/contests/999999) hiển thị trạng thái lỗi an toàn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Truy cập cuộc thi không tồn tại (/contests/999999) hiển thị trạng thái lỗi an toàn' trên /contests/3001 với vai trò Chef.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Chef'; isAuthenticated=True; GET /contests/999999 -> 404 |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo không tìm thấy cuộc thi kèm liên kết quay lại /contests. Trong phiên Chef, header Authorization gắn JWT của Chef và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 170. UI-CONTEST-0170 — /contests/:id [Admin] — Truy cập cuộc thi không tồn tại (/contests/999999) hiển thị trạng thái lỗi an toàn [UI-CONTEST-0170]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 170 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0170 |
| 3 | **Tên kiểm thử** | /contests/:id [Admin] — Truy cập cuộc thi không tồn tại (/contests/999999) hiển thị trạng thái lỗi an toàn [UI-CONTEST-0170] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho quản trị viên (JWT ADMIN; định danh tự động từ AuthContext, có quyền đối chiếu /admin?tab=contests): Truy cập cuộc thi không tồn tại (/contests/999999) hiển thị trạng thái lỗi an toàn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Truy cập cuộc thi không tồn tại (/contests/999999) hiển thị trạng thái lỗi an toàn' trên /contests/3001 với vai trò Admin.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Admin'; isAuthenticated=True; GET /contests/999999 -> 404 |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo không tìm thấy cuộc thi kèm liên kết quay lại /contests. Trong phiên Admin, header Authorization gắn JWT của Admin và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 171. UI-CONTEST-0171 — /contests/:id [Guest] — Ảnh bìa cuộc thi đi qua getSafeMediaUrl và fallback DEFAULT_COVER_BY_TYPE khi URL độc hại [UI-CONTEST-0171]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 171 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0171 |
| 3 | **Tên kiểm thử** | /contests/:id [Guest] — Ảnh bìa cuộc thi đi qua getSafeMediaUrl và fallback DEFAULT_COVER_BY_TYPE khi URL độc hại [UI-CONTEST-0171] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho khách vãng lai (không có JWT; nộp bài/bình chọn qua trường định danh Guest): Ảnh bìa cuộc thi đi qua getSafeMediaUrl và fallback DEFAULT_COVER_BY_TYPE khi URL độc hại. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản 'Ảnh bìa cuộc thi đi qua getSafeMediaUrl và fallback DEFAULT_COVER_BY_TYPE khi URL độc hại' trên /contests/3001 với vai trò Guest.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Guest'; isAuthenticated=False; coverImageUrl='javascript:alert(1)' |
| 8 | **Kết quả mong đợi** | getSafeMediaUrl chặn scheme độc hại và hiển thị ảnh bìa mặc định an toàn theo RECIPE/TIP. Trong phiên Guest, các thao tác bình chọn/nộp bài đi qua luồng định danh email khách. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 172. UI-CONTEST-0172 — /contests/:id [Member active] — Ảnh bìa cuộc thi đi qua getSafeMediaUrl và fallback DEFAULT_COVER_BY_TYPE khi URL độc hại [UI-CONTEST-0172]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 172 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0172 |
| 3 | **Tên kiểm thử** | /contests/:id [Member active] — Ảnh bìa cuộc thi đi qua getSafeMediaUrl và fallback DEFAULT_COVER_BY_TYPE khi URL độc hại [UI-CONTEST-0172] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho hội viên còn hạn (JWT MEMBER active; định danh tự động từ AuthContext): Ảnh bìa cuộc thi đi qua getSafeMediaUrl và fallback DEFAULT_COVER_BY_TYPE khi URL độc hại. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Ảnh bìa cuộc thi đi qua getSafeMediaUrl và fallback DEFAULT_COVER_BY_TYPE khi URL độc hại' trên /contests/3001 với vai trò Member active.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Member active'; isAuthenticated=True; coverImageUrl='javascript:alert(1)' |
| 8 | **Kết quả mong đợi** | getSafeMediaUrl chặn scheme độc hại và hiển thị ảnh bìa mặc định an toàn theo RECIPE/TIP. Trong phiên Member active, header Authorization gắn JWT của Member active và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 173. UI-CONTEST-0173 — /contests/:id [Member expired] — Ảnh bìa cuộc thi đi qua getSafeMediaUrl và fallback DEFAULT_COVER_BY_TYPE khi URL độc hại [UI-CONTEST-0173]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 173 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0173 |
| 3 | **Tên kiểm thử** | /contests/:id [Member expired] — Ảnh bìa cuộc thi đi qua getSafeMediaUrl và fallback DEFAULT_COVER_BY_TYPE khi URL độc hại [UI-CONTEST-0173] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho hội viên hết hạn gói (JWT MEMBER expired; vẫn được thi và vote miễn phí theo SRS): Ảnh bìa cuộc thi đi qua getSafeMediaUrl và fallback DEFAULT_COVER_BY_TYPE khi URL độc hại. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Ảnh bìa cuộc thi đi qua getSafeMediaUrl và fallback DEFAULT_COVER_BY_TYPE khi URL độc hại' trên /contests/3001 với vai trò Member expired.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Member expired'; isAuthenticated=True; coverImageUrl='javascript:alert(1)' |
| 8 | **Kết quả mong đợi** | getSafeMediaUrl chặn scheme độc hại và hiển thị ảnh bìa mặc định an toàn theo RECIPE/TIP. Trong phiên Member expired, header Authorization gắn JWT của Member expired và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 174. UI-CONTEST-0174 — /contests/:id [Chef] — Ảnh bìa cuộc thi đi qua getSafeMediaUrl và fallback DEFAULT_COVER_BY_TYPE khi URL độc hại [UI-CONTEST-0174]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 174 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0174 |
| 3 | **Tên kiểm thử** | /contests/:id [Chef] — Ảnh bìa cuộc thi đi qua getSafeMediaUrl và fallback DEFAULT_COVER_BY_TYPE khi URL độc hại [UI-CONTEST-0174] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho đầu bếp Resident Chef (JWT CHEF; định danh tự động từ AuthContext): Ảnh bìa cuộc thi đi qua getSafeMediaUrl và fallback DEFAULT_COVER_BY_TYPE khi URL độc hại. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Ảnh bìa cuộc thi đi qua getSafeMediaUrl và fallback DEFAULT_COVER_BY_TYPE khi URL độc hại' trên /contests/3001 với vai trò Chef.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Chef'; isAuthenticated=True; coverImageUrl='javascript:alert(1)' |
| 8 | **Kết quả mong đợi** | getSafeMediaUrl chặn scheme độc hại và hiển thị ảnh bìa mặc định an toàn theo RECIPE/TIP. Trong phiên Chef, header Authorization gắn JWT của Chef và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 175. UI-CONTEST-0175 — /contests/:id [Admin] — Ảnh bìa cuộc thi đi qua getSafeMediaUrl và fallback DEFAULT_COVER_BY_TYPE khi URL độc hại [UI-CONTEST-0175]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 175 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0175 |
| 3 | **Tên kiểm thử** | /contests/:id [Admin] — Ảnh bìa cuộc thi đi qua getSafeMediaUrl và fallback DEFAULT_COVER_BY_TYPE khi URL độc hại [UI-CONTEST-0175] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho quản trị viên (JWT ADMIN; định danh tự động từ AuthContext, có quyền đối chiếu /admin?tab=contests): Ảnh bìa cuộc thi đi qua getSafeMediaUrl và fallback DEFAULT_COVER_BY_TYPE khi URL độc hại. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Ảnh bìa cuộc thi đi qua getSafeMediaUrl và fallback DEFAULT_COVER_BY_TYPE khi URL độc hại' trên /contests/3001 với vai trò Admin.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Admin'; isAuthenticated=True; coverImageUrl='javascript:alert(1)' |
| 8 | **Kết quả mong đợi** | getSafeMediaUrl chặn scheme độc hại và hiển thị ảnh bìa mặc định an toàn theo RECIPE/TIP. Trong phiên Admin, header Authorization gắn JWT của Admin và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 176. UI-CONTEST-0176 — /contests/:id [Guest] — Chống bấm đúp nút Vote khi request bình chọn đang xử lý (submittingVote=true) [UI-CONTEST-0176]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 176 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0176 |
| 3 | **Tên kiểm thử** | /contests/:id [Guest] — Chống bấm đúp nút Vote khi request bình chọn đang xử lý (submittingVote=true) [UI-CONTEST-0176] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho khách vãng lai (không có JWT; nộp bài/bình chọn qua trường định danh Guest): Chống bấm đúp nút Vote khi request bình chọn đang xử lý (submittingVote=true). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản 'Chống bấm đúp nút Vote khi request bình chọn đang xử lý (submittingVote=true)' trên /contests/3001 với vai trò Guest.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Guest'; isAuthenticated=False; POST /vote trễ 1000ms -> click Vote liên tiếp |
| 8 | **Kết quả mong đợi** | Trạng thái submittingVote khóa nút trong lúc chờ; chỉ gửi đúng 1 request POST /vote. Trong phiên Guest, các thao tác bình chọn/nộp bài đi qua luồng định danh email khách. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 177. UI-CONTEST-0177 — /contests/:id [Member active] — Chống bấm đúp nút Vote khi request bình chọn đang xử lý (submittingVote=true) [UI-CONTEST-0177]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 177 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0177 |
| 3 | **Tên kiểm thử** | /contests/:id [Member active] — Chống bấm đúp nút Vote khi request bình chọn đang xử lý (submittingVote=true) [UI-CONTEST-0177] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho hội viên còn hạn (JWT MEMBER active; định danh tự động từ AuthContext): Chống bấm đúp nút Vote khi request bình chọn đang xử lý (submittingVote=true). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Chống bấm đúp nút Vote khi request bình chọn đang xử lý (submittingVote=true)' trên /contests/3001 với vai trò Member active.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Member active'; isAuthenticated=True; POST /vote trễ 1000ms -> click Vote liên tiếp |
| 8 | **Kết quả mong đợi** | Trạng thái submittingVote khóa nút trong lúc chờ; chỉ gửi đúng 1 request POST /vote. Trong phiên Member active, header Authorization gắn JWT của Member active và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 178. UI-CONTEST-0178 — /contests/:id [Member expired] — Chống bấm đúp nút Vote khi request bình chọn đang xử lý (submittingVote=true) [UI-CONTEST-0178]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 178 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0178 |
| 3 | **Tên kiểm thử** | /contests/:id [Member expired] — Chống bấm đúp nút Vote khi request bình chọn đang xử lý (submittingVote=true) [UI-CONTEST-0178] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho hội viên hết hạn gói (JWT MEMBER expired; vẫn được thi và vote miễn phí theo SRS): Chống bấm đúp nút Vote khi request bình chọn đang xử lý (submittingVote=true). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Chống bấm đúp nút Vote khi request bình chọn đang xử lý (submittingVote=true)' trên /contests/3001 với vai trò Member expired.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Member expired'; isAuthenticated=True; POST /vote trễ 1000ms -> click Vote liên tiếp |
| 8 | **Kết quả mong đợi** | Trạng thái submittingVote khóa nút trong lúc chờ; chỉ gửi đúng 1 request POST /vote. Trong phiên Member expired, header Authorization gắn JWT của Member expired và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 179. UI-CONTEST-0179 — /contests/:id [Chef] — Chống bấm đúp nút Vote khi request bình chọn đang xử lý (submittingVote=true) [UI-CONTEST-0179]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 179 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0179 |
| 3 | **Tên kiểm thử** | /contests/:id [Chef] — Chống bấm đúp nút Vote khi request bình chọn đang xử lý (submittingVote=true) [UI-CONTEST-0179] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho đầu bếp Resident Chef (JWT CHEF; định danh tự động từ AuthContext): Chống bấm đúp nút Vote khi request bình chọn đang xử lý (submittingVote=true). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Chống bấm đúp nút Vote khi request bình chọn đang xử lý (submittingVote=true)' trên /contests/3001 với vai trò Chef.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Chef'; isAuthenticated=True; POST /vote trễ 1000ms -> click Vote liên tiếp |
| 8 | **Kết quả mong đợi** | Trạng thái submittingVote khóa nút trong lúc chờ; chỉ gửi đúng 1 request POST /vote. Trong phiên Chef, header Authorization gắn JWT của Chef và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 180. UI-CONTEST-0180 — /contests/:id [Admin] — Chống bấm đúp nút Vote khi request bình chọn đang xử lý (submittingVote=true) [UI-CONTEST-0180]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 180 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0180 |
| 3 | **Tên kiểm thử** | /contests/:id [Admin] — Chống bấm đúp nút Vote khi request bình chọn đang xử lý (submittingVote=true) [UI-CONTEST-0180] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho quản trị viên (JWT ADMIN; định danh tự động từ AuthContext, có quyền đối chiếu /admin?tab=contests): Chống bấm đúp nút Vote khi request bình chọn đang xử lý (submittingVote=true). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Chống bấm đúp nút Vote khi request bình chọn đang xử lý (submittingVote=true)' trên /contests/3001 với vai trò Admin.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Admin'; isAuthenticated=True; POST /vote trễ 1000ms -> click Vote liên tiếp |
| 8 | **Kết quả mong đợi** | Trạng thái submittingVote khóa nút trong lúc chờ; chỉ gửi đúng 1 request POST /vote. Trong phiên Admin, header Authorization gắn JWT của Admin và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 181. UI-CONTEST-0181 — /contests/:id [Guest] — Đóng modal tương tác trên /contests/:id bằng phím Escape trả focus về đúng nút kích hoạt [UI-CONTEST-0181]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 181 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0181 |
| 3 | **Tên kiểm thử** | /contests/:id [Guest] — Đóng modal tương tác trên /contests/:id bằng phím Escape trả focus về đúng nút kích hoạt [UI-CONTEST-0181] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho khách vãng lai (không có JWT; nộp bài/bình chọn qua trường định danh Guest): Đóng modal tương tác trên /contests/:id bằng phím Escape trả focus về đúng nút kích hoạt. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản 'Đóng modal tương tác trên /contests/:id bằng phím Escape trả focus về đúng nút kích hoạt' trên /contests/3001 với vai trò Guest.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Guest'; isAuthenticated=False; Mở modal (Submit hoặc GuestVote) -> nhấn Escape |
| 8 | **Kết quả mong đợi** | Modal đóng sạch và focus quay lại chính nút vừa bấm mở modal. Trong phiên Guest, các thao tác bình chọn/nộp bài đi qua luồng định danh email khách. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 182. UI-CONTEST-0182 — /contests/:id [Member active] — Đóng modal tương tác trên /contests/:id bằng phím Escape trả focus về đúng nút kích hoạt [UI-CONTEST-0182]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 182 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0182 |
| 3 | **Tên kiểm thử** | /contests/:id [Member active] — Đóng modal tương tác trên /contests/:id bằng phím Escape trả focus về đúng nút kích hoạt [UI-CONTEST-0182] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho hội viên còn hạn (JWT MEMBER active; định danh tự động từ AuthContext): Đóng modal tương tác trên /contests/:id bằng phím Escape trả focus về đúng nút kích hoạt. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Đóng modal tương tác trên /contests/:id bằng phím Escape trả focus về đúng nút kích hoạt' trên /contests/3001 với vai trò Member active.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Member active'; isAuthenticated=True; Mở modal (Submit hoặc GuestVote) -> nhấn Escape |
| 8 | **Kết quả mong đợi** | Modal đóng sạch và focus quay lại chính nút vừa bấm mở modal. Trong phiên Member active, header Authorization gắn JWT của Member active và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 183. UI-CONTEST-0183 — /contests/:id [Member expired] — Đóng modal tương tác trên /contests/:id bằng phím Escape trả focus về đúng nút kích hoạt [UI-CONTEST-0183]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 183 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0183 |
| 3 | **Tên kiểm thử** | /contests/:id [Member expired] — Đóng modal tương tác trên /contests/:id bằng phím Escape trả focus về đúng nút kích hoạt [UI-CONTEST-0183] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho hội viên hết hạn gói (JWT MEMBER expired; vẫn được thi và vote miễn phí theo SRS): Đóng modal tương tác trên /contests/:id bằng phím Escape trả focus về đúng nút kích hoạt. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Đóng modal tương tác trên /contests/:id bằng phím Escape trả focus về đúng nút kích hoạt' trên /contests/3001 với vai trò Member expired.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Member expired'; isAuthenticated=True; Mở modal (Submit hoặc GuestVote) -> nhấn Escape |
| 8 | **Kết quả mong đợi** | Modal đóng sạch và focus quay lại chính nút vừa bấm mở modal. Trong phiên Member expired, header Authorization gắn JWT của Member expired và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 184. UI-CONTEST-0184 — /contests/:id [Chef] — Đóng modal tương tác trên /contests/:id bằng phím Escape trả focus về đúng nút kích hoạt [UI-CONTEST-0184]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 184 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0184 |
| 3 | **Tên kiểm thử** | /contests/:id [Chef] — Đóng modal tương tác trên /contests/:id bằng phím Escape trả focus về đúng nút kích hoạt [UI-CONTEST-0184] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho đầu bếp Resident Chef (JWT CHEF; định danh tự động từ AuthContext): Đóng modal tương tác trên /contests/:id bằng phím Escape trả focus về đúng nút kích hoạt. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Đóng modal tương tác trên /contests/:id bằng phím Escape trả focus về đúng nút kích hoạt' trên /contests/3001 với vai trò Chef.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Chef'; isAuthenticated=True; Mở modal (Submit hoặc GuestVote) -> nhấn Escape |
| 8 | **Kết quả mong đợi** | Modal đóng sạch và focus quay lại chính nút vừa bấm mở modal. Trong phiên Chef, header Authorization gắn JWT của Chef và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 185. UI-CONTEST-0185 — /contests/:id [Admin] — Đóng modal tương tác trên /contests/:id bằng phím Escape trả focus về đúng nút kích hoạt [UI-CONTEST-0185]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 185 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0185 |
| 3 | **Tên kiểm thử** | /contests/:id [Admin] — Đóng modal tương tác trên /contests/:id bằng phím Escape trả focus về đúng nút kích hoạt [UI-CONTEST-0185] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho quản trị viên (JWT ADMIN; định danh tự động từ AuthContext, có quyền đối chiếu /admin?tab=contests): Đóng modal tương tác trên /contests/:id bằng phím Escape trả focus về đúng nút kích hoạt. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Đóng modal tương tác trên /contests/:id bằng phím Escape trả focus về đúng nút kích hoạt' trên /contests/3001 với vai trò Admin.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Admin'; isAuthenticated=True; Mở modal (Submit hoặc GuestVote) -> nhấn Escape |
| 8 | **Kết quả mong đợi** | Modal đóng sạch và focus quay lại chính nút vừa bấm mở modal. Trong phiên Admin, header Authorization gắn JWT của Admin và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 186. UI-CONTEST-0186 — /contests/:id [Guest] — Cuộc thi đang mở nhưng chưa có bài dự thi nào (entries=[]) hiển thị Empty State mời tham gia [UI-CONTEST-0186]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 186 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0186 |
| 3 | **Tên kiểm thử** | /contests/:id [Guest] — Cuộc thi đang mở nhưng chưa có bài dự thi nào (entries=[]) hiển thị Empty State mời tham gia [UI-CONTEST-0186] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho khách vãng lai (không có JWT; nộp bài/bình chọn qua trường định danh Guest): Cuộc thi đang mở nhưng chưa có bài dự thi nào (entries=[]) hiển thị Empty State mời tham gia. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản 'Cuộc thi đang mở nhưng chưa có bài dự thi nào (entries=[]) hiển thị Empty State mời tham gia' trên /contests/3001 với vai trò Guest.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Guest'; isAuthenticated=False; community-entries=[] |
| 8 | **Kết quả mong đợi** | Hiển thị thông điệp mời nộp bài đầu tiên kèm CTA mở ContestSubmitModal. Trong phiên Guest, các thao tác bình chọn/nộp bài đi qua luồng định danh email khách. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 187. UI-CONTEST-0187 — /contests/:id [Member active] — Cuộc thi đang mở nhưng chưa có bài dự thi nào (entries=[]) hiển thị Empty State mời tham gia [UI-CONTEST-0187]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 187 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0187 |
| 3 | **Tên kiểm thử** | /contests/:id [Member active] — Cuộc thi đang mở nhưng chưa có bài dự thi nào (entries=[]) hiển thị Empty State mời tham gia [UI-CONTEST-0187] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho hội viên còn hạn (JWT MEMBER active; định danh tự động từ AuthContext): Cuộc thi đang mở nhưng chưa có bài dự thi nào (entries=[]) hiển thị Empty State mời tham gia. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Cuộc thi đang mở nhưng chưa có bài dự thi nào (entries=[]) hiển thị Empty State mời tham gia' trên /contests/3001 với vai trò Member active.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Member active'; isAuthenticated=True; community-entries=[] |
| 8 | **Kết quả mong đợi** | Hiển thị thông điệp mời nộp bài đầu tiên kèm CTA mở ContestSubmitModal. Trong phiên Member active, header Authorization gắn JWT của Member active và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 188. UI-CONTEST-0188 — /contests/:id [Member expired] — Cuộc thi đang mở nhưng chưa có bài dự thi nào (entries=[]) hiển thị Empty State mời tham gia [UI-CONTEST-0188]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 188 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0188 |
| 3 | **Tên kiểm thử** | /contests/:id [Member expired] — Cuộc thi đang mở nhưng chưa có bài dự thi nào (entries=[]) hiển thị Empty State mời tham gia [UI-CONTEST-0188] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho hội viên hết hạn gói (JWT MEMBER expired; vẫn được thi và vote miễn phí theo SRS): Cuộc thi đang mở nhưng chưa có bài dự thi nào (entries=[]) hiển thị Empty State mời tham gia. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Cuộc thi đang mở nhưng chưa có bài dự thi nào (entries=[]) hiển thị Empty State mời tham gia' trên /contests/3001 với vai trò Member expired.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Member expired'; isAuthenticated=True; community-entries=[] |
| 8 | **Kết quả mong đợi** | Hiển thị thông điệp mời nộp bài đầu tiên kèm CTA mở ContestSubmitModal. Trong phiên Member expired, header Authorization gắn JWT của Member expired và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 189. UI-CONTEST-0189 — /contests/:id [Chef] — Cuộc thi đang mở nhưng chưa có bài dự thi nào (entries=[]) hiển thị Empty State mời tham gia [UI-CONTEST-0189]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 189 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0189 |
| 3 | **Tên kiểm thử** | /contests/:id [Chef] — Cuộc thi đang mở nhưng chưa có bài dự thi nào (entries=[]) hiển thị Empty State mời tham gia [UI-CONTEST-0189] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho đầu bếp Resident Chef (JWT CHEF; định danh tự động từ AuthContext): Cuộc thi đang mở nhưng chưa có bài dự thi nào (entries=[]) hiển thị Empty State mời tham gia. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Cuộc thi đang mở nhưng chưa có bài dự thi nào (entries=[]) hiển thị Empty State mời tham gia' trên /contests/3001 với vai trò Chef.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Chef'; isAuthenticated=True; community-entries=[] |
| 8 | **Kết quả mong đợi** | Hiển thị thông điệp mời nộp bài đầu tiên kèm CTA mở ContestSubmitModal. Trong phiên Chef, header Authorization gắn JWT của Chef và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 190. UI-CONTEST-0190 — /contests/:id [Admin] — Cuộc thi đang mở nhưng chưa có bài dự thi nào (entries=[]) hiển thị Empty State mời tham gia [UI-CONTEST-0190]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 190 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0190 |
| 3 | **Tên kiểm thử** | /contests/:id [Admin] — Cuộc thi đang mở nhưng chưa có bài dự thi nào (entries=[]) hiển thị Empty State mời tham gia [UI-CONTEST-0190] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho quản trị viên (JWT ADMIN; định danh tự động từ AuthContext, có quyền đối chiếu /admin?tab=contests): Cuộc thi đang mở nhưng chưa có bài dự thi nào (entries=[]) hiển thị Empty State mời tham gia. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Cuộc thi đang mở nhưng chưa có bài dự thi nào (entries=[]) hiển thị Empty State mời tham gia' trên /contests/3001 với vai trò Admin.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Admin'; isAuthenticated=True; community-entries=[] |
| 8 | **Kết quả mong đợi** | Hiển thị thông điệp mời nộp bài đầu tiên kèm CTA mở ContestSubmitModal. Trong phiên Admin, header Authorization gắn JWT của Admin và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 191. UI-CONTEST-0191 — /contests/:id [Guest] — Đồng hồ đếm ngược (getCountdownLabel) tính đúng thời gian còn lại hoặc nhãn Ended [UI-CONTEST-0191]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 191 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0191 |
| 3 | **Tên kiểm thử** | /contests/:id [Guest] — Đồng hồ đếm ngược (getCountdownLabel) tính đúng thời gian còn lại hoặc nhãn Ended [UI-CONTEST-0191] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho khách vãng lai (không có JWT; nộp bài/bình chọn qua trường định danh Guest): Đồng hồ đếm ngược (getCountdownLabel) tính đúng thời gian còn lại hoặc nhãn Ended. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản 'Đồng hồ đếm ngược (getCountdownLabel) tính đúng thời gian còn lại hoặc nhãn Ended' trên /contests/3001 với vai trò Guest.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Guest'; isAuthenticated=False; endDate=+3 ngày vs -1 ngày |
| 8 | **Kết quả mong đợi** | Hiển thị nhãn đếm ngược rõ ràng, không xuất hiện NaN hay thời gian âm. Trong phiên Guest, các thao tác bình chọn/nộp bài đi qua luồng định danh email khách. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 192. UI-CONTEST-0192 — /contests/:id [Member active] — Đồng hồ đếm ngược (getCountdownLabel) tính đúng thời gian còn lại hoặc nhãn Ended [UI-CONTEST-0192]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 192 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0192 |
| 3 | **Tên kiểm thử** | /contests/:id [Member active] — Đồng hồ đếm ngược (getCountdownLabel) tính đúng thời gian còn lại hoặc nhãn Ended [UI-CONTEST-0192] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho hội viên còn hạn (JWT MEMBER active; định danh tự động từ AuthContext): Đồng hồ đếm ngược (getCountdownLabel) tính đúng thời gian còn lại hoặc nhãn Ended. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Đồng hồ đếm ngược (getCountdownLabel) tính đúng thời gian còn lại hoặc nhãn Ended' trên /contests/3001 với vai trò Member active.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Member active'; isAuthenticated=True; endDate=+3 ngày vs -1 ngày |
| 8 | **Kết quả mong đợi** | Hiển thị nhãn đếm ngược rõ ràng, không xuất hiện NaN hay thời gian âm. Trong phiên Member active, header Authorization gắn JWT của Member active và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 193. UI-CONTEST-0193 — /contests/:id [Member expired] — Đồng hồ đếm ngược (getCountdownLabel) tính đúng thời gian còn lại hoặc nhãn Ended [UI-CONTEST-0193]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 193 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0193 |
| 3 | **Tên kiểm thử** | /contests/:id [Member expired] — Đồng hồ đếm ngược (getCountdownLabel) tính đúng thời gian còn lại hoặc nhãn Ended [UI-CONTEST-0193] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho hội viên hết hạn gói (JWT MEMBER expired; vẫn được thi và vote miễn phí theo SRS): Đồng hồ đếm ngược (getCountdownLabel) tính đúng thời gian còn lại hoặc nhãn Ended. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Đồng hồ đếm ngược (getCountdownLabel) tính đúng thời gian còn lại hoặc nhãn Ended' trên /contests/3001 với vai trò Member expired.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Member expired'; isAuthenticated=True; endDate=+3 ngày vs -1 ngày |
| 8 | **Kết quả mong đợi** | Hiển thị nhãn đếm ngược rõ ràng, không xuất hiện NaN hay thời gian âm. Trong phiên Member expired, header Authorization gắn JWT của Member expired và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 194. UI-CONTEST-0194 — /contests/:id [Chef] — Đồng hồ đếm ngược (getCountdownLabel) tính đúng thời gian còn lại hoặc nhãn Ended [UI-CONTEST-0194]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 194 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0194 |
| 3 | **Tên kiểm thử** | /contests/:id [Chef] — Đồng hồ đếm ngược (getCountdownLabel) tính đúng thời gian còn lại hoặc nhãn Ended [UI-CONTEST-0194] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho đầu bếp Resident Chef (JWT CHEF; định danh tự động từ AuthContext): Đồng hồ đếm ngược (getCountdownLabel) tính đúng thời gian còn lại hoặc nhãn Ended. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Đồng hồ đếm ngược (getCountdownLabel) tính đúng thời gian còn lại hoặc nhãn Ended' trên /contests/3001 với vai trò Chef.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Chef'; isAuthenticated=True; endDate=+3 ngày vs -1 ngày |
| 8 | **Kết quả mong đợi** | Hiển thị nhãn đếm ngược rõ ràng, không xuất hiện NaN hay thời gian âm. Trong phiên Chef, header Authorization gắn JWT của Chef và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 195. UI-CONTEST-0195 — /contests/:id [Admin] — Đồng hồ đếm ngược (getCountdownLabel) tính đúng thời gian còn lại hoặc nhãn Ended [UI-CONTEST-0195]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 195 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0195 |
| 3 | **Tên kiểm thử** | /contests/:id [Admin] — Đồng hồ đếm ngược (getCountdownLabel) tính đúng thời gian còn lại hoặc nhãn Ended [UI-CONTEST-0195] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho quản trị viên (JWT ADMIN; định danh tự động từ AuthContext, có quyền đối chiếu /admin?tab=contests): Đồng hồ đếm ngược (getCountdownLabel) tính đúng thời gian còn lại hoặc nhãn Ended. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Đồng hồ đếm ngược (getCountdownLabel) tính đúng thời gian còn lại hoặc nhãn Ended' trên /contests/3001 với vai trò Admin.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Admin'; isAuthenticated=True; endDate=+3 ngày vs -1 ngày |
| 8 | **Kết quả mong đợi** | Hiển thị nhãn đếm ngược rõ ràng, không xuất hiện NaN hay thời gian âm. Trong phiên Admin, header Authorization gắn JWT của Admin và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 196. UI-CONTEST-0196 — /contests/:id [Guest] — Hiển thị responsive trang /contests/:id ở các khung nhìn 360px / 768px / 1280px [UI-CONTEST-0196]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 196 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0196 |
| 3 | **Tên kiểm thử** | /contests/:id [Guest] — Hiển thị responsive trang /contests/:id ở các khung nhìn 360px / 768px / 1280px [UI-CONTEST-0196] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho khách vãng lai (không có JWT; nộp bài/bình chọn qua trường định danh Guest): Hiển thị responsive trang /contests/:id ở các khung nhìn 360px / 768px / 1280px. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản 'Hiển thị responsive trang /contests/:id ở các khung nhìn 360px / 768px / 1280px' trên /contests/3001 với vai trò Guest.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Guest'; isAuthenticated=False; Viewport 360x800, 768x1024, 1280x800 |
| 8 | **Kết quả mong đợi** | Banner cuộc thi, danh sách bài dự thi, nút Vote và modal hiển thị cân đối không tràn ngang. Trong phiên Guest, các thao tác bình chọn/nộp bài đi qua luồng định danh email khách. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 197. UI-CONTEST-0197 — /contests/:id [Member active] — Hiển thị responsive trang /contests/:id ở các khung nhìn 360px / 768px / 1280px [UI-CONTEST-0197]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 197 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0197 |
| 3 | **Tên kiểm thử** | /contests/:id [Member active] — Hiển thị responsive trang /contests/:id ở các khung nhìn 360px / 768px / 1280px [UI-CONTEST-0197] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho hội viên còn hạn (JWT MEMBER active; định danh tự động từ AuthContext): Hiển thị responsive trang /contests/:id ở các khung nhìn 360px / 768px / 1280px. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Hiển thị responsive trang /contests/:id ở các khung nhìn 360px / 768px / 1280px' trên /contests/3001 với vai trò Member active.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Member active'; isAuthenticated=True; Viewport 360x800, 768x1024, 1280x800 |
| 8 | **Kết quả mong đợi** | Banner cuộc thi, danh sách bài dự thi, nút Vote và modal hiển thị cân đối không tràn ngang. Trong phiên Member active, header Authorization gắn JWT của Member active và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 198. UI-CONTEST-0198 — /contests/:id [Member expired] — Hiển thị responsive trang /contests/:id ở các khung nhìn 360px / 768px / 1280px [UI-CONTEST-0198]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 198 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0198 |
| 3 | **Tên kiểm thử** | /contests/:id [Member expired] — Hiển thị responsive trang /contests/:id ở các khung nhìn 360px / 768px / 1280px [UI-CONTEST-0198] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho hội viên hết hạn gói (JWT MEMBER expired; vẫn được thi và vote miễn phí theo SRS): Hiển thị responsive trang /contests/:id ở các khung nhìn 360px / 768px / 1280px. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Hiển thị responsive trang /contests/:id ở các khung nhìn 360px / 768px / 1280px' trên /contests/3001 với vai trò Member expired.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Member expired'; isAuthenticated=True; Viewport 360x800, 768x1024, 1280x800 |
| 8 | **Kết quả mong đợi** | Banner cuộc thi, danh sách bài dự thi, nút Vote và modal hiển thị cân đối không tràn ngang. Trong phiên Member expired, header Authorization gắn JWT của Member expired và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 199. UI-CONTEST-0199 — /contests/:id [Chef] — Hiển thị responsive trang /contests/:id ở các khung nhìn 360px / 768px / 1280px [UI-CONTEST-0199]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 199 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0199 |
| 3 | **Tên kiểm thử** | /contests/:id [Chef] — Hiển thị responsive trang /contests/:id ở các khung nhìn 360px / 768px / 1280px [UI-CONTEST-0199] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho đầu bếp Resident Chef (JWT CHEF; định danh tự động từ AuthContext): Hiển thị responsive trang /contests/:id ở các khung nhìn 360px / 768px / 1280px. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Hiển thị responsive trang /contests/:id ở các khung nhìn 360px / 768px / 1280px' trên /contests/3001 với vai trò Chef.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Chef'; isAuthenticated=True; Viewport 360x800, 768x1024, 1280x800 |
| 8 | **Kết quả mong đợi** | Banner cuộc thi, danh sách bài dự thi, nút Vote và modal hiển thị cân đối không tràn ngang. Trong phiên Chef, header Authorization gắn JWT của Chef và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |

### 200. UI-CONTEST-0200 — /contests/:id [Admin] — Hiển thị responsive trang /contests/:id ở các khung nhìn 360px / 768px / 1280px [UI-CONTEST-0200]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 200 |
| 2 | **ID/Mã kiểm thử** | UI-CONTEST-0200 |
| 3 | **Tên kiểm thử** | /contests/:id [Admin] — Hiển thị responsive trang /contests/:id ở các khung nhìn 360px / 768px / 1280px [UI-CONTEST-0200] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết cuộc thi (/contests/:id) cho quản trị viên (JWT ADMIN; định danh tự động từ AuthContext, có quyền đối chiếu /admin?tab=contests): Hiển thị responsive trang /contests/:id ở các khung nhìn 360px / 768px / 1280px. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Contest & Announcement API và SignalR /hub/contests qua Gateway hoặc mock hub/API; tài khoản Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /contests/3001 với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện kịch bản 'Hiển thị responsive trang /contests/:id ở các khung nhìn 360px / 768px / 1280px' trên /contests/3001 với vai trò Admin.<br>3. Kiểm tra danh sách entries, voteCount, kết nối SignalR và DOM. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests/3001'; actor='Admin'; isAuthenticated=True; Viewport 360x800, 768x1024, 1280x800 |
| 8 | **Kết quả mong đợi** | Banner cuộc thi, danh sách bài dự thi, nút Vote và modal hiển thị cân đối không tràn ngang. Trong phiên Admin, header Authorization gắn JWT của Admin và đồng bộ trạng thái UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ContestsPage.jsx, ContestDetailPage.jsx, ContestSubmitModal.jsx, ContestVotingModal.jsx, ContestGuestVoteModal.jsx. |
