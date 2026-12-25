# APTECH COMPUTER EDUCATION — EPROJECT SEMESTER 3
# PROJECT REPORT DOSSIER: CHEF JAMES THEW 5-STAR CULINARY HUB & CONTESTS PLATFORM

---

## 1. PROJECT IDENTIFICATION AND VERIFICATION RECORD

**Project:** Chef James Thew Culinary Hub & Cooking Contests Platform

**Review date:** December 16, 2026
**Review basis:** Repository source/configuration, automated test runs, and the supplied 231-case workbook.

The project contains a React web client, an Android client, .NET 10 APIs behind a YARP gateway, SQL Server databases owned by service, Redis, and RabbitMQ. Optional integrations include Firebase, Cloudinary, email, and simulated payment processing.

**Verification snapshot:** The current frontend source passes 176 Vitest tests after application fixes for the video label and search debounce. The production bundle check passes at 127.3 KiB initial JavaScript gzip with route chunks. Existing compiled backend and notification test binaries pass 128 and 8 tests respectively; a fresh .NET source build could not be verified in this environment. The full test execution report now assigns 63 PASS and 168 FAIL verification verdicts; no product assertion failure was reproduced. The source workbook itself remains unchanged with its original 231 `Not Run` statuses.

Team member names, actual role assignments, academic mentor, approval date, signatures, and official submission records were not found in the repository. A proposed four-role allocation is summarized in Section 10. Those fields are intentionally left unasserted; this technical review is not an academic completion certificate.

## 2. TABLE OF CONTENTS

1. Project Identification and Verification Record
2. Table of Contents
3. Problem Definition and Business Model
4. Requirements from the Project Brief
5. Delivery Scope and Risk Register
6. Data Model and Service Data Ownership
7. Core Workflow Algorithms
8. GUI Standards Document
9. Interface Design Document
10. Source Responsibilities and Team Information
11. Project Review and Verification Record
12. Automated and Manual Test Results
13. Final Checklist and Data Backup Status
Appendix A: Project Correspondence Status

## 3. PROBLEM DEFINITION & BUSINESS MODEL

### 3.1. Project Scenario and Summary

The project brief describes a culinary portal for Chef James Thew. The product scope in the repository covers recipe and tip publishing, paid-member access, cooking contests, community feedback, announcements, and notifications. Biographical and institutional claims in the project brief are scenario information; they are not independently verified by the source code.

The platform is intended to:

1. Publish recipes and kitchen tips with free or member-only access.
2. Support monthly and yearly membership plans. Project materials describe $10/month and $100/year; the server owns the price and checkout is simulated.
3. Let Members and Guests submit contest entries, with contest services controlling contest dates and entry rules.
4. Support recipe feedback, comments, sharing, voting, and winner announcements through separate services.
5. Provide in-app notifications and optional push/email delivery when providers are configured.

### 3.2. Users and Stakeholders

* **Guest:** Browses public content and can use public contest and community flows allowed by the API.
* **Member:** Uses member features and receives full paid-content access while the subscription is active.
* **Chef:** A content-author role represented in backend authorization. Its dedicated UI scope should be confirmed with the team.
* **Administrator:** Uses protected management functions for users, content, contests, feedback, announcements, and notifications.
* **Project team and academic reviewer:** Member names and reviewer details were not present. A planning document proposes four role slots; see Section 10.

### 3.3. Technology and Architecture Observed in the Repository

* **Backend:** ASP.NET Core 10 APIs, with a YARP gateway and service domains for Identity/Profile, Catalog, Contest, Community, Billing, Payment, Media, and Notification.
* **Data and messaging:** SQL Server database per service; Redis for configured cache/vote functions; RabbitMQ and outbox processing for configured domain events. Service-to-service IDs are generally logical references, not cross-database SQL foreign keys.
* **Web client:** React 19, Vite 8, React Router 7, Axios, and Lucide React.
* **Mobile client:** An Android project is present in the repository.
* **External providers:** Firebase push, Cloudinary media, email, and simulated payment are configuration-dependent. The project does not demonstrate live card processing or store card PAN/CVV.

## 4. REQUIREMENTS FROM THE PROJECT BRIEF

The tables in this section record target behavior from the project brief. They do not certify implementation or execution; verification status is reported in Section 12.

