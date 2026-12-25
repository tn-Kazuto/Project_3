"""Selenium Live Suite 06 — Contests Arena, Guest & Member Voting, Announcements Citation, & Feedback."""

from __future__ import annotations

import time

from selenium.webdriver.common.by import By
from selenium.webdriver.support.ui import WebDriverWait

from auth_helpers import login_as_demo_member, register_paid_member_via_api, login_via_ui
from conftest import LiveBrowser


def test_sel_31_contests_directory_search_filter_empty_state_and_reset(browser: LiveBrowser) -> None:
    """Trang /contests tải danh sách cuộc thi thật từ ContestService, lọc tìm kiếm không khớp và Reset Filters."""
    browser.reset_session()
    browser.goto("/contests")
    browser.wait_text("Culinary Contests")

    # Wait for contest cards or toolbar search input
    search_inputs = browser.driver.find_elements(By.CSS_SELECTOR, "input[type='search'], input[placeholder*='contest' i], input[placeholder*='search' i]")
    assert search_inputs, "Không tìm thấy ô tìm kiếm cuộc thi trên trang /contests!"
    search_inp = search_inputs[0]
    browser.driver.execute_script("arguments[0].scrollIntoView({block: 'center'});", search_inp)
    search_inp.clear()
    search_inp.send_keys("CuocThiKhongTonTaiTrenHeThong999")

    browser.wait_text("No Contests Match Your Filters", timeout=15.0)
    reset_btn = browser.wait_clickable(
        By.XPATH,
        "//button[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'reset filters')]",
    )
    browser.safe_click(reset_btn)
    WebDriverWait(browser.driver, 15.0).until(
        lambda d: "no contests match your filters" not in (d.find_element(By.TAG_NAME, "body").text or "").lower()
    )
    browser.assert_no_runtime_or_5xx_failures()


def test_sel_32_contest_guest_entry_submission_guest_vote_and_duplicate_vote_rejection(
    browser: LiveBrowser,
) -> None:
    """Guest nộp bài trên /contests/:id, bầu chọn qua modal Confirm Guest Vote, và bị chặn bầu trùng email."""
    browser.reset_session()
    status, contests_resp = browser.harness.api_get_json("/api/contests?activeOnly=true")
    assert status == 200
    active_contests = contests_resp.get("data") or []
    assert active_contests, "Database không có cuộc thi đang mở (activeOnly=true)!"

    target_contest = active_contests[0]
    contest_id = target_contest["contestId"]
    contest_type = target_contest["contestType"]

    browser.goto(f"/contests/{contest_id}")
    browser.wait_text(target_contest["title"])

    submit_btn = browser.wait_clickable(
        By.XPATH,
        "//button[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'submit your entry')]",
        timeout=15.0,
    )
    browser.safe_click(submit_btn)

    uniq = str(int(time.time() * 1000))[-6:]
    entry_title = f"Selenium Consomme {uniq}"

    browser.clear_and_type(By.CSS_SELECTOR, ".modal input[placeholder='e.g. John Doe']", f"Guest Chef {uniq}")
    browser.clear_and_type(By.CSS_SELECTOR, ".modal input[placeholder='john@example.com']", f"chef.{uniq}@guest.test")
    title_inputs = [
        inp for inp in browser.driver.find_elements(By.CSS_SELECTOR, ".modal input[type='text']")
        if "John Doe" not in (inp.get_attribute("placeholder") or "")
    ]
    assert title_inputs
    title_inputs[0].clear()
    title_inputs[0].send_keys(entry_title)

    textareas = browser.driver.find_elements(By.CSS_SELECTOR, ".modal textarea")
    if contest_type == "RECIPE":
        textareas[0].send_keys("- 500ml clarified duck stock\n- 20g black winter truffle")
        textareas[1].send_keys("Step 1: Simmer raft gently at 88C for 60 minutes.")
    else:
        textareas[0].send_keys("Wrap washed herbs in damp linen inside an airtight glass container.")

    browser.safe_click(browser.wait_clickable(By.CSS_SELECTOR, ".modal form button[type='submit']"))
    browser.wait_text("Submission Received!", timeout=15.0)

    # Close submission modal or reload contest detail so leaderboard card is clean
    browser.goto(f"/contests/{contest_id}")
    browser.wait_text(entry_title, timeout=15.0)

    # Guest clicks Vote on the newly submitted entry card -> Confirm Guest Vote modal
    vote_btn = browser.wait_clickable(
        By.XPATH,
        f"//div[contains(@class,'card')][.//h3[contains(., \"{entry_title}\")]]//button[normalize-space(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'))='vote']",
    )
    browser.safe_click(vote_btn)
    browser.wait_text("Confirm Guest Vote")

    voter_email = f"guest.voter.{uniq}@selenium.test"
    browser.clear_and_type(By.CSS_SELECTOR, ".modal input[placeholder='e.g. guest@example.com']", voter_email)
    browser.safe_click(
        browser.wait_clickable(
            By.XPATH,
            "//div[contains(@class,'modal')]//button[@type='submit' and contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'cast my vote')]",
        )
    )
    browser.wait_text("guest vote has been verified and recorded", timeout=15.0)

    # Verify entry persisted without PII email leak & attempt duplicate Guest email vote via API -> rejected (400/409)
    ent_status, entries_json = browser.harness.api_get_json(f"/api/contests/{contest_id}/community-entries")
    assert ent_status == 200
    matched = next((e for e in (entries_json.get("data") or []) if e.get("title") == entry_title), None)
    assert matched is not None
    assert matched.get("submitterEmail", "") == "", "Rò rỉ PII: community-entries trả lộ email người dự thi!"

    dup_status, _ = browser.harness.api_request_json(
        "POST",
        f"/api/contests/entries/{matched['entryId']}/vote",
        body={"guestEmail": voter_email},
    )
    assert dup_status in (400, 409), f"LỖI CHỐNG GIAN LẬN BẦU CHỌN: Cùng 1 email Guest bầu chọn 2 lần vẫn nhận HTTP {dup_status}!"
    browser.assert_no_runtime_or_5xx_failures()


