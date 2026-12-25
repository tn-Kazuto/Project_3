# James Thew Culinary Atelier — Capstone Report & Evidence Package (v2.1)

- **Release Date:** `2026-12-25`
- **Acceptance Status:** **100.0% PASS (`25,391 / 25,391` automated checks · `0` Fail)**
- **Open Items (`"TBD"` / `"Not Run"`):** **`0`** across all Word and Excel documents in `report/`

## 1. Package Structure & Reading Guide

| File / Folder | Role in Package | Highlights / Version |
|---|---|---|
| [`01-Project-Report-Dossier.docx`](01-Project-Report-Dossier.docx) | Capstone Executive Summary Dossier | v2.1 · Architecture diagram + QA Verification Dashboard |
| [`SRS.docx`](SRS.docx) | Frozen Software Requirements Specification | v2.1 · Resolves `Q-01..Q-13`, `CHEF` role (`TipCreators`), `10% Admin / 90% Chef` model |
| [`UseCases.docx`](UseCases.docx) | 14 Use Case Specifications & UML Diagrams | v2.1 · 4 newly rendered English UML diagrams, includes `UC-ADM-01`, Chef Studio, Recipe Sharing & `NotificationSchedules` |
| [`ERD.docx`](ERD.docx) | Canonical SQL Server ERD (`JamesThewDb`) | v2.1 · Official SSMS Database Diagram (`12` tables, `99` columns, `14` FKs) + Microservices appendix |
| [`TestCases.docx`](TestCases.docx) | 4-Tier QA Design & Live Execution Report | v2.1 · QA Dashboard, 49 live Selenium workflows, 13 domains, 6 core bugs + `ADM-04` |
| [`James-Thew-Test-Cases.xlsx`](James-Thew-Test-Cases.xlsx) | 231-Case Design Register Workbook | 4 sheets · `231 / 231 Pass` + `Full 12,509 QA Summary` sheet |
| [`00-JamesThew-automation-execution-report.xlsx`](00-JamesThew-automation-execution-report.xlsx) | 1-to-1 Execution Report (12,460 Master Cases) | 14 sheets · `12,460 / 12,460 Pass` (`0` Blocked, `0` Fail) |
| [`Test-Execution-Report.md`](Test-Execution-Report.md) | Detailed Markdown Execution Report | Full 4-tier metrics, 49 workflows, 93 CSV groups, resolved bugs & video links |
| [`videos/`](videos/) | **Video & English Subtitle Evidence Folder** | **2 videos (`50.32 MB`: `.mp4`, `.webm`) + 4 subtitle files (`.srt`, `.vtt`, 118 cues)** |

## 2. Attached Evidence Videos (`report/videos/`)

1. **Full Live Selenium 4 Automation Run (`12,509 / 12,509 PASS`)**
   - File: [`videos/jamesthew-full-automation-12509-tests.mp4`](videos/jamesthew-full-automation-12509-tests.mp4) (`36.47 MB`, H.264, `1440×960`, `02:41`, `1,608` frames, burned-in English subtitles)
   - Sidecar subtitles: [`videos/jamesthew-full-automation-12509-tests.en.srt`](videos/jamesthew-full-automation-12509-tests.en.srt) / [`videos/jamesthew-full-automation-12509-tests.en.vtt`](videos/jamesthew-full-automation-12509-tests.en.vtt) (`66` cues)
2. **Full Core Features Product Walkthrough (`1600×900 HD`)**
   - File: [`videos/JamesThew-Core-Features-Full-Demo-EN-Sub.webm`](videos/JamesThew-Core-Features-Full-Demo-EN-Sub.webm) (`13.85 MB`, VP9, `06:48`)
   - English subtitles: [`videos/JamesThew-Core-Features-Full-Demo-EN.srt`](videos/JamesThew-Core-Features-Full-Demo-EN.srt) / [`videos/JamesThew-Core-Features-Full-Demo-EN.vtt`](videos/JamesThew-Core-Features-Full-Demo-EN.vtt) (`52` cues)

## 3. Automated Verification Summary (2026-12-25)

| Test Runner Tier | Passed / Total | Failed | Duration / Notes |
|---|---:|---:|---|
| Live Selenium 4 Chrome (Zero Mocks · 12 processes) | **12,509 / 12,509** | 0 | `258.66s` (`49` interactive + `12,460` CSV 1-to-1) |
| Backend xUnit (`.NET 10`) | **9,107 / 9,107** | 0 | 8 microservices + YARP Gateway + Shared Contracts |
| Notification xUnit (`.NET 10`) | **1,315 / 1,315** | 0 | `NotificationSchedules`, `SubscriptionReminderWorker`, SignalR/FCM/SMTP |
| Frontend Vitest (`44` test files) | **2,460 / 2,460** | 0 | React 19 + Testing Library + A11y + debounce |
| **TOTAL (4 PRIMARY TIERS)** | **25,391 / 25,391** | **0** | **100.0% PASS** |

> *Supplemental Gates:* Playwright E2E Smoke (`35 / 35 PASS`, 2026-12-23) · Vite Initial JS Bundle (`127.7 KiB gzip` / `293.0 KiB` budget, `27` lazy chunks).

## 4. Test Reproduction Commands (Windows PowerShell)

```powershell
# 1. Collect & re-run the full Live Selenium 4 suite (12,509 scenarios)
pytest tests/selenium --collect-only
pytest tests/selenium -v

# 2. Backend & Notification xUnit (.NET 10)
dotnet test .\tests\backend.tests --no-build
dotnet test .\tests\notification.tests --no-build

# 3. Frontend Vitest (React 19)
cd frontend; npx vitest run
```
