# Use Case — James Thew Culinary Portal

## 1. Actor

| Actor | Mô tả |
|---|---|
| Guest | Người chưa đăng nhập; tương tác với nội dung công khai và các luồng được phép ẩn danh. |
| Member | Tài khoản MEMBER; quyền nội dung trả phí phụ thuộc hạn subscription. |
| Chef | Tài khoản CHEF; tạo nội dung và được miễn kiểm tra subscription theo backend. |
| Admin | Tài khoản ADMIN; quản trị catalog, contest, thông báo, user và feedback. |
| Payment Service | Xử lý thanh toán mô phỏng được gọi bởi Billing/Identity. |
| Media Provider | Nhận file theo upload ticket và trả URL upload an toàn. |
| Notification Provider | Phát email, push hoặc thông báo realtime nếu được cấu hình. |

## 2. Sơ đồ Use Case

```mermaid
flowchart LR
    Guest([Guest])
    Member([Member])
    Chef([Chef])
    Admin([Admin])
    Payment[Payment Service]
    Media[Media Provider]
    Notify[Notification Provider]

    subgraph Portal[James Thew Culinary Portal]
        Register([Register / Checkout])
        Login([Login / Session])
        Profile([View / Edit Profile])
        Browse([Search / View Recipes and Tips])
        Contribute([Create / Manage Own Content])
        Subscribe([Buy / Renew Subscription])
        ContestList([View Contests])
        Submit([Submit Contest Entry])
        Vote([Vote on Entry])
        Winner([Select Winner / Publish Announcement])
        Feedback([Send Feedback / Comment])
        Upload([Upload Media])
        Notifications([View / Manage Notifications])
        AdminWork([Manage Users / Content / Feedback])
    end

    Guest --> Register
    Guest --> Login
    Guest --> Browse
    Guest --> ContestList
    Guest --> Submit
    Guest --> Vote
    Guest --> Feedback

    Member --> Login
    Member --> Profile
    Member --> Browse
    Member --> Contribute
    Member --> Subscribe
    Member --> ContestList
    Member --> Submit
    Member --> Vote
    Member --> Feedback
    Member --> Upload
    Member --> Notifications

    Chef --> Login
    Chef --> Profile
    Chef --> Browse
    Chef --> Contribute
    Chef --> Upload
    Chef --> Notifications

    Admin --> Login
    Admin --> Profile
    Admin --> Browse
    Admin --> Contribute
    Admin --> ContestList
    Admin --> Winner
    Admin --> AdminWork
    Admin --> Upload
    Admin --> Notifications

    Register --> Payment
    Subscribe --> Payment
    Upload --> Media
    Winner --> Notify
    Notifications --> Notify
```

## 3. Danh mục Use Case



| ID | Use Case | Actor chính | Yêu cầu |
|---|---|---|---|
| UC-AUTH-01 | Đăng ký thành viên và checkout | Guest | FR-AUTH-01, FR-SUB-01 |
| UC-AUTH-02 | Đăng nhập và duy trì phiên | Guest, Member, Chef, Admin | FR-AUTH-02–04 |
| UC-PRO-01 | Xem/cập nhật hồ sơ | Member, Chef, Admin | FR-AUTH-05–06 |
| UC-CAT-01 | Tìm và xem công thức/mẹo | Guest, Member, Chef, Admin | FR-CAT-01–02 |
| UC-CAT-02 | Tạo và quản lý nội dung cá nhân | Member, Chef, Admin | FR-CAT-03–06 |
| UC-SUB-01 | Mua/gia hạn subscription | Member | FR-SUB-01–05 |
| UC-CON-01 | Quản lý cuộc thi | Admin | FR-CON-01–02 |
| UC-CON-02 | Nộp bài dự thi | Guest, Member | FR-CON-03–04 |
| UC-CON-03 | Bình chọn bài dự thi | Guest, Member | FR-CON-05 |
| UC-CON-04 | Chọn người thắng và công bố | Admin | FR-CON-06, FR-COM-01 |
| UC-COM-01 | Gửi feedback và bình luận | Guest, Member | FR-COM-02, FR-COM-04 |
| UC-EXT-01 | Upload media | Member, Chef, Admin | FR-EXT-01 |
| UC-EXT-02 | Nhận và quản lý thông báo | Member, Chef, Admin | FR-EXT-02–03 |

