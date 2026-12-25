"""Selenium Live Suite 08 — Non-Functional Requirements: Responsive, WCAG A11y, Media, Gateway Anti-Spoof, SignalR, & Perf."""

from __future__ import annotations

import time

from selenium.webdriver.common.by import By
from selenium.webdriver.common.keys import Keys
from selenium.webdriver.support.ui import WebDriverWait

from auth_helpers import login_as_demo_member
from conftest import LiveBrowser
from stack_harness import ADMIN_EMAIL, ADMIN_PASSWORD


def test_sel_43_responsive_360_768_1280_across_public_and_auth_routes_zero_horizontal_overflow(
    browser: LiveBrowser,
) -> None:
    """Kiểm tra thực tế trên Chrome ở 360px, 768px, 1280px không tràn giao diện ngang trên các trang cốt lõi."""
    browser.reset_session()
    try:
        for width, height in ((360, 800), (768, 1024), (1280, 900)):
            browser.set_viewport(width, height)
            for route in ("/", "/login", "/register", "/recipes", "/contests", "/announcements", "/faqs"):
                browser.goto(route)
                browser.wait_visible(By.TAG_NAME, "main")
                overflow = browser.driver.execute_script(
                    "return document.documentElement.scrollWidth - document.documentElement.clientWidth;"
                )
                assert int(overflow) <= 1, (
                    f"Lỗi tràn ngang ({overflow}px) tại route '{route}' ở kích thước màn hình {width}x{height}!"
                )
        browser.assert_no_runtime_or_5xx_failures()
    finally:
        browser.set_viewport(1440, 900)


def test_sel_44_wcag_accessibility_alt_attributes_landmarks_skip_link_and_escape_modal_close(
    browser: LiveBrowser,
) -> None:
    """Kiểm chứng WCAG 2.1 AA: 100% ảnh có alt, đủ landmark <nav>/<main>, phím Tab vào Skip Link và phím Escape đóng Modal."""
    browser.reset_session()
    browser.goto("/")
    browser.wait_visible(By.TAG_NAME, "main")
    browser.wait_visible(By.TAG_NAME, "nav")

    missing_alt = browser.driver.execute_script(
        "return Array.from(document.querySelectorAll('img')).filter(img => !img.hasAttribute('alt')).length;"
    )
    assert int(missing_alt) == 0, f"Vi phạm WCAG: Có {missing_alt} thẻ <img> thiếu thuộc tính alt!"

    body = browser.driver.find_element(By.TAG_NAME, "body")
    body.send_keys(Keys.TAB)
    active_text = browser.driver.execute_script("return document.activeElement?.textContent?.trim() || '';")
    assert "Skip" in active_text, f"Phím Tab đầu tiên không focus vào Skip Link (thực tế: '{active_text}')"

    # Escape key must close open modal on /my-recipes when sent to focused dialog element
    login_as_demo_member(browser)
    browser.goto("/my-recipes")
    browser.wait_visible(By.CSS_SELECTOR, "table", timeout=15.0)
    add_btn = browser.wait_clickable(
        By.XPATH,
        "//button[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'add new recipe')]",
    )
    browser.safe_click(add_btn)
    browser.wait_visible(By.CSS_SELECTOR, "[aria-labelledby='my-recipe-dialog-title']")

    browser.driver.switch_to.active_element.send_keys(Keys.ESCAPE)
    WebDriverWait(browser.driver, 10.0).until(
        lambda d: len(d.find_elements(By.CSS_SELECTOR, "[aria-labelledby='my-recipe-dialog-title']")) == 0
    )
    browser.assert_no_runtime_or_5xx_failures()


def test_sel_45_media_upload_ticket_auth_guard_and_cloudinary_readiness_truth(browser: LiveBrowser) -> None:
    """Kiểm chứng bảo mật & trạng thái thật của MediaService (/api/media/upload-ticket): chặn Guest 401 và kiểm tra Cloudinary thật cho Member."""
    ticket_req = {
        "fileName": "atelier-dish.jpg",
        "contentType": "image/jpeg",
        "size": 24576,
        "kind": "image",
    }

    # 1. Guest without JWT MUST be blocked with HTTP 401
    unauth_status, _ = browser.harness.api_request_json(
        "POST",
        "/api/media/upload-ticket",
        body=ticket_req,
    )
    assert unauth_status == 401, f"LỖ HỔNG BẢO MẬT MEDIA: Guest gọi /api/media/upload-ticket nhận HTTP {unauth_status} thay vì 401!"

    # 2. Authenticated Member requests real signed Cloudinary upload ticket
    member_jwt = login_as_demo_member(browser)
    auth_status, ticket_body = browser.harness.api_request_json(
        "POST",
        "/api/media/upload-ticket",
        body=ticket_req,
        token=member_jwt,
    )
    assert auth_status == 200, (
        f"PHÁT HIỆN THIẾU CẤU HÌNH CLOUDINARY TRÊN MEDIA SERVICE: POST /api/media/upload-ticket trả HTTP {auth_status} "
        f"thay vì 200 OK (Cloudinary:CloudName/ApiKey/ApiSecret chưa được cấu hình trên máy chạy): {ticket_body}"
    )


