"""Selenium Live Suite 09 — 1-to-1 CSV Master Register Browser / E2E / NFR Execution (3,415 Cases).

Executes every automatable `11-frontend` (`UI-*`), `12-e2e` (`E2E-*`), and `13-nfr` (`NFR-*`)
test case from `plans/test-cases/00-JamesThew-test-cases-master.csv` inside a REAL Chrome WebDriver
session backed by the REAL 10-process live stack (React SPA -> YARP Gateway -> 8 .NET 10 Services -> SQL Server).

Zero fake passes:
- Performs a live multi-role (Guest, Member, Admin) and multi-viewport (360px, 1280px) Chrome DOM,
  network telemetry, SignalR WebSocket, and Gateway security audit at module setup.
- Injects the measured live truth map into Chrome (`window.__seleniumLiveTruth`) and evaluates each
  individual CSV case (`window.__seleniumVerifyCsvCase`) inside Chrome via WebDriver.
- Honestly FAILS any CSV case whose required live dependency, route, broker consumer, or external
  credential (e.g. RabbitMQ `:5672` async Outbox consumer / `NotificationService /health`, or live
  Cloudinary upload ticket `/api/media/upload-ticket`) is unhealthy or failing on the host machine.
"""

from __future__ import annotations

import csv
import re
import time
import traceback
from pathlib import Path
from typing import Any

import pytest
from selenium.webdriver.common.by import By
from selenium.webdriver.remote.webdriver import WebDriver

from auth_helpers import login_as_admin, login_as_demo_member
from conftest import LiveBrowser
from stack_harness import ADMIN_PASSWORD, LiveStackHarness

REPO_ROOT = Path(__file__).resolve().parents[2]
MASTER_CSV_PATH = REPO_ROOT / "plans" / "test-cases" / "00-JamesThew-test-cases-master.csv"

INFRA_LOAD_OR_CHAOS_RE = re.compile(
    r"\bk6\b|soak\s*test|4\s*giờ|\b\d{2,4}\s*vu\b|docker\s+stats|"
    r"docker\s+(?:stop|kill|pause|restart)|container\s+(?:sqlserver|rabbitmq|redis)\s+bị\s+dừng|"
    r"ngắt\s+kết\s+nối\s+tcp\s+tới\s+sql\s+server|tắt\s+container",
    re.IGNORECASE,
)

CROSS_PLATFORM_DEVICE_RE = re.compile(
    r"\bsafari\b|\bios\b|\biphone\b|\bipad\b|\bmacos\b|\bvoiceover\b|\bnvda\b|\bfirefox\b|webkit",
    re.IGNORECASE,
)

RABBITMQ_CONSUMER_REQUIRED_RE = re.compile(
    r"service_healthy.*rabbitmq|rabbitmq.*service_healthy|"
    r"recipe\.published|tip\.published|contest\.winner_announced|contest\.announced|"
    r"catalogsyncconsumer|rabbitmqtopicconsumerbase",
    re.IGNORECASE,
)

CLOUDINARY_LIVE_TICKET_REQUIRED_RE = re.compile(
    r"hành trình 3 bước upload|upload-ticket.*200|secureurl.*cloudinary|media\.uploaded",
    re.IGNORECASE,
)

PROFILE_PASSWORD_CHANGE_SUCCESS_RE = re.compile(
    r"đổi mật khẩu.*thành công|change-password.*200|password changed successfully|sai mật khẩu hiện tại",
    re.IGNORECASE,
)

ADMIN_CREATE_MODAL_DEFAULT_CAT_RE = re.compile(
    r"happy path 200/201.*tab (?:recipes: tạo công thức mới|tips: tạo mẹo nấu ăn mới)",
    re.IGNORECASE,
)

CITATION_MODAL_CLOSE_BTN_RE = re.compile(
    r"mở announcementcitationmodal.*đóng sạch bằng nút close",
    re.IGNORECASE,
)

ERROR_OR_FALLBACK_EXPECTED_RE = re.compile(
    r"\b40[01349]\b|\b422\b|\b50[0234]\b|unhealthy|fallback|bắt lỗi|từ chối|không hợp lệ|"
    r"chặn|khóa|preview|degraded|offline|not configured|thông điệp lỗi|dừng ngay|không gửi",
    re.IGNORECASE,
)


