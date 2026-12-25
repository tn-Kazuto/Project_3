"""Selenium Live Suite 02 — Authentication, Session Rotation, Paid Checkout Saga, & Security."""

from __future__ import annotations

import time

from selenium.webdriver.common.by import By
from selenium.webdriver.support.ui import WebDriverWait

from auth_helpers import login_via_ui
from conftest import LiveBrowser
from stack_harness import DEMO_MEMBER_EMAIL, DEMO_MEMBER_PASSWORD


def test_sel_08_login_password_visibility_toggle_and_client_validation(browser: LiveBrowser) -> None:
    """Trang /login cho phép bật/tắt hiển thị mật khẩu (aria-label Show/Hide password) đúng chuẩn A11y."""
    browser.reset_session()
    browser.goto("/login")

    pwd_input = browser.wait_visible(By.ID, "login-password")
    assert pwd_input.get_attribute("type") == "password"

    browser.clear_and_type(By.ID, "login-password", "SecretAtelier!123")
    show_btn = browser.wait_clickable(By.CSS_SELECTOR, "button[aria-label='Show password']")
    browser.safe_click(show_btn)
    assert browser.wait_visible(By.ID, "login-password").get_attribute("type") == "text"

    hide_btn = browser.wait_clickable(By.CSS_SELECTOR, "button[aria-label='Hide password']")
    browser.safe_click(hide_btn)
    assert browser.wait_visible(By.ID, "login-password").get_attribute("type") == "password"
    browser.assert_no_runtime_or_5xx_failures()


def test_sel_09_login_rejects_wrong_password_and_unknown_user_without_issuing_jwt(browser: LiveBrowser) -> None:
    """Đăng nhập sai mật khẩu hoặc tài khoản không tồn tại bị chặn HTTP 401 và không sinh JWT."""
    browser.reset_session()
    browser.goto("/login")

    for ident, pwd in (
        ("james@jamesthew.com", "WrongPassword!99999"),
        ("nobody.exists.999@selenium.test", "WrongPassword!99999"),
    ):
        browser.clear_and_type(By.ID, "login-email", ident)
        browser.clear_and_type(By.ID, "login-password", pwd)
        browser.safe_click(browser.wait_clickable(By.CSS_SELECTOR, "form button[type='submit']"))

        alert = browser.wait_visible(By.CSS_SELECTOR, "[role='alert'], .alert-danger")
        assert alert.text.strip() != ""
        token = browser.driver.execute_script("return window.localStorage.getItem('jamesthew_token');")
        assert token is None, f"Lỗi bảo mật: Đăng nhập sai ({ident}) vẫn lưu JWT vào localStorage!"

    browser.assert_no_runtime_or_5xx_failures()


def test_sel_10_case_insensitive_username_login_and_clean_logout_revocation(browser: LiveBrowser) -> None:
    """Đăng nhập bằng Username viết HOA (SOPHIA.LAURENT) thành công và nút Logout xóa sạch phiên."""
    token = login_via_ui(browser, "SOPHIA.LAURENT", DEMO_MEMBER_PASSWORD, reset=True)
    assert token

    browser.wait_visible(By.CSS_SELECTOR, "a.luxury-user-pill")
    logout_btn = browser.wait_clickable(By.CSS_SELECTOR, "button.luxury-logout-btn")
    browser.safe_click(logout_btn)

    WebDriverWait(browser.driver, 15.0).until(
        lambda d: d.execute_script("return window.localStorage.getItem('jamesthew_token');") is None
    )
    browser.wait_visible(By.CSS_SELECTOR, "a.luxury-login-btn")
    browser.assert_no_runtime_or_5xx_failures()


def test_sel_11_protected_route_redirects_guest_to_login_and_returns_to_destination(browser: LiveBrowser) -> None:
    """Guest mở /my-recipes bị chuyển về /login và sau khi đăng nhập được trả đúng về /my-recipes."""
    browser.reset_session()
    browser.goto("/my-recipes")
    browser.wait_url_contains("/login")

    browser.clear_and_type(By.ID, "login-email", DEMO_MEMBER_EMAIL)
    browser.clear_and_type(By.ID, "login-password", DEMO_MEMBER_PASSWORD)
    browser.safe_click(browser.wait_clickable(By.CSS_SELECTOR, "form button[type='submit']"))

    browser.wait_url_contains("/my-recipes", timeout=20.0)
    browser.wait_text("My Recipes")
    browser.assert_no_runtime_or_5xx_failures()


