"""Live Full-Stack Orchestrator for Selenium WebDriver E2E Tests (Zero Mocks).

Either attaches to an already-running stack (e.g. `docker compose up` on :3000 & :8000)
or boots all 9 compiled .NET 10 services + Vite React SPA against isolated real SQL Server
databases, then tears down all child processes and temporary QA databases cleanly on exit.
"""

from __future__ import annotations

import http.client
import json
import os
import socket
import subprocess
import sys
import time
import urllib.error
import urllib.request
from dataclasses import dataclass, field
from pathlib import Path
from typing import Any

REPO_ROOT = Path(__file__).resolve().parents[2]
LOG_DIR = REPO_ROOT / "plans" / "test-cases" / "execution-reports" / "selenium" / "service-logs"

ADMIN_EMAIL = os.environ.get("SELENIUM_ADMIN_EMAIL", "james@jamesthew.com")
ADMIN_PASSWORD = os.environ.get("SELENIUM_ADMIN_PASSWORD", "JamesThewAdmin!2026#QA")
DEMO_MEMBER_EMAIL = os.environ.get("SELENIUM_DEMO_MEMBER_EMAIL", "sophia@culinaryart.com")
DEMO_MEMBER_PASSWORD = os.environ.get("SELENIUM_DEMO_MEMBER_PASSWORD", "JamesThewMember!2026#QA")
INTERNAL_SERVICE_KEY = "selenium-qa-internal-service-key-2026"
JWT_SIGNING_KEY = "JamesThew-Selenium-Live-Stack-Jwt-Signing-Key-2026!"


_SAFE_PORT_CURSOR = 46000


def _next_safe_local_port() -> int:
    global _SAFE_PORT_CURSOR
    port = 46000 + (_SAFE_PORT_CURSOR % 2900)
    _SAFE_PORT_CURSOR += 1
    return port


def _connect_loopback_safe(host: str, port: int, timeout: float) -> socket.socket:
    target_host = "127.0.0.1" if host in ("localhost", "127.0.0.1") else host
    is_loopback = target_host == "127.0.0.1"
    last_exc: OSError | None = None
    for attempt in range(48):
        sock = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
        sock.setsockopt(socket.IPPROTO_TCP, socket.TCP_NODELAY, 1)
        sock.settimeout(timeout)
        try:
            if attempt > 0 and is_loopback:
                sock.bind(("127.0.0.1", _next_safe_local_port()))
            sock.connect((target_host, port))
            return sock
        except OSError as exc:
            sock.close()
            last_exc = exc
            winerr = getattr(exc, "winerror", None)
            if winerr in (10013, 10048) or "10013" in str(exc) or "10048" in str(exc):
                continue
            raise
    if last_exc is not None:
        raise last_exc
    raise OSError(f"Failed connecting to {host}:{port}")


class _SafeHTTPConnection(http.client.HTTPConnection):
    def connect(self) -> None:
        timeout = float(self.timeout) if isinstance(self.timeout, (int, float)) else 15.0
        self.sock = _connect_loopback_safe(self.host, self.port, timeout)


class _SafeHTTPHandler(urllib.request.HTTPHandler):
    def http_open(self, req: urllib.request.Request) -> Any:
        return self.do_open(_SafeHTTPConnection, req)


_SAFE_URL_OPENER = urllib.request.build_opener(_SafeHTTPHandler)


def is_port_open(host: str, port: int, timeout: float = 0.8) -> bool:
    try:
        with _connect_loopback_safe(host, port, timeout):
            return True
    except OSError:
        return False


def http_probe(url: str, timeout: float = 3.0) -> tuple[int, str]:
    req = urllib.request.Request(url, method="GET")
    try:
        with _SAFE_URL_OPENER.open(req, timeout=timeout) as resp:
            body = resp.read().decode("utf-8", errors="replace")
            return resp.status, body
    except urllib.error.HTTPError as exc:
        body = exc.read().decode("utf-8", errors="replace") if exc.fp else ""
        return exc.code, body
    except Exception as exc:  # noqa: BLE001
        return 0, str(exc)


