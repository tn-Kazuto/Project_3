# James Thew Recipe & Contest Website – Test Cases

Bộ test case chi tiết (231 case) cho Project_3, truy vết về các file SRS (FR-/BR-/NFR-/SEC-/PERF-/UI-).

**Trạng thái** mỗi case: ☐ Not Run / ✔ Pass / ✖ Fail / ⚠ Blocked. Cập nhật cột KQ khi chạy test; ghi chú lỗi (Actual result, Bug ID) ở tracker của nhóm hoặc ngay dưới case.
**Loại**: Functional, Negative (dữ liệu/luồng sai), Boundary (giá trị biên), Security, UI/UX, Performance. **Ưu tiên**: High / Medium / Low.

## Tổng quan

| Module | Số case | High | Medium | Low |
|---|--:|--:|--:|--:|
| [Home](#home) | 7 | 4 | 1 | 2 |
| [Auth & Profile](#auth-profile) | 34 | 15 | 18 | 1 |
| [Subscription](#subscription) | 14 | 7 | 6 | 1 |
| [Recipes](#recipes) | 42 | 22 | 19 | 1 |
| [Tips](#tips) | 12 | 5 | 7 | 0 |
| [Contests](#contests) | 32 | 17 | 12 | 3 |
| [Announcements](#announcements) | 7 | 3 | 3 | 1 |
| [Feedback](#feedback) | 17 | 9 | 8 | 0 |
| [FAQ](#faq) | 4 | 1 | 1 | 2 |
| [Admin](#admin) | 7 | 2 | 5 | 0 |
| [System](#system) | 11 | 3 | 6 | 2 |
| [Security](#security) | 17 | 8 | 9 | 0 |
| [Performance](#performance) | 12 | 3 | 6 | 3 |
| [UI/UX](#ui-ux) | 15 | 4 | 8 | 3 |
| **Tổng** | **231** | **103** | **109** | **19** |

## Dữ liệu test dùng chung

| Alias | Mô tả | Chi tiết |
|---|---|---|
| ADMIN | Admin (James) | admin@jamesthew.test / Admin@123 (seed bởi DbInitializer; dùng mật khẩu đã cấu hình) |
| M1 | Member, Monthly, còn hạn | member1@test.com / Member@123 – còn 20 ngày; sở hữu R3, T3, entry E1 |
| M2 | Member, Yearly, còn hạn | member2@test.com / Member@123 – sở hữu R4, mẹo của M2, entry E2 |
| MX | Member hết hạn | expired@test.com / Member@123 – EndDate = hôm qua |
| MS | Member sắp hết hạn | soon@test.com / Member@123 – còn 5 ngày |
| Guest | Không có tài khoản | guest@test.com, tên An Nguyen (dùng cho bài dự thi và feedback) |
| R1 | Công thức Free | Classic Tomato Basil Soup, danh mục Vegetarian, chính thức (ADMIN) |
| R2 | Công thức MembersOnly | Truffle Risotto, danh mục Italian, chính thức (ADMIN) |
| R3 / R4 | Công thức MembersOnly của thành viên | R3 của M1; R4 của M2 |
| T1 / T2 / T3 | Mẹo | T1 Free (ADMIN); T2 MembersOnly (ADMIN); T3 MembersOnly (M1) |
| C1 | Cuộc thi Open – loại Recipe | EndDate = +14 ngày |
| C2 | Cuộc thi Open – loại Tip | EndDate = +14 ngày |
| C3 | Cuộc thi Closed – loại Recipe | Entries: E1 (M1), E2 (M2), E3 (Guest); chưa có người thắng |
| C4 | Cuộc thi Announced | Đã chọn và công bố người thắng |
| C5 | Cuộc thi chưa bắt đầu | StartDate ở tương lai |
| C6 | Cuộc thi đã xóa mềm | Không được hiển thị cho người dùng |
| Thẻ sandbox | Cổng thanh toán sandbox | Chấp nhận: 4242 4242 4242 4242 / Từ chối: 4000 0000 0000 0002 (điều chỉnh theo sandbox bạn cài đặt) |
| Gói | BR-01 | Monthly = 10 USD / 30 ngày; Yearly = 100 USD / 365 ngày |
| Dữ liệu lớn | Test hiệu năng | Seed 5.000 công thức/mẹo, 1.000 thành viên cho các case PERF-* |

## Home

| ID | Loại | Ưu tiên | Requirement | Tiêu đề | Điều kiện | Dữ liệu | Các bước | Kết quả mong đợi | KQ |
|---|---|---|---|---|---|---|---|---|:-:|
| **HOME-01** | Functional | High | FR-HOME-01,02 | Home hiển thị giới thiệu James và thông tin liên hệ | Chưa đăng nhập | - | 1. Mở /&lt;br&gt;2. Cuộn xem toàn bộ trang | • Có ảnh, tiểu sử James (khách sạn 5 sao, sách, TV, lớp cuối tuần)&lt;br&gt;• Có block thông tin liên hệ khách hàng (tên, địa chỉ, email, điện thoại) ở Home hoặc footer | ☐ |
| **HOME-02** | Functional | Medium | FR-HOME-03 | Home hiển thị công thức Free nổi bật, cuộc thi mở, thông báo mới | Có &gt;=6 công thức Free, C1, C2 Open, &gt;=1 announcement | - | Mở / | • Tối đa 6 công thức Free và không có công thức MembersOnly&lt;br&gt;• Hiển thị cuộc thi Open&lt;br&gt;• Hiển thị thông báo mới nhất&lt;br&gt;• Có nút Join now | ☐ |
| **HOME-03** | Functional | Low | FR-HOME-03 | Home khi chưa có dữ liệu | DB chỉ có dữ liệu seed, không có recipe/contest/announcement | - | Mở / | Hiển thị empty state thân thiện, không lỗi, không vùng trống vỡ layout | ☐ |
| **HOME-04** | Functional | High | FR-HOME-04 | Menu của Guest | Chưa đăng nhập | - | 1. Mở /&lt;br&gt;2. Quan sát menu | • Có Home, Login/Register, Free Recipes, Contests, Announcements, Feedback, FAQ&lt;br&gt;• Không có menu Member/Admin | ☐ |
| **HOME-05** | Functional | High | FR-HOME-04,FR-MEM-01 | Menu của Member | Đăng nhập M1 | M1 | 1. Đăng nhập&lt;br&gt;2. Quan sát menu | • Có Home, My Profile, Recipes, Tips, Announcements, Feedback, Contests, Send Tip, Send Recipe, Community, My Posts, FAQ&lt;br&gt;• Không có menu Admin, không có Login/Register | ☐ |
| **HOME-06** | Functional | High | FR-HOME-04,FR-ADM-01 | Menu của Admin | Đăng nhập ADMIN | ADMIN | 1. Đăng nhập&lt;br&gt;2. Quan sát menu | Có Home, Profile, Recipes (all), Search, Feedbacks, Contests (post/remove), Contest Entries, Announcements, Upload Tip, Upload Recipe, Manage My Uploads, FAQ | ☐ |
| **HOME-07** | UI/UX | Low | FR-HOME-01 | Nút Join now điều hướng đúng | Chưa đăng nhập | - | Bấm Join now | Chuyển tới trang Register | ☐ |

## Auth & Profile

| ID | Loại | Ưu tiên | Requirement | Tiêu đề | Điều kiện | Dữ liệu | Các bước | Kết quả mong đợi | KQ |
|---|---|---|---|---|---|---|---|---|:-:|
| **AUTH-01** | Functional | High | FR-AUTH-01,02, FR-SUB-03 | Đăng ký gói Monthly thành công | Email chưa tồn tại | Tên: Linh Tran; Email: new1@test.com; MK: Member@123; Gói: Monthly; Thẻ sandbox hợp lệ | 1. Mở /register&lt;br&gt;2. Nhập thông tin hợp lệ&lt;br&gt;3. Chọn gói Monthly&lt;br&gt;4. Sang bước thanh toán, nhập thẻ hợp lệ&lt;br&gt;5. Xác nhận thanh toán | • Thanh toán thành công, hiển thị biên nhận 10.00 USD&lt;br&gt;• Tạo user Active + Subscription Paid, EndDate = StartDate + 30 ngày&lt;br&gt;• Đăng nhập được bằng tài khoản mới | ☐ |
| **AUTH-02** | Functional | High | FR-AUTH-01, FR-SUB-03 | Đăng ký gói Yearly thành công | Email chưa tồn tại | Email: new2@test.com; Gói: Yearly | 1. Thực hiện luồng đăng ký, chọn Yearly&lt;br&gt;2. Thanh toán thành công | • Biên nhận 100.00 USD&lt;br&gt;• EndDate = StartDate + 365 ngày | ☐ |
| **AUTH-03** | Negative | High | FR-AUTH-01, BR-15 | Đăng ký với email đã tồn tại | M1 đã tồn tại | Email: member1@test.com | 1. Nhập form với email trùng&lt;br&gt;2. Gửi | • Lỗi EMAIL_EXISTS "This email is already registered."&lt;br&gt;• Không chuyển sang bước thanh toán&lt;br&gt;• Không tạo thêm user | ☐ |
| **AUTH-04** | Negative | Medium | FR-AUTH-01, BR-15 | Email trùng khác hoa/thường | M1 đã tồn tại | Email: MEMBER1@Test.com | Đăng ký với email viết hoa | Bị từ chối như trùng email | ☐ |
| **AUTH-05** | Negative | High | FR-AUTH-01 | Email sai định dạng | - | abc; abc@; @test.com; a b@test.com; email 255 ký tự | 1. Nhập lần lượt từng giá trị&lt;br&gt;2. Gửi | • Mỗi giá trị báo lỗi định dạng tại trường Email&lt;br&gt;• Không gửi API hoặc API trả 400 | ☐ |
| **AUTH-06** | Negative | High | FR-AUTH-01, SEC-03 | Mật khẩu yếu | - | Abc123 (7 ký tự); abcdefg1; ABCDEFG1; Abcdefgh | 1. Nhập từng mật khẩu&lt;br&gt;2. Gửi | • Mỗi trường hợp bị từ chối: thiếu độ dài/chữ hoa/chữ thường/số&lt;br&gt;• Thông báo nêu rõ quy tắc | ☐ |
| **AUTH-07** | Negative | Medium | FR-AUTH-01 | Xác nhận mật khẩu không khớp | - | MK: Member@123; Xác nhận: Member@124 | 1. Nhập&lt;br&gt;2. Gửi | Lỗi tại trường Confirm password | ☐ |
| **AUTH-08** | Negative | Medium | FR-AUTH-01 | Bỏ trống các trường bắt buộc | - | Để trống từng trường: tên, email, mật khẩu, xác nhận | Gửi form | • Hiển thị lỗi bắt buộc dưới từng trường trống&lt;br&gt;• Dữ liệu đã nhập được giữ lại | ☐ |
| **AUTH-09** | Boundary | Medium | FR-AUTH-01 | Biên độ độ dài Họ tên (2–100) | - | 1, 2, 100, 101 ký tự | Đăng ký với từng độ dài | • 1 và 101 bị từ chối&lt;br&gt;• 2 và 100 được chấp nhận | ☐ |
| **AUTH-10** | Negative | Medium | FR-AUTH-01 | Không chọn gói | - | Không chọn gói | 1. Điền thông tin hợp lệ&lt;br&gt;2. Tiếp tục không chọn gói | Chặn và yêu cầu chọn gói | ☐ |
| **AUTH-11** | Negative | High | FR-AUTH-02, BR-02 | Thanh toán thất bại không kích hoạt tài khoản | - | Thẻ sandbox bị từ chối | 1. Đăng ký hợp lệ&lt;br&gt;2. Thanh toán bằng thẻ bị từ chối&lt;br&gt;3. Thử đăng nhập bằng email vừa đăng ký | • Thông báo PAYMENT_FAILED, cho thử lại&lt;br&gt;• Không có user Active/Subscription Paid&lt;br&gt;• Không đăng nhập được | ☐ |
| **AUTH-12** | Functional | Medium | FR-AUTH-02 | Thanh toán lại sau khi thất bại | Đã có lần thanh toán thất bại ở AUTH-11 | Thẻ hợp lệ | Thử thanh toán lại | Thành công, chỉ có 1 user và 1 Subscription Paid cho email đó | ☐ |
| **AUTH-13** | Negative | Medium | FR-AUTH-01, FR-SYS | Bấm đúp nút thanh toán | - | - | Ở bước thanh toán, bấm đúp nhanh nút Pay | • Nút bị vô hiệu sau lần bấm đầu&lt;br&gt;• Chỉ 1 giao dịch và 1 Subscription được tạo | ☐ |
| **AUTH-14** | Functional | High | FR-AUTH-03 | Đăng nhập Member thành công | M1 active | member1@test.com / Member@123 | 1. Mở /login&lt;br&gt;2. Nhập&lt;br&gt;3. Đăng nhập | • Nhận JWT&lt;br&gt;• Chuyển tới Home Member&lt;br&gt;• Menu đổi sang Member | ☐ |
| **AUTH-15** | Functional | High | FR-AUTH-03 | Đăng nhập Admin | - | ADMIN | Đăng nhập bằng ADMIN | • Chuyển tới Admin Dashboard&lt;br&gt;• Menu Admin | ☐ |
| **AUTH-16** | Negative | High | FR-AUTH-03, SEC-05 | Đăng nhập sai mật khẩu | M1 active | member1@test.com / Wrong@123 | Đăng nhập | • Thông báo AUTH_INVALID "Invalid email or password."&lt;br&gt;• Không cấp token | ☐ |
| **AUTH-17** | Negative | High | FR-AUTH-03, SEC-05 | Đăng nhập email không tồn tại cho cùng thông báo | - | nobody@test.com / Member@123 | Đăng nhập | Cùng thông báo và mã như AUTH-16, thời gian phản hồi tương đương | ☐ |
| **AUTH-18** | Negative | Medium | FR-AUTH-03 | Đăng nhập bỏ trống trường | - | Để trống email hoặc mật khẩu | Gửi form | Báo lỗi bắt buộc, không gọi API hoặc API trả 400 | ☐ |
| **AUTH-19** | Security | High | FR-AUTH-05, SEC-04 | Khóa tạm sau 5 lần sai | M1 active, chưa bị khóa | MK sai x5 rồi MK đúng | 1. Đăng nhập sai 5 lần liên tiếp&lt;br&gt;2. Lần 6 nhập đúng mật khẩu | Lần 6 bị từ chối AUTH_LOCKED "Try again in 15 minutes." | ☐ |
| **AUTH-20** | Security | Medium | FR-AUTH-05 | Hết thời gian khóa 15 phút | Sau AUTH-19 | - | 1. Chờ hết 15 phút (hoặc chỉnh đồng hồ/cấu hình test)&lt;br&gt;2. Đăng nhập đúng | Đăng nhập thành công | ☐ |
| **AUTH-21** | Security | Medium | FR-AUTH-05 | Đăng nhập đúng reset bộ đếm sai | M1 active | - | 1. Sai 3 lần&lt;br&gt;2. Đăng nhập đúng&lt;br&gt;3. Sai thêm 3 lần | Không bị khóa vì bộ đếm được reset sau lần đúng | ☐ |
| **AUTH-22** | Functional | Medium | FR-SYS-03 | returnUrl sau đăng nhập | Chưa đăng nhập | URL R2 chi tiết | 1. Guest mở /recipes/{R2}&lt;br&gt;2. Bị chuyển /login?returnUrl=...&lt;br&gt;3. Đăng nhập M1 | Sau đăng nhập quay lại đúng trang R2 | ☐ |
| **AUTH-23** | Functional | High | FR-AUTH-04 | Đăng xuất | Đang đăng nhập M1 | - | 1. Bấm Logout&lt;br&gt;2. Bấm Back trình duyệt&lt;br&gt;3. Gọi API cần đăng nhập | • Quay về Home, menu Guest&lt;br&gt;• Token bị xóa&lt;br&gt;• Trang bảo vệ chuyển về Login | ☐ |
| **AUTH-24** | Security | High | SEC-02 | Token hết hạn | Đăng nhập M1, token TTL &lt;=60 phút | Token quá hạn | Dùng token hết hạn gọi GET /api/me | • 401&lt;br&gt;• Frontend chuyển về Login kèm thông báo phiên hết hạn | ☐ |
| **AUTH-25** | Security | High | SEC-02 | Token bị sửa | Có token hợp lệ | Đổi claim role thành Admin, giữ nguyên chữ ký cũ | Gọi API admin với token đã sửa | 401 do sai chữ ký | ☐ |
| **AUTH-26** | Security | Medium | FR-ADM-03 | Tài khoản bị Admin khóa không đăng nhập được | M1 bị khóa bởi Admin | M1 | Đăng nhập | • Từ chối với thông báo tài khoản bị vô hiệu hóa&lt;br&gt;• Token cũ của M1 không còn dùng được | ☐ |
| **AUTH-27** | Functional | Medium | FR-AUTH-06, FR-SUB-04 | Xem hồ sơ kèm gói và ngày hết hạn | Đăng nhập M1 | - | Mở My Profile | • Hiển thị tên, email (chỉ đọc), điện thoại, giới thiệu, avatar&lt;br&gt;• Hiển thị gói hiện tại và ngày hết hạn đúng | ☐ |
| **AUTH-28** | Functional | High | FR-AUTH-06 | Sửa hồ sơ hợp lệ | Đăng nhập M1 | Tên: Linh Tran 2; SĐT: 0912345678; Bio: 100 ký tự | 1. Sửa các trường&lt;br&gt;2. Lưu&lt;br&gt;3. Tải lại trang | • Lưu thành công, toast thành công&lt;br&gt;• Dữ liệu mới hiển thị sau khi tải lại | ☐ |
| **AUTH-29** | Negative | Medium | FR-AUTH-06 | Sửa hồ sơ không hợp lệ | Đăng nhập M1 | Tên rỗng; Tên 101 ký tự; SĐT chứa chữ; Bio vượt giới hạn | 1. Nhập từng giá trị&lt;br&gt;2. Lưu | Báo lỗi validate, không lưu | ☐ |
| **AUTH-30** | Security | Medium | FR-AUTH-06 | Không đổi được email qua API | Đăng nhập M1 | Gửi PUT /api/profile kèm email mới | 1. Gửi request trực tiếp&lt;br&gt;2. Kiểm tra DB | Email không đổi (bỏ qua hoặc 400) | ☐ |
| **AUTH-31** | Functional | Low | FR-AUTH-06 | Upload avatar hợp lệ | Đăng nhập M1 | avatar.jpg 1 MB | 1. Chọn ảnh&lt;br&gt;2. Lưu | Avatar hiển thị ở profile và dropdown người dùng | ☐ |
| **AUTH-32** | Functional | Medium | FR-AUTH-07 | Đổi mật khẩu thành công | Đăng nhập M1 | Cũ: Member@123; Mới: Member@456 | 1. Nhập mật khẩu cũ và mới hợp lệ&lt;br&gt;2. Lưu&lt;br&gt;3. Đăng xuất&lt;br&gt;4. Đăng nhập bằng MK mới | • Đổi thành công&lt;br&gt;• MK cũ không còn đăng nhập được | ☐ |
| **AUTH-33** | Negative | Medium | FR-AUTH-07 | Đổi mật khẩu sai mật khẩu cũ | Đăng nhập M1 | Cũ: Sai@123 | 1. Nhập sai mật khẩu cũ&lt;br&gt;2. Lưu | Bị từ chối, mật khẩu không đổi | ☐ |
| **AUTH-34** | Negative | Medium | FR-AUTH-07, SEC-03 | Đổi mật khẩu mới yếu | Đăng nhập M1 | Mới: abc | 1. Nhập mật khẩu cũ đúng, mới yếu&lt;br&gt;2. Lưu | Bị từ chối theo chính sách mật khẩu | ☐ |

## Subscription

| ID | Loại | Ưu tiên | Requirement | Tiêu đề | Điều kiện | Dữ liệu | Các bước | Kết quả mong đợi | KQ |
|---|---|---|---|---|---|---|---|---|:-:|
| **SUB-01** | Functional | High | FR-SUB-01, BR-01 | Hiển thị đúng 2 gói và giá | - | - | Mở /register hoặc /membership | • Hiển thị Monthly 10 USD và Yearly 100 USD&lt;br&gt;• Hiển thị quyền lợi gói&lt;br&gt;• Gói năm ghi tiết kiệm 20 USD so với 12 tháng | ☐ |
| **SUB-02** | Functional | High | FR-SUB-03 | Ngày bắt đầu và hết hạn gói Monthly | Đăng ký mới | - | 1. Hoàn tất đăng ký Monthly&lt;br&gt;2. Kiểm tra bảng Subscriptions | • StartDate = thời điểm thanh toán (UTC)&lt;br&gt;• EndDate = +30 ngày&lt;br&gt;• Status = Paid&lt;br&gt;• Amount = 10 | ☐ |
| **SUB-03** | Functional | High | FR-SUB-03 | Ngày hết hạn gói Yearly | Đăng ký mới | - | Hoàn tất đăng ký Yearly | • EndDate = +365 ngày&lt;br&gt;• Amount = 100 | ☐ |
| **SUB-04** | Security | High | FR-SUB-02, SEC-12 | Không lưu số thẻ và CVV | Sau một giao dịch thanh toán | Thẻ 4242 4242 4242 4242, CVV 123 | 1. Thanh toán&lt;br&gt;2. Truy vấn toàn bộ DB và log ứng dụng tìm số thẻ/CVV | • Không tồn tại số thẻ đầy đủ hay CVV&lt;br&gt;• Chỉ có PaymentRef, số tiền, trạng thái | ☐ |
| **SUB-05** | Functional | High | NFR-REL-02 | Thanh toán và kích hoạt là atomic | Giả lập lỗi DB sau khi cổng thanh toán OK | - | 1. Bật cờ test lỗi sau bước thanh toán&lt;br&gt;2. Thanh toán&lt;br&gt;3. Kiểm tra DB | • Rollback toàn bộ&lt;br&gt;• Không có Subscription Paid khi user chưa Active (hoặc ngược lại)&lt;br&gt;• Người dùng thấy lỗi rõ ràng | ☐ |
| **SUB-06** | Functional | High | FR-SUB-04, BR-03 | Gói hết hạn không xem được Members-only | Đăng nhập MX (hết hạn hôm qua) | R2 | 1. Mở danh sách Recipes&lt;br&gt;2. Mở chi tiết R2 trực tiếp | • Danh sách chỉ có công thức Free&lt;br&gt;• R2: 403 SUBSCRIPTION_EXPIRED kèm gợi ý gia hạn | ☐ |
| **SUB-07** | Functional | Medium | BR-03 | Gói hết hạn vẫn dùng được chức năng cơ bản | Đăng nhập MX | - | 1. Đăng nhập&lt;br&gt;2. Xem Free&lt;br&gt;3. Mở Profile&lt;br&gt;4. Mở Membership | Đăng nhập được, xem được Free, vào được Profile, Membership có nút gia hạn | ☐ |
| **SUB-08** | Boundary | High | FR-SUB-04 | Biên thời điểm hết hạn | Subscription EndDate = T | Đặt EndDate = hiện tại +1 phút rồi -1 phút | Gọi R2 trước và sau EndDate | • Trước EndDate: 200&lt;br&gt;• Sau EndDate: 403 SUBSCRIPTION_EXPIRED (kiểm tra mỗi request) | ☐ |
| **SUB-09** | Functional | Medium | FR-SUB-05 | Gia hạn khi gói còn hạn cộng dồn | Đăng nhập M1, còn 10 ngày | Gói Monthly | 1. Vào Membership&lt;br&gt;2. Chọn Monthly&lt;br&gt;3. Thanh toán thành công | EndDate mới = EndDate cũ + 30 ngày (không tính từ hôm nay) | ☐ |
| **SUB-10** | Functional | Medium | FR-SUB-05 | Gia hạn sau khi hết hạn tính từ hiện tại | Đăng nhập MX | Gói Yearly | Gia hạn thanh toán thành công | • EndDate = hiện tại + 365 ngày&lt;br&gt;• Xem được Members-only ngay lập tức | ☐ |
| **SUB-11** | Functional | Medium | FR-MEM-03 | Banner trạng thái gói | Đăng nhập MS (còn 5 ngày), MX, M1 (còn 20 ngày) | - | Đăng nhập lần lượt 3 tài khoản | • MS: banner sắp hết hạn (&lt;=7 ngày)&lt;br&gt;• MX: banner đã hết hạn&lt;br&gt;• M1: không banner cảnh báo | ☐ |
| **SUB-12** | Functional | Low | FR-SUB-06 | Admin xem danh sách đăng ký và thanh toán | Đăng nhập ADMIN | - | 1. Mở Admin &gt; Subscriptions&lt;br&gt;2. Lọc theo gói và trạng thái | • Danh sách đúng&lt;br&gt;• Lọc cho kết quả đúng | ☐ |
| **SUB-13** | Security | Medium | FR-SUB-02 | Gửi trùng giao dịch thanh toán | - | Cùng PaymentRef | Gửi lại request thanh toán với cùng tham chiếu | Không tạo Subscription thứ hai | ☐ |
| **SUB-14** | Negative | Medium | FR-SUB-02 | Thông tin thanh toán không hợp lệ | Ở bước thanh toán | Số thẻ sai Luhn; hết hạn quá khứ; CVV 2 số | 1. Nhập từng giá trị&lt;br&gt;2. Gửi | Báo lỗi validate, không tạo giao dịch | ☐ |

## Recipes

| ID | Loại | Ưu tiên | Requirement | Tiêu đề | Điều kiện | Dữ liệu | Các bước | Kết quả mong đợi | KQ |
|---|---|---|---|---|---|---|---|---|:-:|
| **REC-01** | Functional | High | FR-REC-01 | Guest xem danh sách công thức Free | Chưa đăng nhập; có R1 Free, R2 MembersOnly | - | Mở /recipes (Free Recipes) | • Chỉ hiển thị công thức Free và Active&lt;br&gt;• R2 không xuất hiện&lt;br&gt;• Có phân trang | ☐ |
| **REC-02** | Functional | High | FR-REC-02 | Guest xem chi tiết công thức Free | Chưa đăng nhập | R1 | Mở chi tiết R1 | • Hiển thị ảnh, tên, danh mục, tác giả, nguyên liệu (danh sách), các bước đánh số&lt;br&gt;• Không cần đăng nhập | ☐ |
| **REC-03** | Security | High | FR-REC-02, SEC-08 | Guest truy cập trực tiếp công thức Members-only | Chưa đăng nhập | R2 id | 1. Mở URL chi tiết R2&lt;br&gt;2. Gọi GET /api/recipes/{R2} | • UI: khung "Members only" + CTA Register/Login&lt;br&gt;• API: 401/403 SUBSCRIPTION_REQUIRED&lt;br&gt;• Không lộ nguyên liệu/cách làm | ☐ |
| **REC-04** | Security | High | FR-REC-03 | Guest tìm kiếm không thấy Members-only | R1 và R2 cùng chứa từ "tomato" | Từ khóa: tomato | Guest tìm "tomato" | • Chỉ R1 xuất hiện&lt;br&gt;• Tổng số kết quả không tính R2 | ☐ |
| **REC-05** | Functional | High | FR-REC-03 | Tìm theo tiêu đề | Đăng nhập M1 | Từ khóa: Risotto | Tìm "Risotto" | Trả về công thức có tiêu đề chứa từ khóa, không phân biệt hoa/thường | ☐ |
| **REC-06** | Functional | Medium | FR-REC-03 | Tìm theo nguyên liệu | Đăng nhập M1 | Từ khóa: basil | Tìm "basil" | Trả về công thức có nguyên liệu chứa basil | ☐ |
| **REC-07** | Functional | Medium | FR-REC-03 | Lọc theo danh mục | Đăng nhập M1 | Danh mục: Italian | Chọn danh mục Italian | Chỉ công thức thuộc Italian | ☐ |
| **REC-08** | Functional | Medium | FR-REC-03 | Sắp xếp | Đăng nhập M1 | Mới nhất; Tên A–Z | Chọn từng kiểu sắp xếp | Thứ tự đúng theo lựa chọn | ☐ |
| **REC-09** | Functional | Medium | FR-REC-03 | Kết hợp từ khóa, danh mục, sắp xếp, phân trang | Đăng nhập M1, &gt;12 kết quả | - | 1. Tìm + lọc + sắp xếp&lt;br&gt;2. Sang trang 2 | Kết quả nhất quán, không trùng/mất mục giữa các trang | ☐ |
| **REC-10** | Negative | Medium | FR-REC-03 | Tìm không có kết quả | - | Từ khóa: zzzxxx | Tìm | Hiển thị empty state "No recipes found" kèm gợi ý | ☐ |
| **REC-11** | Boundary | Medium | FR-SYS-01 | Phân trang mặc định và tối đa | Có &gt;60 công thức Free | pageSize: mặc định, 50, 51, 0, -1 | Gọi API với từng pageSize | • Mặc định 12&lt;br&gt;• 50 hợp lệ&lt;br&gt;• 51 bị giới hạn về 50 hoặc 400&lt;br&gt;• 0/-1 bị từ chối hoặc về mặc định | ☐ |
| **REC-12** | Functional | High | FR-REC-04 | Member xem toàn bộ công thức | Đăng nhập M1 (còn hạn) | - | Mở Recipes | Thấy cả Free và MembersOnly | ☐ |
| **REC-13** | Functional | High | FR-REC-04, FR-SUB-04 | Member hết hạn chỉ thấy Free | Đăng nhập MX | - | 1. Mở Recipes&lt;br&gt;2. Tìm kiếm | Chỉ thấy Free | ☐ |
| **REC-14** | Functional | High | FR-REC-05 | Member gửi công thức hợp lệ | Đăng nhập M1 | Tiêu đề: Pho Bo; Danh mục: Non-vegetarian; Nguyên liệu: 3 dòng; Cách làm: 3 bước | 1. Mở Send Recipe&lt;br&gt;2. Điền&lt;br&gt;3. Gửi | • Thành công&lt;br&gt;• Xuất hiện trong My Posts/My Recipes&lt;br&gt;• Visibility = MembersOnly | ☐ |
| **REC-15** | Negative | High | FR-REC-05, BR-05 | Thiếu nguyên liệu | Đăng nhập M1 | Nguyên liệu để trống | Gửi form | Lỗi validate, không lưu | ☐ |
| **REC-16** | Negative | High | FR-REC-05, BR-05 | Thiếu cách làm | Đăng nhập M1 | Cách làm để trống | Gửi form | Lỗi validate, không lưu | ☐ |
| **REC-17** | Boundary | Medium | FR-REC-05 | Biên độ dài tiêu đề (3–150) | Đăng nhập M1 | 2, 3, 150, 151 ký tự | Gửi với từng độ dài | • 2 và 151 bị từ chối&lt;br&gt;• 3 và 150 được chấp nhận | ☐ |
| **REC-18** | Boundary | Low | FR-REC-05 | Một dòng nguyên liệu &gt;200 ký tự | Đăng nhập M1 | Dòng 201 ký tự | Gửi | Bị từ chối, chỉ rõ dòng lỗi | ☐ |
| **REC-19** | Negative | Medium | FR-REC-05 | Thiếu danh mục | Đăng nhập M1 | - | Gửi không chọn danh mục | Lỗi validate | ☐ |
| **REC-20** | Security | High | FR-REC-05, SEC-14 | Member không tự đặt Free/Role/Author | Đăng nhập M1 | Body: visibility=Free, authorUserId=khác, isOfficial=true | Gửi POST /api/recipes bằng công cụ API kèm các trường trên | • Server bỏ qua hoặc 400&lt;br&gt;• Bản ghi: MembersOnly, tác giả = M1, IsOfficial=false | ☐ |
| **REC-21** | Functional | High | FR-REC-06 | Member sửa công thức của mình | M1 có R3 | Đổi tiêu đề | 1. Mở My Recipes&lt;br&gt;2. Sửa&lt;br&gt;3. Lưu | • Lưu thành công&lt;br&gt;• UpdatedAt được cập nhật | ☐ |
| **REC-22** | Security | High | FR-REC-06, BR-14 | Member sửa công thức của người khác | M1, R4 của M2 | R4 | Gửi PUT /api/recipes/{R4} bằng token M1 | • 403&lt;br&gt;• Dữ liệu R4 không đổi | ☐ |
| **REC-23** | Functional | High | FR-REC-07 | Member xóa công thức của mình có xác nhận | M1 có R3 | - | 1. Bấm Delete&lt;br&gt;2. Xác nhận | • Hộp xác nhận hiển thị&lt;br&gt;• Sau xác nhận R3 bị xóa mềm&lt;br&gt;• Không còn trong danh sách công khai | ☐ |
| **REC-24** | Functional | Medium | UI-STD-08 | Hủy xóa | M1 có R3 | - | 1. Bấm Delete&lt;br&gt;2. Chọn Cancel | R3 vẫn còn | ☐ |
| **REC-25** | Security | High | FR-REC-07, BR-14 | Member xóa công thức của người khác | M1, R4 của M2 | - | DELETE /api/recipes/{R4} bằng token M1 | • 403&lt;br&gt;• R4 vẫn tồn tại | ☐ |
| **REC-26** | Functional | Medium | FR-REC-10 | Community Recipes | Đăng nhập M1; R4 do M2 gửi | - | Mở Community | • Thấy R4&lt;br&gt;• Lọc theo tác giả/danh mục hoạt động | ☐ |
| **REC-27** | Security | Medium | SEC-23 | Không lộ email tác giả | Đăng nhập M1 | - | 1. Mở chi tiết công thức của M2&lt;br&gt;2. Xem response API | • Chỉ hiển thị tên tác giả&lt;br&gt;• Response không chứa email | ☐ |
| **REC-28** | Functional | High | FR-REC-08 | Admin đăng công thức chính thức Free | Đăng nhập ADMIN | Visibility = Free | 1. Upload Recipe&lt;br&gt;2. Điền&lt;br&gt;3. Chọn Free&lt;br&gt;4. Lưu&lt;br&gt;5. Mở bằng Guest | • IsOfficial = true&lt;br&gt;• Guest thấy công thức | ☐ |
| **REC-29** | Functional | High | FR-REC-08 | Admin đăng công thức Members-only | Đăng nhập ADMIN | Visibility = MembersOnly | 1. Upload Recipe MembersOnly&lt;br&gt;2. Mở bằng Guest, rồi bằng M1 | • Guest không thấy&lt;br&gt;• M1 thấy | ☐ |
| **REC-30** | Functional | High | FR-REC-08, BR-04 | Admin đổi Free sang Members-only | R1 Free | R1 | 1. ADMIN đổi R1 sang MembersOnly&lt;br&gt;2. Guest tải lại danh sách và mở trực tiếp R1 | • Guest không còn thấy R1 ngay lập tức&lt;br&gt;• Mở trực tiếp bị chặn | ☐ |
| **REC-31** | Functional | Medium | FR-REC-08 | Admin đổi Members-only sang Free | R2 MembersOnly | R2 | ADMIN đổi R2 sang Free | Guest thấy R2 | ☐ |
| **REC-32** | Functional | Medium | FR-REC-09 | Admin sửa công thức bất kỳ | Đăng nhập ADMIN | R3 của M1 | 1. Sửa nội dung R3&lt;br&gt;2. Lưu | • Lưu thành công&lt;br&gt;• Có audit log | ☐ |
| **REC-33** | Functional | High | FR-REC-09, SEC-15 | Admin xóa công thức bất kỳ | Đăng nhập ADMIN | R3 | Xóa R3 có xác nhận | • Xóa mềm&lt;br&gt;• Có audit log (ai, khi nào, đối tượng) | ☐ |
| **REC-34** | Functional | Medium | FR-REC-04 | Admin xem toàn bộ công thức | Đăng nhập ADMIN | - | Mở Recipes (all) | Thấy Free, MembersOnly, kể cả bài của thành viên | ☐ |
| **REC-35** | Functional | Medium | FR-REC-11 | Upload ảnh hợp lệ | Đăng nhập M1 | JPG 2 MB, PNG 1 MB, WebP 1 MB | 1. Upload từng ảnh trong form công thức&lt;br&gt;2. Lưu | Ảnh hiển thị ở chi tiết và thumbnail ở danh sách | ☐ |
| **REC-36** | Security | High | FR-REC-11, SEC-09 | Upload sai loại file | Đăng nhập M1 | malware.exe, script.php, file.svg chứa script | Upload từng file | • Bị từ chối&lt;br&gt;• Không lưu file trên server | ☐ |
| **REC-37** | Security | High | SEC-09 | Upload file giả mạo đuôi ảnh | Đăng nhập M1 | exe đổi tên thành .jpg | Upload | Bị từ chối do kiểm tra MIME/magic bytes | ☐ |
| **REC-38** | Boundary | Medium | FR-REC-11 | Upload ảnh quá 5 MB | Đăng nhập M1 | 5 MB, 5.1 MB | Upload từng ảnh | • 5 MB chấp nhận&lt;br&gt;• 5.1 MB bị từ chối với thông báo rõ ràng | ☐ |
| **REC-39** | Security | Medium | SEC-09 | Tên file upload được đổi ngẫu nhiên | Đăng nhập M1 | ../../evil.jpg | Upload ảnh với tên chứa đường dẫn | Server lưu tên ngẫu nhiên, không path traversal | ☐ |
| **REC-40** | Security | High | SEC-11 | Stored XSS trong công thức | Đăng nhập M1 | Tiêu đề: &lt;script&gt;alert(1)&lt;/script&gt;; Nguyên liệu: &lt;img src=x onerror=alert(1)&gt; | 1. Gửi công thức&lt;br&gt;2. Xem ở danh sách và chi tiết bằng M2 | • Hiển thị dạng text&lt;br&gt;• Không có script chạy | ☐ |
| **REC-41** | Functional | Medium | FR-REC-07 | Công thức đã xóa không truy cập được | R3 đã bị xóa mềm | R3 id | Mở URL R3 bằng M1, M2, Guest | 404 cho mọi người dùng thường | ☐ |
| **REC-42** | Functional | Medium | FR-ADM-04 | Quản lý danh mục | Đăng nhập ADMIN | Danh mục mới "Desserts" | 1. Thêm danh mục&lt;br&gt;2. Thêm công thức dùng danh mục&lt;br&gt;3. Thử xóa danh mục | • Thêm được&lt;br&gt;• Xóa danh mục đã có công thức bị chặn&lt;br&gt;• Tên danh mục trùng bị từ chối | ☐ |

## Tips

| ID | Loại | Ưu tiên | Requirement | Tiêu đề | Điều kiện | Dữ liệu | Các bước | Kết quả mong đợi | KQ |
|---|---|---|---|---|---|---|---|---|:-:|
| **TIP-01** | Functional | High | FR-TIP-01 | Guest xem mẹo Free | T1 Free, T2 MembersOnly | - | Mở /tips bằng Guest | Chỉ thấy T1 | ☐ |
| **TIP-02** | Security | High | FR-TIP-01, SEC-08 | Guest mở trực tiếp mẹo Members-only | Chưa đăng nhập | T2 | Mở chi tiết T2 / gọi API | 401/403 SUBSCRIPTION_REQUIRED | ☐ |
| **TIP-03** | Functional | Medium | FR-TIP-01 | Tìm kiếm mẹo | Đăng nhập M1 | Từ khóa trong tiêu đề/nội dung | Tìm | • Kết quả đúng&lt;br&gt;• Guest chỉ trong Free | ☐ |
| **TIP-04** | Functional | High | FR-TIP-02 | Member gửi mẹo hợp lệ | Đăng nhập M1 | Tiêu đề: Keep herbs fresh; Nội dung 200 ký tự | 1. Send Tip&lt;br&gt;2. Điền&lt;br&gt;3. Gửi | • Lưu&lt;br&gt;• MembersOnly&lt;br&gt;• Có trong My Posts | ☐ |
| **TIP-05** | Negative | Medium | FR-TIP-02 | Thiếu tiêu đề hoặc nội dung | Đăng nhập M1 | - | Gửi form thiếu từng trường | Lỗi validate | ☐ |
| **TIP-06** | Boundary | Medium | FR-TIP-02 | Biên độ dài nội dung (3000) | Đăng nhập M1 | 3000 và 3001 ký tự | Gửi | • 3000 chấp nhận&lt;br&gt;• 3001 bị từ chối | ☐ |
| **TIP-07** | Functional | Medium | FR-TIP-03 | Member sửa mẹo của mình | M1 có T3 | - | 1. Sửa T3&lt;br&gt;2. Lưu | Lưu thành công | ☐ |
| **TIP-08** | Security | High | FR-TIP-03, BR-14 | Member sửa/xóa mẹo của người khác | M1 và mẹo của M2 | - | PUT và DELETE mẹo của M2 bằng token M1 | 403 cho cả hai | ☐ |
| **TIP-09** | Functional | Medium | FR-TIP-04 | Member xóa mẹo của mình | M1 có T3 | - | Xóa có xác nhận | Mẹo bị xóa mềm | ☐ |
| **TIP-10** | Functional | High | FR-TIP-05 | Admin đăng mẹo Free và Members-only | Đăng nhập ADMIN | - | 1. Upload Tip Free&lt;br&gt;2. Upload Tip MembersOnly&lt;br&gt;3. Kiểm tra bằng Guest/Member | Hiển thị đúng theo quyền | ☐ |
| **TIP-11** | Functional | Medium | FR-TIP-05 | Admin sửa/xóa mọi mẹo | Đăng nhập ADMIN | - | Sửa rồi xóa mẹo của M1 | Thành công, có audit log | ☐ |
| **TIP-12** | Functional | Medium | FR-TIP-06 | Community Tips | Đăng nhập M1 | - | Mở Community Tips | Thấy mẹo của thành viên khác | ☐ |

## Contests

| ID | Loại | Ưu tiên | Requirement | Tiêu đề | Điều kiện | Dữ liệu | Các bước | Kết quả mong đợi | KQ |
|---|---|---|---|---|---|---|---|---|:-:|
| **CON-01** | Functional | High | FR-CON-01 | Danh sách cuộc thi | Có C1, C2 Open, C3 Closed, C4 Announced, C6 Deleted | - | Mở /contests | • Open đứng trước, sau đó Closed/Announced&lt;br&gt;• Hiển thị hạn chót và giải thưởng&lt;br&gt;• C6 (đã xóa) không hiển thị | ☐ |
| **CON-02** | Functional | High | FR-CON-02 | Chi tiết cuộc thi | - | C1 | Mở chi tiết C1 | • Hiển thị mô tả, thể lệ, loại bài (Recipe), thời hạn, trạng thái&lt;br&gt;• C4 hiển thị người thắng | ☐ |
| **CON-03** | Functional | High | FR-CON-06 | Admin tạo cuộc thi hợp lệ | Đăng nhập ADMIN | Tiêu đề: Summer Salad; Loại: Recipe; Giải thưởng: Cookbook; Start: hôm nay; End: +14 ngày | 1. Contests &gt; New&lt;br&gt;2. Điền&lt;br&gt;3. Lưu | • Tạo thành công&lt;br&gt;• Status Open&lt;br&gt;• Hiển thị công khai | ☐ |
| **CON-04** | Negative | High | FR-CON-06 | Validate ngày cuộc thi | Đăng nhập ADMIN | End = Start; End &lt; Start | Tạo với từng cặp ngày | Bị từ chối "EndDate must be after StartDate" | ☐ |
| **CON-05** | Negative | Medium | FR-CON-06 | Thiếu trường bắt buộc | Đăng nhập ADMIN | Bỏ trống tiêu đề/loại bài | Lưu | Lỗi validate từng trường | ☐ |
| **CON-06** | Boundary | Low | FR-CON-06 | StartDate ở quá khứ khi tạo | Đăng nhập ADMIN | Start = hôm qua | Tạo cuộc thi | Bị từ chối theo quy tắc validate | ☐ |
| **CON-07** | Functional | High | FR-CON-03 | Member gửi bài Recipe vào cuộc thi Recipe | Đăng nhập M1, C1 Open | Công thức đầy đủ | 1. Mở C1&lt;br&gt;2. Submit&lt;br&gt;3. Điền&lt;br&gt;4. Gửi | • Lưu&lt;br&gt;• Hiển thị trong My entries&lt;br&gt;• Admin thấy trong Entries | ☐ |
| **CON-08** | Functional | High | FR-CON-03 | Member gửi bài Tip vào cuộc thi Tip | Đăng nhập M1, C2 Open | - | 1. Mở C2&lt;br&gt;2. Submit tip | Lưu thành công | ☐ |
| **CON-09** | Negative | High | FR-CON-03, BR-06 | Gửi sai loại bài | Đăng nhập M1 | Tip vào C1 (Recipe) | Gửi POST entry kiểu Tip vào C1 | • Bị từ chối&lt;br&gt;• Form UI chỉ hiển thị đúng loại | ☐ |
| **CON-10** | Negative | High | FR-CON-03, BR-07 | Gửi bài lần hai vào cùng cuộc thi | M1 đã có entry ở C1 | - | Gửi bài thứ hai vào C1 | • ALREADY_SUBMITTED&lt;br&gt;• UI gợi ý sửa bài hiện có | ☐ |
| **CON-11** | Negative | High | FR-CON-03, BR-08 | Gửi bài vào cuộc thi đã đóng | Đăng nhập M1 | C3 Closed | 1. Mở C3&lt;br&gt;2. Gửi bài (UI và API) | • CONTEST_CLOSED&lt;br&gt;• Nút Submit bị ẩn/vô hiệu | ☐ |
| **CON-12** | Negative | Medium | BR-08 | Gửi bài trước ngày bắt đầu | Cuộc thi C5 StartDate trong tương lai | - | Gửi bài vào C5 | Bị từ chối, thông báo chưa mở | ☐ |
| **CON-13** | Boundary | High | BR-08 | Biên hạn chót | C1 EndDate = T | Gửi bài tại T-1 phút và T+1 phút | Gửi bài | • Trước hạn: thành công&lt;br&gt;• Sau hạn: CONTEST_CLOSED (theo giờ server) | ☐ |
| **CON-14** | Functional | High | FR-CON-04, AS-03 | Guest gửi bài dự thi | Chưa đăng nhập, C1 Open | Tên: An Nguyen; Email: guest@test.com | 1. Mở C1&lt;br&gt;2. Điền form kèm tên, email&lt;br&gt;3. Gửi | • Lưu với UserId=null, GuestName/GuestEmail đúng&lt;br&gt;• Admin thấy | ☐ |
| **CON-15** | Negative | Medium | FR-CON-04 | Guest nhập thiếu hoặc sai tên/email | Chưa đăng nhập | Tên rỗng; email sai định dạng | Gửi | Lỗi validate, không lưu | ☐ |
| **CON-16** | Security | Medium | FR-CON-04, SEC-16 | Giới hạn tốc độ gửi bài của Guest | Chưa đăng nhập | &gt;5 request/phút/IP | Gửi liên tiếp 6 bài | Request vượt ngưỡng nhận 429 | ☐ |
| **CON-17** | Functional | Medium | FR-CON-05 | Sửa bài dự thi trước khi đóng | M1 có entry ở C1 Open | - | 1. Sửa nội dung&lt;br&gt;2. Lưu | Lưu thành công | ☐ |
| **CON-18** | Negative | Medium | FR-CON-05 | Sửa bài sau khi cuộc thi đóng | M1 có entry ở C3 Closed | - | Sửa entry | Bị khóa | ☐ |
| **CON-19** | Functional | Low | FR-CON-05 | Xóa bài dự thi của mình trước khi đóng | M1 có entry ở C1 | - | Xóa có xác nhận | • Entry bị xóa&lt;br&gt;• M1 có thể gửi lại bài mới | ☐ |
| **CON-20** | Functional | High | FR-CON-08 | Admin xem bài dự thi | Đăng nhập ADMIN, C3 có E1 (M1), E2 (M2), E3 (Guest) | - | Mở Contest Entries của C3 | Thấy đủ 3 bài với nội dung đầy đủ và thông tin người gửi (email Guest chỉ Admin thấy) | ☐ |
| **CON-21** | Functional | High | FR-CON-10 | Admin chọn người thắng | Đăng nhập ADMIN, C3 Closed | E1 | 1. Chọn E1 là người thắng&lt;br&gt;2. Xác nhận | • E1.IsWinner = true&lt;br&gt;• Đúng 1 bài thắng | ☐ |
| **CON-22** | Negative | High | FR-CON-10 | Chọn người thắng khi cuộc thi còn Open | Đăng nhập ADMIN | C1 Open | Cố chọn người thắng trong C1 (UI và API) | Bị chặn | ☐ |
| **CON-23** | Functional | Medium | FR-CON-10 | Đổi người thắng trước khi công bố | E1 đã được chọn | E2 | Chọn E2 | • E2 thắng, E1 không còn IsWinner&lt;br&gt;• Luôn chỉ có 1 người thắng | ☐ |
| **CON-24** | Negative | High | FR-CON-10 | Khóa chọn sau khi công bố | C4 Announced | - | Cố đổi người thắng | Bị chặn | ☐ |
| **CON-25** | Functional | Medium | FR-CON-09 | Admin đóng cuộc thi sớm | C1 Open | - | Admin bấm Close contest | • Status Closed&lt;br&gt;• Không nhận thêm bài | ☐ |
| **CON-26** | Functional | Medium | FR-CON-09 | Tự chuyển Closed khi quá EndDate | C1 EndDate đã qua | - | Mở danh sách cuộc thi | C1 hiển thị Closed mà không cần job nền | ☐ |
| **CON-27** | Functional | High | FR-CON-07, BR-10 | Xóa cuộc thi có bài dự thi | C3 có entries | - | 1. Admin xóa C3&lt;br&gt;2. Xác nhận cảnh báo | • Soft delete, ẩn khỏi người dùng&lt;br&gt;• Dữ liệu entries vẫn còn trong DB | ☐ |
| **CON-28** | Functional | Medium | FR-CON-07 | Xóa cuộc thi chưa có bài | Cuộc thi mới | - | Xóa | Xóa thành công | ☐ |
| **CON-29** | Functional | Low | FR-CON-11 | Sửa cuộc thi | C1 chưa có bài; C3 đã có bài | - | 1. Sửa tất cả trường C1&lt;br&gt;2. Sửa C3 | • C1 sửa tự do&lt;br&gt;• C3 chỉ sửa mô tả/EndDate gia hạn | ☐ |
| **CON-30** | Negative | Medium | OQ-07 | Admin không tham gia cuộc thi | Đăng nhập ADMIN | C1 | Mở C1 | Không có chức năng gửi bài dự thi cho Admin | ☐ |
| **CON-31** | Security | High | SEC-06 | Member gọi API quản trị cuộc thi | Đăng nhập M1 | - | Gọi POST/DELETE /api/contests, GET entries, POST winner | 403 cho tất cả | ☐ |
| **CON-32** | Security | Medium | SEC-22 | Bài Guest không hiển thị cho Member khác | E3 của Guest | - | 1. Đăng nhập M1&lt;br&gt;2. Tìm bài dự thi của Guest ở Community/API | • Không thấy&lt;br&gt;• Chỉ Admin thấy | ☐ |

## Announcements

| ID | Loại | Ưu tiên | Requirement | Tiêu đề | Điều kiện | Dữ liệu | Các bước | Kết quả mong đợi | KQ |
|---|---|---|---|---|---|---|---|---|:-:|
| **ANN-01** | Functional | High | FR-ANN-01 | Guest xem Announcements | Chưa đăng nhập | - | Mở /announcements | Xem được danh sách thông báo mới → cũ | ☐ |
| **ANN-02** | Functional | Medium | FR-ANN-01 | Người thắng nổi bật | C4 đã công bố | - | Mở Announcements | Hiển thị tên cuộc thi, bài thắng, người thắng, lời nhắn | ☐ |
| **ANN-03** | Functional | High | FR-ANN-02 | Admin công bố người thắng | C3 Closed đã chọn E1 | Lời nhắn: Congratulations | 1. Admin &gt; Announcements &gt; Announce winner&lt;br&gt;2. Soạn&lt;br&gt;3. Gửi | • Tạo announcement liên kết C3 + E1&lt;br&gt;• C3 chuyển Announced&lt;br&gt;• Hiển thị ở trang công khai | ☐ |
| **ANN-04** | Negative | High | FR-ANN-02 | Công bố khi chưa chọn người thắng | C3 chưa chọn winner | - | Cố công bố | Bị chặn với thông báo rõ ràng | ☐ |
| **ANN-05** | Functional | Medium | FR-ANN-03 | Admin đăng thông báo tự do | Đăng nhập ADMIN | - | 1. Tạo thông báo&lt;br&gt;2. Sửa&lt;br&gt;3. Xóa có xác nhận | • Thành công&lt;br&gt;• Xóa chỉ sau xác nhận | ☐ |
| **ANN-06** | Security | Medium | SEC-06 | Member không đăng được thông báo | Đăng nhập M1 | - | POST /api/announcements | 403 | ☐ |
| **ANN-07** | Functional | Low | FR-ANN-01 | Announcements khi rỗng | Không có thông báo | - | Mở trang | Hiển thị empty state | ☐ |

## Feedback

| ID | Loại | Ưu tiên | Requirement | Tiêu đề | Điều kiện | Dữ liệu | Các bước | Kết quả mong đợi | KQ |
|---|---|---|---|---|---|---|---|---|:-:|
| **FB-01** | Functional | High | FR-FB-01 | Guest gửi feedback cho công thức Free | Chưa đăng nhập | R1; Tên; Email; Rating 4; Comment 30 ký tự | 1. Mở R1&lt;br&gt;2. Điền&lt;br&gt;3. Gửi | • Lưu&lt;br&gt;• Admin thấy trong danh sách feedback | ☐ |
| **FB-02** | Negative | High | FR-FB-01, BR-11 | Guest feedback công thức Members-only | Chưa đăng nhập | R2 | POST feedback cho R2 bằng API | Bị từ chối | ☐ |
| **FB-03** | Functional | High | FR-FB-01 | Member gửi feedback | Đăng nhập M1 | R2 | 1. Mở R2&lt;br&gt;2. Gửi feedback | Lưu, gắn với M1, không cần nhập tên/email | ☐ |
| **FB-04** | Boundary | Medium | FR-FB-01 | Rating tùy chọn và giới hạn 1–5 | Đăng nhập M1 | Không rating; 0; 1; 5; 6 | Gửi từng giá trị | • Không rating chấp nhận&lt;br&gt;• 0 và 6 bị từ chối&lt;br&gt;• 1 và 5 chấp nhận | ☐ |
| **FB-05** | Boundary | High | FR-FB-01 | Biên độ dài bình luận (10–1000) | Đăng nhập M1 | 9, 10, 1000, 1001 ký tự | Gửi từng độ dài | • 9 và 1001 bị từ chối&lt;br&gt;• 10 và 1000 chấp nhận | ☐ |
| **FB-06** | Negative | Medium | FR-FB-01 | Guest nhập sai tên/email | Chưa đăng nhập | Tên rỗng; Email sai | Gửi | Lỗi validate | ☐ |
| **FB-07** | Negative | High | FR-FB-05, BR-12 | Giới hạn 1 feedback/công thức/24h | M1 đã gửi feedback cho R1 | R1 | Gửi feedback thứ hai cho R1 | Bị từ chối với thông báo giới hạn | ☐ |
| **FB-08** | Functional | Medium | BR-12 | Feedback công thức khác vẫn được | M1 đã feedback R1 | R2 | Gửi feedback cho R2 | Thành công | ☐ |
| **FB-09** | Functional | Medium | BR-12 | Hết 24h được gửi lại | M1 đã feedback R1 hơn 24h trước | - | Gửi lại | Thành công | ☐ |
| **FB-10** | Functional | High | FR-FB-02 | Gửi feedback về website | Đăng nhập hoặc Guest | Loại Site; Comment hợp lệ | 1. Mở /feedback&lt;br&gt;2. Chọn Website&lt;br&gt;3. Gửi | Lưu loại Site | ☐ |
| **FB-11** | Functional | High | FR-FB-03 | Admin xem toàn bộ feedback | Đăng nhập ADMIN | - | Mở Feedbacks | • Danh sách phân trang&lt;br&gt;• Có cả Recipe và Site&lt;br&gt;• Thấy thông tin Guest | ☐ |
| **FB-12** | Functional | Medium | FR-FB-03 | Admin lọc feedback | Đăng nhập ADMIN | - | Lọc theo công thức, loại, khoảng ngày | Kết quả đúng | ☐ |
| **FB-13** | Functional | Medium | FR-FB-03 | Điểm trung bình theo công thức | R1 có rating 4 và 2 | - | Xem tổng hợp R1 | Trung bình 3.0 (rating rỗng không tính) | ☐ |
| **FB-14** | Functional | Medium | FR-FB-04 | Admin ẩn/xóa feedback | Đăng nhập ADMIN | - | Ẩn một feedback | • Xóa mềm&lt;br&gt;• Không còn trong thống kê công khai | ☐ |
| **FB-15** | Security | High | SEC-06 | Member không xem được toàn bộ feedback | Đăng nhập M1 | - | GET /api/admin/feedbacks | 403 | ☐ |
| **FB-16** | Security | High | SEC-11 | XSS trong bình luận | Chưa đăng nhập | &lt;script&gt;alert(1)&lt;/script&gt; | 1. Gửi feedback&lt;br&gt;2. Admin mở danh sách | Hiển thị dạng text, không chạy script | ☐ |
| **FB-17** | Security | Medium | SEC-16 | Giới hạn tốc độ gửi feedback | Chưa đăng nhập | - | Gửi &gt;5 feedback/phút từ cùng IP | Request vượt ngưỡng nhận 429 | ☐ |

## FAQ

| ID | Loại | Ưu tiên | Requirement | Tiêu đề | Điều kiện | Dữ liệu | Các bước | Kết quả mong đợi | KQ |
|---|---|---|---|---|---|---|---|---|:-:|
| **FAQ-01** | Functional | High | FR-FAQ-01 | FAQ có đúng 7 mục theo thứ tự đề bài | Sau seed | - | Mở /faq | 7 câu hỏi theo đúng thứ tự trong đề bài | ☐ |
| **FAQ-02** | UI/UX | Low | FR-FAQ-01 | Accordion hoạt động | - | - | Bấm từng câu hỏi | • Mở/đóng đúng&lt;br&gt;• Truy cập được bằng bàn phím | ☐ |
| **FAQ-03** | Functional | Medium | FR-FAQ-01, BR-01 | Nội dung trả lời khớp business rules | - | - | Đọc 7 câu trả lời | • Giá 10 USD/100 USD đúng&lt;br&gt;• Nêu Guest xem Free miễn phí&lt;br&gt;• Nêu cách đăng bài và xem người thắng | ☐ |
| **FAQ-04** | Functional | Low | FR-FAQ-02 | Admin quản lý FAQ | Đăng nhập ADMIN | - | Thêm, sửa, sắp xếp, xóa FAQ | • Thành công&lt;br&gt;• Trang công khai cập nhật | ☐ |

## Admin

| ID | Loại | Ưu tiên | Requirement | Tiêu đề | Điều kiện | Dữ liệu | Các bước | Kết quả mong đợi | KQ |
|---|---|---|---|---|---|---|---|---|:-:|
| **ADM-01** | Functional | Medium | FR-ADM-02 | Dashboard thống kê | Đăng nhập ADMIN; có dữ liệu mẫu | - | Mở /admin | • Hiển thị số thành viên, doanh thu theo tháng, số công thức, cuộc thi đang mở, feedback mới&lt;br&gt;• Số liệu khớp DB | ☐ |
| **ADM-02** | Functional | Medium | FR-ADM-03 | Danh sách người dùng | Đăng nhập ADMIN | - | Mở Admin &gt; Users | • Danh sách phân trang&lt;br&gt;• Không hiển thị mật khẩu/hash | ☐ |
| **ADM-03** | Functional | Medium | FR-ADM-03 | Khóa và mở khóa tài khoản | Đăng nhập ADMIN | M1 | 1. Khóa M1&lt;br&gt;2. M1 đăng nhập&lt;br&gt;3. Mở khóa&lt;br&gt;4. M1 đăng nhập lại | • Khi khóa M1 không đăng nhập được&lt;br&gt;• Sau mở khóa đăng nhập được | ☐ |
| **ADM-04** | Security | High | FR-SYS-03 | Member truy cập khu Admin | Đăng nhập M1 | - | Mở /admin và các route con | Hiển thị trang 403 | ☐ |
| **ADM-05** | Security | High | FR-SYS-03 | Guest truy cập khu Admin | Chưa đăng nhập | - | Mở /admin | Chuyển /login?returnUrl=/admin | ☐ |
| **ADM-06** | Security | Medium | SEC-15 | Audit log hành động Admin | Đăng nhập ADMIN | - | 1. Xóa nội dung người khác&lt;br&gt;2. Tạo/xóa cuộc thi&lt;br&gt;3. Chọn người thắng&lt;br&gt;4. Khóa tài khoản | Mỗi hành động có 1 bản ghi audit (ai, hành động, đối tượng, thời điểm) | ☐ |
| **ADM-07** | Security | Medium | SEC-21 | Mật khẩu Admin seed | Môi trường mới | - | Kiểm tra seed và lần đăng nhập đầu của Admin | • Mật khẩu lấy từ cấu hình hoặc buộc đổi ở lần đầu&lt;br&gt;• Không hard-code trong repo | ☐ |

## System

| ID | Loại | Ưu tiên | Requirement | Tiêu đề | Điều kiện | Dữ liệu | Các bước | Kết quả mong đợi | KQ |
|---|---|---|---|---|---|---|---|---|:-:|
| **SYS-01** | Functional | High | FR-SYS-04 | DbInitializer tạo dữ liệu nền | DB trống | - | 1. Chạy migration + khởi động API&lt;br&gt;2. Kiểm tra DB | Có 1 Admin, Categories mặc định, đúng 7 FAQ | ☐ |
| **SYS-02** | Functional | High | NFR-REL-03 | DbInitializer idempotent | Đã seed | - | 1. Khởi động lại API 2 lần&lt;br&gt;2. Đếm bản ghi | Không trùng Admin/Category/FAQ | ☐ |
| **SYS-03** | Functional | Medium | FR-SYS-02 | Định dạng lỗi chuẩn | - | - | Gây lỗi 400, 401, 403, 404 | Response dạng { code, message, errors[] } với mã đúng | ☐ |
| **SYS-04** | Security | High | NFR-REL-01, SEC-19 | Lỗi 500 không lộ chi tiết | - | - | 1. Gây lỗi không xử lý ở server (dữ liệu test)&lt;br&gt;2. Xem response | • 500 chung, không stack trace/chuỗi kết nối&lt;br&gt;• Log server có đầy đủ chi tiết + correlation id | ☐ |
| **SYS-05** | Functional | Low | UI-SCR-16 | Trang 404 | - | - | Mở URL không tồn tại | Trang 404 thân thiện có nút về Home | ☐ |
| **SYS-06** | Security | Medium | SEC-19 | Swagger chỉ ở Development | Môi trường Production | - | Mở /swagger | • Không truy cập được ở Production&lt;br&gt;• Truy cập được ở Development | ☐ |
| **SYS-07** | Functional | Medium | NFR-DAT-02 | Xóa mềm và dấu thời gian | - | - | 1. Tạo, sửa, xóa một công thức&lt;br&gt;2. Kiểm tra DB | • CreatedAt/UpdatedAt đúng&lt;br&gt;• Bản ghi còn trong DB với trạng thái xóa | ☐ |
| **SYS-08** | Functional | Medium | NFR-DAT-01 | Ràng buộc ở tầng DB | - | - | Chèn trực tiếp dữ liệu vi phạm unique (email), FK, not-null | DB từ chối | ☐ |
| **SYS-09** | Functional | Medium | NFR-BAK-01 | Backup và restore | - | - | 1. Chạy script backup&lt;br&gt;2. Xóa dữ liệu thử&lt;br&gt;3. Restore | • Dữ liệu khôi phục đầy đủ&lt;br&gt;• Có &gt;=7 bản backup được giữ | ☐ |
| **SYS-10** | Functional | Medium | NFR-DEP-01 | Cài đặt theo README trên máy sạch | Máy chưa có dự án | - | Làm theo README: restore, migrate, run backend và frontend | • Hệ thống chạy&lt;br&gt;• Đăng nhập Admin seed được | ☐ |
| **SYS-11** | Functional | Low | NFR-LOG-01 | Nội dung log | - | - | 1. Thực hiện đăng nhập, thanh toán&lt;br&gt;2. Xem log | • Có mức Info/Warn/Error và correlation id&lt;br&gt;• Không có mật khẩu, token, số thẻ | ☐ |

## Security

| ID | Loại | Ưu tiên | Requirement | Tiêu đề | Điều kiện | Dữ liệu | Các bước | Kết quả mong đợi | KQ |
|---|---|---|---|---|---|---|---|---|:-:|
| **SEC-01** | Security | High | SEC-10 | SQL Injection ở đăng nhập | - | ' OR 1=1 -- | Nhập vào email/mật khẩu | • Đăng nhập thất bại bình thường&lt;br&gt;• Không lỗi SQL | ☐ |
| **SEC-02** | Security | High | SEC-10 | SQL Injection ở tìm kiếm và tham số | - | '; DROP TABLE Recipes;--; 1 OR 1=1 | Đưa vào ô tìm kiếm, tham số id, sort | Không lỗi, không thay đổi dữ liệu, kết quả rỗng/400 | ☐ |
| **SEC-03** | Security | High | SEC-06 | Endpoint yêu cầu đăng nhập trả 401 cho anonymous | - | - | Gọi toàn bộ endpoint Member/Admin không kèm token | • 401 cho tất cả&lt;br&gt;• Chỉ endpoint công khai có chủ đích mới cho phép | ☐ |
| **SEC-04** | Security | High | SEC-06 | Member gọi từng endpoint Admin | Token M1 | - | Gọi toàn bộ endpoint Admin | 403 cho tất cả | ☐ |
| **SEC-05** | Security | High | SEC-07 | IDOR: đổi ID trong URL | Token M1 | ID của M2: recipe, tip, entry, feedback, profile | Gọi GET/PUT/DELETE với ID của người khác | 403 hoặc 404, không đọc/sửa/xóa được | ☐ |
| **SEC-06** | Security | High | SEC-08 | Members-only không rò rỉ qua mọi đường | Guest và MX | R2, T2 | Thử: danh sách, tìm kiếm, chi tiết, link ảnh, API trực tiếp, trang Home, cache | • Không đường nào trả nội dung Members-only&lt;br&gt;• Link ảnh MembersOnly cũng được kiểm soát (nếu ảnh không công khai) | ☐ |
| **SEC-07** | Security | High | SEC-01 | Mật khẩu được băm | - | - | 1. Tạo user&lt;br&gt;2. Xem cột PasswordHash | • Là hash có salt, không phải plaintext&lt;br&gt;• Hai user cùng mật khẩu có hash khác nhau | ☐ |
| **SEC-08** | Security | Medium | SEC-02 | Nội dung JWT | - | - | Giải mã token (jwt.io) | • Có sub, role, exp&lt;br&gt;• exp &lt;= 60 phút&lt;br&gt;• Không chứa mật khẩu/dữ liệu nhạy cảm | ☐ |
| **SEC-09** | Security | Medium | SEC-17 | CORS | - | Origin lạ | Gọi API từ origin không được cấu hình | • Trình duyệt chặn&lt;br&gt;• Header CORS không phải * | ☐ |
| **SEC-10** | Security | Medium | SEC-18 | HTTPS và header bảo mật | Môi trường triển khai | - | Kiểm tra response header | • Có HSTS, X-Content-Type-Options, X-Frame-Options hoặc CSP frame-ancestors, Referrer-Policy&lt;br&gt;• HTTP chuyển sang HTTPS | ☐ |
| **SEC-11** | Security | High | SEC-16 | Rate limit đăng nhập | - | &gt;10 request/phút/IP | Gửi 11 request đăng nhập trong 1 phút | Request vượt ngưỡng nhận 429 | ☐ |
| **SEC-12** | Security | Medium | SEC-13 | CSRF | - | - | Gửi request thay đổi dữ liệu từ trang web khác | Không thực hiện được vì dùng Bearer token trong header (hoặc có anti-forgery nếu dùng cookie) | ☐ |
| **SEC-13** | Security | Medium | SEC-20 | Không có secret trong Git | - | - | 1. Quét repo và lịch sử (git log, gitleaks)&lt;br&gt;2. Kiểm tra .gitignore | • Không có JWT secret, connection string thật, mật khẩu&lt;br&gt;• appsettings bí mật được bỏ qua | ☐ |
| **SEC-14** | Security | Medium | SEC-22 | Email Guest không bị lộ | Có entry/feedback của Guest | - | Xem API công khai và API Member | • Không chứa email Guest&lt;br&gt;• Chỉ Admin thấy | ☐ |
| **SEC-15** | Security | Medium | SEC-11 | Không dùng dangerouslySetInnerHTML với nội dung người dùng | - | - | Review code frontend | Không có sử dụng, hoặc có DOMPurify | ☐ |
| **SEC-16** | Security | Medium | SEC-06 | Quyền kiểm tra ở backend không phụ thuộc UI | Token M1 | - | Ẩn UI (devtools) rồi gọi trực tiếp API quản trị | Backend vẫn từ chối | ☐ |
| **SEC-17** | Security | Medium | SEC-09 | Upload không thực thi được | - | - | 1. Upload file, truy cập URL file&lt;br&gt;2. kiểm tra thư mục lưu | File lưu ngoài thư mục thực thi, phục vụ dạng tĩnh với Content-Type đúng | ☐ |

## Performance

| ID | Loại | Ưu tiên | Requirement | Tiêu đề | Điều kiện | Dữ liệu | Các bước | Kết quả mong đợi | KQ |
|---|---|---|---|---|---|---|---|---|:-:|
| **PERF-01** | Performance | High | PERF-01 | API đọc danh sách và chi tiết | 5.000 bản ghi dữ liệu mẫu | 50 user ảo, 5 phút | Chạy k6 gọi list và detail | p95 &lt;= 500 ms | ☐ |
| **PERF-02** | Performance | High | PERF-04 | Tìm kiếm | 5.000 bản ghi | Từ khóa ngẫu nhiên | Chạy k6 gọi search | • p95 &lt;= 700 ms&lt;br&gt;• Xem execution plan có dùng index khi phù hợp | ☐ |
| **PERF-03** | Performance | Medium | PERF-03 | Đăng nhập | - | - | Chạy k6 login | p95 &lt;= 1 s | ☐ |
| **PERF-04** | Performance | Medium | PERF-02 | API ghi (gửi bài, feedback) | - | - | Chạy k6 gửi bài/feedback | p95 &lt;= 800 ms | ☐ |
| **PERF-05** | Performance | Medium | PERF-05 | Thanh toán sandbox end-to-end | - | - | Đo từ lúc xác nhận đến biên nhận | &lt;= 5 giây | ☐ |
| **PERF-06** | Performance | High | PERF-08 | 100 người dùng đồng thời | Dữ liệu mẫu | Kịch bản trộn: duyệt, tìm kiếm, đăng nhập, gửi feedback | Chạy k6 100 VU 10 phút | • Tỷ lệ lỗi &lt; 1%&lt;br&gt;• Không rò kết nối DB | ☐ |
| **PERF-07** | Performance | Medium | PERF-06 | Lighthouse LCP trang Home | Mạng 4G giả lập | - | Chạy Lighthouse | LCP &lt;= 2.5 s | ☐ |
| **PERF-08** | Performance | Medium | PERF-07 | Kích thước bundle JS ban đầu | Bản build production | - | Xem báo cáo build | • &lt;= 300 KB gzip&lt;br&gt;• Code-splitting theo nhóm trang public/member/admin | ☐ |
| **PERF-09** | Performance | Medium | PERF-10 | Phân trang bắt buộc phía server | 5.000 bản ghi | - | 1. Gọi list không truyền pageSize&lt;br&gt;2. xem số bản ghi trả về | Không trả toàn bộ bảng | ☐ |
| **PERF-10** | Performance | Low | PERF-09 | Tối ưu ảnh | - | Ảnh 4000px | 1. Upload&lt;br&gt;2. kiểm tra file thumbnail và ảnh chi tiết | • Thumbnail ~400px, chi tiết &lt;=1200px&lt;br&gt;• Danh sách lazy-load | ☐ |
| **PERF-11** | Performance | Low | PERF-17 | Debounce ô tìm kiếm | - | - | 1. Gõ nhanh 5 ký tự&lt;br&gt;2. Xem network | • Chỉ 1 request sau 300 ms&lt;br&gt;• Request cũ bị hủy | ☐ |
| **PERF-12** | Performance | Low | PERF-13 | Cache dữ liệu ít đổi | - | - | 1. Gọi Categories/FAQ nhiều lần&lt;br&gt;2. Admin cập nhật FAQ | • Lần sau trúng cache&lt;br&gt;• Cache bị vô hiệu sau khi Admin cập nhật | ☐ |

## UI/UX

| ID | Loại | Ưu tiên | Requirement | Tiêu đề | Điều kiện | Dữ liệu | Các bước | Kết quả mong đợi | KQ |
|---|---|---|---|---|---|---|---|---|:-:|
| **UI-01** | UI/UX | High | UI-RES | Responsive 360px | - | Viewport 360px | Duyệt các màn hình chính | • Menu hamburger, lưới 1 cột, không cuộn ngang trang&lt;br&gt;• Nút &gt;= 44x44px&lt;br&gt;• Bảng Admin cuộn ngang trong container | ☐ |
| **UI-02** | UI/UX | Medium | UI-RES | Responsive 768px | - | Viewport 768px | Duyệt các màn hình chính | Lưới 2 cột, bố cục không vỡ | ☐ |
| **UI-03** | UI/UX | Medium | UI-RES | Responsive 1280px+ | - | Viewport 1280, 1920 | Duyệt các màn hình chính | • Lưới 3–4 cột&lt;br&gt;• Nội dung rộng tối đa 1200px | ☐ |
| **UI-04** | UI/UX | High | UI-ACC-02 | Điều hướng bằng bàn phím | - | - | Chỉ dùng Tab/Shift+Tab/Enter/Esc đi hết luồng đăng ký, đăng nhập, gửi công thức | • Focus nhìn thấy rõ&lt;br&gt;• Modal bẫy focus và đóng bằng Esc&lt;br&gt;• Thao tác hoàn tất được | ☐ |
| **UI-05** | UI/UX | Medium | NFR-ACC-01 | Lighthouse Accessibility | - | - | Chạy Lighthouse cho Home, Recipes, Register, Contest | Điểm &gt;= 90 | ☐ |
| **UI-06** | UI/UX | Medium | UI-ACC-01,03,04 | Semantic, alt, aria | - | - | 1. Kiểm tra HTML&lt;br&gt;2. Dùng screen reader cơ bản | • Có nav/main/button đúng&lt;br&gt;• Ảnh có alt&lt;br&gt;• Icon button có aria-label&lt;br&gt;• Lỗi form gắn aria-describedby&lt;br&gt;• Toast role status/alert | ☐ |
| **UI-07** | UI/UX | Medium | UI-STD-06 | Hiển thị lỗi form | - | - | Gửi form sai ở Register, Recipe, Feedback | • Lỗi dưới từng trường bằng màu + biểu tượng + chữ&lt;br&gt;• Trường bắt buộc có *&lt;br&gt;• Dữ liệu nhập được giữ lại | ☐ |
| **UI-08** | UI/UX | High | UI-STD-07 | Phản hồi thao tác và chống bấm đúp | - | - | 1. Gửi form chậm (throttle)&lt;br&gt;2. bấm đúp nút | • Spinner/skeleton khi tải&lt;br&gt;• Nút bị vô hiệu khi đang gửi&lt;br&gt;• Chỉ 1 request&lt;br&gt;• Toast kết quả | ☐ |
| **UI-09** | UI/UX | High | UI-STD-08 | Hộp xác nhận hành động không hoàn tác | - | - | Xóa công thức, xóa cuộc thi, chọn người thắng, công bố | Luôn có hộp xác nhận trước khi thực hiện | ☐ |
| **UI-10** | UI/UX | Medium | UI-STD-05 | Nhãn Free/Members | - | - | Xem danh sách công thức và mẹo | Mỗi thẻ có nhãn Free (xanh) hoặc Members (khóa) kèm chữ, không chỉ dùng màu | ☐ |
| **UI-11** | UI/UX | Low | UI-STD-11 | Empty state có hành động gợi ý | - | - | Xem My Posts/Recipes khi rỗng | Có thông điệp và hành động gợi ý | ☐ |
| **UI-12** | UI/UX | Low | UI-SCR-16 | Trang lỗi 403, 404, 500 | - | - | Kích hoạt từng lỗi | Trang thân thiện có nút về Home | ☐ |
| **UI-13** | UI/UX | Medium | NFR-COM-01 | Tương thích trình duyệt | - | Chrome, Edge, Firefox, Safari (2 bản mới nhất) | Chạy luồng: đăng ký, đăng nhập, xem công thức, gửi bài dự thi | Hoạt động đúng trên cả 4 trình duyệt | ☐ |
| **UI-14** | UI/UX | Low | UI-STD-09 | Định dạng ngày và tiền | - | - | Xem ngày cuộc thi, hạn gói, giá | • Ngày dạng MMM dd, yyyy&lt;br&gt;• Tiền $10.00 | ☐ |
| **UI-15** | UI/UX | Medium | UI-STD-01 | Tương phản màu | - | - | Kiểm tra bằng công cụ contrast | Chữ/nền &gt;= 4.5:1 | ☐ |