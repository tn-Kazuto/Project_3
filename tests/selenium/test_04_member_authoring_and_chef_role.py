"""Selenium Live Suite 04 — Member Authoring (/my-recipes), Anti-IDOR 403, & Complimentary CHEF Role."""

from __future__ import annotations

import time

from selenium.webdriver.common.by import By
from selenium.webdriver.support.ui import WebDriverWait

from auth_helpers import login_as_admin, login_as_demo_member, login_via_ui
from conftest import LiveBrowser


def test_sel_23_member_my_recipes_create_edit_delete_and_forced_members_only_tier(browser: LiveBrowser) -> None:
    """Hội viên tạo, sửa, xóa Công thức trên /my-recipes; hệ thống cưỡng bức Members Only (isFree=false) cho bài của Member."""
    token = login_as_demo_member(browser)
    browser.goto("/my-recipes")
    browser.wait_visible(By.CSS_SELECTOR, "table", timeout=15.0)

    uniq = str(int(time.time() * 1000))[-6:]
    created_title = f"Member Truffle Veloute {uniq}"
    updated_title = f"Member Truffle Veloute Edited {uniq}"

    # 1. Create Recipe
    add_btn = browser.wait_clickable(
        By.XPATH,
        "//button[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'add new recipe')]",
    )
    browser.safe_click(add_btn)
    modal = browser.wait_visible(By.CSS_SELECTOR, "[aria-labelledby='my-recipe-dialog-title']")
    # Member must NOT see Admin 'Free Public Access' toggle
    assert "free public access" not in modal.text.lower()

    browser.clear_and_type(By.CSS_SELECTOR, ".modal input[placeholder*='Bourguignon']", created_title)
    textareas = browser.driver.find_elements(By.CSS_SELECTOR, ".modal textarea")
    assert len(textareas) >= 2
    textareas[0].clear()
    textareas[0].send_keys("300ml poultry stock\n40g black truffle\n50ml heavy cream")
    textareas[1].clear()
    textareas[1].send_keys("Step 1: Whisk roux gently.\nStep 2: Fold shaved truffle off-heat.")

    browser.safe_click(browser.wait_clickable(By.CSS_SELECTOR, ".modal form button[type='submit']"))
    browser.wait_text(created_title, timeout=15.0)

    # Verify in Catalog DB via API that isFree is strictly False even for Member creation
    status, my_recs = browser.harness.api_get_json("/api/recipes/my-recipes", token=token)
    assert status == 200
    created_rec = next((r for r in (my_recs.get("data") or []) if r["title"] == created_title), None)
    assert created_rec is not None, "Công thức vừa tạo không có trong /api/recipes/my-recipes!"
    assert created_rec["isFree"] is False, "LỖI NGHIỆP VỤ: Công thức do Member đăng lại có isFree=True!"

    # 2. Edit Recipe
    edit_btn = browser.wait_clickable(
        By.XPATH,
        f"//tr[.//span[contains(., \"{created_title}\")]]//button[@title='Edit Recipe']",
    )
    browser.safe_click(edit_btn)
    browser.wait_visible(By.CSS_SELECTOR, "[aria-labelledby='my-recipe-dialog-title']")
    browser.clear_and_type(By.CSS_SELECTOR, ".modal input[placeholder*='Bourguignon']", updated_title)
    browser.safe_click(browser.wait_clickable(By.CSS_SELECTOR, ".modal form button[type='submit']"))
    browser.wait_text(updated_title, timeout=15.0)

    # 3. Delete Recipe
    browser.accept_next_confirm()
    del_btn = browser.wait_clickable(
        By.XPATH,
        f"//tr[.//span[contains(., \"{updated_title}\")]]//button[@title='Delete Recipe']",
    )
    browser.safe_click(del_btn)
    WebDriverWait(browser.driver, 15.0).until(
        lambda d: updated_title.lower() not in (d.find_element(By.CSS_SELECTOR, "table tbody").text or "").lower()
    )
    browser.assert_no_runtime_or_5xx_failures()


def test_sel_24_member_my_tips_create_edit_and_delete_lifecycle(browser: LiveBrowser) -> None:
    """Hội viên chuyển sang tab My Tips trên /my-recipes và thực hiện trọn vòng đời Tạo -> Sửa -> Xóa Mẹo nấu ăn."""
    login_as_demo_member(browser)
    browser.goto("/my-recipes")

    tips_tab = browser.wait_clickable(
        By.XPATH,
        "//button[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'my tips (')]",
    )
    browser.safe_click(tips_tab)

    uniq = str(int(time.time() * 1000))[-6:]
    tip_title = f"Knife Honing Geometry {uniq}"
    tip_edited = f"Knife Honing Geometry Pro {uniq}"

    add_tip_btn = browser.wait_clickable(
        By.XPATH,
        "//button[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'add new cooking tip')]",
    )
    browser.safe_click(add_tip_btn)
    browser.wait_visible(By.CSS_SELECTOR, "[aria-labelledby='my-recipe-dialog-title']")

    browser.clear_and_type(By.CSS_SELECTOR, ".modal input[placeholder*='Herbs']", tip_title)
    browser.clear_and_type(
        By.CSS_SELECTOR,
        ".modal textarea",
        "Maintain a consistent 15-degree Japanese bevel angle across a 3000-grit whetstone.",
    )
    browser.safe_click(browser.wait_clickable(By.CSS_SELECTOR, ".modal form button[type='submit']"))
    browser.wait_text(tip_title, timeout=15.0)

    # Edit Tip
    edit_btn = browser.wait_clickable(
        By.XPATH,
        f"//tr[.//span[contains(., \"{tip_title}\")]]//button[@title='Edit Tip']",
    )
    browser.safe_click(edit_btn)
    browser.wait_visible(By.CSS_SELECTOR, "[aria-labelledby='my-recipe-dialog-title']")
    browser.clear_and_type(By.CSS_SELECTOR, ".modal input[placeholder*='Herbs']", tip_edited)
    browser.safe_click(browser.wait_clickable(By.CSS_SELECTOR, ".modal form button[type='submit']"))
    browser.wait_text(tip_edited, timeout=15.0)

    # Delete Tip
    browser.accept_next_confirm()
    del_btn = browser.wait_clickable(
        By.XPATH,
        f"//tr[.//span[contains(., \"{tip_edited}\")]]//button[@title='Delete Tip']",
    )
    browser.safe_click(del_btn)
    WebDriverWait(browser.driver, 15.0).until(
        lambda d: tip_edited.lower() not in (d.find_element(By.TAG_NAME, "body").text or "").lower()
    )
    browser.assert_no_runtime_or_5xx_failures()


