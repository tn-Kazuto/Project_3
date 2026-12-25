# Test Case — James Thew Culinary Portal

## 1. Thông tin kiểm thử

- **Mục tiêu:** kiểm tra hành vi nghiệp vụ, quyền truy cập, dữ liệu liên service và trải nghiệm lỗi/rỗng.
- **Phạm vi:** Web/API và tích hợp service theo các yêu cầu FR/BR trong [SRS](./SRS.md).
- **Trạng thái:** toàn bộ case dưới đây ở trạng thái **Not Run**. Đây là test design, không phải báo cáo kết quả thực thi.
- **Môi trường đề xuất:** môi trường QA riêng; API Gateway, SQL Server và các service cần thiết đã sẵn sàng; dùng payment/media provider giả lập; không dùng dữ liệu cá nhân thật.
- **Kết quả:** QA điền Actual, trạng thái Pass/Fail/Blocked, build/commit, người chạy, ngày chạy và defect ID khi thực thi.

### Dữ liệu kiểm thử dùng chung

| Alias | Dữ liệu |
|---|---|
| ADMIN | Tài khoản role ADMIN trong database QA; credential lấy từ secret QA. |
| CHEF | Tài khoản role CHEF; có thể tạo recipe/tip. |
| M1 | Member còn subscription hiệu lực. |
| MX | Member có subscription hết hạn. |
| GUEST | Không đăng nhập; email test riêng do QA kiểm soát. |
| R-FREE | Recipe miễn phí. |
| R-PAID | Recipe Member-only. |
| R-OWN | Recipe do M1 tạo. |
| R-OTHER | Recipe do tài khoản khác tạo. |
| T-FREE / T-PAID | Tip miễn phí và Member-only. |
| C-RECIPE / C-TIP | Contest đang mở, lần lượt nhận Recipe và Tip. |
| C-CLOSED | Contest đã đóng/hết hạn. |
| E1 | Entry công khai của C-RECIPE chưa bị vote bởi voter test. |

> Không ghi mật khẩu, token thật, PAN/CVV hoặc secret vào file này. Dùng test credential và thẻ giả lập do môi trường QA cấp.

## 2. Identity, phiên và subscription