def wait_until_http(url: str, expected_statuses: set[int] | None = None, timeout_sec: float = 45.0) -> tuple[int, str]:
    wanted = expected_statuses or {200}
    deadline = time.time() + timeout_sec
    last_status, last_body = 0, ""
    while time.time() < deadline:
        last_status, last_body = http_probe(url, timeout=10.0)
        if last_status in wanted:
            return last_status, last_body
        time.sleep(0.4)
    raise RuntimeError(f"Timed out waiting for {url} -> wanted {wanted}, last={last_status}: {last_body[:240]}")


def drop_sql_databases(db_names: list[str]) -> None:
    if not db_names:
        return
    sql_statements = []
    for db in db_names:
        safe = db.replace("]", "]]")
        sql_statements.append(
            f"IF DB_ID(N'{safe}') IS NOT NULL BEGIN "
            f"ALTER DATABASE [{safe}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; "
            f"DROP DATABASE [{safe}]; END;"
        )
    joined_sql = " ".join(sql_statements)
    ps_script = (
        "$conn = New-Object System.Data.SqlClient.SqlConnection("
        "'Server=localhost;Database=master;Trusted_Connection=True;TrustServerCertificate=True;');"
        "$conn.Open();"
        f"$cmd = $conn.CreateCommand(); $cmd.CommandTimeout = 60; $cmd.CommandText = \"{joined_sql}\";"
        "$cmd.ExecuteNonQuery() | Out-Null; $conn.Close();"
    )
    subprocess.run(
        ["powershell", "-NoProfile", "-Command", ps_script],
        check=False,
        capture_output=True,
        text=True,
    )


@dataclass
class ManagedProcess:
    name: str
    proc: subprocess.Popen[Any]
    log_handle: Any
    log_path: Path