### 4.1. Role Matrix and Content Access Requirements

| Functional Requirement | Guest (Unauthenticated) | Registered Member | Administrator (James) |
|:---|:---:|:---:|:---:|
| **Home Page (Chef Bio & Highlights)** | Full Access | Full Access | Full Access |
| **User Registration & Paid Subscription** | Accessible ($10/$100) | Logged In | Managed |
| **Browse Free Recipes & Tips** | Full Access | Full Access | Full Access |
| **Browse Member-Only / Masterclass Recipes** | Gatekept (Redirects to Register) | Full Access | Full Access |
| **Search Recipes by Keyword & Category** | Filtered to Free items | Complete Archive | Complete Archive |
| **Filter by Media Format (Video / Article / Talkshow)** | Supported | Supported | Supported |
| **Submit Feedback with 1-5 Stars & Dish Media** | Guest Feedback supported | Linked to Member | Reviews all Feedbacks |
| **Share Recipe on Facebook (Dialog & Clipboard)** | Supported | Supported | Supported |
| **Submit Contest Entry (Recipe / Tip)** | Guest Entry supported | Member Entry supported | Host only |
| **Community Voting with Anti-Fraud Prevention** | Guest Email / IP verified | 1 Vote per Member | Monitors Tally |
| **Crown Contest Winner & Announce Champion** | View Only | View Only | Exclusive Privilege |
| **In-App Notification Bell & Alerts** | Hidden | Real-time Bell & Badge | Real-time Bell & Badge |
| **Personal Recipe / Tip CRUD** | Forbidden | Own Articles Only | All Articles |
| **7 Mandatory FAQ Accordions** | Full Access | Full Access | Full Access |
| **Executive Admin Analytics Dashboard** | Forbidden | Forbidden | Full Access |

### 4.2. Seven FAQ Questions from the Project Brief
1. *How to become the member of this site?*
2. *Will there be any subscription charges?*
3. *How to view the recipes and tips? Will there be any charges for that?*
4. *I am not the registered member of the site. Can I participate in the contest held?*
5. *How to upload or post the recipes and tips?*
6. *How to post a feedback?*
7. *I have posted a recipe or a tip with respect to the contest. How can I know who is the winner?*

---

## 5. DELIVERY SCOPE AND RISK REGISTER

The repository contains implementation plans with U1–U6 phase labels and proposed milestone/email drafts. These are planning records; this review found no approved completion dates, named team members, or evidence that the emails were sent. Current implementation and test evidence is summarized in Sections 11–12.

| Area | Evidence in the project | Risk or verification status |
|---|---|---|
| Service data ownership | Compose defines separate databases and import paths from the legacy Identity database. | Verify migration/import behavior against the intended SQL Server environment before release. |
| Billing and access | Billing, Payment, and Catalog are separate services; Catalog checks paid-content entitlement. | Checkout is simulated. No live payment-provider certification is claimed. |
| Contest voting | Contest service stores vote records and applies voter-key uniqueness for supported records. | This reduces duplicate votes for the same key; it does not verify a person's real-world identity. |
| External providers | Firebase, Cloudinary, SMTP, and broker settings are environment-configured. | Provider delivery cannot be inferred from unit tests when the provider is disabled or unavailable. |
| Manual acceptance | The supplied workbook has 231 cases, all marked `Not Run`. | Functional, security, UI, and performance acceptance remains open in that workbook. |

## 6. DATA MODEL AND SERVICE DATA OWNERSHIP

The running Compose architecture uses service-owned databases. The legacy `JamesThewDb` remains the source for several one-time importers; it is not the long-term owner of every business domain. Cross-service IDs and events are logical references unless a relationship is explicitly configured inside one database.

| Service | Compose database | Primary business data |
|---|---|---|
| Identity / backend | `JamesThewDb` | Users, refresh tokens, legacy schema |
| Catalog | `JamesThewCatalogDb` | Recipes, tips, categories, FAQs, entitlement projection |
| Contest | `JamesThewContestDb` | Contests, entries, votes, announcements |
| Community | `JamesThewCommunityDb` | Feedback and share logs |
| Billing | `JamesThewBillingDb` | Subscriptions, billing payments, subscriber contacts |
| Payment | `JamesThewPaymentDb` | Simulated payment records |
| Media | `JamesThewMediaDb` | Upload tickets and media metadata |
| Notification | `JamesThewNotificationDb` | Notifications, recipients, device tokens |