| ID | Req | Loại / Ưu tiên | Điều kiện & dữ liệu | Bước thực hiện | Kết quả mong đợi | Trạng thái |
|---|---|---|---|---|---|---|
| TC-AUTH-01 | FR-AUTH-01, FR-SUB-01 | Positive / High | Email và username mới; chọn Monthly | 1. Mở Register. 2. Nhập dữ liệu hợp lệ. 3. Gửi đăng ký. | Tạo tài khoản đúng role/gói; giao dịch và kỳ hạn phản ánh kết quả thanh toán thành công; phiên đăng nhập được cấp. | Not Run |
| TC-AUTH-02 | FR-AUTH-01, FR-SUB-01 | Positive / High | Email và username khác; chọn Yearly | Lặp đăng ký với gói Yearly. | Giá/kỳ hạn do server quyết định; subscription ghi nhận đúng plan; không lấy amount tùy ý từ client. | Not Run |
| TC-AUTH-03 | FR-AUTH-01 | Negative / High | Bỏ trống trường bắt buộc hoặc email sai | Gửi form đăng ký không hợp lệ. | Trả validation error có thể hiểu; không tạo tài khoản hoặc payment một phần. | Not Run |
| TC-AUTH-04 | FR-AUTH-01, BR-01 | Negative / High | Dùng lại email hoặc username đã tồn tại | Gửi đăng ký với từng giá trị trùng. | Từ chối đăng ký; không tạo bản ghi trùng; thông báo phù hợp. | Not Run |
| TC-AUTH-05 | FR-AUTH-02 | Negative / High | Tài khoản tồn tại, mật khẩu sai | Đăng nhập bằng mật khẩu sai. | Trả 401/ thông báo chung; không trả token hay thông tin nhạy cảm. | Not Run |
| TC-AUTH-06 | FR-AUTH-02, FR-AUTH-03 | Positive / High | ADMIN hoặc M1 hợp lệ | Đăng nhập bằng email; lặp lại bằng username nếu UI/API hỗ trợ. | Đăng nhập hợp lệ; access token được cấp; refresh token đặt trong cookie an toàn theo cấu hình HTTPS. | Not Run |
| TC-AUTH-07 | FR-AUTH-03 | Positive / High | Có refresh token đang hiệu lực | Gọi refresh hai lần liên tiếp, lần hai dùng token cũ. | Token mới được cấp/rotate; token cũ không thể tái sử dụng. | Not Run |
| TC-AUTH-08 | FR-AUTH-04 | Negative / High | Refresh token đã revoke | Logout rồi gọi refresh với cookie cũ. | Refresh bị từ chối; cookie được xóa; phiên không được khôi phục. | Not Run |
| TC-AUTH-09 | FR-AUTH-05, FR-AUTH-07 | Security / High | M1 và R-OTHER | M1 gửi request sửa profile kèm UserId của user khác hoặc trường role. | Server chỉ cập nhật hồ sơ hiện tại hoặc từ chối; không đổi role/UserId người khác. | Not Run |
| TC-AUTH-10 | FR-AUTH-05 | Positive / Medium | M1 đăng nhập | Xem và cập nhật trường hồ sơ được phép. | API trả hồ sơ của M1; thay đổi hợp lệ được lưu và phản ánh khi tải lại. | Not Run |
| TC-SUB-01 | FR-SUB-01, BR-02 | Security / High | Request checkout có amount giả khác giá cấu hình | Gửi checkout với plan hợp lệ nhưng amount bị sửa ở client. | Server tính giá theo plan; amount giả không tạo giao dịch sai giá. | Not Run |
| TC-SUB-02 | FR-SUB-02 | Reliability / High | Cùng user và idempotency key | Gửi lại checkout giống hệt request. | Không tạo giao dịch/subscription trùng; client nhận kết quả có thể đối soát. | Not Run |
| TC-SUB-03 | FR-SUB-03, BR-04 | Security / High | MX, R-PAID và T-PAID | Đăng nhập MX và gọi API lấy nội dung premium. | Toàn văn không được trả; chỉ preview an toàn hoặc access denied theo endpoint. | Not Run |
| TC-SUB-04 | FR-SUB-03 | Positive / High | M1 còn hạn, R-PAID | Đăng nhập M1 và mở chi tiết recipe premium. | Nội dung đầy đủ được trả/hiển thị. | Not Run |
| TC-SUB-05 | FR-SUB-04 | Boundary / High | M1; subscription vừa chuyển qua EndDate | Gọi endpoint premium trước và sau thời điểm hết hạn theo clock test. | Trước hạn có quyền; sau hạn không có quyền, dù token cũ còn hạn. | Not Run |
| TC-SUB-06 | FR-SUB-01, FR-SUB-02 | Negative / Medium | Payment provider giả lập trả declined/timeout | Thực hiện checkout với kết quả từ chối và timeout. | Không cấp entitlement premium; trạng thái giao dịch phản ánh lỗi; retry không tạo charge trùng. | Not Run |

## 3. Catalog và quyền sở hữu nội dung

