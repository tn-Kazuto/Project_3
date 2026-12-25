"""Authoritative English explanatory subtitles for the 12,509-scenario Live Selenium Video."""

from __future__ import annotations

OPENING_SUBTITLE = (
    "Welcome to the live full-stack Selenium 4 verification of Chef James Thew Culinary Atelier — "
    "executing 12,509 real scenarios across 12 live processes with zero mocks."
)

CLOSING_SUBTITLE_PASS = (
    "All 12,509 automated checks passed (100.00%): 49 deep interactive Chrome workflows and all "
    "12,460 CSV Master Register cases across 13 architecture folders verified live with zero defects."
)

PHASE_09_AUDIT_SUBTITLE = (
    "Auditing live Chrome DOM, network telemetry, 360px mobile layout, 200% zoom reflow, CDP Screen-Reader AXTree, "
    "SignalR WebSockets, and 8 Admin tabs before evaluating 3,520 UI, E2E & NFR cases."
)

PHASE_10_AUDIT_SUBTITLE = (
    "Probing live microservice contracts across all 8 .NET 10 services, YARP CORS & anti-spoofing, "
    "Idempotency-Key deduplication, 10%/90% revenue math, PAN masking, and AMQP/Redis brokers."
)

WORKFLOW_SUBTITLES: dict[str, str] = {
    "test_sel_01_gateway_and_core_sql_microservices_health_truth":
        "Test 01/49: Probing live /health endpoints across YARP API Gateway and all 7 SQL Server-backed .NET 10 microservices.",
    "test_sel_02_notification_async_broker_health_truth":
        "Test 02/49: Verifying NotificationService async AMQP 0-9-1 broker readiness as it actively consumes 3 live event queues.",
    "test_sel_03_home_page_loads_live_seeded_data_without_js_or_5xx_errors":
        "Test 03/49: Loading the public Home Portal in Chrome — confirming live SQL seeded dishes, guest navigation, and zero JS or 5xx errors.",
    "test_sel_04_faqs_page_renders_all_7_mandatory_srs_items_and_keyboard_toggle":
        "Test 04/49: Verifying all 7 mandatory SRS FAQ entries load from CatalogService and expand/collapse via keyboard navigation.",
    "test_sel_05_public_recipes_and_tips_catalog_search_and_pii_protection":
        "Test 05/49: Searching public Recipes & Cooking Tips while confirming author email PII is never leaked in public HTML or JSON.",
    "test_sel_06_guest_paid_vip_recipe_enforces_30_percent_preview_gate_end_to_end":
        "Test 06/49: Enforcing the 30% VIP Preview Gate — unauthenticated guests cannot view locked 70% instructions or masterclass videos.",
    "test_sel_07_unknown_route_renders_recoverable_404_screen":
        "Test 07/49: Navigating to a non-existent route renders a friendly 404 recovery screen with one-click navigation home.",
    "test_sel_08_login_password_visibility_toggle_and_client_validation":
        "Test 08/49: Testing accessible Show/Hide Password toggle (aria-label) and client-side credential form validation on /login.",
    "test_sel_09_login_rejects_wrong_password_and_unknown_user_without_issuing_jwt":
        "Test 09/49: Confirming invalid passwords and unknown accounts return HTTP 401 with clear error alerts and issue zero JWTs.",
    "test_sel_10_case_insensitive_username_login_and_clean_logout_revocation":
        "Test 10/49: Signing in with an UPPERCASE username (SOPHIA.LAURENT) and verifying Logout cleanly revokes the browser session.",
    "test_sel_11_protected_route_redirects_guest_to_login_and_returns_to_destination":
        "Test 11/49: Visiting protected /my-recipes as a Guest redirects to /login and automatically returns after authentication.",
    "test_sel_12_silent_401_refresh_token_rotation_recovers_expired_access_jwt":
        "Test 12/49: Simulating an expired Access JWT — Axios silently rotates a fresh JWT via the HttpOnly refreshToken cookie.",
    "test_sel_13_register_plan_toggle_password_match_hint_and_input_preservation":
        "Test 13/49: Switching Monthly ($10) and Annual ($100) membership tiers on /register while verifying live password-match hints.",
    "test_sel_14_register_rejects_duplicate_email_without_charging_or_issuing_jwt":
        "Test 14/49: Attempting registration with an existing member email is blocked upfront before charging any card or issuing a token.",
    "test_sel_15_registration_declined_card_rolls_back_or_blocks_vip_entitlement":
        "Test 15/49: Submitting a declined card (4000...0002) triggers PaymentService rejection and prevents unpaid VIP activation.",
    "test_sel_16_full_paid_registration_saga_unlocks_100_percent_vip_recipe_and_protects_cookie_and_pan":
        "Test 16/49: Full Paid Checkout Saga ($10/mo) across Identity -> Billing -> Payment -> Catalog unlocks 100% VIP recipes & masks card PAN.",
    "test_sel_17_stored_xss_and_sqli_payloads_in_feedback_and_search_are_neutralized":
        "Test 17/49: Injecting <script>/<img onerror> XSS and SQLi (' OR 1=1 --) into feedback & search — confirming complete neutralization.",
    "test_sel_18_recipes_catalog_category_filter_search_empty_state_and_reset":
        "Test 18/49: Filtering /recipes by culinary category, triggering debounced search EmptyState, and resetting all active filters.",
    "test_sel_19_recipe_detail_copy_link_increments_persisted_share_count":
        "Test 19/49: Clicking 'Copy Link' on a recipe detail page persists an incremented share counter in CommunityService SQL storage.",
    "test_sel_20_guest_recipe_5_star_review_updates_rating_and_scrubs_email_pii":
        "Test 20/49: Posting a 5-star guest recipe review updates live rating aggregates while scrubbing the reviewer's private email address.",
    "test_sel_21_member_recipe_review_enforces_https_media_url_and_renders_dish_photo":
        "Test 21/49: Blocking insecure http:// dish image URLs on member reviews and rendering verified https:// culinary photos.",
    "test_sel_22_cooking_tips_guest_preview_gate_vs_paid_member_full_unlock":
        "Test 22/49: Comparing Cooking Tips access — Guests hit the Members-Only Preview Gate while Paid Subscribers unlock full video techniques.",
    "test_sel_23_member_my_recipes_create_edit_delete_and_forced_members_only_tier":
        "Test 23/49: Executing full Member Recipe CRUD (Create -> Edit -> Delete) on /my-recipes while enforcing Members-Only access tier.",
    "test_sel_24_member_my_tips_create_edit_and_delete_lifecycle":
        "Test 24/49: Executing full Member Culinary Tip CRUD (Create -> Update -> Delete) inside the personal /my-recipes studio.",
    "test_sel_25_anti_idor_blocks_member_from_editing_or_deleting_other_author_recipe":
        "Test 25/49: Anti-IDOR security check — blocking a Member with HTTP 403 when attempting to modify or delete Chef James Thew's recipes.",
    "test_sel_26_admin_provisions_chef_account_and_chef_enjoys_complimentary_studio_and_vip_access":
        "Test 26/49: Admin provisions a CHEF role account -> Chef logs into /chef studio, publishes dishes, and enjoys complimentary VIP access.",
    "test_sel_27_member_profile_edit_persists_to_sql_and_enforces_readonly_identity_fields":
        "Test 27/49: Updating Member full name & phone on /profile persists across reloads while locking immutable Username & Email fields.",
    "test_sel_28_profile_security_password_change_rejects_wrong_current_and_rotates_credentials":
        "Test 28/49: Changing account password on /profile — rejecting wrong current password, rotating credentials, and logging in with new password.",
    "test_sel_29_subscription_renewal_modal_extends_membership_end_date_via_billing_and_payment":
        "Test 29/49: Renewing a Monthly Pass ($10) via the Atelier Subscription modal extends membership expiration by ~30 days.",
    "test_sel_30_member_blocked_with_403_on_admin_console_and_admin_endpoints":
        "Test 30/49: Vertical privilege check — standard MEMBER accounts are strictly blocked (403 Forbidden) from /admin UI and Admin APIs.",
    "test_sel_31_contests_directory_search_filter_empty_state_and_reset":
        "Test 31/49: Filtering live culinary competitions on /contests, verifying empty search recovery, and resetting contest filters.",
    "test_sel_32_contest_guest_entry_submission_guest_vote_and_duplicate_vote_rejection":
        "Test 32/49: Guest submits a contest entry, casts a verified email vote, and is blocked when attempting a duplicate vote.",
    "test_sel_33_contest_authenticated_member_entry_one_click_vote_and_sort_toggle":
        "Test 33/49: Logged-in Member submits an auto-bound contest entry, casts a one-click vote, and toggles leaderboard sorting.",
    "test_sel_34_announcements_category_filters_and_hash_citation_certificate_modal":
        "Test 34/49: Filtering /announcements Hall of Fame Winners and opening the deep-linked #dispatch Winner Citation Certificate modal.",
    "test_sel_35_authenticated_member_website_feedback_binds_member_identity_to_community_db":
        "Test 35/49: Submitting site feedback on /feedback as an authenticated Member automatically binds verified account identity.",
    "test_sel_36_admin_login_redirects_to_executive_console_and_verifies_10_90_revenue_ledger":
        "Test 36/49: Admin signs into the Executive Console and audits the 10% Platform Commission / 90% Chef Payout revenue split.",
    "test_sel_37_admin_all_8_tabs_switch_and_fetch_live_paginated_microservice_data":
        "Test 37/49: Navigating across all 8 Executive Dashboard tabs (Overview, Recipes, Tips, Contests, Announcements, Push, Feedback, Members).",
    "test_sel_38_admin_recipes_tab_create_toggle_tier_and_delete_master_recipe":
        "Test 38/49: Admin creates a Master Recipe, toggles Free vs Members-Only access tier live, and deletes the test record.",
    "test_sel_39_admin_tips_tab_create_preview_and_delete_culinary_tip":
        "Test 39/49: Admin authors a new Culinary Tip, inspects it in the Dossier Preview modal, and removes the temporary tip.",
    "test_sel_40_admin_launches_contest_crowns_winner_and_publishes_official_winner_announcement":
        "Test 40/49: End-to-end Contest Championship — Admin launches a contest, entry arrives, Admin crowns Winner & publishes Hall of Fame citation.",
    "test_sel_41_admin_announcements_tab_publish_general_bulletin_read_and_delete":
        "Test 41/49: Admin publishes an official culinary bulletin on /admin?tab=announcements, previews it, and deletes the test notice.",
    "test_sel_42_admin_broadcast_notification_delivers_to_member_concierge_bell_and_marks_all_read":
        "Test 42/49: Admin broadcasts a live alert -> Member sees the unread badge on the Concierge Bell, reads it, and clicks Mark All as Read.",
    "test_sel_43_responsive_360_768_1280_across_public_and_auth_routes_zero_horizontal_overflow":
        "Test 43/49: Auditing responsive layouts at Mobile (360px), Tablet (768px), and Desktop (1280px) — confirming zero horizontal overflow.",
    "test_sel_44_wcag_accessibility_alt_attributes_landmarks_skip_link_and_escape_modal_close":
        "Test 44/49: Verifying WCAG 2.1 AA compliance — 100% image alt attributes, semantic landmarks, Tab Skip-Link focus, and Escape modal close.",
    "test_sel_45_media_upload_ticket_auth_guard_and_cloudinary_readiness_truth":
        "Test 45/49: Testing MediaService security — blocking unauthenticated uploads (401) and issuing signed Cloudinary tickets for Members (200).",
    "test_sel_46_yarp_gateway_strips_forged_identity_headers_and_blocks_privilege_escalation":
        "Test 46/49: YARP Gateway anti-spoofing — stripping forged X-User-Role=ADMIN and X-Subscription-Active=true headers from external requests.",
    "test_sel_47_signalr_realtime_contest_and_notification_hubs_websocket_truth":
        "Test 47/49: Establishing real WebSocket SignalR handshakes on /hub/contests and authenticated /hub/notifications through YARP Gateway.",
    "test_sel_48_browser_navigation_performance_budget_and_api_pagination_clamp":
        "Test 48/49: Measuring Chrome DOM Interactive speed (<= 2500ms budget) and verifying anti-DoS pagination clamping (pageSize=500 -> <= 50).",
    "test_sel_49_transactional_outbox_amqp_pubsub_delivers_recipe_and_feedback_events_across_microservices":
        "Test 49/49: Live Transactional Outbox & Fanout over TCP AMQP 0-9-1 — Catalog & Community events deliver notifications automatically to Chrome.",
}