## 4. Đặc tả Use Case

### UC-AUTH-01 — Đăng ký thành viên và checkout

- **Mục tiêu:** Tạo tài khoản mới và kích hoạt quyền thành viên khi thanh toán thành công.
- **Actor chính:** Guest. **Actor phụ:** Payment Service.
- **Kích hoạt:** Guest chọn đăng ký và một gói cước.
- **Điều kiện trước:** Guest chưa dùng email/username đã đăng ký; service thanh toán khả dụng.
- **Luồng chính:**
  1. Guest mở form đăng ký và nhập thông tin tài khoản.
  2. Guest chọn Monthly hoặc Yearly và nhập thông tin thanh toán mô phỏng được yêu cầu.
  3. Client gửi yêu cầu đăng ký; server xác thực dữ liệu và kiểm tra tính duy nhất.
  4. Server xác định giá gói, gọi quy trình thanh toán và tạo tài khoản/subscription theo kết quả hợp lệ.
  5. Hệ thống trả kết quả thành công, cấp access token và đặt refresh token theo chính sách cookie.
- **Luồng thay thế/ngoại lệ:**
  - A1: Email hoặc username đã tồn tại → từ chối tạo tài khoản, chỉ rõ trường bị trùng.
  - A2: Thiếu/sai trường → trả lỗi validation, không tạo tài khoản.
  - A3: Thanh toán bị từ chối hoặc service không sẵn sàng → không cấp quyền premium; trạng thái tài khoản/giao dịch phải nhất quán và có thể thử lại.
  - A4: Client gửi amount khác cấu hình → bỏ qua giá client, dùng giá server.
- **Điều kiện sau:** Tài khoản và subscription phản ánh kết quả thanh toán; không lưu PAN/CVV.
- **Cần xác nhận:** Tài khoản có được tạo trạng thái chưa kích hoạt nếu checkout thất bại không.

### UC-AUTH-02 — Đăng nhập và duy trì phiên

- **Mục tiêu:** Xác thực người dùng và duy trì phiên an toàn.
- **Actor chính:** Guest hoặc người dùng có tài khoản.
- **Điều kiện trước:** Tài khoản tồn tại và không bị chặn theo chính sách.
- **Luồng chính:**
  1. Người dùng nhập email/username và mật khẩu.
  2. Server xác thực thông tin và trạng thái người dùng.
  3. Hệ thống trả access token và refresh token cookie.
  4. Khi access token hết hạn, client gọi refresh; server xác thực và xoay vòng refresh token.
  5. Khi đăng xuất, server thu hồi refresh token và xóa cookie.
- **Ngoại lệ:** Thông tin sai → 401; refresh token thiếu/hết hạn/đã thu hồi → từ chối refresh và xóa cookie.
- **Điều kiện sau:** Chỉ token đang hiệu lực mới duy trì được phiên.

### UC-PRO-01 — Xem/cập nhật hồ sơ

- **Mục tiêu:** Cho người dùng xem và sửa thông tin cá nhân.
- **Actor chính:** Member, Chef, Admin.
- **Điều kiện trước:** Đã đăng nhập.
- **Luồng chính:** Mở Profile → hệ thống xác định UserId từ token → hiển thị hồ sơ và trạng thái subscription → người dùng sửa trường cho phép → server validate và lưu → trả hồ sơ mới.
- **Ngoại lệ:** Token không hợp lệ → 401; dữ liệu không hợp lệ → validation error; request cố sửa UserId/role của người khác → từ chối.
- **Điều kiện sau:** Chỉ hồ sơ của actor được cập nhật.

### UC-CAT-01 — Tìm và xem công thức/mẹo

- **Mục tiêu:** Tìm nội dung phù hợp quyền truy cập.
- **Actor chính:** Guest, Member, Chef, Admin.
- **Luồng chính:** Mở Recipes hoặc Tips → nhập từ khóa/lọc category → xem danh sách có phân trang → chọn nội dung → server đánh giá quyền → hiển thị nội dung đầy đủ nếu đủ quyền.
- **Luồng thay thế:**
  - A1: Không có kết quả → hiển thị trạng thái rỗng.
  - A2: Guest hoặc Member hết hạn xem bài trả phí → chỉ nhận preview đã lược bỏ phần được bảo vệ hoặc bị từ chối; hiển thị lời mời đăng nhập/gia hạn.
  - A3: API lỗi → hiển thị lỗi và hành động thử lại.
