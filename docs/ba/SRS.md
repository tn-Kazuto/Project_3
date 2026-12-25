# Software Requirements Specification (SRS)

## 1. Kiểm soát tài liệu

| Thuộc tính | Giá trị |
|---|---|
| Sản phẩm | James Thew Culinary Portal |
| Phiên bản tài liệu | 1.0 |
| Ngày | 15-12-2026 |
| Trạng thái | Baseline BA theo source hiện có; các mục ghi “cần xác nhận” chưa phải quyết định cuối cùng |
| Đối tượng đọc | Chủ dự án, BA, UX, phát triển, QA, vận hành |

## 2. Mục đích và mô tả hệ thống

Cổng ẩm thực Chef James Thew cho phép khách tìm hiểu công thức/mẹo nấu ăn, thành viên trả phí truy cập nội dung đầy đủ và đóng góp bài viết, đồng thời cho phép cộng đồng tham gia cuộc thi. Admin/Chef quản lý nội dung, cuộc thi và thông báo kết quả.

Hệ thống gồm ứng dụng web React, ứng dụng Android, API Gateway và các API .NET. Các miền nghiệp vụ được phân thành Identity/Profile, Catalog, Contest, Community, Billing, Payment, Media và Notification. SQL Server lưu dữ liệu theo database của service; Redis và RabbitMQ hỗ trợ cache và xử lý sự kiện ở các luồng có cấu hình tương ứng.

## 3. Phạm vi

### 3.1 Trong phạm vi

- Đăng ký, đăng nhập, làm mới/thu hồi phiên đăng nhập, hồ sơ và phân quyền.
- Gói thành viên tháng/năm, checkout mô phỏng, theo dõi giao dịch và quyền truy cập theo hạn gói.
- Danh mục, tìm kiếm/xem công thức và mẹo; nội dung miễn phí và nội dung thành viên.
- Thành viên/Chef tạo và quản lý bài của mình; Admin quản lý nội dung và quyền hiển thị.
- Tạo cuộc thi, nộp bài bởi Member hoặc Guest, xem bài cộng đồng, bình chọn, chọn người thắng và đăng thông báo.
- Gửi feedback chung hoặc cho recipe, bình luận công thức, chia sẻ recipe.
- FAQ, upload media qua ticket, thông báo trong ứng dụng và push/email theo cấu hình.
- Chức năng quản trị hồ sơ/người dùng, doanh thu, feedback, cuộc thi và nội dung được thể hiện trong API/web.

### 3.2 Ngoài phạm vi đã xác nhận

- Thanh toán thẻ thật hoặc quy trình hoàn tiền; hiện tài liệu dự án mô tả checkout mô phỏng/sandbox.
- Quy trình vận chuyển/trao giải vật lý và quyết toán giải thưởng.
- Nền tảng phát video trực tiếp riêng. Có thể lưu loại nội dung và URL video; không mặc định hệ thống tự phát sóng.
- Xác minh danh tính người bình chọn hoặc chống gian lận tuyệt đối; hệ thống chỉ có các khóa/ràng buộc chống trùng theo thiết kế hiện tại.

## 4. Actor và nhóm quyền

| Actor | Mô tả và quyền chính |
|---|---|
| Guest | Người chưa đăng nhập. Xem trang công khai, nội dung miễn phí/preview giới hạn, FAQ, cuộc thi và thông báo; gửi bài thi, vote, feedback và bình luận theo chính sách endpoint. |
| Member | Tài khoản có role MEMBER. Khi subscription còn hiệu lực được xem nội dung đầy đủ; quản lý bài recipe/tip của chính mình, hồ sơ, đăng ký cuộc thi, vote và tương tác cộng đồng. Tài khoản hết hạn vẫn có thể đăng nhập/gia hạn nhưng bị giới hạn nội dung trả phí. |
| Chef | Tài khoản role CHEF, dành cho người tạo nội dung. Có quyền tạo/quản lý nội dung theo endpoint và được miễn kiểm tra subscription. Quyền này được thể hiện trong backend; phạm vi UI riêng cần xác nhận vì route /chef dùng lại màn My Recipes. |
| Admin | Role ADMIN, quản trị người dùng, nội dung, cuộc thi, feedback, thông báo và nghiệp vụ quản trị được bảo vệ ở API. |
| Dịch vụ ngoài | Gateway, SQL Server, Redis, RabbitMQ, Firebase/Cloudinary hoặc dịch vụ email/thanh toán được cấu hình. Đây là actor tích hợp, không phải người dùng cuối. |

