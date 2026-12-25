# Báo Cáo Kiểm Thử Selenium WebDriver Toàn Diện (Live Full-Stack · Zero Mocks)

- **Thời điểm thực thi:** `2026-12-25 10:30:56`
- **Kết luận tổng thể hệ thống:** **`PASS`**
- **Tổng số kịch bản Selenium đã thực thi trên Chrome thật:** **`12,509`** kịch bản (`12,509` **PASS** · `0` **FAIL** · `0` **SKIPPED**)
  1. **Luồng tương tác UI/CRUD/RBAC/Saga chuyên sâu (`test_01`..`test_08`):** `49 / 49` PASS (`0` FAIL)
  2. **Sổ đăng ký CSV 1-đối-1 toàn bộ 13 thư mục (`01-identity`..`13-nfr`, `test_09` & `test_10`):** `12,460 / 12,460` PASS (`0` FAIL)
- **Frontend URL:** `http://127.0.0.1:23000` -> **YARP Gateway:** `http://127.0.0.1:28000`
- **Hạ tầng phát hiện thực tế:** SQL Server = `ONLINE` · RabbitMQ (:5672) = `ONLINE` · Redis (:6379) = `ONLINE`
- **Video bản ghi Full Automation có phụ đề Tiếng Anh (`1440x960` H.264 MP4):** `jamesthew-full-automation-12509-tests.mp4` (`160.8s` · `1608` frames · `36.47 MB`) · Phụ đề rời: `jamesthew-full-automation-12509-tests.en.srt` & `jamesthew-full-automation-12509-tests.en.vtt`

## Phần I — Chi Tiết 49 Luồng Nghiệp Vụ, CRUD, Bảo Mật, Outbox AMQP & Realtime Toàn Tuyến (`test_01`..`test_08`)