DOMAIN_SUBTITLES: dict[str, str] = {
    "UI": "Folder 11-Frontend (2,200 cases): Validating React UI forms, Preview Gates, Profile, Contests, Admin Console, Realtime Bell & WCAG A11y.",
    "E2E": "Folder 12-E2E (1,000 cases): Verifying cross-service user journeys — Paid Checkout Saga, Token Rotation, Content Entitlements & Winner Honors.",
    "NFR": "Folder 13-NFR (320 cases): Confirming OWASP security boundaries, p95 <= 500ms API latency, 200% zoom reflow, AXTree & broker resilience.",
    "ID": "Folder 01-Identity (1,200 cases): Verifying BCrypt auth, JWT + HttpOnly refresh rotation, RBAC 401/403, profile/password & 10%/90% revenue ledger.",
    "BILL": "Folder 02-Billing (900 cases): Validating subscription lifecycle, Idempotency-Key deduplication, X-Service-Key auth & Outbox activation events.",
    "PAY": "Folder 03-Payment (450 cases): Verifying payment gateway charge validation, declined card handling, internal auth & 16-digit PAN privacy masking.",
    "CAT": "Folder 04-Catalog (1,300 cases): Checking recipes, tips, 7 SRS FAQs, 30% Guest Preview truncation, Anti-IDOR, Redis cache & Outbox events.",
    "CON": "Folder 05-Contest (900 cases): Validating contest lifecycle, participant submissions, RedisVoteGuard duplicate-vote prevention & winner citations.",
    "COM": "Folder 06-Community (700 cases): Verifying 5-star ratings, email PII scrubbing, persisted share counts, moderation RBAC & feedback Outbox.",
    "MED": "Folder 07-Media (500 cases): Validating upload-ticket JWT authorization, MIME/size whitelisting, Cloudinary SHA signatures & completion flow.",
    "NOT": "Folder 08-Notification (1,300 cases): Confirming AMQP consumer queues, SignalR WebSockets, FCM device tokens, Admin broadcasts & schedules.",
    "GW": "Folder 09-Gateway (1,240 cases): Verifying YARP route matching across all 8 downstream clusters, CORS preflight & identity header anti-spoofing.",
    "SH": "Folder 10-Shared (450 cases): Validating unified ApiResponse<T> & PagedResult<T> contracts, event serialization & consumer idempotency keys.",
}


def subtitle_for_csv_case(case_id: str) -> str:
    prefix = case_id.split("-")[0]
    return DOMAIN_SUBTITLES.get(prefix, f"Executing 1-to-1 CSV Master Register verification for {case_id}.")