| ID | Req | Loại / Ưu tiên | Điều kiện & dữ liệu | Bước thực hiện | Kết quả mong đợi | Trạng thái |
|---|---|---|---|---|---|---|
| TC-CAT-01 | FR-CAT-01, BR-04 | Security / High | Guest, R-FREE, R-PAID | Tải danh sách recipes và tips không có token. | Danh sách không chứa toàn văn nội dung premium; metadata/preview nếu có vẫn an toàn. | Not Run |
| TC-CAT-02 | FR-CAT-02, BR-04 | Security / High | Guest mở R-PAID | Gọi detail API và kiểm tra toàn bộ JSON response. | Ingredients/procedure hoặc body bị bảo vệ không lộ; response không chứa trường nhạy cảm ẩn ở UI. | Not Run |
| TC-CAT-03 | FR-CAT-02 | Positive / High | M1 còn hạn, R-PAID | Gọi detail API khi đăng nhập. | Toàn văn premium trả đúng cho Member còn hạn. | Not Run |
| TC-CAT-04 | FR-CAT-01 | Functional / Medium | Có ít nhất 2 category và nhiều recipes | Tìm theo keyword, category và các tham số paging hợp lệ. | Kết quả khớp filter; trang, tổng số và thứ tự nhất quán. | Not Run |
| TC-CAT-05 | FR-CAT-01 | Empty / Low | Keyword không khớp nội dung nào | Tìm kiếm từ khóa không có kết quả. | Trả danh sách rỗng có cấu trúc; UI hiển thị empty state, không lỗi trang. | Not Run |
| TC-CAT-06 | FR-CAT-03, BR-06 | Positive / High | Member có quyền tạo; recipe đủ title/category/ingredients/procedure | Tạo recipe hợp lệ. | Recipe lưu với AuthorId của Member; xuất hiện trong My Recipes. | Not Run |
| TC-CAT-07 | FR-CAT-03 | Negative / High | Recipe thiếu Ingredients hoặc CookingProcedure | Gửi form/API. | Server trả validation error; không tạo recipe không hoàn chỉnh. | Not Run |
| TC-CAT-08 | FR-CAT-05, BR-05 | Security / High | Member tạo/sửa recipe và gửi IsFree=true | Tạo hoặc sửa recipe với IsFree=true. | Member không thể tự chuyển nội dung thành Free; server áp dụng visibility theo role. | Not Run |
| TC-CAT-09 | FR-CAT-04, BR-05 | Security / High | M1 và R-OTHER | M1 gọi PUT/DELETE trên ID của R-OTHER. | Server từ chối (403/404); dữ liệu R-OTHER không đổi/không bị xóa. | Not Run |
| TC-CAT-10 | FR-CAT-04 | Positive / High | M1 sở hữu R-OWN | M1 cập nhật rồi xóa R-OWN. | Chỉ bài của M1 thay đổi; response và danh sách sau đó nhất quán. | Not Run |
| TC-CAT-11 | FR-CAT-05 | Admin / High | ADMIN sở hữu hoặc quản lý R-FREE | Admin đổi visibility Free/Member-only. | Thay đổi được lưu; Guest/member nhận dữ liệu theo quyền mới sau khi cache được làm mới. | Not Run |
| TC-CAT-12 | FR-CAT-03, FR-CAT-05 | Security / Medium | CHEF và T-FREE/T-PAID | Chef tạo tip và thử đổi IsFree. | Chef tạo được nội dung theo quyền; không tự đặt visibility Free nếu chính sách chỉ dành cho Admin. | Not Run |
| TC-CAT-13 | FR-CAT-07 | Functional / Low | Có category và FAQ seed | Mở trang FAQ/category; tải lại bằng API. | Đúng 7 FAQ bắt buộc được trả theo DisplayOrder; lỗi API được thể hiện rõ. | Not Run |
| TC-CAT-14 | FR-CAT-06, FR-EXT-01 | Validation / Medium | URL media không an toàn hoặc sai định dạng | Gửi recipe có media URL không được phép. | Server từ chối URL không an toàn theo validation hiện hành; không lưu link nguy hiểm. | Not Run |

## 4. Contest, entry, vote và announcement

| ID | Req | Loại / Ưu tiên | Điều kiện & dữ liệu | Bước thực hiện | Kết quả mong đợi | Trạng thái |
|---|---|---|---|---|---|---|
| TC-CON-01 | FR-CON-01 | Functional / Medium | Có C-RECIPE, C-TIP, C-CLOSED | Guest mở danh sách và chi tiết contest. | Thông tin công khai, loại và thời hạn hiển thị đúng; không lộ email riêng của submitter. | Not Run |
| TC-CON-02 | FR-CON-02, FR-ADM-02 | Security / High | ADMIN tạo contest hợp lệ | Tạo contest RECIPE/TIP. | Contest được lưu với creator, loại và cửa sổ thời gian đúng. | Not Run |
| TC-CON-03 | FR-CON-02, FR-ADM-02 | Security / High | Member hoặc Guest | Gọi POST/DELETE contest. | API từ chối actor không phải Admin; không thay đổi dữ liệu. | Not Run |
| TC-CON-04 | FR-CON-03, BR-06–07 | Positive / High | Guest, C-RECIPE | Gửi recipe entry đủ title, ingredients, procedure, guest name/email. | Entry lưu với UserId null, thông tin Guest đúng và contest đúng. | Not Run |
| TC-CON-05 | FR-CON-03 | Positive / High | Member M1, C-TIP | M1 gửi tip entry hợp lệ. | Entry gắn UserId của M1 và nội dung Tip; không bắt Guest nhập lại liên hệ nếu profile đủ dữ liệu. | Not Run |
| TC-CON-06 | FR-CON-03, BR-06 | Negative / High | Gửi tip vào C-RECIPE hoặc recipe thiếu trường bắt buộc | Gửi entry sai loại/thiếu dữ liệu. | Server từ chối; entry không được lưu. | Not Run |
| TC-CON-07 | FR-CON-03, BR-09 | Boundary / High | C-CLOSED; C-RECIPE với StartDate tương lai | Nộp bài vào contest đã đóng/chưa mở; kiểm tra sát EndDate ở hai phía. | Chỉ request trong cửa sổ cho phép được nhận; giờ server là nguồn thời gian. | Not Run |
| TC-CON-08 | FR-CON-04 | Privacy / High | C-RECIPE có entry Guest và Member | Guest/Member gọi community-entries; Admin gọi entries. | Endpoint công khai chỉ trả trường community cần thiết; Admin xem được thông tin quản trị; email riêng không lộ công khai. | Not Run |
| TC-CON-09 | FR-CON-05, BR-08 | Positive / High | E1 chưa được voter test vote | Guest gửi vote hợp lệ; sau đó Member khác gửi vote hợp lệ nếu policy cho phép. | Vote được ghi nhận và count tăng chính xác một lần cho mỗi voter key hợp lệ. | Not Run |
| TC-CON-10 | FR-CON-05, BR-08 | Negative / High | Dùng lại cùng voter key cho E1 | Gửi vote hai lần cùng email/IP/token định danh. | Vote lần hai không làm tăng count; API trả kết quả trùng dễ hiểu. | Not Run |
| TC-CON-11 | FR-CON-05 | Negative / Medium | Entry không tồn tại hoặc contest không nhận vote | Gọi vote với EntryId sai hoặc ngoài thời gian vote. | Server từ chối; không tạo vote mồ côi. | Not Run |
| TC-CON-12 | FR-CON-06, FR-ADM-02 | Security / High | Member gọi endpoint chọn winner | Gọi PUT winner bằng token Member. | 403/401; entry không bị đánh dấu winner. | Not Run |
| TC-CON-13 | FR-CON-06, BR-10 | Positive / High | ADMIN và entry thuộc contest hợp lệ | Admin chọn winner rồi tạo announcement liên kết. | Winner/announcement trỏ đúng entry và contest; public page hiển thị kết quả theo chính sách. | Not Run |
| TC-CON-14 | FR-COM-01 | Authorization / Medium | Guest và Admin | Guest đọc announcement; Guest thử tạo/xóa; Admin thao tác hợp lệ. | Đọc công khai thành công; ghi/xóa chỉ thành công cho Admin. | Not Run |