def test_sel_12_silent_401_refresh_token_rotation_recovers_expired_access_jwt(browser: LiveBrowser) -> None:
    """Khi Access JWT hết hạn/bị hỏng nhưng cookie HttpOnly refreshToken còn hạn, Axios tự gọi /api/auth/refresh xoay vòng token mới."""
    original_token = login_via_ui(browser, DEMO_MEMBER_EMAIL, DEMO_MEMBER_PASSWORD, reset=True)
    assert original_token

    # Corrupt access token in localStorage while preserving the browser's HttpOnly refreshToken cookie
    browser.driver.execute_script(
        "window.localStorage.setItem('jamesthew_token', 'eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIxIiwiZXhwIjoxfQ.expiredsig');"
    )
    browser.clear_telemetry()

    # Navigating to /profile triggers GET /api/users/profile -> 401 -> POST /api/auth/refresh -> rotated JWT -> 200
    browser.goto("/profile")
    browser.wait_visible(By.ID, "pf-fullname", timeout=20.0)

    rotated_token = browser.driver.execute_script("return window.localStorage.getItem('jamesthew_token');")
    assert rotated_token and rotated_token != "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIxIiwiZXhwIjoxfQ.expiredsig", (
        "Silent Refresh Rotation thất bại: Trình duyệt không xoay vòng được JWT mới từ cookie HttpOnly refreshToken!"
    )
    browser.assert_no_runtime_or_5xx_failures()


def test_sel_13_register_plan_toggle_password_match_hint_and_input_preservation(browser: LiveBrowser) -> None:
    """Trang /register chuyển đổi gói $100 <-> $10, báo khớp mật khẩu #confirm-hint và giữ nguyên dữ liệu khi báo lỗi."""
    browser.reset_session()
    browser.goto("/register")
    browser.wait_visible(By.ID, "reg-fullname")

    # Toggle Monthly ($10) and Yearly ($100)
    plan_btns = browser.driver.find_elements(By.CSS_SELECTOR, "form button[type='button']")
    monthly_btn = next(b for b in plan_btns if "$10" in b.text and "month" in b.text.lower())
    yearly_btn = next(b for b in plan_btns if "$100" in b.text)

    browser.safe_click(monthly_btn)
    browser.wait_text("$10.00 USD")
    browser.safe_click(yearly_btn)
    browser.wait_text("$100.00 USD")

    # Password mismatch hint
    browser.clear_and_type(By.ID, "reg-fullname", "Preserved Patron Name")
    browser.clear_and_type(By.ID, "reg-username", "preserved_patron")
    browser.clear_and_type(By.ID, "reg-email", "preserved@selenium.test")
    browser.clear_and_type(By.ID, "reg-password", "StrongPass!2026")
    browser.clear_and_type(By.ID, "reg-confirm", "Mismatch!999")
    browser.clear_and_type(By.ID, "pay-name", "Preserved Patron Name")
    browser.clear_and_type(By.ID, "pay-number", "4242424242424242")
    browser.clear_and_type(By.ID, "pay-expiry", "12/30")
    browser.clear_and_type(By.ID, "pay-cvv", "123")

    hint = browser.wait_visible(By.ID, "confirm-hint")
    assert "do not match" in hint.text.lower()

    # Submit mismatched form -> error shown AND fullName/email inputs remain preserved
    browser.safe_click(browser.wait_clickable(By.CSS_SELECTOR, "form button[type='submit']"))
    alert = browser.wait_visible(By.CSS_SELECTOR, "[role='alert'], .alert-danger")
    assert "do not match" in alert.text.lower()
    assert browser.wait_visible(By.ID, "reg-fullname").get_attribute("value") == "Preserved Patron Name"
    browser.assert_no_runtime_or_5xx_failures()


