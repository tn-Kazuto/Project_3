"""Selenium Live Suite 05 — Member Profile Persistence, Password Rotation, Renewal Saga, & RBAC 403."""

from __future__ import annotations

from datetime import datetime
import time

from selenium.webdriver.common.by import By
from selenium.webdriver.support.ui import WebDriverWait

from auth_helpers import login_as_demo_member, login_via_ui, register_paid_member_via_api
from conftest import LiveBrowser


def test_sel_27_member_profile_edit_persists_to_sql_and_enforces_readonly_identity_fields(
    browser: LiveBrowser,
) -> None:
    """Hội viên cập nhật Họ tên & SĐT trên /profile được ghi xuống SQL Server qua F5; Username & Email bị khóa readOnly."""
    token = login_as_demo_member(browser)
    browser.goto("/profile")

    browser.wait_visible(By.ID, "pf-fullname")
    assert browser.wait_visible(By.ID, "pf-username").get_attribute("readonly") is not None
    assert browser.wait_visible(By.ID, "pf-email").get_attribute("readonly") is not None

    updated_phone = f"+1-555-{str(int(time.time()))[-4:]}"
    browser.clear_and_type(By.ID, "pf-fullname", "Sophia Laurent QA")
    browser.clear_and_type(By.ID, "pf-phone", updated_phone)

    browser.safe_click(browser.wait_clickable(By.CSS_SELECTOR, "form button[type='submit']"))
    browser.wait_visible(By.CSS_SELECTOR, ".alert-success, [role='status']", timeout=15.0)

    status, prof = browser.harness.api_get_json("/api/users/profile", token=token)
    assert status == 200
    assert prof["data"]["fullName"] == "Sophia Laurent QA"
    assert prof["data"]["phone"] == updated_phone

    browser.driver.refresh()
    assert browser.wait_visible(By.ID, "pf-phone").get_attribute("value") == updated_phone
    browser.assert_no_runtime_or_5xx_failures()


def test_sel_28_profile_security_password_change_rejects_wrong_current_and_rotates_credentials(
    browser: LiveBrowser,
) -> None:
    """Tab Security trên /profile chặn mật khẩu hiện tại sai, đổi mật khẩu mới thành công, vô hiệu mật khẩu cũ và đăng nhập bằng mật khẩu mới."""
    member = register_paid_member_via_api(browser, prefix="pwd_rot")
    login_via_ui(browser, member["email"], member["password"], reset=True)

    browser.goto("/profile")
    sec_tab = browser.wait_clickable(
        By.XPATH,
        "//button[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'security')]",
    )
    browser.safe_click(sec_tab)
    browser.wait_visible(By.ID, "sec-current")

    # 1. Wrong current password must be rejected
    browser.clear_and_type(By.ID, "sec-current", "WrongOldPassword!111")
    browser.clear_and_type(By.ID, "sec-new", "RotatedPass!2027")
    browser.clear_and_type(By.ID, "sec-confirm", "RotatedPass!2027")
    browser.safe_click(browser.wait_clickable(By.CSS_SELECTOR, "form button[type='submit']"))
    err_alert = browser.wait_visible(By.CSS_SELECTOR, "[role='alert'], .alert-danger", timeout=15.0)
    assert err_alert.text.strip() != ""

    # 2. Valid current password MUST succeed on /profile Security tab
    new_pwd = "RotatedPass!2027#OK"
    browser.clear_telemetry()
    browser.clear_and_type(By.ID, "sec-current", member["password"])
    browser.clear_and_type(By.ID, "sec-new", new_pwd)
    browser.clear_and_type(By.ID, "sec-confirm", new_pwd)
    browser.safe_click(browser.wait_clickable(By.CSS_SELECTOR, "form button[type='submit']"))

    WebDriverWait(browser.driver, 10.0).until(
        lambda d: any(
            c.get("url", "").endswith("/api/users/change-password")
            for c in (browser.telemetry().get("apiCalls") or [])
        )
    )
    change_calls = [
        c for c in (browser.telemetry().get("apiCalls") or [])
        if c.get("url", "").endswith("/api/users/change-password")
    ]
    last_status = int(change_calls[-1]["status"])
    assert last_status == 200, (
        f"PHÁT HIỆN BUG THẬT TRÊN /profile (Change Password): Gửi mật khẩu mới hợp lệ nhưng POST /api/users/change-password "
        f"trả HTTP {last_status} ('Failed to change password.') do ProfilePage.jsx chỉ gửi {{currentPassword, newPassword}} "
        f"mà thiếu confirmNewPassword (bị backend ChangePasswordRequest [Compare('NewPassword')] từ chối)!"
    )
    browser.wait_text("Password changed successfully!", timeout=10.0)

    # 3. Old password must now return HTTP 401 on live Identity API
    old_status, _ = browser.harness.api_request_json(
        "POST",
        "/api/auth/login",
        body={"emailOrUsername": member["email"], "password": member["password"]},
    )
    assert old_status == 401, f"LỖI BẢO MẬT: Đổi mật khẩu xong nhưng mật khẩu cũ vẫn đăng nhập được ({old_status})!"

    # 4. New password logs in cleanly via real browser UI
    new_jwt = login_via_ui(browser, member["email"], new_pwd, reset=True)
    assert new_jwt
    browser.assert_no_runtime_or_5xx_failures()