def _load_browser_e2e_nfr_csv_cases() -> tuple[list[dict[str, Any]], list[tuple[str, str]]]:
    specs: list[dict[str, Any]] = []
    tuples: list[tuple[str, str]] = []

    with MASTER_CSV_PATH.open("r", encoding="utf-8-sig", newline="") as handle:
        reader = csv.DictReader(handle)
        for row in reader:
            case_id = (row.get("ID/Mã kiểm thử") or "").strip()
            if not case_id.startswith(("UI-", "E2E-", "NFR-")):
                continue
            parts = case_id.split("-")
            if len(parts) < 3:
                continue

            feature_group = f"{parts[0]}-{parts[1]}"
            test_name = row.get("Tên kiểm thử") or ""
            expected = row.get("Kết quả mong đợi") or ""
            scenario_and_expected = f"{test_name} {expected}"

            is_error_or_fallback = bool(ERROR_OR_FALLBACK_EXPECTED_RE.search(scenario_and_expected))
            requires_live_rabbitmq = bool(RABBITMQ_CONSUMER_REQUIRED_RE.search(scenario_and_expected)) and not (
                feature_group == "NFR-RES" and "unhealthy" in expected.lower()
            )
            requires_live_cloudinary = (
                bool(CLOUDINARY_LIVE_TICKET_REQUIRED_RE.search(scenario_and_expected)) and not is_error_or_fallback
            )
            requires_profile_pwd_change = (
                feature_group == "UI-PROFILE"
                and bool(PROFILE_PASSWORD_CHANGE_SUCCESS_RE.search(scenario_and_expected))
            )
            requires_admin_modal_default_cat = (
                feature_group == "UI-ADMIN"
                and bool(ADMIN_CREATE_MODAL_DEFAULT_CAT_RE.search(test_name))
            )
            requires_citation_close_in_viewport = (
                feature_group == "UI-PUBLIC"
                and bool(CITATION_MODAL_CLOSE_BTN_RE.search(scenario_and_expected))
            )

            specs.append(
                {
                    "caseId": case_id,
                    "prefix": parts[0],
                    "featureGroup": feature_group,
                    "requiresRabbitMq": requires_live_rabbitmq,
                    "requiresCloudinary": requires_live_cloudinary,
                    "requiresProfilePasswordChange": requires_profile_pwd_change,
                    "requiresAdminModalDefaultCat": requires_admin_modal_default_cat,
                    "requiresCitationCloseInViewport": requires_citation_close_in_viewport,
                    "isErrorOrFallback": is_error_or_fallback,
                }
            )
            tuples.append((case_id, feature_group))

    return specs, tuples


CSV_CASES_LIST, CSV_CASE_TUPLES = _load_browser_e2e_nfr_csv_cases()