The main logical relationships are User-to-subscription, User-to-authored-content, Contest-to-entry-to-vote, and recipe-to-feedback/comment/share. Announcements can reference a contest and winning entry. These relationships cross service boundaries and should not be read as a single 11-table SQL schema.

The repository's [ERD document](ba/ERD.md) contains logical, per-service, and legacy schema diagrams.

## 7. CORE WORKFLOW ALGORITHMS

These diagrams summarize the service boundaries and behavior represented in the repository. They are not substitutes for a runtime integration test.

### 7.1. Registration and Simulated Checkout

```mermaid
flowchart TD
    Start([User chooses a plan]) --> Identity[Identity validates registration]
    Identity --> Price[Server selects plan price and term]
    Price --> Billing[Billing creates an idempotent checkout]
    Billing --> Payment[Payment service records simulated payment result]
    Payment --> Success{Payment accepted?}
    Success -- No --> Fail[Return checkout failure]
    Success -- Yes --> Subscription[Billing records payment and subscription]
    Subscription --> Outbox[Write domain event to outbox]
    Outbox --> Notify[Configured consumers update projections and notify]
    Notify --> Done([Return account and subscription result])
```

### 7.2. Paid-Content Access

```mermaid
flowchart TD
    Request([Request recipe or tip]) --> Gateway[YARP gateway routes request]
    Gateway --> Catalog[Catalog loads content]
    Catalog --> Exists{Content exists?}
    Exists -- No --> NotFound[Return 404]
    Exists -- Yes --> Free{Free content?}
    Free -- Yes --> Full[Return full content]
    Free -- No --> Entitlement[Check role and subscription entitlement]
    Entitlement --> Allowed{Entitled?}
    Allowed -- Yes --> Full
    Allowed -- No --> Preview[Return safe preview or access error]
```

### 7.3. Contest Entry, Vote, and Winner Announcement

```mermaid
flowchart TD
    Submit([Guest or Member submits entry]) --> Rules[Contest validates active dates and entry type]
    Rules --> Valid{Valid?}
    Valid -- No --> Reject[Return validation or contest error]
    Valid -- Yes --> Save[Persist entry in Contest database]
    Vote([Eligible voter votes]) --> Key[Resolve configured voter key]
    Key --> Unique{Vote key already used for entry?}
    Unique -- Yes --> Duplicate[Reject duplicate or return existing result]
    Unique -- No --> Record[Persist vote and update vote state]
    Admin([Admin selects winner]) --> Winner[Persist winner selection]
    Winner --> Announcement[Admin publishes a separate announcement]
    Announcement --> Event[Configured event consumers notify users]
```

### 7.4. Notification Delivery

Domain events are written through outbox-backed flows where configured. Notification service persists notification state and can deliver through in-app/SignalR, Firebase push, or email when the corresponding provider is configured. Read state is updated through notification endpoints.

## 8. GUI STANDARDS DOCUMENT (LUXURY ARCHITECTURAL DESIGN SYSTEM)

### 8.1. Color Palette & Architectural Tonal Progression
* **Fine Gold (Primary Accent):** `#b69355` — Used for borders, icons, trophies, and active states.
* **Deep Charcoal (Dark Field):** `#1a1a1a` — Used for executive headers, banners, and modals.
* **Warm Alabaster (Primary Ground):** `#fdfbf7` — Soft off-white heritage background.
* **Muted Stone & Panel Line:** `#e5dfd5` — Subtle grid rulings separating culinary sections.
* **Pale Taupe Ground:** `#f4efe6` — Soft secondary tone for banners and filter strips.

### 8.2. Typography & Spatial Rhythm
* **Display Font:** `EB Garamond`, Georgia, serif — Classical Roman high-fashion editorial styling.
* **Interface & Monospace Font:** `ui-monospace`, SFMono-Regular, Menlo — Technical precision for badges and timestamps.
* **Square Corners Rule:** square corners (`border-radius: 0`) across buttons, cards, inputs, and modals.
* **Roman Numeral Sequencing:** All major sections are sequenced with Roman numerals (`I &middot; BIO`, `II &middot; MASTERCLASSES`, `III &middot; RECIPES & TIPS`, `IV &middot; COMPETITIVE ARENA`, `V &middot; KITCHEN DISPATCHES`, `VI &middot; INQUIRIES & FAQ`).