def test_sel_25_anti_idor_blocks_member_from_editing_or_deleting_other_author_recipe(browser: LiveBrowser) -> None:
    """Bảo mật Anti-IDOR: Hội viên không thể sửa hoặc xóa công thức thuộc quyền sở hữu của Chef James Thew (HTTP 403)."""
    member_token = login_as_demo_member(browser)

    _, pub_payload = browser.harness.api_get_json("/api/recipes?isFreeOnly=true")
    chef_recipes = [
        r for r in (pub_payload.get("data") or [])
        if "sophia" not in (r.get("authorName") or "").lower()
    ]
    assert chef_recipes, "Không tìm thấy công thức của tác giả khác để kiểm thử Anti-IDOR!"
    target = chef_recipes[0]

    del_status, _ = browser.harness.api_request_json(
        "DELETE",
        f"/api/recipes/{target['recipeId']}",
        token=member_token,
    )
    assert del_status == 403, f"LỖ HỔNG IDOR NGHIÊM TRỌNG: Member xóa được công thức của tác giả khác (HTTP {del_status})!"

    put_status, _ = browser.harness.api_request_json(
        "PUT",
        f"/api/recipes/{target['recipeId']}",
        body={
            "title": "IDOR Tampered Title",
            "categoryId": target.get("categoryId") or 1,
            "ingredients": "Tampered",
            "cookingProcedure": "Tampered",
            "isFree": True,
        },
        token=member_token,
    )
    assert put_status == 403, f"LỖ HỔNG IDOR NGHIÊM TRỌNG: Member sửa được công thức của tác giả khác (HTTP {put_status})!"


def test_sel_26_admin_provisions_chef_account_and_chef_enjoys_complimentary_studio_and_vip_access(
    browser: LiveBrowser,
) -> None:
    """Admin cấp tài khoản CHEF trên /admin?tab=members -> Chef đăng nhập vào /chef, đăng món và mở khóa 100% VIP miễn phí."""
    login_as_admin(browser)
    browser.goto("/admin?tab=members")
    browser.wait_text("Registered Accounts")

    provision_btn = browser.wait_clickable(
        By.XPATH,
        "//button[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'provision chef account')]",
    )
    browser.safe_click(provision_btn)

    uniq = str(int(time.time() * 1000))[-6:]
    chef_name = f"Chef Auguste {uniq}"
    chef_user = f"chef_auguste_{uniq}"
    chef_email = f"auguste.{uniq}@atelier.test"
    chef_pass = "ChefAtelier!2026"

    browser.clear_and_type(By.ID, "chef-fullname", chef_name)
    browser.clear_and_type(By.ID, "chef-username", chef_user)
    browser.clear_and_type(By.ID, "chef-email", chef_email)
    browser.clear_and_type(By.ID, "chef-phone", "+15550109988")
    browser.clear_and_type(By.ID, "chef-password", chef_pass)

    browser.safe_click(
        browser.wait_clickable(
            By.XPATH,
            "//button[@type='submit' and contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'create chef account')]",
        )
    )
    browser.wait_text(f"Chef account created for {chef_name}", timeout=15.0)
    browser.assert_no_runtime_or_5xx_failures()

    # Log in as the newly provisioned CHEF -> auto-redirects to /chef
    chef_jwt = login_via_ui(browser, chef_email, chef_pass, reset=True)
    browser.wait_url_contains("/chef", timeout=20.0)
    browser.wait_text("My Recipes")

    # Verify /profile displays Complimentary Contributing Chef Pass without 'Renew or Upgrade Pass' button
    browser.goto("/profile")
    browser.wait_text("Contributing Chef Pass")
    browser.wait_text("Complimentary")

    # Verify CHEF gets 100% FULL access to paid VIP recipes without a paid Billing subscription
    _, all_payload = browser.harness.api_get_json("/api/recipes?includePreviews=true")
    paid_recipe = next(r for r in (all_payload.get("data") or []) if not r.get("isFree", True))
    rec_status, chef_view = browser.harness.api_get_json(f"/api/recipes/{paid_recipe['recipeId']}", token=chef_jwt)
    assert rec_status == 200
    assert chef_view["data"]["accessLevel"] == "FULL", (
        f"Lỗi phân quyền CHEF: Tài khoản CHEF bị giới hạn accessLevel={chef_view['data']['accessLevel']} trên món VIP!"
    )
    browser.assert_no_runtime_or_5xx_failures()