def test_sel_46_yarp_gateway_strips_forged_identity_headers_and_blocks_privilege_escalation(
    browser: LiveBrowser,
) -> None:
    """Bảo mật Gateway (YARP): Header giả mạo X-User-Id / X-User-Role=ADMIN từ bên ngoài bị tước bỏ và chặn cứng 401/403."""
    forged_headers = {
        "X-User-Id": "1",
        "X-User-Role": "ADMIN",
        "X-User-Email": "james@jamesthew.com",
        "X-Subscription-Active": "true",
    }

    # 1. Unauthenticated caller forging X-User-Role: ADMIN to Admin API MUST get 401
    adm_status, _ = browser.harness.api_request_json(
        "GET",
        "/api/users/admin?page=1&pageSize=5",
        extra_headers=forged_headers,
    )
    assert adm_status == 401, f"LỖ HỔNG LEO THANG ĐẶC QUYỀN GATEWAY: Forged X-User-Role=ADMIN vượt qua Gateway với HTTP {adm_status}!"

    # 2. Unauthenticated caller forging X-Subscription-Active: true on VIP recipe MUST still only receive PREVIEW
    _, all_payload = browser.harness.api_get_json("/api/recipes?includePreviews=true")
    paid_recipe = next(r for r in (all_payload.get("data") or []) if not r.get("isFree", True))
    vip_status, vip_resp = browser.harness.api_request_json(
        "GET",
        f"/api/recipes/{paid_recipe['recipeId']}",
        extra_headers=forged_headers,
    )
    assert vip_status == 200
    assert vip_resp["data"]["accessLevel"] == "PREVIEW", (
        "LỖ HỔNG GATEWAY HEADER SPOOFING: Guest giả mạo header X-Subscription-Active=true mở khóa được 100% món VIP!"
    )


def test_sel_47_signalr_realtime_contest_and_notification_hubs_websocket_truth(browser: LiveBrowser) -> None:
    """Kiểm chứng trung thực kết nối WebSocket SignalR (/hub/contests & /hub/notifications) xuyên qua Edge Proxy -> YARP Gateway -> NotificationService."""
    member_jwt = login_as_demo_member(browser)
    browser.goto("/contests")
    browser.wait_visible(By.TAG_NAME, "main")

    ws_probe_script = """
    const hubPath = arguments[0];
    const bearer = arguments[1];
    const done = arguments[arguments.length - 1];
    const tryOnce = () => new Promise(async (resolve) => {
      let opened = false;
      try {
        const headers = bearer ? { 'Authorization': 'Bearer ' + bearer } : {};
        const negUrl = bearer
          ? `${hubPath}/negotiate?negotiateVersion=1&access_token=${encodeURIComponent(bearer)}`
          : `${hubPath}/negotiate?negotiateVersion=1`;
        const negResp = await fetch(negUrl, { method: 'POST', headers });
        if (!negResp.ok) {
          return resolve({ ok: false, retryable: false, hubPath, stage: 'negotiate', status: negResp.status });
        }
        const negJson = await negResp.json();
        const connToken = encodeURIComponent(negJson.connectionToken || negJson.connectionId || '');
        const wsProto = window.location.protocol === 'https:' ? 'wss:' : 'ws:';
        const authQuery = bearer ? `&access_token=${encodeURIComponent(bearer)}` : '';
        const wsUrl = `${wsProto}//${window.location.host}${hubPath}?id=${connToken}${authQuery}`;
        const ws = new WebSocket(wsUrl);
        const timer = setTimeout(() => {
          try { ws.close(); } catch {}
          resolve({ ok: false, retryable: false, hubPath, stage: 'websocket-timeout' });
        }, 6000);
        ws.onopen = () => {
          opened = true;
          ws.send(JSON.stringify({ protocol: 'json', version: 1 }) + '\\x1e');
        };
        ws.onmessage = (ev) => {
          clearTimeout(timer);
          ws.close();
          resolve({ ok: true, retryable: false, hubPath, stage: 'connected', handshakeReply: String(ev.data).slice(0, 80) });
        };
        ws.onerror = () => {
          clearTimeout(timer);
          resolve({ ok: false, retryable: !opened, hubPath, stage: 'websocket-error' });
        };
      } catch (err) {
        resolve({ ok: false, retryable: true, hubPath, stage: 'exception', error: String(err) });
      }
    });
    (async () => {
      let last = { ok: false, hubPath, stage: 'not-run' };
      for (let attempt = 0; attempt < 12; attempt++) {
        last = await tryOnce();
        if (last.ok || !last.retryable) break;
      }
      done(last);
    })();
    """

    contest_hub = browser.driver.execute_async_script(ws_probe_script, "/hub/contests", "")
    assert contest_hub.get("ok") is True, f"SignalR /hub/contests thất bại: {contest_hub}"

    notif_hub = browser.driver.execute_async_script(ws_probe_script, "/hub/notifications", member_jwt)
    assert notif_hub.get("ok") is True, f"SignalR /hub/notifications (có JWT) thất bại: {notif_hub}"