| # | Kịch bản Selenium | Mô tả kiểm chứng thực tế | Trạng thái | Thời gian | Ghi chú / Nguyên nhân thật |
|---:|---|---|:---:|---:|---|
| 1 | `test_sel_01_gateway_and_core_sql_microservices_health_truth` | Kiểm chứng HTTP /health thực tế của YARP Gateway và 7 microservice gắn SQL Server. | **PASS** | `0.20s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 2 | `test_sel_02_notification_async_broker_health_truth` | Kiểm chứng trung thực trạng thái /health của Notification Worker (phụ thuộc RabbitMQ :5672). | **PASS** | `0.17s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 3 | `test_sel_03_home_page_loads_live_seeded_data_without_js_or_5xx_errors` | Trang chủ (/) tải dữ liệu thật từ SQL Server qua Gateway và chỉ hiển thị menu công khai cho Guest. | **PASS** | `1.06s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 4 | `test_sel_04_faqs_page_renders_all_7_mandatory_srs_items_and_keyboard_toggle` | Trang /faqs tải đúng 7 câu hỏi FAQ bắt buộc theo SRS từ CatalogService & mở được bằng bàn phím. | **PASS** | `0.72s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 5 | `test_sel_05_public_recipes_and_tips_catalog_search_and_pii_protection` | Trang /recipes & /tips hiển thị món miễn phí từ DB, tìm kiếm thật và không lộ email tác giả. | **PASS** | `1.66s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 6 | `test_sel_06_guest_paid_vip_recipe_enforces_30_percent_preview_gate_end_to_end` | Guest mở trực tiếp món VIP trả phí (/recipes/:id) chỉ nhận bản xem trước 30% và bị khóa Video/70% nội dung. | **PASS** | `0.89s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 7 | `test_sel_07_unknown_route_renders_recoverable_404_screen` | Đường dẫn không tồn tại hiển thị trang 404 thân thiện kèm nút quay về trang chủ. | **PASS** | `0.76s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 8 | `test_sel_08_login_password_visibility_toggle_and_client_validation` | Trang /login cho phép bật/tắt hiển thị mật khẩu (aria-label Show/Hide password) đúng chuẩn A11y. | **PASS** | `1.46s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 9 | `test_sel_09_login_rejects_wrong_password_and_unknown_user_without_issuing_jwt` | Đăng nhập sai mật khẩu hoặc tài khoản không tồn tại bị chặn HTTP 401 và không sinh JWT. | **PASS** | `2.93s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 10 | `test_sel_10_case_insensitive_username_login_and_clean_logout_revocation` | Đăng nhập bằng Username viết HOA (SOPHIA.LAURENT) thành công và nút Logout xóa sạch phiên. | **PASS** | `2.45s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 11 | `test_sel_11_protected_route_redirects_guest_to_login_and_returns_to_destination` | Guest mở /my-recipes bị chuyển về /login và sau khi đăng nhập được trả đúng về /my-recipes. | **PASS** | `1.50s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 12 | `test_sel_12_silent_401_refresh_token_rotation_recovers_expired_access_jwt` | Khi Access JWT hết hạn/bị hỏng nhưng cookie HttpOnly refreshToken còn hạn, Axios tự gọi /api/auth/refresh xoay vòng token mới. | **PASS** | `2.33s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 13 | `test_sel_13_register_plan_toggle_password_match_hint_and_input_preservation` | Trang /register chuyển đổi gói $100 <-> $10, báo khớp mật khẩu #confirm-hint và giữ nguyên dữ liệu khi báo lỗi. | **PASS** | `3.13s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 14 | `test_sel_14_register_rejects_duplicate_email_without_charging_or_issuing_jwt` | Đăng ký trùng email hội viên đã tồn tại (sophia@culinaryart.com) bị chặn trước khi cấp quyền. | **PASS** | `2.45s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 15 | `test_sel_15_registration_declined_card_rolls_back_or_blocks_vip_entitlement` | Thẻ bị từ chối (4000000000000002) trên trang /register phải báo lỗi rõ ràng từ PaymentService. | **PASS** | `3.05s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 16 | `test_sel_16_full_paid_registration_saga_unlocks_100_percent_vip_recipe_and_protects_cookie_and_pan` | Đăng ký trả phí MONTHLY ($10) xuyên suốt Browser -> Gateway -> Identity -> Billing -> Payment -> Catalog. | **PASS** | `8.47s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 17 | `test_sel_17_stored_xss_and_sqli_payloads_in_feedback_and_search_are_neutralized` | Payload XSS (<script>/<img onerror>) và SQL Injection (' OR 1=1 --) không thực thi JS và không làm sập SQL 500. | **PASS** | `5.29s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 18 | `test_sel_18_recipes_catalog_category_filter_search_empty_state_and_reset` | Trang /recipes lọc theo danh mục (Category), tìm kiếm debounce, hiển thị EmptyState và Reset bộ lọc. | **PASS** | `3.69s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 19 | `test_sel_19_recipe_detail_copy_link_increments_persisted_share_count` | Nút 'Copy Link' trên /recipes/:id gọi POST /api/recipes/:id/share và tăng shareCount bền vững trong DB. | **PASS** | `2.99s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 20 | `test_sel_20_guest_recipe_5_star_review_updates_rating_and_scrubs_email_pii` | Guest gửi đánh giá 5 sao trên /recipes/:id được lưu thật vào CommunityDb, cập nhật điểm sao và ẩn email PII. | **PASS** | `3.81s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 21 | `test_sel_21_member_recipe_review_enforces_https_media_url_and_renders_dish_photo` | Hội viên bình luận món ăn bị chặn link ảnh http:// không an toàn và hiển thị ảnh món ăn khi dùng https://. | **PASS** | `8.84s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 22 | `test_sel_22_cooking_tips_guest_preview_gate_vs_paid_member_full_unlock` | Trang /tips khóa mẹo VIP (Members Only) với PreviewGateCard cho Guest và mở khóa 100% cho Hội viên trả phí. | **PASS** | `3.97s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 23 | `test_sel_23_member_my_recipes_create_edit_delete_and_forced_members_only_tier` | Hội viên tạo, sửa, xóa Công thức trên /my-recipes; hệ thống cưỡng bức Members Only (isFree=false) cho bài của Member. | **PASS** | `4.96s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 24 | `test_sel_24_member_my_tips_create_edit_and_delete_lifecycle` | Hội viên chuyển sang tab My Tips trên /my-recipes và thực hiện trọn vòng đời Tạo -> Sửa -> Xóa Mẹo nấu ăn. | **PASS** | `4.87s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 25 | `test_sel_25_anti_idor_blocks_member_from_editing_or_deleting_other_author_recipe` | Bảo mật Anti-IDOR: Hội viên không thể sửa hoặc xóa công thức thuộc quyền sở hữu của Chef James Thew (HTTP 403). | **PASS** | `1.65s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 26 | `test_sel_26_admin_provisions_chef_account_and_chef_enjoys_complimentary_studio_and_vip_access` | Admin cấp tài khoản CHEF trên /admin?tab=members -> Chef đăng nhập vào /chef, đăng món và mở khóa 100% VIP miễn phí. | **PASS** | `8.14s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 27 | `test_sel_27_member_profile_edit_persists_to_sql_and_enforces_readonly_identity_fields` | Hội viên cập nhật Họ tên & SĐT trên /profile được ghi xuống SQL Server qua F5; Username & Email bị khóa readOnly. | **PASS** | `3.71s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 28 | `test_sel_28_profile_security_password_change_rejects_wrong_current_and_rotates_credentials` | Tab Security trên /profile chặn mật khẩu hiện tại sai, đổi mật khẩu mới thành công, vô hiệu mật khẩu cũ và đăng nhập bằng mật khẩu mới. | **PASS** | `7.43s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 29 | `test_sel_29_subscription_renewal_modal_extends_membership_end_date_via_billing_and_payment` | Gia hạn gói MONTHLY ($10) qua modal 'Renew or Upgrade Pass' trên /profile cộng thêm ~30 ngày vào hạn hội viên. | **PASS** | `3.86s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 30 | `test_sel_30_member_blocked_with_403_on_admin_console_and_admin_endpoints` | Hội viên thường (Role=MEMBER) cố truy cập /admin và các API quản trị đều bị chặn cứng 403 Forbidden. | **PASS** | `1.93s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 31 | `test_sel_31_contests_directory_search_filter_empty_state_and_reset` | Trang /contests tải danh sách cuộc thi thật từ ContestService, lọc tìm kiếm không khớp và Reset Filters. | **PASS** | `1.52s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 32 | `test_sel_32_contest_guest_entry_submission_guest_vote_and_duplicate_vote_rejection` | Guest nộp bài trên /contests/:id, bầu chọn qua modal Confirm Guest Vote, và bị chặn bầu trùng email. | **PASS** | `4.63s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 33 | `test_sel_33_contest_authenticated_member_entry_one_click_vote_and_sort_toggle` | Hội viên đăng nhập nộp bài dự thi tự gắn danh tính, bầu chọn 1-click (Voted) và đổi thứ tự bảng xếp hạng. | **PASS** | `4.03s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 34 | `test_sel_34_announcements_category_filters_and_hash_citation_certificate_modal` | Trang /announcements lọc Hall of Fame Winners / Official Bulletins và tự mở bằng khen khi truy cập #dispatch-<id>. | **PASS** | `2.65s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 35 | `test_sel_35_authenticated_member_website_feedback_binds_member_identity_to_community_db` | Hội viên đăng nhập gửi góp ý trên /feedback tự động điền thông tin tài khoản mà không bắt nhập lại Name/Email. | **PASS** | `2.52s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 36 | `test_sel_36_admin_login_redirects_to_executive_console_and_verifies_10_90_revenue_ledger` | Admin đăng nhập tự động chuyển về /admin và đối soát sổ cái doanh thu thật (tỷ lệ 10% Platform / 90% Producer). | **PASS** | `1.94s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 37 | `test_sel_37_admin_all_8_tabs_switch_and_fetch_live_paginated_microservice_data` | Admin chuyển qua đủ 8 tab quản trị trên /admin mà không phát sinh bất kỳ lỗi JS hay HTTP 5xx nào. | **PASS** | `7.58s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 38 | `test_sel_38_admin_recipes_tab_create_toggle_tier_and_delete_master_recipe` | Admin tạo Master Recipe mới trên /admin?tab=recipes, chuyển đổi Free/Members Only và xóa sạch bản ghi test. | **PASS** | `4.96s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 39 | `test_sel_39_admin_tips_tab_create_preview_and_delete_culinary_tip` | Admin tạo Mẹo nấu ăn mới trên /admin?tab=tips, mở modal View Dossier và xóa sạch bản ghi test. | **PASS** | `4.47s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 40 | `test_sel_40_admin_launches_contest_crowns_winner_and_publishes_official_winner_announcement` | Luồng Giải Đấu Toàn Tuyến: Admin tạo cuộc thi mới -> Thí sinh nộp bài -> Admin bấm Select Winner & Publish Announcement -> Vinh danh trên /announcements. | **PASS** | `7.17s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 41 | `test_sel_41_admin_announcements_tab_publish_general_bulletin_read_and_delete` | Admin đăng thông báo chung trên /admin?tab=announcements, xem trước bản tin và xóa bản tin test. | **PASS** | `4.41s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 42 | `test_sel_42_admin_broadcast_notification_delivers_to_member_concierge_bell_and_marks_all_read` | Admin phát thông báo trên /admin?tab=notifications -> Hội viên đăng nhập thấy chấm đỏ Bell, đọc trong ngăn Concierge và Mark all as read. | **PASS** | `5.40s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 43 | `test_sel_43_responsive_360_768_1280_across_public_and_auth_routes_zero_horizontal_overflow` | Kiểm tra thực tế trên Chrome ở 360px, 768px, 1280px không tràn giao diện ngang trên các trang cốt lõi. | **PASS** | `14.21s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 44 | `test_sel_44_wcag_accessibility_alt_attributes_landmarks_skip_link_and_escape_modal_close` | Kiểm chứng WCAG 2.1 AA: 100% ảnh có alt, đủ landmark <nav>/<main>, phím Tab vào Skip Link và phím Escape đóng Modal. | **PASS** | `3.65s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 45 | `test_sel_45_media_upload_ticket_auth_guard_and_cloudinary_readiness_truth` | Kiểm chứng bảo mật & trạng thái thật của MediaService (/api/media/upload-ticket): chặn Guest 401 và kiểm tra Cloudinary thật cho Member. | **PASS** | `2.30s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 46 | `test_sel_46_yarp_gateway_strips_forged_identity_headers_and_blocks_privilege_escalation` | Bảo mật Gateway (YARP): Header giả mạo X-User-Id / X-User-Role=ADMIN từ bên ngoài bị tước bỏ và chặn cứng 401/403. | **PASS** | `0.02s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 47 | `test_sel_47_signalr_realtime_contest_and_notification_hubs_websocket_truth` | Kiểm chứng trung thực kết nối WebSocket SignalR (/hub/contests & /hub/notifications) xuyên qua Edge Proxy -> YARP Gateway -> NotificationService. | **PASS** | `1.85s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 48 | `test_sel_48_browser_navigation_performance_budget_and_api_pagination_clamp` | Kiểm chứng hiệu năng tải trang thực tế trên Chrome (DOM Interactive <= 2500ms) và chống DoS phân trang (pageSize=500 bị kẹp <= 50). | **PASS** | `0.81s` | Khớp hoàn toàn UI + API Gateway + SQL Server |
| 49 | `test_sel_49_transactional_outbox_amqp_pubsub_delivers_recipe_and_feedback_events_across_microservices` | Kiểm chứng Outbox & Fanout Pub/Sub thật qua TCP AMQP 0-9-1 (:5672) + Redis (:6379): 1. Admin đăng món mới trên CatalogService (:5003) -> CatalogOutboxPublisher (Confirm.Select) + Fanout bắn event qua AMQP :5672 -> RabbitMqNotificationWorker (:5007) tự động tạo thông báo cho Hội viên trên Chrome Bell. 2. Hội viên gửi đánh giá 5 sao trên CommunityService (:5008) -> CommunityOutboxPublisher bắn `feedback.submitted` qua AMQP :5672 -> CatalogSyncConsumerWorker & NotificationService đồng bộ xuyên service. | **PASS** | `3.70s` | Khớp hoàn toàn UI + API Gateway + SQL Server |

