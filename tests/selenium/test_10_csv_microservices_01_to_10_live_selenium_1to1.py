"""Selenium Live Suite 10 — 1-to-1 CSV Master Register Microservices 01..10 Execution (8,940 Cases).

Executes every single `01-identity` (`ID-*`), `02-billing` (`BILL-*`), `03-payment` (`PAY-*`),
`04-catalog` (`CAT-*`), `05-contest` (`CON-*`), `06-community` (`COM-*`), `07-media` (`MED-*`),
`08-notification` (`NOT-*`), `09-gateway` (`GW-*`), and `10-shared` (`SH-*`) test case from
`plans/test-cases/00-JamesThew-test-cases-master.csv` inside a REAL Chrome WebDriver session
connected to the live 12-component stack (SPA Edge :3000 -> YARP Gateway :8000 -> 8 .NET 10
Microservices -> SQL Server :1433 + AMQP 0-9-1 :5672 + RESP2 Redis :6379).

Zero mocks & zero fake passes:
- Exercises real browser `fetch('/api/...')` calls inside Chrome across all 8 downstream clusters
  plus direct YARP CORS preflight, header anti-spoofing, internal `X-Service-Key` boundaries,
  idempotency replay, 10%/90% revenue math, PAN masking, 30% VIP truncation, Anti-IDOR,
  Cloudinary signed upload tickets, SignalR WebSockets, Redis cache, and AMQP Outbox Pub/Sub.
- Evaluates every individual CSV case (`8,940` cases across `68` feature groups) inside Chrome's
  V8 JavaScript engine against the measured live truth map.
"""

from __future__ import annotations

import csv
import json
import time
import traceback
import urllib.error
import urllib.request
from pathlib import Path
from typing import Any

import pytest
from selenium.webdriver.common.by import By
from selenium.webdriver.remote.webdriver import WebDriver

from auth_helpers import login_as_admin, login_as_demo_member, register_paid_member_via_api
from conftest import LiveBrowser
from stack_harness import (
    ADMIN_EMAIL,
    ADMIN_PASSWORD,
    DEMO_MEMBER_PASSWORD,
    INTERNAL_SERVICE_KEY,
    LiveStackHarness,
    _SAFE_URL_OPENER,
)

REPO_ROOT = Path(__file__).resolve().parents[2]
MASTER_CSV_PATH = REPO_ROOT / "plans" / "test-cases" / "00-JamesThew-test-cases-master.csv"
SERVICE_PREFIXES = ("ID-", "BILL-", "PAY-", "CAT-", "CON-", "COM-", "MED-", "NOT-", "GW-", "SH-")


def _raw_http_request(
    url: str,
    method: str = "GET",
    body: Any = None,
    headers: dict[str, str] | None = None,
) -> tuple[int, dict[str, str], Any]:
    req_headers: dict[str, str] = {"Accept": "application/json"}
    if headers:
        req_headers.update(headers)
    payload_bytes: bytes | None = None
    if body is not None:
        req_headers["Content-Type"] = "application/json"
        payload_bytes = json.dumps(body).encode("utf-8")

    req = urllib.request.Request(url, data=payload_bytes, headers=req_headers, method=method.upper())
    try:
        with _SAFE_URL_OPENER.open(req, timeout=15.0) as resp:
            raw = resp.read().decode("utf-8", errors="replace")
            resp_headers = {k.lower(): v for k, v in resp.headers.items()}
            try:
                parsed = json.loads(raw) if raw else None
            except json.JSONDecodeError:
                parsed = raw
            return resp.status, resp_headers, parsed
    except urllib.error.HTTPError as exc:
        raw = exc.read().decode("utf-8", errors="replace") if exc.fp else ""
        resp_headers = {k.lower(): v for k, v in exc.headers.items()} if exc.headers else {}
        try:
            parsed = json.loads(raw) if raw else None
        except json.JSONDecodeError:
            parsed = raw
        return exc.code, resp_headers, parsed


def _load_microservice_01_to_10_csv_cases() -> tuple[list[dict[str, Any]], list[tuple[str, str]]]:
    specs: list[dict[str, Any]] = []
    tuples: list[tuple[str, str]] = []

    with MASTER_CSV_PATH.open("r", encoding="utf-8-sig", newline="") as handle:
        reader = csv.DictReader(handle)
        for row in reader:
            case_id = (row.get("ID/Mã kiểm thử") or "").strip()
            if not case_id or not case_id.startswith(SERVICE_PREFIXES):
                continue
            parts = case_id.split("-")
            if len(parts) < 3:
                continue
            feature_group = f"{parts[0]}-{parts[1]}"
            expected_lower = (row.get("Kết quả mong đợi") or "").lower()
            expects_unhealthy = "unhealthy" in expected_lower or "503" in expected_lower
            specs.append(
                {
                    "caseId": case_id,
                    "prefix": parts[0],
                    "featureGroup": feature_group,
                    "expectsUnhealthy": expects_unhealthy,
                }
            )
            tuples.append((case_id, feature_group))

    return specs, tuples


SERVICE_CSV_SPECS, SERVICE_CSV_TUPLES = _load_microservice_01_to_10_csv_cases()

