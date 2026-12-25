# Kế hoạch kiểm thử 10.000 test case — James Thew Culinary Portal

## 1. Mục tiêu và cách tính

- Xây dựng danh mục **10.000 test case khác biệt về hành vi**, có ID, yêu cầu liên quan, điều kiện đầu vào, dữ liệu, bước thực hiện và kết quả mong đợi.
- Đạt **ít nhất 90% line coverage và 90% branch coverage cho production code** ở từng project .NET và frontend, đồng thời báo cáo coverage tổng hợp. Không dùng test case count thay cho coverage.
- Mỗi test case được tính theo một nhánh hành vi hoặc điều kiện dữ liệu có ý nghĩa. Thay dữ liệu tùy ý, chạy lặp cùng một case, hoặc nhân số lần chạy không tạo thêm case mới.
- Phân biệt case kiểm thử với số lần thực thi: data-driven test có thể chạy nhiều bộ dữ liệu; báo cáo vẫn lưu ID case và từng lần chạy riêng.
- Không tính mã generated, dependency bên thứ ba, `bin/obj`, `node_modules` hay build output vào production coverage. Mọi exclusion phải được liệt kê và giải trình; không loại business code chỉ để đạt ngưỡng.

## 2. Khảo sát hiện trạng

- Hệ thống gồm React/Vite frontend; .NET Identity backend; Billing, Payment, Catalog, Contest, Community, Media và Notification services; YARP Gateway; Shared Contracts và Shared Messaging.
- Test hiện có: xUnit trong `tests/backend.tests` và `tests/notification.tests`, Vitest trong `frontend/src/__tests__`, một Playwright E2E tại `frontend/e2e`, cùng các kịch bản k6.
- `docs/TEST_EXECUTION_REPORT.md` ghi 128/129 backend, 170/170 frontend và danh mục 231 case nghiệp vụ. README còn ghi số cũ 94/94 backend, 107/107 frontend. Cần chốt một nguồn kết quả duy nhất trước khi lập baseline chính thức.
- Snapshot Cobertura có sẵn trong `tests/backend.tests/TestResults/.../coverage.cobertura.xml` ghi 51,45% line và 36,22% branch trên 11.644 dòng và 3.360 nhánh được đo. Đây là artifact có sẵn, chưa được chạy lại trong lần lập kế hoạch này. Chưa tìm thấy báo cáo coverage frontend đã lưu.
- Test project backend hiện tham chiếu backend, Billing, Catalog, Contest, Community và Notification; cần bổ sung cách đo/test độc lập cho Payment, Media, Gateway và Shared Messaging trong giai đoạn triển khai.

## 3. Phân bổ danh mục 10.000 case

| Phân hệ | Case mục tiêu | Phạm vi chức năng chính |
|---|---:|---|
| Identity, Auth, Users và Admin | 1.200 | Register/login, refresh/revoke/logout, JWT, password, profile, role, quản trị member/chef, doanh thu, seed, authorization |
| Billing | 900 | Checkout, giá gói, idempotency, gia hạn, entitlement, hết hạn, payment history, outbox, retry, import dữ liệu cũ |
| Payment | 450 | Internal charge, xác thực service key, giá trị giao dịch, trạng thái lỗi/timeout, lịch sử, riêng tư dữ liệu và import |
| Catalog | 1.300 | Recipe, tip, category, FAQ; CRUD; author/admin; quyền Free/Paid; paging/search; Redis cache/invalidation; API legacy/versioned; event sync và import |
| Contest và Announcements | 900 | CRUD contest, vòng đời thời gian, entry guest/member, kiểm tra loại bài, danh sách công khai/admin, vote chống trùng, chọn winner, announcement, outbox |
| Community | 700 | Feedback, rating summary, comments, privacy, share logs/counts, phân trang và import baseline |
| Media | 500 | Upload ticket, quyền sở hữu, giới hạn loại/kích thước, expiry, chữ ký provider, URL HTTPS, complete một lần, retry và provider unavailable |
| Notification | 700 | Inbox, summary/unread, read/read-all, device tokens, broadcast, schedule, worker định kỳ, email/push, RabbitMQ, SignalR |
| Gateway | 350 | YARP route/cluster, route ưu tiên, path/query/header forwarding, auth claims, CORS, WebSocket/SignalR, health và upstream lỗi |
| Shared Contracts, Messaging và Outbox | 450 | DTO/envelope, sanitizer, JWT key validator, retry policy, event contract, publish/consume, ack/requeue, idempotency và lỗi broker |
| Frontend | 1.700 | Auth, role navigation, recipe/tip, pagination/search/detail, profile, contests/vote, announcements, feedback, admin, notification, upload, 4 trạng thái UI, keyboard/responsive |
| E2E liên dịch vụ | 600 | Hành trình người dùng qua Gateway, Identity, Billing/Payment, Catalog, Contest, Community, Media và Notification |
| Security, performance, resilience, accessibility và compatibility | 250 | OWASP, PCI data handling, load/stress/spike, phục hồi dependency, WCAG, viewport và browser matrix |
| **Tổng** | **10.000** | |

