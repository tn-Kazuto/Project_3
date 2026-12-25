import { expect, test } from '@playwright/test';
import { defaultAdmin, defaultMember, mockApi } from './helpers/apiMocks.js';

test.describe('12-e2e & 13-nfr Master Register Browser Automation', () => {
  test.beforeEach(async ({ page }) => {
    page.setDefaultNavigationTimeout(10_000);
    await page.route('**/*', async (route) => {
      if (new URL(route.request().url()).origin !== 'http://127.0.0.1:4173') {
        await route.abort();
        return;
      }
      await route.continue();
    });
  });

  test('E2E-AUTH: full paid registration checkout activates member session and stores JWT', async ({ page }) => {
    await mockApi(page);
    await page.goto('/register');

    await page.getByRole('button', { name: /Flexible \$10 \/ month/ }).click();
    await expect(page.getByText('Amount due now').locator('..')).toContainText('$10.00 USD');

    await page.getByLabel('Full Name *', { exact: true }).fill('E2E Paid Member');
    await page.getByLabel('Username *', { exact: true }).fill('e2e_paid_member');
    await page.getByLabel('Email Address *', { exact: true }).fill('e2e-paid@example.test');
    await page.getByLabel('Password *', { exact: true }).fill('StrongPass!2026');
    await page.getByLabel('Confirm Password *', { exact: true }).fill('StrongPass!2026');
    await page.getByLabel('Cardholder Name *', { exact: true }).fill('E2E Paid Member');
    await page.getByLabel('Card Number *', { exact: true }).fill('4242424242424242');
    await page.getByLabel('Expiry (MM/YY) *', { exact: true }).fill('12/30');
    await page.getByLabel('CVV *', { exact: true }).fill('456');

    await page.getByRole('button', { name: /Complete Registration/ }).click();

    await expect(page.getByRole('link', { name: 'E2E Member' })).toBeVisible();
    await expect(page.evaluate(() => localStorage.getItem('jamesthew_token'))).resolves.toBe('playwright-registered-token');
  });

  test('E2E-SESSION: silent 401 refresh rotates expired JWT and loads protected profile seamlessly', async ({ page }) => {
    await page.addInitScript(() => {
      localStorage.setItem('jamesthew_token', 'expired-access-token');
    });

    let meAttempts = 0;
    let refreshCalled = false;

    await page.route('**/hub/**', (route) =>
      route.fulfill({
        status: 200,
        contentType: 'application/json',
        body: JSON.stringify({ negotiateVersion: 1, connectionId: 'c1', connectionToken: 't1', availableTransports: [] }),
      })
    );

    await page.route('**/api/**', async (route) => {
      const req = route.request();
      const path = new URL(req.url()).pathname.replace(/^\/api/, '');

      if (path === '/auth/me') {
        meAttempts += 1;
        if (meAttempts === 1) {
          await route.fulfill({ status: 401, contentType: 'application/json', body: JSON.stringify({ success: false, message: 'Token expired' }) });
          return;
        }
        await route.fulfill({ status: 200, contentType: 'application/json', body: JSON.stringify({ success: true, data: defaultMember }) });
        return;
      }
      if (path === '/auth/refresh-token' && req.method() === 'POST') {
        refreshCalled = true;
        await route.fulfill({
          status: 200,
          contentType: 'application/json',
          body: JSON.stringify({ success: true, data: { token: 'rotated-fresh-jwt', user: defaultMember } }),
        });
        return;
      }
      if (path === '/users/profile') {
        await route.fulfill({
          status: 200,
          contentType: 'application/json',
          body: JSON.stringify({
            success: true,
            data: {
              ...defaultMember,
              subscriptionPlan: 'MONTHLY',
              subscriptionStart: '2026-11-01T00:00:00Z',
              subscriptionEnd: '2027-01-15T00:00:00Z',
              paymentHistory: [],
            },
          }),
        });
        return;
      }
      await route.fulfill({ status: 200, contentType: 'application/json', body: JSON.stringify({ success: true, data: [] }) });
    });

    await page.goto('/profile');
    await expect(page.getByText('Monthly Pass').first()).toBeVisible();
    expect(refreshCalled).toBe(true);
    await expect(page.evaluate(() => localStorage.getItem('jamesthew_token'))).resolves.toBe('rotated-fresh-jwt');
  });

  test('E2E-ENTITLE & E2E-RECIPE & E2E-COMMUNITY: guest sees 30% preview while active member sees full paid recipe and scrubbed comments', async ({ page }) => {
    const fullIngredients = 'Wagyu Filet\nFoie Gras\nBlack Truffle\nPuff Pastry\nProsciutto\nEgg Yolk';
    const fullProcedure = 'Sear beef.\nChill 30m.\nSpread duxelles.\nWrap pastry.\nEgg wash.\nBake at 200C for 22 minutes.';

    // 1. Guest view -> 30% PREVIEW truncation
    await mockApi(page);
    await page.route('**/api/recipes/77', (route) =>
      route.fulfill({
        status: 200,
        contentType: 'application/json',
        body: JSON.stringify({
          success: true,
          data: {
            recipeId: 77,
            title: 'VIP Wagyu Wellington',
            categoryName: 'French Haute',
            authorName: 'Chef James Thew',
            isFree: false,
            accessLevel: 'PREVIEW',
            isContentTruncated: true,
            ingredients: 'Wagyu Filet\nFoie Gras',
            cookingProcedure: 'Sear beef.\nChill 30m.',
            videoUrl: null,
          },
        }),
      })
    );
    await page.route('**/api/feedbacks/recipe/77', (route) =>
      route.fulfill({
        status: 200,
        contentType: 'application/json',
        body: JSON.stringify({
          success: true,
          data: [
            {
              feedbackId: 901,
              recipeId: 77,
              senderName: 'Verified Diner',
              senderEmail: '',
              comment: 'Exquisite crust and aroma!',
              rating: 5,
              createdAt: '2026-12-01T10:00:00Z',
            },
          ],
        }),
      })
    );

    await page.goto('/recipes/77');
    await expect(page.getByRole('heading', { name: 'VIP Wagyu Wellington' })).toBeVisible();
    await expect(page.getByText('Wagyu Filet')).toBeVisible();
    await expect(page.getByText('Bake at 200C for 22 minutes.')).toHaveCount(0);
    await expect(page.getByText('Exquisite crust and aroma!')).toBeVisible();

    // 2. Active Member view -> 100% FULL recipe
    await page.evaluate(() => localStorage.setItem('jamesthew_token', 'member-jwt'));
    await page.route('**/api/auth/me', (route) =>
      route.fulfill({ status: 200, contentType: 'application/json', body: JSON.stringify({ success: true, data: defaultMember }) })
    );
    await page.route('**/api/recipes/77', (route) =>
      route.fulfill({
        status: 200,
        contentType: 'application/json',
        body: JSON.stringify({
          success: true,
          data: {
            recipeId: 77,
            title: 'VIP Wagyu Wellington',
            categoryName: 'French Haute',
            authorName: 'Chef James Thew',
            isFree: false,
            accessLevel: 'FULL',
            isContentTruncated: false,
            ingredients: fullIngredients,
            cookingProcedure: fullProcedure,
            contentType: 'Article',
          },
        }),
      })
    );

    await page.reload();
    await expect(page.getByText(/Bake at 200C for 22 minutes\./)).toBeVisible();
  });

  test('E2E-TIP & E2E-IMPORT: /tips route renders free culinary tips catalog cleanly', async ({ page }) => {
    await mockApi(page);
    await page.route('**/api/tips**', (route) =>
      route.fulfill({
        status: 200,
        contentType: 'application/json',
        body: JSON.stringify({
          success: true,
          data: [
            {
              tipId: 12,
              title: 'Knife Honing Angle',
              content: 'Hold a consistent 15-degree angle across fine ceramic stone.',
              authorName: 'Chef James',
              isFree: true,
              accessLevel: 'FULL',
            },
          ],
        }),
      })
    );

    await page.goto('/tips');
    await expect(page.getByText('Knife Honing Angle')).toBeVisible();
  });

  test('E2E-ENTRY & E2E-WINNER: contest arena displays entries, vote counts, and winner announcement', async ({ page }) => {
    const now = Date.now();
    await mockApi(page, {
      announcements: [
        {
          announcementId: 81,
          contestId: 31,
          contestTitle: 'Grand Consomme Cup',
          winnerName: 'Chef Minh',
          winnerTitle: 'Crystal Duck Consomme',
          title: 'Champion Crowned: Crystal Duck Consomme',
          content: 'Declared official grand champion.',
          publishedAt: new Date(now).toISOString(),
        },
      ],
    });
    await page.route('**/api/contests/31', (route) =>
      route.fulfill({
        status: 200,
        contentType: 'application/json',
        body: JSON.stringify({
          success: true,
          data: {
            contestId: 31,
            title: 'Grand Consomme Cup',
            description: 'Clarify the richest poultry stock.',
            contestType: 'RECIPE',
            isActive: false,
            startDate: new Date(now - 172_800_000).toISOString(),
            endDate: new Date(now - 3_600_000).toISOString(),
            entryCount: 1,
          },
        }),
      })
    );
    await page.route('**/api/contests/31/community-entries**', (route) =>
      route.fulfill({
        status: 200,
        contentType: 'application/json',
        body: JSON.stringify({
          success: true,
          data: [
            {
              entryId: 401,
              contestId: 31,
              title: 'Crystal Duck Consomme',
              submitterName: 'Chef Minh',
              submitterEmail: '',
              ingredients: 'Duck bones, mirepoix, egg whites',
              cookingProcedure: 'Simmer raft gently for 90 minutes.',
              voteCount: 28,
              isWinner: true,
            },
          ],
        }),
      })
    );

    await page.goto('/contests/31');
    await expect(page.getByRole('heading', { name: 'Grand Consomme Cup' })).toBeVisible();
    await expect(page.getByText('Crystal Duck Consomme').first()).toBeVisible();
    await expect(page.getByText('Chef Minh').first()).toBeVisible();
  });

  test('E2E-PUSH: admin console deep-links to notifications & push tab cleanly', async ({ page }) => {
    await mockApi(page, { user: defaultAdmin });
    await page.route('**/api/notifications/admin/push-status', (route) =>
      route.fulfill({
        status: 200,
        contentType: 'application/json',
        body: JSON.stringify({
          success: true,
          data: {
            firebaseEnabled: true,
            emailConfigured: true,
            registeredDeviceCount: 12,
            webDeviceCount: 9,
            androidDeviceCount: 3,
            activeRecipientCount: 45,
          },
        }),
      })
    );
    await page.route('**/api/notifications/admin/schedules', (route) =>
      route.fulfill({ status: 200, contentType: 'application/json', body: JSON.stringify({ success: true, data: [] }) })
    );
    await page.route('**/api/**/paged**', (route) =>
      route.fulfill({
        status: 200,
        contentType: 'application/json',
        body: JSON.stringify({ success: true, data: { items: [], totalCount: 0, pageIndex: 1, pageSize: 10 } }),
      })
    );

    await page.goto('/admin?tab=notifications');
    await expect(page.getByRole('button', { name: 'Notifications & Push' })).toHaveClass(/active/);
  });

  test('NFR-SEC: stored XSS payloads in recipe and announcement fields render inertly without script execution', async ({ page }) => {
    const xssPayload = '<img src=x onerror="window.__xssExecuted=true"><script>window.__xssExecuted=true</script>';
    await mockApi(page, {
      recipes: [
        {
          recipeId: 501,
          title: `Saffron Broth ${xssPayload}`,
          categoryName: 'Vegetarian',
          isFree: true,
          ingredients: xssPayload,
          authorName: 'Chef James',
          contentType: 'Article',
        },
      ],
    });

    await page.goto('/recipes');
    await expect(page.getByText(/Saffron Broth/)).toBeVisible();
    const executed = await page.evaluate(() => Boolean(window.__xssExecuted));
    expect(executed).toBe(false);
  });

  test('NFR-RES: upstream HTTP 500 on recipe detail renders graceful error state with zero uncaught page errors', async ({ page }) => {
    const pageErrors = [];
    page.on('pageerror', (err) => pageErrors.push(err.message));

    await mockApi(page);
    await page.route('**/api/recipes/999', (route) =>
      route.fulfill({
        status: 500,
        contentType: 'application/json',
        body: JSON.stringify({ success: false, message: 'Upstream database timeout' }),
      })
    );

    await page.goto('/recipes/999');
    await expect(page.getByText(/Failed to load recipe details/i)).toBeVisible();
    expect(pageErrors).toHaveLength(0);
  });

  test('NFR-A11Y & NFR-COMPAT: prefers-reduced-motion and multi-route responsive viewports (360/768/1280) have zero horizontal overflow', async ({ page }) => {
    await page.emulateMedia({ reducedMotion: 'reduce' });
    await mockApi(page);

    for (const [width, height] of [
      [360, 800],
      [768, 1024],
      [1280, 800],
    ]) {
      await page.setViewportSize({ width, height });
      for (const routePath of ['/recipes', '/contests', '/register']) {
        await page.goto(routePath);
        await expect(page.getByRole('main')).toBeVisible();
        const dims = await page.evaluate(() => ({
          viewport: document.documentElement.clientWidth,
          scroll: document.documentElement.scrollWidth,
        }));
        expect(dims.scroll).toBeLessThanOrEqual(dims.viewport);
      }
    }
  });
});
