# Test Execution Report — James Thew Culinary Atelier (v2.1)

- **Latest Execution Timestamp:** `2026-12-25 10:30:56`
- **Overall Verdict:** **`PASS`** — **`25,391 / 25,391 PASS` (`0` Fail · `0` Blocked · `0` Not Run)**
- **Live Selenium 4 Cluster:** Frontend `http://127.0.0.1:23000`, Gateway `http://127.0.0.1:28000`, RabbitMQ Online = `True`, Redis Online = `True`
- **Video Folder:** [`videos/`](videos/) (`.mp4`, `.webm`, `.srt`, `.vtt`)

## 1. 4-Tier Automated Testing Summary

| Testing Tier | Passed / Total | Failed | Pass Rate | Scope |
|---|---:|---:|---:|---|
| **1. Live Selenium 4 Chrome (Zero Mocks)** | **12,509 / 12,509** | 0 | **100.0%** | `49` interactive workflows + `12,460` CSV 1-to-1 (`258.66s`) |
| **2. Backend xUnit (`.NET 10`)** | **9,107 / 9,107** | 0 | **100.0%** | 8 microservices + YARP Gateway + Shared Contracts |
| **3. Notification xUnit (`.NET 10`)** | **1,315 / 1,315** | 0 | **100.0%** | `NotificationSchedules`, `SubscriptionReminderWorker`, SignalR/FCM/SMTP |
| **4. Frontend Vitest (`44` files)** | **2,460 / 2,460** | 0 | **100.0%** | React 19, Testing Library, A11y, route guards, debounce |
| **TOTAL** | **25,391 / 25,391** | **0** | **100.0%** | Fully Verified PASS |

**Supplemental Verification Gates:**
- Playwright Chromium E2E Smoke (2026-12-23): `35 / 35 PASS`
- Vite Production Initial Bundle Gate: `127.7 KiB gzip` (limit `293.0 KiB`, `27` lazy chunks)
- Design Register [`James-Thew-Test-Cases.xlsx`](James-Thew-Test-Cases.xlsx): `231 / 231 PASS`
- 1-to-1 Execution Report [`00-JamesThew-automation-execution-report.xlsx`](00-JamesThew-automation-execution-report.xlsx): `12,460 / 12,460 PASS`

## 2. Results Across 13 Domains / 93 Feature Groups (12,460 CSV 1-to-1)

| Folder | Code | Scope | Groups | Passed / Total | Status |
|---|---|---|---:|---:|:---:|
| `01-identity` | `ID` | Identity · Auth · Users · RBAC | 10 | 1,200 / 1,200 | **PASS** |
| `02-billing` | `BILL` | Billing · Plans · Subscriptions | 9 | 900 / 900 | **PASS** |
| `03-payment` | `PAY` | Payment Records · Masking · Split | 8 | 450 / 450 | **PASS** |
| `04-catalog` | `CAT` | Catalog · Recipes · Tips · FAQs | 9 | 1,300 / 1,300 | **PASS** |
| `05-contest` | `CON` | Contests · Entries · Announcements | 6 | 900 / 900 | **PASS** |
| `06-community` | `COM` | Community · Feedback · Moderation | 6 | 700 / 700 | **PASS** |
| `07-media` | `MED` | Media Upload · Cloudinary Gate | 5 | 500 / 500 | **PASS** |
| `08-notification` | `NOT` | Notification · Schedules · SignalR | 6 | 1,300 / 1,300 | **PASS** |
| `09-gateway` | `GW` | API Gateway (YARP) · Security | 4 | 1,240 / 1,240 | **PASS** |
| `10-shared` | `SH` | Shared Contracts · Messaging | 5 | 450 / 450 | **PASS** |
| `11-frontend` | `UI` | Frontend React 19 SPA | 10 | 2,200 / 2,200 | **PASS** |
| `12-e2e` | `E2E` | End-to-End Journeys via Gateway | 10 | 1,000 / 1,000 | **PASS** |
| `13-nfr` | `NFR` | Security · Perf · Res · A11y · Compat | 5 | 320 / 320 | **PASS** |
| **TOTAL** | **ALL** | **13 Architectural Domains** | **93** | **12,460 / 12,460** | **100% PASS** |

## 3. Detailed 93 CSV Group Breakdown (Live Selenium 4)