def test_sel_48_browser_navigation_performance_budget_and_api_pagination_clamp(browser: LiveBrowser) -> None:
    """Kiểm chứng hiệu năng tải trang thực tế trên Chrome (DOM Interactive <= 2500ms) và chống DoS phân trang (pageSize=500 bị kẹp <= 50)."""
    browser.reset_session()
    browser.goto("/")
    browser.wait_visible(By.TAG_NAME, "h1")

    perf = browser.driver.execute_script(
        """
        const nav = performance.getEntriesByType('navigation')[0];
        if (!nav) return { domInteractiveMs: 0, loadMs: 0 };
        return {
          domInteractiveMs: Math.round(nav.domInteractive),
          loadMs: Math.round(nav.loadEventEnd || nav.duration || 0)
        };
        """
    )
    assert int(perf["domInteractiveMs"]) <= 2500, (
        f"Vi phạm ngân sách hiệu năng Frontend: DOM Interactive mất {perf['domInteractiveMs']}ms (vượt ngưỡng 2500ms)!"
    )

    # Anti-DoS pagination clamp check on live Catalog paged endpoint
    admin_check_status, paged_resp = browser.harness.api_get_json("/api/recipes/paged?page=1&pageSize=500")
    if admin_check_status == 200 and isinstance(paged_resp.get("data"), dict):
        items = paged_resp["data"].get("items") or []
        assert len(items) <= 50, f"LỖ HỔNG CHỐNG DoS PHÂN TRANG: pageSize=500 trả về tới {len(items)} bản ghi (> 50)!"

    browser.assert_no_runtime_or_5xx_failures()