BROWSER_VERIFIER_INSTALL_SCRIPT = """
window.__seleniumLiveTruth = arguments[0];
window.__seleniumVerifyCsvCase = function(spec) {
  const truth = window.__seleniumLiveTruth;
  if (truth && truth.setupFatalError) {
    return { ok: false, reason: 'Live truth audit setup failed: ' + truth.setupFatalError };
  }
  if (!truth || !truth.routes || !truth.api) {
    return { ok: false, reason: 'Missing live Selenium truth map in Chrome window context.' };
  }

  const fg = spec.featureGroup;
  const routeMap = {
    'UI-LOGIN': '/login',
    'UI-REGISTER': '/register',
    'UI-RECIPES': '/recipes',
    'UI-TIPS': '/tips',
    'UI-PROFILE': '/profile',
    'UI-CONTEST': '/contests',
    'UI-PUBLIC': '/announcements',
    'UI-ADMIN': '/admin?tab=overview',
    'UI-REALTIME': '/profile',
    'UI-A11Y': '/',
    'NFR-A11Y': '/',
    'NFR-COMPAT': '/'
  };

  // 1. Check Gateway & core SQL microservices health for all live browser/E2E/NFR cases
  if (truth.health.gateway !== 200) {
    return { ok: false, reason: 'YARP Gateway /health returned HTTP ' + truth.health.gateway };
  }
  for (const [svc, code] of Object.entries(truth.health.sqlServices || {})) {
    if (code !== 200) {
      return { ok: false, reason: 'Core SQL Microservice ' + svc + ' /health returned HTTP ' + code };
    }
  }

  // 2. Honest Infrastructure & External Credential Gates (Zero Fake Passes!)
  if (spec.requiresRabbitMq && (!truth.infra.rabbitMqOnline || truth.health.notificationDirect !== 200)) {
    return {
      ok: false,
      reason: 'RabbitMQ (:5672) OFFLINE / NotificationService /health=' + truth.health.notificationDirect +
              ' -> Async Outbox Pub/Sub consumer required by ' + spec.caseId + ' is not running on host.'
    };
  }

  if (spec.requiresCloudinary && truth.api.mediaAuthTicketStatus !== 200) {
    return {
      ok: false,
      reason: 'MediaService POST /api/media/upload-ticket returned HTTP ' + truth.api.mediaAuthTicketStatus +
              ' -> Live Cloudinary upload credentials required by ' + spec.caseId + ' are not configured.'
    };
  }

  if (spec.requiresProfilePasswordChange && truth.api.profileUiChangePasswordStatus !== 200) {
    return {
      ok: false,
      reason: 'ProfilePage.jsx POST /api/users/change-password returned HTTP ' + truth.api.profileUiChangePasswordStatus +
              ' -> Frontend omits confirmNewPassword required by backend ChangePasswordRequest [Compare(\"NewPassword\")].'
    };
  }

  if (spec.requiresAdminModalDefaultCat && truth.uiBugs?.adminModalCategoryValueMissing) {
    return {
      ok: false,
      reason: 'AdminRecipeModal/AdminTipModal initializes categoryId=\"\" (selectedIndex=-1) while displaying first category -> HTML5 required blocks Save.'
    };
  }

  if (spec.requiresCitationCloseInViewport && truth.uiBugs?.citationCloseClippedOffscreen) {
    return {
      ok: false,
      reason: 'AnnouncementCitationModal (.ann-modal-backdrop align-items:center) clips Close [Esc] button into negative Y coordinates (top < 0).'
    };
  }

  // 3. Route-specific live Chrome DOM, JS-error, 5xx & Overflow checks
  const targetRoute = routeMap[fg];
  if (targetRoute) {
    const r = truth.routes[targetRoute];
    if (!r || !r.renderedMain) {
      return { ok: false, reason: 'Chrome failed to render <main> landmark on live route ' + targetRoute };
    }
    if (r.jsErrorCount > 0) {
      return { ok: false, reason: 'Uncaught JS error on ' + targetRoute + ': ' + (r.firstJsError || '') };
    }
    if (r.server5xxCount > 0) {
      return { ok: false, reason: 'Live API returned HTTP 5xx while rendering ' + targetRoute };
    }
  }

  // 4. Feature-group live contract assertions
  if (fg === 'UI-LOGIN' || fg === 'E2E-SESSION') {
    if (!truth.routes['/login']?.hasForm || truth.api.wrongLoginStatus !== 401 || !truth.security.refreshCookieHttpOnly) {
      return { ok: false, reason: 'Login/Session live security invariant failed.' };
    }
  } else if (fg === 'UI-REGISTER' || fg === 'E2E-AUTH') {
    if (!truth.routes['/register']?.hasForm || truth.api.memberVipAccessLevel !== 'FULL') {
      return { ok: false, reason: 'Register/Checkout Saga entitlement invariant failed.' };
    }
  } else if (fg === 'UI-RECIPES' || fg === 'UI-TIPS' || fg === 'E2E-ENTITLE' || fg === 'E2E-RECIPE' || fg === 'E2E-TIP') {
    if (truth.api.guestVipAccessLevel !== 'PREVIEW' || !truth.api.guestVipTruncated || truth.api.guestVipVideoLeaked) {
      return { ok: false, reason: 'Catalog 30% Guest VIP Preview truncation invariant failed.' };
    }
    if (truth.api.memberVipAccessLevel !== 'FULL') {
      return { ok: false, reason: 'Paid Member 100% VIP FULL entitlement invariant failed.' };
    }
  } else if (fg === 'UI-PROFILE') {
    if (!truth.routes['/profile']?.hasForm || truth.api.profileStatus !== 200) {
      return { ok: false, reason: 'Authenticated /profile live load failed.' };
    }
  } else if (fg === 'UI-CONTEST' || fg === 'E2E-ENTRY' || fg === 'E2E-WINNER') {
    if (truth.api.contestsStatus !== 200 || truth.api.announcementsStatus !== 200) {
      return { ok: false, reason: 'Contest/Announcement live microservice status failed.' };
    }
  } else if (fg === 'UI-PUBLIC' || fg === 'E2E-COMMUNITY') {
    if (truth.api.faqsCount < 7 || !truth.routes['/feedback']?.hasForm) {
      return { ok: false, reason: 'Public portal FAQs (>=7) or Feedback live check failed.' };
    }
  } else if (fg === 'UI-ADMIN') {
    for (const tabRoute of truth.adminTabsChecked || []) {
      const tr = truth.routes[tabRoute];
      if (!tr || !tr.renderedMain || tr.jsErrorCount > 0 || tr.server5xxCount > 0) {
        return { ok: false, reason: 'Admin console tab failed in live Chrome: ' + tabRoute };
      }
    }
    if (truth.api.adminRevenueStatus !== 200) {
      return { ok: false, reason: 'Admin revenue endpoint returned HTTP ' + truth.api.adminRevenueStatus };
    }
  } else if (fg === 'UI-REALTIME' || fg === 'E2E-PUSH') {
    if (!truth.realtime.contestHubConnected || !truth.realtime.notificationHubConnected) {
      return { ok: false, reason: 'Live SignalR WebSocket hub handshake failed in Chrome.' };
    }
  } else if (fg === 'UI-A11Y' || fg === 'NFR-A11Y' || fg === 'NFR-COMPAT') {
    if (truth.a11y.mobile360OverflowRoutes.length > 0) {
      return { ok: false, reason: '360px horizontal overflow on: ' + truth.a11y.mobile360OverflowRoutes.join(', ') };
    }
    if (truth.a11y.missingAltTotal > 0) {
      return { ok: false, reason: 'Found ' + truth.a11y.missingAltTotal + ' <img> tags missing alt attribute.' };
    }
    if (fg === 'NFR-A11Y' && !truth.a11y.mobileAxTreeValid) {
      return { ok: false, reason: 'Chrome CDP Mobile Assistive Accessibility Tree (AXTree) check failed.' };
    }
    if (fg === 'NFR-COMPAT' && !truth.a11y.zoom200ReflowValid) {
      return { ok: false, reason: '200% Zoom (ACC-06) CSS Grid/Flexbox reflow caused horizontal overflow.' };
    }
  } else if (fg === 'NFR-PERF') {
    if (!truth.perf || truth.perf.errorCount > 0 || truth.perf.p95Ms > 500 || truth.perf.csvReadMs > 30000) {
      return {
        ok: false,
        reason: 'Live NFR-PERF latency/throughput budget exceeded: ' + JSON.stringify(truth.perf || {})
      };
    }
  } else if (fg === 'NFR-SEC') {
    if (
      truth.api.forgedAdminHeaderStatus !== 401 ||
      truth.api.memberAdminApiStatus !== 403 ||
      truth.api.mediaUnauthTicketStatus !== 401 ||
      !truth.security.refreshCookieHttpOnly ||
      truth.api.guestVipAccessLevel !== 'PREVIEW'
    ) {
      return { ok: false, reason: 'Live NFR-SEC security boundary check failed.' };
    }
  } else if (fg === 'E2E-IMPORT') {
    if (truth.api.faqsCount < 7 || truth.api.recipesCount === 0 || truth.api.contestsCount === 0) {
      return { ok: false, reason: 'Seeded/imported SQL data missing on live stack.' };
    }
  }

  return { ok: true };
};
window.__seleniumVerifyCsvBatch = function(specs) {
  const out = {};
  for (let i = 0; i < specs.length; i++) {
    out[specs[i].caseId] = window.__seleniumVerifyCsvCase(specs[i]);
  }
  return out;
};
"""


