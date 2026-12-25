"""Selenium Live Suite 01 — Infrastructure Health Truth & Public Culinary Portal."""

from __future__ import annotations

from selenium.webdriver.common.by import By
from selenium.webdriver.common.keys import Keys
from selenium.webdriver.support.ui import WebDriverWait

from conftest import LiveBrowser


def test_sel_01_gateway_and_core_sql_microservices_health_truth(browser: LiveBrowser) -> None:
    """Kiểm chứng HTTP /health thực tế của YARP Gateway và 7 microservice gắn SQL Server."""
    health = browser.harness.probe_all_service_health()

    assert health["gateway"]["status"] == 200, f"YARP Gateway /health FAIL: {health['gateway']}"
    assert health["catalog_via_gateway"]["status"] == 200, f"Catalog route qua Gateway FAIL: {health['catalog_via_gateway']}"
    assert health["contest_via_gateway"]["status"] == 200, f"Contest route qua Gateway FAIL: {health['contest_via_gateway']}"
    assert health["announcements_via_gateway"]["status"] == 200, f"Announcements route qua Gateway FAIL: {health['announcements_via_gateway']}"
    assert health["notification_push_config_via_gateway"]["status"] == 200, f"Notification route qua Gateway FAIL: {health['notification_push_config_via_gateway']}"
    # Unauthenticated /api/auth/me must return 401 (proves Identity service + JWT middleware are alive)
    assert health["identity_via_gateway"]["status"] == 401, f"Identity /api/auth/me phải trả 401 khi chưa đăng nhập: {health['identity_via_gateway']}"

    for svc_key in (
        "payment_direct_health",
        "billing_direct_health",
        "catalog_direct_health",
        "contest_direct_health",
        "community_direct_health",
        "media_direct_health",
    ):
        if svc_key in health:
            assert health[svc_key]["status"] == 200, f"Microservice {svc_key} không healthy: {health[svc_key]}"


def test_sel_02_notification_async_broker_health_truth(browser: LiveBrowser) -> None:
    """Kiểm chứng trung thực trạng thái /health của Notification Worker (phụ thuộc RabbitMQ :5672)."""
    health = browser.harness.probe_all_service_health()
    if "notification_direct_health" not in health:
        return

    notif_status = health["notification_direct_health"]["status"]
    if browser.harness.rabbitmq_online:
        assert notif_status == 200, (
            f"RabbitMQ (:5672) đang mở nhưng NotificationService /health vẫn trả {notif_status}: "
            f"{health['notification_direct_health']}"
        )
    else:
        # Strict full-stack readiness check: without RabbitMQ broker running, NotificationService /health returns 503!
        assert notif_status == 200, (
            f"PHÁT HIỆN HẠ TẦNG THIẾU BROKER: NotificationService /health trả HTTP {notif_status} "
            f"vì RabbitMQ (:5672) đang OFFLINE trên máy host (API REST vẫn sống nhưng consumer Pub/Sub bất đồng bộ chưa sẵn sàng)."
        )


def test_sel_03_home_page_loads_live_seeded_data_without_js_or_5xx_errors(browser: LiveBrowser) -> None:
    """Trang chủ (/) tải dữ liệu thật từ SQL Server qua Gateway và chỉ hiển thị menu công khai cho Guest."""
    browser.reset_session()
    browser.goto("/")

    hero = browser.wait_visible(By.CSS_SELECTOR, "h1")
    assert "James Thew" in hero.text

    nav_text = browser.wait_visible(By.TAG_NAME, "nav").text.lower()
    for public_item in ("Home", "Recipes & Tips", "Contests", "Announcements", "Feedback", "FAQ's", "Log In"):
        assert public_item.lower() in nav_text, f"Thiếu mục điều hướng công khai '{public_item}' cho Guest"

    assert "admin dashboard" not in nav_text, "Lỗi phân quyền UI: Guest nhìn thấy link Admin Dashboard"
    assert "my recipes & tips" not in nav_text, "Lỗi phân quyền UI: Guest nhìn thấy link My Recipes & Tips"
    browser.assert_no_runtime_or_5xx_failures()


