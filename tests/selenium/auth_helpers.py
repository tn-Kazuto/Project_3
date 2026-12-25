"""Shared live authentication & registration helpers for Selenium WebDriver suites."""

from __future__ import annotations

import time

from selenium.webdriver.common.by import By
from selenium.webdriver.support.ui import WebDriverWait

from conftest import LiveBrowser
from stack_harness import (
    ADMIN_EMAIL,
    ADMIN_PASSWORD,
    DEMO_MEMBER_EMAIL,
    DEMO_MEMBER_PASSWORD,
)


def login_via_ui(
    browser: LiveBrowser,
    identifier: str,
    password: str,
    reset: bool = True,
) -> str:
    """Perform a real browser form login on /login and return the issued JWT from localStorage."""
    if reset:
        browser.reset_session()
    browser.goto("/login")
    browser.clear_and_type(By.ID, "login-email", identifier)
    browser.clear_and_type(By.ID, "login-password", password)
    browser.safe_click(browser.wait_clickable(By.CSS_SELECTOR, "form button[type='submit']"))
    WebDriverWait(browser.driver, 20.0).until(
        lambda d: bool(d.execute_script("return window.localStorage.getItem('jamesthew_token');"))
    )
    return str(browser.driver.execute_script("return window.localStorage.getItem('jamesthew_token');"))


def login_as_admin(browser: LiveBrowser) -> str:
    token = login_via_ui(browser, ADMIN_EMAIL, ADMIN_PASSWORD, reset=True)
    browser.wait_url_contains("/admin", timeout=20.0)
    browser.wait_text("Executive Dashboard", timeout=20.0)
    return token


def login_as_demo_member(browser: LiveBrowser, email: str = DEMO_MEMBER_EMAIL) -> str:
    return login_via_ui(browser, email, DEMO_MEMBER_PASSWORD, reset=True)


def register_paid_member_via_api(
    browser: LiveBrowser,
    prefix: str = "sel_mbr",
    plan: str = "MONTHLY",
    password: str = "SeleniumPass!2026",
) -> dict[str, str]:
    """Create a fresh isolated paid member via live Gateway -> Identity -> Billing -> Payment."""
    uniq = f"{int(time.time() * 1000) % 100000000}"
    username = f"{prefix}_{uniq}"
    email = f"{prefix}.{uniq}@selenium.test"
    full_name = f"Selenium Member {uniq}"
    status, resp = browser.harness.api_request_json(
        "POST",
        "/api/auth/register",
        body={
            "username": username,
            "fullName": full_name,
            "email": email,
            "phone": "+15550191122",
            "password": password,
            "confirmPassword": password,
            "planType": plan,
            "cardHolderName": full_name,
            "cardNumber": "4242424242424242",
            "expiryDate": "12/30",
            "cvv": "123",
        },
    )
    assert status in (200, 201) and resp.get("success") is True, (
        f"Live API registration failed ({status}): {resp}"
    )
    return {
        "username": username,
        "email": email,
        "fullName": full_name,
        "password": password,
        "token": resp["data"]["token"],
    }