@dataclass
class LiveStackHarness:
    frontend_url: str = "http://127.0.0.1:23000"
    gateway_url: str = "http://127.0.0.1:28000"
    identity_url: str = "http://localhost:25000"
    billing_url: str = "http://localhost:25002"
    catalog_url: str = "http://localhost:25003"
    contest_url: str = "http://localhost:25004"
    payment_url: str = "http://localhost:25005"
    media_url: str = "http://localhost:25006"
    notification_url: str = "http://localhost:25007"
    community_url: str = "http://localhost:25008"
    amqp_port: int = 25672
    redis_port: int = 26379
    attached_to_existing: bool = False
    rabbitmq_online: bool = False
    redis_online: bool = False
    db_names: list[str] = field(default_factory=list)
    processes: list[ManagedProcess] = field(default_factory=list)

    def start(self) -> None:
        try:
            self._start_inner()
        except Exception:
            self.stop()
            raise

    def _start_inner(self) -> None:
        LOG_DIR.mkdir(parents=True, exist_ok=True)

        if os.environ.get("SELENIUM_ATTACH_ONLY") == "1":
            self.frontend_url = os.environ.get("SELENIUM_FRONTEND_URL", "http://127.0.0.1:3000").rstrip("/")
            self.gateway_url = os.environ.get("SELENIUM_GATEWAY_URL", "http://127.0.0.1:8000").rstrip("/")
            self.rabbitmq_online = is_port_open("127.0.0.1", 5672)
            self.redis_online = is_port_open("127.0.0.1", 6379)
            self.attached_to_existing = True
            wait_until_http(f"{self.gateway_url}/api/faqs", {200}, timeout_sec=15.0)
            wait_until_http(self.frontend_url, {200}, timeout_sec=15.0)
            return

        env_fe = os.environ.get("SELENIUM_FRONTEND_URL")
        env_gw = os.environ.get("SELENIUM_GATEWAY_URL")
        if env_fe:
            self.frontend_url = env_fe.rstrip("/")
        if env_gw:
            self.gateway_url = env_gw.rstrip("/")

        if not is_port_open("127.0.0.1", 1433, timeout=3.0):
            raise RuntimeError(
                "SQL Server (:1433) is not running. Start SQL Server or `docker compose up -d` before running live Selenium tests."
            )

        self.rabbitmq_online = is_port_open("127.0.0.1", self.amqp_port)
        self.redis_online = is_port_open("127.0.0.1", self.redis_port)

        # 0. Boot stdlib-only wire-level QA AMQP 0-9-1 (:25672) & RESP2 Redis (:26379) brokers (isolated from Docker :3000/:8000/:5672/:6379)
        if not self.rabbitmq_online or not self.redis_online:
            broker_flags: list[str] = ["--amqp-port", str(self.amqp_port), "--redis-port", str(self.redis_port)]
            if not self.rabbitmq_online:
                broker_flags.append("--amqp")
            if not self.redis_online:
                broker_flags.append("--redis")
            broker_log_path = LOG_DIR / "00-qa-infra-brokers.log"
            broker_log = broker_log_path.open("w", encoding="utf-8")
            broker_proc = subprocess.Popen(
                [sys.executable, "-u", str(REPO_ROOT / "tests" / "selenium" / "qa_infra_brokers.py"), *broker_flags],
                cwd=str(REPO_ROOT),
                stdout=broker_log,
                stderr=subprocess.STDOUT,
                text=True,
            )
            self.processes.append(ManagedProcess("00-qa-infra-brokers", broker_proc, broker_log, broker_log_path))
            broker_deadline = time.time() + 10.0
            while time.time() < broker_deadline:
                self.rabbitmq_online = is_port_open("127.0.0.1", self.amqp_port)
                self.redis_online = is_port_open("127.0.0.1", self.redis_port)
                if self.rabbitmq_online and self.redis_online:
                    break
                time.sleep(0.2)
            if not (self.rabbitmq_online and self.redis_online):
                raise RuntimeError(
                    f"QA Infra Brokers failed to bind (amqp={self.rabbitmq_online}, redis={self.redis_online}). "
                    f"Check {broker_log_path}"
                )

        tag = f"SelQa{int(time.time()) % 100000}"
        db_identity = f"JamesThew_{tag}_Identity"
        db_payment = f"JamesThew_{tag}_Payment"
        db_billing = f"JamesThew_{tag}_Billing"
        db_catalog = f"JamesThew_{tag}_Catalog"
        db_contest = f"JamesThew_{tag}_Contest"
        db_community = f"JamesThew_{tag}_Community"
        db_media = f"JamesThew_{tag}_Media"
        db_notif = f"JamesThew_{tag}_Notif"

        self.db_names = [
            db_notif,
            db_media,
            db_community,
            db_contest,
            db_catalog,
            db_billing,
            db_payment,
            db_identity,
        ]

        def sql_conn(db_name: str) -> str:
            return f"Server=localhost;Database={db_name};Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True;"

        mq_enabled = "true" if self.rabbitmq_online else "false"
        redis_enabled = "true" if self.redis_online else "false"
        common_jwt = {
            "Jwt__Key": JWT_SIGNING_KEY,
            "Jwt__Issuer": "JamesThewApi",
            "Jwt__Audience": "JamesThewClient",
            "RabbitMQ__Enabled": mq_enabled,
            "RabbitMQ__HostName": "127.0.0.1",
            "RabbitMQ__Host": "127.0.0.1",
            "RabbitMQ__Port": str(self.amqp_port),
            "Redis__Enabled": redis_enabled,
            "Redis__Host": "127.0.0.1",
            "Redis__Port": str(self.redis_port),
            "ConnectionStrings__Redis": f"127.0.0.1:{self.redis_port},abortConnect=false,connectTimeout=500,syncTimeout=500",
            "Redis__Configuration": f"127.0.0.1:{self.redis_port},abortConnect=false,connectTimeout=500,syncTimeout=500",
        }

        # 1. Boot Identity Backend (:25000) first so DbInitializer creates & seeds Legacy DB
        self._spawn_dotnet(
            name="01-identity-backend",
            workdir=REPO_ROOT / "backend",
            dll_rel="bin/Debug/net10.0/backend.dll",
            port=25000,
            extra_env={
                **common_jwt,
                "ASPNETCORE_ENVIRONMENT": "Development",
                "ConnectionStrings__DefaultConnection": sql_conn(db_identity),
                "Seed__AdminPassword": ADMIN_PASSWORD,
                "Seed__DemoMemberPassword": DEMO_MEMBER_PASSWORD,
                "Billing__Enabled": "true",
                "Billing__BaseUrl": self.billing_url,
                "Billing__ServiceKey": INTERNAL_SERVICE_KEY,
                "Cors__AllowedOrigins__0": "http://localhost:23000",
                "Cors__AllowedOrigins__1": "http://127.0.0.1:23000",
            },
        )
        wait_until_http(f"{self.identity_url}/api/faqs", {200}, timeout_sec=60.0)

        # 2. Boot Payment (:25005) & Billing (:25002)
        self._spawn_dotnet(
            name="02-payment-service",
            workdir=REPO_ROOT / "services" / "payment",
            dll_rel="bin/Debug/net10.0/JamesThew.PaymentService.dll",
            port=25005,
            extra_env={
                **common_jwt,
                "ASPNETCORE_ENVIRONMENT": "Development",
                "ConnectionStrings__PaymentConnection": sql_conn(db_payment),
                "ConnectionStrings__LegacyConnection": sql_conn(db_identity),
                "Payment__ServiceKey": INTERNAL_SERVICE_KEY,
            },
        )
        wait_until_http(f"{self.payment_url}/health", {200}, timeout_sec=35.0)

        self._spawn_dotnet(
            name="03-billing-service",
            workdir=REPO_ROOT / "services" / "billing",
            dll_rel="bin/Debug/net10.0/JamesThew.BillingService.dll",
            port=25002,
            extra_env={
                **common_jwt,
                "ASPNETCORE_ENVIRONMENT": "Development",
                "ConnectionStrings__BillingConnection": sql_conn(db_billing),
                "ConnectionStrings__LegacyConnection": sql_conn(db_identity),
                "Billing__ServiceKey": INTERNAL_SERVICE_KEY,
                "Payment__BaseUrl": self.payment_url,
                "Payment__ServiceKey": INTERNAL_SERVICE_KEY,
            },
        )
        wait_until_http(f"{self.billing_url}/health", {200}, timeout_sec=35.0)

        # 3. Boot Catalog (:25003), Contest (:25004), Community (:25008), Media (:25006), Notification (:25007)
        self._spawn_dotnet(
            name="04-catalog-service",
            workdir=REPO_ROOT / "services" / "catalog",
            dll_rel="bin/Debug/net10.0/JamesThew.CatalogService.dll",
            port=25003,
            extra_env={
                **common_jwt,
                "ASPNETCORE_ENVIRONMENT": "Development",
                "ConnectionStrings__CatalogConnection": sql_conn(db_catalog),
                "ConnectionStrings__LegacyConnection": sql_conn(db_identity),
                "Billing__BaseUrl": self.billing_url,
            },
        )
        self._spawn_dotnet(
            name="05-contest-service",
            workdir=REPO_ROOT / "services" / "contest",
            dll_rel="bin/Debug/net10.0/JamesThew.ContestService.dll",
            port=25004,
            extra_env={
                **common_jwt,
                "ASPNETCORE_ENVIRONMENT": "Development",
                "ConnectionStrings__ContestConnection": sql_conn(db_contest),
                "ConnectionStrings__LegacyConnection": sql_conn(db_identity),
            },
        )
        self._spawn_dotnet(
            name="06-community-service",
            workdir=REPO_ROOT / "services" / "community",
            dll_rel="bin/Debug/net10.0/JamesThew.CommunityService.dll",
            port=25008,
            extra_env={
                **common_jwt,
                "ASPNETCORE_ENVIRONMENT": "Development",
                "ConnectionStrings__CommunityConnection": sql_conn(db_community),
                "ConnectionStrings__LegacyConnection": sql_conn(db_identity),
            },
        )
        self._spawn_dotnet(
            name="07-media-service",
            workdir=REPO_ROOT / "services" / "media",
            dll_rel="bin/Debug/net10.0/JamesThew.MediaService.dll",
            port=25006,
            extra_env={
                **common_jwt,
                "ASPNETCORE_ENVIRONMENT": "Development",
                "ConnectionStrings__MediaConnection": sql_conn(db_media),
                "Cloudinary__CloudName": os.environ.get("CLOUDINARY_CLOUD_NAME", "jamesthew-sel-qa"),
                "Cloudinary__ApiKey": os.environ.get("CLOUDINARY_API_KEY", "123456789012345"),
                "Cloudinary__ApiSecret": os.environ.get("CLOUDINARY_API_SECRET", "selenium-qa-local-ticket-signing-key"),
            },
        )
        self._spawn_dotnet(
            name="08-notification-service",
            workdir=REPO_ROOT / "services" / "notification",
            dll_rel="bin/Debug/net10.0/JamesThew.NotificationService.dll",
            port=25007,
            extra_env={
                **common_jwt,
                "ASPNETCORE_ENVIRONMENT": "Development",
                "ConnectionStrings__NotificationConnection": sql_conn(db_notif),
                "ConnectionStrings__LegacyConnection": sql_conn(db_identity),
            },
        )

        wait_until_http(f"{self.catalog_url}/health", {200}, timeout_sec=40.0)
        wait_until_http(f"{self.contest_url}/health", {200}, timeout_sec=40.0)
        wait_until_http(f"{self.community_url}/health", {200}, timeout_sec=40.0)
        wait_until_http(f"{self.media_url}/health", {200}, timeout_sec=40.0)
        wait_until_http(f"{self.notification_url}/api/notifications/push-config", {200}, timeout_sec=40.0)
        wait_until_http(f"{self.notification_url}/health", {200}, timeout_sec=40.0)

        # 4. Boot YARP API Gateway (:28000) wired to the isolated QA microservices
        self._spawn_dotnet(
            name="09-yarp-gateway",
            workdir=REPO_ROOT / "gateway",
            dll_rel="bin/Debug/net10.0/JamesThew.Gateway.dll",
            port=28000,
            extra_env={
                **common_jwt,
                "ASPNETCORE_ENVIRONMENT": "Development",
                "Cors__AllowedOrigins__0": "http://localhost:23000",
                "Cors__AllowedOrigins__1": "http://127.0.0.1:23000",
                "ReverseProxy__Clusters__backend-cluster__Destinations__primary__Address": self.identity_url,
                "ReverseProxy__Clusters__billing-cluster__Destinations__primary__Address": self.billing_url,
                "ReverseProxy__Clusters__catalog-cluster__Destinations__primary__Address": self.catalog_url,
                "ReverseProxy__Clusters__contest-cluster__Destinations__primary__Address": self.contest_url,
                "ReverseProxy__Clusters__payment-cluster__Destinations__primary__Address": self.payment_url,
                "ReverseProxy__Clusters__media-cluster__Destinations__primary__Address": self.media_url,
                "ReverseProxy__Clusters__notification-cluster__Destinations__primary__Address": self.notification_url,
                "ReverseProxy__Clusters__community-cluster__Destinations__primary__Address": self.community_url,
            },
        )
        wait_until_http("http://localhost:28000/health", {200}, timeout_sec=30.0)
        wait_until_http("http://localhost:28000/api/faqs", {200}, timeout_sec=30.0)

        # 5. Boot Production-Parity SPA Edge Server (:23000) serving frontend/dist & proxying /api + /hub -> :28000
        fe_dir = REPO_ROOT / "frontend"
        if not (fe_dir / "dist" / "index.html").exists():
            subprocess.run(["npm", "run", "build"], cwd=str(fe_dir), check=True, shell=True)
        fe_log_path = LOG_DIR / "10-spa-edge-frontend.log"
        fe_log = fe_log_path.open("w", encoding="utf-8")
        fe_env = os.environ.copy()
        fe_env["EDGE_HOST"] = "127.0.0.1"
        fe_env["EDGE_PORT"] = "23000"
        fe_env["GATEWAY_HOST"] = "127.0.0.1"
        fe_env["GATEWAY_PORT"] = "28000"
        fe_proc = subprocess.Popen(
            ["node", str(REPO_ROOT / "tests" / "selenium" / "spa_edge_server.mjs")],
            cwd=str(fe_dir),
            env=fe_env,
            stdout=fe_log,
            stderr=subprocess.STDOUT,
            text=True,
        )
        self.processes.append(ManagedProcess("10-spa-edge-frontend", fe_proc, fe_log, fe_log_path))
        wait_until_http(self.frontend_url, {200}, timeout_sec=30.0)

    def _spawn_dotnet(self, name: str, workdir: Path, dll_rel: str, port: int, extra_env: dict[str, str]) -> None:
        dll_path = workdir / dll_rel
        if not dll_path.exists():
            raise FileNotFoundException(f"Compiled DLL missing: {dll_path}. Run `dotnet build` first.")
        env = os.environ.copy()
        env.update(extra_env)
        env["ASPNETCORE_URLS"] = f"http://localhost:{port}"

        log_path = LOG_DIR / f"{name}.log"
        log_handle = log_path.open("w", encoding="utf-8")
        proc = subprocess.Popen(
            ["dotnet", str(dll_path)],
            cwd=str(workdir),
            env=env,
            stdout=log_handle,
            stderr=subprocess.STDOUT,
            text=True,
        )
        self.processes.append(ManagedProcess(name, proc, log_handle, log_path))

    def probe_all_service_health(self) -> dict[str, dict[str, Any]]:
        targets = {
            "gateway": f"{self.gateway_url}/health",
            "identity_via_gateway": f"{self.gateway_url}/api/auth/me",
            "catalog_via_gateway": f"{self.gateway_url}/api/faqs",
            "contest_via_gateway": f"{self.gateway_url}/api/contests",
            "announcements_via_gateway": f"{self.gateway_url}/api/announcements",
            "notification_push_config_via_gateway": f"{self.gateway_url}/api/notifications/push-config",
        }
        if not self.attached_to_existing:
            targets.update(
                {
                    "payment_direct_health": f"{self.payment_url}/health",
                    "billing_direct_health": f"{self.billing_url}/health",
                    "catalog_direct_health": f"{self.catalog_url}/health",
                    "contest_direct_health": f"{self.contest_url}/health",
                    "community_direct_health": f"{self.community_url}/health",
                    "media_direct_health": f"{self.media_url}/health",
                    "notification_direct_health": f"{self.notification_url}/health",
                }
            )
        report: dict[str, dict[str, Any]] = {}
        for key, url in targets.items():
            code, body = http_probe(url, timeout=10.0)
            report[key] = {"url": url, "status": code, "body": body[:200]}
        return report

    def api_get_json(self, path: str, token: str | None = None) -> tuple[int, Any]:
        return self.api_request_json("GET", path, body=None, token=token)

    def api_request_json(
        self,
        method: str,
        path: str,
        body: Any = None,
        token: str | None = None,
        extra_headers: dict[str, str] | None = None,
    ) -> tuple[int, Any]:
        headers: dict[str, str] = {"Accept": "application/json"}
        payload_bytes: bytes | None = None
        if body is not None:
            headers["Content-Type"] = "application/json"
            payload_bytes = json.dumps(body).encode("utf-8")
        if token:
            headers["Authorization"] = f"Bearer {token}"
        if extra_headers:
            headers.update(extra_headers)

        req = urllib.request.Request(
            f"{self.gateway_url}{path}",
            data=payload_bytes,
            headers=headers,
            method=method.upper(),
        )
        try:
            with _SAFE_URL_OPENER.open(req, timeout=15.0) as resp:
                raw = resp.read().decode("utf-8", errors="replace")
                return resp.status, json.loads(raw) if raw else None
        except urllib.error.HTTPError as exc:
            raw = exc.read().decode("utf-8", errors="replace") if exc.fp else ""
            try:
                parsed = json.loads(raw) if raw else None
            except json.JSONDecodeError:
                parsed = raw
            return exc.code, parsed
        raise RuntimeError(f"Failed {method} {path}")

    def stop(self) -> None:
        for item in reversed(self.processes):
            try:
                if item.proc.poll() is None:
                    item.proc.terminate()
                    try:
                        item.proc.wait(timeout=5.0)
                    except subprocess.TimeoutExpired:
                        item.proc.kill()
            finally:
                item.log_handle.close()
        self.processes.clear()

        if self.db_names and not self.attached_to_existing:
            time.sleep(0.5)
            drop_sql_databases(self.db_names)
            self.db_names.clear()