def test_sel_29_subscription_renewal_modal_extends_membership_end_date_via_billing_and_payment(
    browser: LiveBrowser,
) -> None:
    """Gia hạn gói MONTHLY ($10) qua modal 'Renew or Upgrade Pass' trên /profile cộng thêm ~30 ngày vào hạn hội viên."""
    member = register_paid_member_via_api(browser, prefix="renew_mbr", plan="MONTHLY")
    _, before_prof = browser.harness.api_get_json("/api/users/profile", token=member["token"])
    before_end_raw = before_prof["data"]["subscriptionEnd"]
    before_dt = datetime.fromisoformat(before_end_raw.replace("Z", "+00:00"))

    login_via_ui(browser, member["email"], member["password"], reset=True)
    browser.goto("/profile")

    renew_btn = browser.wait_clickable(
        By.XPATH,
        "//button[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'renew or upgrade pass')]",
    )
    browser.safe_click(renew_btn)
    browser.wait_visible(By.CSS_SELECTOR, "[aria-labelledby='renew-modal-title']")

    # Select MONTHLY $10 inside renewal modal
    monthly_tier_btn = browser.wait_clickable(
        By.XPATH,
        "//div[@aria-labelledby='renew-modal-title']//button[@type='button' and contains(., '$10')]",
    )
    browser.safe_click(monthly_tier_btn)

    browser.clear_and_type(By.ID, "rn-name", member["fullName"])
    browser.clear_and_type(By.ID, "rn-number", "4242424242424242")
    browser.clear_and_type(By.ID, "rn-expiry", "12/30")
    browser.clear_and_type(By.ID, "rn-cvv", "321")

    browser.safe_click(
        browser.wait_clickable(By.CSS_SELECTOR, "[aria-labelledby='renew-modal-title'] form button[type='submit']")
    )
    browser.wait_text("Subscription successfully renewed!", timeout=20.0)

    _, after_prof = browser.harness.api_get_json("/api/users/profile", token=member["token"])
    after_dt = datetime.fromisoformat(after_prof["data"]["subscriptionEnd"].replace("Z", "+00:00"))
    added_days = (after_dt - before_dt).total_seconds() / 86400.0
    assert added_days >= 28.0, (
        f"LỖI GIA HẠN BILLING: Gia hạn MONTHLY $10 nhưng hạn hội viên chỉ tăng {added_days:.1f} ngày ({before_end_raw} -> {after_prof['data']['subscriptionEnd']})!"
    )
    browser.assert_no_runtime_or_5xx_failures()


def test_sel_30_member_blocked_with_403_on_admin_console_and_admin_endpoints(browser: LiveBrowser) -> None:
    """Hội viên thường (Role=MEMBER) cố truy cập /admin và các API quản trị đều bị chặn cứng 403 Forbidden."""
    token = login_as_demo_member(browser)
    browser.goto("/admin")
    browser.wait_text("403")
    browser.wait_text("Access denied")

    for admin_api in ("/api/users/admin?page=1&pageSize=10", "/api/users/admin/revenue"):
        api_status, _ = browser.harness.api_get_json(admin_api, token=token)
        assert api_status == 403, f"LỖ HỔNG RBAC: MEMBER gọi {admin_api} nhận HTTP {api_status} thay vì 403!"

    browser.assert_no_runtime_or_5xx_failures()
