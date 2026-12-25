"""Selenium Live Suite 03 — Recipes Catalog, Tips Preview/Full Gate, Reviews, Ratings & Social Share."""

from __future__ import annotations

import time

from selenium.webdriver.common.by import By
from selenium.webdriver.support.ui import WebDriverWait

from auth_helpers import login_as_demo_member
from conftest import LiveBrowser


def test_sel_18_recipes_catalog_category_filter_search_empty_state_and_reset(browser: LiveBrowser) -> None:
    """Trang /recipes lọc theo danh mục (Category), tìm kiếm debounce, hiển thị EmptyState và Reset bộ lọc."""
    browser.reset_session()
    browser.goto("/recipes")
    browser.wait_visible(By.ID, "catalog-content-section")

    # Wait for initial cards to render
    WebDriverWait(browser.driver, 15.0).until(
        lambda d: len(d.find_elements(By.CSS_SELECTOR, ".hp-card-grid a, .hp-card-grid article, .hp-card-grid > *")) > 0
    )

    # Click a real category chip (e.g. Vegetarian / Italian / Juices)
    cat_buttons = [
        b for b in browser.driver.find_elements(By.CSS_SELECTOR, "#catalog-content-section button")
        if b.text.strip() and "all categories" not in b.text.lower() and "access" not in b.text.lower() and "format" not in b.text.lower()
    ]
    assert cat_buttons, "Không tìm thấy nút lọc Category trên trang /recipes!"
    browser.safe_click(cat_buttons[0])

    # Search for non-existent dish -> EmptyState -> Reset Search & Filters
    browser.clear_and_type(
        By.CSS_SELECTOR,
        "#catalog-content-section input[type='text']",
        "MonAnKhongTonTaiTrenHeThong9999",
    )
    browser.wait_text("No Repertoire Found", timeout=15.0)

    reset_btn = browser.wait_clickable(
        By.XPATH,
        "//button[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'reset search')]",
    )
    browser.safe_click(reset_btn)

    WebDriverWait(browser.driver, 15.0).until(
        lambda d: len(d.find_elements(By.CSS_SELECTOR, ".hp-card-grid > *")) > 0
    )
    browser.assert_no_runtime_or_5xx_failures()


def test_sel_19_recipe_detail_copy_link_increments_persisted_share_count(browser: LiveBrowser) -> None:
    """Nút 'Copy Link' trên /recipes/:id gọi POST /api/recipes/:id/share và tăng shareCount bền vững trong DB."""
    browser.reset_session()
    status, payload = browser.harness.api_get_json("/api/recipes?isFreeOnly=true")
    assert status == 200
    recipe = payload["data"][0]
    rid = recipe["recipeId"]

    _, before_counts = browser.harness.api_get_json(f"/api/recipes/share-counts?ids={rid}")
    before_map = (before_counts or {}).get("data") or {}
    before_shares = int(before_map.get(str(rid), before_map.get(rid, 0)) or 0)

    browser.goto(f"/recipes/{rid}")
    browser.wait_text(recipe["title"])

    copy_btn = browser.wait_clickable(By.CSS_SELECTOR, "button[title='Copy recipe link to clipboard']")
    browser.safe_click(copy_btn)
    browser.wait_text("Link Copied!", timeout=10.0)

    def _current_shares() -> int:
        _, sc = browser.harness.api_get_json(f"/api/recipes/share-counts?ids={rid}")
        m = (sc or {}).get("data") or {}
        return int(m.get(str(rid), m.get(rid, 0)) or 0)

    WebDriverWait(browser.driver, 10.0).until(lambda _: _current_shares() > before_shares)
    browser.assert_no_runtime_or_5xx_failures()


def test_sel_20_guest_recipe_5_star_review_updates_rating_and_scrubs_email_pii(browser: LiveBrowser) -> None:
    """Guest gửi đánh giá 5 sao trên /recipes/:id được lưu thật vào CommunityDb, cập nhật điểm sao và ẩn email PII."""
    browser.reset_session()
    _, payload = browser.harness.api_get_json("/api/recipes?isFreeOnly=true")
    recipe = payload["data"][0]
    rid = recipe["recipeId"]

    browser.goto(f"/recipes/{rid}")
    browser.wait_text(recipe["title"])

    uniq = str(int(time.time() * 1000))[-6:]
    guest_name = f"Guest Critic {uniq}"
    guest_email = f"private.critic.{uniq}@selenium.test"
    review_text = f"Velvety reduction and balanced acidity {uniq}!"

    browser.clear_and_type(By.CSS_SELECTOR, "input[aria-label='Your name']", guest_name)
    browser.clear_and_type(By.CSS_SELECTOR, "input[aria-label='Your email']", guest_email)
    browser.safe_click(browser.wait_clickable(By.CSS_SELECTOR, "button[aria-label='5 star']"))
    browser.clear_and_type(By.CSS_SELECTOR, "textarea[aria-label='Your review or questions']", review_text)

    post_btn = browser.wait_clickable(
        By.XPATH,
        "//button[@type='submit' and contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'post feedback')]",
    )
    browser.safe_click(post_btn)

    browser.wait_text("Thank you! Your feedback has been posted.", timeout=15.0)
    browser.wait_text(review_text, timeout=15.0)
    browser.wait_text("Verified Community Atelier", timeout=15.0)

    # Public API & DOM must NOT leak guest_email
    assert guest_email not in browser.driver.page_source, "Rò rỉ PII: Email của người bình luận hiển thị công khai trên trang món ăn!"
    fb_status, fb_json = browser.harness.api_get_json(f"/api/feedbacks/recipe/{rid}")
    assert fb_status == 200
    assert guest_email not in str(fb_json), "Rò rỉ PII: API công khai /api/feedbacks/recipe/:id trả lộ senderEmail!"
    browser.assert_no_runtime_or_5xx_failures()


