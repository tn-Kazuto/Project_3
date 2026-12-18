import { expect, test } from '@playwright/test';
import { defaultAdmin, defaultMember, mockApi } from './helpers/apiMocks.js';

test.describe('Workbook UI automation', () => {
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

  test('HOME-03 UI-11: empty home provides useful empty states and navigation actions', async ({ page }) => {
    await mockApi(page);
    await page.goto('/');

    await expect(page.locator('#home-title')).toBeVisible();
    await expect(page.getByRole('status').filter({ hasText: 'No recipes posted yet' })).toBeVisible();
    await expect(page.getByRole('link', { name: 'Browse the library' })).toHaveAttribute('href', '/recipes');
    await expect(page.getByRole('status').filter({ hasText: 'New contests will be announced soon' })).toBeVisible();
  });

  test('HOME-04: guest navigation exposes public destinations only', async ({ page }) => {
    await mockApi(page);
    await page.goto('/');
    const navigation = page.getByRole('navigation').first();

    for (const label of ['Home', 'Recipes & Tips', 'Contests', 'Announcements', 'Feedback', "FAQ's", 'Log In']) {
      await expect(navigation.getByRole('link', { name: label })).toBeVisible();
    }
    await expect(navigation.getByRole('link', { name: 'My Recipes & Tips' })).toHaveCount(0);
    await expect(navigation.getByRole('link', { name: 'Admin Dashboard' })).toHaveCount(0);
  });

  test('HOME-05: member navigation and profile pill display member data', async ({ page }) => {
    await mockApi(page, { user: defaultMember });
    await page.goto('/');
    const navigation = page.getByRole('navigation').first();

    await expect(navigation.getByRole('link', { name: 'My Recipes & Tips' })).toBeVisible();
    await expect(navigation.getByRole('link', { name: 'E2E Member' })).toBeVisible();
    await expect(navigation.getByText('MONTHLY')).toBeVisible();
    await expect(navigation.getByRole('button', { name: 'Logout' })).toBeVisible();
    await expect(navigation.getByRole('link', { name: 'Admin Dashboard' })).toHaveCount(0);
  });

  test('HOME-06: admin landing redirects to dashboard-only navigation', async ({ page }) => {
    await mockApi(page, { user: defaultAdmin });
    await page.goto('/');

    await expect(page).toHaveURL(/\/admin/);
    const navigation = page.getByRole('navigation').first();
    await expect(navigation.getByRole('link', { name: 'Admin Dashboard' })).toBeVisible();
    await expect(navigation.getByRole('link', { name: 'Recipes & Tips' })).toHaveCount(0);
  });

  test('ADM-04: member cannot access the admin dashboard route', async ({ page }) => {
    await mockApi(page, { user: defaultMember });
    await page.goto('/admin');

    await expect(page).toHaveURL(/\/admin$/);
    await expect(page.getByRole('heading', { level: 1, name: '403' })).toBeVisible();
    await expect(page.getByRole('heading', { name: 'Access denied' })).toBeVisible();
    await expect(page.getByRole('link', { name: 'Admin Dashboard' })).toHaveCount(0);
    await expect(page.getByRole('heading', { name: 'Executive Overview' })).toHaveCount(0);
  });

  test('AUTH-14: member login stores an authenticated session', async ({ page }) => {
    await mockApi(page, {
      loginResult: {
        status: 200,
        body: { success: true, data: { token: 'member-token', user: defaultMember } },
      },
    });
    await page.goto('/login');
    await page.getByLabel('Email or Username', { exact: true }).fill(defaultMember.email);
    await page.getByLabel('Password', { exact: true }).fill('valid-test-password');
    await page.getByRole('button', { name: /sign in/i }).click();

    await expect(page.getByRole('link', { name: 'E2E Member' })).toBeVisible();
    await expect(page.evaluate(() => localStorage.getItem('jamesthew_token'))).resolves.toBe('member-token');
  });

  test('AUTH-16: existing member login rejects an incorrect password', async ({ page }) => {
    await mockApi(page, {
      loginResult: { status: 401, body: { success: false, message: 'Invalid credentials.' } },
    });
    await page.goto('/login');
    await page.getByLabel('Email or Username', { exact: true }).fill('member@example.test');
    await page.getByLabel('Password', { exact: true }).fill('incorrect-password');
    await page.getByRole('button', { name: /sign in/i }).click();

    await expect(page.getByRole('alert')).toHaveText('Invalid credentials.');
    await expect(page.getByRole('link', { name: 'Log In' })).toBeVisible();
  });

  test('AUTH-18: login form prevents submission with missing credentials', async ({ page }) => {
    await mockApi(page);
    await page.goto('/login');
    const email = page.getByLabel('Email or Username', { exact: true });
    const password = page.getByLabel('Password', { exact: true });

    await expect(email).toHaveAttribute('required', '');
    await expect(password).toHaveAttribute('required', '');
    await expect(page.getByRole('button', { name: /sign in/i })).toBeEnabled();
    let loginRequests = 0;
    page.on('request', (request) => {
      if (new URL(request.url()).pathname.endsWith('/auth/login')) loginRequests += 1;
    });
    await page.getByRole('button', { name: /sign in/i }).click();
    await expect(page).toHaveURL(/\/login$/);
    expect(loginRequests).toBe(0);
  });

  test('AUTH-17: unknown user receives the same generic login message as invalid credentials', async ({ page }) => {
    await mockApi(page, {
      loginResult: { status: 401, body: { success: false, message: 'Invalid credentials.' } },
    });
    await page.goto('/login');
    await page.getByLabel('Email or Username', { exact: true }).fill('unknown@example.test');
    await page.getByLabel('Password', { exact: true }).fill('incorrect-password');
    await page.getByRole('button', { name: /sign in/i }).click();

    await expect(page.getByRole('alert')).toHaveText('Invalid credentials.');
  });

  test('AUTH-05: registration email input rejects malformed addresses', async ({ page }) => {
    await mockApi(page);
    await page.goto('/register');
    const email = page.getByLabel('Email Address *', { exact: true });

    await expect(email).toHaveAttribute('type', 'email');
    await email.fill('not-an-email');
    expect(await email.evaluate((input) => input.validity.valid)).toBe(false);
  });

  test('AUTH-06 AUTH-07: registration rejects weak and mismatched passwords', async ({ page }) => {
    await mockApi(page);
    await page.goto('/register');
    await page.getByLabel('Full Name *', { exact: true }).fill('E2E Tester');
    await page.getByLabel('Username *', { exact: true }).fill('e2e-tester');
    await page.getByLabel('Email Address *', { exact: true }).fill('e2e@example.test');
    await page.getByLabel('Cardholder Name *', { exact: true }).fill('E2E Tester');
    await page.getByLabel('Card Number *', { exact: true }).fill('4242424242424242');
    await page.getByLabel('Expiry (MM/YY) *', { exact: true }).fill('12/29');
    await page.getByLabel('CVV *', { exact: true }).fill('123');

    await page.getByLabel('Password *', { exact: true }).fill('123');
    await page.getByLabel('Confirm Password *', { exact: true }).fill('123');
    await page.getByRole('button', { name: /Complete Registration/ }).click();
    await expect(page.getByRole('alert')).toContainText('Password must be at least 6 characters.');

    await page.getByLabel('Password *', { exact: true }).fill('StrongPass!1');
    await page.getByLabel('Confirm Password *', { exact: true }).fill('DifferentPass!1');
    await page.getByRole('button', { name: /Complete Registration/ }).click();
    await expect(page.getByRole('alert')).toContainText('Passwords do not match.');
  });

  test('AUTH-22: login returns a protected member to the original route', async ({ page }) => {
    await mockApi(page, {
      loginResult: {
        status: 200,
        body: { success: true, data: { token: 'member-token', user: defaultMember } },
      },
    });
    await page.goto('/my-recipes?tab=created');
    await expect(page).toHaveURL(/\/login/);
    await page.getByLabel('Email or Username', { exact: true }).fill(defaultMember.email);
    await page.getByLabel('Password', { exact: true }).fill('valid-test-password');
    await page.getByRole('button', { name: /sign in/i }).click();

    await expect(page).toHaveURL(/\/my-recipes\?tab=created/);
  });

  test('AUTH-23: logout clears the browser session', async ({ page }) => {
    await mockApi(page, { user: defaultMember });
    await page.goto('/');
    await page.getByRole('button', { name: 'Logout' }).click();

    await expect(page.getByRole('link', { name: 'Log In' })).toBeVisible();
    await expect(page.evaluate(() => localStorage.getItem('jamesthew_token'))).resolves.toBeNull();
  });

  test('SUB-01: registration displays both plan prices and updates amount due', async ({ page }) => {
    await mockApi(page);
    await page.goto('/register');

    await expect(page.getByRole('button', { name: /Flexible \$10 \/ month/ })).toBeVisible();
    await expect(page.getByRole('button', { name: /Best Value.*\$100 \/ year/ })).toBeVisible();
    await page.getByRole('button', { name: /Flexible \$10 \/ month/ }).click();
    await expect(page.getByText('Amount due now').locator('..')).toContainText('$10.00 USD');
  });

  test('FAQ-01 FAQ-02: all seven FAQ items appear in order and accordion supports keyboard activation', async ({ page }) => {
    const questions = [
      'How to become the member of this site?',
      'Will there be any subscription charges?',
      'How to view the recipes and tips? Will there be any charges for that?',
      'I am not the registered member of the site. Can I participate in the contest held?',
      'How to upload or post the recipes and tips?',
      'How to post a feedback?',
      'I have posted a recipe or a tip with respect to the contest. How can I know who is the winner?',
    ];
    await mockApi(page, {
      faqs: questions.map((question, index) => ({
        faqId: index + 1,
        displayOrder: index + 1,
        question,
        answer: `Answer ${index + 1}`,
      })),
    });
    await page.goto('/faqs');
    const faqQuestions = page.locator('#faqAccordion button .flex-grow-1');
    await expect(faqQuestions).toHaveCount(7);
    await expect(faqQuestions).toHaveText(questions);
    await expect(page.getByText('Answer 1')).toBeVisible();

    const contestQuestion = page.getByRole('button', { name: questions[1] });
    await contestQuestion.focus();
    await page.keyboard.press('Enter');
    await expect(page.getByText('Answer 2')).toBeVisible();
  });

  test('REC-01 REC-27: recipe catalog shows free recipes without exposing author email', async ({ page }) => {
    await mockApi(page, {
      recipes: [
        {
          recipeId: 88,
          title: 'Tomato Basil Soup',
          categoryName: 'Vegetarian',
          isFree: true,
          ingredients: 'Tomatoes, basil, olive oil',
          authorName: 'Chef James',
          authorEmail: 'private@example.test',
          contentType: 'ARTICLE',
        },
      ],
    });
    await page.goto('/recipes');

    await expect(page.getByRole('heading', { name: 'Culinary Library' })).toBeVisible();
    await expect(page.getByRole('link', { name: 'Tomato Basil Soup', exact: true })).toBeVisible();
    await expect(page.getByText('Free Access')).toBeVisible();
    await expect(page.getByText('private@example.test')).toHaveCount(0);
  });

  test('CON-01: contest list search and status filters render matching challenges', async ({ page }) => {
    const now = Date.now();
    await mockApi(page, {
      contests: [
        {
          contestId: 31,
          title: 'Autumn Soup Challenge',
          description: 'Create a seasonal soup.',
          contestType: 'RECIPE',
          isActive: true,
          startDate: new Date(now - 86_400_000).toISOString(),
          endDate: new Date(now + 86_400_000).toISOString(),
          entryCount: 2,
        },
        {
          contestId: 32,
          title: 'Summer Herb Tip',
          description: 'Share a tip for fresh herbs.',
          contestType: 'TIP',
          isActive: false,
          startDate: new Date(now - 172_800_000).toISOString(),
          endDate: new Date(now - 86_400_000).toISOString(),
          entryCount: 1,
        },
      ],
    });
    await page.goto('/contests');

    await expect(page.getByText('Autumn Soup Challenge')).toBeVisible();
    await expect(page.getByText('Summer Herb Tip')).toBeVisible();
    await page.getByRole('button', { name: /Active \(/ }).click();
    await expect(page.getByText('Autumn Soup Challenge')).toBeVisible();
    await expect(page.getByText('Summer Herb Tip')).toHaveCount(0);
    await page.getByRole('searchbox', { name: 'Search contests' }).fill('no matching title');
    await expect(page.getByRole('heading', { name: 'No Contests Match Your Filters' })).toBeVisible();
  });

  test('ANN-01 ANN-02: guest announcement list highlights the declared winner', async ({ page }) => {
    await mockApi(page, {
      announcements: [
        {
          announcementId: 71,
          title: 'Spring Culinary Champion',
          content: 'Congratulations to our winner.',
          winnerName: 'Taylor Cook',
          contestTitle: 'Spring Soup Challenge',
          publishedAt: '2026-06-10T00:00:00Z',
        },
      ],
    });
    await page.goto('/announcements');

    await expect(page.getByText('Spring Culinary Champion')).toBeVisible();
    await expect(page.getByText('Taylor Cook')).toBeVisible();
    await expect(page.getByText('Spring Soup Challenge')).toBeVisible();
  });

  test('ANN-07: empty announcement list shows a clear empty state', async ({ page }) => {
    await mockApi(page);
    await page.goto('/announcements');

    await expect(page.getByRole('heading', { name: 'No Announcements Published Yet' })).toBeVisible();
  });

  test('FB-10: guest can submit general website feedback and gets confirmation', async ({ page }) => {
    await mockApi(page);
    await page.goto('/feedback');
    await page.getByPlaceholder('Gordon Ramsay').fill('Casey Tester');
    await page.getByPlaceholder('gordon@example.com').fill('casey@example.test');
    await page.getByPlaceholder(/Tell us what you love/).fill('Please add more vegetarian recipes.');
    await page.getByRole('button', { name: /Send Feedback to Chef James Thew/ }).click();

    await expect(page.getByRole('heading', { name: 'Feedback Received!' })).toBeVisible();
  });

  test('UI-01: home layout has no horizontal overflow at 360px', async ({ page }) => {
    await page.setViewportSize({ width: 360, height: 780 });
    await mockApi(page);
    await page.goto('/');
    await expect(page.locator('#home-title')).toBeVisible();

    const dimensions = await page.evaluate(() => ({
      viewport: document.documentElement.clientWidth,
      content: document.documentElement.scrollWidth,
    }));
    expect(dimensions.content).toBeLessThanOrEqual(dimensions.viewport);
  });

  test('UI-02: home layout has no horizontal overflow at 768px', async ({ page }) => {
    await page.setViewportSize({ width: 768, height: 900 });
    await mockApi(page);
    await page.goto('/');

    const dimensions = await page.evaluate(() => ({
      viewport: document.documentElement.clientWidth,
      content: document.documentElement.scrollWidth,
    }));
    expect(dimensions.content).toBeLessThanOrEqual(dimensions.viewport);
  });

  test('UI-03: home layout has no horizontal overflow at 1280px', async ({ page }) => {
    await page.setViewportSize({ width: 1280, height: 900 });
    await mockApi(page);
    await page.goto('/');

    const dimensions = await page.evaluate(() => ({
      viewport: document.documentElement.clientWidth,
      content: document.documentElement.scrollWidth,
    }));
    expect(dimensions.content).toBeLessThanOrEqual(dimensions.viewport);
  });

  test('UI-04 UI-06: page exposes semantic landmarks, descriptive image alt attributes, and a keyboard skip link', async ({ page }) => {
    await mockApi(page, { recipes: [{ recipeId: 10, title: 'Tomato Soup', categoryName: 'Vegetarian', isFree: true }] });
    await page.goto('/');
    await expect(page.getByRole('main')).toBeVisible();
    await expect(page.getByRole('navigation').first()).toBeVisible();

    const missingAlt = await page.locator('img').evaluateAll((images) =>
      images.filter((image) => !image.hasAttribute('alt')).length
    );
    expect(missingAlt).toBe(0);

    await page.keyboard.press('Tab');
    await expect(page.getByRole('link', { name: 'Skip to Culinary Content' })).toBeFocused();
  });

  test('unknown route renders a recoverable 404 page', async ({ page }) => {
    await mockApi(page);
    await page.goto('/route-that-does-not-exist');
    await expect(page.getByRole('heading', { name: '404' })).toBeVisible();
    await expect(page.getByRole('link', { name: 'Return to Home' })).toHaveAttribute('href', '/');
  });

  test('browser LCP smoke measurement stays within the workbook target (PERF-07 proxy)', async ({ page }) => {
    await page.addInitScript(() => {
      window.__largestContentfulPaint = 0;
      new PerformanceObserver((entries) => {
        const latest = entries.getEntries().at(-1);
        if (latest) window.__largestContentfulPaint = latest.startTime;
      }).observe({ type: 'largest-contentful-paint', buffered: true });
    });
    await mockApi(page);
    await page.goto('/');
    await expect(page.locator('#home-title')).toBeVisible();
    await expect.poll(() => page.evaluate(() => window.__largestContentfulPaint)).toBeGreaterThan(0);

    const lcp = await page.evaluate(() => window.__largestContentfulPaint);
    expect(lcp).toBeLessThanOrEqual(2500);
  });
});
