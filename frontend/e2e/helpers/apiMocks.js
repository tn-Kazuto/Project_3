const defaultMember = {
  userId: 42,
  username: 'e2e-member',
  fullName: 'E2E Member',
  email: 'e2e-member@example.test',
  role: 'MEMBER',
  subscriptionPlan: 'MONTHLY',
  isSubscriptionActive: true,
};

const defaultAdmin = {
  userId: 1,
  username: 'e2e-admin',
  fullName: 'E2E Admin',
  email: 'e2e-admin@example.test',
  role: 'ADMIN',
};

export async function mockApi(page, fixtures = {}) {
  const user = fixtures.user ?? null;
  const loginResult = fixtures.loginResult ?? null;
  let currentUser = user;

  if (user) {
    await page.addInitScript(() => {
      localStorage.setItem('jamesthew_token', 'playwright-test-token');
    });
  }

  await page.route('**/hub/**', async (route) => {
    const reqUrl = new URL(route.request().url());
    if (reqUrl.pathname.endsWith('/negotiate')) {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        body: JSON.stringify({
          negotiateVersion: 1,
          connectionId: 'pw-mock-conn',
          connectionToken: 'pw-mock-token',
          availableTransports: [],
        }),
      });
      return;
    }
    await route.fulfill({ status: 200, contentType: 'application/json', body: '{}' });
  });

  await page.route('**/api/**', async (route) => {
    const request = route.request();
    const url = new URL(request.url());
    const path = url.pathname.replace(/^\/api/, '');
    let status = 200;
    let body = { success: true, data: [] };

    if (path === '/auth/me') {
      if (currentUser) body = { success: true, data: currentUser };
      else {
        status = 401;
        body = { success: false, message: 'Unauthorized' };
      }
    } else if (path === '/auth/login' && request.method() === 'POST') {
      if (loginResult) {
        status = loginResult.status;
        body = loginResult.body;
        if (status < 400 && loginResult.body?.success) currentUser = loginResult.body.data?.user ?? null;
      } else {
        status = 401;
        body = { success: false, message: 'Invalid credentials.' };
      }
    } else if (path === '/auth/register' && request.method() === 'POST') {
      status = fixtures.registerResult?.status ?? 201;
      body = fixtures.registerResult?.body ?? {
        success: true,
        data: { token: 'playwright-registered-token', user: defaultMember },
      };
      if (status < 400 && body?.success) currentUser = body.data?.user ?? null;
    } else if (path === '/recipes/share-counts') {
      body = { success: true, data: {} };
    } else if (path.startsWith('/recipes')) {
      const isFreeOnly = url.searchParams.get('isFreeOnly');
      const recipes = isFreeOnly === 'false'
        ? fixtures.memberPreviews ?? []
        : fixtures.recipes ?? [];
      body = { success: true, data: recipes };
    } else if (path.startsWith('/contests')) {
      body = { success: true, data: fixtures.contests ?? [] };
    } else if (path.startsWith('/announcements')) {
      body = { success: true, data: fixtures.announcements ?? [] };
    } else if (path.startsWith('/faqs')) {
      body = { success: true, data: fixtures.faqs ?? [] };
    } else if (path.startsWith('/feedbacks') && request.method() === 'POST') {
      body = fixtures.feedbackResult ?? { success: true, data: { feedbackId: 501 } };
    } else if (path.startsWith('/feedbacks')) {
      body = { success: true, data: fixtures.feedbacks ?? [] };
    }

    await route.fulfill({
      status,
      contentType: 'application/json',
      body: JSON.stringify(body),
    });
  });
}

export { defaultAdmin, defaultMember };