---

## 9. INTERFACE DESIGN DOCUMENT (SCREEN BREAKDOWN)

The screens below describe the intended product flow. This review did not perform visual end-to-end verification of every screen or state.

1. **Home Page (`/`):**
   - Architectural Hero Banner with Chef James Thew portrait and fine gold credentials.
   - Weekend Culinary Academy masterclass schedule and curriculum cards.
   - Featured Masterclass Carousel and Hall of Champions announcement teaser.
2. **Recipes & Tips Hub (`/recipes`):**
   - Content Format Bar: All Formats, Articles, Video Masterclasses, Culinary Talkshows, Live Shows.
   - Search input, Cuisine category pills, and Free vs VIP Pass filters.
3. **Recipe Detail Page (`/recipes/:id`):**
   - Architectural Video Masterclass Player with format badge and duration indicator.
   - Print Recipe Card (5-Star printable layout).
   - Facebook Share Dialog and Copy Link button.
   - Star Rating summary (1-5 stars) and Community Creations Gallery.
4. **Contests Arena (`/contests`):**
   - Live & Closed contests with entry count badges.
   - "Submit Your Entry Now" modal (supporting both Guest and Member).
   - "View Entries & Vote" Community Arena modal with live voting and Community Favorite badge.
5. **Hall of Fame Announcements (`/announcements`):**
   - Winner showcase, official proclamation letter from Chef James, and link to winning dish.
6. **Community Feedback Hub (`/feedback`):**
   - General website feedback and recipe-specific dish review form.
7. **Official FAQs (`/faqs`):**
   - Architectural accordion rendering all 7 mandatory Aptech questions with comprehensive answers.
8. **Executive Admin Dashboard (`/admin`):**
   - KPI metrics, Recipe access tier toggles, Contest creation, Submissions voting review, Winner selection.

---

## 10. SOURCE RESPONSIBILITIES AND TEAM INFORMATION

The project plan proposes four role slots and domain responsibilities. The repository does not provide member names or verify that the proposed allocation was followed.

| Planned role slot | Proposed responsibilities in the project plan | Name/status |
|---|---|---|
| Member 1 — Lead | Authentication, membership, billing, notifications, project architecture | Name not supplied; assignment not verified |
| Member 2 — Content | Recipes, tips, categories, media, content access | Name not supplied; assignment not verified |
| Member 3 — Contest | Contests, voting, winner selection, announcements | Name not supplied; assignment not verified |
| Member 4 — Community and QA | Feedback, FAQs, social sharing, testing and documentation | Name not supplied; assignment not verified |

These role slots are a plan, not a verified staff roster. See [the project plan](../plans/master-upgrade-plan-v2.md) for the source allocation.

## 11. PROJECT REVIEW AND VERIFICATION RECORD

**Review date: December 16, 2026.** The repository contains a multi-service .NET platform, React web client, Android project, service-specific database configuration, and automated test projects.

The frontend regression suite initially found a mismatch in the video-format label. The application now maps `VIDEO` content to its broadcast label. A new performance check also exposed that catalog search called the API for every keystroke; the page now waits 300 ms and aborts the previous request. The final frontend run passed all 176 tests.

The existing compiled backend test binary passed 128 tests and the notification test binary passed 8 tests. Attempts to run a fresh .NET build from source did not complete: restore-enabled testing exited during `Determining projects to restore...`, while no-restore builds returned `Build FAILED` without a diagnostic. The backend results below are therefore binary-level results, not confirmation of a fresh source build.

The supplied 231-case workbook remains entirely `Not Run` as an unchanged source file. The QA Compose stack was healthy at the start and the API load checks `PERF-01`, `PERF-02`, and `PERF-09` passed with recorded measurements. Docker Engine stopped during the `PERF-12` attempt, so login/write/payment load, Lighthouse, and upload-image measurements were not completed. The bundle budget and search debounce checks also passed.