Phân bổ là mục tiêu danh mục, không phải cam kết có thể suy ra trực tiếp từ số endpoint. Trong từng nhóm, case được sinh từ yêu cầu, các vai trò, trạng thái, ranh giới dữ liệu, lỗi phụ thuộc và nhánh logic; reviewer loại bỏ case trùng trước khi chốt tổng.

Register Identity hiện có đúng 1.200 ID duy nhất, trạng thái `Untested`: [CSV case](test-cases/01-identity-cases-1200.csv), [ma trận và quy tắc đếm](test-cases/01-identity-case-matrix.md). CSV chuẩn hóa theo 14 trường QA; kết quả thực tế/người thực hiện/ngày thực hiện để trống đến khi chạy. Đây là danh mục thiết kế; chưa chứng minh 90% code coverage.

Register Billing hiện có đúng 900 ID duy nhất, trạng thái `Untested`: [CSV case](test-cases/02-billing-cases-900.csv), [ma trận và quy tắc đếm](test-cases/02-billing-case-matrix.md). Register Payment hiện có đúng 450 ID duy nhất, trạng thái `Untested`: [CSV case](test-cases/03-payment-cases-450.csv), [ma trận và quy tắc đếm](test-cases/03-payment-case-matrix.md). Register Catalog hiện có đúng 1.300 ID duy nhất, trạng thái `Untested`: [CSV case](test-cases/04-catalog-cases-1300.csv), [ma trận và quy tắc đếm](test-cases/04-catalog-case-matrix.md). Tổng register chuẩn đã lập là 3.850/10.000 case mục tiêu; chưa chạy test và chưa xác nhận coverage mới.

## 4. Phạm vi chi tiết theo service và chức năng

### 4.1 Identity backend — 1.200 case

- **Auth:** register với monthly/annual; duplicate email không phân biệt hoa thường; kiểm tra input/password; login thành công/thất bại; refresh rotation; token hết hạn/sai chữ ký; revoke/logout; cookie hoặc header theo cấu hình.
- **Session và authorization:** Guest/Member/Chef/Admin; route và API policy; claim thiếu/sai; token cũ sau thay đổi role hoặc subscription; IDOR và mass assignment.
- **Profile và password:** đọc/cập nhật profile; giới hạn field; đổi password; password cũ sai; session/token sau đổi mật khẩu.
- **Admin/User:** danh sách và phân trang member; quản lý role/chef; tạo chef; thống kê doanh thu; cấm quyền không phù hợp; bảo vệ trường nhạy cảm.
- **Nền tảng backend:** middleware exception/identity propagation, DTO/model validation, repository/unit of work, health endpoint, seed idempotency và cấu hình JWT.

### 4.2 Billing — 900 case

- Đọc subscription hiện tại; checkout/renew theo quyền; monthly/annual và giá phía server; thiếu/sai service key; idempotency key lặp hoặc xung đột.
- Thời hạn bắt đầu/gia hạn/hết hạn; clock boundary; worker expiration; entitlement và trạng thái không nhất quán.
- Payment provider thành công, decline, timeout, retry; không cấp gói khi charge thất bại; payment history chỉ trả field an toàn.
- Outbox cùng transaction, publish/confirm, retry và khôi phục; legacy importer chạy lần đầu/lặp lại; readiness khi SQL/RabbitMQ lỗi.

### 4.3 Payment — 450 case

- Internal charge chỉ cho service đã xác thực; amount/plan hợp lệ; request sai, thiếu key, key không đúng.
- Thành công/decline/timeout/duplicate request; tính nhất quán giữa charge và subscription.
- Lịch sử của chính user, quyền Admin, pagination/filter nếu hỗ trợ; không trả PAN/CVV/token provider.
- Import dữ liệu cũ, marker migration, chạy lại an toàn và lỗi kết nối database.

