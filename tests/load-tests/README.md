# Performance test suite

The workbook contains 12 performance cases. This folder provides k6 scripts for API load, stress, and spike checks. The performance case designs and workbook status remain in [`docs/TEST_EXECUTION_REPORT.md`](../../docs/TEST_EXECUTION_REPORT.md).

## Workbook case coverage

| Case | Execution | Acceptance target |
|---|---|---|
| `PERF-01` | `k6-workbook-performance.js` | 50 VU / 5 minutes; recipes list/detail p95 ≤ 500 ms |
| `PERF-02` | `k6-workbook-performance.js` | Search p95 ≤ 700 ms; terms configurable with `PERF_SEARCH_TERMS` |
| `PERF-03` | `k6-workbook-performance.js` | 50 VU / 5 minutes; login p95 ≤ 1 second; QA account credentials required |
| `PERF-04` | `k6-workbook-performance.js` | 5 VU / 1 minute; feedback write p95 ≤ 800 ms; explicit QA write confirmation required |
| `PERF-05` | `k6-workbook-performance.js` | 1 VU / 1 minute; subscription renewal sandbox p95 ≤ 5 seconds; QA token and mock payment body required |
| `PERF-06` | `k6-workbook-performance.js` | Mixed browse/search/login/feedback workload, 100 VU / 10 minutes, error rate < 1% |
| `PERF-07` | Lighthouse on production build with mobile 4G throttling | Home LCP ≤ 2.5 seconds |
| `PERF-08` | From `frontend`, run `npm run test:performance:bundle` | Initial JavaScript ≤ 300 KB gzip and route chunks emitted |
| `PERF-09` | `k6-workbook-performance.js` and backend `PaginationTests.cs` | Server pagination clamps page size to 50 |
| `PERF-10` | Upload a 4000px QA image and inspect thumbnail/detail variants; browser unit test checks lazy loading | Thumbnail about 400px, detail image ≤ 1200px, list images use lazy loading |
| `PERF-11` | `npm test -- --run src/__tests__/RecipesPageSearchDebounce.test.jsx` from `frontend` | One API request after 300 ms; previous request is aborted |
| `PERF-12` | `k6-workbook-performance.js` repeated reads plus catalog cache integration tests | Repeat FAQ/category reads and verify invalidation after an admin update |

`PERF-01`, `PERF-02`, `PERF-03`, `PERF-04`, `PERF-05`, `PERF-09`, and `PERF-12` use `PERF_CASE` to select one case. `PERF-06` always runs the 100 VU mixed profile. The default gateway is `http://localhost:8000/api`; override it with `GATEWAY_URL`.

### Run read-only cases

```powershell
k6 run --env PERF_CASE=PERF-01 tests/load-tests/k6-workbook-performance.js
k6 run --env PERF_CASE=PERF-02 --env PERF_SEARCH_TERMS=chicken,pasta,soup tests/load-tests/k6-workbook-performance.js
k6 run --env PERF_CASE=PERF-09 tests/load-tests/k6-workbook-performance.js
k6 run --env PERF_CASE=PERF-12 tests/load-tests/k6-workbook-performance.js
```

Login cases require a dedicated QA account:

```powershell
$env:PERF_USERNAME = 'qa-load-user'
$env:PERF_PASSWORD = '<QA-only-password>'
k6 run --env PERF_CASE=PERF-03 tests/load-tests/k6-workbook-performance.js
```

`PERF-04` and `PERF-06` create guest feedback rows. Enable them explicitly and run only against an isolated QA database:

```powershell
$env:PERF_USERNAME = 'qa-load-user'
$env:PERF_PASSWORD = '<QA-only-password>'
$env:PERF_FEEDBACK_ENABLED = 'true'
k6 run --env PERF_CASE=PERF-06 tests/load-tests/k6-workbook-performance.js
```

`PERF-05` renews the QA member subscription and creates payment records. Provide `PERF_ACCESS_TOKEN` and `PERF_PAYMENT_BODY`, a JSON object matching `RenewSubscriptionRequest`. The script sends a unique `Idempotency-Key` for each iteration. Use only mock payment data provisioned for QA; do not put real payment credentials in shell history or reports.

For a full standard load, stress, or spike profile:

```powershell
k6 run tests/load-tests/k6-load-test.js
k6 run tests/load-tests/k6-stress-test.js
k6 run tests/load-tests/k6-spike-test.js
```

These profiles use 200 VU for 15 minutes, up to 600 VU for stress, and a 300 VU spike. They are separate from the workbook's case-specific workloads. The load scripts count successful and failed checks in their error-rate metric.

## Run without a local k6 install

The project already has Docker instructions; on systems where the Docker engine is available, mount or stream each script to the official k6 image. Docker permissions or service startup may be required. No package or tool is installed by the test suite.

Performance measurements require the gateway and dependent services to be running with representative QA data. `PERF-07` and the upload part of `PERF-10` require a browser/server environment. Running the scripts is not itself a result: record p95, error rate, VUs, dataset size, build/commit, and timestamp in the report after execution.
