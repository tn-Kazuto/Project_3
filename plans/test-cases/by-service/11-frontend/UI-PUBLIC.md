# UI-PUBLIC — Trang công khai: `/announcements`, `/faqs`, `/feedback`, `/`, `404` & `403`

- **Service / Ứng dụng:** `11-frontend` — React 18 + Vite SPA (`frontend/src/`)
- **Phạm vi trang & thành phần:** `AnnouncementsPage`, `FaqPage`, `FeedbackPage`, `HomePage`, `NotFoundPage`, `ForbiddenPage`, `ScrollToTop`
- **Mã nguồn đối chiếu:** `frontend/src/pages/public/AnnouncementsPage.jsx`, `frontend/src/pages/public/FaqPage.jsx`, `frontend/src/pages/public/FeedbackPage.jsx`, `frontend/src/pages/public/HomePage.jsx`
- **Fixture chuẩn:** Hash `#dispatch-<id>` mở Citation Modal, applause toggle, 7 FAQ theo SRS + Quick Topic Chips + single-open accordion, góp ý Guest vs Member và kiểm toán `htmlFor` trên FeedbackPage.
- **Tổng số test case:** **180** (`Critical`: 45 · `Major`: 81 · `Minor`: 54)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `UI-PUBLIC-0001` | /announcements [Guest] — Tải danh sách thông báo công khai (GET /api/announcements) hiển thị SpotlightBar và mặc định NEWEST [UI-PUBLIC-0001] | Critical | Untested |
| 2 | `UI-PUBLIC-0002` | /announcements [Member active] — Tải danh sách thông báo công khai (GET /api/announcements) hiển thị SpotlightBar và mặc định NEWEST [UI-PUBLIC-0002] | Critical | Untested |
| 3 | `UI-PUBLIC-0003` | /announcements [Admin] — Tải danh sách thông báo công khai (GET /api/announcements) hiển thị SpotlightBar và mặc định NEWEST [UI-PUBLIC-0003] | Critical | Untested |
| 4 | `UI-PUBLIC-0004` | /announcements [Guest] — Lọc danh mục WINNERS chỉ hiện thông báo vinh danh có winnerName [UI-PUBLIC-0004] | Major | Untested |
| 5 | `UI-PUBLIC-0005` | /announcements [Member active] — Lọc danh mục WINNERS chỉ hiện thông báo vinh danh có winnerName [UI-PUBLIC-0005] | Major | Untested |
| 6 | `UI-PUBLIC-0006` | /announcements [Admin] — Lọc danh mục WINNERS chỉ hiện thông báo vinh danh có winnerName [UI-PUBLIC-0006] | Major | Untested |
| 7 | `UI-PUBLIC-0007` | /announcements [Guest] — Lọc danh mục NEWS chỉ hiện tin tức chung không gắn winnerName [UI-PUBLIC-0007] | Major | Untested |
| 8 | `UI-PUBLIC-0008` | /announcements [Member active] — Lọc danh mục NEWS chỉ hiện tin tức chung không gắn winnerName [UI-PUBLIC-0008] | Major | Untested |
| 9 | `UI-PUBLIC-0009` | /announcements [Admin] — Lọc danh mục NEWS chỉ hiện tin tức chung không gắn winnerName [UI-PUBLIC-0009] | Major | Untested |
| 10 | `UI-PUBLIC-0010` | /announcements [Guest] — Tìm kiếm không phân biệt hoa thường trên 6 trường (title, content, winnerName, winnerTitle, contestTitle, authorName) [UI-PUBLIC-0010] | Major | Untested |
| 11 | `UI-PUBLIC-0011` | /announcements [Member active] — Tìm kiếm không phân biệt hoa thường trên 6 trường (title, content, winnerName, winnerTitle, contestTitle, authorName) [UI-PUBLIC-0011] | Major | Untested |
| 12 | `UI-PUBLIC-0012` | /announcements [Admin] — Tìm kiếm không phân biệt hoa thường trên 6 trường (title, content, winnerName, winnerTitle, contestTitle, authorName) [UI-PUBLIC-0012] | Major | Untested |
| 13 | `UI-PUBLIC-0013` | /announcements [Guest] — Đổi thứ tự sắp xếp NEWEST <-> OLDEST [UI-PUBLIC-0013] | Minor | Untested |
| 14 | `UI-PUBLIC-0014` | /announcements [Member active] — Đổi thứ tự sắp xếp NEWEST <-> OLDEST [UI-PUBLIC-0014] | Minor | Untested |
| 15 | `UI-PUBLIC-0015` | /announcements [Admin] — Đổi thứ tự sắp xếp NEWEST <-> OLDEST [UI-PUBLIC-0015] | Minor | Untested |
| 16 | `UI-PUBLIC-0016` | /announcements [Guest] — Chuyển chế độ hiển thị GRID <-> LIST giữ nguyên kết quả lọc hiện tại [UI-PUBLIC-0016] | Minor | Untested |
| 17 | `UI-PUBLIC-0017` | /announcements [Member active] — Chuyển chế độ hiển thị GRID <-> LIST giữ nguyên kết quả lọc hiện tại [UI-PUBLIC-0017] | Minor | Untested |
| 18 | `UI-PUBLIC-0018` | /announcements [Admin] — Chuyển chế độ hiển thị GRID <-> LIST giữ nguyên kết quả lọc hiện tại [UI-PUBLIC-0018] | Minor | Untested |
| 19 | `UI-PUBLIC-0019` | /announcements [Guest] — Mở AnnouncementCitationModal khi click thẻ thông báo hoặc nút Inspect Latest Winner [UI-PUBLIC-0019] | Major | Untested |
| 20 | `UI-PUBLIC-0020` | /announcements [Member active] — Mở AnnouncementCitationModal khi click thẻ thông báo hoặc nút Inspect Latest Winner [UI-PUBLIC-0020] | Major | Untested |
| 21 | `UI-PUBLIC-0021` | /announcements [Admin] — Mở AnnouncementCitationModal khi click thẻ thông báo hoặc nút Inspect Latest Winner [UI-PUBLIC-0021] | Major | Untested |
| 22 | `UI-PUBLIC-0022` | /announcements [Guest] — Deep-link hash #dispatch-<id> tự động mở đúng AnnouncementCitationModal sau khi tải dữ liệu [UI-PUBLIC-0022] | Major | Untested |
| 23 | `UI-PUBLIC-0023` | /announcements [Member active] — Deep-link hash #dispatch-<id> tự động mở đúng AnnouncementCitationModal sau khi tải dữ liệu [UI-PUBLIC-0023] | Major | Untested |
| 24 | `UI-PUBLIC-0024` | /announcements [Admin] — Deep-link hash #dispatch-<id> tự động mở đúng AnnouncementCitationModal sau khi tải dữ liệu [UI-PUBLIC-0024] | Major | Untested |
| 25 | `UI-PUBLIC-0025` | /announcements [Guest] — Deep-link hash không hợp lệ (#dispatch-abc hoặc #dispatch-99999) không làm crash trang [UI-PUBLIC-0025] | Minor | Untested |
| 26 | `UI-PUBLIC-0026` | /announcements [Member active] — Deep-link hash không hợp lệ (#dispatch-abc hoặc #dispatch-99999) không làm crash trang [UI-PUBLIC-0026] | Minor | Untested |
| 27 | `UI-PUBLIC-0027` | /announcements [Admin] — Deep-link hash không hợp lệ (#dispatch-abc hoặc #dispatch-99999) không làm crash trang [UI-PUBLIC-0027] | Minor | Untested |
| 28 | `UI-PUBLIC-0028` | /announcements [Guest] — Bật/tắt nút Applause (vỗ tay) trên thẻ thông báo cập nhật state applaudedMap [UI-PUBLIC-0028] | Minor | Untested |
| 29 | `UI-PUBLIC-0029` | /announcements [Member active] — Bật/tắt nút Applause (vỗ tay) trên thẻ thông báo cập nhật state applaudedMap [UI-PUBLIC-0029] | Minor | Untested |
| 30 | `UI-PUBLIC-0030` | /announcements [Admin] — Bật/tắt nút Applause (vỗ tay) trên thẻ thông báo cập nhật state applaudedMap [UI-PUBLIC-0030] | Minor | Untested |
| 31 | `UI-PUBLIC-0031` | /announcements [Guest] — Reset bộ lọc khôi phục categoryFilter='ALL', searchQuery='', sortOrder='NEWEST' [UI-PUBLIC-0031] | Major | Untested |
| 32 | `UI-PUBLIC-0032` | /announcements [Member active] — Reset bộ lọc khôi phục categoryFilter='ALL', searchQuery='', sortOrder='NEWEST' [UI-PUBLIC-0032] | Major | Untested |
| 33 | `UI-PUBLIC-0033` | /announcements [Admin] — Reset bộ lọc khôi phục categoryFilter='ALL', searchQuery='', sortOrder='NEWEST' [UI-PUBLIC-0033] | Major | Untested |
| 34 | `UI-PUBLIC-0034` | /announcements [Guest] — Danh sách thông báo rỗng [] ẩn thanh lọc thừa và hiển thị Empty State [UI-PUBLIC-0034] | Major | Untested |
| 35 | `UI-PUBLIC-0035` | /announcements [Member active] — Danh sách thông báo rỗng [] ẩn thanh lọc thừa và hiển thị Empty State [UI-PUBLIC-0035] | Major | Untested |
| 36 | `UI-PUBLIC-0036` | /announcements [Admin] — Danh sách thông báo rỗng [] ẩn thanh lọc thừa và hiển thị Empty State [UI-PUBLIC-0036] | Major | Untested |
| 37 | `UI-PUBLIC-0037` | /announcements [Guest] — Lỗi API GET /api/announcements (503) hiển thị thông báo lỗi kèm nút Retry gọi reload() [UI-PUBLIC-0037] | Critical | Untested |
| 38 | `UI-PUBLIC-0038` | /announcements [Member active] — Lỗi API GET /api/announcements (503) hiển thị thông báo lỗi kèm nút Retry gọi reload() [UI-PUBLIC-0038] | Critical | Untested |
| 39 | `UI-PUBLIC-0039` | /announcements [Admin] — Lỗi API GET /api/announcements (503) hiển thị thông báo lỗi kèm nút Retry gọi reload() [UI-PUBLIC-0039] | Critical | Untested |
| 40 | `UI-PUBLIC-0040` | /announcements [Guest] — Trạng thái Loading hiển thị khung skeleton mượt không gây giật bố cục (CLS) [UI-PUBLIC-0040] | Minor | Untested |
| 41 | `UI-PUBLIC-0041` | /announcements [Member active] — Trạng thái Loading hiển thị khung skeleton mượt không gây giật bố cục (CLS) [UI-PUBLIC-0041] | Minor | Untested |
| 42 | `UI-PUBLIC-0042` | /announcements [Admin] — Trạng thái Loading hiển thị khung skeleton mượt không gây giật bố cục (CLS) [UI-PUBLIC-0042] | Minor | Untested |
| 43 | `UI-PUBLIC-0043` | /announcements [Guest] — Nội dung thông báo chứa chuỗi XSS sentinel (<script>alert(1)</script>) hiển thị văn bản thuần [UI-PUBLIC-0043] | Critical | Untested |
| 44 | `UI-PUBLIC-0044` | /announcements [Member active] — Nội dung thông báo chứa chuỗi XSS sentinel (<script>alert(1)</script>) hiển thị văn bản thuần [UI-PUBLIC-0044] | Critical | Untested |
| 45 | `UI-PUBLIC-0045` | /announcements [Admin] — Nội dung thông báo chứa chuỗi XSS sentinel (<script>alert(1)</script>) hiển thị văn bản thuần [UI-PUBLIC-0045] | Critical | Untested |
| 46 | `UI-PUBLIC-0046` | /announcements [Guest] — Thông báo có tiêu đề và nội dung dài 2000 ký tự Unicode tự ngắt dòng an toàn [UI-PUBLIC-0046] | Minor | Untested |
| 47 | `UI-PUBLIC-0047` | /announcements [Member active] — Thông báo có tiêu đề và nội dung dài 2000 ký tự Unicode tự ngắt dòng an toàn [UI-PUBLIC-0047] | Minor | Untested |
| 48 | `UI-PUBLIC-0048` | /announcements [Admin] — Thông báo có tiêu đề và nội dung dài 2000 ký tự Unicode tự ngắt dòng an toàn [UI-PUBLIC-0048] | Minor | Untested |
| 49 | `UI-PUBLIC-0049` | /announcements [Guest] — Trường publishedAt null hoặc sai định dạng không gây NaN ở latestYear [UI-PUBLIC-0049] | Minor | Untested |
| 50 | `UI-PUBLIC-0050` | /announcements [Member active] — Trường publishedAt null hoặc sai định dạng không gây NaN ở latestYear [UI-PUBLIC-0050] | Minor | Untested |
| 51 | `UI-PUBLIC-0051` | /announcements [Admin] — Trường publishedAt null hoặc sai định dạng không gây NaN ở latestYear [UI-PUBLIC-0051] | Minor | Untested |
| 52 | `UI-PUBLIC-0052` | /announcements [Guest] — Điều hướng hoàn toàn bằng bàn phím (Tab/Enter/Escape) mở và đóng Citation Modal [UI-PUBLIC-0052] | Major | Untested |
| 53 | `UI-PUBLIC-0053` | /announcements [Member active] — Điều hướng hoàn toàn bằng bàn phím (Tab/Enter/Escape) mở và đóng Citation Modal [UI-PUBLIC-0053] | Major | Untested |
| 54 | `UI-PUBLIC-0054` | /announcements [Admin] — Điều hướng hoàn toàn bằng bàn phím (Tab/Enter/Escape) mở và đóng Citation Modal [UI-PUBLIC-0054] | Major | Untested |
| 55 | `UI-PUBLIC-0055` | /announcements [Guest] — Responsive trang /announcements ở khung nhìn 360px / 768px / 1280px [UI-PUBLIC-0055] | Major | Untested |
| 56 | `UI-PUBLIC-0056` | /announcements [Member active] — Responsive trang /announcements ở khung nhìn 360px / 768px / 1280px [UI-PUBLIC-0056] | Major | Untested |
| 57 | `UI-PUBLIC-0057` | /announcements [Admin] — Responsive trang /announcements ở khung nhìn 360px / 768px / 1280px [UI-PUBLIC-0057] | Major | Untested |
| 58 | `UI-PUBLIC-0058` | /announcements [Guest] — Tìm kiếm từ khóa không khớp bản ghi nào hiển thị Empty State kèm nút Reset Filters [UI-PUBLIC-0058] | Major | Untested |
| 59 | `UI-PUBLIC-0059` | /announcements [Member active] — Tìm kiếm từ khóa không khớp bản ghi nào hiển thị Empty State kèm nút Reset Filters [UI-PUBLIC-0059] | Major | Untested |
| 60 | `UI-PUBLIC-0060` | /announcements [Admin] — Tìm kiếm từ khóa không khớp bản ghi nào hiển thị Empty State kèm nút Reset Filters [UI-PUBLIC-0060] | Major | Untested |
| 61 | `UI-PUBLIC-0061` | /faqs [Guest] — Tải danh sách FAQ (GET /api/faqs) mở sẵn câu hỏi đầu tiên (openIndex=0) [UI-PUBLIC-0061] | Critical | Untested |
| 62 | `UI-PUBLIC-0062` | /faqs [Member active] — Tải danh sách FAQ (GET /api/faqs) mở sẵn câu hỏi đầu tiên (openIndex=0) [UI-PUBLIC-0062] | Critical | Untested |
| 63 | `UI-PUBLIC-0063` | /faqs [Admin] — Tải danh sách FAQ (GET /api/faqs) mở sẵn câu hỏi đầu tiên (openIndex=0) [UI-PUBLIC-0063] | Critical | Untested |
| 64 | `UI-PUBLIC-0064` | /faqs [Guest] — Click vào câu hỏi đang đóng mở rộng nội dung và tự thu gọn câu hỏi trước đó (single-open accordion) [UI-PUBLIC-0064] | Major | Untested |
| 65 | `UI-PUBLIC-0065` | /faqs [Member active] — Click vào câu hỏi đang đóng mở rộng nội dung và tự thu gọn câu hỏi trước đó (single-open accordion) [UI-PUBLIC-0065] | Major | Untested |
| 66 | `UI-PUBLIC-0066` | /faqs [Admin] — Click vào câu hỏi đang đóng mở rộng nội dung và tự thu gọn câu hỏi trước đó (single-open accordion) [UI-PUBLIC-0066] | Major | Untested |
| 67 | `UI-PUBLIC-0067` | /faqs [Guest] — Click lại vào chính câu hỏi đang mở để thu gọn toàn bộ (openIndex=-1) [UI-PUBLIC-0067] | Major | Untested |
| 68 | `UI-PUBLIC-0068` | /faqs [Member active] — Click lại vào chính câu hỏi đang mở để thu gọn toàn bộ (openIndex=-1) [UI-PUBLIC-0068] | Major | Untested |
| 69 | `UI-PUBLIC-0069` | /faqs [Admin] — Click lại vào chính câu hỏi đang mở để thu gọn toàn bộ (openIndex=-1) [UI-PUBLIC-0069] | Major | Untested |
| 70 | `UI-PUBLIC-0070` | /faqs [Guest] — Chọn Quick Topic Chip 'Subscription' tự điền searchQuery='Subscription' và lọc danh sách [UI-PUBLIC-0070] | Major | Untested |
| 71 | `UI-PUBLIC-0071` | /faqs [Member active] — Chọn Quick Topic Chip 'Subscription' tự điền searchQuery='Subscription' và lọc danh sách [UI-PUBLIC-0071] | Major | Untested |
| 72 | `UI-PUBLIC-0072` | /faqs [Admin] — Chọn Quick Topic Chip 'Subscription' tự điền searchQuery='Subscription' và lọc danh sách [UI-PUBLIC-0072] | Major | Untested |
| 73 | `UI-PUBLIC-0073` | /faqs [Guest] — Chuyển qua các chip 'Contest', 'Recipe', 'Masterclass' rồi quay về 'All Inquiries' [UI-PUBLIC-0073] | Major | Untested |
| 74 | `UI-PUBLIC-0074` | /faqs [Member active] — Chuyển qua các chip 'Contest', 'Recipe', 'Masterclass' rồi quay về 'All Inquiries' [UI-PUBLIC-0074] | Major | Untested |
| 75 | `UI-PUBLIC-0075` | /faqs [Admin] — Chuyển qua các chip 'Contest', 'Recipe', 'Masterclass' rồi quay về 'All Inquiries' [UI-PUBLIC-0075] | Major | Untested |
| 76 | `UI-PUBLIC-0076` | /faqs [Guest] — Tìm kiếm tự do không phân biệt hoa thường trên cả question và answer [UI-PUBLIC-0076] | Major | Untested |
| 77 | `UI-PUBLIC-0077` | /faqs [Member active] — Tìm kiếm tự do không phân biệt hoa thường trên cả question và answer [UI-PUBLIC-0077] | Major | Untested |
| 78 | `UI-PUBLIC-0078` | /faqs [Admin] — Tìm kiếm tự do không phân biệt hoa thường trên cả question và answer [UI-PUBLIC-0078] | Major | Untested |
| 79 | `UI-PUBLIC-0079` | /faqs [Guest] — Tìm kiếm từ khóa không có kết quả hiển thị 'No matching questions found' [UI-PUBLIC-0079] | Major | Untested |
| 80 | `UI-PUBLIC-0080` | /faqs [Member active] — Tìm kiếm từ khóa không có kết quả hiển thị 'No matching questions found' [UI-PUBLIC-0080] | Major | Untested |
| 81 | `UI-PUBLIC-0081` | /faqs [Admin] — Tìm kiếm từ khóa không có kết quả hiển thị 'No matching questions found' [UI-PUBLIC-0081] | Major | Untested |
| 82 | `UI-PUBLIC-0082` | /faqs [Guest] — API GET /api/faqs trả mảng rỗng [] hiển thị trạng thái trống an toàn [UI-PUBLIC-0082] | Major | Untested |
| 83 | `UI-PUBLIC-0083` | /faqs [Member active] — API GET /api/faqs trả mảng rỗng [] hiển thị trạng thái trống an toàn [UI-PUBLIC-0083] | Major | Untested |
| 84 | `UI-PUBLIC-0084` | /faqs [Admin] — API GET /api/faqs trả mảng rỗng [] hiển thị trạng thái trống an toàn [UI-PUBLIC-0084] | Major | Untested |
| 85 | `UI-PUBLIC-0085` | /faqs [Guest] — Lỗi API GET /api/faqs (503) hiển thị alert-danger 'Unable to load FAQs at this time.' [UI-PUBLIC-0085] | Critical | Untested |
| 86 | `UI-PUBLIC-0086` | /faqs [Member active] — Lỗi API GET /api/faqs (503) hiển thị alert-danger 'Unable to load FAQs at this time.' [UI-PUBLIC-0086] | Critical | Untested |
| 87 | `UI-PUBLIC-0087` | /faqs [Admin] — Lỗi API GET /api/faqs (503) hiển thị alert-danger 'Unable to load FAQs at this time.' [UI-PUBLIC-0087] | Critical | Untested |
| 88 | `UI-PUBLIC-0088` | /faqs [Guest] — Trạng thái Loading hiển thị 4 khung skeleton kèm role='status' aria-label='Loading FAQs' [UI-PUBLIC-0088] | Minor | Untested |
| 89 | `UI-PUBLIC-0089` | /faqs [Member active] — Trạng thái Loading hiển thị 4 khung skeleton kèm role='status' aria-label='Loading FAQs' [UI-PUBLIC-0089] | Minor | Untested |
| 90 | `UI-PUBLIC-0090` | /faqs [Admin] — Trạng thái Loading hiển thị 4 khung skeleton kèm role='status' aria-label='Loading FAQs' [UI-PUBLIC-0090] | Minor | Untested |
| 91 | `UI-PUBLIC-0091` | /faqs [Guest] — Kiểm toán Accessibility: kiểm tra thuộc tính aria-expanded / aria-controls trên nút accordion FAQ [UI-PUBLIC-0091] | Major | Untested |
| 92 | `UI-PUBLIC-0092` | /faqs [Member active] — Kiểm toán Accessibility: kiểm tra thuộc tính aria-expanded / aria-controls trên nút accordion FAQ [UI-PUBLIC-0092] | Major | Untested |
| 93 | `UI-PUBLIC-0093` | /faqs [Admin] — Kiểm toán Accessibility: kiểm tra thuộc tính aria-expanded / aria-controls trên nút accordion FAQ [UI-PUBLIC-0093] | Major | Untested |
| 94 | `UI-PUBLIC-0094` | /faqs [Guest] — Điều hướng và đóng/mở từng mục FAQ hoàn toàn bằng bàn phím (Tab + Enter/Space) [UI-PUBLIC-0094] | Major | Untested |
| 95 | `UI-PUBLIC-0095` | /faqs [Member active] — Điều hướng và đóng/mở từng mục FAQ hoàn toàn bằng bàn phím (Tab + Enter/Space) [UI-PUBLIC-0095] | Major | Untested |
| 96 | `UI-PUBLIC-0096` | /faqs [Admin] — Điều hướng và đóng/mở từng mục FAQ hoàn toàn bằng bàn phím (Tab + Enter/Space) [UI-PUBLIC-0096] | Major | Untested |
| 97 | `UI-PUBLIC-0097` | /faqs [Guest] — Nội dung FAQ chứa chuỗi XSS sentinel (<img src=x onerror=alert(1)>) hiển thị văn bản an toàn [UI-PUBLIC-0097] | Critical | Untested |
| 98 | `UI-PUBLIC-0098` | /faqs [Member active] — Nội dung FAQ chứa chuỗi XSS sentinel (<img src=x onerror=alert(1)>) hiển thị văn bản an toàn [UI-PUBLIC-0098] | Critical | Untested |
| 99 | `UI-PUBLIC-0099` | /faqs [Admin] — Nội dung FAQ chứa chuỗi XSS sentinel (<img src=x onerror=alert(1)>) hiển thị văn bản an toàn [UI-PUBLIC-0099] | Critical | Untested |
| 100 | `UI-PUBLIC-0100` | /faqs [Guest] — Nội dung FAQ tiếng Việt có dấu / câu trả lời dài 1500 ký tự hiển thị trọn vẹn [UI-PUBLIC-0100] | Minor | Untested |
| 101 | `UI-PUBLIC-0101` | /faqs [Member active] — Nội dung FAQ tiếng Việt có dấu / câu trả lời dài 1500 ký tự hiển thị trọn vẹn [UI-PUBLIC-0101] | Minor | Untested |
| 102 | `UI-PUBLIC-0102` | /faqs [Admin] — Nội dung FAQ tiếng Việt có dấu / câu trả lời dài 1500 ký tự hiển thị trọn vẹn [UI-PUBLIC-0102] | Minor | Untested |
| 103 | `UI-PUBLIC-0103` | /faqs [Guest] — Liên kết CTA cuối trang FAQ dẫn sang /feedback hoặc /register hoạt động đúng ngữ cảnh [UI-PUBLIC-0103] | Minor | Untested |
| 104 | `UI-PUBLIC-0104` | /faqs [Member active] — Liên kết CTA cuối trang FAQ dẫn sang /feedback hoặc /register hoạt động đúng ngữ cảnh [UI-PUBLIC-0104] | Minor | Untested |
| 105 | `UI-PUBLIC-0105` | /faqs [Admin] — Liên kết CTA cuối trang FAQ dẫn sang /feedback hoặc /register hoạt động đúng ngữ cảnh [UI-PUBLIC-0105] | Minor | Untested |
| 106 | `UI-PUBLIC-0106` | /faqs [Guest] — Kiểm toán state openIndex khi người dùng mở câu #5 rồi gõ tìm kiếm chỉ còn 2 kết quả [UI-PUBLIC-0106] | Minor | Untested |
| 107 | `UI-PUBLIC-0107` | /faqs [Member active] — Kiểm toán state openIndex khi người dùng mở câu #5 rồi gõ tìm kiếm chỉ còn 2 kết quả [UI-PUBLIC-0107] | Minor | Untested |
| 108 | `UI-PUBLIC-0108` | /faqs [Admin] — Kiểm toán state openIndex khi người dùng mở câu #5 rồi gõ tìm kiếm chỉ còn 2 kết quả [UI-PUBLIC-0108] | Minor | Untested |
| 109 | `UI-PUBLIC-0109` | /faqs [Guest] — Xóa trắng ô tìm kiếm FAQ khôi phục ngay lập tức đủ 7 câu hỏi gốc [UI-PUBLIC-0109] | Minor | Untested |
| 110 | `UI-PUBLIC-0110` | /faqs [Member active] — Xóa trắng ô tìm kiếm FAQ khôi phục ngay lập tức đủ 7 câu hỏi gốc [UI-PUBLIC-0110] | Minor | Untested |
| 111 | `UI-PUBLIC-0111` | /faqs [Admin] — Xóa trắng ô tìm kiếm FAQ khôi phục ngay lập tức đủ 7 câu hỏi gốc [UI-PUBLIC-0111] | Minor | Untested |
| 112 | `UI-PUBLIC-0112` | /faqs [Guest] — Responsive trang /faqs trên Mobile 360px / Tablet 768px / Desktop 1280px [UI-PUBLIC-0112] | Major | Untested |
| 113 | `UI-PUBLIC-0113` | /faqs [Member active] — Responsive trang /faqs trên Mobile 360px / Tablet 768px / Desktop 1280px [UI-PUBLIC-0113] | Major | Untested |
| 114 | `UI-PUBLIC-0114` | /faqs [Admin] — Responsive trang /faqs trên Mobile 360px / Tablet 768px / Desktop 1280px [UI-PUBLIC-0114] | Major | Untested |
| 115 | `UI-PUBLIC-0115` | /faqs [Guest] — Đối chiếu đủ 7 chủ đề FAQ cốt lõi theo SRS (đăng ký, mức phí $10/$100, nội dung free/paid, thi nấu ăn, liên hệ) [UI-PUBLIC-0115] | Major | Untested |
| 116 | `UI-PUBLIC-0116` | /faqs [Member active] — Đối chiếu đủ 7 chủ đề FAQ cốt lõi theo SRS (đăng ký, mức phí $10/$100, nội dung free/paid, thi nấu ăn, liên hệ) [UI-PUBLIC-0116] | Major | Untested |
| 117 | `UI-PUBLIC-0117` | /faqs [Admin] — Đối chiếu đủ 7 chủ đề FAQ cốt lõi theo SRS (đăng ký, mức phí $10/$100, nội dung free/paid, thi nấu ăn, liên hệ) [UI-PUBLIC-0117] | Major | Untested |
| 118 | `UI-PUBLIC-0118` | /faqs [Guest] — Unmount FaqPage khi request GET /api/faqs chưa hoàn tất (isMounted=false) không gây cảnh báo React [UI-PUBLIC-0118] | Minor | Untested |
| 119 | `UI-PUBLIC-0119` | /faqs [Member active] — Unmount FaqPage khi request GET /api/faqs chưa hoàn tất (isMounted=false) không gây cảnh báo React [UI-PUBLIC-0119] | Minor | Untested |
| 120 | `UI-PUBLIC-0120` | /faqs [Admin] — Unmount FaqPage khi request GET /api/faqs chưa hoàn tất (isMounted=false) không gây cảnh báo React [UI-PUBLIC-0120] | Minor | Untested |
| 121 | `UI-PUBLIC-0121` | Public UI [Guest] — Gửi góp ý website thành công trên /feedback (POST /api/feedbacks -> 201) [UI-PUBLIC-0121] | Critical | Untested |
| 122 | `UI-PUBLIC-0122` | Public UI [Member active] — Gửi góp ý website thành công trên /feedback (POST /api/feedbacks -> 201) [UI-PUBLIC-0122] | Critical | Untested |
| 123 | `UI-PUBLIC-0123` | Public UI [Admin] — Gửi góp ý website thành công trên /feedback (POST /api/feedbacks -> 201) [UI-PUBLIC-0123] | Critical | Untested |
| 124 | `UI-PUBLIC-0124` | Public UI [Guest] — Hiển thị vùng định danh người gửi trên /feedback theo trạng thái đăng nhập [UI-PUBLIC-0124] | Critical | Untested |
| 125 | `UI-PUBLIC-0125` | Public UI [Member active] — Hiển thị vùng định danh người gửi trên /feedback theo trạng thái đăng nhập [UI-PUBLIC-0125] | Critical | Untested |
| 126 | `UI-PUBLIC-0126` | Public UI [Admin] — Hiển thị vùng định danh người gửi trên /feedback theo trạng thái đăng nhập [UI-PUBLIC-0126] | Critical | Untested |
| 127 | `UI-PUBLIC-0127` | Public UI [Guest] — Validation /feedback: chặn gửi khi nội dung góp ý trống hoặc toàn khoảng trắng [UI-PUBLIC-0127] | Critical | Untested |
| 128 | `UI-PUBLIC-0128` | Public UI [Member active] — Validation /feedback: chặn gửi khi nội dung góp ý trống hoặc toàn khoảng trắng [UI-PUBLIC-0128] | Critical | Untested |
| 129 | `UI-PUBLIC-0129` | Public UI [Admin] — Validation /feedback: chặn gửi khi nội dung góp ý trống hoặc toàn khoảng trắng [UI-PUBLIC-0129] | Critical | Untested |
| 130 | `UI-PUBLIC-0130` | Public UI [Guest] — Kiểm tra ràng buộc trường Tên người gửi (senderName) khi gửi góp ý trên /feedback [UI-PUBLIC-0130] | Critical | Untested |
| 131 | `UI-PUBLIC-0131` | Public UI [Member active] — Kiểm tra ràng buộc trường Tên người gửi (senderName) khi gửi góp ý trên /feedback [UI-PUBLIC-0131] | Critical | Untested |
| 132 | `UI-PUBLIC-0132` | Public UI [Admin] — Kiểm tra ràng buộc trường Tên người gửi (senderName) khi gửi góp ý trên /feedback [UI-PUBLIC-0132] | Critical | Untested |
| 133 | `UI-PUBLIC-0133` | Public UI [Guest] — Kiểm tra ràng buộc trường Email người gửi (senderEmail) khi gửi góp ý trên /feedback [UI-PUBLIC-0133] | Critical | Untested |
| 134 | `UI-PUBLIC-0134` | Public UI [Member active] — Kiểm tra ràng buộc trường Email người gửi (senderEmail) khi gửi góp ý trên /feedback [UI-PUBLIC-0134] | Critical | Untested |
| 135 | `UI-PUBLIC-0135` | Public UI [Admin] — Kiểm tra ràng buộc trường Email người gửi (senderEmail) khi gửi góp ý trên /feedback [UI-PUBLIC-0135] | Critical | Untested |
| 136 | `UI-PUBLIC-0136` | Public UI [Guest] — Kiểm toán Accessibility FeedbackPage: liên kết <label htmlFor> với input/textarea đang hiển thị [UI-PUBLIC-0136] | Major | Untested |
| 137 | `UI-PUBLIC-0137` | Public UI [Member active] — Kiểm toán Accessibility FeedbackPage: liên kết <label htmlFor> với input/textarea đang hiển thị [UI-PUBLIC-0137] | Major | Untested |
| 138 | `UI-PUBLIC-0138` | Public UI [Admin] — Kiểm toán Accessibility FeedbackPage: liên kết <label htmlFor> với input/textarea đang hiển thị [UI-PUBLIC-0138] | Major | Untested |
| 139 | `UI-PUBLIC-0139` | Public UI [Guest] — Lỗi API POST /api/feedbacks trả 400 (kèm errors[0]) hoặc 500 hiển thị đúng thông báo lỗi [UI-PUBLIC-0139] | Major | Untested |
| 140 | `UI-PUBLIC-0140` | Public UI [Member active] — Lỗi API POST /api/feedbacks trả 400 (kèm errors[0]) hoặc 500 hiển thị đúng thông báo lỗi [UI-PUBLIC-0140] | Major | Untested |
| 141 | `UI-PUBLIC-0141` | Public UI [Admin] — Lỗi API POST /api/feedbacks trả 400 (kèm errors[0]) hoặc 500 hiển thị đúng thông báo lỗi [UI-PUBLIC-0141] | Major | Untested |
| 142 | `UI-PUBLIC-0142` | Public UI [Guest] — Chống bấm đúp nút Submit Feedback khi submitting=true [UI-PUBLIC-0142] | Critical | Untested |
| 143 | `UI-PUBLIC-0143` | Public UI [Member active] — Chống bấm đúp nút Submit Feedback khi submitting=true [UI-PUBLIC-0143] | Critical | Untested |
| 144 | `UI-PUBLIC-0144` | Public UI [Admin] — Chống bấm đúp nút Submit Feedback khi submitting=true [UI-PUBLIC-0144] | Critical | Untested |
| 145 | `UI-PUBLIC-0145` | Public UI [Guest] — Gửi nội dung góp ý chứa chuỗi XSS sentinel (<script>alert(1)</script>) an toàn [UI-PUBLIC-0145] | Critical | Untested |
| 146 | `UI-PUBLIC-0146` | Public UI [Member active] — Gửi nội dung góp ý chứa chuỗi XSS sentinel (<script>alert(1)</script>) an toàn [UI-PUBLIC-0146] | Critical | Untested |
| 147 | `UI-PUBLIC-0147` | Public UI [Admin] — Gửi nội dung góp ý chứa chuỗi XSS sentinel (<script>alert(1)</script>) an toàn [UI-PUBLIC-0147] | Critical | Untested |
| 148 | `UI-PUBLIC-0148` | Public UI [Guest] — Gửi nội dung góp ý dài 3000 ký tự tiếng Việt có dấu và nhiều dòng [UI-PUBLIC-0148] | Minor | Untested |
| 149 | `UI-PUBLIC-0149` | Public UI [Member active] — Gửi nội dung góp ý dài 3000 ký tự tiếng Việt có dấu và nhiều dòng [UI-PUBLIC-0149] | Minor | Untested |
| 150 | `UI-PUBLIC-0150` | Public UI [Admin] — Gửi nội dung góp ý dài 3000 ký tự tiếng Việt có dấu và nhiều dòng [UI-PUBLIC-0150] | Minor | Untested |
| 151 | `UI-PUBLIC-0151` | Public UI [Guest] — Trang chủ (/) render đầy đủ 7 section (HomeHero, Prologue, Repertoire, Pillars, RecipeShelf, Membership, Academy) [UI-PUBLIC-0151] | Critical | Untested |
| 152 | `UI-PUBLIC-0152` | Public UI [Member active] — Trang chủ (/) render đầy đủ 7 section (HomeHero, Prologue, Repertoire, Pillars, RecipeShelf, Membership, Academy) [UI-PUBLIC-0152] | Critical | Untested |
| 153 | `UI-PUBLIC-0153` | Public UI [Admin] — Trang chủ (/) render đầy đủ 7 section (HomeHero, Prologue, Repertoire, Pillars, RecipeShelf, Membership, Academy) [UI-PUBLIC-0153] | Critical | Untested |
| 154 | `UI-PUBLIC-0154` | Public UI [Guest] — Trang chủ (/) khi API công thức nổi bật lỗi 500 vẫn giữ nguyên bố cục tĩnh và fallback an toàn [UI-PUBLIC-0154] | Major | Untested |
| 155 | `UI-PUBLIC-0155` | Public UI [Member active] — Trang chủ (/) khi API công thức nổi bật lỗi 500 vẫn giữ nguyên bố cục tĩnh và fallback an toàn [UI-PUBLIC-0155] | Major | Untested |
| 156 | `UI-PUBLIC-0156` | Public UI [Admin] — Trang chủ (/) khi API công thức nổi bật lỗi 500 vẫn giữ nguyên bố cục tĩnh và fallback an toàn [UI-PUBLIC-0156] | Major | Untested |
| 157 | `UI-PUBLIC-0157` | Public UI [Guest] — Truy cập đường dẫn không tồn tại (/duong-dan-la-123) render NotFoundPage (404) [UI-PUBLIC-0157] | Major | Untested |
| 158 | `UI-PUBLIC-0158` | Public UI [Member active] — Truy cập đường dẫn không tồn tại (/duong-dan-la-123) render NotFoundPage (404) [UI-PUBLIC-0158] | Major | Untested |
| 159 | `UI-PUBLIC-0159` | Public UI [Admin] — Truy cập đường dẫn không tồn tại (/duong-dan-la-123) render NotFoundPage (404) [UI-PUBLIC-0159] | Major | Untested |
| 160 | `UI-PUBLIC-0160` | Public UI [Guest] — Kiểm tra phân quyền ProtectedRoute khi điều hướng trực tiếp tới /admin [UI-PUBLIC-0160] | Critical | Untested |
| 161 | `UI-PUBLIC-0161` | Public UI [Member active] — Kiểm tra phân quyền ProtectedRoute khi điều hướng trực tiếp tới /admin [UI-PUBLIC-0161] | Critical | Untested |
| 162 | `UI-PUBLIC-0162` | Public UI [Admin] — Kiểm tra phân quyền ProtectedRoute khi điều hướng trực tiếp tới /admin [UI-PUBLIC-0162] | Critical | Untested |
| 163 | `UI-PUBLIC-0163` | Public UI [Guest] — ScrollToTop tự động cuộn về đầu trang (0, 0) khi chuyển route SPA (/ -> /faqs -> /feedback) [UI-PUBLIC-0163] | Minor | Untested |
| 164 | `UI-PUBLIC-0164` | Public UI [Member active] — ScrollToTop tự động cuộn về đầu trang (0, 0) khi chuyển route SPA (/ -> /faqs -> /feedback) [UI-PUBLIC-0164] | Minor | Untested |
| 165 | `UI-PUBLIC-0165` | Public UI [Admin] — ScrollToTop tự động cuộn về đầu trang (0, 0) khi chuyển route SPA (/ -> /faqs -> /feedback) [UI-PUBLIC-0165] | Minor | Untested |
| 166 | `UI-PUBLIC-0166` | Public UI [Guest] — Footer hiển thị đầy đủ liên kết điều hướng nội bộ và bản quyền trên mọi trang công khai [UI-PUBLIC-0166] | Minor | Untested |
| 167 | `UI-PUBLIC-0167` | Public UI [Member active] — Footer hiển thị đầy đủ liên kết điều hướng nội bộ và bản quyền trên mọi trang công khai [UI-PUBLIC-0167] | Minor | Untested |
| 168 | `UI-PUBLIC-0168` | Public UI [Admin] — Footer hiển thị đầy đủ liên kết điều hướng nội bộ và bản quyền trên mọi trang công khai [UI-PUBLIC-0168] | Minor | Untested |
| 169 | `UI-PUBLIC-0169` | Public UI [Guest] — React.lazy + Suspense fallback 'Loading page…' (role='status') khi tải trang lần đầu [UI-PUBLIC-0169] | Minor | Untested |
| 170 | `UI-PUBLIC-0170` | Public UI [Member active] — React.lazy + Suspense fallback 'Loading page…' (role='status') khi tải trang lần đầu [UI-PUBLIC-0170] | Minor | Untested |
| 171 | `UI-PUBLIC-0171` | Public UI [Admin] — React.lazy + Suspense fallback 'Loading page…' (role='status') khi tải trang lần đầu [UI-PUBLIC-0171] | Minor | Untested |
| 172 | `UI-PUBLIC-0172` | Public UI [Guest] — Banner thành công 'Feedback Received!' tự xóa ngay khi người dùng gửi lượt góp ý tiếp theo [UI-PUBLIC-0172] | Minor | Untested |
| 173 | `UI-PUBLIC-0173` | Public UI [Member active] — Banner thành công 'Feedback Received!' tự xóa ngay khi người dùng gửi lượt góp ý tiếp theo [UI-PUBLIC-0173] | Minor | Untested |
| 174 | `UI-PUBLIC-0174` | Public UI [Admin] — Banner thành công 'Feedback Received!' tự xóa ngay khi người dùng gửi lượt góp ý tiếp theo [UI-PUBLIC-0174] | Minor | Untested |
| 175 | `UI-PUBLIC-0175` | Public UI [Guest] — Responsive trang /feedback và trang chủ / trên Mobile 360px / Tablet 768px / Desktop 1280px [UI-PUBLIC-0175] | Major | Untested |
| 176 | `UI-PUBLIC-0176` | Public UI [Member active] — Responsive trang /feedback và trang chủ / trên Mobile 360px / Tablet 768px / Desktop 1280px [UI-PUBLIC-0176] | Major | Untested |
| 177 | `UI-PUBLIC-0177` | Public UI [Admin] — Responsive trang /feedback và trang chủ / trên Mobile 360px / Tablet 768px / Desktop 1280px [UI-PUBLIC-0177] | Major | Untested |
| 178 | `UI-PUBLIC-0178` | Public UI [Guest] — Kiểm tra an toàn liên kết ngoài (target='_blank' luôn đi kèm rel='noopener noreferrer') [UI-PUBLIC-0178] | Major | Untested |
| 179 | `UI-PUBLIC-0179` | Public UI [Member active] — Kiểm tra an toàn liên kết ngoài (target='_blank' luôn đi kèm rel='noopener noreferrer') [UI-PUBLIC-0179] | Major | Untested |
| 180 | `UI-PUBLIC-0180` | Public UI [Admin] — Kiểm tra an toàn liên kết ngoài (target='_blank' luôn đi kèm rel='noopener noreferrer') [UI-PUBLIC-0180] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. UI-PUBLIC-0001 — /announcements [Guest] — Tải danh sách thông báo công khai (GET /api/announcements) hiển thị SpotlightBar và mặc định NEWEST [UI-PUBLIC-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0001 |
| 3 | **Tên kiểm thử** | /announcements [Guest] — Tải danh sách thông báo công khai (GET /api/announcements) hiển thị SpotlightBar và mặc định NEWEST [UI-PUBLIC-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Guest: Tải danh sách thông báo công khai (GET /api/announcements) hiển thị SpotlightBar và mặc định NEWEST. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Tải danh sách thông báo công khai (GET /api/announcements) hiển thị SpotlightBar và mặc định NEWEST (3 thông báo (2 winners, 1 news)).<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Guest'; isAuthenticated=False; 3 thông báo (2 winners, 1 news) |
| 8 | **Kết quả mong đợi** | SpotlightBar hiển thị đúng honoreesCount=2, totalCount=3 và latestWinner mới nhất. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 2. UI-PUBLIC-0002 — /announcements [Member active] — Tải danh sách thông báo công khai (GET /api/announcements) hiển thị SpotlightBar và mặc định NEWEST [UI-PUBLIC-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0002 |
| 3 | **Tên kiểm thử** | /announcements [Member active] — Tải danh sách thông báo công khai (GET /api/announcements) hiển thị SpotlightBar và mặc định NEWEST [UI-PUBLIC-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Member active: Tải danh sách thông báo công khai (GET /api/announcements) hiển thị SpotlightBar và mặc định NEWEST. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Tải danh sách thông báo công khai (GET /api/announcements) hiển thị SpotlightBar và mặc định NEWEST (3 thông báo (2 winners, 1 news)).<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Member active'; isAuthenticated=True; 3 thông báo (2 winners, 1 news) |
| 8 | **Kết quả mong đợi** | SpotlightBar hiển thị đúng honoreesCount=2, totalCount=3 và latestWinner mới nhất. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 3. UI-PUBLIC-0003 — /announcements [Admin] — Tải danh sách thông báo công khai (GET /api/announcements) hiển thị SpotlightBar và mặc định NEWEST [UI-PUBLIC-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0003 |
| 3 | **Tên kiểm thử** | /announcements [Admin] — Tải danh sách thông báo công khai (GET /api/announcements) hiển thị SpotlightBar và mặc định NEWEST [UI-PUBLIC-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Admin: Tải danh sách thông báo công khai (GET /api/announcements) hiển thị SpotlightBar và mặc định NEWEST. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Tải danh sách thông báo công khai (GET /api/announcements) hiển thị SpotlightBar và mặc định NEWEST (3 thông báo (2 winners, 1 news)).<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Admin'; isAuthenticated=True; 3 thông báo (2 winners, 1 news) |
| 8 | **Kết quả mong đợi** | SpotlightBar hiển thị đúng honoreesCount=2, totalCount=3 và latestWinner mới nhất. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 4. UI-PUBLIC-0004 — /announcements [Guest] — Lọc danh mục WINNERS chỉ hiện thông báo vinh danh có winnerName [UI-PUBLIC-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0004 |
| 3 | **Tên kiểm thử** | /announcements [Guest] — Lọc danh mục WINNERS chỉ hiện thông báo vinh danh có winnerName [UI-PUBLIC-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Guest: Lọc danh mục WINNERS chỉ hiện thông báo vinh danh có winnerName. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Lọc danh mục WINNERS chỉ hiện thông báo vinh danh có winnerName (categoryFilter='WINNERS').<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Guest'; isAuthenticated=False; categoryFilter='WINNERS' |
| 8 | **Kết quả mong đợi** | Chỉ hiển thị các bản tin công bố người thắng cuộc, ẩn tin tức chung. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 5. UI-PUBLIC-0005 — /announcements [Member active] — Lọc danh mục WINNERS chỉ hiện thông báo vinh danh có winnerName [UI-PUBLIC-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0005 |
| 3 | **Tên kiểm thử** | /announcements [Member active] — Lọc danh mục WINNERS chỉ hiện thông báo vinh danh có winnerName [UI-PUBLIC-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Member active: Lọc danh mục WINNERS chỉ hiện thông báo vinh danh có winnerName. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Lọc danh mục WINNERS chỉ hiện thông báo vinh danh có winnerName (categoryFilter='WINNERS').<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Member active'; isAuthenticated=True; categoryFilter='WINNERS' |
| 8 | **Kết quả mong đợi** | Chỉ hiển thị các bản tin công bố người thắng cuộc, ẩn tin tức chung. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 6. UI-PUBLIC-0006 — /announcements [Admin] — Lọc danh mục WINNERS chỉ hiện thông báo vinh danh có winnerName [UI-PUBLIC-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0006 |
| 3 | **Tên kiểm thử** | /announcements [Admin] — Lọc danh mục WINNERS chỉ hiện thông báo vinh danh có winnerName [UI-PUBLIC-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Admin: Lọc danh mục WINNERS chỉ hiện thông báo vinh danh có winnerName. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Lọc danh mục WINNERS chỉ hiện thông báo vinh danh có winnerName (categoryFilter='WINNERS').<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Admin'; isAuthenticated=True; categoryFilter='WINNERS' |
| 8 | **Kết quả mong đợi** | Chỉ hiển thị các bản tin công bố người thắng cuộc, ẩn tin tức chung. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 7. UI-PUBLIC-0007 — /announcements [Guest] — Lọc danh mục NEWS chỉ hiện tin tức chung không gắn winnerName [UI-PUBLIC-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0007 |
| 3 | **Tên kiểm thử** | /announcements [Guest] — Lọc danh mục NEWS chỉ hiện tin tức chung không gắn winnerName [UI-PUBLIC-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Guest: Lọc danh mục NEWS chỉ hiện tin tức chung không gắn winnerName. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Lọc danh mục NEWS chỉ hiện tin tức chung không gắn winnerName (categoryFilter='NEWS').<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Guest'; isAuthenticated=False; categoryFilter='NEWS' |
| 8 | **Kết quả mong đợi** | Chỉ hiển thị thông báo tin tức/sự kiện chung. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 8. UI-PUBLIC-0008 — /announcements [Member active] — Lọc danh mục NEWS chỉ hiện tin tức chung không gắn winnerName [UI-PUBLIC-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0008 |
| 3 | **Tên kiểm thử** | /announcements [Member active] — Lọc danh mục NEWS chỉ hiện tin tức chung không gắn winnerName [UI-PUBLIC-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Member active: Lọc danh mục NEWS chỉ hiện tin tức chung không gắn winnerName. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Lọc danh mục NEWS chỉ hiện tin tức chung không gắn winnerName (categoryFilter='NEWS').<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Member active'; isAuthenticated=True; categoryFilter='NEWS' |
| 8 | **Kết quả mong đợi** | Chỉ hiển thị thông báo tin tức/sự kiện chung. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 9. UI-PUBLIC-0009 — /announcements [Admin] — Lọc danh mục NEWS chỉ hiện tin tức chung không gắn winnerName [UI-PUBLIC-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0009 |
| 3 | **Tên kiểm thử** | /announcements [Admin] — Lọc danh mục NEWS chỉ hiện tin tức chung không gắn winnerName [UI-PUBLIC-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Admin: Lọc danh mục NEWS chỉ hiện tin tức chung không gắn winnerName. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Lọc danh mục NEWS chỉ hiện tin tức chung không gắn winnerName (categoryFilter='NEWS').<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Admin'; isAuthenticated=True; categoryFilter='NEWS' |
| 8 | **Kết quả mong đợi** | Chỉ hiển thị thông báo tin tức/sự kiện chung. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 10. UI-PUBLIC-0010 — /announcements [Guest] — Tìm kiếm không phân biệt hoa thường trên 6 trường (title, content, winnerName, winnerTitle, contestTitle, authorName) [UI-PUBLIC-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0010 |
| 3 | **Tên kiểm thử** | /announcements [Guest] — Tìm kiếm không phân biệt hoa thường trên 6 trường (title, content, winnerName, winnerTitle, contestTitle, authorName) [UI-PUBLIC-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Guest: Tìm kiếm không phân biệt hoa thường trên 6 trường (title, content, winnerName, winnerTitle, contestTitle, authorName). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Tìm kiếm không phân biệt hoa thường trên 6 trường (title, content, winnerName, winnerTitle, contestTitle, authorName) (searchQuery='truffle').<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Guest'; isAuthenticated=False; searchQuery='truffle' |
| 8 | **Kết quả mong đợi** | Khớp chính xác các bản ghi chứa từ khóa trên bất kỳ trường nào trong 6 trường haystack. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 11. UI-PUBLIC-0011 — /announcements [Member active] — Tìm kiếm không phân biệt hoa thường trên 6 trường (title, content, winnerName, winnerTitle, contestTitle, authorName) [UI-PUBLIC-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0011 |
| 3 | **Tên kiểm thử** | /announcements [Member active] — Tìm kiếm không phân biệt hoa thường trên 6 trường (title, content, winnerName, winnerTitle, contestTitle, authorName) [UI-PUBLIC-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Member active: Tìm kiếm không phân biệt hoa thường trên 6 trường (title, content, winnerName, winnerTitle, contestTitle, authorName). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Tìm kiếm không phân biệt hoa thường trên 6 trường (title, content, winnerName, winnerTitle, contestTitle, authorName) (searchQuery='truffle').<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Member active'; isAuthenticated=True; searchQuery='truffle' |
| 8 | **Kết quả mong đợi** | Khớp chính xác các bản ghi chứa từ khóa trên bất kỳ trường nào trong 6 trường haystack. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 12. UI-PUBLIC-0012 — /announcements [Admin] — Tìm kiếm không phân biệt hoa thường trên 6 trường (title, content, winnerName, winnerTitle, contestTitle, authorName) [UI-PUBLIC-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0012 |
| 3 | **Tên kiểm thử** | /announcements [Admin] — Tìm kiếm không phân biệt hoa thường trên 6 trường (title, content, winnerName, winnerTitle, contestTitle, authorName) [UI-PUBLIC-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Admin: Tìm kiếm không phân biệt hoa thường trên 6 trường (title, content, winnerName, winnerTitle, contestTitle, authorName). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Tìm kiếm không phân biệt hoa thường trên 6 trường (title, content, winnerName, winnerTitle, contestTitle, authorName) (searchQuery='truffle').<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Admin'; isAuthenticated=True; searchQuery='truffle' |
| 8 | **Kết quả mong đợi** | Khớp chính xác các bản ghi chứa từ khóa trên bất kỳ trường nào trong 6 trường haystack. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 13. UI-PUBLIC-0013 — /announcements [Guest] — Đổi thứ tự sắp xếp NEWEST <-> OLDEST [UI-PUBLIC-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0013 |
| 3 | **Tên kiểm thử** | /announcements [Guest] — Đổi thứ tự sắp xếp NEWEST <-> OLDEST [UI-PUBLIC-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Guest: Đổi thứ tự sắp xếp NEWEST <-> OLDEST. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Đổi thứ tự sắp xếp NEWEST <-> OLDEST (sortOrder='OLDEST').<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Guest'; isAuthenticated=False; sortOrder='OLDEST' |
| 8 | **Kết quả mong đợi** | Danh sách đảo chiều chính xác theo mốc thời gian publishedAt tăng dần. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 14. UI-PUBLIC-0014 — /announcements [Member active] — Đổi thứ tự sắp xếp NEWEST <-> OLDEST [UI-PUBLIC-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0014 |
| 3 | **Tên kiểm thử** | /announcements [Member active] — Đổi thứ tự sắp xếp NEWEST <-> OLDEST [UI-PUBLIC-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Member active: Đổi thứ tự sắp xếp NEWEST <-> OLDEST. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Đổi thứ tự sắp xếp NEWEST <-> OLDEST (sortOrder='OLDEST').<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Member active'; isAuthenticated=True; sortOrder='OLDEST' |
| 8 | **Kết quả mong đợi** | Danh sách đảo chiều chính xác theo mốc thời gian publishedAt tăng dần. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 15. UI-PUBLIC-0015 — /announcements [Admin] — Đổi thứ tự sắp xếp NEWEST <-> OLDEST [UI-PUBLIC-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0015 |
| 3 | **Tên kiểm thử** | /announcements [Admin] — Đổi thứ tự sắp xếp NEWEST <-> OLDEST [UI-PUBLIC-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Admin: Đổi thứ tự sắp xếp NEWEST <-> OLDEST. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Đổi thứ tự sắp xếp NEWEST <-> OLDEST (sortOrder='OLDEST').<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Admin'; isAuthenticated=True; sortOrder='OLDEST' |
| 8 | **Kết quả mong đợi** | Danh sách đảo chiều chính xác theo mốc thời gian publishedAt tăng dần. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 16. UI-PUBLIC-0016 — /announcements [Guest] — Chuyển chế độ hiển thị GRID <-> LIST giữ nguyên kết quả lọc hiện tại [UI-PUBLIC-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0016 |
| 3 | **Tên kiểm thử** | /announcements [Guest] — Chuyển chế độ hiển thị GRID <-> LIST giữ nguyên kết quả lọc hiện tại [UI-PUBLIC-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Guest: Chuyển chế độ hiển thị GRID <-> LIST giữ nguyên kết quả lọc hiện tại. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Chuyển chế độ hiển thị GRID <-> LIST giữ nguyên kết quả lọc hiện tại (viewMode='LIST').<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Guest'; isAuthenticated=False; viewMode='LIST' |
| 8 | **Kết quả mong đợi** | Bố cục chuyển sang danh sách dọc dễ đọc mà không làm mất bộ lọc đang áp dụng. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 17. UI-PUBLIC-0017 — /announcements [Member active] — Chuyển chế độ hiển thị GRID <-> LIST giữ nguyên kết quả lọc hiện tại [UI-PUBLIC-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0017 |
| 3 | **Tên kiểm thử** | /announcements [Member active] — Chuyển chế độ hiển thị GRID <-> LIST giữ nguyên kết quả lọc hiện tại [UI-PUBLIC-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Member active: Chuyển chế độ hiển thị GRID <-> LIST giữ nguyên kết quả lọc hiện tại. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Chuyển chế độ hiển thị GRID <-> LIST giữ nguyên kết quả lọc hiện tại (viewMode='LIST').<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Member active'; isAuthenticated=True; viewMode='LIST' |
| 8 | **Kết quả mong đợi** | Bố cục chuyển sang danh sách dọc dễ đọc mà không làm mất bộ lọc đang áp dụng. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 18. UI-PUBLIC-0018 — /announcements [Admin] — Chuyển chế độ hiển thị GRID <-> LIST giữ nguyên kết quả lọc hiện tại [UI-PUBLIC-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0018 |
| 3 | **Tên kiểm thử** | /announcements [Admin] — Chuyển chế độ hiển thị GRID <-> LIST giữ nguyên kết quả lọc hiện tại [UI-PUBLIC-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Admin: Chuyển chế độ hiển thị GRID <-> LIST giữ nguyên kết quả lọc hiện tại. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Chuyển chế độ hiển thị GRID <-> LIST giữ nguyên kết quả lọc hiện tại (viewMode='LIST').<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Admin'; isAuthenticated=True; viewMode='LIST' |
| 8 | **Kết quả mong đợi** | Bố cục chuyển sang danh sách dọc dễ đọc mà không làm mất bộ lọc đang áp dụng. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 19. UI-PUBLIC-0019 — /announcements [Guest] — Mở AnnouncementCitationModal khi click thẻ thông báo hoặc nút Inspect Latest Winner [UI-PUBLIC-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0019 |
| 3 | **Tên kiểm thử** | /announcements [Guest] — Mở AnnouncementCitationModal khi click thẻ thông báo hoặc nút Inspect Latest Winner [UI-PUBLIC-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Guest: Mở AnnouncementCitationModal khi click thẻ thông báo hoặc nút Inspect Latest Winner. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Mở AnnouncementCitationModal khi click thẻ thông báo hoặc nút Inspect Latest Winner (Click thẻ announcementId=101).<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Guest'; isAuthenticated=False; Click thẻ announcementId=101 |
| 8 | **Kết quả mong đợi** | Modal hiển thị toàn văn thông báo và thông tin vinh danh; đóng sạch bằng nút Close hoặc Escape. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 20. UI-PUBLIC-0020 — /announcements [Member active] — Mở AnnouncementCitationModal khi click thẻ thông báo hoặc nút Inspect Latest Winner [UI-PUBLIC-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0020 |
| 3 | **Tên kiểm thử** | /announcements [Member active] — Mở AnnouncementCitationModal khi click thẻ thông báo hoặc nút Inspect Latest Winner [UI-PUBLIC-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Member active: Mở AnnouncementCitationModal khi click thẻ thông báo hoặc nút Inspect Latest Winner. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Mở AnnouncementCitationModal khi click thẻ thông báo hoặc nút Inspect Latest Winner (Click thẻ announcementId=101).<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Member active'; isAuthenticated=True; Click thẻ announcementId=101 |
| 8 | **Kết quả mong đợi** | Modal hiển thị toàn văn thông báo và thông tin vinh danh; đóng sạch bằng nút Close hoặc Escape. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 21. UI-PUBLIC-0021 — /announcements [Admin] — Mở AnnouncementCitationModal khi click thẻ thông báo hoặc nút Inspect Latest Winner [UI-PUBLIC-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0021 |
| 3 | **Tên kiểm thử** | /announcements [Admin] — Mở AnnouncementCitationModal khi click thẻ thông báo hoặc nút Inspect Latest Winner [UI-PUBLIC-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Admin: Mở AnnouncementCitationModal khi click thẻ thông báo hoặc nút Inspect Latest Winner. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Mở AnnouncementCitationModal khi click thẻ thông báo hoặc nút Inspect Latest Winner (Click thẻ announcementId=101).<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Admin'; isAuthenticated=True; Click thẻ announcementId=101 |
| 8 | **Kết quả mong đợi** | Modal hiển thị toàn văn thông báo và thông tin vinh danh; đóng sạch bằng nút Close hoặc Escape. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 22. UI-PUBLIC-0022 — /announcements [Guest] — Deep-link hash #dispatch-<id> tự động mở đúng AnnouncementCitationModal sau khi tải dữ liệu [UI-PUBLIC-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0022 |
| 3 | **Tên kiểm thử** | /announcements [Guest] — Deep-link hash #dispatch-<id> tự động mở đúng AnnouncementCitationModal sau khi tải dữ liệu [UI-PUBLIC-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Guest: Deep-link hash #dispatch-<id> tự động mở đúng AnnouncementCitationModal sau khi tải dữ liệu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Deep-link hash #dispatch-<id> tự động mở đúng AnnouncementCitationModal sau khi tải dữ liệu (URL /announcements#dispatch-101).<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Guest'; isAuthenticated=False; URL /announcements#dispatch-101 |
| 8 | **Kết quả mong đợi** | AnnouncementsPage L28-38 tự tìm announcementId=101 và bật Citation Modal tương ứng. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 23. UI-PUBLIC-0023 — /announcements [Member active] — Deep-link hash #dispatch-<id> tự động mở đúng AnnouncementCitationModal sau khi tải dữ liệu [UI-PUBLIC-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0023 |
| 3 | **Tên kiểm thử** | /announcements [Member active] — Deep-link hash #dispatch-<id> tự động mở đúng AnnouncementCitationModal sau khi tải dữ liệu [UI-PUBLIC-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Member active: Deep-link hash #dispatch-<id> tự động mở đúng AnnouncementCitationModal sau khi tải dữ liệu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Deep-link hash #dispatch-<id> tự động mở đúng AnnouncementCitationModal sau khi tải dữ liệu (URL /announcements#dispatch-101).<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Member active'; isAuthenticated=True; URL /announcements#dispatch-101 |
| 8 | **Kết quả mong đợi** | AnnouncementsPage L28-38 tự tìm announcementId=101 và bật Citation Modal tương ứng. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 24. UI-PUBLIC-0024 — /announcements [Admin] — Deep-link hash #dispatch-<id> tự động mở đúng AnnouncementCitationModal sau khi tải dữ liệu [UI-PUBLIC-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0024 |
| 3 | **Tên kiểm thử** | /announcements [Admin] — Deep-link hash #dispatch-<id> tự động mở đúng AnnouncementCitationModal sau khi tải dữ liệu [UI-PUBLIC-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Admin: Deep-link hash #dispatch-<id> tự động mở đúng AnnouncementCitationModal sau khi tải dữ liệu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Deep-link hash #dispatch-<id> tự động mở đúng AnnouncementCitationModal sau khi tải dữ liệu (URL /announcements#dispatch-101).<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Admin'; isAuthenticated=True; URL /announcements#dispatch-101 |
| 8 | **Kết quả mong đợi** | AnnouncementsPage L28-38 tự tìm announcementId=101 và bật Citation Modal tương ứng. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 25. UI-PUBLIC-0025 — /announcements [Guest] — Deep-link hash không hợp lệ (#dispatch-abc hoặc #dispatch-99999) không làm crash trang [UI-PUBLIC-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0025 |
| 3 | **Tên kiểm thử** | /announcements [Guest] — Deep-link hash không hợp lệ (#dispatch-abc hoặc #dispatch-99999) không làm crash trang [UI-PUBLIC-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Guest: Deep-link hash không hợp lệ (#dispatch-abc hoặc #dispatch-99999) không làm crash trang. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Deep-link hash không hợp lệ (#dispatch-abc hoặc #dispatch-99999) không làm crash trang (URL /announcements#dispatch-abc).<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Guest'; isAuthenticated=False; URL /announcements#dispatch-abc |
| 8 | **Kết quả mong đợi** | Number.isNaN chặn an toàn; trang hiển thị danh sách bình thường không mở modal rỗng. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 26. UI-PUBLIC-0026 — /announcements [Member active] — Deep-link hash không hợp lệ (#dispatch-abc hoặc #dispatch-99999) không làm crash trang [UI-PUBLIC-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0026 |
| 3 | **Tên kiểm thử** | /announcements [Member active] — Deep-link hash không hợp lệ (#dispatch-abc hoặc #dispatch-99999) không làm crash trang [UI-PUBLIC-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Member active: Deep-link hash không hợp lệ (#dispatch-abc hoặc #dispatch-99999) không làm crash trang. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Deep-link hash không hợp lệ (#dispatch-abc hoặc #dispatch-99999) không làm crash trang (URL /announcements#dispatch-abc).<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Member active'; isAuthenticated=True; URL /announcements#dispatch-abc |
| 8 | **Kết quả mong đợi** | Number.isNaN chặn an toàn; trang hiển thị danh sách bình thường không mở modal rỗng. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 27. UI-PUBLIC-0027 — /announcements [Admin] — Deep-link hash không hợp lệ (#dispatch-abc hoặc #dispatch-99999) không làm crash trang [UI-PUBLIC-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0027 |
| 3 | **Tên kiểm thử** | /announcements [Admin] — Deep-link hash không hợp lệ (#dispatch-abc hoặc #dispatch-99999) không làm crash trang [UI-PUBLIC-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Admin: Deep-link hash không hợp lệ (#dispatch-abc hoặc #dispatch-99999) không làm crash trang. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Deep-link hash không hợp lệ (#dispatch-abc hoặc #dispatch-99999) không làm crash trang (URL /announcements#dispatch-abc).<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Admin'; isAuthenticated=True; URL /announcements#dispatch-abc |
| 8 | **Kết quả mong đợi** | Number.isNaN chặn an toàn; trang hiển thị danh sách bình thường không mở modal rỗng. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 28. UI-PUBLIC-0028 — /announcements [Guest] — Bật/tắt nút Applause (vỗ tay) trên thẻ thông báo cập nhật state applaudedMap [UI-PUBLIC-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0028 |
| 3 | **Tên kiểm thử** | /announcements [Guest] — Bật/tắt nút Applause (vỗ tay) trên thẻ thông báo cập nhật state applaudedMap [UI-PUBLIC-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Guest: Bật/tắt nút Applause (vỗ tay) trên thẻ thông báo cập nhật state applaudedMap. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Bật/tắt nút Applause (vỗ tay) trên thẻ thông báo cập nhật state applaudedMap (Click toggleApplause trên id=101).<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Guest'; isAuthenticated=False; Click toggleApplause trên id=101 |
| 8 | **Kết quả mong đợi** | Trạng thái nút vỗ tay chuyển đổi tức thời và nhất quán khi đổi chế độ GRID/LIST. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 29. UI-PUBLIC-0029 — /announcements [Member active] — Bật/tắt nút Applause (vỗ tay) trên thẻ thông báo cập nhật state applaudedMap [UI-PUBLIC-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0029 |
| 3 | **Tên kiểm thử** | /announcements [Member active] — Bật/tắt nút Applause (vỗ tay) trên thẻ thông báo cập nhật state applaudedMap [UI-PUBLIC-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Member active: Bật/tắt nút Applause (vỗ tay) trên thẻ thông báo cập nhật state applaudedMap. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Bật/tắt nút Applause (vỗ tay) trên thẻ thông báo cập nhật state applaudedMap (Click toggleApplause trên id=101).<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Member active'; isAuthenticated=True; Click toggleApplause trên id=101 |
| 8 | **Kết quả mong đợi** | Trạng thái nút vỗ tay chuyển đổi tức thời và nhất quán khi đổi chế độ GRID/LIST. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 30. UI-PUBLIC-0030 — /announcements [Admin] — Bật/tắt nút Applause (vỗ tay) trên thẻ thông báo cập nhật state applaudedMap [UI-PUBLIC-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0030 |
| 3 | **Tên kiểm thử** | /announcements [Admin] — Bật/tắt nút Applause (vỗ tay) trên thẻ thông báo cập nhật state applaudedMap [UI-PUBLIC-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Admin: Bật/tắt nút Applause (vỗ tay) trên thẻ thông báo cập nhật state applaudedMap. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Bật/tắt nút Applause (vỗ tay) trên thẻ thông báo cập nhật state applaudedMap (Click toggleApplause trên id=101).<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Admin'; isAuthenticated=True; Click toggleApplause trên id=101 |
| 8 | **Kết quả mong đợi** | Trạng thái nút vỗ tay chuyển đổi tức thời và nhất quán khi đổi chế độ GRID/LIST. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 31. UI-PUBLIC-0031 — /announcements [Guest] — Reset bộ lọc khôi phục categoryFilter='ALL', searchQuery='', sortOrder='NEWEST' [UI-PUBLIC-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0031 |
| 3 | **Tên kiểm thử** | /announcements [Guest] — Reset bộ lọc khôi phục categoryFilter='ALL', searchQuery='', sortOrder='NEWEST' [UI-PUBLIC-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Guest: Reset bộ lọc khôi phục categoryFilter='ALL', searchQuery='', sortOrder='NEWEST'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Reset bộ lọc khôi phục categoryFilter='ALL', searchQuery='', sortOrder='NEWEST' (Click Reset Filters).<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Guest'; isAuthenticated=False; Click Reset Filters |
| 8 | **Kết quả mong đợi** | Xóa toàn bộ điều kiện lọc và hiển thị lại đầy đủ danh sách thông báo gốc. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 32. UI-PUBLIC-0032 — /announcements [Member active] — Reset bộ lọc khôi phục categoryFilter='ALL', searchQuery='', sortOrder='NEWEST' [UI-PUBLIC-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0032 |
| 3 | **Tên kiểm thử** | /announcements [Member active] — Reset bộ lọc khôi phục categoryFilter='ALL', searchQuery='', sortOrder='NEWEST' [UI-PUBLIC-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Member active: Reset bộ lọc khôi phục categoryFilter='ALL', searchQuery='', sortOrder='NEWEST'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Reset bộ lọc khôi phục categoryFilter='ALL', searchQuery='', sortOrder='NEWEST' (Click Reset Filters).<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Member active'; isAuthenticated=True; Click Reset Filters |
| 8 | **Kết quả mong đợi** | Xóa toàn bộ điều kiện lọc và hiển thị lại đầy đủ danh sách thông báo gốc. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 33. UI-PUBLIC-0033 — /announcements [Admin] — Reset bộ lọc khôi phục categoryFilter='ALL', searchQuery='', sortOrder='NEWEST' [UI-PUBLIC-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0033 |
| 3 | **Tên kiểm thử** | /announcements [Admin] — Reset bộ lọc khôi phục categoryFilter='ALL', searchQuery='', sortOrder='NEWEST' [UI-PUBLIC-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Admin: Reset bộ lọc khôi phục categoryFilter='ALL', searchQuery='', sortOrder='NEWEST'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Reset bộ lọc khôi phục categoryFilter='ALL', searchQuery='', sortOrder='NEWEST' (Click Reset Filters).<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Admin'; isAuthenticated=True; Click Reset Filters |
| 8 | **Kết quả mong đợi** | Xóa toàn bộ điều kiện lọc và hiển thị lại đầy đủ danh sách thông báo gốc. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 34. UI-PUBLIC-0034 — /announcements [Guest] — Danh sách thông báo rỗng [] ẩn thanh lọc thừa và hiển thị Empty State [UI-PUBLIC-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0034 |
| 3 | **Tên kiểm thử** | /announcements [Guest] — Danh sách thông báo rỗng [] ẩn thanh lọc thừa và hiển thị Empty State [UI-PUBLIC-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Guest: Danh sách thông báo rỗng [] ẩn thanh lọc thừa và hiển thị Empty State. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Danh sách thông báo rỗng [] ẩn thanh lọc thừa và hiển thị Empty State (GET /announcements -> []).<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Guest'; isAuthenticated=False; GET /announcements -> [] |
| 8 | **Kết quả mong đợi** | Không hiển thị filter bar rỗng; hiển thị Empty State trang nhã. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 35. UI-PUBLIC-0035 — /announcements [Member active] — Danh sách thông báo rỗng [] ẩn thanh lọc thừa và hiển thị Empty State [UI-PUBLIC-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0035 |
| 3 | **Tên kiểm thử** | /announcements [Member active] — Danh sách thông báo rỗng [] ẩn thanh lọc thừa và hiển thị Empty State [UI-PUBLIC-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Member active: Danh sách thông báo rỗng [] ẩn thanh lọc thừa và hiển thị Empty State. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Danh sách thông báo rỗng [] ẩn thanh lọc thừa và hiển thị Empty State (GET /announcements -> []).<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Member active'; isAuthenticated=True; GET /announcements -> [] |
| 8 | **Kết quả mong đợi** | Không hiển thị filter bar rỗng; hiển thị Empty State trang nhã. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 36. UI-PUBLIC-0036 — /announcements [Admin] — Danh sách thông báo rỗng [] ẩn thanh lọc thừa và hiển thị Empty State [UI-PUBLIC-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0036 |
| 3 | **Tên kiểm thử** | /announcements [Admin] — Danh sách thông báo rỗng [] ẩn thanh lọc thừa và hiển thị Empty State [UI-PUBLIC-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Admin: Danh sách thông báo rỗng [] ẩn thanh lọc thừa và hiển thị Empty State. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Danh sách thông báo rỗng [] ẩn thanh lọc thừa và hiển thị Empty State (GET /announcements -> []).<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Admin'; isAuthenticated=True; GET /announcements -> [] |
| 8 | **Kết quả mong đợi** | Không hiển thị filter bar rỗng; hiển thị Empty State trang nhã. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 37. UI-PUBLIC-0037 — /announcements [Guest] — Lỗi API GET /api/announcements (503) hiển thị thông báo lỗi kèm nút Retry gọi reload() [UI-PUBLIC-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0037 |
| 3 | **Tên kiểm thử** | /announcements [Guest] — Lỗi API GET /api/announcements (503) hiển thị thông báo lỗi kèm nút Retry gọi reload() [UI-PUBLIC-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Guest: Lỗi API GET /api/announcements (503) hiển thị thông báo lỗi kèm nút Retry gọi reload(). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Lỗi API GET /api/announcements (503) hiển thị thông báo lỗi kèm nút Retry gọi reload() (503 -> click Retry -> 200).<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Guest'; isAuthenticated=False; 503 -> click Retry -> 200 |
| 8 | **Kết quả mong đợi** | Tắt skeleton, hiện lỗi rõ ràng; bấm Retry tải lại thành công danh sách thông báo. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 38. UI-PUBLIC-0038 — /announcements [Member active] — Lỗi API GET /api/announcements (503) hiển thị thông báo lỗi kèm nút Retry gọi reload() [UI-PUBLIC-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0038 |
| 3 | **Tên kiểm thử** | /announcements [Member active] — Lỗi API GET /api/announcements (503) hiển thị thông báo lỗi kèm nút Retry gọi reload() [UI-PUBLIC-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Member active: Lỗi API GET /api/announcements (503) hiển thị thông báo lỗi kèm nút Retry gọi reload(). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Lỗi API GET /api/announcements (503) hiển thị thông báo lỗi kèm nút Retry gọi reload() (503 -> click Retry -> 200).<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Member active'; isAuthenticated=True; 503 -> click Retry -> 200 |
| 8 | **Kết quả mong đợi** | Tắt skeleton, hiện lỗi rõ ràng; bấm Retry tải lại thành công danh sách thông báo. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 39. UI-PUBLIC-0039 — /announcements [Admin] — Lỗi API GET /api/announcements (503) hiển thị thông báo lỗi kèm nút Retry gọi reload() [UI-PUBLIC-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0039 |
| 3 | **Tên kiểm thử** | /announcements [Admin] — Lỗi API GET /api/announcements (503) hiển thị thông báo lỗi kèm nút Retry gọi reload() [UI-PUBLIC-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Admin: Lỗi API GET /api/announcements (503) hiển thị thông báo lỗi kèm nút Retry gọi reload(). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Lỗi API GET /api/announcements (503) hiển thị thông báo lỗi kèm nút Retry gọi reload() (503 -> click Retry -> 200).<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Admin'; isAuthenticated=True; 503 -> click Retry -> 200 |
| 8 | **Kết quả mong đợi** | Tắt skeleton, hiện lỗi rõ ràng; bấm Retry tải lại thành công danh sách thông báo. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 40. UI-PUBLIC-0040 — /announcements [Guest] — Trạng thái Loading hiển thị khung skeleton mượt không gây giật bố cục (CLS) [UI-PUBLIC-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0040 |
| 3 | **Tên kiểm thử** | /announcements [Guest] — Trạng thái Loading hiển thị khung skeleton mượt không gây giật bố cục (CLS) [UI-PUBLIC-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Guest: Trạng thái Loading hiển thị khung skeleton mượt không gây giật bố cục (CLS). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Trạng thái Loading hiển thị khung skeleton mượt không gây giật bố cục (CLS) (GET /announcements trễ 800ms).<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Guest'; isAuthenticated=False; GET /announcements trễ 800ms |
| 8 | **Kết quả mong đợi** | Khung skeleton giữ chỗ ổn định cho tới khi dữ liệu render. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 41. UI-PUBLIC-0041 — /announcements [Member active] — Trạng thái Loading hiển thị khung skeleton mượt không gây giật bố cục (CLS) [UI-PUBLIC-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0041 |
| 3 | **Tên kiểm thử** | /announcements [Member active] — Trạng thái Loading hiển thị khung skeleton mượt không gây giật bố cục (CLS) [UI-PUBLIC-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Member active: Trạng thái Loading hiển thị khung skeleton mượt không gây giật bố cục (CLS). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Trạng thái Loading hiển thị khung skeleton mượt không gây giật bố cục (CLS) (GET /announcements trễ 800ms).<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Member active'; isAuthenticated=True; GET /announcements trễ 800ms |
| 8 | **Kết quả mong đợi** | Khung skeleton giữ chỗ ổn định cho tới khi dữ liệu render. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 42. UI-PUBLIC-0042 — /announcements [Admin] — Trạng thái Loading hiển thị khung skeleton mượt không gây giật bố cục (CLS) [UI-PUBLIC-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0042 |
| 3 | **Tên kiểm thử** | /announcements [Admin] — Trạng thái Loading hiển thị khung skeleton mượt không gây giật bố cục (CLS) [UI-PUBLIC-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Admin: Trạng thái Loading hiển thị khung skeleton mượt không gây giật bố cục (CLS). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Trạng thái Loading hiển thị khung skeleton mượt không gây giật bố cục (CLS) (GET /announcements trễ 800ms).<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Admin'; isAuthenticated=True; GET /announcements trễ 800ms |
| 8 | **Kết quả mong đợi** | Khung skeleton giữ chỗ ổn định cho tới khi dữ liệu render. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 43. UI-PUBLIC-0043 — /announcements [Guest] — Nội dung thông báo chứa chuỗi XSS sentinel (<script>alert(1)</script>) hiển thị văn bản thuần [UI-PUBLIC-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0043 |
| 3 | **Tên kiểm thử** | /announcements [Guest] — Nội dung thông báo chứa chuỗi XSS sentinel (<script>alert(1)</script>) hiển thị văn bản thuần [UI-PUBLIC-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Guest: Nội dung thông báo chứa chuỗi XSS sentinel (<script>alert(1)</script>) hiển thị văn bản thuần. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Nội dung thông báo chứa chuỗi XSS sentinel (<script>alert(1)</script>) hiển thị văn bản thuần (content='<script>alert(1)</script>').<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Guest'; isAuthenticated=False; content='<script>alert(1)</script>' |
| 8 | **Kết quả mong đợi** | Không thực thi script cả trên thẻ tóm tắt lẫn bên trong AnnouncementCitationModal. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 44. UI-PUBLIC-0044 — /announcements [Member active] — Nội dung thông báo chứa chuỗi XSS sentinel (<script>alert(1)</script>) hiển thị văn bản thuần [UI-PUBLIC-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0044 |
| 3 | **Tên kiểm thử** | /announcements [Member active] — Nội dung thông báo chứa chuỗi XSS sentinel (<script>alert(1)</script>) hiển thị văn bản thuần [UI-PUBLIC-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Member active: Nội dung thông báo chứa chuỗi XSS sentinel (<script>alert(1)</script>) hiển thị văn bản thuần. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Nội dung thông báo chứa chuỗi XSS sentinel (<script>alert(1)</script>) hiển thị văn bản thuần (content='<script>alert(1)</script>').<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Member active'; isAuthenticated=True; content='<script>alert(1)</script>' |
| 8 | **Kết quả mong đợi** | Không thực thi script cả trên thẻ tóm tắt lẫn bên trong AnnouncementCitationModal. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 45. UI-PUBLIC-0045 — /announcements [Admin] — Nội dung thông báo chứa chuỗi XSS sentinel (<script>alert(1)</script>) hiển thị văn bản thuần [UI-PUBLIC-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0045 |
| 3 | **Tên kiểm thử** | /announcements [Admin] — Nội dung thông báo chứa chuỗi XSS sentinel (<script>alert(1)</script>) hiển thị văn bản thuần [UI-PUBLIC-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Admin: Nội dung thông báo chứa chuỗi XSS sentinel (<script>alert(1)</script>) hiển thị văn bản thuần. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Nội dung thông báo chứa chuỗi XSS sentinel (<script>alert(1)</script>) hiển thị văn bản thuần (content='<script>alert(1)</script>').<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Admin'; isAuthenticated=True; content='<script>alert(1)</script>' |
| 8 | **Kết quả mong đợi** | Không thực thi script cả trên thẻ tóm tắt lẫn bên trong AnnouncementCitationModal. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 46. UI-PUBLIC-0046 — /announcements [Guest] — Thông báo có tiêu đề và nội dung dài 2000 ký tự Unicode tự ngắt dòng an toàn [UI-PUBLIC-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0046 |
| 3 | **Tên kiểm thử** | /announcements [Guest] — Thông báo có tiêu đề và nội dung dài 2000 ký tự Unicode tự ngắt dòng an toàn [UI-PUBLIC-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Guest: Thông báo có tiêu đề và nội dung dài 2000 ký tự Unicode tự ngắt dòng an toàn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Thông báo có tiêu đề và nội dung dài 2000 ký tự Unicode tự ngắt dòng an toàn (Long Unicode content 2000 chars).<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Guest'; isAuthenticated=False; Long Unicode content 2000 chars |
| 8 | **Kết quả mong đợi** | Bố cục thẻ GRID/LIST và Citation Modal tự xuống dòng, không tràn ngang. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 47. UI-PUBLIC-0047 — /announcements [Member active] — Thông báo có tiêu đề và nội dung dài 2000 ký tự Unicode tự ngắt dòng an toàn [UI-PUBLIC-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0047 |
| 3 | **Tên kiểm thử** | /announcements [Member active] — Thông báo có tiêu đề và nội dung dài 2000 ký tự Unicode tự ngắt dòng an toàn [UI-PUBLIC-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Member active: Thông báo có tiêu đề và nội dung dài 2000 ký tự Unicode tự ngắt dòng an toàn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Thông báo có tiêu đề và nội dung dài 2000 ký tự Unicode tự ngắt dòng an toàn (Long Unicode content 2000 chars).<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Member active'; isAuthenticated=True; Long Unicode content 2000 chars |
| 8 | **Kết quả mong đợi** | Bố cục thẻ GRID/LIST và Citation Modal tự xuống dòng, không tràn ngang. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 48. UI-PUBLIC-0048 — /announcements [Admin] — Thông báo có tiêu đề và nội dung dài 2000 ký tự Unicode tự ngắt dòng an toàn [UI-PUBLIC-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0048 |
| 3 | **Tên kiểm thử** | /announcements [Admin] — Thông báo có tiêu đề và nội dung dài 2000 ký tự Unicode tự ngắt dòng an toàn [UI-PUBLIC-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Admin: Thông báo có tiêu đề và nội dung dài 2000 ký tự Unicode tự ngắt dòng an toàn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Thông báo có tiêu đề và nội dung dài 2000 ký tự Unicode tự ngắt dòng an toàn (Long Unicode content 2000 chars).<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Admin'; isAuthenticated=True; Long Unicode content 2000 chars |
| 8 | **Kết quả mong đợi** | Bố cục thẻ GRID/LIST và Citation Modal tự xuống dòng, không tràn ngang. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 49. UI-PUBLIC-0049 — /announcements [Guest] — Trường publishedAt null hoặc sai định dạng không gây NaN ở latestYear [UI-PUBLIC-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0049 |
| 3 | **Tên kiểm thử** | /announcements [Guest] — Trường publishedAt null hoặc sai định dạng không gây NaN ở latestYear [UI-PUBLIC-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Guest: Trường publishedAt null hoặc sai định dạng không gây NaN ở latestYear. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Trường publishedAt null hoặc sai định dạng không gây NaN ở latestYear (publishedAt=null).<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Guest'; isAuthenticated=False; publishedAt=null |
| 8 | **Kết quả mong đợi** | latestYear fallback về new Date().getFullYear() an toàn. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 50. UI-PUBLIC-0050 — /announcements [Member active] — Trường publishedAt null hoặc sai định dạng không gây NaN ở latestYear [UI-PUBLIC-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0050 |
| 3 | **Tên kiểm thử** | /announcements [Member active] — Trường publishedAt null hoặc sai định dạng không gây NaN ở latestYear [UI-PUBLIC-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Member active: Trường publishedAt null hoặc sai định dạng không gây NaN ở latestYear. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Trường publishedAt null hoặc sai định dạng không gây NaN ở latestYear (publishedAt=null).<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Member active'; isAuthenticated=True; publishedAt=null |
| 8 | **Kết quả mong đợi** | latestYear fallback về new Date().getFullYear() an toàn. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 51. UI-PUBLIC-0051 — /announcements [Admin] — Trường publishedAt null hoặc sai định dạng không gây NaN ở latestYear [UI-PUBLIC-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0051 |
| 3 | **Tên kiểm thử** | /announcements [Admin] — Trường publishedAt null hoặc sai định dạng không gây NaN ở latestYear [UI-PUBLIC-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Admin: Trường publishedAt null hoặc sai định dạng không gây NaN ở latestYear. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Trường publishedAt null hoặc sai định dạng không gây NaN ở latestYear (publishedAt=null).<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Admin'; isAuthenticated=True; publishedAt=null |
| 8 | **Kết quả mong đợi** | latestYear fallback về new Date().getFullYear() an toàn. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 52. UI-PUBLIC-0052 — /announcements [Guest] — Điều hướng hoàn toàn bằng bàn phím (Tab/Enter/Escape) mở và đóng Citation Modal [UI-PUBLIC-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0052 |
| 3 | **Tên kiểm thử** | /announcements [Guest] — Điều hướng hoàn toàn bằng bàn phím (Tab/Enter/Escape) mở và đóng Citation Modal [UI-PUBLIC-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Guest: Điều hướng hoàn toàn bằng bàn phím (Tab/Enter/Escape) mở và đóng Citation Modal. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Điều hướng hoàn toàn bằng bàn phím (Tab/Enter/Escape) mở và đóng Citation Modal (Keyboard Tab -> Enter -> Escape).<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Guest'; isAuthenticated=False; Keyboard Tab -> Enter -> Escape |
| 8 | **Kết quả mong đợi** | Mở modal bằng Enter, bẫy focus bên trong và đóng bằng Escape trả focus về thẻ kích hoạt. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 53. UI-PUBLIC-0053 — /announcements [Member active] — Điều hướng hoàn toàn bằng bàn phím (Tab/Enter/Escape) mở và đóng Citation Modal [UI-PUBLIC-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0053 |
| 3 | **Tên kiểm thử** | /announcements [Member active] — Điều hướng hoàn toàn bằng bàn phím (Tab/Enter/Escape) mở và đóng Citation Modal [UI-PUBLIC-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Member active: Điều hướng hoàn toàn bằng bàn phím (Tab/Enter/Escape) mở và đóng Citation Modal. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Điều hướng hoàn toàn bằng bàn phím (Tab/Enter/Escape) mở và đóng Citation Modal (Keyboard Tab -> Enter -> Escape).<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Member active'; isAuthenticated=True; Keyboard Tab -> Enter -> Escape |
| 8 | **Kết quả mong đợi** | Mở modal bằng Enter, bẫy focus bên trong và đóng bằng Escape trả focus về thẻ kích hoạt. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 54. UI-PUBLIC-0054 — /announcements [Admin] — Điều hướng hoàn toàn bằng bàn phím (Tab/Enter/Escape) mở và đóng Citation Modal [UI-PUBLIC-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0054 |
| 3 | **Tên kiểm thử** | /announcements [Admin] — Điều hướng hoàn toàn bằng bàn phím (Tab/Enter/Escape) mở và đóng Citation Modal [UI-PUBLIC-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Admin: Điều hướng hoàn toàn bằng bàn phím (Tab/Enter/Escape) mở và đóng Citation Modal. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Điều hướng hoàn toàn bằng bàn phím (Tab/Enter/Escape) mở và đóng Citation Modal (Keyboard Tab -> Enter -> Escape).<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Admin'; isAuthenticated=True; Keyboard Tab -> Enter -> Escape |
| 8 | **Kết quả mong đợi** | Mở modal bằng Enter, bẫy focus bên trong và đóng bằng Escape trả focus về thẻ kích hoạt. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 55. UI-PUBLIC-0055 — /announcements [Guest] — Responsive trang /announcements ở khung nhìn 360px / 768px / 1280px [UI-PUBLIC-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0055 |
| 3 | **Tên kiểm thử** | /announcements [Guest] — Responsive trang /announcements ở khung nhìn 360px / 768px / 1280px [UI-PUBLIC-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Guest: Responsive trang /announcements ở khung nhìn 360px / 768px / 1280px. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Responsive trang /announcements ở khung nhìn 360px / 768px / 1280px (Viewport 360/768/1280).<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Guest'; isAuthenticated=False; Viewport 360/768/1280 |
| 8 | **Kết quả mong đợi** | SpotlightBar, thanh lọc và lưới thẻ tự co giãn hợp lý, không tràn ngang. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 56. UI-PUBLIC-0056 — /announcements [Member active] — Responsive trang /announcements ở khung nhìn 360px / 768px / 1280px [UI-PUBLIC-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0056 |
| 3 | **Tên kiểm thử** | /announcements [Member active] — Responsive trang /announcements ở khung nhìn 360px / 768px / 1280px [UI-PUBLIC-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Member active: Responsive trang /announcements ở khung nhìn 360px / 768px / 1280px. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Responsive trang /announcements ở khung nhìn 360px / 768px / 1280px (Viewport 360/768/1280).<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Member active'; isAuthenticated=True; Viewport 360/768/1280 |
| 8 | **Kết quả mong đợi** | SpotlightBar, thanh lọc và lưới thẻ tự co giãn hợp lý, không tràn ngang. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 57. UI-PUBLIC-0057 — /announcements [Admin] — Responsive trang /announcements ở khung nhìn 360px / 768px / 1280px [UI-PUBLIC-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0057 |
| 3 | **Tên kiểm thử** | /announcements [Admin] — Responsive trang /announcements ở khung nhìn 360px / 768px / 1280px [UI-PUBLIC-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Admin: Responsive trang /announcements ở khung nhìn 360px / 768px / 1280px. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Responsive trang /announcements ở khung nhìn 360px / 768px / 1280px (Viewport 360/768/1280).<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Admin'; isAuthenticated=True; Viewport 360/768/1280 |
| 8 | **Kết quả mong đợi** | SpotlightBar, thanh lọc và lưới thẻ tự co giãn hợp lý, không tràn ngang. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 58. UI-PUBLIC-0058 — /announcements [Guest] — Tìm kiếm từ khóa không khớp bản ghi nào hiển thị Empty State kèm nút Reset Filters [UI-PUBLIC-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0058 |
| 3 | **Tên kiểm thử** | /announcements [Guest] — Tìm kiếm từ khóa không khớp bản ghi nào hiển thị Empty State kèm nút Reset Filters [UI-PUBLIC-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Guest: Tìm kiếm từ khóa không khớp bản ghi nào hiển thị Empty State kèm nút Reset Filters. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Tìm kiếm từ khóa không khớp bản ghi nào hiển thị Empty State kèm nút Reset Filters (searchQuery='khongtontai123').<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Guest'; isAuthenticated=False; searchQuery='khongtontai123' |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo không có kết quả khớp kèm nút Reset Filters khôi phục nhanh. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 59. UI-PUBLIC-0059 — /announcements [Member active] — Tìm kiếm từ khóa không khớp bản ghi nào hiển thị Empty State kèm nút Reset Filters [UI-PUBLIC-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0059 |
| 3 | **Tên kiểm thử** | /announcements [Member active] — Tìm kiếm từ khóa không khớp bản ghi nào hiển thị Empty State kèm nút Reset Filters [UI-PUBLIC-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Member active: Tìm kiếm từ khóa không khớp bản ghi nào hiển thị Empty State kèm nút Reset Filters. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Tìm kiếm từ khóa không khớp bản ghi nào hiển thị Empty State kèm nút Reset Filters (searchQuery='khongtontai123').<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Member active'; isAuthenticated=True; searchQuery='khongtontai123' |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo không có kết quả khớp kèm nút Reset Filters khôi phục nhanh. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 60. UI-PUBLIC-0060 — /announcements [Admin] — Tìm kiếm từ khóa không khớp bản ghi nào hiển thị Empty State kèm nút Reset Filters [UI-PUBLIC-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0060 |
| 3 | **Tên kiểm thử** | /announcements [Admin] — Tìm kiếm từ khóa không khớp bản ghi nào hiển thị Empty State kèm nút Reset Filters [UI-PUBLIC-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang thông báo (/announcements) với vai trò Admin: Tìm kiếm từ khóa không khớp bản ghi nào hiển thị Empty State kèm nút Reset Filters. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements dưới phiên Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Tìm kiếm từ khóa không khớp bản ghi nào hiển thị Empty State kèm nút Reset Filters (searchQuery='khongtontai123').<br>3. Xác minh DOM trang thông báo và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; actor='Admin'; isAuthenticated=True; searchQuery='khongtontai123' |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo không có kết quả khớp kèm nút Reset Filters khôi phục nhanh. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 61. UI-PUBLIC-0061 — /faqs [Guest] — Tải danh sách FAQ (GET /api/faqs) mở sẵn câu hỏi đầu tiên (openIndex=0) [UI-PUBLIC-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0061 |
| 3 | **Tên kiểm thử** | /faqs [Guest] — Tải danh sách FAQ (GET /api/faqs) mở sẵn câu hỏi đầu tiên (openIndex=0) [UI-PUBLIC-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Guest: Tải danh sách FAQ (GET /api/faqs) mở sẵn câu hỏi đầu tiên (openIndex=0). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Tải danh sách FAQ (GET /api/faqs) mở sẵn câu hỏi đầu tiên (openIndex=0) (7 câu hỏi FAQ chuẩn theo SRS).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Guest'; isAuthenticated=False; 7 câu hỏi FAQ chuẩn theo SRS |
| 8 | **Kết quả mong đợi** | Câu hỏi #1 mở mặc định; các câu hỏi #2..#7 ở trạng thái đóng (collapsed). Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 62. UI-PUBLIC-0062 — /faqs [Member active] — Tải danh sách FAQ (GET /api/faqs) mở sẵn câu hỏi đầu tiên (openIndex=0) [UI-PUBLIC-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0062 |
| 3 | **Tên kiểm thử** | /faqs [Member active] — Tải danh sách FAQ (GET /api/faqs) mở sẵn câu hỏi đầu tiên (openIndex=0) [UI-PUBLIC-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Member active: Tải danh sách FAQ (GET /api/faqs) mở sẵn câu hỏi đầu tiên (openIndex=0). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Tải danh sách FAQ (GET /api/faqs) mở sẵn câu hỏi đầu tiên (openIndex=0) (7 câu hỏi FAQ chuẩn theo SRS).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Member active'; isAuthenticated=True; 7 câu hỏi FAQ chuẩn theo SRS |
| 8 | **Kết quả mong đợi** | Câu hỏi #1 mở mặc định; các câu hỏi #2..#7 ở trạng thái đóng (collapsed). Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 63. UI-PUBLIC-0063 — /faqs [Admin] — Tải danh sách FAQ (GET /api/faqs) mở sẵn câu hỏi đầu tiên (openIndex=0) [UI-PUBLIC-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0063 |
| 3 | **Tên kiểm thử** | /faqs [Admin] — Tải danh sách FAQ (GET /api/faqs) mở sẵn câu hỏi đầu tiên (openIndex=0) [UI-PUBLIC-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Admin: Tải danh sách FAQ (GET /api/faqs) mở sẵn câu hỏi đầu tiên (openIndex=0). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Tải danh sách FAQ (GET /api/faqs) mở sẵn câu hỏi đầu tiên (openIndex=0) (7 câu hỏi FAQ chuẩn theo SRS).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Admin'; isAuthenticated=True; 7 câu hỏi FAQ chuẩn theo SRS |
| 8 | **Kết quả mong đợi** | Câu hỏi #1 mở mặc định; các câu hỏi #2..#7 ở trạng thái đóng (collapsed). Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 64. UI-PUBLIC-0064 — /faqs [Guest] — Click vào câu hỏi đang đóng mở rộng nội dung và tự thu gọn câu hỏi trước đó (single-open accordion) [UI-PUBLIC-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0064 |
| 3 | **Tên kiểm thử** | /faqs [Guest] — Click vào câu hỏi đang đóng mở rộng nội dung và tự thu gọn câu hỏi trước đó (single-open accordion) [UI-PUBLIC-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Guest: Click vào câu hỏi đang đóng mở rộng nội dung và tự thu gọn câu hỏi trước đó (single-open accordion). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Click vào câu hỏi đang đóng mở rộng nội dung và tự thu gọn câu hỏi trước đó (single-open accordion) (Click FAQ #2 khi #1 đang mở).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Guest'; isAuthenticated=False; Click FAQ #2 khi #1 đang mở |
| 8 | **Kết quả mong đợi** | FAQ #2 mở rộng hiển thị câu trả lời, đồng thời FAQ #1 tự thu gọn lại. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 65. UI-PUBLIC-0065 — /faqs [Member active] — Click vào câu hỏi đang đóng mở rộng nội dung và tự thu gọn câu hỏi trước đó (single-open accordion) [UI-PUBLIC-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0065 |
| 3 | **Tên kiểm thử** | /faqs [Member active] — Click vào câu hỏi đang đóng mở rộng nội dung và tự thu gọn câu hỏi trước đó (single-open accordion) [UI-PUBLIC-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Member active: Click vào câu hỏi đang đóng mở rộng nội dung và tự thu gọn câu hỏi trước đó (single-open accordion). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Click vào câu hỏi đang đóng mở rộng nội dung và tự thu gọn câu hỏi trước đó (single-open accordion) (Click FAQ #2 khi #1 đang mở).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Member active'; isAuthenticated=True; Click FAQ #2 khi #1 đang mở |
| 8 | **Kết quả mong đợi** | FAQ #2 mở rộng hiển thị câu trả lời, đồng thời FAQ #1 tự thu gọn lại. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 66. UI-PUBLIC-0066 — /faqs [Admin] — Click vào câu hỏi đang đóng mở rộng nội dung và tự thu gọn câu hỏi trước đó (single-open accordion) [UI-PUBLIC-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0066 |
| 3 | **Tên kiểm thử** | /faqs [Admin] — Click vào câu hỏi đang đóng mở rộng nội dung và tự thu gọn câu hỏi trước đó (single-open accordion) [UI-PUBLIC-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Admin: Click vào câu hỏi đang đóng mở rộng nội dung và tự thu gọn câu hỏi trước đó (single-open accordion). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Click vào câu hỏi đang đóng mở rộng nội dung và tự thu gọn câu hỏi trước đó (single-open accordion) (Click FAQ #2 khi #1 đang mở).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Admin'; isAuthenticated=True; Click FAQ #2 khi #1 đang mở |
| 8 | **Kết quả mong đợi** | FAQ #2 mở rộng hiển thị câu trả lời, đồng thời FAQ #1 tự thu gọn lại. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 67. UI-PUBLIC-0067 — /faqs [Guest] — Click lại vào chính câu hỏi đang mở để thu gọn toàn bộ (openIndex=-1) [UI-PUBLIC-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0067 |
| 3 | **Tên kiểm thử** | /faqs [Guest] — Click lại vào chính câu hỏi đang mở để thu gọn toàn bộ (openIndex=-1) [UI-PUBLIC-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Guest: Click lại vào chính câu hỏi đang mở để thu gọn toàn bộ (openIndex=-1). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Click lại vào chính câu hỏi đang mở để thu gọn toàn bộ (openIndex=-1) (Click lại FAQ #1 đang mở).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Guest'; isAuthenticated=False; Click lại FAQ #1 đang mở |
| 8 | **Kết quả mong đợi** | openIndex chuyển về -1; toàn bộ danh sách câu hỏi đều thu gọn. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 68. UI-PUBLIC-0068 — /faqs [Member active] — Click lại vào chính câu hỏi đang mở để thu gọn toàn bộ (openIndex=-1) [UI-PUBLIC-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0068 |
| 3 | **Tên kiểm thử** | /faqs [Member active] — Click lại vào chính câu hỏi đang mở để thu gọn toàn bộ (openIndex=-1) [UI-PUBLIC-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Member active: Click lại vào chính câu hỏi đang mở để thu gọn toàn bộ (openIndex=-1). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Click lại vào chính câu hỏi đang mở để thu gọn toàn bộ (openIndex=-1) (Click lại FAQ #1 đang mở).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Member active'; isAuthenticated=True; Click lại FAQ #1 đang mở |
| 8 | **Kết quả mong đợi** | openIndex chuyển về -1; toàn bộ danh sách câu hỏi đều thu gọn. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 69. UI-PUBLIC-0069 — /faqs [Admin] — Click lại vào chính câu hỏi đang mở để thu gọn toàn bộ (openIndex=-1) [UI-PUBLIC-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0069 |
| 3 | **Tên kiểm thử** | /faqs [Admin] — Click lại vào chính câu hỏi đang mở để thu gọn toàn bộ (openIndex=-1) [UI-PUBLIC-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Admin: Click lại vào chính câu hỏi đang mở để thu gọn toàn bộ (openIndex=-1). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Click lại vào chính câu hỏi đang mở để thu gọn toàn bộ (openIndex=-1) (Click lại FAQ #1 đang mở).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Admin'; isAuthenticated=True; Click lại FAQ #1 đang mở |
| 8 | **Kết quả mong đợi** | openIndex chuyển về -1; toàn bộ danh sách câu hỏi đều thu gọn. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 70. UI-PUBLIC-0070 — /faqs [Guest] — Chọn Quick Topic Chip 'Subscription' tự điền searchQuery='Subscription' và lọc danh sách [UI-PUBLIC-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0070 |
| 3 | **Tên kiểm thử** | /faqs [Guest] — Chọn Quick Topic Chip 'Subscription' tự điền searchQuery='Subscription' và lọc danh sách [UI-PUBLIC-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Guest: Chọn Quick Topic Chip 'Subscription' tự điền searchQuery='Subscription' và lọc danh sách. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Chọn Quick Topic Chip 'Subscription' tự điền searchQuery='Subscription' và lọc danh sách (Click chip 'Subscription').<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Guest'; isAuthenticated=False; Click chip 'Subscription' |
| 8 | **Kết quả mong đợi** | Ô tìm kiếm cập nhật 'Subscription'; chip sáng màu accent; chỉ hiện các FAQ liên quan gói thành viên. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 71. UI-PUBLIC-0071 — /faqs [Member active] — Chọn Quick Topic Chip 'Subscription' tự điền searchQuery='Subscription' và lọc danh sách [UI-PUBLIC-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0071 |
| 3 | **Tên kiểm thử** | /faqs [Member active] — Chọn Quick Topic Chip 'Subscription' tự điền searchQuery='Subscription' và lọc danh sách [UI-PUBLIC-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Member active: Chọn Quick Topic Chip 'Subscription' tự điền searchQuery='Subscription' và lọc danh sách. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Chọn Quick Topic Chip 'Subscription' tự điền searchQuery='Subscription' và lọc danh sách (Click chip 'Subscription').<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Member active'; isAuthenticated=True; Click chip 'Subscription' |
| 8 | **Kết quả mong đợi** | Ô tìm kiếm cập nhật 'Subscription'; chip sáng màu accent; chỉ hiện các FAQ liên quan gói thành viên. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 72. UI-PUBLIC-0072 — /faqs [Admin] — Chọn Quick Topic Chip 'Subscription' tự điền searchQuery='Subscription' và lọc danh sách [UI-PUBLIC-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0072 |
| 3 | **Tên kiểm thử** | /faqs [Admin] — Chọn Quick Topic Chip 'Subscription' tự điền searchQuery='Subscription' và lọc danh sách [UI-PUBLIC-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Admin: Chọn Quick Topic Chip 'Subscription' tự điền searchQuery='Subscription' và lọc danh sách. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Chọn Quick Topic Chip 'Subscription' tự điền searchQuery='Subscription' và lọc danh sách (Click chip 'Subscription').<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Admin'; isAuthenticated=True; Click chip 'Subscription' |
| 8 | **Kết quả mong đợi** | Ô tìm kiếm cập nhật 'Subscription'; chip sáng màu accent; chỉ hiện các FAQ liên quan gói thành viên. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 73. UI-PUBLIC-0073 — /faqs [Guest] — Chuyển qua các chip 'Contest', 'Recipe', 'Masterclass' rồi quay về 'All Inquiries' [UI-PUBLIC-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0073 |
| 3 | **Tên kiểm thử** | /faqs [Guest] — Chuyển qua các chip 'Contest', 'Recipe', 'Masterclass' rồi quay về 'All Inquiries' [UI-PUBLIC-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Guest: Chuyển qua các chip 'Contest', 'Recipe', 'Masterclass' rồi quay về 'All Inquiries'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Chuyển qua các chip 'Contest', 'Recipe', 'Masterclass' rồi quay về 'All Inquiries' (Click lần lượt các topic chip).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Guest'; isAuthenticated=False; Click lần lượt các topic chip |
| 8 | **Kết quả mong đợi** | Chip 'All Inquiries' xóa searchQuery về '' và khôi phục toàn bộ danh sách FAQ. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 74. UI-PUBLIC-0074 — /faqs [Member active] — Chuyển qua các chip 'Contest', 'Recipe', 'Masterclass' rồi quay về 'All Inquiries' [UI-PUBLIC-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0074 |
| 3 | **Tên kiểm thử** | /faqs [Member active] — Chuyển qua các chip 'Contest', 'Recipe', 'Masterclass' rồi quay về 'All Inquiries' [UI-PUBLIC-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Member active: Chuyển qua các chip 'Contest', 'Recipe', 'Masterclass' rồi quay về 'All Inquiries'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Chuyển qua các chip 'Contest', 'Recipe', 'Masterclass' rồi quay về 'All Inquiries' (Click lần lượt các topic chip).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Member active'; isAuthenticated=True; Click lần lượt các topic chip |
| 8 | **Kết quả mong đợi** | Chip 'All Inquiries' xóa searchQuery về '' và khôi phục toàn bộ danh sách FAQ. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 75. UI-PUBLIC-0075 — /faqs [Admin] — Chuyển qua các chip 'Contest', 'Recipe', 'Masterclass' rồi quay về 'All Inquiries' [UI-PUBLIC-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0075 |
| 3 | **Tên kiểm thử** | /faqs [Admin] — Chuyển qua các chip 'Contest', 'Recipe', 'Masterclass' rồi quay về 'All Inquiries' [UI-PUBLIC-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Admin: Chuyển qua các chip 'Contest', 'Recipe', 'Masterclass' rồi quay về 'All Inquiries'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Chuyển qua các chip 'Contest', 'Recipe', 'Masterclass' rồi quay về 'All Inquiries' (Click lần lượt các topic chip).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Admin'; isAuthenticated=True; Click lần lượt các topic chip |
| 8 | **Kết quả mong đợi** | Chip 'All Inquiries' xóa searchQuery về '' và khôi phục toàn bộ danh sách FAQ. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 76. UI-PUBLIC-0076 — /faqs [Guest] — Tìm kiếm tự do không phân biệt hoa thường trên cả question và answer [UI-PUBLIC-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0076 |
| 3 | **Tên kiểm thử** | /faqs [Guest] — Tìm kiếm tự do không phân biệt hoa thường trên cả question và answer [UI-PUBLIC-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Guest: Tìm kiếm tự do không phân biệt hoa thường trên cả question và answer. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Tìm kiếm tự do không phân biệt hoa thường trên cả question và answer (searchQuery='cancel').<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Guest'; isAuthenticated=False; searchQuery='cancel' |
| 8 | **Kết quả mong đợi** | Lọc chính xác mọi mục có từ 'cancel' trong tiêu đề câu hỏi hoặc nội dung trả lời. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 77. UI-PUBLIC-0077 — /faqs [Member active] — Tìm kiếm tự do không phân biệt hoa thường trên cả question và answer [UI-PUBLIC-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0077 |
| 3 | **Tên kiểm thử** | /faqs [Member active] — Tìm kiếm tự do không phân biệt hoa thường trên cả question và answer [UI-PUBLIC-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Member active: Tìm kiếm tự do không phân biệt hoa thường trên cả question và answer. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Tìm kiếm tự do không phân biệt hoa thường trên cả question và answer (searchQuery='cancel').<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Member active'; isAuthenticated=True; searchQuery='cancel' |
| 8 | **Kết quả mong đợi** | Lọc chính xác mọi mục có từ 'cancel' trong tiêu đề câu hỏi hoặc nội dung trả lời. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 78. UI-PUBLIC-0078 — /faqs [Admin] — Tìm kiếm tự do không phân biệt hoa thường trên cả question và answer [UI-PUBLIC-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0078 |
| 3 | **Tên kiểm thử** | /faqs [Admin] — Tìm kiếm tự do không phân biệt hoa thường trên cả question và answer [UI-PUBLIC-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Admin: Tìm kiếm tự do không phân biệt hoa thường trên cả question và answer. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Tìm kiếm tự do không phân biệt hoa thường trên cả question và answer (searchQuery='cancel').<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Admin'; isAuthenticated=True; searchQuery='cancel' |
| 8 | **Kết quả mong đợi** | Lọc chính xác mọi mục có từ 'cancel' trong tiêu đề câu hỏi hoặc nội dung trả lời. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 79. UI-PUBLIC-0079 — /faqs [Guest] — Tìm kiếm từ khóa không có kết quả hiển thị 'No matching questions found' [UI-PUBLIC-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0079 |
| 3 | **Tên kiểm thử** | /faqs [Guest] — Tìm kiếm từ khóa không có kết quả hiển thị 'No matching questions found' [UI-PUBLIC-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Guest: Tìm kiếm từ khóa không có kết quả hiển thị 'No matching questions found'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Tìm kiếm từ khóa không có kết quả hiển thị 'No matching questions found' (searchQuery='zzzzzz').<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Guest'; isAuthenticated=False; searchQuery='zzzzzz' |
| 8 | **Kết quả mong đợi** | Hiển thị khung trống thân thiện gợi ý đổi từ khóa hoặc gửi câu hỏi tại /feedback. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 80. UI-PUBLIC-0080 — /faqs [Member active] — Tìm kiếm từ khóa không có kết quả hiển thị 'No matching questions found' [UI-PUBLIC-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0080 |
| 3 | **Tên kiểm thử** | /faqs [Member active] — Tìm kiếm từ khóa không có kết quả hiển thị 'No matching questions found' [UI-PUBLIC-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Member active: Tìm kiếm từ khóa không có kết quả hiển thị 'No matching questions found'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Tìm kiếm từ khóa không có kết quả hiển thị 'No matching questions found' (searchQuery='zzzzzz').<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Member active'; isAuthenticated=True; searchQuery='zzzzzz' |
| 8 | **Kết quả mong đợi** | Hiển thị khung trống thân thiện gợi ý đổi từ khóa hoặc gửi câu hỏi tại /feedback. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 81. UI-PUBLIC-0081 — /faqs [Admin] — Tìm kiếm từ khóa không có kết quả hiển thị 'No matching questions found' [UI-PUBLIC-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0081 |
| 3 | **Tên kiểm thử** | /faqs [Admin] — Tìm kiếm từ khóa không có kết quả hiển thị 'No matching questions found' [UI-PUBLIC-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Admin: Tìm kiếm từ khóa không có kết quả hiển thị 'No matching questions found'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Tìm kiếm từ khóa không có kết quả hiển thị 'No matching questions found' (searchQuery='zzzzzz').<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Admin'; isAuthenticated=True; searchQuery='zzzzzz' |
| 8 | **Kết quả mong đợi** | Hiển thị khung trống thân thiện gợi ý đổi từ khóa hoặc gửi câu hỏi tại /feedback. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 82. UI-PUBLIC-0082 — /faqs [Guest] — API GET /api/faqs trả mảng rỗng [] hiển thị trạng thái trống an toàn [UI-PUBLIC-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0082 |
| 3 | **Tên kiểm thử** | /faqs [Guest] — API GET /api/faqs trả mảng rỗng [] hiển thị trạng thái trống an toàn [UI-PUBLIC-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Guest: API GET /api/faqs trả mảng rỗng [] hiển thị trạng thái trống an toàn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: API GET /api/faqs trả mảng rỗng [] hiển thị trạng thái trống an toàn (GET /faqs -> []).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Guest'; isAuthenticated=False; GET /faqs -> [] |
| 8 | **Kết quả mong đợi** | Hiển thị 'No matching questions found' mà không văng lỗi chỉ số mảng. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 83. UI-PUBLIC-0083 — /faqs [Member active] — API GET /api/faqs trả mảng rỗng [] hiển thị trạng thái trống an toàn [UI-PUBLIC-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0083 |
| 3 | **Tên kiểm thử** | /faqs [Member active] — API GET /api/faqs trả mảng rỗng [] hiển thị trạng thái trống an toàn [UI-PUBLIC-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Member active: API GET /api/faqs trả mảng rỗng [] hiển thị trạng thái trống an toàn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: API GET /api/faqs trả mảng rỗng [] hiển thị trạng thái trống an toàn (GET /faqs -> []).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Member active'; isAuthenticated=True; GET /faqs -> [] |
| 8 | **Kết quả mong đợi** | Hiển thị 'No matching questions found' mà không văng lỗi chỉ số mảng. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 84. UI-PUBLIC-0084 — /faqs [Admin] — API GET /api/faqs trả mảng rỗng [] hiển thị trạng thái trống an toàn [UI-PUBLIC-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0084 |
| 3 | **Tên kiểm thử** | /faqs [Admin] — API GET /api/faqs trả mảng rỗng [] hiển thị trạng thái trống an toàn [UI-PUBLIC-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Admin: API GET /api/faqs trả mảng rỗng [] hiển thị trạng thái trống an toàn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: API GET /api/faqs trả mảng rỗng [] hiển thị trạng thái trống an toàn (GET /faqs -> []).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Admin'; isAuthenticated=True; GET /faqs -> [] |
| 8 | **Kết quả mong đợi** | Hiển thị 'No matching questions found' mà không văng lỗi chỉ số mảng. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 85. UI-PUBLIC-0085 — /faqs [Guest] — Lỗi API GET /api/faqs (503) hiển thị alert-danger 'Unable to load FAQs at this time.' [UI-PUBLIC-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0085 |
| 3 | **Tên kiểm thử** | /faqs [Guest] — Lỗi API GET /api/faqs (503) hiển thị alert-danger 'Unable to load FAQs at this time.' [UI-PUBLIC-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Guest: Lỗi API GET /api/faqs (503) hiển thị alert-danger 'Unable to load FAQs at this time.'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Lỗi API GET /api/faqs (503) hiển thị alert-danger 'Unable to load FAQs at this time.' (GET /faqs -> 503).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Guest'; isAuthenticated=False; GET /faqs -> 503 |
| 8 | **Kết quả mong đợi** | Tắt skeleton và hiển thị rõ thông báo lỗi trong khung cảnh báo. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 86. UI-PUBLIC-0086 — /faqs [Member active] — Lỗi API GET /api/faqs (503) hiển thị alert-danger 'Unable to load FAQs at this time.' [UI-PUBLIC-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0086 |
| 3 | **Tên kiểm thử** | /faqs [Member active] — Lỗi API GET /api/faqs (503) hiển thị alert-danger 'Unable to load FAQs at this time.' [UI-PUBLIC-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Member active: Lỗi API GET /api/faqs (503) hiển thị alert-danger 'Unable to load FAQs at this time.'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Lỗi API GET /api/faqs (503) hiển thị alert-danger 'Unable to load FAQs at this time.' (GET /faqs -> 503).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Member active'; isAuthenticated=True; GET /faqs -> 503 |
| 8 | **Kết quả mong đợi** | Tắt skeleton và hiển thị rõ thông báo lỗi trong khung cảnh báo. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 87. UI-PUBLIC-0087 — /faqs [Admin] — Lỗi API GET /api/faqs (503) hiển thị alert-danger 'Unable to load FAQs at this time.' [UI-PUBLIC-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0087 |
| 3 | **Tên kiểm thử** | /faqs [Admin] — Lỗi API GET /api/faqs (503) hiển thị alert-danger 'Unable to load FAQs at this time.' [UI-PUBLIC-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Admin: Lỗi API GET /api/faqs (503) hiển thị alert-danger 'Unable to load FAQs at this time.'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Lỗi API GET /api/faqs (503) hiển thị alert-danger 'Unable to load FAQs at this time.' (GET /faqs -> 503).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Admin'; isAuthenticated=True; GET /faqs -> 503 |
| 8 | **Kết quả mong đợi** | Tắt skeleton và hiển thị rõ thông báo lỗi trong khung cảnh báo. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 88. UI-PUBLIC-0088 — /faqs [Guest] — Trạng thái Loading hiển thị 4 khung skeleton kèm role='status' aria-label='Loading FAQs' [UI-PUBLIC-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0088 |
| 3 | **Tên kiểm thử** | /faqs [Guest] — Trạng thái Loading hiển thị 4 khung skeleton kèm role='status' aria-label='Loading FAQs' [UI-PUBLIC-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Guest: Trạng thái Loading hiển thị 4 khung skeleton kèm role='status' aria-label='Loading FAQs'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Trạng thái Loading hiển thị 4 khung skeleton kèm role='status' aria-label='Loading FAQs' (GET /faqs trễ 800ms).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Guest'; isAuthenticated=False; GET /faqs trễ 800ms |
| 8 | **Kết quả mong đợi** | Công cụ đọc màn hình nhận biết trạng thái đang tải nhờ role='status' aria-label='Loading FAQs'. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 89. UI-PUBLIC-0089 — /faqs [Member active] — Trạng thái Loading hiển thị 4 khung skeleton kèm role='status' aria-label='Loading FAQs' [UI-PUBLIC-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0089 |
| 3 | **Tên kiểm thử** | /faqs [Member active] — Trạng thái Loading hiển thị 4 khung skeleton kèm role='status' aria-label='Loading FAQs' [UI-PUBLIC-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Member active: Trạng thái Loading hiển thị 4 khung skeleton kèm role='status' aria-label='Loading FAQs'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Trạng thái Loading hiển thị 4 khung skeleton kèm role='status' aria-label='Loading FAQs' (GET /faqs trễ 800ms).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Member active'; isAuthenticated=True; GET /faqs trễ 800ms |
| 8 | **Kết quả mong đợi** | Công cụ đọc màn hình nhận biết trạng thái đang tải nhờ role='status' aria-label='Loading FAQs'. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 90. UI-PUBLIC-0090 — /faqs [Admin] — Trạng thái Loading hiển thị 4 khung skeleton kèm role='status' aria-label='Loading FAQs' [UI-PUBLIC-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0090 |
| 3 | **Tên kiểm thử** | /faqs [Admin] — Trạng thái Loading hiển thị 4 khung skeleton kèm role='status' aria-label='Loading FAQs' [UI-PUBLIC-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Admin: Trạng thái Loading hiển thị 4 khung skeleton kèm role='status' aria-label='Loading FAQs'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Trạng thái Loading hiển thị 4 khung skeleton kèm role='status' aria-label='Loading FAQs' (GET /faqs trễ 800ms).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Admin'; isAuthenticated=True; GET /faqs trễ 800ms |
| 8 | **Kết quả mong đợi** | Công cụ đọc màn hình nhận biết trạng thái đang tải nhờ role='status' aria-label='Loading FAQs'. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 91. UI-PUBLIC-0091 — /faqs [Guest] — Kiểm toán Accessibility: kiểm tra thuộc tính aria-expanded / aria-controls trên nút accordion FAQ [UI-PUBLIC-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0091 |
| 3 | **Tên kiểm thử** | /faqs [Guest] — Kiểm toán Accessibility: kiểm tra thuộc tính aria-expanded / aria-controls trên nút accordion FAQ [UI-PUBLIC-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Guest: Kiểm toán Accessibility: kiểm tra thuộc tính aria-expanded / aria-controls trên nút accordion FAQ. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Kiểm toán Accessibility: kiểm tra thuộc tính aria-expanded / aria-controls trên nút accordion FAQ (Inspect button.accordion-button trên FaqPage.jsx L151-160).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Guest'; isAuthenticated=False; Inspect button.accordion-button trên FaqPage.jsx L151-160 |
| 8 | **Kết quả mong đợi** | Kiểm toán Senior QA: xác minh và ghi nhận trạng thái gắn aria-expanded phản ánh đúng openIndex === idx. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 92. UI-PUBLIC-0092 — /faqs [Member active] — Kiểm toán Accessibility: kiểm tra thuộc tính aria-expanded / aria-controls trên nút accordion FAQ [UI-PUBLIC-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0092 |
| 3 | **Tên kiểm thử** | /faqs [Member active] — Kiểm toán Accessibility: kiểm tra thuộc tính aria-expanded / aria-controls trên nút accordion FAQ [UI-PUBLIC-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Member active: Kiểm toán Accessibility: kiểm tra thuộc tính aria-expanded / aria-controls trên nút accordion FAQ. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Kiểm toán Accessibility: kiểm tra thuộc tính aria-expanded / aria-controls trên nút accordion FAQ (Inspect button.accordion-button trên FaqPage.jsx L151-160).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Member active'; isAuthenticated=True; Inspect button.accordion-button trên FaqPage.jsx L151-160 |
| 8 | **Kết quả mong đợi** | Kiểm toán Senior QA: xác minh và ghi nhận trạng thái gắn aria-expanded phản ánh đúng openIndex === idx. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 93. UI-PUBLIC-0093 — /faqs [Admin] — Kiểm toán Accessibility: kiểm tra thuộc tính aria-expanded / aria-controls trên nút accordion FAQ [UI-PUBLIC-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0093 |
| 3 | **Tên kiểm thử** | /faqs [Admin] — Kiểm toán Accessibility: kiểm tra thuộc tính aria-expanded / aria-controls trên nút accordion FAQ [UI-PUBLIC-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Admin: Kiểm toán Accessibility: kiểm tra thuộc tính aria-expanded / aria-controls trên nút accordion FAQ. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Kiểm toán Accessibility: kiểm tra thuộc tính aria-expanded / aria-controls trên nút accordion FAQ (Inspect button.accordion-button trên FaqPage.jsx L151-160).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Admin'; isAuthenticated=True; Inspect button.accordion-button trên FaqPage.jsx L151-160 |
| 8 | **Kết quả mong đợi** | Kiểm toán Senior QA: xác minh và ghi nhận trạng thái gắn aria-expanded phản ánh đúng openIndex === idx. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 94. UI-PUBLIC-0094 — /faqs [Guest] — Điều hướng và đóng/mở từng mục FAQ hoàn toàn bằng bàn phím (Tab + Enter/Space) [UI-PUBLIC-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0094 |
| 3 | **Tên kiểm thử** | /faqs [Guest] — Điều hướng và đóng/mở từng mục FAQ hoàn toàn bằng bàn phím (Tab + Enter/Space) [UI-PUBLIC-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Guest: Điều hướng và đóng/mở từng mục FAQ hoàn toàn bằng bàn phím (Tab + Enter/Space). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Điều hướng và đóng/mở từng mục FAQ hoàn toàn bằng bàn phím (Tab + Enter/Space) (Keyboard Tab + Enter/Space).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Guest'; isAuthenticated=False; Keyboard Tab + Enter/Space |
| 8 | **Kết quả mong đợi** | Focus di chuyển mượt qua các Quick Topic Chips, ô tìm kiếm và từng nút câu hỏi. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 95. UI-PUBLIC-0095 — /faqs [Member active] — Điều hướng và đóng/mở từng mục FAQ hoàn toàn bằng bàn phím (Tab + Enter/Space) [UI-PUBLIC-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0095 |
| 3 | **Tên kiểm thử** | /faqs [Member active] — Điều hướng và đóng/mở từng mục FAQ hoàn toàn bằng bàn phím (Tab + Enter/Space) [UI-PUBLIC-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Member active: Điều hướng và đóng/mở từng mục FAQ hoàn toàn bằng bàn phím (Tab + Enter/Space). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Điều hướng và đóng/mở từng mục FAQ hoàn toàn bằng bàn phím (Tab + Enter/Space) (Keyboard Tab + Enter/Space).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Member active'; isAuthenticated=True; Keyboard Tab + Enter/Space |
| 8 | **Kết quả mong đợi** | Focus di chuyển mượt qua các Quick Topic Chips, ô tìm kiếm và từng nút câu hỏi. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 96. UI-PUBLIC-0096 — /faqs [Admin] — Điều hướng và đóng/mở từng mục FAQ hoàn toàn bằng bàn phím (Tab + Enter/Space) [UI-PUBLIC-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0096 |
| 3 | **Tên kiểm thử** | /faqs [Admin] — Điều hướng và đóng/mở từng mục FAQ hoàn toàn bằng bàn phím (Tab + Enter/Space) [UI-PUBLIC-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Admin: Điều hướng và đóng/mở từng mục FAQ hoàn toàn bằng bàn phím (Tab + Enter/Space). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Điều hướng và đóng/mở từng mục FAQ hoàn toàn bằng bàn phím (Tab + Enter/Space) (Keyboard Tab + Enter/Space).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Admin'; isAuthenticated=True; Keyboard Tab + Enter/Space |
| 8 | **Kết quả mong đợi** | Focus di chuyển mượt qua các Quick Topic Chips, ô tìm kiếm và từng nút câu hỏi. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 97. UI-PUBLIC-0097 — /faqs [Guest] — Nội dung FAQ chứa chuỗi XSS sentinel (<img src=x onerror=alert(1)>) hiển thị văn bản an toàn [UI-PUBLIC-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0097 |
| 3 | **Tên kiểm thử** | /faqs [Guest] — Nội dung FAQ chứa chuỗi XSS sentinel (<img src=x onerror=alert(1)>) hiển thị văn bản an toàn [UI-PUBLIC-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Guest: Nội dung FAQ chứa chuỗi XSS sentinel (<img src=x onerror=alert(1)>) hiển thị văn bản an toàn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Nội dung FAQ chứa chuỗi XSS sentinel (<img src=x onerror=alert(1)>) hiển thị văn bản an toàn (answer='<img src=x onerror=alert(1)>').<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Guest'; isAuthenticated=False; answer='<img src=x onerror=alert(1)>' |
| 8 | **Kết quả mong đợi** | React render chuỗi thuần không thực thi mã JavaScript. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 98. UI-PUBLIC-0098 — /faqs [Member active] — Nội dung FAQ chứa chuỗi XSS sentinel (<img src=x onerror=alert(1)>) hiển thị văn bản an toàn [UI-PUBLIC-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0098 |
| 3 | **Tên kiểm thử** | /faqs [Member active] — Nội dung FAQ chứa chuỗi XSS sentinel (<img src=x onerror=alert(1)>) hiển thị văn bản an toàn [UI-PUBLIC-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Member active: Nội dung FAQ chứa chuỗi XSS sentinel (<img src=x onerror=alert(1)>) hiển thị văn bản an toàn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Nội dung FAQ chứa chuỗi XSS sentinel (<img src=x onerror=alert(1)>) hiển thị văn bản an toàn (answer='<img src=x onerror=alert(1)>').<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Member active'; isAuthenticated=True; answer='<img src=x onerror=alert(1)>' |
| 8 | **Kết quả mong đợi** | React render chuỗi thuần không thực thi mã JavaScript. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 99. UI-PUBLIC-0099 — /faqs [Admin] — Nội dung FAQ chứa chuỗi XSS sentinel (<img src=x onerror=alert(1)>) hiển thị văn bản an toàn [UI-PUBLIC-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0099 |
| 3 | **Tên kiểm thử** | /faqs [Admin] — Nội dung FAQ chứa chuỗi XSS sentinel (<img src=x onerror=alert(1)>) hiển thị văn bản an toàn [UI-PUBLIC-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Admin: Nội dung FAQ chứa chuỗi XSS sentinel (<img src=x onerror=alert(1)>) hiển thị văn bản an toàn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Nội dung FAQ chứa chuỗi XSS sentinel (<img src=x onerror=alert(1)>) hiển thị văn bản an toàn (answer='<img src=x onerror=alert(1)>').<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Admin'; isAuthenticated=True; answer='<img src=x onerror=alert(1)>' |
| 8 | **Kết quả mong đợi** | React render chuỗi thuần không thực thi mã JavaScript. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 100. UI-PUBLIC-0100 — /faqs [Guest] — Nội dung FAQ tiếng Việt có dấu / câu trả lời dài 1500 ký tự hiển thị trọn vẹn [UI-PUBLIC-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0100 |
| 3 | **Tên kiểm thử** | /faqs [Guest] — Nội dung FAQ tiếng Việt có dấu / câu trả lời dài 1500 ký tự hiển thị trọn vẹn [UI-PUBLIC-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Guest: Nội dung FAQ tiếng Việt có dấu / câu trả lời dài 1500 ký tự hiển thị trọn vẹn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Nội dung FAQ tiếng Việt có dấu / câu trả lời dài 1500 ký tự hiển thị trọn vẹn (Long Unicode FAQ answer).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Guest'; isAuthenticated=False; Long Unicode FAQ answer |
| 8 | **Kết quả mong đợi** | Khung nội dung mở rộng đủ chiều cao, không cắt mất dòng cuối. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 101. UI-PUBLIC-0101 — /faqs [Member active] — Nội dung FAQ tiếng Việt có dấu / câu trả lời dài 1500 ký tự hiển thị trọn vẹn [UI-PUBLIC-0101]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 101 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0101 |
| 3 | **Tên kiểm thử** | /faqs [Member active] — Nội dung FAQ tiếng Việt có dấu / câu trả lời dài 1500 ký tự hiển thị trọn vẹn [UI-PUBLIC-0101] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Member active: Nội dung FAQ tiếng Việt có dấu / câu trả lời dài 1500 ký tự hiển thị trọn vẹn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Nội dung FAQ tiếng Việt có dấu / câu trả lời dài 1500 ký tự hiển thị trọn vẹn (Long Unicode FAQ answer).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Member active'; isAuthenticated=True; Long Unicode FAQ answer |
| 8 | **Kết quả mong đợi** | Khung nội dung mở rộng đủ chiều cao, không cắt mất dòng cuối. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 102. UI-PUBLIC-0102 — /faqs [Admin] — Nội dung FAQ tiếng Việt có dấu / câu trả lời dài 1500 ký tự hiển thị trọn vẹn [UI-PUBLIC-0102]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 102 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0102 |
| 3 | **Tên kiểm thử** | /faqs [Admin] — Nội dung FAQ tiếng Việt có dấu / câu trả lời dài 1500 ký tự hiển thị trọn vẹn [UI-PUBLIC-0102] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Admin: Nội dung FAQ tiếng Việt có dấu / câu trả lời dài 1500 ký tự hiển thị trọn vẹn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Nội dung FAQ tiếng Việt có dấu / câu trả lời dài 1500 ký tự hiển thị trọn vẹn (Long Unicode FAQ answer).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Admin'; isAuthenticated=True; Long Unicode FAQ answer |
| 8 | **Kết quả mong đợi** | Khung nội dung mở rộng đủ chiều cao, không cắt mất dòng cuối. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 103. UI-PUBLIC-0103 — /faqs [Guest] — Liên kết CTA cuối trang FAQ dẫn sang /feedback hoặc /register hoạt động đúng ngữ cảnh [UI-PUBLIC-0103]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 103 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0103 |
| 3 | **Tên kiểm thử** | /faqs [Guest] — Liên kết CTA cuối trang FAQ dẫn sang /feedback hoặc /register hoạt động đúng ngữ cảnh [UI-PUBLIC-0103] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Guest: Liên kết CTA cuối trang FAQ dẫn sang /feedback hoặc /register hoạt động đúng ngữ cảnh. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Liên kết CTA cuối trang FAQ dẫn sang /feedback hoặc /register hoạt động đúng ngữ cảnh (Click liên kết hỗ trợ cuối trang /faqs).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Guest'; isAuthenticated=False; Click liên kết hỗ trợ cuối trang /faqs |
| 8 | **Kết quả mong đợi** | Điều hướng SPA mượt sang trang đích mà không reload toàn trang. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 104. UI-PUBLIC-0104 — /faqs [Member active] — Liên kết CTA cuối trang FAQ dẫn sang /feedback hoặc /register hoạt động đúng ngữ cảnh [UI-PUBLIC-0104]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 104 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0104 |
| 3 | **Tên kiểm thử** | /faqs [Member active] — Liên kết CTA cuối trang FAQ dẫn sang /feedback hoặc /register hoạt động đúng ngữ cảnh [UI-PUBLIC-0104] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Member active: Liên kết CTA cuối trang FAQ dẫn sang /feedback hoặc /register hoạt động đúng ngữ cảnh. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Liên kết CTA cuối trang FAQ dẫn sang /feedback hoặc /register hoạt động đúng ngữ cảnh (Click liên kết hỗ trợ cuối trang /faqs).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Member active'; isAuthenticated=True; Click liên kết hỗ trợ cuối trang /faqs |
| 8 | **Kết quả mong đợi** | Điều hướng SPA mượt sang trang đích mà không reload toàn trang. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 105. UI-PUBLIC-0105 — /faqs [Admin] — Liên kết CTA cuối trang FAQ dẫn sang /feedback hoặc /register hoạt động đúng ngữ cảnh [UI-PUBLIC-0105]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 105 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0105 |
| 3 | **Tên kiểm thử** | /faqs [Admin] — Liên kết CTA cuối trang FAQ dẫn sang /feedback hoặc /register hoạt động đúng ngữ cảnh [UI-PUBLIC-0105] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Admin: Liên kết CTA cuối trang FAQ dẫn sang /feedback hoặc /register hoạt động đúng ngữ cảnh. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Liên kết CTA cuối trang FAQ dẫn sang /feedback hoặc /register hoạt động đúng ngữ cảnh (Click liên kết hỗ trợ cuối trang /faqs).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Admin'; isAuthenticated=True; Click liên kết hỗ trợ cuối trang /faqs |
| 8 | **Kết quả mong đợi** | Điều hướng SPA mượt sang trang đích mà không reload toàn trang. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 106. UI-PUBLIC-0106 — /faqs [Guest] — Kiểm toán state openIndex khi người dùng mở câu #5 rồi gõ tìm kiếm chỉ còn 2 kết quả [UI-PUBLIC-0106]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 106 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0106 |
| 3 | **Tên kiểm thử** | /faqs [Guest] — Kiểm toán state openIndex khi người dùng mở câu #5 rồi gõ tìm kiếm chỉ còn 2 kết quả [UI-PUBLIC-0106] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Guest: Kiểm toán state openIndex khi người dùng mở câu #5 rồi gõ tìm kiếm chỉ còn 2 kết quả. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Kiểm toán state openIndex khi người dùng mở câu #5 rồi gõ tìm kiếm chỉ còn 2 kết quả (openIndex=4 -> searchQuery thu hẹp mảng còn 2 phần tử).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Guest'; isAuthenticated=False; openIndex=4 -> searchQuery thu hẹp mảng còn 2 phần tử |
| 8 | **Kết quả mong đợi** | Trang không văng lỗi out-of-bounds; kiểm tra hiển thị nhất quán khi xóa bộ lọc. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 107. UI-PUBLIC-0107 — /faqs [Member active] — Kiểm toán state openIndex khi người dùng mở câu #5 rồi gõ tìm kiếm chỉ còn 2 kết quả [UI-PUBLIC-0107]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 107 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0107 |
| 3 | **Tên kiểm thử** | /faqs [Member active] — Kiểm toán state openIndex khi người dùng mở câu #5 rồi gõ tìm kiếm chỉ còn 2 kết quả [UI-PUBLIC-0107] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Member active: Kiểm toán state openIndex khi người dùng mở câu #5 rồi gõ tìm kiếm chỉ còn 2 kết quả. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Kiểm toán state openIndex khi người dùng mở câu #5 rồi gõ tìm kiếm chỉ còn 2 kết quả (openIndex=4 -> searchQuery thu hẹp mảng còn 2 phần tử).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Member active'; isAuthenticated=True; openIndex=4 -> searchQuery thu hẹp mảng còn 2 phần tử |
| 8 | **Kết quả mong đợi** | Trang không văng lỗi out-of-bounds; kiểm tra hiển thị nhất quán khi xóa bộ lọc. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 108. UI-PUBLIC-0108 — /faqs [Admin] — Kiểm toán state openIndex khi người dùng mở câu #5 rồi gõ tìm kiếm chỉ còn 2 kết quả [UI-PUBLIC-0108]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 108 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0108 |
| 3 | **Tên kiểm thử** | /faqs [Admin] — Kiểm toán state openIndex khi người dùng mở câu #5 rồi gõ tìm kiếm chỉ còn 2 kết quả [UI-PUBLIC-0108] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Admin: Kiểm toán state openIndex khi người dùng mở câu #5 rồi gõ tìm kiếm chỉ còn 2 kết quả. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Kiểm toán state openIndex khi người dùng mở câu #5 rồi gõ tìm kiếm chỉ còn 2 kết quả (openIndex=4 -> searchQuery thu hẹp mảng còn 2 phần tử).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Admin'; isAuthenticated=True; openIndex=4 -> searchQuery thu hẹp mảng còn 2 phần tử |
| 8 | **Kết quả mong đợi** | Trang không văng lỗi out-of-bounds; kiểm tra hiển thị nhất quán khi xóa bộ lọc. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 109. UI-PUBLIC-0109 — /faqs [Guest] — Xóa trắng ô tìm kiếm FAQ khôi phục ngay lập tức đủ 7 câu hỏi gốc [UI-PUBLIC-0109]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 109 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0109 |
| 3 | **Tên kiểm thử** | /faqs [Guest] — Xóa trắng ô tìm kiếm FAQ khôi phục ngay lập tức đủ 7 câu hỏi gốc [UI-PUBLIC-0109] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Guest: Xóa trắng ô tìm kiếm FAQ khôi phục ngay lập tức đủ 7 câu hỏi gốc. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Xóa trắng ô tìm kiếm FAQ khôi phục ngay lập tức đủ 7 câu hỏi gốc (Gõ 'contest' -> xóa sạch input).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Guest'; isAuthenticated=False; Gõ 'contest' -> xóa sạch input |
| 8 | **Kết quả mong đợi** | Danh sách lập tức hiển thị lại đầy đủ 7 câu hỏi ban đầu. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 110. UI-PUBLIC-0110 — /faqs [Member active] — Xóa trắng ô tìm kiếm FAQ khôi phục ngay lập tức đủ 7 câu hỏi gốc [UI-PUBLIC-0110]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 110 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0110 |
| 3 | **Tên kiểm thử** | /faqs [Member active] — Xóa trắng ô tìm kiếm FAQ khôi phục ngay lập tức đủ 7 câu hỏi gốc [UI-PUBLIC-0110] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Member active: Xóa trắng ô tìm kiếm FAQ khôi phục ngay lập tức đủ 7 câu hỏi gốc. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Xóa trắng ô tìm kiếm FAQ khôi phục ngay lập tức đủ 7 câu hỏi gốc (Gõ 'contest' -> xóa sạch input).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Member active'; isAuthenticated=True; Gõ 'contest' -> xóa sạch input |
| 8 | **Kết quả mong đợi** | Danh sách lập tức hiển thị lại đầy đủ 7 câu hỏi ban đầu. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 111. UI-PUBLIC-0111 — /faqs [Admin] — Xóa trắng ô tìm kiếm FAQ khôi phục ngay lập tức đủ 7 câu hỏi gốc [UI-PUBLIC-0111]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 111 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0111 |
| 3 | **Tên kiểm thử** | /faqs [Admin] — Xóa trắng ô tìm kiếm FAQ khôi phục ngay lập tức đủ 7 câu hỏi gốc [UI-PUBLIC-0111] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Admin: Xóa trắng ô tìm kiếm FAQ khôi phục ngay lập tức đủ 7 câu hỏi gốc. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Xóa trắng ô tìm kiếm FAQ khôi phục ngay lập tức đủ 7 câu hỏi gốc (Gõ 'contest' -> xóa sạch input).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Admin'; isAuthenticated=True; Gõ 'contest' -> xóa sạch input |
| 8 | **Kết quả mong đợi** | Danh sách lập tức hiển thị lại đầy đủ 7 câu hỏi ban đầu. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 112. UI-PUBLIC-0112 — /faqs [Guest] — Responsive trang /faqs trên Mobile 360px / Tablet 768px / Desktop 1280px [UI-PUBLIC-0112]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 112 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0112 |
| 3 | **Tên kiểm thử** | /faqs [Guest] — Responsive trang /faqs trên Mobile 360px / Tablet 768px / Desktop 1280px [UI-PUBLIC-0112] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Guest: Responsive trang /faqs trên Mobile 360px / Tablet 768px / Desktop 1280px. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Responsive trang /faqs trên Mobile 360px / Tablet 768px / Desktop 1280px (Viewport 360/768/1280).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Guest'; isAuthenticated=False; Viewport 360/768/1280 |
| 8 | **Kết quả mong đợi** | Các topic chip tự xuống dòng (flex-wrap), nút câu hỏi không tràn ngang ở 360px. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 113. UI-PUBLIC-0113 — /faqs [Member active] — Responsive trang /faqs trên Mobile 360px / Tablet 768px / Desktop 1280px [UI-PUBLIC-0113]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 113 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0113 |
| 3 | **Tên kiểm thử** | /faqs [Member active] — Responsive trang /faqs trên Mobile 360px / Tablet 768px / Desktop 1280px [UI-PUBLIC-0113] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Member active: Responsive trang /faqs trên Mobile 360px / Tablet 768px / Desktop 1280px. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Responsive trang /faqs trên Mobile 360px / Tablet 768px / Desktop 1280px (Viewport 360/768/1280).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Member active'; isAuthenticated=True; Viewport 360/768/1280 |
| 8 | **Kết quả mong đợi** | Các topic chip tự xuống dòng (flex-wrap), nút câu hỏi không tràn ngang ở 360px. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 114. UI-PUBLIC-0114 — /faqs [Admin] — Responsive trang /faqs trên Mobile 360px / Tablet 768px / Desktop 1280px [UI-PUBLIC-0114]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 114 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0114 |
| 3 | **Tên kiểm thử** | /faqs [Admin] — Responsive trang /faqs trên Mobile 360px / Tablet 768px / Desktop 1280px [UI-PUBLIC-0114] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Admin: Responsive trang /faqs trên Mobile 360px / Tablet 768px / Desktop 1280px. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Responsive trang /faqs trên Mobile 360px / Tablet 768px / Desktop 1280px (Viewport 360/768/1280).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Admin'; isAuthenticated=True; Viewport 360/768/1280 |
| 8 | **Kết quả mong đợi** | Các topic chip tự xuống dòng (flex-wrap), nút câu hỏi không tràn ngang ở 360px. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 115. UI-PUBLIC-0115 — /faqs [Guest] — Đối chiếu đủ 7 chủ đề FAQ cốt lõi theo SRS (đăng ký, mức phí $10/$100, nội dung free/paid, thi nấu ăn, liên hệ) [UI-PUBLIC-0115]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 115 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0115 |
| 3 | **Tên kiểm thử** | /faqs [Guest] — Đối chiếu đủ 7 chủ đề FAQ cốt lõi theo SRS (đăng ký, mức phí $10/$100, nội dung free/paid, thi nấu ăn, liên hệ) [UI-PUBLIC-0115] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Guest: Đối chiếu đủ 7 chủ đề FAQ cốt lõi theo SRS (đăng ký, mức phí $10/$100, nội dung free/paid, thi nấu ăn, liên hệ). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Đối chiếu đủ 7 chủ đề FAQ cốt lõi theo SRS (đăng ký, mức phí $10/$100, nội dung free/paid, thi nấu ăn, liên hệ) (Seed 7 FAQ records chuẩn SRS).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Guest'; isAuthenticated=False; Seed 7 FAQ records chuẩn SRS |
| 8 | **Kết quả mong đợi** | Tất cả câu hỏi và câu trả lời khớp chính xác dữ liệu từ API. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 116. UI-PUBLIC-0116 — /faqs [Member active] — Đối chiếu đủ 7 chủ đề FAQ cốt lõi theo SRS (đăng ký, mức phí $10/$100, nội dung free/paid, thi nấu ăn, liên hệ) [UI-PUBLIC-0116]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 116 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0116 |
| 3 | **Tên kiểm thử** | /faqs [Member active] — Đối chiếu đủ 7 chủ đề FAQ cốt lõi theo SRS (đăng ký, mức phí $10/$100, nội dung free/paid, thi nấu ăn, liên hệ) [UI-PUBLIC-0116] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Member active: Đối chiếu đủ 7 chủ đề FAQ cốt lõi theo SRS (đăng ký, mức phí $10/$100, nội dung free/paid, thi nấu ăn, liên hệ). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Đối chiếu đủ 7 chủ đề FAQ cốt lõi theo SRS (đăng ký, mức phí $10/$100, nội dung free/paid, thi nấu ăn, liên hệ) (Seed 7 FAQ records chuẩn SRS).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Member active'; isAuthenticated=True; Seed 7 FAQ records chuẩn SRS |
| 8 | **Kết quả mong đợi** | Tất cả câu hỏi và câu trả lời khớp chính xác dữ liệu từ API. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 117. UI-PUBLIC-0117 — /faqs [Admin] — Đối chiếu đủ 7 chủ đề FAQ cốt lõi theo SRS (đăng ký, mức phí $10/$100, nội dung free/paid, thi nấu ăn, liên hệ) [UI-PUBLIC-0117]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 117 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0117 |
| 3 | **Tên kiểm thử** | /faqs [Admin] — Đối chiếu đủ 7 chủ đề FAQ cốt lõi theo SRS (đăng ký, mức phí $10/$100, nội dung free/paid, thi nấu ăn, liên hệ) [UI-PUBLIC-0117] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Admin: Đối chiếu đủ 7 chủ đề FAQ cốt lõi theo SRS (đăng ký, mức phí $10/$100, nội dung free/paid, thi nấu ăn, liên hệ). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Đối chiếu đủ 7 chủ đề FAQ cốt lõi theo SRS (đăng ký, mức phí $10/$100, nội dung free/paid, thi nấu ăn, liên hệ) (Seed 7 FAQ records chuẩn SRS).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Admin'; isAuthenticated=True; Seed 7 FAQ records chuẩn SRS |
| 8 | **Kết quả mong đợi** | Tất cả câu hỏi và câu trả lời khớp chính xác dữ liệu từ API. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 118. UI-PUBLIC-0118 — /faqs [Guest] — Unmount FaqPage khi request GET /api/faqs chưa hoàn tất (isMounted=false) không gây cảnh báo React [UI-PUBLIC-0118]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 118 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0118 |
| 3 | **Tên kiểm thử** | /faqs [Guest] — Unmount FaqPage khi request GET /api/faqs chưa hoàn tất (isMounted=false) không gây cảnh báo React [UI-PUBLIC-0118] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Guest: Unmount FaqPage khi request GET /api/faqs chưa hoàn tất (isMounted=false) không gây cảnh báo React. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Unmount FaqPage khi request GET /api/faqs chưa hoàn tất (isMounted=false) không gây cảnh báo React (Mở /faqs -> chuyển ngay sang /recipes).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Guest'; isAuthenticated=False; Mở /faqs -> chuyển ngay sang /recipes |
| 8 | **Kết quả mong đợi** | Biến cờ isMounted=false ngăn gọi setState sau khi component đã unmount. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 119. UI-PUBLIC-0119 — /faqs [Member active] — Unmount FaqPage khi request GET /api/faqs chưa hoàn tất (isMounted=false) không gây cảnh báo React [UI-PUBLIC-0119]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 119 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0119 |
| 3 | **Tên kiểm thử** | /faqs [Member active] — Unmount FaqPage khi request GET /api/faqs chưa hoàn tất (isMounted=false) không gây cảnh báo React [UI-PUBLIC-0119] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Member active: Unmount FaqPage khi request GET /api/faqs chưa hoàn tất (isMounted=false) không gây cảnh báo React. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Unmount FaqPage khi request GET /api/faqs chưa hoàn tất (isMounted=false) không gây cảnh báo React (Mở /faqs -> chuyển ngay sang /recipes).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Member active'; isAuthenticated=True; Mở /faqs -> chuyển ngay sang /recipes |
| 8 | **Kết quả mong đợi** | Biến cờ isMounted=false ngăn gọi setState sau khi component đã unmount. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 120. UI-PUBLIC-0120 — /faqs [Admin] — Unmount FaqPage khi request GET /api/faqs chưa hoàn tất (isMounted=false) không gây cảnh báo React [UI-PUBLIC-0120]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 120 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0120 |
| 3 | **Tên kiểm thử** | /faqs [Admin] — Unmount FaqPage khi request GET /api/faqs chưa hoàn tất (isMounted=false) không gây cảnh báo React [UI-PUBLIC-0120] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang câu hỏi thường gặp (/faqs) với vai trò Admin: Unmount FaqPage khi request GET /api/faqs chưa hoàn tất (isMounted=false) không gây cảnh báo React. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /faqs dưới phiên Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Unmount FaqPage khi request GET /api/faqs chưa hoàn tất (isMounted=false) không gây cảnh báo React (Mở /faqs -> chuyển ngay sang /recipes).<br>3. Kiểm tra accordion, bộ lọc và thanh điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/faqs'; actor='Admin'; isAuthenticated=True; Mở /faqs -> chuyển ngay sang /recipes |
| 8 | **Kết quả mong đợi** | Biến cờ isMounted=false ngăn gọi setState sau khi component đã unmount. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 121. UI-PUBLIC-0121 — Public UI [Guest] — Gửi góp ý website thành công trên /feedback (POST /api/feedbacks -> 201) [UI-PUBLIC-0121]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 121 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0121 |
| 3 | **Tên kiểm thử** | Public UI [Guest] — Gửi góp ý website thành công trên /feedback (POST /api/feedbacks -> 201) [UI-PUBLIC-0121] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Guest: Gửi góp ý website thành công trên /feedback (POST /api/feedbacks -> 201). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest (isAuthenticated=False).<br>2. Mở trang mục tiêu và thực hiện: Gửi góp ý website thành công trên /feedback (POST /api/feedbacks -> 201) (POST /api/feedbacks -> 201 Created).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Guest'; isAuthenticated=False; POST /api/feedbacks -> 201 Created |
| 8 | **Kết quả mong đợi** | Guest điền senderName, senderEmail, comment -> gửi POST /api/feedbacks với recipeId=null -> nhận 201, hiển thị 'Feedback Received!' và reset trắng cả 3 trường. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 122. UI-PUBLIC-0122 — Public UI [Member active] — Gửi góp ý website thành công trên /feedback (POST /api/feedbacks -> 201) [UI-PUBLIC-0122]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 122 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0122 |
| 3 | **Tên kiểm thử** | Public UI [Member active] — Gửi góp ý website thành công trên /feedback (POST /api/feedbacks -> 201) [UI-PUBLIC-0122] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Member active: Gửi góp ý website thành công trên /feedback (POST /api/feedbacks -> 201). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member active (isAuthenticated=True).<br>2. Mở trang mục tiêu và thực hiện: Gửi góp ý website thành công trên /feedback (POST /api/feedbacks -> 201) (POST /api/feedbacks -> 201 Created).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Member active'; isAuthenticated=True; POST /api/feedbacks -> 201 Created |
| 8 | **Kết quả mong đợi** | Member active chỉ cần nhập comment -> gửi POST /api/feedbacks với recipeId=null và senderName/senderEmail lấy tự động từ hồ sơ Member active -> nhận 201, hiện 'Feedback Received!' và xóa trắng ô comment. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 123. UI-PUBLIC-0123 — Public UI [Admin] — Gửi góp ý website thành công trên /feedback (POST /api/feedbacks -> 201) [UI-PUBLIC-0123]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 123 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0123 |
| 3 | **Tên kiểm thử** | Public UI [Admin] — Gửi góp ý website thành công trên /feedback (POST /api/feedbacks -> 201) [UI-PUBLIC-0123] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Admin: Gửi góp ý website thành công trên /feedback (POST /api/feedbacks -> 201). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Admin (isAuthenticated=True).<br>2. Mở trang mục tiêu và thực hiện: Gửi góp ý website thành công trên /feedback (POST /api/feedbacks -> 201) (POST /api/feedbacks -> 201 Created).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Admin'; isAuthenticated=True; POST /api/feedbacks -> 201 Created |
| 8 | **Kết quả mong đợi** | Admin chỉ cần nhập comment -> gửi POST /api/feedbacks với recipeId=null và senderName/senderEmail lấy tự động từ hồ sơ Admin -> nhận 201, hiện 'Feedback Received!' và xóa trắng ô comment. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 124. UI-PUBLIC-0124 — Public UI [Guest] — Hiển thị vùng định danh người gửi trên /feedback theo trạng thái đăng nhập [UI-PUBLIC-0124]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 124 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0124 |
| 3 | **Tên kiểm thử** | Public UI [Guest] — Hiển thị vùng định danh người gửi trên /feedback theo trạng thái đăng nhập [UI-PUBLIC-0124] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Guest: Hiển thị vùng định danh người gửi trên /feedback theo trạng thái đăng nhập. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest (isAuthenticated=False).<br>2. Mở trang mục tiêu và thực hiện: Hiển thị vùng định danh người gửi trên /feedback theo trạng thái đăng nhập (Mở /feedback và kiểm tra các trường định danh).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Guest'; isAuthenticated=False; Mở /feedback và kiểm tra các trường định danh |
| 8 | **Kết quả mong đợi** | Với Guest (isAuthenticated=false), form hiển thị 2 ô nhập 'Your Name' và 'Your Email Address', không hiện banner thành viên đã đăng nhập. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 125. UI-PUBLIC-0125 — Public UI [Member active] — Hiển thị vùng định danh người gửi trên /feedback theo trạng thái đăng nhập [UI-PUBLIC-0125]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 125 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0125 |
| 3 | **Tên kiểm thử** | Public UI [Member active] — Hiển thị vùng định danh người gửi trên /feedback theo trạng thái đăng nhập [UI-PUBLIC-0125] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Member active: Hiển thị vùng định danh người gửi trên /feedback theo trạng thái đăng nhập. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member active (isAuthenticated=True).<br>2. Mở trang mục tiêu và thực hiện: Hiển thị vùng định danh người gửi trên /feedback theo trạng thái đăng nhập (Mở /feedback và kiểm tra các trường định danh).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Member active'; isAuthenticated=True; Mở /feedback và kiểm tra các trường định danh |
| 8 | **Kết quả mong đợi** | Với Member active (isAuthenticated=true), form ẩn 2 ô Name/Email, hiển thị banner 'Submitting as registered member' kèm đúng tên và email của Member active. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 126. UI-PUBLIC-0126 — Public UI [Admin] — Hiển thị vùng định danh người gửi trên /feedback theo trạng thái đăng nhập [UI-PUBLIC-0126]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 126 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0126 |
| 3 | **Tên kiểm thử** | Public UI [Admin] — Hiển thị vùng định danh người gửi trên /feedback theo trạng thái đăng nhập [UI-PUBLIC-0126] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Admin: Hiển thị vùng định danh người gửi trên /feedback theo trạng thái đăng nhập. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Admin (isAuthenticated=True).<br>2. Mở trang mục tiêu và thực hiện: Hiển thị vùng định danh người gửi trên /feedback theo trạng thái đăng nhập (Mở /feedback và kiểm tra các trường định danh).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Admin'; isAuthenticated=True; Mở /feedback và kiểm tra các trường định danh |
| 8 | **Kết quả mong đợi** | Với Admin (isAuthenticated=true), form ẩn 2 ô Name/Email, hiển thị banner 'Submitting as registered member' kèm đúng tên và email của Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 127. UI-PUBLIC-0127 — Public UI [Guest] — Validation /feedback: chặn gửi khi nội dung góp ý trống hoặc toàn khoảng trắng [UI-PUBLIC-0127]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 127 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0127 |
| 3 | **Tên kiểm thử** | Public UI [Guest] — Validation /feedback: chặn gửi khi nội dung góp ý trống hoặc toàn khoảng trắng [UI-PUBLIC-0127] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Guest: Validation /feedback: chặn gửi khi nội dung góp ý trống hoặc toàn khoảng trắng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest (isAuthenticated=False).<br>2. Mở trang mục tiêu và thực hiện: Validation /feedback: chặn gửi khi nội dung góp ý trống hoặc toàn khoảng trắng (comment='   ').<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Guest'; isAuthenticated=False; comment='   ' |
| 8 | **Kết quả mong đợi** | Hiện 'Please write your feedback message.'; không phát sinh request POST /api/feedbacks. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 128. UI-PUBLIC-0128 — Public UI [Member active] — Validation /feedback: chặn gửi khi nội dung góp ý trống hoặc toàn khoảng trắng [UI-PUBLIC-0128]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 128 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0128 |
| 3 | **Tên kiểm thử** | Public UI [Member active] — Validation /feedback: chặn gửi khi nội dung góp ý trống hoặc toàn khoảng trắng [UI-PUBLIC-0128] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Member active: Validation /feedback: chặn gửi khi nội dung góp ý trống hoặc toàn khoảng trắng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member active (isAuthenticated=True).<br>2. Mở trang mục tiêu và thực hiện: Validation /feedback: chặn gửi khi nội dung góp ý trống hoặc toàn khoảng trắng (comment='   ').<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Member active'; isAuthenticated=True; comment='   ' |
| 8 | **Kết quả mong đợi** | Hiện 'Please write your feedback message.'; không phát sinh request POST /api/feedbacks. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 129. UI-PUBLIC-0129 — Public UI [Admin] — Validation /feedback: chặn gửi khi nội dung góp ý trống hoặc toàn khoảng trắng [UI-PUBLIC-0129]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 129 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0129 |
| 3 | **Tên kiểm thử** | Public UI [Admin] — Validation /feedback: chặn gửi khi nội dung góp ý trống hoặc toàn khoảng trắng [UI-PUBLIC-0129] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Admin: Validation /feedback: chặn gửi khi nội dung góp ý trống hoặc toàn khoảng trắng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Admin (isAuthenticated=True).<br>2. Mở trang mục tiêu và thực hiện: Validation /feedback: chặn gửi khi nội dung góp ý trống hoặc toàn khoảng trắng (comment='   ').<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Admin'; isAuthenticated=True; comment='   ' |
| 8 | **Kết quả mong đợi** | Hiện 'Please write your feedback message.'; không phát sinh request POST /api/feedbacks. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 130. UI-PUBLIC-0130 — Public UI [Guest] — Kiểm tra ràng buộc trường Tên người gửi (senderName) khi gửi góp ý trên /feedback [UI-PUBLIC-0130]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 130 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0130 |
| 3 | **Tên kiểm thử** | Public UI [Guest] — Kiểm tra ràng buộc trường Tên người gửi (senderName) khi gửi góp ý trên /feedback [UI-PUBLIC-0130] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Guest: Kiểm tra ràng buộc trường Tên người gửi (senderName) khi gửi góp ý trên /feedback. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest (isAuthenticated=False).<br>2. Mở trang mục tiêu và thực hiện: Kiểm tra ràng buộc trường Tên người gửi (senderName) khi gửi góp ý trên /feedback (Kiểm tra giá trị senderName trước khi gọi POST /api/feedbacks).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Guest'; isAuthenticated=False; Kiểm tra giá trị senderName trước khi gọi POST /api/feedbacks |
| 8 | **Kết quả mong đợi** | Với Guest, để trống hoặc nhập toàn khoảng trắng vào senderName bị chặn ngay ở client với thông báo 'Please provide your name.' và không gọi API. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 131. UI-PUBLIC-0131 — Public UI [Member active] — Kiểm tra ràng buộc trường Tên người gửi (senderName) khi gửi góp ý trên /feedback [UI-PUBLIC-0131]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 131 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0131 |
| 3 | **Tên kiểm thử** | Public UI [Member active] — Kiểm tra ràng buộc trường Tên người gửi (senderName) khi gửi góp ý trên /feedback [UI-PUBLIC-0131] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Member active: Kiểm tra ràng buộc trường Tên người gửi (senderName) khi gửi góp ý trên /feedback. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member active (isAuthenticated=True).<br>2. Mở trang mục tiêu và thực hiện: Kiểm tra ràng buộc trường Tên người gửi (senderName) khi gửi góp ý trên /feedback (Kiểm tra giá trị senderName trước khi gọi POST /api/feedbacks).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Member active'; isAuthenticated=True; Kiểm tra giá trị senderName trước khi gọi POST /api/feedbacks |
| 8 | **Kết quả mong đợi** | Với Member active, trường senderName tự lấy từ user.fullName \|\| user.username của AuthContext nên luôn có định danh hợp lệ mà không cần ô nhập thủ công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 132. UI-PUBLIC-0132 — Public UI [Admin] — Kiểm tra ràng buộc trường Tên người gửi (senderName) khi gửi góp ý trên /feedback [UI-PUBLIC-0132]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 132 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0132 |
| 3 | **Tên kiểm thử** | Public UI [Admin] — Kiểm tra ràng buộc trường Tên người gửi (senderName) khi gửi góp ý trên /feedback [UI-PUBLIC-0132] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Admin: Kiểm tra ràng buộc trường Tên người gửi (senderName) khi gửi góp ý trên /feedback. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Admin (isAuthenticated=True).<br>2. Mở trang mục tiêu và thực hiện: Kiểm tra ràng buộc trường Tên người gửi (senderName) khi gửi góp ý trên /feedback (Kiểm tra giá trị senderName trước khi gọi POST /api/feedbacks).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Admin'; isAuthenticated=True; Kiểm tra giá trị senderName trước khi gọi POST /api/feedbacks |
| 8 | **Kết quả mong đợi** | Với Admin, trường senderName tự lấy từ user.fullName \|\| user.username của AuthContext nên luôn có định danh hợp lệ mà không cần ô nhập thủ công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 133. UI-PUBLIC-0133 — Public UI [Guest] — Kiểm tra ràng buộc trường Email người gửi (senderEmail) khi gửi góp ý trên /feedback [UI-PUBLIC-0133]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 133 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0133 |
| 3 | **Tên kiểm thử** | Public UI [Guest] — Kiểm tra ràng buộc trường Email người gửi (senderEmail) khi gửi góp ý trên /feedback [UI-PUBLIC-0133] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Guest: Kiểm tra ràng buộc trường Email người gửi (senderEmail) khi gửi góp ý trên /feedback. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest (isAuthenticated=False).<br>2. Mở trang mục tiêu và thực hiện: Kiểm tra ràng buộc trường Email người gửi (senderEmail) khi gửi góp ý trên /feedback (Kiểm tra giá trị senderEmail trước khi gọi POST /api/feedbacks).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Guest'; isAuthenticated=False; Kiểm tra giá trị senderEmail trước khi gọi POST /api/feedbacks |
| 8 | **Kết quả mong đợi** | Với Guest, để trống hoặc nhập toàn khoảng trắng vào senderEmail bị chặn ngay ở client với thông báo 'Please provide your email address.' và không gọi API. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 134. UI-PUBLIC-0134 — Public UI [Member active] — Kiểm tra ràng buộc trường Email người gửi (senderEmail) khi gửi góp ý trên /feedback [UI-PUBLIC-0134]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 134 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0134 |
| 3 | **Tên kiểm thử** | Public UI [Member active] — Kiểm tra ràng buộc trường Email người gửi (senderEmail) khi gửi góp ý trên /feedback [UI-PUBLIC-0134] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Member active: Kiểm tra ràng buộc trường Email người gửi (senderEmail) khi gửi góp ý trên /feedback. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member active (isAuthenticated=True).<br>2. Mở trang mục tiêu và thực hiện: Kiểm tra ràng buộc trường Email người gửi (senderEmail) khi gửi góp ý trên /feedback (Kiểm tra giá trị senderEmail trước khi gọi POST /api/feedbacks).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Member active'; isAuthenticated=True; Kiểm tra giá trị senderEmail trước khi gọi POST /api/feedbacks |
| 8 | **Kết quả mong đợi** | Với Member active, trường senderEmail tự gắn bằng user.email đã xác thực của phiên Member active; nếu backend trả 400 do email hồ sơ lỗi thì UI hiện role='alert' an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 135. UI-PUBLIC-0135 — Public UI [Admin] — Kiểm tra ràng buộc trường Email người gửi (senderEmail) khi gửi góp ý trên /feedback [UI-PUBLIC-0135]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 135 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0135 |
| 3 | **Tên kiểm thử** | Public UI [Admin] — Kiểm tra ràng buộc trường Email người gửi (senderEmail) khi gửi góp ý trên /feedback [UI-PUBLIC-0135] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Admin: Kiểm tra ràng buộc trường Email người gửi (senderEmail) khi gửi góp ý trên /feedback. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Admin (isAuthenticated=True).<br>2. Mở trang mục tiêu và thực hiện: Kiểm tra ràng buộc trường Email người gửi (senderEmail) khi gửi góp ý trên /feedback (Kiểm tra giá trị senderEmail trước khi gọi POST /api/feedbacks).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Admin'; isAuthenticated=True; Kiểm tra giá trị senderEmail trước khi gọi POST /api/feedbacks |
| 8 | **Kết quả mong đợi** | Với Admin, trường senderEmail tự gắn bằng user.email đã xác thực của phiên Admin; nếu backend trả 400 do email hồ sơ lỗi thì UI hiện role='alert' an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 136. UI-PUBLIC-0136 — Public UI [Guest] — Kiểm toán Accessibility FeedbackPage: liên kết <label htmlFor> với input/textarea đang hiển thị [UI-PUBLIC-0136]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 136 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0136 |
| 3 | **Tên kiểm thử** | Public UI [Guest] — Kiểm toán Accessibility FeedbackPage: liên kết <label htmlFor> với input/textarea đang hiển thị [UI-PUBLIC-0136] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Guest: Kiểm toán Accessibility FeedbackPage: liên kết <label htmlFor> với input/textarea đang hiển thị. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest (isAuthenticated=False).<br>2. Mở trang mục tiêu và thực hiện: Kiểm toán Accessibility FeedbackPage: liên kết <label htmlFor> với input/textarea đang hiển thị (Inspect các thẻ <label> trên FeedbackPage.jsx L120-156).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Guest'; isAuthenticated=False; Inspect các thẻ <label> trên FeedbackPage.jsx L120-156 |
| 8 | **Kết quả mong đợi** | Kiểm toán Senior QA ở chế độ Guest: cả 3 thẻ <label> đang hiển thị (Your Name, Your Email Address, Your Comments) trên FeedbackPage.jsx chưa gắn htmlFor/id — ghi nhận defect A11y. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 137. UI-PUBLIC-0137 — Public UI [Member active] — Kiểm toán Accessibility FeedbackPage: liên kết <label htmlFor> với input/textarea đang hiển thị [UI-PUBLIC-0137]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 137 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0137 |
| 3 | **Tên kiểm thử** | Public UI [Member active] — Kiểm toán Accessibility FeedbackPage: liên kết <label htmlFor> với input/textarea đang hiển thị [UI-PUBLIC-0137] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Member active: Kiểm toán Accessibility FeedbackPage: liên kết <label htmlFor> với input/textarea đang hiển thị. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member active (isAuthenticated=True).<br>2. Mở trang mục tiêu và thực hiện: Kiểm toán Accessibility FeedbackPage: liên kết <label htmlFor> với input/textarea đang hiển thị (Inspect các thẻ <label> trên FeedbackPage.jsx L120-156).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Member active'; isAuthenticated=True; Inspect các thẻ <label> trên FeedbackPage.jsx L120-156 |
| 8 | **Kết quả mong đợi** | Kiểm toán Senior QA ở chế độ Member active: 2 ô Name/Email đã ẩn, thẻ <label> 'Your Comments' của textarea góp ý chưa gắn htmlFor/id — ghi nhận defect A11y cần khắc phục. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 138. UI-PUBLIC-0138 — Public UI [Admin] — Kiểm toán Accessibility FeedbackPage: liên kết <label htmlFor> với input/textarea đang hiển thị [UI-PUBLIC-0138]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 138 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0138 |
| 3 | **Tên kiểm thử** | Public UI [Admin] — Kiểm toán Accessibility FeedbackPage: liên kết <label htmlFor> với input/textarea đang hiển thị [UI-PUBLIC-0138] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Admin: Kiểm toán Accessibility FeedbackPage: liên kết <label htmlFor> với input/textarea đang hiển thị. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Admin (isAuthenticated=True).<br>2. Mở trang mục tiêu và thực hiện: Kiểm toán Accessibility FeedbackPage: liên kết <label htmlFor> với input/textarea đang hiển thị (Inspect các thẻ <label> trên FeedbackPage.jsx L120-156).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Admin'; isAuthenticated=True; Inspect các thẻ <label> trên FeedbackPage.jsx L120-156 |
| 8 | **Kết quả mong đợi** | Kiểm toán Senior QA ở chế độ Admin: 2 ô Name/Email đã ẩn, thẻ <label> 'Your Comments' của textarea góp ý chưa gắn htmlFor/id — ghi nhận defect A11y cần khắc phục. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 139. UI-PUBLIC-0139 — Public UI [Guest] — Lỗi API POST /api/feedbacks trả 400 (kèm errors[0]) hoặc 500 hiển thị đúng thông báo lỗi [UI-PUBLIC-0139]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 139 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0139 |
| 3 | **Tên kiểm thử** | Public UI [Guest] — Lỗi API POST /api/feedbacks trả 400 (kèm errors[0]) hoặc 500 hiển thị đúng thông báo lỗi [UI-PUBLIC-0139] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Guest: Lỗi API POST /api/feedbacks trả 400 (kèm errors[0]) hoặc 500 hiển thị đúng thông báo lỗi. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest (isAuthenticated=False).<br>2. Mở trang mục tiêu và thực hiện: Lỗi API POST /api/feedbacks trả 400 (kèm errors[0]) hoặc 500 hiển thị đúng thông báo lỗi (POST /feedbacks -> 400 {errors:['Comment is too short']}).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Guest'; isAuthenticated=False; POST /feedbacks -> 400 {errors:['Comment is too short']} |
| 8 | **Kết quả mong đợi** | Ưu tiên đọc message -> errors[0] -> fallback; hiện 'Comment is too short' và giữ nguyên nội dung người dùng đã nhập. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 140. UI-PUBLIC-0140 — Public UI [Member active] — Lỗi API POST /api/feedbacks trả 400 (kèm errors[0]) hoặc 500 hiển thị đúng thông báo lỗi [UI-PUBLIC-0140]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 140 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0140 |
| 3 | **Tên kiểm thử** | Public UI [Member active] — Lỗi API POST /api/feedbacks trả 400 (kèm errors[0]) hoặc 500 hiển thị đúng thông báo lỗi [UI-PUBLIC-0140] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Member active: Lỗi API POST /api/feedbacks trả 400 (kèm errors[0]) hoặc 500 hiển thị đúng thông báo lỗi. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member active (isAuthenticated=True).<br>2. Mở trang mục tiêu và thực hiện: Lỗi API POST /api/feedbacks trả 400 (kèm errors[0]) hoặc 500 hiển thị đúng thông báo lỗi (POST /feedbacks -> 400 {errors:['Comment is too short']}).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Member active'; isAuthenticated=True; POST /feedbacks -> 400 {errors:['Comment is too short']} |
| 8 | **Kết quả mong đợi** | Ưu tiên đọc message -> errors[0] -> fallback; hiện 'Comment is too short' và giữ nguyên nội dung người dùng đã nhập. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 141. UI-PUBLIC-0141 — Public UI [Admin] — Lỗi API POST /api/feedbacks trả 400 (kèm errors[0]) hoặc 500 hiển thị đúng thông báo lỗi [UI-PUBLIC-0141]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 141 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0141 |
| 3 | **Tên kiểm thử** | Public UI [Admin] — Lỗi API POST /api/feedbacks trả 400 (kèm errors[0]) hoặc 500 hiển thị đúng thông báo lỗi [UI-PUBLIC-0141] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Admin: Lỗi API POST /api/feedbacks trả 400 (kèm errors[0]) hoặc 500 hiển thị đúng thông báo lỗi. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Admin (isAuthenticated=True).<br>2. Mở trang mục tiêu và thực hiện: Lỗi API POST /api/feedbacks trả 400 (kèm errors[0]) hoặc 500 hiển thị đúng thông báo lỗi (POST /feedbacks -> 400 {errors:['Comment is too short']}).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Admin'; isAuthenticated=True; POST /feedbacks -> 400 {errors:['Comment is too short']} |
| 8 | **Kết quả mong đợi** | Ưu tiên đọc message -> errors[0] -> fallback; hiện 'Comment is too short' và giữ nguyên nội dung người dùng đã nhập. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 142. UI-PUBLIC-0142 — Public UI [Guest] — Chống bấm đúp nút Submit Feedback khi submitting=true [UI-PUBLIC-0142]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 142 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0142 |
| 3 | **Tên kiểm thử** | Public UI [Guest] — Chống bấm đúp nút Submit Feedback khi submitting=true [UI-PUBLIC-0142] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Guest: Chống bấm đúp nút Submit Feedback khi submitting=true. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest (isAuthenticated=False).<br>2. Mở trang mục tiêu và thực hiện: Chống bấm đúp nút Submit Feedback khi submitting=true (POST /feedbacks trễ 1000ms -> double click).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Guest'; isAuthenticated=False; POST /feedbacks trễ 1000ms -> double click |
| 8 | **Kết quả mong đợi** | Nút bị disable ngay khi đang gửi; chỉ phát sinh đúng 1 request POST /api/feedbacks. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 143. UI-PUBLIC-0143 — Public UI [Member active] — Chống bấm đúp nút Submit Feedback khi submitting=true [UI-PUBLIC-0143]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 143 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0143 |
| 3 | **Tên kiểm thử** | Public UI [Member active] — Chống bấm đúp nút Submit Feedback khi submitting=true [UI-PUBLIC-0143] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Member active: Chống bấm đúp nút Submit Feedback khi submitting=true. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member active (isAuthenticated=True).<br>2. Mở trang mục tiêu và thực hiện: Chống bấm đúp nút Submit Feedback khi submitting=true (POST /feedbacks trễ 1000ms -> double click).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Member active'; isAuthenticated=True; POST /feedbacks trễ 1000ms -> double click |
| 8 | **Kết quả mong đợi** | Nút bị disable ngay khi đang gửi; chỉ phát sinh đúng 1 request POST /api/feedbacks. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 144. UI-PUBLIC-0144 — Public UI [Admin] — Chống bấm đúp nút Submit Feedback khi submitting=true [UI-PUBLIC-0144]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 144 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0144 |
| 3 | **Tên kiểm thử** | Public UI [Admin] — Chống bấm đúp nút Submit Feedback khi submitting=true [UI-PUBLIC-0144] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Admin: Chống bấm đúp nút Submit Feedback khi submitting=true. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Admin (isAuthenticated=True).<br>2. Mở trang mục tiêu và thực hiện: Chống bấm đúp nút Submit Feedback khi submitting=true (POST /feedbacks trễ 1000ms -> double click).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Admin'; isAuthenticated=True; POST /feedbacks trễ 1000ms -> double click |
| 8 | **Kết quả mong đợi** | Nút bị disable ngay khi đang gửi; chỉ phát sinh đúng 1 request POST /api/feedbacks. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 145. UI-PUBLIC-0145 — Public UI [Guest] — Gửi nội dung góp ý chứa chuỗi XSS sentinel (<script>alert(1)</script>) an toàn [UI-PUBLIC-0145]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 145 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0145 |
| 3 | **Tên kiểm thử** | Public UI [Guest] — Gửi nội dung góp ý chứa chuỗi XSS sentinel (<script>alert(1)</script>) an toàn [UI-PUBLIC-0145] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Guest: Gửi nội dung góp ý chứa chuỗi XSS sentinel (<script>alert(1)</script>) an toàn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest (isAuthenticated=False).<br>2. Mở trang mục tiêu và thực hiện: Gửi nội dung góp ý chứa chuỗi XSS sentinel (<script>alert(1)</script>) an toàn (comment='<script>alert(1)</script>').<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Guest'; isAuthenticated=False; comment='<script>alert(1)</script>' |
| 8 | **Kết quả mong đợi** | Gửi chuỗi literal qua JSON; không thực thi script trên thông báo xác nhận hay giao diện. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 146. UI-PUBLIC-0146 — Public UI [Member active] — Gửi nội dung góp ý chứa chuỗi XSS sentinel (<script>alert(1)</script>) an toàn [UI-PUBLIC-0146]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 146 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0146 |
| 3 | **Tên kiểm thử** | Public UI [Member active] — Gửi nội dung góp ý chứa chuỗi XSS sentinel (<script>alert(1)</script>) an toàn [UI-PUBLIC-0146] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Member active: Gửi nội dung góp ý chứa chuỗi XSS sentinel (<script>alert(1)</script>) an toàn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member active (isAuthenticated=True).<br>2. Mở trang mục tiêu và thực hiện: Gửi nội dung góp ý chứa chuỗi XSS sentinel (<script>alert(1)</script>) an toàn (comment='<script>alert(1)</script>').<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Member active'; isAuthenticated=True; comment='<script>alert(1)</script>' |
| 8 | **Kết quả mong đợi** | Gửi chuỗi literal qua JSON; không thực thi script trên thông báo xác nhận hay giao diện. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 147. UI-PUBLIC-0147 — Public UI [Admin] — Gửi nội dung góp ý chứa chuỗi XSS sentinel (<script>alert(1)</script>) an toàn [UI-PUBLIC-0147]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 147 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0147 |
| 3 | **Tên kiểm thử** | Public UI [Admin] — Gửi nội dung góp ý chứa chuỗi XSS sentinel (<script>alert(1)</script>) an toàn [UI-PUBLIC-0147] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Admin: Gửi nội dung góp ý chứa chuỗi XSS sentinel (<script>alert(1)</script>) an toàn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Admin (isAuthenticated=True).<br>2. Mở trang mục tiêu và thực hiện: Gửi nội dung góp ý chứa chuỗi XSS sentinel (<script>alert(1)</script>) an toàn (comment='<script>alert(1)</script>').<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Admin'; isAuthenticated=True; comment='<script>alert(1)</script>' |
| 8 | **Kết quả mong đợi** | Gửi chuỗi literal qua JSON; không thực thi script trên thông báo xác nhận hay giao diện. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 148. UI-PUBLIC-0148 — Public UI [Guest] — Gửi nội dung góp ý dài 3000 ký tự tiếng Việt có dấu và nhiều dòng [UI-PUBLIC-0148]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 148 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0148 |
| 3 | **Tên kiểm thử** | Public UI [Guest] — Gửi nội dung góp ý dài 3000 ký tự tiếng Việt có dấu và nhiều dòng [UI-PUBLIC-0148] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Guest: Gửi nội dung góp ý dài 3000 ký tự tiếng Việt có dấu và nhiều dòng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest (isAuthenticated=False).<br>2. Mở trang mục tiêu và thực hiện: Gửi nội dung góp ý dài 3000 ký tự tiếng Việt có dấu và nhiều dòng (Long multiline UTF-8 comment (3000 chars)).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Guest'; isAuthenticated=False; Long multiline UTF-8 comment (3000 chars) |
| 8 | **Kết quả mong đợi** | Textarea không vỡ bố cục; xử lý chuẩn phản hồi 201 hoặc thông báo giới hạn độ dài 400 từ server. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 149. UI-PUBLIC-0149 — Public UI [Member active] — Gửi nội dung góp ý dài 3000 ký tự tiếng Việt có dấu và nhiều dòng [UI-PUBLIC-0149]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 149 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0149 |
| 3 | **Tên kiểm thử** | Public UI [Member active] — Gửi nội dung góp ý dài 3000 ký tự tiếng Việt có dấu và nhiều dòng [UI-PUBLIC-0149] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Member active: Gửi nội dung góp ý dài 3000 ký tự tiếng Việt có dấu và nhiều dòng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member active (isAuthenticated=True).<br>2. Mở trang mục tiêu và thực hiện: Gửi nội dung góp ý dài 3000 ký tự tiếng Việt có dấu và nhiều dòng (Long multiline UTF-8 comment (3000 chars)).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Member active'; isAuthenticated=True; Long multiline UTF-8 comment (3000 chars) |
| 8 | **Kết quả mong đợi** | Textarea không vỡ bố cục; xử lý chuẩn phản hồi 201 hoặc thông báo giới hạn độ dài 400 từ server. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 150. UI-PUBLIC-0150 — Public UI [Admin] — Gửi nội dung góp ý dài 3000 ký tự tiếng Việt có dấu và nhiều dòng [UI-PUBLIC-0150]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 150 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0150 |
| 3 | **Tên kiểm thử** | Public UI [Admin] — Gửi nội dung góp ý dài 3000 ký tự tiếng Việt có dấu và nhiều dòng [UI-PUBLIC-0150] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Admin: Gửi nội dung góp ý dài 3000 ký tự tiếng Việt có dấu và nhiều dòng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Admin (isAuthenticated=True).<br>2. Mở trang mục tiêu và thực hiện: Gửi nội dung góp ý dài 3000 ký tự tiếng Việt có dấu và nhiều dòng (Long multiline UTF-8 comment (3000 chars)).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Admin'; isAuthenticated=True; Long multiline UTF-8 comment (3000 chars) |
| 8 | **Kết quả mong đợi** | Textarea không vỡ bố cục; xử lý chuẩn phản hồi 201 hoặc thông báo giới hạn độ dài 400 từ server. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 151. UI-PUBLIC-0151 — Public UI [Guest] — Trang chủ (/) render đầy đủ 7 section (HomeHero, Prologue, Repertoire, Pillars, RecipeShelf, Membership, Academy) [UI-PUBLIC-0151]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 151 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0151 |
| 3 | **Tên kiểm thử** | Public UI [Guest] — Trang chủ (/) render đầy đủ 7 section (HomeHero, Prologue, Repertoire, Pillars, RecipeShelf, Membership, Academy) [UI-PUBLIC-0151] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Guest: Trang chủ (/) render đầy đủ 7 section (HomeHero, Prologue, Repertoire, Pillars, RecipeShelf, Membership, Academy). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest (isAuthenticated=False).<br>2. Mở trang mục tiêu và thực hiện: Trang chủ (/) render đầy đủ 7 section (HomeHero, Prologue, Repertoire, Pillars, RecipeShelf, Membership, Academy) (Mở route '/').<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Guest'; isAuthenticated=False; Mở route '/' |
| 8 | **Kết quả mong đợi** | Tất cả 7 section tải sạch không có lỗi console; CTA điều hướng đúng sang /recipes, /contests. CTA Membership dẫn Guest sang /register để đăng ký gói mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 152. UI-PUBLIC-0152 — Public UI [Member active] — Trang chủ (/) render đầy đủ 7 section (HomeHero, Prologue, Repertoire, Pillars, RecipeShelf, Membership, Academy) [UI-PUBLIC-0152]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 152 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0152 |
| 3 | **Tên kiểm thử** | Public UI [Member active] — Trang chủ (/) render đầy đủ 7 section (HomeHero, Prologue, Repertoire, Pillars, RecipeShelf, Membership, Academy) [UI-PUBLIC-0152] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Member active: Trang chủ (/) render đầy đủ 7 section (HomeHero, Prologue, Repertoire, Pillars, RecipeShelf, Membership, Academy). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member active (isAuthenticated=True).<br>2. Mở trang mục tiêu và thực hiện: Trang chủ (/) render đầy đủ 7 section (HomeHero, Prologue, Repertoire, Pillars, RecipeShelf, Membership, Academy) (Mở route '/').<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Member active'; isAuthenticated=True; Mở route '/' |
| 8 | **Kết quả mong đợi** | Tất cả 7 section tải sạch không có lỗi console; CTA điều hướng đúng sang /recipes, /contests. Phiên Member active duy trì trạng thái đã đăng nhập trên Navbar khi duyệt toàn bộ 7 section trang chủ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 153. UI-PUBLIC-0153 — Public UI [Admin] — Trang chủ (/) render đầy đủ 7 section (HomeHero, Prologue, Repertoire, Pillars, RecipeShelf, Membership, Academy) [UI-PUBLIC-0153]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 153 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0153 |
| 3 | **Tên kiểm thử** | Public UI [Admin] — Trang chủ (/) render đầy đủ 7 section (HomeHero, Prologue, Repertoire, Pillars, RecipeShelf, Membership, Academy) [UI-PUBLIC-0153] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Admin: Trang chủ (/) render đầy đủ 7 section (HomeHero, Prologue, Repertoire, Pillars, RecipeShelf, Membership, Academy). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Admin (isAuthenticated=True).<br>2. Mở trang mục tiêu và thực hiện: Trang chủ (/) render đầy đủ 7 section (HomeHero, Prologue, Repertoire, Pillars, RecipeShelf, Membership, Academy) (Mở route '/').<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Admin'; isAuthenticated=True; Mở route '/' |
| 8 | **Kết quả mong đợi** | Tất cả 7 section tải sạch không có lỗi console; CTA điều hướng đúng sang /recipes, /contests. Phiên Admin duy trì trạng thái đã đăng nhập trên Navbar khi duyệt toàn bộ 7 section trang chủ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 154. UI-PUBLIC-0154 — Public UI [Guest] — Trang chủ (/) khi API công thức nổi bật lỗi 500 vẫn giữ nguyên bố cục tĩnh và fallback an toàn [UI-PUBLIC-0154]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 154 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0154 |
| 3 | **Tên kiểm thử** | Public UI [Guest] — Trang chủ (/) khi API công thức nổi bật lỗi 500 vẫn giữ nguyên bố cục tĩnh và fallback an toàn [UI-PUBLIC-0154] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Guest: Trang chủ (/) khi API công thức nổi bật lỗi 500 vẫn giữ nguyên bố cục tĩnh và fallback an toàn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest (isAuthenticated=False).<br>2. Mở trang mục tiêu và thực hiện: Trang chủ (/) khi API công thức nổi bật lỗi 500 vẫn giữ nguyên bố cục tĩnh và fallback an toàn (GET /api/recipes trên '/' -> 500).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Guest'; isAuthenticated=False; GET /api/recipes trên '/' -> 500 |
| 8 | **Kết quả mong đợi** | Trang chủ không bị trắng màn hình; các section giới thiệu và CTA điều hướng vẫn hoạt động đầy đủ. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 155. UI-PUBLIC-0155 — Public UI [Member active] — Trang chủ (/) khi API công thức nổi bật lỗi 500 vẫn giữ nguyên bố cục tĩnh và fallback an toàn [UI-PUBLIC-0155]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 155 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0155 |
| 3 | **Tên kiểm thử** | Public UI [Member active] — Trang chủ (/) khi API công thức nổi bật lỗi 500 vẫn giữ nguyên bố cục tĩnh và fallback an toàn [UI-PUBLIC-0155] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Member active: Trang chủ (/) khi API công thức nổi bật lỗi 500 vẫn giữ nguyên bố cục tĩnh và fallback an toàn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member active (isAuthenticated=True).<br>2. Mở trang mục tiêu và thực hiện: Trang chủ (/) khi API công thức nổi bật lỗi 500 vẫn giữ nguyên bố cục tĩnh và fallback an toàn (GET /api/recipes trên '/' -> 500).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Member active'; isAuthenticated=True; GET /api/recipes trên '/' -> 500 |
| 8 | **Kết quả mong đợi** | Trang chủ không bị trắng màn hình; các section giới thiệu và CTA điều hướng vẫn hoạt động đầy đủ. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 156. UI-PUBLIC-0156 — Public UI [Admin] — Trang chủ (/) khi API công thức nổi bật lỗi 500 vẫn giữ nguyên bố cục tĩnh và fallback an toàn [UI-PUBLIC-0156]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 156 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0156 |
| 3 | **Tên kiểm thử** | Public UI [Admin] — Trang chủ (/) khi API công thức nổi bật lỗi 500 vẫn giữ nguyên bố cục tĩnh và fallback an toàn [UI-PUBLIC-0156] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Admin: Trang chủ (/) khi API công thức nổi bật lỗi 500 vẫn giữ nguyên bố cục tĩnh và fallback an toàn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Admin (isAuthenticated=True).<br>2. Mở trang mục tiêu và thực hiện: Trang chủ (/) khi API công thức nổi bật lỗi 500 vẫn giữ nguyên bố cục tĩnh và fallback an toàn (GET /api/recipes trên '/' -> 500).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Admin'; isAuthenticated=True; GET /api/recipes trên '/' -> 500 |
| 8 | **Kết quả mong đợi** | Trang chủ không bị trắng màn hình; các section giới thiệu và CTA điều hướng vẫn hoạt động đầy đủ. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 157. UI-PUBLIC-0157 — Public UI [Guest] — Truy cập đường dẫn không tồn tại (/duong-dan-la-123) render NotFoundPage (404) [UI-PUBLIC-0157]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 157 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0157 |
| 3 | **Tên kiểm thử** | Public UI [Guest] — Truy cập đường dẫn không tồn tại (/duong-dan-la-123) render NotFoundPage (404) [UI-PUBLIC-0157] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Guest: Truy cập đường dẫn không tồn tại (/duong-dan-la-123) render NotFoundPage (404). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest (isAuthenticated=False).<br>2. Mở trang mục tiêu và thực hiện: Truy cập đường dẫn không tồn tại (/duong-dan-la-123) render NotFoundPage (404) (Navigate tới '/duong-dan-la-123').<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Guest'; isAuthenticated=False; Navigate tới '/duong-dan-la-123' |
| 8 | **Kết quả mong đợi** | Hiển thị NotFoundPage (404) thân thiện kèm nút quay về trang chủ '/', không gây vòng lặp redirect. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 158. UI-PUBLIC-0158 — Public UI [Member active] — Truy cập đường dẫn không tồn tại (/duong-dan-la-123) render NotFoundPage (404) [UI-PUBLIC-0158]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 158 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0158 |
| 3 | **Tên kiểm thử** | Public UI [Member active] — Truy cập đường dẫn không tồn tại (/duong-dan-la-123) render NotFoundPage (404) [UI-PUBLIC-0158] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Member active: Truy cập đường dẫn không tồn tại (/duong-dan-la-123) render NotFoundPage (404). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member active (isAuthenticated=True).<br>2. Mở trang mục tiêu và thực hiện: Truy cập đường dẫn không tồn tại (/duong-dan-la-123) render NotFoundPage (404) (Navigate tới '/duong-dan-la-123').<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Member active'; isAuthenticated=True; Navigate tới '/duong-dan-la-123' |
| 8 | **Kết quả mong đợi** | Hiển thị NotFoundPage (404) thân thiện kèm nút quay về trang chủ '/', không gây vòng lặp redirect. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 159. UI-PUBLIC-0159 — Public UI [Admin] — Truy cập đường dẫn không tồn tại (/duong-dan-la-123) render NotFoundPage (404) [UI-PUBLIC-0159]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 159 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0159 |
| 3 | **Tên kiểm thử** | Public UI [Admin] — Truy cập đường dẫn không tồn tại (/duong-dan-la-123) render NotFoundPage (404) [UI-PUBLIC-0159] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Admin: Truy cập đường dẫn không tồn tại (/duong-dan-la-123) render NotFoundPage (404). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Admin (isAuthenticated=True).<br>2. Mở trang mục tiêu và thực hiện: Truy cập đường dẫn không tồn tại (/duong-dan-la-123) render NotFoundPage (404) (Navigate tới '/duong-dan-la-123').<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Admin'; isAuthenticated=True; Navigate tới '/duong-dan-la-123' |
| 8 | **Kết quả mong đợi** | Hiển thị NotFoundPage (404) thân thiện kèm nút quay về trang chủ '/', không gây vòng lặp redirect. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 160. UI-PUBLIC-0160 — Public UI [Guest] — Kiểm tra phân quyền ProtectedRoute khi điều hướng trực tiếp tới /admin [UI-PUBLIC-0160]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 160 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0160 |
| 3 | **Tên kiểm thử** | Public UI [Guest] — Kiểm tra phân quyền ProtectedRoute khi điều hướng trực tiếp tới /admin [UI-PUBLIC-0160] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Guest: Kiểm tra phân quyền ProtectedRoute khi điều hướng trực tiếp tới /admin. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest (isAuthenticated=False).<br>2. Mở trang mục tiêu và thực hiện: Kiểm tra phân quyền ProtectedRoute khi điều hướng trực tiếp tới /admin (Navigate tới '/admin').<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Guest'; isAuthenticated=False; Navigate tới '/admin' |
| 8 | **Kết quả mong đợi** | ProtectedRoute chặn Guest chưa đăng nhập và redirect (replace=true) sang /login kèm location.state.from='/admin'; không gọi bất kỳ API quản trị nào. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 161. UI-PUBLIC-0161 — Public UI [Member active] — Kiểm tra phân quyền ProtectedRoute khi điều hướng trực tiếp tới /admin [UI-PUBLIC-0161]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 161 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0161 |
| 3 | **Tên kiểm thử** | Public UI [Member active] — Kiểm tra phân quyền ProtectedRoute khi điều hướng trực tiếp tới /admin [UI-PUBLIC-0161] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Member active: Kiểm tra phân quyền ProtectedRoute khi điều hướng trực tiếp tới /admin. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member active (isAuthenticated=True).<br>2. Mở trang mục tiêu và thực hiện: Kiểm tra phân quyền ProtectedRoute khi điều hướng trực tiếp tới /admin (Navigate tới '/admin').<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Member active'; isAuthenticated=True; Navigate tới '/admin' |
| 8 | **Kết quả mong đợi** | ProtectedRoute chặn Member active (role='MEMBER' không thuộc requiredRole='ADMIN') và render ForbiddenPage (403) kèm nút quay lại trang hợp lệ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 162. UI-PUBLIC-0162 — Public UI [Admin] — Kiểm tra phân quyền ProtectedRoute khi điều hướng trực tiếp tới /admin [UI-PUBLIC-0162]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 162 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0162 |
| 3 | **Tên kiểm thử** | Public UI [Admin] — Kiểm tra phân quyền ProtectedRoute khi điều hướng trực tiếp tới /admin [UI-PUBLIC-0162] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Admin: Kiểm tra phân quyền ProtectedRoute khi điều hướng trực tiếp tới /admin. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Admin (isAuthenticated=True).<br>2. Mở trang mục tiêu và thực hiện: Kiểm tra phân quyền ProtectedRoute khi điều hướng trực tiếp tới /admin (Navigate tới '/admin').<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Admin'; isAuthenticated=True; Navigate tới '/admin' |
| 8 | **Kết quả mong đợi** | ProtectedRoute xác nhận role='ADMIN' hợp lệ và render trực tiếp AdminDashboardPage ở tab mặc định 'overview'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 163. UI-PUBLIC-0163 — Public UI [Guest] — ScrollToTop tự động cuộn về đầu trang (0, 0) khi chuyển route SPA (/ -> /faqs -> /feedback) [UI-PUBLIC-0163]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 163 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0163 |
| 3 | **Tên kiểm thử** | Public UI [Guest] — ScrollToTop tự động cuộn về đầu trang (0, 0) khi chuyển route SPA (/ -> /faqs -> /feedback) [UI-PUBLIC-0163] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Guest: ScrollToTop tự động cuộn về đầu trang (0, 0) khi chuyển route SPA (/ -> /faqs -> /feedback). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest (isAuthenticated=False).<br>2. Mở trang mục tiêu và thực hiện: ScrollToTop tự động cuộn về đầu trang (0, 0) khi chuyển route SPA (/ -> /faqs -> /feedback) (Cuộn xuống cuối '/' rồi click sang '/faqs' và '/feedback').<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Guest'; isAuthenticated=False; Cuộn xuống cuối '/' rồi click sang '/faqs' và '/feedback' |
| 8 | **Kết quả mong đợi** | Mỗi lần đổi pathname, cửa sổ trình duyệt đều được đặt lại về tọa độ (0, 0). Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 164. UI-PUBLIC-0164 — Public UI [Member active] — ScrollToTop tự động cuộn về đầu trang (0, 0) khi chuyển route SPA (/ -> /faqs -> /feedback) [UI-PUBLIC-0164]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 164 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0164 |
| 3 | **Tên kiểm thử** | Public UI [Member active] — ScrollToTop tự động cuộn về đầu trang (0, 0) khi chuyển route SPA (/ -> /faqs -> /feedback) [UI-PUBLIC-0164] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Member active: ScrollToTop tự động cuộn về đầu trang (0, 0) khi chuyển route SPA (/ -> /faqs -> /feedback). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member active (isAuthenticated=True).<br>2. Mở trang mục tiêu và thực hiện: ScrollToTop tự động cuộn về đầu trang (0, 0) khi chuyển route SPA (/ -> /faqs -> /feedback) (Cuộn xuống cuối '/' rồi click sang '/faqs' và '/feedback').<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Member active'; isAuthenticated=True; Cuộn xuống cuối '/' rồi click sang '/faqs' và '/feedback' |
| 8 | **Kết quả mong đợi** | Mỗi lần đổi pathname, cửa sổ trình duyệt đều được đặt lại về tọa độ (0, 0). Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 165. UI-PUBLIC-0165 — Public UI [Admin] — ScrollToTop tự động cuộn về đầu trang (0, 0) khi chuyển route SPA (/ -> /faqs -> /feedback) [UI-PUBLIC-0165]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 165 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0165 |
| 3 | **Tên kiểm thử** | Public UI [Admin] — ScrollToTop tự động cuộn về đầu trang (0, 0) khi chuyển route SPA (/ -> /faqs -> /feedback) [UI-PUBLIC-0165] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Admin: ScrollToTop tự động cuộn về đầu trang (0, 0) khi chuyển route SPA (/ -> /faqs -> /feedback). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Admin (isAuthenticated=True).<br>2. Mở trang mục tiêu và thực hiện: ScrollToTop tự động cuộn về đầu trang (0, 0) khi chuyển route SPA (/ -> /faqs -> /feedback) (Cuộn xuống cuối '/' rồi click sang '/faqs' và '/feedback').<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Admin'; isAuthenticated=True; Cuộn xuống cuối '/' rồi click sang '/faqs' và '/feedback' |
| 8 | **Kết quả mong đợi** | Mỗi lần đổi pathname, cửa sổ trình duyệt đều được đặt lại về tọa độ (0, 0). Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 166. UI-PUBLIC-0166 — Public UI [Guest] — Footer hiển thị đầy đủ liên kết điều hướng nội bộ và bản quyền trên mọi trang công khai [UI-PUBLIC-0166]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 166 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0166 |
| 3 | **Tên kiểm thử** | Public UI [Guest] — Footer hiển thị đầy đủ liên kết điều hướng nội bộ và bản quyền trên mọi trang công khai [UI-PUBLIC-0166] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Guest: Footer hiển thị đầy đủ liên kết điều hướng nội bộ và bản quyền trên mọi trang công khai. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest (isAuthenticated=False).<br>2. Mở trang mục tiêu và thực hiện: Footer hiển thị đầy đủ liên kết điều hướng nội bộ và bản quyền trên mọi trang công khai (Kiểm tra component Footer trong Layout.jsx).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Guest'; isAuthenticated=False; Kiểm tra component Footer trong Layout.jsx |
| 8 | **Kết quả mong đợi** | Tất cả liên kết trong Footer điều hướng hợp lệ, không dẫn tới route 404. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 167. UI-PUBLIC-0167 — Public UI [Member active] — Footer hiển thị đầy đủ liên kết điều hướng nội bộ và bản quyền trên mọi trang công khai [UI-PUBLIC-0167]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 167 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0167 |
| 3 | **Tên kiểm thử** | Public UI [Member active] — Footer hiển thị đầy đủ liên kết điều hướng nội bộ và bản quyền trên mọi trang công khai [UI-PUBLIC-0167] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Member active: Footer hiển thị đầy đủ liên kết điều hướng nội bộ và bản quyền trên mọi trang công khai. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member active (isAuthenticated=True).<br>2. Mở trang mục tiêu và thực hiện: Footer hiển thị đầy đủ liên kết điều hướng nội bộ và bản quyền trên mọi trang công khai (Kiểm tra component Footer trong Layout.jsx).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Member active'; isAuthenticated=True; Kiểm tra component Footer trong Layout.jsx |
| 8 | **Kết quả mong đợi** | Tất cả liên kết trong Footer điều hướng hợp lệ, không dẫn tới route 404. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 168. UI-PUBLIC-0168 — Public UI [Admin] — Footer hiển thị đầy đủ liên kết điều hướng nội bộ và bản quyền trên mọi trang công khai [UI-PUBLIC-0168]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 168 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0168 |
| 3 | **Tên kiểm thử** | Public UI [Admin] — Footer hiển thị đầy đủ liên kết điều hướng nội bộ và bản quyền trên mọi trang công khai [UI-PUBLIC-0168] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Admin: Footer hiển thị đầy đủ liên kết điều hướng nội bộ và bản quyền trên mọi trang công khai. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Admin (isAuthenticated=True).<br>2. Mở trang mục tiêu và thực hiện: Footer hiển thị đầy đủ liên kết điều hướng nội bộ và bản quyền trên mọi trang công khai (Kiểm tra component Footer trong Layout.jsx).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Admin'; isAuthenticated=True; Kiểm tra component Footer trong Layout.jsx |
| 8 | **Kết quả mong đợi** | Tất cả liên kết trong Footer điều hướng hợp lệ, không dẫn tới route 404. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 169. UI-PUBLIC-0169 — Public UI [Guest] — React.lazy + Suspense fallback 'Loading page…' (role='status') khi tải trang lần đầu [UI-PUBLIC-0169]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 169 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0169 |
| 3 | **Tên kiểm thử** | Public UI [Guest] — React.lazy + Suspense fallback 'Loading page…' (role='status') khi tải trang lần đầu [UI-PUBLIC-0169] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Guest: React.lazy + Suspense fallback 'Loading page…' (role='status') khi tải trang lần đầu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest (isAuthenticated=False).<br>2. Mở trang mục tiêu và thực hiện: React.lazy + Suspense fallback 'Loading page…' (role='status') khi tải trang lần đầu (Giả lập mạng chậm khi chuyển sang chunk trang mới).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Guest'; isAuthenticated=False; Giả lập mạng chậm khi chuyển sang chunk trang mới |
| 8 | **Kết quả mong đợi** | Hiển thị fallback có role='status' trong lúc tải bundle rồi render mượt trang đích. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 170. UI-PUBLIC-0170 — Public UI [Member active] — React.lazy + Suspense fallback 'Loading page…' (role='status') khi tải trang lần đầu [UI-PUBLIC-0170]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 170 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0170 |
| 3 | **Tên kiểm thử** | Public UI [Member active] — React.lazy + Suspense fallback 'Loading page…' (role='status') khi tải trang lần đầu [UI-PUBLIC-0170] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Member active: React.lazy + Suspense fallback 'Loading page…' (role='status') khi tải trang lần đầu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member active (isAuthenticated=True).<br>2. Mở trang mục tiêu và thực hiện: React.lazy + Suspense fallback 'Loading page…' (role='status') khi tải trang lần đầu (Giả lập mạng chậm khi chuyển sang chunk trang mới).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Member active'; isAuthenticated=True; Giả lập mạng chậm khi chuyển sang chunk trang mới |
| 8 | **Kết quả mong đợi** | Hiển thị fallback có role='status' trong lúc tải bundle rồi render mượt trang đích. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 171. UI-PUBLIC-0171 — Public UI [Admin] — React.lazy + Suspense fallback 'Loading page…' (role='status') khi tải trang lần đầu [UI-PUBLIC-0171]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 171 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0171 |
| 3 | **Tên kiểm thử** | Public UI [Admin] — React.lazy + Suspense fallback 'Loading page…' (role='status') khi tải trang lần đầu [UI-PUBLIC-0171] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Admin: React.lazy + Suspense fallback 'Loading page…' (role='status') khi tải trang lần đầu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Admin (isAuthenticated=True).<br>2. Mở trang mục tiêu và thực hiện: React.lazy + Suspense fallback 'Loading page…' (role='status') khi tải trang lần đầu (Giả lập mạng chậm khi chuyển sang chunk trang mới).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Admin'; isAuthenticated=True; Giả lập mạng chậm khi chuyển sang chunk trang mới |
| 8 | **Kết quả mong đợi** | Hiển thị fallback có role='status' trong lúc tải bundle rồi render mượt trang đích. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 172. UI-PUBLIC-0172 — Public UI [Guest] — Banner thành công 'Feedback Received!' tự xóa ngay khi người dùng gửi lượt góp ý tiếp theo [UI-PUBLIC-0172]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 172 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0172 |
| 3 | **Tên kiểm thử** | Public UI [Guest] — Banner thành công 'Feedback Received!' tự xóa ngay khi người dùng gửi lượt góp ý tiếp theo [UI-PUBLIC-0172] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Guest: Banner thành công 'Feedback Received!' tự xóa ngay khi người dùng gửi lượt góp ý tiếp theo. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest (isAuthenticated=False).<br>2. Mở trang mục tiêu và thực hiện: Banner thành công 'Feedback Received!' tự xóa ngay khi người dùng gửi lượt góp ý tiếp theo (Lượt 1: 201 thành công -> Lượt 2: 500 lỗi).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Guest'; isAuthenticated=False; Lượt 1: 201 thành công -> Lượt 2: 500 lỗi |
| 8 | **Kết quả mong đợi** | setSuccessMsg('') xóa banner xanh ngay đầu handleSubmit lượt 2 để không hiển thị đồng thời thành công cũ và lỗi mới. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 173. UI-PUBLIC-0173 — Public UI [Member active] — Banner thành công 'Feedback Received!' tự xóa ngay khi người dùng gửi lượt góp ý tiếp theo [UI-PUBLIC-0173]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 173 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0173 |
| 3 | **Tên kiểm thử** | Public UI [Member active] — Banner thành công 'Feedback Received!' tự xóa ngay khi người dùng gửi lượt góp ý tiếp theo [UI-PUBLIC-0173] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Member active: Banner thành công 'Feedback Received!' tự xóa ngay khi người dùng gửi lượt góp ý tiếp theo. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member active (isAuthenticated=True).<br>2. Mở trang mục tiêu và thực hiện: Banner thành công 'Feedback Received!' tự xóa ngay khi người dùng gửi lượt góp ý tiếp theo (Lượt 1: 201 thành công -> Lượt 2: 500 lỗi).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Member active'; isAuthenticated=True; Lượt 1: 201 thành công -> Lượt 2: 500 lỗi |
| 8 | **Kết quả mong đợi** | setSuccessMsg('') xóa banner xanh ngay đầu handleSubmit lượt 2 để không hiển thị đồng thời thành công cũ và lỗi mới. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 174. UI-PUBLIC-0174 — Public UI [Admin] — Banner thành công 'Feedback Received!' tự xóa ngay khi người dùng gửi lượt góp ý tiếp theo [UI-PUBLIC-0174]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 174 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0174 |
| 3 | **Tên kiểm thử** | Public UI [Admin] — Banner thành công 'Feedback Received!' tự xóa ngay khi người dùng gửi lượt góp ý tiếp theo [UI-PUBLIC-0174] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Admin: Banner thành công 'Feedback Received!' tự xóa ngay khi người dùng gửi lượt góp ý tiếp theo. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Admin (isAuthenticated=True).<br>2. Mở trang mục tiêu và thực hiện: Banner thành công 'Feedback Received!' tự xóa ngay khi người dùng gửi lượt góp ý tiếp theo (Lượt 1: 201 thành công -> Lượt 2: 500 lỗi).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Admin'; isAuthenticated=True; Lượt 1: 201 thành công -> Lượt 2: 500 lỗi |
| 8 | **Kết quả mong đợi** | setSuccessMsg('') xóa banner xanh ngay đầu handleSubmit lượt 2 để không hiển thị đồng thời thành công cũ và lỗi mới. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 175. UI-PUBLIC-0175 — Public UI [Guest] — Responsive trang /feedback và trang chủ / trên Mobile 360px / Tablet 768px / Desktop 1280px [UI-PUBLIC-0175]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 175 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0175 |
| 3 | **Tên kiểm thử** | Public UI [Guest] — Responsive trang /feedback và trang chủ / trên Mobile 360px / Tablet 768px / Desktop 1280px [UI-PUBLIC-0175] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Guest: Responsive trang /feedback và trang chủ / trên Mobile 360px / Tablet 768px / Desktop 1280px. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest (isAuthenticated=False).<br>2. Mở trang mục tiêu và thực hiện: Responsive trang /feedback và trang chủ / trên Mobile 360px / Tablet 768px / Desktop 1280px (Viewport 360x800, 768x1024, 1280x800).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Guest'; isAuthenticated=False; Viewport 360x800, 768x1024, 1280x800 |
| 8 | **Kết quả mong đợi** | Không phát sinh cuộn ngang; hero trang chủ và form góp ý co giãn cân đối ở cả 3 kích thước. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 176. UI-PUBLIC-0176 — Public UI [Member active] — Responsive trang /feedback và trang chủ / trên Mobile 360px / Tablet 768px / Desktop 1280px [UI-PUBLIC-0176]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 176 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0176 |
| 3 | **Tên kiểm thử** | Public UI [Member active] — Responsive trang /feedback và trang chủ / trên Mobile 360px / Tablet 768px / Desktop 1280px [UI-PUBLIC-0176] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Member active: Responsive trang /feedback và trang chủ / trên Mobile 360px / Tablet 768px / Desktop 1280px. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member active (isAuthenticated=True).<br>2. Mở trang mục tiêu và thực hiện: Responsive trang /feedback và trang chủ / trên Mobile 360px / Tablet 768px / Desktop 1280px (Viewport 360x800, 768x1024, 1280x800).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Member active'; isAuthenticated=True; Viewport 360x800, 768x1024, 1280x800 |
| 8 | **Kết quả mong đợi** | Không phát sinh cuộn ngang; hero trang chủ và form góp ý co giãn cân đối ở cả 3 kích thước. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 177. UI-PUBLIC-0177 — Public UI [Admin] — Responsive trang /feedback và trang chủ / trên Mobile 360px / Tablet 768px / Desktop 1280px [UI-PUBLIC-0177]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 177 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0177 |
| 3 | **Tên kiểm thử** | Public UI [Admin] — Responsive trang /feedback và trang chủ / trên Mobile 360px / Tablet 768px / Desktop 1280px [UI-PUBLIC-0177] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Admin: Responsive trang /feedback và trang chủ / trên Mobile 360px / Tablet 768px / Desktop 1280px. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Admin (isAuthenticated=True).<br>2. Mở trang mục tiêu và thực hiện: Responsive trang /feedback và trang chủ / trên Mobile 360px / Tablet 768px / Desktop 1280px (Viewport 360x800, 768x1024, 1280x800).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Admin'; isAuthenticated=True; Viewport 360x800, 768x1024, 1280x800 |
| 8 | **Kết quả mong đợi** | Không phát sinh cuộn ngang; hero trang chủ và form góp ý co giãn cân đối ở cả 3 kích thước. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 178. UI-PUBLIC-0178 — Public UI [Guest] — Kiểm tra an toàn liên kết ngoài (target='_blank' luôn đi kèm rel='noopener noreferrer') [UI-PUBLIC-0178]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 178 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0178 |
| 3 | **Tên kiểm thử** | Public UI [Guest] — Kiểm tra an toàn liên kết ngoài (target='_blank' luôn đi kèm rel='noopener noreferrer') [UI-PUBLIC-0178] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Guest: Kiểm tra an toàn liên kết ngoài (target='_blank' luôn đi kèm rel='noopener noreferrer'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest (isAuthenticated=False).<br>2. Mở trang mục tiêu và thực hiện: Kiểm tra an toàn liên kết ngoài (target='_blank' luôn đi kèm rel='noopener noreferrer') (Quét toàn bộ thẻ <a target='_blank'> trên trang công khai).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Guest'; isAuthenticated=False; Quét toàn bộ thẻ <a target='_blank'> trên trang công khai |
| 8 | **Kết quả mong đợi** | Không có liên kết mở tab mới nào thiếu rel='noopener noreferrer', chống tấn công reverse tabnabbing. Navbar hiển thị Login/Register công khai, không mở kết nối /hub/notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 179. UI-PUBLIC-0179 — Public UI [Member active] — Kiểm tra an toàn liên kết ngoài (target='_blank' luôn đi kèm rel='noopener noreferrer') [UI-PUBLIC-0179]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 179 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0179 |
| 3 | **Tên kiểm thử** | Public UI [Member active] — Kiểm tra an toàn liên kết ngoài (target='_blank' luôn đi kèm rel='noopener noreferrer') [UI-PUBLIC-0179] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Member active: Kiểm tra an toàn liên kết ngoài (target='_blank' luôn đi kèm rel='noopener noreferrer'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member active (isAuthenticated=True).<br>2. Mở trang mục tiêu và thực hiện: Kiểm tra an toàn liên kết ngoài (target='_blank' luôn đi kèm rel='noopener noreferrer') (Quét toàn bộ thẻ <a target='_blank'> trên trang công khai).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Member active'; isAuthenticated=True; Quét toàn bộ thẻ <a target='_blank'> trên trang công khai |
| 8 | **Kết quả mong đợi** | Không có liên kết mở tab mới nào thiếu rel='noopener noreferrer', chống tấn công reverse tabnabbing. Navbar giữ phiên Member active và chuông NotificationDropdown hoạt động ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |

### 180. UI-PUBLIC-0180 — Public UI [Admin] — Kiểm tra an toàn liên kết ngoài (target='_blank' luôn đi kèm rel='noopener noreferrer') [UI-PUBLIC-0180]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 180 |
| 2 | **ID/Mã kiểm thử** | UI-PUBLIC-0180 |
| 3 | **Tên kiểm thử** | Public UI [Admin] — Kiểm tra an toàn liên kết ngoài (target='_blank' luôn đi kèm rel='noopener noreferrer') [UI-PUBLIC-0180] |
| 4 | **Mô tả kiểm thử** | Kiểm thử các trang công khai (/feedback, /, 404/403) với vai trò Admin: Kiểm tra an toàn liên kết ngoài (target='_blank' luôn đi kèm rel='noopener noreferrer'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Admin (isAuthenticated=True).<br>2. Mở trang mục tiêu và thực hiện: Kiểm tra an toàn liên kết ngoài (target='_blank' luôn đi kèm rel='noopener noreferrer') (Quét toàn bộ thẻ <a target='_blank'> trên trang công khai).<br>3. Kiểm tra DOM, lời gọi API và trạng thái điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback\|/home'; actor='Admin'; isAuthenticated=True; Quét toàn bộ thẻ <a target='_blank'> trên trang công khai |
| 8 | **Kết quả mong đợi** | Không có liên kết mở tab mới nào thiếu rel='noopener noreferrer', chống tấn công reverse tabnabbing. Navbar giữ phiên Admin kèm lối tắt Admin Dashboard (/admin) trong UserMenu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AnnouncementsPage.jsx, FaqPage.jsx, FeedbackPage.jsx, HomePage.jsx, NotFoundPage.jsx, ForbiddenPage.jsx. |
