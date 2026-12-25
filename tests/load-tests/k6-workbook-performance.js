/**
 * Executable API performance cases mapped to the workbook PERF-01..06, PERF-09, and PERF-12.
 * Run one case at a time against an isolated QA environment. Write and payment cases create data.
 */
import http from 'k6/http';
import { check, sleep } from 'k6';
import { Rate, Trend } from 'k6/metrics';

const PERF_CASE = __ENV.PERF_CASE || 'PERF-01';
const BASE_URL = (__ENV.GATEWAY_URL || 'http://localhost:8000/api').replace(/\/$/, '');
const errors = new Rate('workbook_case_errors');
const secondLookupDuration = new Trend('second_lookup_duration_ms', true);
const supportedCases = ['PERF-01', 'PERF-02', 'PERF-03', 'PERF-04', 'PERF-05', 'PERF-06', 'PERF-09', 'PERF-12'];

if (!supportedCases.includes(PERF_CASE)) {
  throw new Error(`Unsupported PERF_CASE '${PERF_CASE}'. Use one of: ${supportedCases.join(', ')}.`);
}

const requiresLogin = ['PERF-03', 'PERF-06'].includes(PERF_CASE);
const requiresWrite = ['PERF-04', 'PERF-06'].includes(PERF_CASE);
const requiresPayment = PERF_CASE === 'PERF-05';

if (requiresLogin && (!__ENV.PERF_USERNAME || !__ENV.PERF_PASSWORD)) {
  throw new Error('PERF-03/PERF-06 require PERF_USERNAME and PERF_PASSWORD for a QA load-test account.');
}
if (requiresWrite && __ENV.PERF_FEEDBACK_ENABLED !== 'true') {
  throw new Error('PERF-04/PERF-06 require PERF_FEEDBACK_ENABLED=true; these cases create feedback rows in the QA database.');
}
if (requiresPayment && (!__ENV.PERF_ACCESS_TOKEN || !__ENV.PERF_PAYMENT_BODY)) {
  throw new Error('PERF-05 requires PERF_ACCESS_TOKEN and PERF_PAYMENT_BODY for a QA member and simulated payment.');
}

const p95Limits = {
  'PERF-01': 500.001,
  'PERF-02': 700.001,
  'PERF-03': 1000.001,
  'PERF-04': 800.001,
  'PERF-05': 5000.001,
};
const thresholds = { workbook_case_errors: ['rate<0.01'] };
if (p95Limits[PERF_CASE]) thresholds.http_req_duration = [`p(95)<${p95Limits[PERF_CASE]}`];
if (PERF_CASE === 'PERF-06') thresholds.workbook_case_errors = ['rate<0.01'];

const loadStages = PERF_CASE === 'PERF-06'
  ? [
      { duration: '1m', target: 100 },
      { duration: '8m', target: 100 },
      { duration: '1m', target: 0 },
    ]
  : PERF_CASE === 'PERF-04'
    ? [
        { duration: '10s', target: 5 },
        { duration: '40s', target: 5 },
        { duration: '10s', target: 0 },
      ]
    : PERF_CASE === 'PERF-05'
      ? [
          { duration: '10s', target: 1 },
          { duration: '40s', target: 1 },
          { duration: '10s', target: 0 },
        ]
      : [
          { duration: '30s', target: 50 },
          { duration: '4m', target: 50 },
          { duration: '30s', target: 0 },
        ];

export const options = {
  stages: loadStages,
  thresholds,
};

const url = (path) => `${BASE_URL}${path.startsWith('/') ? path : `/${path}`}`;

const parseJson = (response) => {
  try {
    return JSON.parse(response.body);
  } catch {
    return null;
  }
};

const collectionFrom = (response) => {
  const payload = parseJson(response)?.data;
  if (Array.isArray(payload)) return payload;
  if (Array.isArray(payload?.items)) return payload.items;
  return null;
};

const assertRequest = (response, label, predicate) => {
  const passed = check(response, { [label]: predicate });
  errors.add(!passed);
  return passed;
};

const getRecipes = (path = '/recipes/paged?page=1&pageSize=12') =>
  http.get(url(path), { tags: { perf_case: PERF_CASE } });

const searchRecipes = () => {
  const terms = (__ENV.PERF_SEARCH_TERMS || 'chicken,pasta,soup').split(',').map((term) => term.trim()).filter(Boolean);
  const term = terms[(__VU + __ITER) % terms.length] || 'recipe';
  return http.get(url(`/recipes?search=${encodeURIComponent(term)}&page=1&pageSize=12`), {
    tags: { perf_case: PERF_CASE, operation: 'search' },
  });
};

const login = () => http.post(
  url('/auth/login'),
  JSON.stringify({ emailOrUsername: __ENV.PERF_USERNAME, password: __ENV.PERF_PASSWORD }),
  { headers: { 'Content-Type': 'application/json' }, tags: { perf_case: PERF_CASE, operation: 'login' } }
);

const fillTemplate = (template) => template
  .split('{{vu}}').join(String(__VU))
  .split('{{iteration}}').join(String(__ITER))
  .split('{{timestamp}}').join(String(Date.now()));