### 4.4 Catalog — 1.300 case

- **Recipes/Tips:** list, detail, my items, create/update/delete; field required/optional; giá trị biên; owner/Admin; member không tự đổi visibility; media URL an toàn.
- **Entitlement:** Guest chỉ nhận Free/preview; member active xem Paid; hết hạn, thiếu claim hoặc billing không khả dụng; không rò nội dung trả phí qua list/search/cache.
- **Query:** search, category, paging, page/pageSize biên, sort/filter, trang rỗng, dữ liệu lớn; legacy route và `/api/v1` cho kết quả tương đương.
- **Categories/FAQs:** list/detail, thứ tự FAQ seed, id không tồn tại, dữ liệu rỗng.
- **Redis:** hit/miss, TTL, invalidation/version key sau write, lỗi Redis, nội dung không bị lẫn giữa anonymous và member.
- **Import/events:** migration marker, giữ ID/author snapshot, import chạy lại; consumer cập nhật record, event sai/duplicate và retry.

### 4.5 Contest và Announcements — 900 case

- Contest list/summary/paged/detail; tạo/xóa chỉ Admin; type, trạng thái và ngày bắt đầu/kết thúc, chính xác ở mốc mở/đóng.
- Entry recipe/tip; Guest name/email; Member identity; required field; contest sai loại, chưa mở/đã đóng; admin list và public response privacy.
- Vote cho Guest/Member theo policy; vote trùng giữa Redis và SQL; đồng thời nhiều request; Redis mất kết nối; counter nhất quán sau retry.
- Winner chỉ Admin; entry/contest không hợp lệ; chọn lại winner; announcement create/list/detail/delete; outbox event phát một lần và realtime notification.
- Import contest/entry/vote/announcement có marker và bảo toàn quan hệ.

### 4.6 Community — 700 case

- Feedback recipe và feedback chung; rating boundaries; guest/member/admin; input trống/dài/sai; list/paging/delete; email và dữ liệu riêng không lộ ở endpoint công khai.
- Rating summary cho recipe không có/có feedback, sau create/delete, làm tròn trung bình.
- Recipe comments list/create; recipe tồn tại/không tồn tại; nội dung an toàn; privacy field.
- Share log/count; baseline import; channel/recipe hợp lệ; retry không đếm trùng; batch share-count giới hạn số ID.
- Outbox/publisher và lỗi database khi ghi sự kiện community.

### 4.7 Media — 500 case

- Tạo upload ticket cho user/role; resource type, MIME và kích thước cho phép/từ chối; cấu hình provider thiếu.
- Ticket hết hạn, sai chủ sở hữu, không tồn tại, đã hoàn tất; complete lặp và request đồng thời.
- Xác minh chữ ký/timestamp/provider response; URL chỉ HTTPS; asset ID/type/size không khớp; không trả secret.
- Ghi upload record/outbox nhất quán; retry/provider lỗi; ticket không bị đánh dấu hoàn tất khi xác minh thất bại.

### 4.8 Notification — 700 case

- Danh sách/summary/unread count; đánh dấu một hoặc tất cả đã đọc; chỉ owner truy cập notification của mình; paging và trạng thái rỗng.
- Push config, đăng ký/xóa device token, token duplicate và ownership.
- Admin push status/broadcast; schedule CRUD/toggle/run-now; role checks, payload boundary, provider lỗi.
- RabbitMQ event mapping, event duplicate/sai schema, persistence, retry/dead-letter và không gửi notification hai lần.
- Recurring/reminder workers: due/not due, subscription active/expired, timezone/date boundary, restart và concurrency.
- Email/Firebase push dispatch; lỗi provider; SignalR notification/contest hub, nhóm user, reconnect và client mất kết nối.

### 4.9 Gateway — 350 case

- Từng route public/internal tới đúng cluster, bao gồm root và catch-all; route cụ thể thắng fallback; legacy/versioned path.
- Method, query string, encoded path, headers, auth/identity propagation và request body.
- CORS allow/deny/preflight; không tin forwarded identity header từ client; token hợp lệ/sai/thiếu.
- WebSocket/SignalR negotiate và reconnect; upstream 404/timeout/unavailable; health và response không rò stack trace.