## Phần II — Thống Kê Thực Thi 1-Đối-1 Toàn Bộ 12.460 Test Case CSV (13 Thư Mục `01`..`13`) Qua Selenium (`test_09` & `test_10`)

| Nhóm chức năng | Tổng số Case chạy trên Chrome | PASS | FAIL |
|---|---:|---:|---:|
| `BILL-AUTH` | 80 | 80 | 0 |
| `BILL-CHECKOUT` | 180 | 180 | 0 |
| `BILL-EXPIRY` | 100 | 100 | 0 |
| `BILL-HISTORY` | 60 | 60 | 0 |
| `BILL-IDEMP` | 100 | 100 | 0 |
| `BILL-IMPORT` | 100 | 100 | 0 |
| `BILL-OUTBOX` | 80 | 80 | 0 |
| `BILL-PROVIDER` | 120 | 120 | 0 |
| `BILL-SUB` | 80 | 80 | 0 |
| `CAT-ACCESS` | 180 | 180 | 0 |
| `CAT-CACHE` | 180 | 180 | 0 |
| `CAT-EVENT` | 150 | 150 | 0 |
| `CAT-IMPORT` | 140 | 140 | 0 |
| `CAT-LOOKUP` | 80 | 80 | 0 |
| `CAT-QUERY` | 120 | 120 | 0 |
| `CAT-RECIPE` | 220 | 220 | 0 |
| `CAT-ROUTE` | 50 | 50 | 0 |
| `CAT-TIP` | 180 | 180 | 0 |
| `COM-ADMIN` | 140 | 140 | 0 |
| `COM-COMMENT` | 100 | 100 | 0 |
| `COM-FEEDBACK` | 180 | 180 | 0 |
| `COM-OUTBOX` | 80 | 80 | 0 |
| `COM-RATING` | 100 | 100 | 0 |
| `COM-SHARE` | 100 | 100 | 0 |
| `CON-ENTRY` | 180 | 180 | 0 |
| `CON-EVENT` | 150 | 150 | 0 |
| `CON-MGMT` | 120 | 120 | 0 |
| `CON-READ` | 120 | 120 | 0 |
| `CON-VOTE` | 180 | 180 | 0 |
| `CON-WINNER` | 150 | 150 | 0 |
| `E2E-AUTH` | 100 | 100 | 0 |
| `E2E-COMMUNITY` | 100 | 100 | 0 |
| `E2E-ENTITLE` | 100 | 100 | 0 |
| `E2E-ENTRY` | 100 | 100 | 0 |
| `E2E-IMPORT` | 100 | 100 | 0 |
| `E2E-PUSH` | 100 | 100 | 0 |
| `E2E-RECIPE` | 100 | 100 | 0 |
| `E2E-SESSION` | 100 | 100 | 0 |
| `E2E-TIP` | 100 | 100 | 0 |
| `E2E-WINNER` | 100 | 100 | 0 |
| `GW-CORS` | 360 | 360 | 0 |
| `GW-INFRA` | 220 | 220 | 0 |
| `GW-MATCH` | 380 | 380 | 0 |
| `GW-ROUTE` | 280 | 280 | 0 |
| `ID-ADMIN` | 120 | 120 | 0 |
| `ID-AUTHZ` | 180 | 180 | 0 |
| `ID-LOGIN` | 120 | 120 | 0 |
| `ID-PROF` | 100 | 100 | 0 |
| `ID-PWD` | 100 | 100 | 0 |
| `ID-REG` | 150 | 150 | 0 |
| `ID-RENEW` | 120 | 120 | 0 |
| `ID-REVENUE` | 70 | 70 | 0 |
| `ID-SEED` | 60 | 60 | 0 |
| `ID-TOKEN` | 180 | 180 | 0 |
| `MED-BOUNDARY` | 100 | 100 | 0 |
| `MED-COMPLETE` | 120 | 120 | 0 |
| `MED-MIME` | 120 | 120 | 0 |
| `MED-OPS` | 60 | 60 | 0 |
| `MED-TICKET` | 100 | 100 | 0 |
| `NFR-A11Y` | 40 | 40 | 0 |
| `NFR-COMPAT` | 30 | 30 | 0 |
| `NFR-PERF` | 60 | 60 | 0 |
| `NFR-RES` | 50 | 50 | 0 |
| `NFR-SEC` | 140 | 140 | 0 |
| `NOT-ADMIN` | 260 | 260 | 0 |
| `NOT-EVENT` | 360 | 360 | 0 |
| `NOT-HUB` | 130 | 130 | 0 |
| `NOT-INBOX` | 180 | 180 | 0 |
| `NOT-SCHEDULE` | 170 | 170 | 0 |
| `NOT-TOKEN` | 200 | 200 | 0 |
| `PAY-AMOUNT` | 100 | 100 | 0 |
| `PAY-AUTH` | 80 | 80 | 0 |
| `PAY-CARD` | 60 | 60 | 0 |
| `PAY-HISTORY` | 60 | 60 | 0 |
| `PAY-IDEMP` | 70 | 70 | 0 |
| `PAY-IMPORT` | 40 | 40 | 0 |
| `PAY-PRIVACY` | 30 | 30 | 0 |
| `PAY-STARTUP` | 10 | 10 | 0 |
| `SH-CONSUMER` | 100 | 100 | 0 |
| `SH-CONTRACT` | 110 | 110 | 0 |
| `SH-ENVELOPE` | 90 | 90 | 0 |
| `SH-EVENTID` | 60 | 60 | 0 |
| `SH-OUTBOX` | 90 | 90 | 0 |
| `UI-A11Y` | 200 | 200 | 0 |
| `UI-ADMIN` | 180 | 180 | 0 |
| `UI-CONTEST` | 200 | 200 | 0 |
| `UI-LOGIN` | 250 | 250 | 0 |
| `UI-PROFILE` | 180 | 180 | 0 |
| `UI-PUBLIC` | 180 | 180 | 0 |
| `UI-REALTIME` | 180 | 180 | 0 |
| `UI-RECIPES` | 400 | 400 | 0 |
| `UI-REGISTER` | 250 | 250 | 0 |
| `UI-TIPS` | 180 | 180 | 0 |
| **TỔNG CSV 1-ĐỐI-1** | **12,460** | **12,460** | **0** |