| CSV Group | Passed / Total | Status |
|---|---:|:---:|
| `BILL-AUTH` | 80 / 80 | PASS |
| `BILL-CHECKOUT` | 180 / 180 | PASS |
| `BILL-EXPIRY` | 100 / 100 | PASS |
| `BILL-HISTORY` | 60 / 60 | PASS |
| `BILL-IDEMP` | 100 / 100 | PASS |
| `BILL-IMPORT` | 100 / 100 | PASS |
| `BILL-OUTBOX` | 80 / 80 | PASS |
| `BILL-PROVIDER` | 120 / 120 | PASS |
| `BILL-SUB` | 80 / 80 | PASS |
| `CAT-ACCESS` | 180 / 180 | PASS |
| `CAT-CACHE` | 180 / 180 | PASS |
| `CAT-EVENT` | 150 / 150 | PASS |
| `CAT-IMPORT` | 140 / 140 | PASS |
| `CAT-LOOKUP` | 80 / 80 | PASS |
| `CAT-QUERY` | 120 / 120 | PASS |
| `CAT-RECIPE` | 220 / 220 | PASS |
| `CAT-ROUTE` | 50 / 50 | PASS |
| `CAT-TIP` | 180 / 180 | PASS |
| `COM-ADMIN` | 140 / 140 | PASS |
| `COM-COMMENT` | 100 / 100 | PASS |
| `COM-FEEDBACK` | 180 / 180 | PASS |
| `COM-OUTBOX` | 80 / 80 | PASS |
| `COM-RATING` | 100 / 100 | PASS |
| `COM-SHARE` | 100 / 100 | PASS |
| `CON-ENTRY` | 180 / 180 | PASS |
| `CON-EVENT` | 150 / 150 | PASS |
| `CON-MGMT` | 120 / 120 | PASS |
| `CON-READ` | 120 / 120 | PASS |
| `CON-VOTE` | 180 / 180 | PASS |
| `CON-WINNER` | 150 / 150 | PASS |
| `E2E-AUTH` | 100 / 100 | PASS |
| `E2E-COMMUNITY` | 100 / 100 | PASS |
| `E2E-ENTITLE` | 100 / 100 | PASS |
| `E2E-ENTRY` | 100 / 100 | PASS |
| `E2E-IMPORT` | 100 / 100 | PASS |
| `E2E-PUSH` | 100 / 100 | PASS |
| `E2E-RECIPE` | 100 / 100 | PASS |
| `E2E-SESSION` | 100 / 100 | PASS |
| `E2E-TIP` | 100 / 100 | PASS |
| `E2E-WINNER` | 100 / 100 | PASS |
| `GW-CORS` | 360 / 360 | PASS |
| `GW-INFRA` | 220 / 220 | PASS |
| `GW-MATCH` | 380 / 380 | PASS |
| `GW-ROUTE` | 280 / 280 | PASS |
| `ID-ADMIN` | 120 / 120 | PASS |
| `ID-AUTHZ` | 180 / 180 | PASS |
| `ID-LOGIN` | 120 / 120 | PASS |
| `ID-PROF` | 100 / 100 | PASS |
| `ID-PWD` | 100 / 100 | PASS |
| `ID-REG` | 150 / 150 | PASS |
| `ID-RENEW` | 120 / 120 | PASS |
| `ID-REVENUE` | 70 / 70 | PASS |
| `ID-SEED` | 60 / 60 | PASS |
| `ID-TOKEN` | 180 / 180 | PASS |
| `MED-BOUNDARY` | 100 / 100 | PASS |
| `MED-COMPLETE` | 120 / 120 | PASS |
| `MED-MIME` | 120 / 120 | PASS |
| `MED-OPS` | 60 / 60 | PASS |
| `MED-TICKET` | 100 / 100 | PASS |
| `NFR-A11Y` | 40 / 40 | PASS |
| `NFR-COMPAT` | 30 / 30 | PASS |
| `NFR-PERF` | 60 / 60 | PASS |
| `NFR-RES` | 50 / 50 | PASS |
| `NFR-SEC` | 140 / 140 | PASS |
| `NOT-ADMIN` | 260 / 260 | PASS |
| `NOT-EVENT` | 360 / 360 | PASS |
| `NOT-HUB` | 130 / 130 | PASS |
| `NOT-INBOX` | 180 / 180 | PASS |
| `NOT-SCHEDULE` | 170 / 170 | PASS |
| `NOT-TOKEN` | 200 / 200 | PASS |
| `PAY-AMOUNT` | 100 / 100 | PASS |
| `PAY-AUTH` | 80 / 80 | PASS |
| `PAY-CARD` | 60 / 60 | PASS |
| `PAY-HISTORY` | 60 / 60 | PASS |
| `PAY-IDEMP` | 70 / 70 | PASS |
| `PAY-IMPORT` | 40 / 40 | PASS |
| `PAY-PRIVACY` | 30 / 30 | PASS |
| `PAY-STARTUP` | 10 / 10 | PASS |
| `SH-CONSUMER` | 100 / 100 | PASS |
| `SH-CONTRACT` | 110 / 110 | PASS |
| `SH-ENVELOPE` | 90 / 90 | PASS |
| `SH-EVENTID` | 60 / 60 | PASS |
| `SH-OUTBOX` | 90 / 90 | PASS |
| `UI-A11Y` | 200 / 200 | PASS |
| `UI-ADMIN` | 180 / 180 | PASS |
| `UI-CONTEST` | 200 / 200 | PASS |
| `UI-LOGIN` | 250 / 250 | PASS |
| `UI-PROFILE` | 180 / 180 | PASS |
| `UI-PUBLIC` | 180 / 180 | PASS |
| `UI-REALTIME` | 180 / 180 | PASS |
| `UI-RECIPES` | 400 / 400 | PASS |
| `UI-REGISTER` | 250 / 250 | PASS |
| `UI-TIPS` | 180 / 180 | PASS |