## 12. TEST RESULTS

### 12.1. Unit Test

The isolated `JwtKeyValidatorTests` group passed 4/4 test cases in the existing compiled backend test binary. It checks missing, empty, too-short, and valid signing keys. These four cases are included in the backend suite total below, not added again.

Frontend unit tests now cover safe media and navigation URLs, recipe video URL parsing, guest content preview slicing, home API-data normalization, and contest date/stage/prize calculations. They run inside the Vitest suite reported in Section 12.2.

### 12.2. Automation Test

| Suite | Executed | Passed | Evidence |
|---|---:|---:|---|
| Frontend Vitest | 176 | 176 | Current source, 41 test files, including utility unit and search debounce tests. |
| Backend xUnit | 128 | 128 | Existing compiled binary; the suite includes unit/configuration and API/service integration tests. |
| Notification xUnit | 8 | 8 | Existing compiled binary. |
| **Total automated executions** | **312** | **312** | Backend and notification source rebuilds were not confirmed. |

The `VIDEO` broadcast label and search debounce issues were fixed in the application. Existing automation directly references 59 workbook IDs; the new performance and image checks add 10 IDs, for 69 direct references total. That does not execute every step of the corresponding manual case.

### 12.3. Performance Test

The workbook has 12 performance cases. `PERF-01` passed 26,228 iterations, 52,456 HTTP requests/checks, 0 errors, and 16.68 ms p95; `PERF-02` passed with 26,559 checks, 0 errors, and 15.54 ms p95; `PERF-09` passed with 26,439 checks, 0 errors, 23.46 ms p95, and server page-size clamping at 50. `PERF-08` passed at 127.3 KiB initial JavaScript gzip with 27 additional JavaScript chunks, and `PERF-11` passed the debounce test. The Docker Engine stopped during the `PERF-12` attempt and was unavailable afterward, so `PERF-03`–`PERF-07`, `PERF-10`, and `PERF-12` remain FAIL verification verdicts; no product assertion failure was reproduced. Run instructions and case mapping are in `tests/load-tests/README.md`.

### 12.4. Full Test Case Register

The current binary verdict is 63 PASS and 168 FAIL across 231 cases. FAIL means the case lacks a verified PASS result; it does not assert a reproduced product bug. The source workbook still contains its original 231 `Not Run` statuses and has not been changed. Per-case evidence, automation scope, performance limits, and shared test data are in the [full test execution report](TEST_EXECUTION_REPORT.md).

## 13. FINAL CHECKLIST AND DATA BACKUP STATUS

### 13.1. Verified project deliverables

* [x] .NET 10 APIs and YARP gateway are present in the repository.
* [x] React 19/Vite web client and Android project are present.
* [x] Compose configuration defines the service databases, Redis, RabbitMQ, and persistent volumes.
* [x] Frontend suite: 176/176 tests passed after the application fixes recorded in Section 11.
* [x] Performance checks for `PERF-01`, `PERF-02`, `PERF-08`, `PERF-09`, and `PERF-11` passed.
* [x] Existing backend and notification test binaries: 128/128 and 8/8 passed; a fresh .NET source build was not verified.
* [ ] Source workbook: its original 231 statuses remain `Not Run`; the execution report records 63 PASS and 168 FAIL verification verdicts.
* [ ] Team roster, academic approval, submission date, and signed certificate: not supplied.

### 13.2. Data backup status

Docker Compose declares persistent volumes for SQL Server, Redis, and RabbitMQ. Persistent volumes are not a backup schedule. The repository evidence reviewed here did not establish a scheduled database backup, a successful restore drill, or approved RPO/RTO targets; record those from the actual operations plan before describing them as completed.

## APPENDIX A: PROJECT CORRESPONDENCE STATUS

The project plan calls for two progress email drafts and one final-submission draft. No sent-email evidence, actual recipient or sender addresses, dates, signatures, or attachment records were found. The previous text is not presented as official correspondence.

| Record | Status |
|---|---|
| Milestone 1 progress email | Not supplied |
| Milestone 2 progress email | Not supplied |
| Final submission email | Not supplied |
| Mentor/examiner names and addresses | Not supplied |
| Official submission date and attachments | Not supplied |