### 4.10 Shared Contracts/Messaging — 450 case

- DTO/envelope serialize/deserialize; field thiếu, enum không biết, version cũ/mới; sanitizer giữ nội dung hợp lệ và loại markup nguy hiểm.
- JWT key length/config validation; claim DTO mapping; paging response invariants.
- Retry/backoff/poison message; publisher confirm/timeout; consumer ack/nack/requeue; cancellation/shutdown.
- Outbox transaction atomicity, duplicate publish, mark-published/failed, ordering và recovery sau broker restart.

### 4.11 Frontend — 1.700 case

- **Auth/navigation:** register/login/logout/refresh; protected route theo role; menu Guest/Member/Chef/Admin; refresh trang; error/timeout.
- **Recipes/Tips:** browse/search/debounce/cancel, category/pagination, detail, Free/Paid preview, media/video, create/edit/delete của owner/Admin.
- **Profile/My items:** load/update, validation, password change, subscription/renewal và lỗi API.
- **Contest/Announcements:** list/detail/filter, guest/member submit, vote modal, duplicate/error/loading, winner/announcement.
- **Feedback/FAQ:** feedback recipe/chung, rating, validation, 7 FAQ và thứ tự.
- **Admin:** recipes/tips/contests/announcements/feedback/users/revenue/notifications; CRUD, filter, paging, empty/error.
- **Notification/Media:** unread/read, SignalR reconnect, push permission states, upload ticket/progress/complete/failure.
- **UI quality:** loading/empty/error/success; keyboard/focus/dialog Escape/labels; 360/768/1280; reduced motion; browser smoke.

### 4.12 E2E, security và chất lượng phi chức năng — 850 case

- **E2E liên dịch vụ (600):** đăng ký và checkout; quyền nội dung sau mua/hết hạn; tạo recipe có media; contest entry/vote/winner/announcement/notification; feedback/rating/share; profile/password; refresh/logout; các route qua Gateway. E2E phải dùng stack cô lập và kiểm tra trạng thái ở database/API, không chỉ UI.
- **NFR (250):** injection/XSS/IDOR/CORS/header/privacy/secret handling; checkout amount tampering và không lưu PAN/CVV; load/stress/spike với ngưỡng đã duyệt; Redis/Rabbit/SQL/provider outage và recovery; WCAG 2.1 AA; viewport/browser compatibility.

## 5. Cấp độ kiểm thử và cách đo coverage

1. **Unit:** business rules, validator, mapping, date/price/permission, retry policy, sanitizer và utility frontend. Dùng xUnit/Vitest hiện có.
2. **Service/API integration:** controller + service + persistence; kiểm tra transaction, authorization, response contract và lỗi. Giữ database/test data cô lập theo test.
3. **Infrastructure integration:** SQL Server, Redis, RabbitMQ, Cloudinary/Firebase/email provider thay bằng test double hoặc service test có kiểm soát; thêm smoke với dependency thật trong stack QA.
4. **Contract/Gateway:** kiểm tra tương thích DTO/event và route thực tế giữa consumer/provider; không chỉ test file cấu hình.
5. **Frontend component:** Testing Library theo role/label/hành vi; mock API cho trạng thái UI và lỗi.
6. **E2E:** Playwright cho hành trình chính trên Gateway + các service; giữ một bộ smoke ngắn cho pull request và chạy full regression theo lịch.
7. **NFR:** k6, accessibility/browser checks và fault injection; kết quả được lưu riêng, không cộng số iteration/load request thành test case chức năng.

Coverage gate đề xuất:

- Đo **line và branch** theo từng assembly/project .NET, frontend source và tổng hợp; bắt đầu từ baseline mới sau khi thống nhất nguồn test.
- Gate cuối: từng production project đạt ≥90% line và ≥90% branch; CI không pass nếu test fail hoặc coverage tụt dưới ngưỡng.
- Theo dõi coverage cho code mới ngay từ pull request. Với mã cũ, tăng ngưỡng theo từng phase đến 90%; không hạ ngưỡng toàn cục để che phần chưa kiểm thử.
- Báo cáo uncovered files/branches; ưu tiên điều kiện authorization, error handling, retry, cache invalidation và state transition trước các getter/setter đơn giản.
- Coverage không chứng minh chất lượng assertion. Với logic trọng yếu, rà soát mutation/negative cases và mapping yêu cầu → case → code.

