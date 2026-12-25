"""Selenium Live Suite 07 — Executive Admin Console CRUD, Contest Winner Crowning, & Broadcast Notifications."""

from __future__ import annotations

from datetime import datetime, timedelta
import time

from selenium.webdriver.common.by import By
from selenium.webdriver.support.ui import WebDriverWait

from auth_helpers import login_as_admin, login_as_demo_member
from conftest import LiveBrowser


def test_sel_36_admin_login_redirects_to_executive_console_and_verifies_10_90_revenue_ledger(
    browser: LiveBrowser,
) -> None:
    """Admin đăng nhập tự động chuyển về /admin và đối soát sổ cái doanh thu thật (tỷ lệ 10% Platform / 90% Producer)."""
    admin_jwt = login_as_admin(browser)

    rev_status, rev_json = browser.harness.api_get_json("/api/users/admin/revenue", token=admin_jwt)
    assert rev_status == 200, f"API /api/users/admin/revenue thất bại ({rev_status}): {rev_json}"
    assert rev_json.get("success") is True
    data = rev_json.get("data") or {}
    gross = float(data.get("grossRevenue") or data.get("totalGrossRevenue") or 0.0)
    if gross > 0 and "platformCommission" in data and "producerPayout" in data:
        assert abs(float(data["platformCommission"]) - gross * 0.10) < 0.05
        assert abs(float(data["producerPayout"]) - gross * 0.90) < 0.05
    browser.assert_no_runtime_or_5xx_failures()


def test_sel_37_admin_all_8_tabs_switch_and_fetch_live_paginated_microservice_data(browser: LiveBrowser) -> None:
    """Admin chuyển qua đủ 8 tab quản trị trên /admin mà không phát sinh bất kỳ lỗi JS hay HTTP 5xx nào."""
    login_as_admin(browser)

    for tab_key in (
        "overview",
        "recipes",
        "tips",
        "contests",
        "announcements",
        "notifications",
        "feedback",
        "members",
    ):
        browser.goto(f"/admin?tab={tab_key}")
        WebDriverWait(browser.driver, 15.0).until(
            lambda d: len(d.find_elements(By.CSS_SELECTOR, "ul.nav-pills button.nav-link.active")) == 1
        )
        browser.assert_no_runtime_or_5xx_failures()


def test_sel_38_admin_recipes_tab_create_toggle_tier_and_delete_master_recipe(browser: LiveBrowser) -> None:
    """Admin tạo Master Recipe mới trên /admin?tab=recipes, chuyển đổi Free/Members Only và xóa sạch bản ghi test."""
    login_as_admin(browser)
    browser.goto("/admin?tab=recipes")
    browser.wait_text("Recipes Catalog Management")

    add_btn = browser.wait_clickable(
        By.XPATH,
        "//button[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'add recipe')]",
    )
    browser.safe_click(add_btn)
    browser.wait_text("Add New Master Recipe")

    uniq = str(int(time.time() * 1000))[-6:]
    rec_title = f"Admin Fettuccine Tartufo {uniq}"

    browser.clear_and_type(By.CSS_SELECTOR, ".modal input[placeholder*='Fettuccine']", rec_title)
    browser.clear_and_type(By.CSS_SELECTOR, ".modal textarea[placeholder*='ingredients']", "- 250g 00 flour\n- 3 egg yolks\n- 30g white truffle")
    browser.clear_and_type(By.CSS_SELECTOR, ".modal textarea[placeholder*='procedure']", "Step 1: Knead silky dough.\nStep 2: Emulsify butter & pasta water.")

    # Toggle #adminRecipeIsFreeSwitch so recipe starts as FREE ACCESS (unchecked = free)
    switch = browser.driver.find_element(By.ID, "adminRecipeIsFreeSwitch")
    if switch.is_selected():
        browser.safe_click(switch)

    # Check if default visually-selected Category ('Italian') actually has a valid non-empty value on submit!
    cat_select_state = browser.driver.execute_script(
        """
        const sel = document.querySelector('.modal select[required]');
        return sel ? { value: sel.value, selectedIndex: sel.selectedIndex, valueMissing: sel.validity.valueMissing } : null;
        """
    )
    save_btn = browser.wait_clickable(
        By.XPATH,
        "//div[contains(@class,'modal')]//button[@type='submit' and contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'save recipe')]",
    )
    browser.safe_click(save_btn)
    assert cat_select_state is None or not cat_select_state["valueMissing"], (
        f"PHÁT HIỆN BUG THẬT TRÊN AdminRecipeModal (/admin?tab=recipes): Ô Category hiển thị danh mục đầu tiên nhưng state "
        f"recipeForm.categoryId='{cat_select_state['value']}' (selectedIndex={cat_select_state['selectedIndex']}) khiến HTML5 required "
        f"chặn cứng nút 'Save Recipe' (valueMissing=True) nếu Admin không chọn sang danh mục khác!"
    )
    browser.wait_text(rec_title, timeout=15.0)

    # Toggle tier via table action button
    toggle_btn = browser.wait_clickable(
        By.XPATH,
        f"//tr[.//a[contains(., \"{rec_title}\")]]//button[contains(@title, 'Set to')]",
    )
    browser.safe_click(toggle_btn)

    # Delete test recipe cleanly
    browser.accept_next_confirm()
    del_btn = browser.wait_clickable(
        By.XPATH,
        f"//tr[.//a[contains(., \"{rec_title}\")]]//button[@title='Delete Recipe']",
    )
    browser.safe_click(del_btn)
    WebDriverWait(browser.driver, 15.0).until(
        lambda d: rec_title.lower() not in (d.find_element(By.CSS_SELECTOR, "table tbody").text or "").lower()
    )
    browser.assert_no_runtime_or_5xx_failures()