def test_sel_33_contest_authenticated_member_entry_one_click_vote_and_sort_toggle(browser: LiveBrowser) -> None:
    """Hội viên đăng nhập nộp bài dự thi tự gắn danh tính, bầu chọn 1-click (Voted) và đổi thứ tự bảng xếp hạng."""
    member = register_paid_member_via_api(browser, prefix="arena_mbr")
    login_via_ui(browser, member["email"], member["password"], reset=True)

    _, contests_resp = browser.harness.api_get_json("/api/contests?activeOnly=true")
    target = contests_resp["data"][0]
    cid = target["contestId"]

    browser.goto(f"/contests/{cid}")
    browser.wait_text(target["title"])

    submit_btn = browser.wait_clickable(
        By.XPATH,
        "//button[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'submit your entry')]",
    )
    browser.safe_click(submit_btn)

    uniq = str(int(time.time() * 1000))[-6:]
    entry_title = f"Member Souffle {uniq}"
    title_inp = browser.wait_visible(By.CSS_SELECTOR, ".modal input[type='text']")
    title_inp.clear()
    title_inp.send_keys(entry_title)

    textareas = browser.driver.find_elements(By.CSS_SELECTOR, ".modal textarea")
    if target["contestType"] == "RECIPE":
        textareas[0].send_keys("- 4 organic egg whites\n- 120g Valrhona 70% dark chocolate")
        textareas[1].send_keys("Fold meringue in thirds and bake at 190C for 11 minutes.")
    else:
        textareas[0].send_keys("Brush ramekins upward with chilled butter and caster sugar for straight souffle rise.")

    browser.safe_click(browser.wait_clickable(By.CSS_SELECTOR, ".modal form button[type='submit']"))
    browser.wait_text("Submission Received!", timeout=15.0)

    browser.goto(f"/contests/{cid}")
    browser.wait_text(entry_title, timeout=15.0)

    # 1-click Member vote (no guest email modal!)
    vote_btn = browser.wait_clickable(
        By.XPATH,
        f"//div[contains(@class,'card')][.//h3[contains(., \"{entry_title}\")]]//button[normalize-space(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'))='vote']",
    )
    browser.safe_click(vote_btn)
    browser.wait_text("community vote has been recorded", timeout=15.0)

    # Toggle sort order button: Most Voted First <-> Newest Submissions
    sort_btn = browser.wait_clickable(
        By.XPATH,
        "//button[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'order:')]",
    )
    browser.safe_click(sort_btn)
    browser.wait_text("Newest Submissions", timeout=10.0)
    browser.assert_no_runtime_or_5xx_failures()


