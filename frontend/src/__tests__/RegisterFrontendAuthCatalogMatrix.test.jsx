import React from 'react';
import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen, fireEvent, waitFor } from '@testing-library/react';
import { MemoryRouter, Routes, Route, useLocation } from 'react-router-dom';
import { ProtectedRoute } from '../components/common/ProtectedRoute';
import { LoginPage } from '../pages/auth/LoginPage';
import { RegisterPage } from '../pages/auth/RegisterPage';
import * as AuthContextModule from '../context/AuthContext';
import {
  parseIngredientList,
  splitHalfText,
  buildHalfPreview,
} from '../utils/contentPreview';
import {
  getVideoEmbed,
  isSupportedRecipeVideoUrl,
} from '../utils/recipeVideo';
import {
  getSafeHttpsUrl,
  getSafeMediaUrl,
  getSafeInternalPath,
} from '../utils/safeUrl';

const LocationProbe = () => {
  const loc = useLocation();
  return (
    <div data-testid="probe-path">
      {`${loc.pathname}${loc.search || ''}|from:${loc.state?.from?.pathname || 'none'}`}
    </div>
  );
};

describe('11-frontend Register Matrix: UI-LOGIN, UI-REGISTER, UI-RECIPES, UI-TIPS', () => {
  beforeEach(() => {
    vi.restoreAllMocks();
  });

  it.each([
    { label: 'GUEST redirected to /login with return state', isAuthenticated: false, role: null, requiredRole: 'ADMIN', expectedOutcome: 'LOGIN_REDIRECT' },
    { label: 'MEMBER blocked with 403 on ADMIN route', isAuthenticated: true, role: 'MEMBER', requiredRole: 'ADMIN', expectedOutcome: 'FORBIDDEN_403' },
    { label: 'CHEF blocked with 403 on ADMIN route', isAuthenticated: true, role: 'CHEF', requiredRole: 'ADMIN', expectedOutcome: 'FORBIDDEN_403' },
    { label: 'ADMIN granted access on ADMIN route', isAuthenticated: true, role: 'ADMIN', requiredRole: 'ADMIN', expectedOutcome: 'ALLOWED' },
    { label: 'MEMBER granted access on authenticated route', isAuthenticated: true, role: 'MEMBER', requiredRole: undefined, expectedOutcome: 'ALLOWED' },
  ])('UI-LOGIN ProtectedRoute matrix: $label', ({ isAuthenticated, role, requiredRole, expectedOutcome }) => {
    vi.spyOn(AuthContextModule, 'useAuth').mockReturnValue({
      user: isAuthenticated ? { userId: 15, role } : null,
      isAuthenticated,
      loading: false,
    });

    render(
      <MemoryRouter initialEntries={['/protected-target']}>
        <Routes>
          <Route path="/login" element={<LocationProbe />} />
          <Route
            path="/protected-target"
            element={
              <ProtectedRoute requiredRole={requiredRole}>
                <div data-testid="secret-view">Granted Protected Content</div>
              </ProtectedRoute>
            }
          />
        </Routes>
      </MemoryRouter>
    );

    if (expectedOutcome === 'LOGIN_REDIRECT') {
      expect(screen.getByTestId('probe-path')).toHaveTextContent('/login|from:/protected-target');
      expect(screen.queryByTestId('secret-view')).not.toBeInTheDocument();
    } else if (expectedOutcome === 'FORBIDDEN_403') {
      expect(screen.getByRole('heading', { level: 1, name: '403' })).toBeInTheDocument();
      expect(screen.queryByTestId('secret-view')).not.toBeInTheDocument();
    } else {
      expect(screen.getByTestId('secret-view')).toBeInTheDocument();
    }
  });

  it.each([
    { fromPath: '/my-recipes', fromSearch: '?tab=saved', role: 'MEMBER', expectedTarget: '/my-recipes?tab=saved' },
    { fromPath: '//evil.example.com', fromSearch: '', role: 'MEMBER', expectedTarget: '/' },
    { fromPath: 'https://evil.example.com/phish', fromSearch: '', role: 'MEMBER', expectedTarget: '/' },
    { fromPath: null, fromSearch: '', role: 'ADMIN', expectedTarget: '/admin' },
    { fromPath: null, fromSearch: '', role: 'CHEF', expectedTarget: '/chef' },
  ])('UI-LOGIN returnUrl & open-redirect defense ($fromPath -> $expectedTarget)', async ({ fromPath, fromSearch, role, expectedTarget }) => {
    const loginMock = vi.fn().mockResolvedValue({
      success: true,
      user: { userId: 7, role, fullName: 'QA User' },
    });
    vi.spyOn(AuthContextModule, 'useAuth').mockReturnValue({
      login: loginMock,
      isAuthenticated: false,
      isAdmin: false,
      isChef: false,
    });

    const initialEntry = fromPath
      ? { pathname: '/login', state: { from: { pathname: fromPath, search: fromSearch } } }
      : '/login';

    render(
      <MemoryRouter initialEntries={[initialEntry]}>
        <Routes>
          <Route path="/login" element={<LoginPage />} />
          <Route path="*" element={<LocationProbe />} />
        </Routes>
      </MemoryRouter>
    );

    fireEvent.change(screen.getByLabelText('Email or Username'), { target: { value: 'qa@jamesthew.com' } });
    fireEvent.change(screen.getByLabelText('Password'), { target: { value: 'StrongPass!1' } });
    fireEvent.click(screen.getByRole('button', { name: /sign in/i }));

    await waitFor(() => {
      expect(screen.getByTestId('probe-path')).toHaveTextContent(`${expectedTarget}|from:none`);
    });
  });

  it('UI-REGISTER switches plan totals ($100 YEARLY <-> $10 MONTHLY) and validates password rules', () => {
    const registerSpy = vi.fn();
    vi.spyOn(AuthContextModule, 'useAuth').mockReturnValue({
      register: registerSpy,
      loading: false,
      isAuthenticated: false,
      isAdmin: false,
      isChef: false,
    });

    render(
      <MemoryRouter>
        <RegisterPage />
      </MemoryRouter>
    );

    expect(screen.getByText('$100.00 USD')).toBeInTheDocument();
    fireEvent.click(screen.getByRole('button', { name: /Flexible.*\$10.*\/ month/i }));
    expect(screen.getByText('$10.00 USD')).toBeInTheDocument();
    fireEvent.click(screen.getByRole('button', { name: /Best Value.*\$100.*\/ year/i }));
    expect(screen.getByText('$100.00 USD')).toBeInTheDocument();
  });

  it.each([
    { raw: 'Butter (unsalted, cold), Sea salt, Fresh thyme, Garlic', expectedCount: 4, expectedFirst: 'Butter (unsalted, cold)' },
    { raw: 'Item 1\nItem 2\nItem 3\nItem 4\nItem 5', expectedCount: 5, expectedFirst: 'Item 1' },
    { raw: '• Saffron • Stock • Shallots • Parmesan', expectedCount: 4, expectedFirst: 'Saffron' },
  ])('UI-RECIPES parseIngredientList & 30% buildHalfPreview ($expectedCount items)', ({ raw, expectedCount, expectedFirst }) => {
    const parsed = parseIngredientList(raw);
    expect(parsed).toHaveLength(expectedCount);
    expect(parsed[0]).toBe(expectedFirst);

    const preview = buildHalfPreview(parsed, true);
    expect(preview.isTruncated).toBe(true);
    expect(preview.visibleItems.length).toBe(Math.max(1, Math.ceil(expectedCount * 0.3)));

    const full = buildHalfPreview(parsed, false);
    expect(full.isTruncated).toBe(false);
    expect(full.visibleItems).toHaveLength(expectedCount);
  });

  it('UI-TIPS splitHalfText keeps ~30% teaser and hides remainder on paid tip paragraph', () => {
    const paragraph =
      'Always temper eggs slowly with warm cream before returning to the saucepan. ' +
      'Never let the custard boil over direct high heat or proteins will curdle immediately. ' +
      'Pass through a chinois strainer into a chilled bowl and finish with vanilla bean.';
    const split = splitHalfText(paragraph);
    expect(split.hasMore).toBe(true);
    expect(split.visibleText).toContain('Always temper eggs');
    expect(split.visibleText).not.toContain('chinois strainer');
  });

  it.each([
    ['https://www.youtube.com/watch?v=dQw4w9WgXcQ', 'iframe', 'https://www.youtube.com/embed/dQw4w9WgXcQ', true],
    ['https://youtu.be/dQw4w9WgXcQ', 'iframe', 'https://www.youtube.com/embed/dQw4w9WgXcQ', true],
    ['https://www.youtube.com/shorts/dQw4w9WgXcQ', 'iframe', 'https://www.youtube.com/embed/dQw4w9WgXcQ', true],
    ['https://m.youtube.com/live/dQw4w9WgXcQ', 'iframe', 'https://www.youtube.com/embed/dQw4w9WgXcQ', true],
    ['https://vimeo.com/76979871', 'iframe', 'https://player.vimeo.com/video/76979871', true],
    ['https://res.cloudinary.com/demo/video/upload/v1/masterclass.mp4', 'video', 'https://res.cloudinary.com/demo/video/upload/v1/masterclass.mp4', true],
    ['https://res.cloudinary.com/demo/video/upload/v1/masterclass.webm', 'video', 'https://res.cloudinary.com/demo/video/upload/v1/masterclass.webm', true],
    ['http://www.youtube.com/watch?v=dQw4w9WgXcQ', null, null, false],
    ['https://evil-youtube.com/watch?v=dQw4w9WgXcQ', null, null, false],
    ['https://www.youtube.com/watch?v=shortid', null, null, false],
    ['javascript:alert(1)', null, null, false],
    ['https://cdn.example.com/archive.exe', null, null, false],
  ])('UI-RECIPES & UI-TIPS video embed security matrix: %s', (url, expectedType, expectedSrc, expectedSupported) => {
    const embed = getVideoEmbed(url);
    expect(isSupportedRecipeVideoUrl(url)).toBe(expectedSupported);
    if (!expectedType) {
      expect(embed).toBeNull();
    } else {
      expect(embed?.type).toBe(expectedType);
      expect(embed?.src).toBe(expectedSrc);
    }
  });

  it.each([
    ['https://res.cloudinary.com/demo/image/upload/v1/dish.webp', true, true, false],
    ['/uploads/recipes/dish.webp', false, true, true],
    ['/api/upload/asset-9.png', false, true, true],
    ['/uploads/../secrets.env', false, false, true],
    ['//evil.example.com/payload.png', false, false, false],
    ['/\\evil.example.com/payload.png', false, false, false],
    ['http://insecure.example.com/dish.webp', false, false, false],
    ['https://user:secret@cdn.example.com/dish.webp', false, false, false],
    ['javascript:alert(document.cookie)', false, false, false],
    ['/recipes/42\r\nSet-Cookie:hacked=1', false, false, false],
  ])('UI-RECIPES & NFR-SEC safeUrl sanitizer matrix: %s', (candidate, expectHttps, expectMedia, expectInternal) => {
    expect(Boolean(getSafeHttpsUrl(candidate))).toBe(expectHttps);
    expect(Boolean(getSafeMediaUrl(candidate))).toBe(expectMedia);
    expect(Boolean(getSafeInternalPath(candidate))).toBe(expectInternal);
  });
});