## 6. Trình tự triển khai từng phần

| Phase | Nội dung | Điều kiện hoàn thành |
|---|---|---|
| 0. Baseline | Chốt nguồn số liệu; lập inventory endpoint/source; chuẩn hóa ID, priority, traceability; đo coverage sạch theo project | Có baseline tái lập được, danh sách 10.000 case đã phân nhóm, mọi yêu cầu có owner |
| 1. Shared + Identity | Contracts/security primitives; Auth, Users, Admin, middleware | Critical auth/authorization cases chạy ổn định; coverage tăng theo gate |
| 2. Billing + Payment | Checkout, renewal, charge, idempotency, expiration, history | Không có giao dịch/gói trùng; lỗi giữa chừng không tạo trạng thái lệch |
| 3. Catalog + Media | Catalog CRUD/entitlement/cache/import; upload ticket/verification | Không rò nội dung premium hoặc media URL nguy hiểm; cache invalidation đúng |
| 4. Contest + Community | Entries/votes/winner; feedback/comments/rating/shares | Chống vote/share trùng; privacy công khai đúng; event bền vững |
| 5. Notification + Gateway | Push/email, jobs, SignalR; routing/CORS/forwarding | Route đúng service; event được xử lý/retry; role và identity được bảo toàn |
| 6. Frontend | Components và hành vi trên từng route/role/trạng thái | Đạt coverage frontend; keyboard/viewport và trạng thái lỗi được kiểm tra |
| 7. E2E + NFR | Hành trình liên dịch vụ, security, load, fault recovery | 600 E2E + 250 NFR được truy vết; ngưỡng hiệu năng được xác nhận |
| 8. Đóng coverage | Bổ sung case cho branch còn thiếu; loại trùng case; review độc lập | 10.000 case duy nhất; ≥90% line/branch mỗi project; báo cáo pass/fail/blocked và bằng chứng |

Mỗi phase chỉ chuyển tiếp khi các case ưu tiên cao pass, không còn defect Critical/High mở, dữ liệu kiểm thử có thể tạo/xóa lặp lại an toàn, và coverage report được lưu cùng build/commit.

## 7. Rủi ro và quyết định cần giữ

- Mục tiêu 10.000 case lớn hơn đáng kể bộ hiện có; cần sinh case theo yêu cầu và tổ hợp có chủ đích, tránh nhân bản cùng một test chỉ để đạt số lượng.
- Snapshot coverage hiện tại còn cách xa 90%; có thể phải bổ sung test seam hoặc kiểm thử cho logic chưa được gọi. Mọi thay đổi production code/test infrastructure sẽ được xem xét riêng khi bắt đầu từng phase.
- Báo cáo trong repo đang lệch số lượng test; trước khi tuyên bố trạng thái pass cần cập nhật một nguồn sự thật và phân biệt case đã viết, đã tự động hóa, đã chạy và đã pass.
- Hiện không có coverage frontend được lưu và chưa có coverage setup tổng hợp cho tất cả services; đây là deliverable của Phase 0/1.
- Performance thresholds trong tài liệu hiện có cần xác nhận với mục tiêu triển khai và môi trường QA trước khi coi là acceptance criteria.

## 8. Tài liệu căn cứ

- `srs.md`, `srsdetails/files/01-srs-functional.md`, `02-srs-non-functional.md`, `03-srs-security.md`, `04-srs-performance.md`, `05-srs-ui-ux.md`, `06-test-case-checklist.md`
- `plans/tasks/03-tester-qa-tasks.md`
- `docs/TEST_EXECUTION_REPORT.md`
- `README.md`, source controllers/services, `tests/backend.tests`, `tests/notification.tests`, `frontend/src/__tests__`, `frontend/e2e`, `tests/load-tests`

## 9. Danh mục case đã cụ thể hóa

- [01-identity-auth-users.md](test-cases/01-identity-auth-users.md) và các đặc tả con `01a`–`01c`.
- [02a-billing-execution-cases.md](test-cases/02a-billing-execution-cases.md).
- [02b-payment-execution-cases.md](test-cases/02b-payment-execution-cases.md).

Các tài liệu trên là case design, chưa chạy. Case count thực tế, trạng thái tự động hóa, pass/fail và coverage phải được cập nhật sau khi chạy trên môi trường test.