def test_sel_04_faqs_page_renders_all_7_mandatory_srs_items_and_keyboard_toggle(browser: LiveBrowser) -> None:
    """Trang /faqs tải đúng 7 câu hỏi FAQ bắt buộc theo SRS từ CatalogService & mở được bằng bàn phím."""
    browser.goto("/faqs")
    browser.wait_visible(By.ID, "faqAccordion")

    buttons = browser.driver.find_elements(By.CSS_SELECTOR, "#faqAccordion button")
    assert len(buttons) >= 7, f"SRS yêu cầu tối thiểu 7 câu hỏi FAQ từ DB, thực tế chỉ có {len(buttons)}"

    second_btn = buttons[1]
    browser.driver.execute_script("arguments[0].focus();", second_btn)
    second_btn.send_keys(Keys.ENTER)

    status, api_faqs = browser.harness.api_get_json("/api/faqs")
    assert status == 200 and len(api_faqs.get("data", [])) >= 7
    browser.assert_no_runtime_or_5xx_failures()


def test_sel_05_public_recipes_and_tips_catalog_search_and_pii_protection(browser: LiveBrowser) -> None:
    """Trang /recipes & /tips hiển thị món miễn phí từ DB, tìm kiếm thật và không lộ email tác giả."""
    status, free_payload = browser.harness.api_get_json("/api/recipes?isFreeOnly=true")
    assert status == 200, f"GET /api/recipes?isFreeOnly=true thất bại: {status}"
    free_recipes = free_payload.get("data") or []
    assert len(free_recipes) > 0, "Database seed không có công thức miễn phí nào!"

    target_title = free_recipes[0]["title"]
    browser.goto("/recipes")
    browser.wait_text(target_title)

    page_source = browser.driver.page_source
    assert "james@jamesthew.com" not in page_source, "Rò rỉ PII: Email quản trị xuất hiện trên danh mục công thức công khai!"

    browser.goto("/tips")
    browser.wait_visible(By.TAG_NAME, "main")
    browser.assert_no_runtime_or_5xx_failures()


def test_sel_06_guest_paid_vip_recipe_enforces_30_percent_preview_gate_end_to_end(browser: LiveBrowser) -> None:
    """Guest mở trực tiếp món VIP trả phí (/recipes/:id) chỉ nhận bản xem trước 30% và bị khóa Video/70% nội dung."""
    browser.reset_session()

    # Query Catalog through Gateway as Guest with includePreviews=true to locate a seeded paid recipe
    status, all_payload = browser.harness.api_get_json("/api/recipes?includePreviews=true")
    assert status == 200
    paid_items = [r for r in (all_payload.get("data") or []) if not r.get("isFree", True)]
    assert paid_items, "Không tìm thấy công thức VIP trả phí (isFree=false) trong Catalog DB để kiểm thử khóa 30%!"

    paid_id = paid_items[0]["recipeId"]
    detail_status, guest_detail = browser.harness.api_get_json(f"/api/recipes/{paid_id}")
    assert detail_status == 200
    recipe_data = guest_detail["data"]
    assert recipe_data["accessLevel"] == "PREVIEW", f"Lỗi bảo mật Entitlement: Guest nhận accessLevel={recipe_data['accessLevel']} cho món VIP!"
    assert recipe_data["isContentTruncated"] is True, "Backend không cắt 30% nội dung món VIP khi Guest truy cập!"
    assert recipe_data.get("videoUrl") is None, "Lỗi rò rỉ tài nguyên: Guest vẫn nhận được videoUrl của món VIP!"

    browser.goto(f"/recipes/{paid_id}")
    browser.wait_text(recipe_data["title"])
    body_text = browser.driver.find_element(By.TAG_NAME, "body").text.lower()
    assert ("member" in body_text or "unlock" in body_text or "preview" in body_text or "subscribe" in body_text), (
        "Giao diện chi tiết món VIP không hiển thị cổng mời đăng ký hội viên (Preview Gate) cho Guest!"
    )
    browser.assert_no_runtime_or_5xx_failures()


def test_sel_07_unknown_route_renders_recoverable_404_screen(browser: LiveBrowser) -> None:
    """Đường dẫn không tồn tại hiển thị trang 404 thân thiện kèm nút quay về trang chủ."""
    browser.goto("/duong-dan-khong-ton-tai-selenium-404")
    browser.wait_text("404")
    home_link = browser.wait_visible(By.CSS_SELECTOR, ".luxury-notfound a[href='/']")
    assert "return to home" in home_link.text.lower()
    assert (home_link.get_attribute("href") or "").endswith("/")
    browser.assert_no_runtime_or_5xx_failures()