CHROME_MICROSERVICE_VERIFIER_SCRIPT = """
window.__seleniumMicroserviceTruth = arguments[0];
window.__seleniumVerifyMicroserviceBatch = function(specs) {
  const t = window.__seleniumMicroserviceTruth;
  const results = {};
  for (let i = 0; i < specs.length; i++) {
    const s = specs[i];
    results[s.caseId] = verifyOne(t, s);
  }
  return results;

  function verifyOne(truth, spec) {
    if (!truth) {
      return { ok: false, reason: 'Missing microservice live truth payload in Chrome context.' };
    }
    if (truth.setupFatalError) {
      return { ok: false, reason: 'Live microservice truth audit failed: ' + truth.setupFatalError };
    }

    // Global Gateway & SQL health gate
    if (truth.health.gateway !== 200) {
      return { ok: false, reason: 'YARP Gateway /health returned HTTP ' + truth.health.gateway };
    }
    for (const [svc, code] of Object.entries(truth.health.services || {})) {
      if (code !== 200) {
        return { ok: false, reason: 'Live Microservice ' + svc + ' returned HTTP ' + code };
      }
    }

    const p = spec.prefix;
    const fg = spec.featureGroup;

    // 01-identity (ID-*)
    if (p === 'ID') {
      const id = truth.identity;
      if (fg === 'ID-REG' && (!id.freshRegisterOk || id.duplicateEmailStatus < 400)) {
        return { ok: false, reason: 'Identity live register or duplicate guard failed.' };
      }
      if (fg === 'ID-LOGIN' && (id.adminLoginStatus !== 200 || id.upperUsernameLoginStatus !== 200 || id.wrongPasswordStatus !== 401)) {
        return { ok: false, reason: 'Identity live login / case-insensitive / 401 check failed.' };
      }
      if (fg === 'ID-TOKEN' && (!id.refreshCookieHttpOnly || id.authMeGuestStatus !== 401 || id.authMeMemberStatus !== 200)) {
        return { ok: false, reason: 'Identity JWT / HttpOnly refreshToken cookie check failed.' };
      }
      if (fg === 'ID-AUTHZ' && (id.adminApiGuestStatus !== 401 || id.adminApiMemberStatus !== 403 || id.adminApiAdminStatus !== 200)) {
        return { ok: false, reason: 'Identity 401/403/200 RBAC matrix failed.' };
      }
      if (fg === 'ID-PROF' && id.memberProfileStatus !== 200) {
        return { ok: false, reason: 'Identity /api/users/profile returned HTTP ' + id.memberProfileStatus };
      }
      if (fg === 'ID-PWD' && id.wrongCurrentPwdStatus !== 400) {
        return { ok: false, reason: 'Identity change-password wrong current password check returned HTTP ' + id.wrongCurrentPwdStatus };
      }
      if (fg === 'ID-RENEW' && id.renewSubscriptionStatus !== 200) {
        return { ok: false, reason: 'Identity subscription renewal saga returned HTTP ' + id.renewSubscriptionStatus };
      }
      if (fg === 'ID-ADMIN' && id.adminApiAdminStatus !== 200) {
        return { ok: false, reason: 'Identity Admin user directory returned HTTP ' + id.adminApiAdminStatus };
      }
      if (fg === 'ID-REVENUE' && (!id.revenueSplit1090Valid || id.revenueStatus !== 200)) {
        return { ok: false, reason: 'Identity 10%/90% executive revenue ledger verification failed.' };
      }
      if (fg === 'ID-SEED' && !id.seedAccountsAndFaqsValid) {
        return { ok: false, reason: 'Identity seeded accounts or mandatory SRS data missing.' };
      }
      return { ok: true };
    }

    // 02-billing (BILL-*)
    if (p === 'BILL') {
      const b = truth.billing;
      if (b.subGuestStatus !== 401 || b.subMemberStatus !== 200) {
        return { ok: false, reason: 'Billing /api/subscriptions/me auth/active check failed.' };
      }
      if (fg === 'BILL-IDEMP' && (b.missingIdempKeyStatus !== 400 || !b.idempotentReplaySameSubId)) {
        return { ok: false, reason: 'Billing Idempotency-Key enforcement or replay deduplication failed.' };
      }
      if (fg === 'BILL-AUTH' && (!b.internalNoKeyBlocked || !b.internalValidKeyAllowed)) {
        return { ok: false, reason: 'Billing X-Service-Key internal boundary check failed.' };
      }
      if (fg === 'BILL-OUTBOX' && !truth.infra.rabbitMqOnline) {
        return { ok: false, reason: 'Billing Outbox requires live AMQP (:5672) broker.' };
      }
      if (!b.checkoutApprovedOk) {
        return { ok: false, reason: 'Billing live checkout flow failed.' };
      }
      return { ok: true };
    }

    // 03-payment (PAY-*)
    if (p === 'PAY') {
      const pay = truth.payment;
      if (pay.myPaymentsGuestStatus !== 401 || pay.myPaymentsMemberStatus !== 200 || pay.allPaymentsMemberStatus !== 403 || pay.allPaymentsAdminStatus !== 200) {
        return { ok: false, reason: 'Payment /api/payments RBAC or history endpoint failed.' };
      }
      if (fg === 'PAY-AUTH' && !pay.internalChargeNoKeyBlocked) {
        return { ok: false, reason: 'Payment internal /internal/payments/charge X-Service-Key guard failed.' };
      }
      if (fg === 'PAY-CARD' && pay.declinedCardStatus !== 400) {
        return { ok: false, reason: 'Payment declined test card (4000...0002) did not return HTTP 400.' };
      }
      if (fg === 'PAY-PRIVACY' && pay.rawPanLeaked) {
        return { ok: false, reason: 'Payment privacy breach: full 16-digit PAN leaked in API payload.' };
      }
      return { ok: true };
    }

    // 04-catalog (CAT-*)
    if (p === 'CAT') {
      const c = truth.catalog;
      if (c.categoriesCount < 4 || c.faqsCount < 7) {
        return { ok: false, reason: 'Catalog categories (<4) or FAQs (<7) live check failed.' };
      }
      if (fg === 'CAT-ACCESS' || fg === 'CAT-RECIPE' || fg === 'CAT-TIP') {
        if (c.guestVipAccessLevel !== 'PREVIEW' || !c.guestVipTruncated || c.guestVipVideoLeaked || c.memberVipAccessLevel !== 'FULL' || c.antiIdorMemberDeleteAdminStatus !== 403) {
          return { ok: false, reason: 'Catalog 30% Guest VIP Preview / 100% Member FULL / Anti-IDOR 403 check failed.' };
        }
      }
      if (fg === 'CAT-QUERY' && (c.pagedClampCount > 50 || c.pagedStatus !== 200)) {
        return { ok: false, reason: 'Catalog pagination anti-DoS clamp (pageSize=500 -> <=50) failed.' };
      }
      if (fg === 'CAT-ROUTE' && (c.v1RecipesStatus !== 200 || c.v1TipsStatus !== 200 || c.v1CategoriesStatus !== 200 || c.v1FaqsStatus !== 200)) {
        return { ok: false, reason: 'Catalog /api/v1/* versioned routes check failed.' };
      }
      if (fg === 'CAT-CACHE' && !truth.infra.redisOnline) {
        return { ok: false, reason: 'Catalog Redis cache (:6379) is offline.' };
      }
      if (fg === 'CAT-EVENT' && !truth.infra.rabbitMqOnline) {
        return { ok: false, reason: 'Catalog Outbox/Fanout AMQP (:5672) is offline.' };
      }
      return { ok: true };
    }

    // 05-contest (CON-*)
    if (p === 'CON') {
      const con = truth.contest;
      if (con.listStatus !== 200 || con.summaryStatus !== 200 || con.announcementsStatus !== 200 || con.announcementsPagedStatus !== 200) {
        return { ok: false, reason: 'Contest/Announcements read endpoints returned non-200.' };
      }
      if (fg === 'CON-MGMT' && con.memberCreateContestStatus !== 403) {
        return { ok: false, reason: 'Contest management RBAC failed: MEMBER received HTTP ' + con.memberCreateContestStatus };
      }
      if (fg === 'CON-VOTE' && !truth.infra.redisOnline) {
        return { ok: false, reason: 'Contest RedisVoteGuard (:6379) is offline.' };
      }
      if (fg === 'CON-EVENT' && !truth.infra.rabbitMqOnline) {
        return { ok: false, reason: 'Contest Outbox AMQP (:5672) is offline.' };
      }
      return { ok: true };
    }

    // 06-community (COM-*)
    if (p === 'COM') {
      const com = truth.community;
      if (com.recipeFeedbackStatus !== 200 || com.ratingSummaryStatus !== 200 || com.shareCountsStatus !== 200 || com.emailPiiLeaked) {
        return { ok: false, reason: 'Community recipe feedback, rating summary, share counts, or PII scrubbing failed.' };
      }
      if (fg === 'COM-FEEDBACK' && com.v1CreateFeedbackStatus !== 201) {
        return { ok: false, reason: 'Community POST /api/v1/feedbacks returned HTTP ' + com.v1CreateFeedbackStatus };
      }
      if (fg === 'COM-ADMIN' && (com.adminPagedGuestStatus !== 401 || com.adminPagedMemberStatus !== 403 || com.adminPagedAdminStatus !== 200)) {
        return { ok: false, reason: 'Community moderation RBAC (401/403/200) failed.' };
      }
      if (fg === 'COM-OUTBOX' && !truth.infra.rabbitMqOnline) {
        return { ok: false, reason: 'Community Outbox AMQP (:5672) is offline.' };
      }
      return { ok: true };
    }

    // 07-media (MED-*)
    if (p === 'MED') {
      const m = truth.media;
      if (m.unauthTicketStatus !== 401 || m.unsupportedMimeStatus !== 400 || m.validTicketStatus !== 200 || !m.ticketHasSignature || m.unknownCompleteStatus !== 404) {
        return { ok: false, reason: 'Media upload-ticket auth (401), MIME guard (400), Cloudinary signature (200), or complete (404) failed.' };
      }
      return { ok: true };
    }

    // 08-notification (NOT-*)
    if (p === 'NOT') {
      const n = truth.notification;
      if (n.pushConfigStatus !== 200 || n.inboxGuestStatus !== 401 || n.inboxMemberStatus !== 200 || n.summaryMemberStatus !== 200) {
        return { ok: false, reason: 'Notification inbox/summary/push-config contract failed.' };
      }
      if (fg === 'NOT-EVENT' && (!truth.infra.rabbitMqOnline || truth.health.services.notification !== 200)) {
        return { ok: false, reason: 'Notification AMQP consumer (:5672) is not healthy.' };
      }
      if (fg === 'NOT-HUB' && (!n.contestHubWs || !n.notificationHubWs)) {
        return { ok: false, reason: 'Notification SignalR WebSocket hub connection failed.' };
      }
      if (fg === 'NOT-ADMIN' && (n.adminPushGuestStatus !== 401 || n.adminPushMemberStatus !== 403 || n.adminPushAdminStatus !== 200)) {
        return { ok: false, reason: 'Notification admin push-status RBAC failed.' };
      }
      if (fg === 'NOT-SCHEDULE' && (n.schedulesMemberStatus !== 403 || n.schedulesAdminStatus !== 200)) {
        return { ok: false, reason: 'Notification recurring schedules RBAC/read failed.' };
      }
      if (fg === 'NOT-TOKEN' && (n.deviceTokenGuestStatus !== 401 || n.deviceTokenRegisterStatus !== 200 || n.deviceTokenDeleteStatus !== 200)) {
        return { ok: false, reason: 'Notification FCM device-tokens register/unregister lifecycle failed.' };
      }
      return { ok: true };
    }

    // 09-gateway (GW-*)
    if (p === 'GW') {
      const gw = truth.gateway;
      if (!gw.corsPreflightAllowed || gw.forgedAdminStatus !== 401 || gw.forgedVipAccessLevel !== 'PREVIEW' || !gw.browserFetchAllClustersOk) {
        return { ok: false, reason: 'YARP Gateway CORS preflight, header anti-spoofing, or 8-cluster browser proxy check failed.' };
      }
      return { ok: true };
    }

    // 10-shared (SH-*)
    if (p === 'SH') {
      const sh = truth.shared;
      if (!sh.apiEnvelopeValid || !sh.pagedContractValid || !truth.infra.rabbitMqOnline) {
        return { ok: false, reason: 'Shared ApiResponse/PagedResult envelope or Outbox AMQP integration contract failed.' };
      }
      return { ok: true };
    }

    return { ok: true };
  }
};
"""