- **Điều kiện sau:** Nội dung độc quyền không bị lộ trong response cho actor không có quyền.

### UC-CAT-02 — Tạo và quản lý nội dung cá nhân

- **Mục tiêu:** Cho Member/Chef đóng góp recipe/tip và quản lý bài do mình sở hữu.
- **Actor chính:** Member hoặc Chef. Admin có thể quản lý theo quyền.
- **Điều kiện trước:** Đã đăng nhập với role có quyền tạo nội dung.
- **Luồng chính:** Mở My Recipes → chọn Recipe hoặc Tip → nhập các trường bắt buộc → gửi → server xác thực payload/owner/role → lưu → bài xuất hiện trong danh sách cá nhân.
- **Ngoại lệ:** Thiếu nguyên liệu/quy trình hoặc nội dung tip → không lưu; sửa/xóa ID của người khác → 403/404; Member/Chef cố bật IsFree → server giữ chính sách mặc định và không cấp quyền đặt visibility.
- **Điều kiện sau:** Bài mới gắn đúng AuthorId; thao tác sửa/xóa được giới hạn theo ownership.

### UC-SUB-01 — Mua hoặc gia hạn subscription

- **Mục tiêu:** Kích hoạt/gia hạn quyền truy cập nội dung trả phí.
- **Actor chính:** Member. **Actor phụ:** Billing/Payment Service.
- **Điều kiện trước:** Tài khoản đăng nhập.
- **Luồng chính:** Mở Profile/subscription → chọn gói → server tính giá và kỳ hạn → xác nhận thanh toán → lưu Payment và Subscription → cập nhật quyền truy cập → hiển thị kết quả.
- **Ngoại lệ:** Checkout bị từ chối/timeout → không cấp quyền mới; gửi lại cùng idempotency key không tạo giao dịch trùng.
- **Điều kiện sau:** Thời hạn quyền phản ánh giao dịch thành công.
- **Cần xác nhận:** Gia hạn khi gói còn hiệu lực tính nối tiếp hay bắt đầu từ thời điểm thanh toán.

### UC-CON-01 — Quản lý cuộc thi

- **Mục tiêu:** Tạo và đóng/xóa cuộc thi.
- **Actor chính:** Admin.
- **Điều kiện trước:** Admin đã đăng nhập.
- **Luồng chính:** Mở Dashboard → tạo contest → nhập tiêu đề, mô tả, loại và thời gian → server validate → contest được lưu và xuất hiện ở trang công khai.
- **Luồng thay thế:** Admin xóa contest → server áp dụng chính sách lưu/xóa lịch sử hiện có; contest không hợp lệ hoặc ID không tồn tại → lỗi.
- **Ngoại lệ:** Member/Guest gọi create/delete → 401/403.
- **Điều kiện sau:** Contest lưu loại và cửa sổ nhận bài; server quyết định trạng thái nhận bài.

### UC-CON-02 — Nộp bài dự thi

- **Mục tiêu:** Gửi bài đúng loại vào contest đang nhận bài.
- **Actor chính:** Guest hoặc Member.
- **Điều kiện trước:** Contest tồn tại và đang mở trong khoảng thời gian cho phép.
- **Luồng chính:**
  1. Actor mở danh sách/chi tiết contest.
  2. Chọn gửi bài; form thay đổi theo ContestType.
  3. Guest nhập tên/email; Member đã đăng nhập được gắn UserId.
  4. Actor nhập tiêu đề và nội dung bắt buộc.
  5. Server kiểm tra trạng thái, ngày, loại bài và dữ liệu.
  6. Server lưu entry và xác nhận thành công.
- **Luồng thay thế:** Recipe thiếu Ingredients/CookingProcedure hoặc Tip thiếu TipContent → báo lỗi và không lưu; contest chưa mở/đã đóng → từ chối; Guest thiếu email hợp lệ → yêu cầu bổ sung.
- **Điều kiện sau:** Entry liên kết Contest; Guest không cần tài khoản để dự thi.