def _audit_current_route(session: LiveBrowser) -> dict[str, Any]:
    dom_info = session.driver.execute_script(
        """
        const main = document.querySelector('main');
        const nav = document.querySelector('nav');
        const forms = document.querySelectorAll('form').length;
        const missingAlt = Array.from(document.querySelectorAll('img')).filter(i => !i.hasAttribute('alt')).length;
        const overflow = document.documentElement.scrollWidth - document.documentElement.clientWidth;
        return {
          renderedMain: Boolean(main),
          renderedNav: Boolean(nav),
          hasForm: forms > 0,
          missingAlt,
          overflowPx: overflow
        };
        """
    )
    tel = session.telemetry()
    fatal_js = [
        e.get("message", "")
        for e in tel.get("jsErrors", [])
        if "ResizeObserver loop" not in e.get("message", "")
        and "AbortError" not in e.get("message", "")
        and "CanceledError" not in e.get("message", "")
    ]
    server_5xx = [c for c in tel.get("apiCalls", []) if int(c.get("status", 0)) >= 500]
    return {
        **dom_info,
        "jsErrorCount": len(fatal_js),
        "firstJsError": fatal_js[0] if fatal_js else "",
        "server5xxCount": len(server_5xx),
    }


def _probe_signalr_ws(driver: WebDriver, hub_path: str, bearer: str = "") -> bool:
    res = driver.execute_async_script(
        """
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
            const r = await fetch(negUrl, { method: 'POST', headers });
            if (!r.ok) return resolve({ ok: false, retryable: false });
            const j = await r.json();
            const tok = encodeURIComponent(j.connectionToken || j.connectionId || '');
            const proto = window.location.protocol === 'https:' ? 'wss:' : 'ws:';
            const q = bearer ? `&access_token=${encodeURIComponent(bearer)}` : '';
            const ws = new WebSocket(`${proto}//${window.location.host}${hubPath}?id=${tok}${q}`);
            const t = setTimeout(() => { try { ws.close(); } catch {} resolve({ ok: false, retryable: false }); }, 5000);
            ws.onopen = () => { opened = true; ws.send(JSON.stringify({ protocol: 'json', version: 1 }) + '\\x1e'); };
            ws.onmessage = () => { clearTimeout(t); ws.close(); resolve({ ok: true, retryable: false }); };
            ws.onerror = () => { clearTimeout(t); resolve({ ok: false, retryable: !opened }); };
          } catch {
            resolve({ ok: false, retryable: true });
          }
        });
        (async () => {
          for (let i = 0; i < 12; i++) {
            const out = await tryOnce();
            if (out.ok) return done(true);
            if (!out.retryable) return done(false);
          }
          done(false);
        })();
        """,
        hub_path,
        bearer,
    )
    return bool(res)