def test_sel_49_transactional_outbox_amqp_pubsub_delivers_recipe_and_feedback_events_across_microservices(
    browser: LiveBrowser,
) -> None:
    """Kiểm chứng Outbox & Fanout Pub/Sub thật qua TCP AMQP 0-9-1 (:5672) + Redis (:6379):
    1. Admin đăng món mới trên CatalogService (:5003) -> CatalogOutboxPublisher (Confirm.Select) + Fanout
       bắn event qua AMQP :5672 -> RabbitMqNotificationWorker (:5007) tự động tạo thông báo cho Hội viên trên Chrome Bell.
    2. Hội viên gửi đánh giá 5 sao trên CommunityService (:5008) -> CommunityOutboxPublisher bắn `feedback.submitted`
       qua AMQP :5672 -> CatalogSyncConsumerWorker & NotificationService đồng bộ xuyên service.
    """
    assert browser.harness.rabbitmq_online is True, "AMQP Broker (:5672) phải đang chạy sống để kiểm chứng Outbox Pub/Sub!"
    assert browser.harness.redis_online is True, "RESP Redis (:6379) phải đang chạy sống để kiểm chứng Cache & VoteGuard!"

    # Authenticate Admin via Gateway API to obtain JWT
    adm_code, adm_login = browser.harness.api_request_json(
        "POST",
        "/api/auth/login",
        body={"emailOrUsername": ADMIN_EMAIL, "password": ADMIN_PASSWORD},
    )
    assert adm_code == 200, f"Admin login failed ({adm_code}): {adm_login}"
    admin_jwt = adm_login["data"]["token"]

    uniq = str(int(time.time() * 1000))[-6:]
    recipe_title = f"Outbox Truffle Risotto {uniq}"
    create_code, create_resp = browser.harness.api_request_json(
        "POST",
        "/api/recipes",
        body={
            "title": recipe_title,
            "categoryId": 1,
            "ingredients": "- 250g Carnaroli rice\n- 30g Alba black truffle\n- 60g Parmigiano Reggiano",
            "cookingProcedure": "1. Toast rice in dry pan.\n2. Ladle hot stock gradually.\n3. Mantecare with butter & shaved truffle.",
            "imageUrl": "",
            "isFree": False,
        },
        token=admin_jwt,
    )
    assert create_code in (200, 201), f"Tạo món mới trên CatalogService thất bại ({create_code}): {create_resp}"
    created_recipe_id = int(create_resp["data"]["recipeId"])

    try:
        # Log in as Demo Member on real Chrome & wait for Outbox -> AMQP :5672 -> NotificationService delivery!
        member_jwt = login_as_demo_member(browser)
        delivered = False
        deadline = time.time() + 18.0
        while time.time() < deadline:
            n_code, n_payload = browser.harness.api_get_json("/api/notifications?page=1&pageSize=25", token=member_jwt)
            raw_data = (n_payload or {}).get("data")
            items = raw_data if isinstance(raw_data, list) else ((raw_data or {}).get("items") or [])
            if n_code == 200 and any(recipe_title in (it.get("title", "") + " " + it.get("message", "")) for it in items):
                delivered = True
                break
            time.sleep(0.4)

        assert delivered, (
            f"LỖI OUTBOX -> AMQP :5672 -> NOTIFICATION WORKER: Sau 18s vẫn chưa nhận được thông báo món mới '{recipe_title}'!"
        )

        # Reload page in Chrome so Concierge Bell reflects live unread notifications & verify title inside the Drawer!
        browser.goto("/")
        bell_btn = browser.wait_clickable(By.CSS_SELECTOR, "button[aria-label='Notifications']", timeout=15.0)
        browser.safe_click(bell_btn)
        drawer = browser.wait_visible(By.CSS_SELECTOR, "[aria-label='Notifications concierge panel']", timeout=15.0)
        WebDriverWait(browser.driver, 10.0).until(lambda _: recipe_title in drawer.text)

        # Now post a 5-star review via Chrome UI on /recipes/{id} -> CommunityService Outbox `feedback.submitted` -> AMQP :5672 -> Admin Notif!
        browser.goto(f"/recipes/{created_recipe_id}")
        browser.wait_text(recipe_title, timeout=15.0)
        browser.safe_click(browser.wait_clickable(By.CSS_SELECTOR, "button[aria-label='5 star']"))
        browser.clear_and_type(
            By.CSS_SELECTOR,
            "textarea[aria-label='Your review or questions']",
            f"Sublime AMQP Outbox aroma #{uniq}!",
        )
        post_btn = browser.wait_clickable(
            By.XPATH,
            "//button[@type='submit' and contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'post feedback')]",
        )
        browser.safe_click(post_btn)
        browser.wait_text("Thank you! Your feedback has been posted.", timeout=15.0)

        fb_notif_delivered = False
        fb_deadline = time.time() + 18.0
        while time.time() < fb_deadline:
            an_code, an_payload = browser.harness.api_get_json("/api/notifications?page=1&pageSize=25", token=admin_jwt)
            a_raw = (an_payload or {}).get("data")
            a_items = a_raw if isinstance(a_raw, list) else ((a_raw or {}).get("items") or [])
            if an_code == 200 and any(
                it.get("targetUrl") == f"/recipes/{created_recipe_id}"
                and "New recipe review received" in (it.get("title") or "")
                for it in a_items
            ):
                fb_notif_delivered = True
                break
            time.sleep(0.4)

        assert fb_notif_delivered, (
            f"LỖI COMMUNITY OUTBOX -> AMQP :5672: Sau 18s Admin chưa nhận được thông báo `feedback.submitted` cho '{recipe_title}'!"
        )
        browser.assert_no_runtime_or_5xx_failures()
    finally:
        browser.harness.api_request_json("DELETE", f"/api/recipes/{created_recipe_id}", token=admin_jwt)