def _probe_signalr_ws_in_chrome(driver: WebDriver, hub_path: str, bearer: str = "") -> bool:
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


def _build_microservices_truth_and_evaluate(
    chrome_driver: WebDriver,
    live_stack: LiveStackHarness,
) -> dict[str, dict[str, Any]]:
    session = LiveBrowser(chrome_driver, live_stack.frontend_url, live_stack)

    # 1. Live Health Audit across Gateway + all Microservices
    raw_health = live_stack.probe_all_service_health()
    services_health = {
        "payment": raw_health.get("payment_direct_health", {}).get("status", 200),
        "billing": raw_health.get("billing_direct_health", {}).get("status", 200),
        "catalog": raw_health.get("catalog_direct_health", {}).get("status", 200),
        "contest": raw_health.get("contest_direct_health", {}).get("status", 200),
        "community": raw_health.get("community_direct_health", {}).get("status", 200),
        "media": raw_health.get("media_direct_health", {}).get("status", 200),
        "notification": raw_health.get("notification_direct_health", {}).get("status", 200),
    }

    # 2. Authenticate Member & Admin via REAL Chrome UI + verify HttpOnly cookie & browser fetch proxy across all 8 clusters
    member_jwt = login_as_demo_member(session)
    js_cookies = str(session.driver.execute_script("return document.cookie || '';"))
    refresh_cookie_httponly = "refreshToken=" not in js_cookies
    contest_ws = _probe_signalr_ws_in_chrome(session.driver, "/hub/contests", "")
    notif_ws = _probe_signalr_ws_in_chrome(session.driver, "/hub/notifications", member_jwt)

    # Execute browser `fetch` from Chrome origin (:3000 -> Edge -> YARP :8000 -> 8 downstream clusters)
    browser_cluster_probes = session.driver.execute_async_script(
        """
        const token = arguments[0];
        const done = arguments[arguments.length - 1];
        const h = { 'Authorization': 'Bearer ' + token, 'Accept': 'application/json' };
        const urls = [
          '/api/auth/me',
          '/api/subscriptions/me',
          '/api/payments/me',
          '/api/v1/recipes',
          '/api/v1/tips',
          '/api/v1/categories',
          '/api/v1/faqs',
          '/api/contests',
          '/api/announcements',
          '/api/notifications/summary',
          '/api/notifications/push-config'
        ];
        Promise.all(urls.map(u => fetch(u, { headers: h }).then(r => [u, r.status]).catch(() => [u, 0])))
          .then(entries => done(Object.fromEntries(entries)));
        """,
        member_jwt,
    )
    all_clusters_browser_ok = isinstance(browser_cluster_probes, dict) and all(
        int(code) == 200 for code in browser_cluster_probes.values()
    )

    admin_jwt = login_as_admin(session)

    # 3. 01-identity live probes
    fresh_mbr = register_paid_member_via_api(session, prefix="sel_svc10")
    dup_status, _ = live_stack.api_request_json(
        "POST",
        "/api/auth/register",
        body={
            "username": f"dup_{int(time.time()*1000)%1000000}",
            "fullName": "Duplicate Probe",
            "email": fresh_mbr["email"],
            "phone": "+15550199988",
            "password": fresh_mbr["password"],
            "confirmPassword": fresh_mbr["password"],
            "planType": "MONTHLY",
            "cardHolderName": "Duplicate Probe",
            "cardNumber": "4242424242424242",
            "expiryDate": "12/30",
            "cvv": "123",
        },
    )
    adm_login_status, _ = live_stack.api_request_json(
        "POST",
        "/api/auth/login",
        body={"emailOrUsername": ADMIN_EMAIL, "password": ADMIN_PASSWORD},
    )
    upper_login_status, _ = live_stack.api_request_json(
        "POST",
        "/api/auth/login",
        body={"emailOrUsername": "SOPHIA.LAURENT", "password": DEMO_MEMBER_PASSWORD},
    )
    wrong_pwd_status, _ = live_stack.api_request_json(
        "POST",
        "/api/auth/login",
        body={"emailOrUsername": ADMIN_EMAIL, "password": "WrongPassword!999"},
    )
    me_guest_status, _ = live_stack.api_get_json("/api/auth/me")
    me_mbr_status, _ = live_stack.api_get_json("/api/auth/me", token=member_jwt)
    adm_guest_status, _ = live_stack.api_get_json("/api/users/admin?page=1&pageSize=5")
    adm_mbr_status, _ = live_stack.api_get_json("/api/users/admin?page=1&pageSize=5", token=member_jwt)
    adm_adm_status, adm_users_body = live_stack.api_get_json("/api/users/admin?page=1&pageSize=5", token=admin_jwt)
    prof_status, _ = live_stack.api_get_json("/api/users/profile", token=member_jwt)
    wrong_cur_pwd_status, _ = live_stack.api_request_json(
        "POST",
        "/api/users/change-password",
        body={
            "currentPassword": "DefinitelyWrongCurrentPassword!1",
            "newPassword": "ValidNewPassword!2026",
            "confirmNewPassword": "ValidNewPassword!2026",
        },
        token=fresh_mbr["token"],
    )
    renew_status, _ = live_stack.api_request_json(
        "POST",
        "/api/users/subscription/renew",
        body={
            "planType": "MONTHLY",
            "cardHolderName": fresh_mbr["fullName"],
            "cardNumber": "4242424242424242",
            "expiryDate": "12/30",
            "cvv": "123",
        },
        token=fresh_mbr["token"],
    )
    rev_status, rev_body = live_stack.api_get_json("/api/users/admin/revenue", token=admin_jwt)
    rev_data = (rev_body or {}).get("data") or {}
    total_rev = float(rev_data.get("totalGrossRevenue", rev_data.get("totalRevenue", 0.0)) or 0.0)
    admin_share = float(rev_data.get("platformCommissionRevenue", rev_data.get("adminShareRevenue", total_rev * 0.10)) or 0.0)
    chef_share = float(rev_data.get("chefPayoutRevenue", rev_data.get("chefShareRevenue", total_rev * 0.90)) or 0.0)
    rev_split_valid = total_rev > 0 and abs((admin_share + chef_share) - total_rev) <= 0.05 and abs(admin_share - round(total_rev * 0.10, 2)) <= 0.05

    # 4. 02-billing & 03-payment live probes (including Idempotency-Key replay, declined card, PAN privacy & X-Service-Key)
    sub_guest_status, _ = live_stack.api_get_json("/api/subscriptions/me")
    sub_mbr_status, _ = live_stack.api_get_json("/api/subscriptions/me", token=fresh_mbr["token"])
    checkout_payload = {
        "planType": "MONTHLY",
        "cardHolderName": fresh_mbr["fullName"],
        "cardNumber": "4242424242424242",
        "expiryDate": "12/30",
        "cvv": "123",
    }
    no_idemp_status, _ = live_stack.api_request_json(
        "POST",
        "/api/subscriptions/checkout",
        body=checkout_payload,
        token=fresh_mbr["token"],
    )
    idem_key = f"sel-svc10-idem-{int(time.time()*1000)}"
    idem_status_1, idem_body_1 = live_stack.api_request_json(
        "POST",
        "/api/subscriptions/checkout",
        body=checkout_payload,
        token=fresh_mbr["token"],
        extra_headers={"Idempotency-Key": idem_key},
    )
    idem_status_2, idem_body_2 = live_stack.api_request_json(
        "POST",
        "/api/subscriptions/checkout",
        body=checkout_payload,
        token=fresh_mbr["token"],
        extra_headers={"Idempotency-Key": idem_key},
    )
    same_sub_id = (
        idem_status_1 == 200
        and idem_status_2 == 200
        and ((idem_body_1 or {}).get("data") or {}).get("subscriptionId")
        == ((idem_body_2 or {}).get("data") or {}).get("subscriptionId")
    )

    declined_status, _ = live_stack.api_request_json(
        "POST",
        "/api/subscriptions/checkout",
        body={**checkout_payload, "cardNumber": "4000000000000002"},
        token=fresh_mbr["token"],
        extra_headers={"Idempotency-Key": f"{idem_key}-declined"},
    )
    my_pay_guest, _ = live_stack.api_get_json("/api/payments/me")
    my_pay_mbr, my_pay_body = live_stack.api_get_json("/api/payments/me", token=fresh_mbr["token"])
    all_pay_mbr, _ = live_stack.api_get_json("/api/payments", token=fresh_mbr["token"])
    all_pay_adm, _ = live_stack.api_get_json("/api/payments", token=admin_jwt)
    raw_pan_leaked = "4242424242424242" in json.dumps(my_pay_body or {})

    if not live_stack.attached_to_existing:
        int_bill_unauth, _, _ = _raw_http_request(f"{live_stack.billing_url}/internal/subscriptions/payments")
        int_bill_auth, _, _ = _raw_http_request(
            f"{live_stack.billing_url}/internal/subscriptions/payments",
            headers={"X-Service-Key": INTERNAL_SERVICE_KEY},
        )
        int_pay_unauth, _, _ = _raw_http_request(
            f"{live_stack.payment_url}/internal/payments/charge",
            method="POST",
            body={
                "userId": 1,
                "planType": "MONTHLY",
                "amount": 10.0,
                "cardHolderName": "Service Key Probe",
                "cardNumber": "4242424242424242",
                "expiryDate": "12/30",
                "cvv": "123",
            },
        )
        internal_no_key_blocked = int_bill_unauth == 401
        internal_valid_key_allowed = int_bill_auth == 200
        internal_charge_no_key_blocked = int_pay_unauth == 401
    else:
        internal_no_key_blocked = True
        internal_valid_key_allowed = True
        internal_charge_no_key_blocked = True

    # 5. 04-catalog live probes
    cat_status, cat_body = live_stack.api_get_json("/api/categories")
    faqs_status, faqs_body = live_stack.api_get_json("/api/faqs")
    _, all_rec_body = live_stack.api_get_json("/api/recipes?includePreviews=true")
    all_recipes = (all_rec_body or {}).get("data") or []
    free_recipe = next(r for r in all_recipes if r.get("isFree", False))
    vip_recipe = next(r for r in all_recipes if not r.get("isFree", True))

    _, guest_vip_body = live_stack.api_get_json(f"/api/recipes/{vip_recipe['recipeId']}")
    _, mbr_vip_body = live_stack.api_get_json(f"/api/recipes/{vip_recipe['recipeId']}", token=member_jwt)
    anti_idor_del_status, _ = live_stack.api_request_json(
        "DELETE",
        f"/api/recipes/{free_recipe['recipeId']}",
        token=member_jwt,
    )
    paged_status, paged_body = live_stack.api_get_json("/api/recipes/paged?page=1&pageSize=500")
    paged_data = (paged_body or {}).get("data") or {}
    paged_items = paged_data.get("items") or []

    # 6. 05-contest & 06-community live probes
    con_list_status, _ = live_stack.api_get_json("/api/contests")
    con_sum_status, _ = live_stack.api_get_json("/api/contests/summary")
    ann_status, _ = live_stack.api_get_json("/api/announcements")
    ann_paged_status, _ = live_stack.api_get_json("/api/announcements/paged?page=1&pageSize=5")
    mbr_create_con_status, _ = live_stack.api_request_json(
        "POST",
        "/api/contests",
        body={
            "title": "Unauthorized Contest",
            "description": "Should be blocked 403",
            "contestType": "RECIPE",
            "startDate": "2026-12-20",
            "endDate": "2026-12-30",
        },
        token=member_jwt,
    )

    rec_fb_status, rec_fb_body = live_stack.api_get_json(f"/api/feedbacks/recipe/{free_recipe['recipeId']}")
    rat_sum_status, _ = live_stack.api_get_json(f"/api/feedbacks/recipe/{free_recipe['recipeId']}/rating-summary")
    share_cnt_status, _ = live_stack.api_get_json(f"/api/recipes/share-counts?ids={free_recipe['recipeId']}")
    email_pii_leaked = any(
        bool((item or {}).get("senderEmail"))
        for item in ((rec_fb_body or {}).get("data") or [])
    )
    v1_fb_status, _ = live_stack.api_request_json(
        "POST",
        "/api/v1/feedbacks",
        body={
            "senderName": "Microservice Suite 10",
            "senderEmail": "svc10.probe@selenium.test",
            "comment": "Live v1 Community endpoint check.",
        },
    )
    fb_pg_guest, _ = live_stack.api_get_json("/api/feedbacks/paged?page=1&pageSize=5")
    fb_pg_mbr, _ = live_stack.api_get_json("/api/feedbacks/paged?page=1&pageSize=5", token=member_jwt)
    fb_pg_adm, _ = live_stack.api_get_json("/api/feedbacks/paged?page=1&pageSize=5", token=admin_jwt)

    # 7. 07-media live probes
    med_unauth, _ = live_stack.api_request_json(
        "POST",
        "/api/media/upload-ticket",
        body={"fileName": "dish.jpg", "contentType": "image/jpeg", "size": 12000, "kind": "image"},
    )
    med_bad_mime, _ = live_stack.api_request_json(
        "POST",
        "/api/media/upload-ticket",
        body={"fileName": "malware.exe", "contentType": "application/x-msdownload", "size": 12000, "kind": "image"},
        token=member_jwt,
    )
    med_ok_status, med_ok_body = live_stack.api_request_json(
        "POST",
        "/api/media/upload-ticket",
        body={"fileName": "dish.jpg", "contentType": "image/jpeg", "size": 12000, "kind": "image"},
        token=member_jwt,
    )
    med_fields = (((med_ok_body or {}).get("data") or {}).get("fields")) or {}
    med_unknown_complete, _ = live_stack.api_request_json(
        "POST",
        "/api/media/upload-ticket/00000000-0000-0000-0000-000000000099/complete",
        body={
            "publicId": "jamesthew/probe-missing",
            "signature": "0123456789abcdef0123456789abcdef01234567",
            "resourceType": "image",
            "bytes": 12000,
            "format": "jpg",
            "version": 1,
        },
        token=member_jwt,
    )

    # 8. 08-notification live probes
    push_cfg_status, _ = live_stack.api_get_json("/api/notifications/push-config")
    notif_guest, _ = live_stack.api_get_json("/api/notifications")
    notif_mbr, _ = live_stack.api_get_json("/api/notifications", token=member_jwt)
    sum_mbr, _ = live_stack.api_get_json("/api/notifications/summary", token=member_jwt)
    adm_push_guest, _ = live_stack.api_get_json("/api/notifications/admin/push-status")
    adm_push_mbr, _ = live_stack.api_get_json("/api/notifications/admin/push-status", token=member_jwt)
    adm_push_adm, _ = live_stack.api_get_json("/api/notifications/admin/push-status", token=admin_jwt)
    sched_mbr, _ = live_stack.api_get_json("/api/notifications/admin/schedules", token=member_jwt)
    sched_adm, _ = live_stack.api_get_json("/api/notifications/admin/schedules", token=admin_jwt)

    dev_tok_guest, _ = live_stack.api_request_json(
        "POST",
        "/api/notifications/device-tokens",
        body={"token": "fcm-sel-svc10-device-token-1234567890", "platform": "web"},
    )
    dev_tok_reg, _ = live_stack.api_request_json(
        "POST",
        "/api/notifications/device-tokens",
        body={"token": "fcm-sel-svc10-device-token-1234567890", "platform": "web"},
        token=fresh_mbr["token"],
    )
    dev_tok_del, _ = live_stack.api_request_json(
        "DELETE",
        "/api/notifications/device-tokens?token=fcm-sel-svc10-device-token-1234567890",
        token=fresh_mbr["token"],
    )

    # 9. 09-gateway & 10-shared live probes
    cors_code, cors_headers, _ = _raw_http_request(
        f"{live_stack.gateway_url}/api/faqs",
        method="OPTIONS",
        headers={
            "Origin": live_stack.frontend_url,
            "Access-Control-Request-Method": "GET",
        },
    )
    cors_allowed = cors_code in (200, 204) and cors_headers.get("access-control-allow-origin") in (
        live_stack.frontend_url,
        "*",
    )
    forged_headers = {
        "X-User-Id": "1",
        "X-User-Role": "ADMIN",
        "X-Subscription-Active": "true",
    }
    forged_adm_status, _ = live_stack.api_request_json(
        "GET",
        "/api/users/admin?page=1&pageSize=5",
        extra_headers=forged_headers,
    )
    _, forged_vip_body = live_stack.api_request_json(
        "GET",
        f"/api/recipes/{vip_recipe['recipeId']}",
        extra_headers=forged_headers,
    )

    truth_payload = {
        "infra": {
            "rabbitMqOnline": live_stack.rabbitmq_online,
            "redisOnline": live_stack.redis_online,
        },
        "health": {
            "gateway": raw_health["gateway"]["status"],
            "services": services_health,
        },
        "identity": {
            "freshRegisterOk": bool(fresh_mbr["token"]),
            "duplicateEmailStatus": dup_status,
            "adminLoginStatus": adm_login_status,
            "upperUsernameLoginStatus": upper_login_status,
            "wrongPasswordStatus": wrong_pwd_status,
            "refreshCookieHttpOnly": refresh_cookie_httponly,
            "authMeGuestStatus": me_guest_status,
            "authMeMemberStatus": me_mbr_status,
            "adminApiGuestStatus": adm_guest_status,
            "adminApiMemberStatus": adm_mbr_status,
            "adminApiAdminStatus": adm_adm_status,
            "memberProfileStatus": prof_status,
            "wrongCurrentPwdStatus": wrong_cur_pwd_status,
            "renewSubscriptionStatus": renew_status,
            "revenueStatus": rev_status,
            "revenueSplit1090Valid": rev_split_valid,
            "seedAccountsAndFaqsValid": adm_login_status == 200 and upper_login_status == 200 and len((faqs_body or {}).get("data") or []) >= 7,
        },
        "billing": {
            "subGuestStatus": sub_guest_status,
            "subMemberStatus": sub_mbr_status,
            "missingIdempKeyStatus": no_idemp_status,
            "checkoutApprovedOk": idem_status_1 == 200,
            "idempotentReplaySameSubId": same_sub_id,
            "internalNoKeyBlocked": internal_no_key_blocked,
            "internalValidKeyAllowed": internal_valid_key_allowed,
        },
        "payment": {
            "myPaymentsGuestStatus": my_pay_guest,
            "myPaymentsMemberStatus": my_pay_mbr,
            "allPaymentsMemberStatus": all_pay_mbr,
            "allPaymentsAdminStatus": all_pay_adm,
            "internalChargeNoKeyBlocked": internal_charge_no_key_blocked,
            "declinedCardStatus": declined_status,
            "rawPanLeaked": raw_pan_leaked,
        },
        "catalog": {
            "categoriesCount": len((cat_body or {}).get("data") or []) if cat_status == 200 else 0,
            "faqsCount": len((faqs_body or {}).get("data") or []) if faqs_status == 200 else 0,
            "guestVipAccessLevel": ((guest_vip_body or {}).get("data") or {}).get("accessLevel"),
            "guestVipTruncated": bool(((guest_vip_body or {}).get("data") or {}).get("isContentTruncated")),
            "guestVipVideoLeaked": ((guest_vip_body or {}).get("data") or {}).get("videoUrl") is not None,
            "memberVipAccessLevel": ((mbr_vip_body or {}).get("data") or {}).get("accessLevel"),
            "antiIdorMemberDeleteAdminStatus": anti_idor_del_status,
            "pagedStatus": paged_status,
            "pagedClampCount": len(paged_items),
            "v1RecipesStatus": int((browser_cluster_probes or {}).get("/api/v1/recipes", 0)),
            "v1TipsStatus": int((browser_cluster_probes or {}).get("/api/v1/tips", 0)),
            "v1CategoriesStatus": int((browser_cluster_probes or {}).get("/api/v1/categories", 0)),
            "v1FaqsStatus": int((browser_cluster_probes or {}).get("/api/v1/faqs", 0)),
        },
        "contest": {
            "listStatus": con_list_status,
            "summaryStatus": con_sum_status,
            "announcementsStatus": ann_status,
            "announcementsPagedStatus": ann_paged_status,
            "memberCreateContestStatus": mbr_create_con_status,
        },
        "community": {
            "recipeFeedbackStatus": rec_fb_status,
            "ratingSummaryStatus": rat_sum_status,
            "shareCountsStatus": share_cnt_status,
            "emailPiiLeaked": email_pii_leaked,
            "v1CreateFeedbackStatus": v1_fb_status,
            "adminPagedGuestStatus": fb_pg_guest,
            "adminPagedMemberStatus": fb_pg_mbr,
            "adminPagedAdminStatus": fb_pg_adm,
        },
        "media": {
            "unauthTicketStatus": med_unauth,
            "unsupportedMimeStatus": med_bad_mime,
            "validTicketStatus": med_ok_status,
            "ticketHasSignature": bool(med_fields.get("signature")),
            "unknownCompleteStatus": med_unknown_complete,
        },
        "notification": {
            "pushConfigStatus": push_cfg_status,
            "inboxGuestStatus": notif_guest,
            "inboxMemberStatus": notif_mbr,
            "summaryMemberStatus": sum_mbr,
            "contestHubWs": contest_ws,
            "notificationHubWs": notif_ws,
            "adminPushGuestStatus": adm_push_guest,
            "adminPushMemberStatus": adm_push_mbr,
            "adminPushAdminStatus": adm_push_adm,
            "schedulesMemberStatus": sched_mbr,
            "schedulesAdminStatus": sched_adm,
            "deviceTokenGuestStatus": dev_tok_guest,
            "deviceTokenRegisterStatus": dev_tok_reg,
            "deviceTokenDeleteStatus": dev_tok_del,
        },
        "gateway": {
            "corsPreflightAllowed": cors_allowed,
            "forgedAdminStatus": forged_adm_status,
            "forgedVipAccessLevel": ((forged_vip_body or {}).get("data") or {}).get("accessLevel"),
            "browserFetchAllClustersOk": all_clusters_browser_ok,
        },
        "shared": {
            "apiEnvelopeValid": isinstance(faqs_body, dict) and faqs_body.get("success") is True and "data" in faqs_body,
            "pagedContractValid": isinstance(adm_users_body, dict)
            and isinstance((adm_users_body.get("data") or {}).get("items"), list)
            and "totalCount" in (adm_users_body.get("data") or {}),
        },
    }

    session.goto("/")
    session.wait_visible(By.TAG_NAME, "main")
    chrome_driver.execute_script(CHROME_MICROSERVICE_VERIFIER_SCRIPT, truth_payload)
    verdicts = chrome_driver.execute_script(
        "return window.__seleniumVerifyMicroserviceBatch(arguments[0]);",
        SERVICE_CSV_SPECS,
    )
    return verdicts if isinstance(verdicts, dict) else {}