## 5. Bối cảnh giao tiếp và giao diện

- **Web:** các route chính gồm /, /login, /register, /recipes, /recipes/:id, /tips, /my-recipes, /chef, /contests, /contests/:id, /announcements, /feedback, /faqs, /profile, /admin/*.
- **API:** web/mobile gọi qua Gateway; API dùng JSON/HTTP và JWT cho endpoint cần đăng nhập. Controller cũ trong Identity backend và controller ở các service mới cùng tồn tại trong repository.
- **Database:** SQL Server; service sở hữu database riêng theo cấu hình Compose. Một số service import dữ liệu từ JamesThewDb cũ.
- **Tích hợp:** Redis cache/catalog và hỗ trợ contest vote; RabbitMQ/outbox cho sự kiện; media upload-ticket; Firebase push/email tùy cấu hình môi trường.
- **Tiền tệ/gói:** tài liệu sản phẩm mô tả USD, $10/tháng (30 ngày) và $100/năm (365 ngày); backend dùng giá do server quyết định. Checkout mô phỏng, không lưu PAN/CVV.

## 6. Yêu cầu chức năng

M = bắt buộc cho luồng sản phẩm cốt lõi; S = hỗ trợ. Ưu tiên không đồng nghĩa với trạng thái đã nghiệm thu.

### 6.1 Identity, đăng nhập và hồ sơ

| ID | Ưu tiên | Yêu cầu |
|---|---:|---|
| FR-AUTH-01 | M | Hệ thống cho phép tạo tài khoản bằng dữ liệu hợp lệ và thông tin gói/thanh toán theo luồng đăng ký hiện có; email và username phải duy nhất. |
| FR-AUTH-02 | M | Người dùng đăng nhập bằng thông tin xác thực được hỗ trợ; hệ thống trả lỗi xác thực thân thiện khi sai. |
| FR-AUTH-03 | M | Hệ thống phát access token và quản lý refresh token; refresh token được xoay vòng khi làm mới phiên. |
| FR-AUTH-04 | M | Người dùng có thể đăng xuất/thu hồi refresh token; token đã thu hồi không thể dùng để làm mới phiên. |
| FR-AUTH-05 | M | Người dùng xem và cập nhật hồ sơ của chính mình; chỉ người có quyền Admin mới thao tác các API quản trị người dùng. |
| FR-AUTH-06 | S | Người dùng có thể đổi mật khẩu bằng luồng xác thực hiện có. |
| FR-AUTH-07 | M | Mọi API kiểm tra quyền ở server; ẩn route/menu trên client không được xem là biện pháp phân quyền. |

### 6.2 Subscription, thanh toán và quyền nội dung

| ID | Ưu tiên | Yêu cầu |
|---|---:|---|
| FR-SUB-01 | M | Người dùng chọn gói Monthly hoặc Yearly; server xác định giá, thời hạn và tạo giao dịch checkout mô phỏng. |
| FR-SUB-02 | M | Hệ thống lưu lịch sử thanh toán và trạng thái subscription; một request checkout lặp có cùng idempotency key không tạo giao dịch trùng. |
| FR-SUB-03 | M | Nội dung trả phí chỉ được trả đầy đủ khi role có đặc quyền hoặc Member có subscription hiệu lực. |
| FR-SUB-04 | M | Khi subscription hết hạn, tài khoản vẫn đăng nhập được nhưng mất quyền nội dung trả phí cho tới khi gia hạn thành công. |
| FR-SUB-05 | S | Người dùng xem trạng thái/gói và lịch sử thanh toán của mình; Admin xem số liệu quản trị theo quyền. |

### 6.3 Catalog: recipe, tip, category và FAQ

| ID | Ưu tiên | Yêu cầu |
|---|---:|---|
| FR-CAT-01 | M | Khách và người dùng đăng nhập xem danh sách recipe/tip, phân trang và lọc/tìm theo tham số được API hỗ trợ. |
| FR-CAT-02 | M | Người dùng xem chi tiết nội dung. Guest chỉ được nhận nội dung miễn phí hoặc preview đã lược bỏ phần độc quyền; không được nhận toàn văn Member-only. |
| FR-CAT-03 | M | Member/Chef tạo recipe với tiêu đề, danh mục, nguyên liệu và quy trình; tạo tip với tiêu đề và nội dung. |
| FR-CAT-04 | M | Người tạo xem danh sách bài của mình; chỉ chủ sở hữu hoặc Admin sửa/xóa bài theo chính sách hiện có. |
| FR-CAT-05 | M | Chỉ Admin được chọn/cập nhật cờ Free vs Member-only. Bài do Member/Chef tạo không tự cấp quyền xuất bản miễn phí. |
| FR-CAT-06 | S | Recipe hỗ trợ category, ảnh, loại nội dung, video/thumbnail URL và thống kê chia sẻ/feedback nếu có dữ liệu. |
| FR-CAT-07 | M | Người dùng xem danh mục và đúng 7 câu hỏi FAQ seed theo thứ tự hiển thị. API hiện cung cấp đọc danh mục/FAQ; quy trình CRUD Admin cho hai nhóm này cần xác nhận. |

### 6.4 Cuộc thi và bình chọn

| ID | Ưu tiên | Yêu cầu |
|---|---:|---|
| FR-CON-01 | M | Người dùng xem danh sách/chi tiết cuộc thi, trạng thái hoạt động và thời hạn. |
| FR-CON-02 | M | Admin tạo/xóa cuộc thi; loại bài (RECIPE hoặc TIP) quyết định trường nội dung bắt buộc. |
| FR-CON-03 | M | Guest hoặc Member nộp bài khi cuộc thi nhận bài; Guest cung cấp thông tin liên hệ, Member được gắn UserId. |
| FR-CON-04 | M | Admin xem danh sách bài thi; người dùng xem tập bài dành cho community theo endpoint công khai. |
| FR-CON-05 | S | Guest/Member bình chọn bài thi; hệ thống chống ghi nhận vote trùng theo khóa người bình chọn và bài thi đã cấu hình. |
| FR-CON-06 | M | Admin chọn bài thắng cuộc; chỉ người có quyền Admin gọi được thao tác này. |
| FR-CON-07 | S | Danh sách bài có thể phân trang/sắp xếp theo số vote nếu tham số được hỗ trợ. |

### 6.5 Announcements và tương tác cộng đồng

| ID | Ưu tiên | Yêu cầu |
|---|---:|---|
| FR-COM-01 | M | Khách xem thông báo công khai; Admin tạo/xóa thông báo theo quyền. Thông báo kết quả có thể liên kết logic với cuộc thi/người thắng. |
| FR-COM-02 | M | Guest/Member gửi feedback chung hoặc theo recipe theo các trường bắt buộc; Rating nếu có nằm trong khoảng 1–5. |
| FR-COM-03 | S | Admin xem, lọc/phân trang và xóa feedback theo quyền. |
| FR-COM-04 | S | Người dùng xem/gửi bình luận recipe theo endpoint hiện có. Email người gửi không được trả trong nội dung công khai nếu service đã ẩn trường đó. |
| FR-COM-05 | S | Người dùng ghi nhận chia sẻ recipe theo channel; số chia sẻ được tổng hợp từ log và baseline migration. |

### 6.6 Media, notification và quản trị

| ID | Ưu tiên | Yêu cầu |
|---|---:|---|
| FR-EXT-01 | S | Người dùng có quyền yêu cầu media upload ticket và xác nhận upload hoàn tất; ticket gắn chủ sở hữu, loại tài nguyên, content type, dung lượng dự kiến và thời hạn. |
| FR-EXT-02 | S | Người dùng đã đăng nhập xem notification của mình, số chưa đọc, đánh dấu đã đọc và đăng ký/hủy device token theo platform hỗ trợ. |
| FR-EXT-03 | S | Admin gửi broadcast qua chức năng notification được bảo vệ; hệ thống báo trạng thái dịch vụ push nếu cấu hình cho phép. |
| FR-ADM-01 | M | Admin quản lý user/role, xem doanh thu và quản lý recipe, tip, contest, entry, announcement, feedback theo API được phân quyền. |
| FR-ADM-02 | M | Hệ thống không cho Member/Guest gọi thành công API chỉ dành cho Admin. |

## 7. Quy tắc nghiệp vụ

| ID | Quy tắc |
|---|---|
| BR-01 | Email và username đăng nhập là duy nhất trong Identity; so sánh email không phân biệt hoa/thường cần được duy trì nhất quán ở mọi service. |
| BR-02 | Giá gói được server quyết định. Tài liệu hiện hành mô tả Monthly = USD 10/30 ngày, Yearly = USD 100/365 ngày; số tiền/thời hạn thực tế cần được xác nhận với cấu hình thanh toán. |
| BR-03 | Subscription còn hiệu lực dựa trên trạng thái và thời gian hết hạn được lưu; role Admin/Chef không phụ thuộc subscription. |
| BR-04 | Guest hoặc Member hết hạn không nhận toàn văn nội dung Member-only. Preview chỉ được trả nếu đã loại bỏ phần nội dung được bảo vệ. |
| BR-05 | Chỉ chủ sở hữu hoặc Admin được sửa/xóa recipe/tip; chỉ Admin được quyết định cờ IsFree. |
| BR-06 | Bài contest phải khớp loại cuộc thi: Recipe cần Ingredients và CookingProcedure; Tip cần TipContent. |
| BR-07 | Guest entry có UserId = null; tên/email người gửi được lưu để liên hệ. Member entry liên kết UserId và vẫn có snapshot thông tin người gửi theo schema hiện tại. |
| BR-08 | Một người không được vote lặp cho cùng entry theo VoterKey trong Contest service; vote được ràng buộc unique với ContestEntryId + VoterKey cho bản ghi không legacy. |
| BR-09 | Contest.IsActive và StartDate/EndDate cùng tham gia xác định khả năng nhận bài; thao tác sau hạn phải bị từ chối dù client còn hiển thị nút. |
| BR-10 | Announcement và người thắng phải giữ được liên kết logic tới Contest/Entry; thông tin người thắng được snapshot để công bố. |
| BR-11 | Rating feedback là nullable; nếu có phải từ 1 đến 5. Guest feedback lưu tên/email liên hệ. |
| BR-12 | Quan hệ giữa User, Catalog, Contest, Community, Billing, Payment, Media và Notification qua ID/event là quan hệ liên service; không giả định có SQL foreign key xuyên database. |
| BR-13 | Hệ thống khởi tạo chính xác 7 FAQ bắt buộc từ đề bài; việc quản trị FAQ bổ sung cần theo quyền được chốt. |

## 8. Yêu cầu phi chức năng

Các ngưỡng dưới đây là tiêu chí nghiệm thu/kiểm thử đề xuất lấy từ tài liệu dự án, chưa phải số liệu đo của phiên bản đang chạy.

| ID | Yêu cầu/tiêu chí đề xuất | Cách kiểm tra |
|---|---|---|
| NFR-SEC-01 | Mật khẩu không lưu dạng rõ; secret/token dịch vụ không đưa vào bundle frontend hoặc repository. | Rà soát cấu hình, DB seed và phản hồi client. |
| NFR-SEC-02 | Quyền sở hữu và role được xác minh tại API; nội dung Member-only không lộ trong response, log công khai hoặc cache dành cho Guest. | Kiểm thử API với Guest, Member hết hạn, Member còn hạn, Chef, Admin. |
| NFR-SEC-03 | API không lưu PAN/CVV; thanh toán dùng service/sandbox mô phỏng và chỉ giữ dữ liệu tối thiểu cần thiết. | Kiểm tra schema, request/response, log. |
| NFR-SEC-04 | Upload dùng HTTPS URL, giới hạn content type/dung lượng/thời hạn ticket ở server; endpoint completion xác minh ticket. | Kiểm thử MIME, kích thước, ticket hết hạn và user khác. |
| NFR-REL-01 | Luồng checkout/sự kiện có idempotency, retry hoặc outbox phù hợp để tránh giao dịch/gửi sự kiện trùng. | Gửi lại cùng request/event, mô phỏng lỗi broker. |
| NFR-PERF-01 | Tài liệu hiệu năng hiện đề xuất kiểm tra tải tới 5.000 tài khoản, 200 phiên đồng thời và 50 request/giây; mục tiêu response P95 ≤ 500 ms cần được xác nhận và đo trên môi trường chuẩn. | k6/load test; báo cáo percentile, lỗi, tài nguyên. |
| NFR-AVL-01 | Mục tiêu availability 99% theo tài liệu SRS chi tiết; cần chốt cửa sổ đo, loại trừ bảo trì và giám sát trước nghiệm thu. | Theo dõi uptime theo tháng. |
| NFR-UX-01 | Giao diện responsive tại 360/768/1280 px; các luồng dữ liệu có loading, empty, error và success state. | Kiểm thử viewport và trạng thái API. |
| NFR-A11Y-01 | Mục tiêu WCAG 2.1 AA: thao tác bàn phím, nhãn form, focus hiển thị, cấu trúc ngữ nghĩa, contrast. | Kiểm tra thủ công + axe hoặc công cụ tương đương. |
| NFR-DATA-01 | Có kế hoạch backup hằng ngày và kiểm thử phục hồi; thời gian lưu bản sao và RPO/RTO cần được chủ dự án chốt. | Bằng chứng backup/restore định kỳ. |
| NFR-MNT-01 | API trả lỗi có cấu trúc, không lộ stack trace/chi tiết SQL; log không chứa mật khẩu, token, PAN/CVV hoặc dữ liệu cá nhân không cần thiết. | Rà soát log và kiểm thử lỗi. |

## 9. Trạng thái và xử lý lỗi tối thiểu

- **Authentication:** chưa đăng nhập → yêu cầu đăng nhập cho route riêng tư; token sai/hết hạn → 401 hoặc refresh; role không đủ → 403.
- **Catalog:** đang tải, không có kết quả, lỗi API, có kết quả; recipe/tip không tồn tại → 404; nội dung trả phí không đủ quyền → trả preview an toàn hoặc từ chối theo chính sách endpoint.
- **Checkout:** đang xử lý, thành công, từ chối/lỗi; chống gửi lặp theo idempotency key.
- **Contest:** chưa mở, đang mở, hết hạn/đóng, lỗi gửi bài; server là nơi quyết định cho phép nhận bài.
- **Media/Notification:** chưa cấu hình nhà cung cấp cần trả lỗi có thể hiểu được (ví dụ dịch vụ không khả dụng), không báo thành công giả.

## 10. Tiêu chí nghiệm thu cấp sản phẩm

1. Guest không thể xem toàn văn nội dung Member-only qua UI hoặc API.
2. Member hết hạn bị giới hạn nội dung trả phí nhưng có thể đăng nhập và gia hạn.
3. Người dùng không thể thay đổi/xóa nội dung của người khác bằng cách sửa ID request.
4. Guest có thể dự thi theo thể lệ và được lưu thông tin liên hệ; bài sai loại hoặc thiếu trường bắt buộc bị từ chối.
5. Member/Guest không thể dùng API Admin; Admin có thể quản lý nghiệp vụ được cấp quyền.
6. Vote trùng cho cùng entry bị chặn; lựa chọn người thắng chỉ thực hiện bởi Admin.
7. Checkout không lấy giá do client gửi làm giá chuẩn và không lưu PAN/CVV.
8. Tài liệu ERD, test case và yêu cầu truy vết được cập nhật cùng thay đổi nghiệp vụ.

## 11. Giả định và điểm cần xác nhận

| ID | Nội dung cần chốt |
|---|---|
| Q-01 | Role CHEF là role nghiệp vụ chính thức song song với Admin hay chỉ là tài khoản tạo nội dung? Cần ma trận quyền thống nhất UI, Gateway và API. |
| Q-02 | Subscription có tạo cùng lúc đăng ký hay có thể tạo tài khoản trước rồi checkout? Chốt quy tắc khi checkout thất bại. |
| Q-03 | Quy tắc gia hạn: thời hạn mới cộng từ ngày hiện tại hay cộng tiếp từ ngày hết hạn đang còn hiệu lực? |
| Q-04 | Guest có được xem preview của recipe/tip Member-only không; preview được lộ những trường nào? |
| Q-05 | Guest vote định danh bằng IP, email hay cả hai? Nhiều người chung IP và VPN cần xử lý thế nào? Thời gian contest nào cho phép vote? |
| Q-06 | Có giới hạn số bài dự thi/người/cuộc thi không? Mã nguồn hiện không được tài liệu này dùng để khẳng định giới hạn cụ thể. |
| Q-07 | Một contest được có một hay nhiều người thắng? Quy trình công bố/đổi kết quả sau khi công bố? |
| Q-08 | Chuẩn hóa trạng thái cuộc thi: code có IsActive và thời gian; tài liệu khác có Open/Closed/Announced. Trạng thái nào là nguồn sự thật? |
| Q-09 | Feedback/Comment moderation, xóa mềm, retention, và hiển thị email người gửi cho từng role. |
| Q-10 | Các giá trị gói, thuế, đơn vị tiền, cổng sandbox, và cách xử lý payment thất bại/timeout. |
| Q-11 | Quyền tạo/sửa/xóa FAQ/category; số FAQ khởi tạo theo đề bài là 7. |
| Q-12 | SLO availability/performance, RPO/RTO, chính sách lưu/xóa tài khoản và dữ liệu cá nhân. |
| Q-13 | Khi nào bỏ database legacy JamesThewDb sau khi import? Quy trình xử lý dữ liệu lệch giữa legacy và database service. |