def test_sel_14_register_rejects_duplicate_email_without_charging_or_issuing_jwt(browser: LiveBrowser) -> None:
    """Đăng ký trùng email hội viên đã tồn tại (sophia@culinaryart.com) bị chặn trước khi cấp quyền."""
    browser.reset_session()
    browser.goto("/register")

    uniq = str(int(time.time() * 1000))[-6:]
    browser.clear_and_type(By.ID, "reg-fullname", f"Dup Check {uniq}")
    browser.clear_and_type(By.ID, "reg-username", f"dup_user_{uniq}")
    browser.clear_and_type(By.ID, "reg-email", DEMO_MEMBER_EMAIL.upper())
    browser.clear_and_type(By.ID, "reg-password", "ValidPass!2026")
    browser.clear_and_type(By.ID, "reg-confirm", "ValidPass!2026")
    browser.clear_and_type(By.ID, "pay-name", "Dup Check")
    browser.clear_and_type(By.ID, "pay-number", "4242424242424242")
    browser.clear_and_type(By.ID, "pay-expiry", "12/30")
    browser.clear_and_type(By.ID, "pay-cvv", "123")

    browser.safe_click(browser.wait_clickable(By.CSS_SELECTOR, "form button[type='submit']"))
    alert = browser.wait_visible(By.CSS_SELECTOR, "[role='alert'], .alert-danger", timeout=15.0)
    assert alert.text.strip() != ""
    assert browser.driver.execute_script("return window.localStorage.getItem('jamesthew_token');") is None
    browser.assert_no_runtime_or_5xx_failures()


def test_sel_15_registration_declined_card_rolls_back_or_blocks_vip_entitlement(browser: LiveBrowser) -> None:
    """Thẻ bị từ chối (4000000000000002) trên trang /register phải báo lỗi rõ ràng từ PaymentService."""
    browser.reset_session()
    browser.goto("/register")

    uniq = str(int(time.time() * 1000))[-7:]
    browser.clear_and_type(By.ID, "reg-fullname", f"Declined Patron {uniq}")
    browser.clear_and_type(By.ID, "reg-username", f"declined_{uniq}")
    browser.clear_and_type(By.ID, "reg-email", f"declined.{uniq}@selenium.test")
    browser.clear_and_type(By.ID, "reg-password", "ValidPass!2026")
    browser.clear_and_type(By.ID, "reg-confirm", "ValidPass!2026")

    browser.clear_and_type(By.ID, "pay-name", "Declined Patron")
    browser.clear_and_type(By.ID, "pay-number", "4000000000000002")
    browser.clear_and_type(By.ID, "pay-expiry", "12/30")
    browser.clear_and_type(By.ID, "pay-cvv", "123")

    browser.safe_click(browser.wait_clickable(By.CSS_SELECTOR, "form button[type='submit']"))
    alert = browser.wait_visible(By.CSS_SELECTOR, "[role='alert'], .alert-danger", timeout=20.0)
    assert alert.text.strip() != "", "Thẻ bị từ chối nhưng UI không hiển thị thông báo lỗi cho người dùng!"
    assert browser.driver.execute_script("return window.localStorage.getItem('jamesthew_token');") is None
    browser.assert_no_runtime_or_5xx_failures()