### UC-CON-03 — Bình chọn bài dự thi

- **Mục tiêu:** Ghi nhận một vote hợp lệ cho entry.
- **Actor chính:** Guest hoặc Member.
- **Điều kiện trước:** Contest/entry được công khai bình chọn.
- **Luồng chính:** Actor mở bài cộng đồng → chọn Vote → cung cấp dữ liệu định danh Guest nếu được yêu cầu → server xác định voter key → lưu vote và cập nhật số đếm → trả kết quả.
- **Ngoại lệ:** Vote lặp theo voter key → từ chối hoặc trả kết quả đã tồn tại mà không tăng đếm; entry không tồn tại → 404; contest không cho vote → từ chối.
- **Điều kiện sau:** Vote được gắn với đúng entry; email/IP không hiển thị công khai.
- **Cần xác nhận:** Chính sách vote theo email/IP, thời gian vote và xử lý nhiều người dùng chung IP.

### UC-CON-04 — Chọn người thắng và công bố

- **Mục tiêu:** Admin chọn entry chiến thắng và công bố kết quả.
- **Actor chính:** Admin. **Actor phụ:** Notification Provider.
- **Điều kiện trước:** Contest tồn tại; Admin xem được danh sách entry.
- **Luồng chính:** Admin mở contest → sắp xếp/xem entry và vote → chọn entry thắng → xác nhận → hệ thống ghi nhận IsWinner → Admin tạo announcement → announcement hiển thị công khai → notification gửi nếu được cấu hình.
- **Ngoại lệ:** Actor không phải Admin → từ chối; entry không thuộc contest hợp lệ/không tồn tại → từ chối; gửi thông báo lỗi → announcement vẫn cần trạng thái rõ ràng để tránh thông báo trùng.
- **Điều kiện sau:** Kết quả công bố có liên kết contest/entry và snapshot tên người thắng.

### UC-COM-01 — Gửi feedback và bình luận

- **Mục tiêu:** Gửi ý kiến về website hoặc recipe.
- **Actor chính:** Guest hoặc Member.
- **Luồng chính:** Mở trang Feedback hoặc recipe → nhập tên/email nếu yêu cầu, comment, rating và media URL tùy chọn → gửi → server validate → lưu feedback → hiển thị xác nhận.
- **Ngoại lệ:** Rating ngoài 1–5, email sai hoặc comment rỗng/không hợp lệ → không lưu; API lỗi → cho phép thử lại.
- **Điều kiện sau:** Feedback chung có RecipeId rỗng; feedback recipe gắn RecipeId. Thông tin liên hệ chỉ hiển thị cho role được phép.

### UC-EXT-01 — Upload media

- **Mục tiêu:** Tải ảnh/video lên nhà cung cấp mà không đưa secret provider vào client.
- **Actor chính:** Người dùng đã đăng nhập. **Actor phụ:** Media Provider.
- **Luồng chính:** Client yêu cầu upload ticket → server kiểm tra quyền, loại tài nguyên và dung lượng → trả ticket/đích upload → client tải file → client báo hoàn tất → server xác thực ticket và ghi metadata URL.
- **Ngoại lệ:** Ticket hết hạn, user khác dùng ticket, MIME/dung lượng không hợp lệ hoặc provider lỗi → từ chối; không đánh dấu hoàn tất giả.
- **Điều kiện sau:** Media ticket có owner, resource type, thời hạn và trạng thái hoàn tất.

### UC-EXT-02 — Nhận và quản lý thông báo

- **Mục tiêu:** Người dùng theo dõi thông báo tài khoản và cập nhật trạng thái đọc.
- **Actor chính:** Member, Chef, Admin. Admin có thể broadcast.
- **Luồng chính:** Người dùng mở Notification Center → hệ thống trả notification gắn UserId → người dùng đánh dấu một hoặc tất cả đã đọc → trạng thái được lưu.
- **Luồng thay thế:** Người dùng đăng ký device token → server lưu theo user/platform; hủy đăng ký → token bị gỡ theo chính sách.
- **Ngoại lệ:** Người dùng cố đọc/sửa notification của người khác → từ chối; push/email provider không cấu hình → API báo dịch vụ không khả dụng.
- **Điều kiện sau:** Trạng thái notification và token phản ánh thao tác thành công.