## 5. Feedback, comment và share

| ID | Req | Loại / Ưu tiên | Điều kiện & dữ liệu | Bước thực hiện | Kết quả mong đợi | Trạng thái |
|---|---|---|---|---|---|---|
| TC-COM-01 | FR-COM-02, BR-11 | Positive / High | Guest có name/email hợp lệ, rating=1 và comment | Gửi feedback cho R-FREE. | Feedback lưu đúng RecipeId, sender và rating; UI xác nhận thành công. | Not Run |
| TC-COM-02 | FR-COM-02 | Positive / Medium | Guest gửi feedback chung, không chọn recipe | Gửi form Feedback. | Feedback lưu với RecipeId null; được phân loại là góp ý website. | Not Run |
| TC-COM-03 | FR-COM-02, BR-11 | Boundary / High | Rating lần lượt 1 và 5; sau đó 0 và 6 | Gửi từng request. | 1/5 được chấp nhận; 0/6 bị từ chối; bản ghi invalid không được lưu. | Not Run |
| TC-COM-04 | FR-COM-02 | Validation / Medium | Email sai hoặc comment rỗng/quá giới hạn cấu hình | Gửi feedback không hợp lệ. | Lỗi chỉ rõ dữ liệu cần sửa; không tạo feedback rác. | Not Run |
| TC-COM-05 | FR-COM-03, FR-ADM-02 | Authorization / High | Member thử gọi admin feedback list/delete | Gọi endpoint quản trị. | API từ chối; Guest/member không đọc danh sách riêng của Admin. | Not Run |
| TC-COM-06 | FR-COM-04 | Privacy / Medium | Recipe có comment từ Guest | Tải comment công khai. | Nội dung comment hiển thị theo chính sách; email không được trả cho client công khai. | Not Run |
| TC-COM-07 | FR-COM-05 | Functional / Low | Recipe có baseline share count | Share qua channel được hỗ trợ và tải share count. | Log mới ghi đúng RecipeId/channel; tổng count gồm baseline và share mới đúng một lần. | Not Run |

## 6. Media, notification, admin và NFR