const writeFeedback = () => {
  const headers = { 'Content-Type': 'application/json' };
  if (__ENV.PERF_ACCESS_TOKEN) headers.Authorization = `Bearer ${__ENV.PERF_ACCESS_TOKEN}`;
  return http.request(
    'POST',
    url('/feedbacks'),
    JSON.stringify({
      recipeId: null,
      senderName: `k6 load user ${__VU}`,
      senderEmail: `k6-${__VU}-${__ITER}@example.test`,
      comment: `Automated performance feedback run ${Date.now()}`,
      rating: 5,
    }),
    { headers, tags: { perf_case: PERF_CASE, operation: 'write' } }
  );
};

const submitPayment = () => {
  const headers = {
    'Content-Type': 'application/json',
    'Idempotency-Key': `k6-${__VU}-${__ITER}-${Date.now()}`,
  };
  if (__ENV.PERF_ACCESS_TOKEN) headers.Authorization = `Bearer ${__ENV.PERF_ACCESS_TOKEN}`;
  return http.post(url('/users/subscription/renew'), fillTemplate(__ENV.PERF_PAYMENT_BODY), {
    headers,
    tags: { perf_case: PERF_CASE, operation: 'payment' },
  });
};

const runReadAndSearch = () => {
  const listResponse = getRecipes();
  const items = collectionFrom(listResponse);
  const listPassed = assertRequest(listResponse, 'Recipe list returns a collection', (response) =>
    response.status === 200 && Array.isArray(items)
  );

  if (listPassed && items.length > 0) {
    const recipeId = __ENV.PERF_RECIPE_ID || items[0].recipeId || items[0].id;
    if (recipeId) {
      const detailResponse = http.get(url(`/recipes/${encodeURIComponent(recipeId)}`), {
        tags: { perf_case: PERF_CASE, operation: 'detail' },
      });
      assertRequest(detailResponse, 'Recipe detail is available', (response) => response.status === 200);
    }
  }

  const searchResponse = searchRecipes();
  assertRequest(searchResponse, 'Recipe search returns 200', (response) => response.status === 200);
};

const runCacheReads = () => {
  ['/categories', '/faqs'].forEach((path) => {
    const first = http.get(url(path), { tags: { perf_case: PERF_CASE, cache_lookup: 'first' } });
    assertRequest(first, `${path} first read returns 200`, (response) => response.status === 200);

    const second = http.get(url(path), { tags: { perf_case: PERF_CASE, cache_lookup: 'second' } });
    secondLookupDuration.add(second.timings.duration, { endpoint: path });
    assertRequest(second, `${path} repeated read returns 200`, (response) => response.status === 200);
  });
};

export default function () {
  if (PERF_CASE === 'PERF-01') {
    const listResponse = getRecipes();
    const items = collectionFrom(listResponse);
    const listPassed = assertRequest(listResponse, 'Paged recipe list returns a collection', (response) =>
      response.status === 200 && Array.isArray(items)
    );
    if (listPassed && items.length > 0) {
      const recipeId = __ENV.PERF_RECIPE_ID || items[0].recipeId || items[0].id;
      if (recipeId) {
        const detailResponse = http.get(url(`/recipes/${encodeURIComponent(recipeId)}`), {
          tags: { perf_case: PERF_CASE, operation: 'detail' },
        });
        assertRequest(detailResponse, 'Recipe detail returns 200', (response) => response.status === 200);
      }
    }
  } else if (PERF_CASE === 'PERF-02') {
    const response = searchRecipes();
    assertRequest(response, 'Recipe search returns 200', (result) => result.status === 200);
  } else if (PERF_CASE === 'PERF-03') {
    const response = login();
    assertRequest(response, 'Login returns 200', (result) => result.status === 200);
  } else if (PERF_CASE === 'PERF-04') {
    const response = writeFeedback();
    assertRequest(response, 'Configured QA write request succeeds', (result) => [200, 201].includes(result.status));
  } else if (PERF_CASE === 'PERF-05') {
    const response = submitPayment();
    assertRequest(response, 'Payment sandbox returns a receipt', (result) => [200, 201].includes(result.status));
  } else if (PERF_CASE === 'PERF-06') {
    runReadAndSearch();
    if (__ITER % 10 === 0) {
      const loginResponse = login();
      assertRequest(loginResponse, 'Mixed workload login returns 200', (result) => result.status === 200);
    }
    if (__ITER % 20 === 0) {
      const writeResponse = writeFeedback();
      assertRequest(writeResponse, 'Mixed workload QA write request succeeds', (result) => [200, 201].includes(result.status));
    }
  } else if (PERF_CASE === 'PERF-09') {
    const response = getRecipes('/recipes/paged?page=1&pageSize=500');
    const page = parseJson(response)?.data;
    const items = Array.isArray(page?.items) ? page.items : [];
    assertRequest(response, 'Server clamps page size and returns at most 50 items', (result) =>
      result.status === 200 && Number(page?.pageSize) <= 50 && items.length <= 50
    );
  } else if (PERF_CASE === 'PERF-12') {
    runCacheReads();
  }

  sleep(0.5);
}