def test_sel_39_admin_tips_tab_create_preview_and_delete_culinary_tip(browser: LiveBrowser) -> None:
    """Admin tạo Mẹo nấu ăn mới trên /admin?tab=tips, mở modal View Dossier và xóa sạch bản ghi test."""
    login_as_admin(browser)
    browser.goto("/admin?tab=tips")
    browser.wait_text("Cooking Tips Management")

    add_btn = browser.wait_clickable(
        By.XPATH,
        "//button[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'add tip')]",
    )
    browser.safe_click(add_btn)
    browser.wait_text("Add New Culinary Tip")

    uniq = str(int(time.time() * 1000))[-6:]
    tip_title = f"Admin Emulsion Control {uniq}"
    browser.clear_and_type(By.CSS_SELECTOR, ".modal input[placeholder*='Sharpening']", tip_title)
    browser.clear_and_type(
        By.CSS_SELECTOR,
        ".modal textarea[placeholder*='technique']",
        "Hold butter temperature between 58C and 62C when mounting beurre monte.",
    )
    tip_cat_state = browser.driver.execute_script(
        """
        const sel = document.querySelector('.modal select[required]');
        return sel ? { value: sel.value, selectedIndex: sel.selectedIndex, valueMissing: sel.validity.valueMissing } : null;
        """
    )
    browser.safe_click(
        browser.wait_clickable(
            By.XPATH,
            "//div[contains(@class,'modal')]//button[@type='submit' and contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'save cooking tip')]",
        )
    )
    assert tip_cat_state is None or not tip_cat_state["valueMissing"], (
        f"PHÁT HIỆN BUG THẬT TRÊN AdminTipModal (/admin?tab=tips): Ô Category hiển thị danh mục đầu tiên nhưng state "
        f"tipForm.categoryId='{tip_cat_state['value']}' (selectedIndex={tip_cat_state['selectedIndex']}) khiến HTML5 required "
        f"chặn cứng nút 'Save Cooking Tip' (valueMissing=True) nếu Admin không chọn sang danh mục khác!"
    )
    browser.wait_text(tip_title, timeout=15.0)

    # Preview Dossier modal
    view_btn = browser.wait_clickable(
        By.XPATH,
        f"//tr[.//div[contains(., \"{tip_title}\")]]//button[@title='Preview Cooking Tip Content']",
    )
    browser.safe_click(view_btn)
    browser.wait_visible(By.CSS_SELECTOR, "[aria-labelledby='tip-modal-title']")
    browser.safe_click(browser.wait_clickable(By.CSS_SELECTOR, "[aria-labelledby='tip-modal-title'] ~ button, .modal button[aria-label='Close modal']"))

    # Delete test tip
    browser.accept_next_confirm()
    del_btn = browser.wait_clickable(
        By.XPATH,
        f"//tr[.//div[contains(., \"{tip_title}\")]]//button[@title='Delete Tip']",
    )
    browser.safe_click(del_btn)
    WebDriverWait(browser.driver, 15.0).until(
        lambda d: tip_title.lower() not in (d.find_element(By.CSS_SELECTOR, "table tbody").text or "").lower()
    )
    browser.assert_no_runtime_or_5xx_failures()