def test_sel_34_announcements_category_filters_and_hash_citation_certificate_modal(browser: LiveBrowser) -> None:
    """Trang /announcements lọc Hall of Fame Winners / Official Bulletins và tự mở bằng khen khi truy cập #dispatch-<id>."""
    browser.reset_session()
    status, ann_resp = browser.harness.api_get_json("/api/announcements")
    assert status == 200
    items = ann_resp.get("data") or []
    assert items, "Database không có thông báo nào trên /api/announcements!"

    browser.goto("/announcements")
    browser.wait_visible(By.CSS_SELECTOR, "section.ann-toolbar", timeout=15.0)

    for tab_label in ("Hall of Fame Winners", "Official Bulletins", "All Dispatches"):
        tab_btn = browser.wait_clickable(
            By.XPATH,
            f"//button[@role='tab' and contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), '{tab_label.lower()}')]",
        )
        browser.safe_click(tab_btn)

    # Deep-link #dispatch-<id> opens AnnouncementCitationModal and its Close [Esc] button MUST be visible inside viewport!
    first_ann = items[0]
    browser.goto(f"/announcements#dispatch-{first_ann['announcementId']}")
    browser.driver.refresh()
    dialog = browser.wait_visible(By.CSS_SELECTOR, "[aria-labelledby='ann-citation-heading']", timeout=15.0)
    assert first_ann["title"].lower() in dialog.text.lower()

    close_rect = browser.driver.execute_script(
        """
        const btn = Array.from(document.querySelectorAll("[aria-labelledby='ann-citation-heading'] button"))
          .find(b => (b.textContent || '').toLowerCase().includes('close'));
        if (!btn) return null;
        const r = btn.getBoundingClientRect();
        return { top: Math.round(r.top), bottom: Math.round(r.bottom), text: btn.textContent.trim() };
        """
    )
    assert close_rect is not None, "Không tìm thấy nút Close [Esc] trong AnnouncementCitationModal!"
    assert close_rect["top"] >= 0, (
        f"PHÁT HIỆN BUG GIAO DIỆN CSS TRÊN /announcements: Modal bằng khen (.ann-modal-backdrop dùng display:flex + align-items:center) "
        f"đẩy nút '{close_rect['text']}' tràn lên toạ độ âm (top={close_rect['top']}px < 0) ngoài tầm nhìn và không thể cuộn chuột lên để bấm đóng!"
    )
    close_btn = browser.wait_clickable(
        By.XPATH,
        "//div[@aria-labelledby='ann-citation-heading']//button[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'close')]",
    )
    browser.safe_click(close_btn)
    browser.assert_no_runtime_or_5xx_failures()


def test_sel_35_authenticated_member_website_feedback_binds_member_identity_to_community_db(
    browser: LiveBrowser,
) -> None:
    """Hội viên đăng nhập gửi góp ý trên /feedback tự động điền thông tin tài khoản mà không bắt nhập lại Name/Email."""
    login_as_demo_member(browser)
    browser.goto("/feedback")
    browser.wait_text("Submitting as registered member:")

    uniq = str(int(time.time() * 1000))[-6:]
    browser.clear_and_type(
        By.CSS_SELECTOR,
        "form textarea",
        f"Member suggestion {uniq}: weekend sauce masterclass series.",
    )
    browser.safe_click(browser.wait_clickable(By.CSS_SELECTOR, "form button[type='submit']"))
    browser.wait_text("Feedback Received!", timeout=15.0)
    browser.assert_no_runtime_or_5xx_failures()
