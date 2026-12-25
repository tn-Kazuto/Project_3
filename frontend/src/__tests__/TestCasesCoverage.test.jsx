import React from 'react';
import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen, fireEvent, waitFor } from '@testing-library/react';
import { MemoryRouter, Routes, Route, useLocation } from 'react-router-dom';
import { HomePage } from '../pages/public/HomePage';
import { RecipesPage } from '../pages/public/RecipesPage';
import { RecipeDetailPage } from '../pages/public/RecipeDetailPage';
import { FaqPage } from '../pages/public/FaqPage';
import { FeedbackPage } from '../pages/public/FeedbackPage';
import { RegisterPage } from '../pages/auth/RegisterPage';
import { MyRecipesPage } from '../pages/member/MyRecipesPage';
import { ProtectedRoute } from '../components/common/ProtectedRoute';
import * as AuthContextModule from '../context/AuthContext';
import * as apiModule from '../services/api';

const LoginLocationProbe = () => {
  const location = useLocation();
  return <div data-testid="login-from-path">{location.state?.from?.pathname || 'none'}</div>;
};

describe('James Thew Test Cases - Frontend Automation Coverage', () => {
  beforeEach(() => {
    vi.restoreAllMocks();
  });

  // HOME-01, HOME-02 & HOME-07
  it('HOME-01_02_07 - HomePage showcases Chef bio, Free recipes, open contests/announcements, and Join CTA', async () => {
    vi.spyOn(AuthContextModule, 'useOptionalAuth').mockReturnValue({
      isAuthenticated: false,
      isAdmin: false,
      user: null,
    });

    vi.spyOn(apiModule.recipeApi, 'getAll').mockImplementation(({ isFreeOnly }) => {
      if (isFreeOnly === true) {
        return Promise.resolve({
          data: {
            success: true,
            data: [
              { recipeId: 1, title: 'Classic Tomato Basil Soup', categoryName: 'Vegetarian', isFree: true },
              { recipeId: 2, title: 'Citrus Ginger Elixir', categoryName: 'Juices', isFree: true },
            ],
          },
        });
      }
      return Promise.resolve({
        data: {
          success: true,
          data: [
            { recipeId: 3, title: 'Truffle Risotto VIP', categoryName: 'Italian', isFree: false, accessLevel: 'PREVIEW' },
          ],
        },
      });
    });

    vi.spyOn(apiModule.contestApi, 'getAll').mockResolvedValue({
      data: {
        success: true,
        data: [{ contestId: 10, title: 'Autumn Harvest Challenge', contestType: 'RECIPE', isActive: true, endDate: '2026-12-30T00:00:00Z' }],
      },
    });
    vi.spyOn(apiModule.announcementApi, 'getAll').mockResolvedValue({
      data: {
        success: true,
        data: [{ announcementId: 20, title: 'Grand Palace Masterclass Keynote', content: 'Weekend sessions open.', publishedAt: '2026-11-20T00:00:00Z' }],
      },
    });

    render(
      <MemoryRouter>
        <HomePage />
      </MemoryRouter>
    );

    expect(await screen.findByText('Classic Tomato Basil Soup')).toBeInTheDocument();
    expect(screen.getByRole('heading', { level: 1, name: /Chef James Thew/i })).toBeInTheDocument();
    expect(screen.getByText(/Autumn Harvest Challenge/i)).toBeInTheDocument();
    expect(screen.getByText(/Grand Palace Masterclass Keynote/i)).toBeInTheDocument();

    const joinLink = screen.getByRole('link', { name: /Join Member Club/i });
    expect(joinLink).toHaveAttribute('href', '/register');
  });

  // ADM-04, ADM-05 & AUTH-22
  it('ADM-04_05_AUTH-22 - ProtectedRoute enforces authentication and role authorization with return state', () => {
    // Guest redirected to /login with original location state preserved
    vi.spyOn(AuthContextModule, 'useAuth').mockReturnValue({
      user: null,
      isAuthenticated: false,
      loading: false,
    });

    const { unmount } = render(
      <MemoryRouter initialEntries={['/admin/users']}>
        <Routes>
          <Route path="/login" element={<LoginLocationProbe />} />
          <Route
            path="/admin/*"
            element={
              <ProtectedRoute requiredRole="ADMIN">
                <div>Admin Secret Console</div>
              </ProtectedRoute>
            }
          />
        </Routes>
      </MemoryRouter>
    );

    expect(screen.getByTestId('login-from-path')).toHaveTextContent('/admin/users');
    expect(screen.queryByText('Admin Secret Console')).not.toBeInTheDocument();
    unmount();

    // Authenticated MEMBER & CHEF receive a 403 page on the Admin route.
    for (const nonAdminRole of ['MEMBER', 'CHEF']) {
      vi.spyOn(AuthContextModule, 'useAuth').mockReturnValue({
        user: { userId: 9, role: nonAdminRole },
        isAuthenticated: true,
        loading: false,
      });

      const { unmount: unmountRole } = render(
        <MemoryRouter initialEntries={['/admin']}>
          <Routes>
            <Route
              path="/admin"
              element={
                <ProtectedRoute requiredRole="ADMIN">
                  <div>Admin Secret Console</div>
                </ProtectedRoute>
              }
            />
          </Routes>
        </MemoryRouter>
      );

      expect(screen.getByRole('heading', { level: 1, name: '403' })).toBeInTheDocument();
      expect(screen.getByRole('heading', { name: 'Access denied' })).toBeInTheDocument();
      expect(screen.queryByText('Admin Secret Console')).not.toBeInTheDocument();
      unmountRole();
    }
  });

  // AUTH-08 & UI-07
  it('AUTH-08_UI-07 - RegisterPage preserves user inputs when payment fields validation fails', async () => {
    const registerSpy = vi.fn();
    vi.spyOn(AuthContextModule, 'useAuth').mockReturnValue({
      register: registerSpy,
      loading: false,
      isAuthenticated: false,
      isAdmin: false,
      isChef: false,
    });

    const { container } = render(
      <MemoryRouter>
        <RegisterPage />
      </MemoryRouter>
    );

    fireEvent.change(screen.getByPlaceholderText('e.g. Eleanor Vance'), { target: { value: 'Linh Tran' } });
    fireEvent.change(screen.getByPlaceholderText('e.g. chef_eleanor'), { target: { value: 'linhtran' } });
    fireEvent.change(screen.getByPlaceholderText('you@example.com'), { target: { value: 'linh@example.com' } });
    fireEvent.change(screen.getByPlaceholderText('Min 6 characters'), { target: { value: 'Member@123' } });
    fireEvent.change(screen.getByPlaceholderText('Re-enter password'), { target: { value: 'Member@123' } });

    fireEvent.submit(container.querySelector('form'));

    const alert = await screen.findByRole('alert');
    expect(alert).toHaveTextContent(/Please complete all payment details/i);
    expect(registerSpy).not.toHaveBeenCalled();

    // Form preserves previously entered identity data
    expect(screen.getByPlaceholderText('e.g. Eleanor Vance')).toHaveValue('Linh Tran');
    expect(screen.getByPlaceholderText('you@example.com')).toHaveValue('linh@example.com');
  });

  // REC-10
  it('REC-10 - RecipesPage shows empty state with Reset Search & Filters action when no recipes match', async () => {
    vi.spyOn(AuthContextModule, 'useAuth').mockReturnValue({ isAuthenticated: false });
    vi.spyOn(apiModule.categoryApi, 'getAll').mockResolvedValue({ data: { success: true, data: [] } });
    vi.spyOn(apiModule.recipeApi, 'getAll').mockResolvedValue({ data: { success: true, data: [] } });
    vi.spyOn(apiModule.tipApi, 'getAll').mockResolvedValue({ data: { success: true, data: [] } });

    render(
      <MemoryRouter>
        <RecipesPage />
      </MemoryRouter>
    );

    expect(await screen.findByText(/No Repertoire Found/i)).toBeInTheDocument();
    const searchBox = screen.getByPlaceholderText(/Search recipes by name, ingredient/i);
    fireEvent.change(searchBox, { target: { value: 'zzzxxx' } });

    const resetBtn = await screen.findByRole('button', { name: /Reset Search & Filters/i });
    fireEvent.click(resetBtn);
    await waitFor(() => expect(searchBox).toHaveValue(''));
    expect(await screen.findByText(/No Repertoire Found/i)).toBeInTheDocument();
  });

  // REC-24
  it('REC-24 - Canceling delete confirmation in MyRecipesPage aborts recipe deletion', async () => {
    vi.spyOn(AuthContextModule, 'useAuth').mockReturnValue({
      user: { userId: 2, fullName: 'Member Cook', role: 'MEMBER' },
      isAuthenticated: true,
      isAdmin: false,
      isChef: false,
    });
    vi.spyOn(apiModule.categoryApi, 'getAll').mockResolvedValue({
      data: { success: true, data: [{ categoryId: 1, categoryName: 'Italian' }] },
    });
    vi.spyOn(apiModule.recipeApi, 'getMyRecipes').mockResolvedValue({
      data: {
        success: true,
        data: [
          {
            recipeId: 501,
            title: 'Protected Carbonara',
            categoryId: 1,
            categoryName: 'Italian',
            isFree: false,
            createdAt: '2026-11-10T00:00:00Z',
          },
        ],
      },
    });
    vi.spyOn(apiModule.tipApi, 'getMyTips').mockResolvedValue({ data: { success: true, data: [] } });
    const deleteSpy = vi.spyOn(apiModule.recipeApi, 'delete').mockResolvedValue({ data: { success: true } });
    const confirmSpy = vi.spyOn(window, 'confirm').mockReturnValue(false);

    render(
      <MemoryRouter>
        <MyRecipesPage />
      </MemoryRouter>
    );

    expect(await screen.findByText('Protected Carbonara')).toBeInTheDocument();
    fireEvent.click(screen.getByTitle('Delete Recipe'));

    expect(confirmSpy).toHaveBeenCalledTimes(1);
    expect(deleteSpy).not.toHaveBeenCalled();
    expect(screen.getByText('Protected Carbonara')).toBeInTheDocument();
  });

  // REC-40, FB-16 & SEC-15
  it('REC-40_FB-16_SEC-15 - RecipeDetailPage escapes XSS payloads in recipe content and feedback comments', async () => {
    const xssTitle = '<script>window.__xss=1</script>Risotto';
    const xssIngredient = '<img src=x onerror=alert(1)>Saffron';
    const xssComment = '<script>alert("fb")</script>Loved this dish';

    vi.spyOn(AuthContextModule, 'useAuth').mockReturnValue({
      user: { userId: 3, fullName: 'Tester', role: 'MEMBER' },
      isAuthenticated: true,
    });
    vi.spyOn(apiModule.recipeApi, 'getById').mockResolvedValue({
      data: {
        success: true,
        data: {
          recipeId: 777,
          authorId: 1,
          authorName: 'Chef James',
          categoryId: 4,
          categoryName: 'Italian',
          title: xssTitle,
          ingredients: xssIngredient,
          cookingProcedure: '1. Stir carefully.',
          isFree: true,
          createdAt: '2026-11-12T00:00:00Z',
        },
      },
    });
    vi.spyOn(apiModule.feedbackApi, 'getByRecipe').mockResolvedValue({
      data: {
        success: true,
        data: [
          {
            feedbackId: 88,
            senderName: 'Guest Reviewer',
            comment: xssComment,
            rating: 5,
            createdAt: '2026-11-12T01:00:00Z',
          },
        ],
      },
    });

    const { container } = render(
      <MemoryRouter initialEntries={['/recipes/777']}>
        <Routes>
          <Route path="/recipes/:id" element={<RecipeDetailPage />} />
        </Routes>
      </MemoryRouter>
    );

    expect(await screen.findByText(xssTitle)).toBeInTheDocument();
    expect(screen.getByText(xssIngredient)).toBeInTheDocument();
    expect(screen.getByText(xssComment)).toBeInTheDocument();

    // Ensure React escaped all tags as text instead of mounting script/img-onerror DOM nodes
    expect(container.querySelectorAll('script')).toHaveLength(0);
    expect(container.querySelector('img[onerror]')).toBeNull();
  });

  // FAQ-02
  it('FAQ-02 - FaqPage accordion toggles answers and filters by topic chip', async () => {
    vi.spyOn(apiModule.faqApi, 'getAll').mockResolvedValue({
      data: {
        success: true,
        data: [
          { faqId: 1, displayOrder: 1, question: 'How much is Monthly subscription?', answer: '$10 per month plan.' },
          { faqId: 2, displayOrder: 2, question: 'Can guests join a Contest?', answer: 'Yes, guests can participate.' },
        ],
      },
    });

    render(
      <MemoryRouter>
        <FaqPage />
      </MemoryRouter>
    );

    expect(await screen.findByText('$10 per month plan.')).toBeInTheDocument();
    expect(screen.queryByText('Yes, guests can participate.')).not.toBeInTheDocument();

    // Open second accordion item
    fireEvent.click(screen.getByRole('button', { name: /Can guests join a Contest\?/i }));
    expect(screen.getByText('Yes, guests can participate.')).toBeInTheDocument();

    // Filter using topic chip
    fireEvent.click(screen.getByRole('button', { name: 'Subscription' }));
    expect(screen.getByText(/How much is Monthly subscription\?/i)).toBeInTheDocument();
    expect(screen.queryByText(/Can guests join a Contest\?/i)).not.toBeInTheDocument();
  });

  // FB-06
  it('FB-06 - FeedbackPage validates blank guest identity fields before calling API', async () => {
    vi.spyOn(AuthContextModule, 'useAuth').mockReturnValue({
      user: null,
      isAuthenticated: false,
    });
    const createSpy = vi.spyOn(apiModule.feedbackApi, 'create');

    const { container } = render(
      <MemoryRouter>
        <FeedbackPage />
      </MemoryRouter>
    );

    fireEvent.change(screen.getByPlaceholderText(/Tell us what you love/i), {
      target: { value: 'Great site structure!' },
    });
    fireEvent.submit(container.querySelector('form'));

    expect(await screen.findByText(/Please provide your name/i)).toBeInTheDocument();
    expect(createSpy).not.toHaveBeenCalled();

    fireEvent.change(screen.getByPlaceholderText('Gordon Ramsay'), {
      target: { value: 'An Nguyen' },
    });
    fireEvent.submit(container.querySelector('form'));

    expect(await screen.findByText(/Please provide your email address/i)).toBeInTheDocument();
    expect(createSpy).not.toHaveBeenCalled();
  });
});