| ID | Req | Loại / Ưu tiên | Điều kiện & dữ liệu | Bước thực hiện | Kết quả mong đợi | Trạng thái |
|---|---|---|---|---|---|---|
| TC-EXT-01 | FR-EXT-01 | Security / High | M1 đăng nhập | Yêu cầu media upload ticket với resource type/content type hợp lệ. | Ticket gắn UserId M1, dung lượng và expiry; không lộ provider secret. | Not Run |
| TC-EXT-02 | FR-EXT-01 | Negative / High | Ticket hết hạn hoặc thuộc user khác | Gọi complete bằng ticket cũ/ticket của người khác. | Server từ chối; ticket không chuyển trạng thái completed. | Not Run |
| TC-EXT-03 | FR-EXT-01 | Validation / Medium | File MIME không hỗ trợ hoặc vượt giới hạn | Yêu cầu upload ticket/upload file. | Server từ chối trước khi ghi nhận media hoàn tất; không tin MIME do client tự khai nếu có kiểm tra nội dung. | Not Run |
| TC-EXT-04 | FR-EXT-01 | Integration / Medium | Cloudinary/provider chưa cấu hình | Yêu cầu upload ticket. | Trả lỗi dịch vụ không khả dụng; UI không báo upload thành công. | Not Run |
| TC-EXT-05 | FR-EXT-02 | Authorization / High | M1 và MX có notification riêng | Tải notification, unread count, đánh dấu đã đọc/read-all. | Mỗi người chỉ thấy/sửa dữ liệu của mình; số chưa đọc cập nhật đúng. | Not Run |
| TC-EXT-06 | FR-EXT-02 | Security / High | M1 đăng ký token; Member khác thử xóa token | Đăng ký rồi gọi unregister bằng tài khoản khác. | Token chỉ được quản lý theo owner hợp lệ; token của M1 không bị xóa bởi người khác. | Not Run |
| TC-EXT-07 | FR-EXT-03, FR-ADM-02 | Authorization / High | Member và ADMIN | Member gửi broadcast; Admin gửi broadcast trong QA. | Member bị từ chối; Admin được xử lý và nhận kết quả/trạng thái provider. | Not Run |
| TC-ADM-01 | FR-ADM-01–02 | Security / High | Guest, Member, Chef, Admin | Với từng role, thử endpoint quản lý user/role/doanh thu. | Chỉ Admin truy cập được endpoint Admin; role khác không làm thay đổi dữ liệu. | Not Run |
| TC-ADM-02 | FR-ADM-01 | Functional / Medium | Admin QA có dữ liệu giao dịch | Mở dashboard doanh thu/user. | Số liệu và phân trang khớp dữ liệu service; không lộ dữ liệu thanh toán nhạy cảm. | Not Run |
| TC-NFR-01 | NFR-UX-01 | UI / Medium | Viewport 360, 768, 1280 px | Mở Home, Recipe Detail, Contest, Profile. | Không tràn ngang; điều hướng và thao tác chính dùng được ở cả ba kích thước. | Not Run |
| TC-NFR-02 | NFR-A11Y-01 | Accessibility / Medium | Keyboard-only và screen reader cơ bản | Đi qua menu, form đăng nhập, feedback, modal/dialog. | Focus nhìn thấy, label/error liên kết đúng, thao tác không cần chuột. | Not Run |
| TC-NFR-03 | NFR-UX-01 | UI / Medium | Mock API lần lượt loading/empty/error/success | Kiểm tra list catalog, contest và notification. | Mỗi trạng thái có giao diện rõ ràng; lỗi có hướng thử lại khi phù hợp. | Not Run |
| TC-NFR-04 | NFR-PERF-01 | Performance / Medium | Bộ dữ liệu QA lớn theo profile được chốt | Chạy load test ở concurrency/RPS mục tiêu đã thống nhất. | Lưu latency P50/P95/P99, throughput, error rate và tài nguyên; đối chiếu ngưỡng đã được PO duyệt. | Not Run |
| TC-NFR-05 | NFR-REL-01 | Reliability / Medium | Dừng RabbitMQ/Redis trong QA có kiểm soát | Gửi event/check request; khôi phục broker/cache. | Lỗi được quan sát; outbox/retry phục hồi mà không nhân đôi side effect; service phụ thuộc trả trạng thái hợp lý. | Not Run |
| TC-NFR-06 | NFR-MNT-01, NFR-SEC-03 | Security / High | Cố tình gây lỗi validation/payment | Kiểm tra response và log service. | Không có stack trace, password, token, PAN/CVV trong response/log. | Not Run |

## 7. Truy vết yêu cầu

| Nhóm yêu cầu | Test case |
|---|---|
| FR-AUTH | TC-AUTH-01–10 |
| FR-SUB | TC-SUB-01–06 |
| FR-CAT | TC-CAT-01–14 |
| FR-CON | TC-CON-01–13 |
| FR-COM | TC-CON-14, TC-COM-01–07 |
| FR-EXT | TC-EXT-01–07 |
| FR-ADM | TC-ADM-01–02 |
| NFR | TC-NFR-01–06 |

## 8. Ghi nhận kết quả khi chạy

| Trường cần ghi | Giá trị |
|---|---|
| Test Case ID | |
| Build/commit và môi trường | |
| Người chạy / thời gian | |
| Actual result | |
| Trạng thái | Pass / Fail / Blocked |
| Defect ID / bằng chứng | |