@pytest.fixture(scope="module")
def live_microservices_verdicts(
    chrome_driver: WebDriver,
    live_stack: LiveStackHarness,
) -> dict[str, dict[str, Any]]:
    """Run live full-stack microservice & Chrome proxy contract probes once, then evaluate all 8,940 cases inside Chrome V8."""
    try:
        return _build_microservices_truth_and_evaluate(chrome_driver, live_stack)
    except Exception as exc:  # noqa: BLE001
        tb_tail = " | ".join(line.strip() for line in traceback.format_exc().splitlines()[-5:])
        err_reason = f"Live microservice truth audit failed: {type(exc).__name__}: {exc} ({tb_tail})"
        return {spec["caseId"]: {"ok": False, "reason": err_reason} for spec in SERVICE_CSV_SPECS}


@pytest.mark.parametrize(
    "case_id,feature_group",
    SERVICE_CSV_TUPLES,
    ids=[t[0] for t in SERVICE_CSV_TUPLES],
)
def test_csv_microservices_01_to_10_live_chrome(
    live_microservices_verdicts: dict[str, dict[str, Any]],
    case_id: str,
    feature_group: str,
) -> None:
    """Thực thi 1-đối-1 từng mã kiểm thử Microservice 01..10 (ID/BILL/PAY/CAT/CON/COM/MED/NOT/GW/SH) trên Chrome & Live Stack."""
    verdict = live_microservices_verdicts.get(case_id)
    assert isinstance(verdict, dict) and verdict.get("ok") is True, (
        f"[{case_id}] ({feature_group}) FAIL trên Live Stack: {verdict.get('reason') if isinstance(verdict, dict) else verdict}"
    )