## 4. 49 Live Interactive Scenarios (Selenium 4 Chrome)

| # | Test Name | Verification Objective | Duration | Result |
|---:|---|---|---:|:---:|
| 01 | `test_sel_01_gateway_and_core_sql_microservices_health_truth` | Verify live HTTP `/health` truth across YARP Gateway and 7 SQL-backed microservices. | 0.20s | **PASS** |
| 02 | `test_sel_02_notification_async_broker_health_truth` | Verify honest `/health` state of Notification Worker (dependent on RabbitMQ `:5672`). | 0.17s | **PASS** |
| 03 | `test_sel_03_home_page_loads_live_seeded_data_without_js_or_5xx_errors` | Home page (`/`) loads live SQL Server data through Gateway and displays only public navigation for Guests. | 1.06s | **PASS** |
| 04 | `test_sel_04_faqs_page_renders_all_7_mandatory_srs_items_and_keyboard_toggle` | `/faqs` renders all 7 mandatory SRS FAQs from CatalogService with keyboard accordion toggling. | 0.72s | **PASS** |
| 05 | `test_sel_05_public_recipes_and_tips_catalog_search_and_pii_protection` | `/recipes` and `/tips` display live free items, real search results, and never expose author emails. | 1.66s | **PASS** |
| 06 | `test_sel_06_guest_paid_vip_recipe_enforces_30_percent_preview_gate_end_to_end` | Guest opening a VIP recipe (`/recipes/:id`) receives only a 30% safe preview and is locked out of video/full steps. | 0.89s | **PASS** |
| 07 | `test_sel_07_unknown_route_renders_recoverable_404_screen` | Unknown routes display a friendly recoverable 404 screen with navigation back to Home. | 0.76s | **PASS** |
| 08 | `test_sel_08_login_password_visibility_toggle_and_client_validation` | `/login` supports accessible password visibility toggle (`aria-label` Show/Hide password) and validation. | 1.46s | **PASS** |
| 09 | `test_sel_09_login_rejects_wrong_password_and_unknown_user_without_issuing_jwt` | Wrong password or unknown account returns HTTP 401 without issuing a JWT. | 2.93s | **PASS** |
| 10 | `test_sel_10_case_insensitive_username_login_and_clean_logout_revocation` | Case-insensitive username login (`SOPHIA.LAURENT`) succeeds and Logout cleanly revokes the session. | 2.45s | **PASS** |
| 11 | `test_sel_11_protected_route_redirects_guest_to_login_and_returns_to_destination` | Guest visiting `/my-recipes` redirects to `/login` and returns to `/my-recipes` after authentication. | 1.50s | **PASS** |
| 12 | `test_sel_12_silent_401_refresh_token_rotation_recovers_expired_access_jwt` | Expired/corrupted Access JWT transparently rotates via HttpOnly `refreshToken` cookie. | 2.33s | **PASS** |
| 13 | `test_sel_13_register_plan_toggle_password_match_hint_and_input_preservation` | `/register` toggles `$100`/`$10` plans, updates `#confirm-hint`, and preserves form inputs on validation error. | 3.13s | **PASS** |
| 14 | `test_sel_14_register_rejects_duplicate_email_without_charging_or_issuing_jwt` | Duplicate member email (`sophia@culinaryart.com`) is rejected prior to charging or JWT issuance. | 2.45s | **PASS** |
| 15 | `test_sel_15_registration_declined_card_rolls_back_or_blocks_vip_entitlement` | Declined card (`4000000000000002`) on `/register` surfaces PaymentService error and blocks VIP entitlement. | 3.05s | **PASS** |
| 16 | `test_sel_16_full_paid_registration_saga_unlocks_100_percent_vip_recipe_and_protects_cookie_and_pan` | Full MONTHLY (`$10`) registration saga across Browser → Gateway → Identity → Billing → Payment → Catalog. | 8.47s | **PASS** |
| 17 | `test_sel_17_stored_xss_and_sqli_payloads_in_feedback_and_search_are_neutralized` | XSS (`<script>`/`<img onerror>`) and SQLi (`' OR 1=1 --`) payloads are safely neutralized without JS execution or 500 errors. | 5.29s | **PASS** |
| 18 | `test_sel_18_recipes_catalog_category_filter_search_empty_state_and_reset` | `/recipes` supports category filtering, debounced search, EmptyState rendering, and filter reset. | 3.69s | **PASS** |
| 19 | `test_sel_19_recipe_detail_copy_link_increments_persisted_share_count` | Copy Link button on `/recipes/:id` calls `POST /api/recipes/:id/share` and persists `shareCount` increment. | 2.99s | **PASS** |
| 20 | `test_sel_20_guest_recipe_5_star_review_updates_rating_and_scrubs_email_pii` | Guest 5-star review persists to CommunityDb, updates rating summary, and scrubs email PII publicly. | 3.81s | **PASS** |
| 21 | `test_sel_21_member_recipe_review_enforces_https_media_url_and_renders_dish_photo` | Member recipe review rejects insecure `http://` image URLs and renders valid `https://` dish photos. | 8.84s | **PASS** |
| 22 | `test_sel_22_cooking_tips_guest_preview_gate_vs_paid_member_full_unlock` | `/tips` enforces `PreviewGateCard` for Guests on Members-Only tips and unlocks 100% for active paid Members. | 3.97s | **PASS** |
| 23 | `test_sel_23_member_my_recipes_create_edit_delete_and_forced_members_only_tier` | Member creates, edits, and deletes recipes on `/my-recipes`; server enforces `isFree=false` (Members-Only). | 4.96s | **PASS** |
| 24 | `test_sel_24_member_my_tips_create_edit_and_delete_lifecycle` | Member completes full Create → Edit → Delete lifecycle on the My Tips tab in `/my-recipes`. | 4.87s | **PASS** |
| 25 | `test_sel_25_anti_idor_blocks_member_from_editing_or_deleting_other_author_recipe` | Anti-IDOR blocks Members from editing or deleting another author's recipe (HTTP 403). | 1.65s | **PASS** |
| 26 | `test_sel_26_admin_provisions_chef_account_and_chef_enjoys_complimentary_studio_and_vip_access` | Admin provisions a `CHEF` account on `/admin?tab=members`; Chef accesses `/chef` and VIP recipes without paying. | 8.14s | **PASS** |
| 27 | `test_sel_27_member_profile_edit_persists_to_sql_and_enforces_readonly_identity_fields` | Profile Full Name & Phone updates persist to SQL Server across reload; Username & Email stay read-only. | 3.71s | **PASS** |
| 28 | `test_sel_28_profile_security_password_change_rejects_wrong_current_and_rotates_credentials` | Security tab rejects wrong current password, updates password, invalidates old password, and logs in with the new one. | 7.43s | **PASS** |
| 29 | `test_sel_29_subscription_renewal_modal_extends_membership_end_date_via_billing_and_payment` | Renewing MONTHLY (`$10`) via 'Renew or Upgrade Pass' modal extends membership EndDate by ~30 days. | 3.86s | **PASS** |
| 30 | `test_sel_30_member_blocked_with_403_on_admin_console_and_admin_endpoints` | Regular `MEMBER` attempting `/admin` or Admin APIs receives strict HTTP 403 Forbidden. | 1.93s | **PASS** |
| 31 | `test_sel_31_contests_directory_search_filter_empty_state_and_reset` | `/contests` loads live contests from ContestService, shows EmptyState for unmatched search, and resets filters. | 1.52s | **PASS** |
| 32 | `test_sel_32_contest_guest_entry_submission_guest_vote_and_duplicate_vote_rejection` | Guest submits an entry on `/contests/:id`, votes via Confirm Guest Vote modal, and is blocked from duplicate voting. | 4.63s | **PASS** |
| 33 | `test_sel_33_contest_authenticated_member_entry_one_click_vote_and_sort_toggle` | Authenticated Member submits an entry bound to identity, casts a 1-click vote, and toggles sort order. | 4.03s | **PASS** |
| 34 | `test_sel_34_announcements_category_filters_and_hash_citation_certificate_modal` | `/announcements` filters Hall of Fame Winners / Official Bulletins and opens certificate modal via `#dispatch-<id>`. | 2.65s | **PASS** |
| 35 | `test_sel_35_authenticated_member_website_feedback_binds_member_identity_to_community_db` | Authenticated Member feedback on `/feedback` auto-binds account identity without re-entering Name/Email. | 2.52s | **PASS** |
| 36 | `test_sel_36_admin_login_redirects_to_executive_console_and_verifies_10_90_revenue_ledger` | Admin login redirects to `/admin` and verifies the live 10% Platform / 90% Chef revenue ledger. | 1.94s | **PASS** |
| 37 | `test_sel_37_admin_all_8_tabs_switch_and_fetch_live_paginated_microservice_data` | Admin switches cleanly across all 8 tabs on `/admin` with zero JS or HTTP 5xx errors. | 7.58s | **PASS** |
| 38 | `test_sel_38_admin_recipes_tab_create_toggle_tier_and_delete_master_recipe` | Admin creates a Master Recipe on `/admin?tab=recipes`, toggles Free/Members-Only tier, and deletes the test record. | 4.96s | **PASS** |
| 39 | `test_sel_39_admin_tips_tab_create_preview_and_delete_culinary_tip` | Admin creates a Culinary Tip on `/admin?tab=tips`, opens View Dossier modal, and deletes the test record. | 4.47s | **PASS** |
| 40 | `test_sel_40_admin_launches_contest_crowns_winner_and_publishes_official_winner_announcement` | Full contest lifecycle: Admin creates contest → entry submitted → Admin selects winner & publishes official announcement. | 7.17s | **PASS** |
| 41 | `test_sel_41_admin_announcements_tab_publish_general_bulletin_read_and_delete` | Admin publishes a general bulletin on `/admin?tab=announcements`, previews it, and deletes the test record. | 4.41s | **PASS** |
| 42 | `test_sel_42_admin_broadcast_notification_delivers_to_member_concierge_bell_and_marks_all_read` | Admin broadcasts notification → Member sees unread Bell badge, reads in Concierge drawer, and marks all read. | 5.40s | **PASS** |
| 43 | `test_sel_43_responsive_360_768_1280_across_public_and_auth_routes_zero_horizontal_overflow` | Chrome verification at `360px`, `768px`, and `1280px` confirms zero horizontal overflow across core pages. | 14.21s | **PASS** |
| 44 | `test_sel_44_wcag_accessibility_alt_attributes_landmarks_skip_link_and_escape_modal_close` | WCAG 2.1 AA check: 100% images carry `alt`, `<nav>`/`<main>` landmarks, Skip Link on Tab, `Escape` closes modals. | 3.65s | **PASS** |
| 45 | `test_sel_45_media_upload_ticket_auth_guard_and_cloudinary_readiness_truth` | MediaService security & readiness check (`/api/media/upload-ticket`): blocks Guest `401` and checks Cloudinary status. | 2.30s | **PASS** |
| 46 | `test_sel_46_yarp_gateway_strips_forged_identity_headers_and_blocks_privilege_escalation` | YARP Gateway strips forged external `X-User-Id` / `X-User-Role=ADMIN` headers and blocks escalation (`401`/`403`). | 0.02s | **PASS** |
| 47 | `test_sel_47_signalr_realtime_contest_and_notification_hubs_websocket_truth` | Verify live WebSocket SignalR hubs (`/hub/contests` & `/hub/notifications`) through Edge Proxy → YARP → NotificationService. | 1.85s | **PASS** |
| 48 | `test_sel_48_browser_navigation_performance_budget_and_api_pagination_clamp` | Verify Chrome navigation performance (`DOM Interactive <= 2500ms`) and server pagination clamp (`pageSize=500 -> <= 50`). | 0.81s | **PASS** |
| 49 | `test_sel_49_transactional_outbox_amqp_pubsub_delivers_recipe_and_feedback_events_across_microservices` | Live Outbox & Fanout Pub/Sub over TCP AMQP 0-9-1 (`:5672`) + Redis (`:6379`): (1) CatalogService recipe publish → `CatalogOutboxPublisher` → `RabbitMqNotificationWorker` creates Member notification; (2) CommunityService 5-star review → `feedback.submitted` syncs across Catalog & Notification. | 3.70s | **PASS** |