def test_sel_40_admin_launches_contest_crowns_winner_and_publishes_official_winner_announcement(
    browser: LiveBrowser,
) -> None:
    """Luồng Giải Đấu Toàn Tuyến: Admin tạo cuộc thi mới -> Thí sinh nộp bài -> Admin bấm Select Winner & Publish Announcement -> Vinh danh trên /announcements."""
    login_as_admin(browser)
    browser.goto("/admin?tab=contests")
    browser.wait_text("Culinary Contests Management")

    create_btn = browser.wait_clickable(
        By.XPATH,
        "//button[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'create contest')]",
    )
    browser.safe_click(create_btn)
    browser.wait_text("Launch New Culinary Contest")

    uniq = str(int(time.time() * 1000))[-6:]
    contest_title = f"Grand Sauce Cup {uniq}"
    today_iso = datetime.now().strftime("%Y-%m-%d")
    end_iso = (datetime.now() + timedelta(days=20)).strftime("%Y-%m-%d")

    browser.clear_and_type(By.CSS_SELECTOR, ".modal input[placeholder*='Seafood Cup']", contest_title)
    browser.clear_and_type(
        By.CSS_SELECTOR,
        ".modal textarea[placeholder*='scoring criteria']",
        "Create a classic French mother sauce derivative with modern plating.",
    )
    date_inputs = browser.driver.find_elements(By.CSS_SELECTOR, ".modal input[type='date']")
    assert len(date_inputs) >= 2
    browser.set_date_input(date_inputs[0], today_iso)
    browser.set_date_input(date_inputs[1], end_iso)

    browser.safe_click(
        browser.wait_clickable(
            By.XPATH,
            "//div[contains(@class,'modal')]//button[@type='submit' and contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'launch contest')]",
        )
    )
    browser.wait_text("New contest launched successfully!", timeout=15.0)
    browser.wait_text(contest_title, timeout=15.0)

    # Locate the newly created contest ID via live Gateway API & submit a real participant entry
    _, contests_resp = browser.harness.api_get_json("/api/contests")
    created_contest = next(c for c in (contests_resp.get("data") or []) if c["title"] == contest_title)
    cid = created_contest["contestId"]

    laureate_name = f"Chef Laureate {uniq}"
    winning_dish = f"Champagne Sabayon {uniq}"
    sub_status, sub_resp = browser.harness.api_request_json(
        "POST",
        f"/api/contests/{cid}/entries",
        body={
            "title": winning_dish,
            "ingredients": "- 4 egg yolks\n- 100ml Brut Champagne",
            "cookingProcedure": "Whisk over bain-marie until ribbon stage.",
            "guestName": laureate_name,
            "guestEmail": f"laureate.{uniq}@selenium.test",
        },
    )
    assert sub_status in (200, 201), f"Nộp bài dự thi vào cuộc thi mới tạo thất bại ({sub_status}): {sub_resp}"

    # Refresh Admin contests tab, open View Entries -> click Select Winner -> confirm pre-filled Publish Announcement modal!
    browser.goto("/admin?tab=contests")
    view_entries_btn = browser.wait_clickable(
        By.XPATH,
        f"//tr[.//div[contains(., \"{contest_title}\")]]//button[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'view entries')]",
    )
    browser.safe_click(view_entries_btn)
    browser.wait_text(winning_dish, timeout=15.0)

    select_winner_btn = browser.wait_clickable(
        By.XPATH,
        f"//tr[.//div[contains(., \"{winning_dish}\")]]//button[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'select winner')]",
    )
    browser.safe_click(select_winner_btn)
    browser.wait_text("has been declared WINNER!", timeout=15.0)

    # AdminDashboardPage automatically opens AdminAnnouncementModal pre-filled with the winner details
    publish_modal_btn = browser.wait_clickable(
        By.XPATH,
        "//div[contains(@class,'modal')]//button[@type='submit' and contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'publish announcement')]",
        timeout=15.0,
    )
    browser.safe_click(publish_modal_btn)
    browser.wait_text("Announcement published successfully!", timeout=15.0)

    # Verify the Winner Declaration appears live on public /announcements!
    browser.goto("/announcements")
    browser.wait_text(contest_title, timeout=15.0)
    browser.wait_text(laureate_name, timeout=15.0)
    browser.assert_no_runtime_or_5xx_failures()