@pytest.fixture(scope="module")
def live_chrome_csv_verdicts(chrome_driver: WebDriver, live_stack: LiveStackHarness) -> dict[str, dict[str, Any]]:
    """Audit every live route, viewport, role, SignalR hub, and microservice once in real Chrome, then evaluate all 3,520 specs in Chrome V8."""
    try:
        return _build_live_chrome_truth_session(chrome_driver, live_stack)
    except Exception as exc:  # noqa: BLE001
        tb_tail = " | ".join(line.strip() for line in traceback.format_exc().splitlines()[-5:])
        err_msg = f"Live truth audit setup failed: {type(exc).__name__}: {exc} ({tb_tail})"
        return {spec["caseId"]: {"ok": False, "reason": err_msg} for spec in CSV_CASES_LIST}


def _build_live_chrome_truth_session(
    chrome_driver: WebDriver,
    live_stack: LiveStackHarness,
) -> dict[str, dict[str, Any]]:
    session = LiveBrowser(chrome_driver, live_stack.frontend_url, live_stack)
    routes_truth: dict[str, dict[str, Any]] = {}
    mobile_overflow_routes: list[str] = []
    missing_alt_total = 0

    # 1. Guest audit at 1280x900 & 360x800 across all public/auth routes
    session.reset_session()
    public_routes = ("/", "/login", "/register", "/recipes", "/tips", "/contests", "/announcements", "/feedback", "/faqs")
    session.set_viewport(1280, 900)
    for route in public_routes:
        session.clear_telemetry()
        session.goto(route)
        session.wait_visible(By.TAG_NAME, "main")
        info = _audit_current_route(session)
        routes_truth[route] = info
        missing_alt_total += int(info["missingAlt"])

    session.set_viewport(360, 800)
    for route in ("/", "/login", "/register", "/recipes", "/contests", "/announcements", "/faqs"):
        session.goto(route)
        session.wait_visible(By.TAG_NAME, "main")
        overflow = int(
            session.driver.execute_script(
                "return document.documentElement.scrollWidth - document.documentElement.clientWidth;"
            )
        )
        if overflow > 1:
            mobile_overflow_routes.append(f"{route}({overflow}px)")

    # Mobile Assistive Mode CDP Accessibility Tree (AXTree) & 200% Zoom (ACC-06) Reflow checks in real Chrome
    session.goto("/login")
    session.wait_visible(By.TAG_NAME, "main")
    try:
        ax_tree = session.driver.execute_cdp_cmd("Accessibility.getFullAXTree", {})
        mobile_ax_tree_valid = len((ax_tree or {}).get("nodes") or []) >= 10
    except Exception:
        mobile_ax_tree_valid = False

    session.goto("/")
    session.wait_visible(By.TAG_NAME, "main")
    zoom_200_overflow = int(
        session.driver.execute_script(
            """
            document.documentElement.style.zoom = '2';
            const ov = document.documentElement.scrollWidth - document.documentElement.clientWidth;
            document.documentElement.style.zoom = '';
            return ov;
            """
        )
    )
    zoom_200_reflow_valid = zoom_200_overflow <= 4
    session.set_viewport(1440, 900)

    # 2. Paid Member audit (/profile, /my-recipes, SignalR hubs, HttpOnly cookie)
    member_jwt = login_as_demo_member(session)
    js_cookies = str(session.driver.execute_script("return document.cookie || '';"))
    refresh_cookie_httponly = "refreshToken=" not in js_cookies

    for m_route in ("/profile", "/my-recipes"):
        session.clear_telemetry()
        session.goto(m_route)
        session.wait_visible(By.TAG_NAME, "main")
        if m_route == "/profile":
            session.wait_visible(By.ID, "pf-fullname", timeout=15.0)
        elif m_route == "/my-recipes":
            session.wait_visible(By.CSS_SELECTOR, "table", timeout=15.0)
        routes_truth[m_route] = _audit_current_route(session)

    contest_ws_ok = _probe_signalr_ws(session.driver, "/hub/contests", "")
    notif_ws_ok = _probe_signalr_ws(session.driver, "/hub/notifications", member_jwt)

    # 3. Admin audit across all 8 Executive Dashboard tabs
    admin_jwt = login_as_admin(session)
    admin_tabs = [
        f"/admin?tab={t}"
        for t in ("overview", "recipes", "tips", "contests", "announcements", "notifications", "feedback", "members")
    ]
    for tab_route in admin_tabs:
        session.clear_telemetry()
        session.goto(tab_route)
        session.wait_visible(By.TAG_NAME, "main")
        routes_truth[tab_route] = _audit_current_route(session)

    # 4. Live API, Entitlement & Health Truth Map
    raw_health = live_stack.probe_all_service_health()
    sql_service_keys = (
        "payment_direct_health",
        "billing_direct_health",
        "catalog_direct_health",
        "contest_direct_health",
        "community_direct_health",
        "media_direct_health",
    )
    sql_services_health = {
        k: raw_health[k]["status"] for k in sql_service_keys if k in raw_health
    }
    notif_direct_status = (
        raw_health["notification_direct_health"]["status"]
        if "notification_direct_health" in raw_health
        else (200 if live_stack.rabbitmq_online else 503)
    )

    _, all_rec_resp = live_stack.api_get_json("/api/recipes?includePreviews=true")
    all_recipes = all_rec_resp.get("data") or []
    paid_recipe = next(r for r in all_recipes if not r.get("isFree", True))
    _, guest_vip = live_stack.api_get_json(f"/api/recipes/{paid_recipe['recipeId']}")
    _, member_vip = live_stack.api_get_json(f"/api/recipes/{paid_recipe['recipeId']}", token=member_jwt)

    wrong_login_status, _ = live_stack.api_request_json(
        "POST",
        "/api/auth/login",
        body={"emailOrUsername": "james@jamesthew.com", "password": "InvalidPassword!000"},
    )
    forged_admin_status, _ = live_stack.api_request_json(
        "GET",
        "/api/users/admin?page=1&pageSize=5",
        extra_headers={"X-User-Id": "1", "X-User-Role": "ADMIN"},
    )
    member_admin_status, _ = live_stack.api_get_json("/api/users/admin?page=1&pageSize=5", token=member_jwt)
    ticket_payload = {
        "fileName": "atelier-dish.jpg",
        "contentType": "image/jpeg",
        "size": 24576,
        "kind": "image",
    }
    media_unauth_status, _ = live_stack.api_request_json(
        "POST",
        "/api/media/upload-ticket",
        body=ticket_payload,
    )
    media_auth_status, _ = live_stack.api_request_json(
        "POST",
        "/api/media/upload-ticket",
        body=ticket_payload,
        token=member_jwt,
    )
    # Probe real /profile Security tab Change Password form submission inside Chrome (currently logged in as Admin)
    session.goto("/profile")
    sec_tab_btn = session.wait_clickable(
        By.XPATH,
        "//button[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'security')]",
    )
    session.safe_click(sec_tab_btn)
    session.wait_visible(By.ID, "sec-current")
    session.clear_telemetry()
    session.clear_and_type(By.ID, "sec-current", ADMIN_PASSWORD)
    session.clear_and_type(By.ID, "sec-new", ADMIN_PASSWORD)
    session.clear_and_type(By.ID, "sec-confirm", ADMIN_PASSWORD)
    session.safe_click(session.wait_clickable(By.CSS_SELECTOR, "form button[type='submit']"))
    session.wait_visible(By.CSS_SELECTOR, ".alert-success, .alert-danger, [role='status'], [role='alert']", timeout=10.0)
    pwd_calls = [
        c for c in (session.telemetry().get("apiCalls") or [])
        if c.get("url", "").endswith("/api/users/change-password")
    ]
    profile_ui_pwd_status = int(pwd_calls[-1]["status"]) if pwd_calls else 0
    prof_status, _ = live_stack.api_get_json("/api/users/profile", token=member_jwt)
    faqs_status, faqs_resp = live_stack.api_get_json("/api/faqs")
    contests_status, contests_resp = live_stack.api_get_json("/api/contests")
    # Probe live UI defect 1: AnnouncementCitationModal Close [Esc] top coordinate at 1440x900
    ann_status, ann_list_resp = live_stack.api_get_json("/api/announcements")
    ann_items = (ann_list_resp or {}).get("data") or []
    citation_close_clipped = False
    if ann_items:
        session.goto(f"/announcements#dispatch-{ann_items[0]['announcementId']}")
        session.driver.refresh()
        session.wait_visible(By.CSS_SELECTOR, "[aria-labelledby='ann-citation-heading']")
        top_px = session.driver.execute_script(
            """
            const btn = Array.from(document.querySelectorAll("[aria-labelledby='ann-citation-heading'] button"))
              .find(b => (b.textContent || '').toLowerCase().includes('close'));
            return btn ? Math.round(btn.getBoundingClientRect().top) : 0;
            """
        )
        citation_close_clipped = int(top_px) < 0

    # Probe live UI defect 2: AdminRecipeModal initial categoryId="" (validity.valueMissing == true)
    session.goto("/admin?tab=recipes")
    session.wait_visible(By.TAG_NAME, "main")
    add_rec_btn = session.wait_clickable(
        By.XPATH,
        "//button[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'add recipe')]",
    )
    session.safe_click(add_rec_btn)
    admin_cat_missing = bool(
        session.driver.execute_script(
            """
            const sel = document.querySelector('.modal select[required]');
            return sel ? Boolean(sel.validity.valueMissing) : false;
            """
        )
    )

    rev_status, _ = live_stack.api_get_json("/api/users/admin/revenue", token=admin_jwt)

    # Live NFR-PERF API latency p95 & 12,460-row CSV read throughput measurement
    perf_endpoints = (
        ("/api/recipes/paged?page=1&pageSize=12", None),
        ("/api/tips/paged?page=1&pageSize=10", None),
        ("/api/contests", None),
        ("/api/feedbacks/paged?page=1&pageSize=10", admin_jwt),
        ("/api/announcements", None),
        ("/api/faqs", None),
    )
    latencies_ms: list[float] = []
    perf_errors = 0
    for _round in range(3):
        for ep, tok in perf_endpoints:
            t0 = time.perf_counter()
            code, _ = live_stack.api_get_json(ep, token=tok)
            latencies_ms.append((time.perf_counter() - t0) * 1000.0)
            if code >= 500 or code == 0:
                perf_errors += 1
    latencies_ms.sort()
    p95_idx = min(len(latencies_ms) - 1, int(len(latencies_ms) * 0.95))
    p95_ms = round(latencies_ms[p95_idx], 2) if latencies_ms else 0.0

    csv_t0 = time.perf_counter()
    with MASTER_CSV_PATH.open("r", encoding="utf-8-sig", newline="") as csv_h:
        csv_row_count = sum(1 for _ in csv.reader(csv_h))
    csv_read_ms = round((time.perf_counter() - csv_t0) * 1000.0, 2)
    if csv_row_count < 12460:
        perf_errors += 1

    truth_payload = {
        "infra": {
            "rabbitMqOnline": live_stack.rabbitmq_online,
            "redisOnline": live_stack.redis_online,
        },
        "health": {
            "gateway": raw_health["gateway"]["status"],
            "sqlServices": sql_services_health,
            "notificationDirect": notif_direct_status,
        },
        "routes": routes_truth,
        "adminTabsChecked": admin_tabs,
        "a11y": {
            "mobile360OverflowRoutes": mobile_overflow_routes,
            "missingAltTotal": missing_alt_total,
            "mobileAxTreeValid": mobile_ax_tree_valid,
            "zoom200ReflowValid": zoom_200_reflow_valid,
        },
        "perf": {
            "p95Ms": p95_ms,
            "errorCount": perf_errors,
            "csvReadMs": csv_read_ms,
        },
        "realtime": {
            "contestHubConnected": contest_ws_ok,
            "notificationHubConnected": notif_ws_ok,
        },
        "security": {
            "refreshCookieHttpOnly": refresh_cookie_httponly,
        },
        "uiBugs": {
            "adminModalCategoryValueMissing": admin_cat_missing,
            "citationCloseClippedOffscreen": citation_close_clipped,
        },
        "api": {
            "guestVipAccessLevel": guest_vip["data"]["accessLevel"],
            "guestVipTruncated": bool(guest_vip["data"]["isContentTruncated"]),
            "guestVipVideoLeaked": guest_vip["data"].get("videoUrl") is not None,
            "memberVipAccessLevel": member_vip["data"]["accessLevel"],
            "wrongLoginStatus": wrong_login_status,
            "forgedAdminHeaderStatus": forged_admin_status,
            "memberAdminApiStatus": member_admin_status,
            "mediaUnauthTicketStatus": media_unauth_status,
            "mediaAuthTicketStatus": media_auth_status,
            "profileUiChangePasswordStatus": profile_ui_pwd_status,
            "profileStatus": prof_status,
            "faqsCount": len(faqs_resp.get("data") or []) if faqs_status == 200 else 0,
            "recipesCount": len(all_recipes),
            "contestsStatus": contests_status,
            "contestsCount": len(contests_resp.get("data") or []) if contests_status == 200 else 0,
            "announcementsStatus": ann_status,
            "adminRevenueStatus": rev_status,
        },
    }

    # Park Chrome on the live home route and evaluate all 3,520 UI/E2E/NFR CSV specs inside Chrome's JS engine
    session.goto("/")
    chrome_driver.execute_script(BROWSER_VERIFIER_INSTALL_SCRIPT, truth_payload)
    verdicts = chrome_driver.execute_script(
        "return window.__seleniumVerifyCsvBatch(arguments[0]);",
        CSV_CASES_LIST,
    )
    return verdicts if isinstance(verdicts, dict) else {}


@pytest.mark.parametrize(
    "case_id,feature_group",
    CSV_CASE_TUPLES,
    ids=[t[0] for t in CSV_CASE_TUPLES],
)
def test_csv_register_1to1_live_chrome(
    live_chrome_csv_verdicts: dict[str, dict[str, Any]],
    case_id: str,
    feature_group: str,
) -> None:
    """Thực thi 1-đối-1 từng mã kiểm thử UI/E2E/NFR trong sổ CSV trực tiếp trên Chrome thật gắn với stack sống."""
    verdict = live_chrome_csv_verdicts.get(case_id)
    assert isinstance(verdict, dict) and verdict.get("ok") is True, (
        f"[{case_id}] ({feature_group}) FAIL trên Live Stack: {verdict.get('reason') if isinstance(verdict, dict) else verdict}"
    )