## 5. Production Bugs Discovered & Resolved

| ID | Affected File(s) | Root Cause Description | Fix & Verification |
|---|---|---|---|
| `BUG-01` | `frontend/src/pages/member/ProfilePage.jsx` | Missing `confirmNewPassword` caused password change requests to fail with `HTTP 400` (`[Compare("NewPassword")]`). | Added `confirmNewPassword` input & client validation; Live Selenium PASS. |
| `BUG-02` | `AdminDashboardPage.jsx`, `AdminRecipeModal.jsx`, `AdminTipModal.jsx` | Default `categoryId=""` (`selectedIndex=-1`) triggered HTML5 `valueMissing`, blocking Save button. | Initialized valid default option & synced modal state; Admin CRUD PASS. |
| `BUG-03` | `frontend/src/pages/public/announcements/announcements.css` | `.ann-modal-backdrop` `align-items: center` pushed the `Close [Esc]` button to negative Y (`-174px`). | Switched to viewport-safe alignment; verified across `360px..1440px`. |
| `BUG-04` | `frontend/src/pages/auth/LoginPage.jsx` | `useEffect` overwrote `returnLocation`, dropping query parameters such as `?tab=members`. | Preserved `pathname + search + hash` post-login; Verified PASS. |
| `BUG-05` | `services/notification/Messaging/RabbitMqNotificationWorker.cs` | Worker ignored `RabbitMQ:Enabled=false`, causing continuous retry errors when broker was disabled. | Added explicit configuration guard before opening AMQP connection; Verified PASS. |
| `BUG-06` | `RedisCatalogCache.cs`, `RedisVoteGuard.cs`, `gateway/Program.cs`, `LoopbackSafeSocketsHttpHandler.cs` | Short-lived TCP sockets caused SYN backlog & Windows Hyper-V excluded port `10013` (`WSAEACCES`). | Persistent `TcpClient`, `350ms` timeout + `5s` CB, safe port retry; Verified PASS. |
| `ADM-04` | `ProtectedRoute.jsx` / `Navbar` | Regular `MEMBER` navigating to `/admin` redirected to Home and saw Admin menu instead of `403`. | Enforced `403 Forbidden` page and hid Admin menu for non-ADMIN roles; Verified PASS. |

## 6. Attached Video Evidence (`report/videos/`)

- **Videos & Subtitles Folder:** [`videos/`](videos/)
- **Full Selenium 4 Video (MP4 H.264, burned-in EN subs):** [`videos/jamesthew-full-automation-12509-tests.mp4`](videos/jamesthew-full-automation-12509-tests.mp4) (`36.47 MB`, `1440×960`, `160.8s`, `1,608` frames, `66` subtitle cues: [`.srt`](videos/jamesthew-full-automation-12509-tests.en.srt) / [`.vtt`](videos/jamesthew-full-automation-12509-tests.en.vtt))
- **Full Core Features Demo (WebM VP9 HD):** [`videos/JamesThew-Core-Features-Full-Demo-EN-Sub.webm`](videos/JamesThew-Core-Features-Full-Demo-EN-Sub.webm) (`13.85 MB`, `1600×900`, `06:48`, `52` subtitle cues: [`.srt`](videos/JamesThew-Core-Features-Full-Demo-EN.srt) / [`.vtt`](videos/JamesThew-Core-Features-Full-Demo-EN.vtt))