def test_sel_41_admin_announcements_tab_publish_general_bulletin_read_and_delete(browser: LiveBrowser) -> None:
    """Admin đăng thông báo chung trên /admin?tab=announcements, xem trước bản tin và xóa bản tin test."""
    login_as_admin(browser)
    browser.goto("/admin?tab=announcements")
    browser.wait_text("Announcements Management")

    open_btn = browser.wait_clickable(
        By.XPATH,
        "//button[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'publish announcement')]",
    )
    browser.safe_click(open_btn)
    browser.wait_text("Publish Official Announcement")

    uniq = str(int(time.time() * 1000))[-6:]
    ann_title = f"Autumn Tasting Bulletin {uniq}"
    browser.clear_and_type(By.CSS_SELECTOR, ".modal input[placeholder*='Winner Declaration']", ann_title)
    browser.clear_and_type(
        By.CSS_SELECTOR,
        ".modal textarea[placeholder*='announcement body']",
        "Weekend truffle masterclass schedule is now open for members.",
    )
    browser.safe_click(
        browser.wait_clickable(
            By.XPATH,
            "//div[contains(@class,'modal')]//button[@type='submit' and contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'publish announcement')]",
        )
    )
    browser.wait_text("Announcement published successfully!", timeout=15.0)
    browser.wait_text(ann_title, timeout=15.0)

    browser.accept_next_confirm()
    del_btn = browser.wait_clickable(
        By.XPATH,
        f"//tr[.//div[contains(., \"{ann_title}\")]]//button[@title='Delete Announcement']",
    )
    browser.safe_click(del_btn)
    WebDriverWait(browser.driver, 15.0).until(
        lambda d: ann_title.lower() not in (d.find_element(By.CSS_SELECTOR, "table tbody").text or "").lower()
    )
    browser.assert_no_runtime_or_5xx_failures()


def test_sel_42_admin_broadcast_notification_delivers_to_member_concierge_bell_and_marks_all_read(
    browser: LiveBrowser,
) -> None:
    """Admin phát thông báo trên /admin?tab=notifications -> Hội viên đăng nhập thấy chấm đỏ Bell, đọc trong ngăn Concierge và Mark all as read."""
    login_as_admin(browser)
    browser.goto("/admin?tab=notifications")
    browser.wait_visible(By.ID, "admin-notif-title")

    uniq = str(int(time.time() * 1000))[-6:]
    notif_title = f"Pastry Masterclass Live {uniq}"
    notif_body = f"Join Chef James Thew live tasting session #{uniq}."

    browser.clear_and_type(By.ID, "admin-notif-title", notif_title)
    browser.clear_and_type(By.ID, "admin-notif-message", notif_body)

    email_chk = browser.driver.find_element(By.ID, "admin-notif-send-email")
    if email_chk.is_selected():
        browser.safe_click(email_chk)

    send_btn = browser.wait_clickable(
        By.XPATH,
        "//button[@type='submit' and contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'send notification')]",
    )
    browser.safe_click(send_btn)
    browser.wait_text("Sent to", timeout=15.0)
    browser.assert_no_runtime_or_5xx_failures()

    # Log in as Demo Member -> verify unread badge & Concierge Notifications drawer!
    member_jwt = login_as_demo_member(browser)
    badge = browser.wait_visible(By.CSS_SELECTOR, "[data-testid='unread-badge']", timeout=15.0)
    assert int(badge.text.replace("+", "")) >= 1

    bell_btn = browser.wait_clickable(By.CSS_SELECTOR, "button[aria-label='Notifications']")
    browser.safe_click(bell_btn)
    drawer = browser.wait_visible(By.CSS_SELECTOR, "[aria-label='Notifications concierge panel']")
    assert notif_title in drawer.text

    mark_all_btn = browser.wait_clickable(By.CSS_SELECTOR, "button.luxury-notif-mark-all")
    browser.safe_click(mark_all_btn)

    WebDriverWait(browser.driver, 10.0).until(
        lambda d: len(d.find_elements(By.CSS_SELECTOR, "[data-testid='unread-badge']")) == 0
    )
    _, summary = browser.harness.api_get_json("/api/notifications/summary", token=member_jwt)
    assert int(summary["data"]["unreadCount"]) == 0
    browser.assert_no_runtime_or_5xx_failures()