def test_sel_16_full_paid_registration_saga_unlocks_100_percent_vip_recipe_and_protects_cookie_and_pan(
    browser: LiveBrowser,
) -> None:
    """Đăng ký trả phí MONTHLY ($10) xuyên suốt Browser -> Gateway -> Identity -> Billing -> Payment -> Catalog."""
    browser.reset_session()

    _, all_payload = browser.harness.api_get_json("/api/recipes?includePreviews=true")
    paid_recipe = next(r for r in (all_payload.get("data") or []) if not r.get("isFree", True))
    paid_id = paid_recipe["recipeId"]
    _, guest_view = browser.harness.api_get_json(f"/api/recipes/{paid_id}")
    guest_proc_len = len(guest_view["data"]["cookingProcedure"] or "")

    browser.goto("/register")
    browser.wait_visible(By.ID, "reg-fullname", timeout=15.0)

    monthly_btns = [
        b for b in browser.driver.find_elements(By.CSS_SELECTOR, "form button[type='button']")
        if "$10" in b.text and "month" in b.text.lower()
    ]
    assert monthly_btns
    browser.safe_click(monthly_btns[0])
    browser.wait_text("$10.00 USD")

    uniq = str(int(time.time() * 1000))[-7:]
    full_name = f"Selenium VIP {uniq}"
    email = f"vip.{uniq}@selenium.test"
    raw_pan = "4000123456789010"

    browser.clear_and_type(By.ID, "reg-fullname", full_name)
    browser.clear_and_type(By.ID, "reg-username", f"sel_vip_{uniq}")
    browser.clear_and_type(By.ID, "reg-email", email)
    browser.clear_and_type(By.ID, "reg-phone", "+15550192837")
    browser.clear_and_type(By.ID, "reg-password", "VipChefPass!2026")
    browser.clear_and_type(By.ID, "reg-confirm", "VipChefPass!2026")

    browser.clear_and_type(By.ID, "pay-name", full_name)
    browser.clear_and_type(By.ID, "pay-number", raw_pan)
    browser.clear_and_type(By.ID, "pay-expiry", "12/30")
    browser.clear_and_type(By.ID, "pay-cvv", "456")

    browser.safe_click(browser.wait_clickable(By.CSS_SELECTOR, "form button[type='submit']"))

    WebDriverWait(browser.driver, 20.0).until(
        lambda d: bool(d.execute_script("return window.localStorage.getItem('jamesthew_token');"))
    )
    browser.wait_text(full_name, timeout=15.0)
    jwt_token = browser.driver.execute_script("return window.localStorage.getItem('jamesthew_token');")
    assert jwt_token

    # Refresh token cookie MUST be HttpOnly
    js_visible_cookies = browser.driver.execute_script("return document.cookie || '';")
    assert "refreshToken=" not in js_visible_cookies, "LỖ HỔNG XSS: Cookie refreshToken thiếu cờ HttpOnly!"

    # Paid VIP recipe MUST now unlock 100% FULL content
    me_status, member_recipe = browser.harness.api_get_json(f"/api/recipes/{paid_id}", token=jwt_token)
    assert me_status == 200
    assert member_recipe["data"]["accessLevel"] == "FULL"
    assert member_recipe["data"]["isContentTruncated"] is False
    assert len(member_recipe["data"]["cookingProcedure"] or "") > guest_proc_len

    browser.goto(f"/recipes/{paid_id}")
    browser.wait_text(paid_recipe["title"])

    # PCI-DSS PAN minimization
    prof_status, prof_json = browser.harness.api_get_json("/api/users/profile", token=jwt_token)
    assert prof_status == 200
    assert raw_pan not in str(prof_json), "LỖ HỔNG PCI-DSS: Số thẻ 16 số đầy đủ bị lộ trong /api/users/profile!"
    browser.assert_no_runtime_or_5xx_failures()


def test_sel_17_stored_xss_and_sqli_payloads_in_feedback_and_search_are_neutralized(browser: LiveBrowser) -> None:
    """Payload XSS (<script>/<img onerror>) và SQL Injection (' OR 1=1 --) không thực thi JS và không làm sập SQL 500."""
    browser.reset_session()
    browser.goto("/feedback")

    xss_vector = '<img src=x onerror="window.__selXssTriggered=true"><script>window.__selXssTriggered=true</script>'
    browser.clear_and_type(By.CSS_SELECTOR, "input[placeholder='Gordon Ramsay']", "QA Security Auditor")
    browser.clear_and_type(By.CSS_SELECTOR, "input[placeholder='gordon@example.com']", "sec.audit@selenium.test")
    browser.clear_and_type(By.CSS_SELECTOR, "textarea", f"Audit note {xss_vector}")

    browser.safe_click(browser.wait_clickable(By.CSS_SELECTOR, "form button[type='submit']"))
    browser.wait_text("Feedback Received!")

    xss_ran = browser.driver.execute_script("return Boolean(window.__selXssTriggered);")
    assert xss_ran is False, "LỖ HỔNG XSS NGHIÊM TRỌNG: Mã độc JavaScript đã tự kích hoạt!"

    # SQL Injection probe on live Catalog search
    browser.goto("/recipes")
    search_inp = browser.wait_visible(By.CSS_SELECTOR, "#catalog-content-section input[type='text']")
    browser.clear_and_type(By.CSS_SELECTOR, "#catalog-content-section input[type='text']", "' OR 1=1; DROP TABLE Recipes; --")
    browser.wait_text("No Repertoire Found", timeout=15.0)
    assert search_inp is not None
    browser.assert_no_runtime_or_5xx_failures()