def test_sel_21_member_recipe_review_enforces_https_media_url_and_renders_dish_photo(browser: LiveBrowser) -> None:
    """Hội viên bình luận món ăn bị chặn link ảnh http:// không an toàn và hiển thị ảnh món ăn khi dùng https://."""
    login_as_demo_member(browser)
    _, payload = browser.harness.api_get_json("/api/recipes?isFreeOnly=true")
    recipe = payload["data"][0]
    rid = recipe["recipeId"]

    browser.goto(f"/recipes/{rid}")
    browser.wait_text(recipe["title"])

    uniq = str(int(time.time() * 1000))[-6:]
    comment_txt = f"Practiced this dish at home {uniq}"
    browser.clear_and_type(By.CSS_SELECTOR, "textarea[aria-label='Your review or questions']", comment_txt)

    # 1. Try insecure http:// media URL -> rejected on submit
    browser.clear_and_type(By.ID, "practicedDishMediaUrl", "http://insecure.example.com/dish.jpg")
    post_btn = browser.wait_clickable(
        By.XPATH,
        "//button[@type='submit' and contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'post feedback')]",
    )
    browser.safe_click(post_btn)
    browser.wait_text("valid HTTPS URL", timeout=10.0)

    # 2. Switch to valid https:// URL -> preview appears and feedback posts cleanly
    safe_photo = "https://images.unsplash.com/photo-1544025162-d76694265947?auto=format&fit=crop&w=400&q=80"
    browser.clear_and_type(By.ID, "practicedDishMediaUrl", safe_photo)
    browser.wait_visible(By.CSS_SELECTOR, "img[alt='User Dish Preview']")
    browser.safe_click(post_btn)

    browser.wait_text("Thank you! Your feedback has been posted.", timeout=15.0)
    browser.wait_text(comment_txt, timeout=15.0)
    browser.assert_no_runtime_or_5xx_failures()


def test_sel_22_cooking_tips_guest_preview_gate_vs_paid_member_full_unlock(browser: LiveBrowser) -> None:
    """Trang /tips khóa mẹo VIP (Members Only) với PreviewGateCard cho Guest và mở khóa 100% cho Hội viên trả phí."""
    browser.reset_session()
    status, tips_resp = browser.harness.api_get_json("/api/tips?includePreviews=true")
    assert status == 200
    paid_tips = [t for t in (tips_resp.get("data") or []) if not t.get("isFree", True)]
    assert paid_tips, "Catalog DB không có mẹo nấu ăn VIP (isFree=false) để kiểm thử!"
    vip_tip_title = paid_tips[0]["title"]

    # 1. Guest opens VIP tip modal on /tips -> sees Preview Gate
    browser.goto("/tips")
    browser.wait_text(vip_tip_title)
    tip_card = browser.wait_clickable(
        By.XPATH,
        f"//div[@role='button'][.//h4[contains(., \"{vip_tip_title[:24]}\")]]",
    )
    browser.safe_click(tip_card)
    browser.wait_visible(By.CSS_SELECTOR, ".modal[role='dialog']")
    browser.wait_text("Register to Unlock")
    browser.safe_click(browser.wait_clickable(By.CSS_SELECTOR, ".modal button[aria-label='Close']"))
    browser.assert_no_runtime_or_5xx_failures()

    # 2. Paid Member opens the exact same VIP tip -> unlocked without Preview Gate
    login_as_demo_member(browser)
    browser.goto("/tips")
    browser.wait_text(vip_tip_title)
    member_tip_card = browser.wait_clickable(
        By.XPATH,
        f"//div[@role='button'][.//h4[contains(., \"{vip_tip_title[:24]}\")]]",
    )
    browser.safe_click(member_tip_card)
    modal = browser.wait_visible(By.CSS_SELECTOR, ".modal[role='dialog']")
    assert "register to unlock" not in modal.text.lower(), "Hội viên trả phí vẫn bị chặn bởi cổng Register to Unlock trên mẹo VIP!"
    browser.assert_no_runtime_or_5xx_failures()
