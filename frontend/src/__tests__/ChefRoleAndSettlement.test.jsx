import React from 'react';
import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen, fireEvent, waitFor } from '@testing-library/react';
import { MemoryRouter, Routes, Route } from 'react-router-dom';
import { Navbar } from '../components/common/Navbar';
import { ProtectedRoute } from '../components/common/ProtectedRoute';
import { LoginPage } from '../pages/auth/LoginPage';
import { MyRecipesPage } from '../pages/member/MyRecipesPage';
import { ProfilePage } from '../pages/member/ProfilePage';
import { RegisterPage } from '../pages/auth/RegisterPage';
import { AdminMembersPanel } from '../pages/admin/components/AdminMembersPanel';
import { AdminRevenueMetrics } from '../pages/admin/components/AdminRevenueMetrics';
import * as AuthContextModule from '../context/AuthContext';
import * as apiModule from '../services/api';

describe('Chef Role & Payment Settlement Transparency', () => {
  beforeEach(() => {
    vi.restoreAllMocks();
  });

  it('Navbar shows only Chef Studio workspace link and CHEF badge for authenticated Chef', () => {
    vi.spyOn(AuthContextModule, 'useAuth').mockReturnValue({
      user: {
        userId: 50,
        username: 'chef.marco',
        fullName: 'Chef Marco Bellini',
        role: 'CHEF',
      },
      token: 'chef-jwt',
      isAuthenticated: true,
      isAdmin: false,
      isMember: false,
      isChef: true,
      logout: vi.fn(),
    });

    render(
      <MemoryRouter>
        <Navbar />
      </MemoryRouter>
    );

    const chefLink = screen.getByRole('link', { name: /^chef studio$/i });
    expect(chefLink).toHaveAttribute('href', '/chef');
    expect(screen.getByText('CHEF')).toBeInTheDocument();
    expect(screen.queryByRole('link', { name: /^my recipes & tips$/i })).not.toBeInTheDocument();
    expect(screen.queryByRole('link', { name: /^contests$/i })).not.toBeInTheDocument();
    expect(screen.queryByRole('link', { name: /^announcements$/i })).not.toBeInTheDocument();
    expect(screen.queryByRole('link', { name: /^feedback$/i })).not.toBeInTheDocument();
    expect(screen.queryByRole('link', { name: /^faq's$/i })).not.toBeInTheDocument();
  });

  it('LoginPage redirects authenticated Chef directly to /chef', () => {
    vi.spyOn(AuthContextModule, 'useAuth').mockReturnValue({
      login: vi.fn(),
      isAuthenticated: true,
      isAdmin: false,
      isChef: true,
    });

    render(
      <MemoryRouter initialEntries={['/login']}>
        <Routes>
          <Route path="/login" element={<LoginPage />} />
          <Route path="/chef" element={<div>Chef Studio Destination</div>} />
        </Routes>
      </MemoryRouter>
    );

    expect(screen.getByText('Chef Studio Destination')).toBeInTheDocument();
  });

  it('ProtectedRoute allows CHEF on /chef and supports multi-role arrays', () => {
    vi.spyOn(AuthContextModule, 'useAuth').mockReturnValue({
      user: { userId: 50, role: 'CHEF' },
      isAuthenticated: true,
      loading: false,
    });

    render(
      <MemoryRouter initialEntries={['/chef']}>
        <Routes>
          <Route
            path="/chef"
            element={(
              <ProtectedRoute requiredRole={['CHEF', 'ADMIN']}>
                <div>Chef Studio Content</div>
              </ProtectedRoute>
            )}
          />
          <Route path="/" element={<div>Home Redirect</div>} />
        </Routes>
      </MemoryRouter>
    );

    expect(screen.getByText('Chef Studio Content')).toBeInTheDocument();
  });

  it('MyRecipesPage renders Chef Recipe Studio without My Tips tab and creates recipes with IsFree=false for CHEF', async () => {
    vi.spyOn(AuthContextModule, 'useAuth').mockReturnValue({
      user: { userId: 50, role: 'CHEF', fullName: 'Chef Marco' },
      isAuthenticated: true,
      isAdmin: false,
      isChef: true,
    });
    vi.spyOn(apiModule.recipeApi, 'getMyRecipes').mockResolvedValue({ data: { success: true, data: [] } });
    const getMyTipsSpy = vi.spyOn(apiModule.tipApi, 'getMyTips').mockResolvedValue({ data: { success: true, data: [] } });
    vi.spyOn(apiModule.categoryApi, 'getAll').mockResolvedValue({
      data: { success: true, data: [{ categoryId: 1, categoryName: 'Italian' }] },
    });
    const createSpy = vi.spyOn(apiModule.recipeApi, 'create').mockResolvedValue({
      data: { success: true, data: { recipeId: 901, title: 'Cacio e Pepe' } },
    });

    render(
      <MemoryRouter>
        <MyRecipesPage />
      </MemoryRouter>
    );

    expect(await screen.findByText('Chef Recipe Studio')).toBeInTheDocument();
    expect(screen.queryByRole('button', { name: /my tips/i })).not.toBeInTheDocument();
    expect(getMyTipsSpy).not.toHaveBeenCalled();

    fireEvent.click(screen.getByRole('button', { name: /\+ add new recipe/i }));

    expect(screen.queryByText(/free public access/i)).not.toBeInTheDocument();

    fireEvent.change(screen.getByPlaceholderText(/classic beef bourguignon/i), {
      target: { value: 'Cacio e Pepe' },
    });
    fireEvent.change(screen.getByPlaceholderText(/beef chuck/i), {
      target: { value: 'Tonnarelli, Pecorino, Black Pepper' },
    });
    fireEvent.change(screen.getByPlaceholderText(/pat beef dry/i), {
      target: { value: 'Cook pasta and emulsify cheese with starchy water.' },
    });

    fireEvent.click(screen.getByRole('button', { name: /publish item/i }));

    await waitFor(() => {
      expect(createSpy).toHaveBeenCalledWith(expect.objectContaining({
        title: 'Cacio e Pepe',
        isFree: false,
      }));
    });
  });

  it('ProfilePage displays Chef Studio Access without subscription renewal prompt for CHEF', async () => {
    vi.spyOn(AuthContextModule, 'useAuth').mockReturnValue({
      user: { userId: 50, role: 'CHEF', fullName: 'Chef Marco' },
      updateUser: vi.fn(),
    });
    vi.spyOn(apiModule.authApi, 'getProfile').mockResolvedValue({
      data: {
        success: true,
        data: {
          userId: 50,
          username: 'chef.marco',
          fullName: 'Chef Marco Bellini',
          email: 'marco@jamesthew.com',
          role: 'CHEF',
          isSubscriptionActive: true,
        },
      },
    });

    render(
      <MemoryRouter>
        <ProfilePage />
      </MemoryRouter>
    );

    expect(await screen.findByText('CHEF STUDIO ACCESS')).toBeInTheDocument();
    expect(screen.getByText('Contributing Chef Pass')).toBeInTheDocument();
    expect(screen.getByText('Complimentary')).toBeInTheDocument();
    expect(screen.queryByRole('button', { name: /renew or upgrade pass/i })).not.toBeInTheDocument();
  });

  it('AdminMembersPanel provisions a Chef account and promotes a Member to Chef', async () => {
    const getPagedSpy = vi.spyOn(apiModule.adminUsersApi, 'getPaged').mockResolvedValue({
      data: {
        success: true,
        data: {
          items: [
            {
              userId: 10,
              username: 'sophia',
              fullName: 'Sophia Laurent',
              email: 'sophia@example.com',
              role: 'MEMBER',
              subscriptionPlan: 'MONTHLY',
              isSubscriptionActive: true,
              createdAt: '2026-11-01T00:00:00Z',
            },
          ],
          totalCount: 1,
          pageIndex: 1,
          pageSize: 10,
        },
      },
    });
    const updateRoleSpy = vi.spyOn(apiModule.adminUsersApi, 'updateRole').mockResolvedValue({
      data: { success: true, data: { userId: 10, role: 'CHEF' } },
    });
    const createChefSpy = vi.spyOn(apiModule.adminUsersApi, 'createChef').mockResolvedValue({
      data: { success: true, data: { userId: 55, fullName: 'Chef Anna', role: 'CHEF' } },
    });

    render(<AdminMembersPanel />);

    const matches = await screen.findAllByText('Sophia Laurent');
    expect(matches.length).toBeGreaterThanOrEqual(1);

    // Promote Member -> Chef
    fireEvent.click(screen.getAllByRole('button', { name: /promote to chef/i })[0]);
    await waitFor(() => {
      expect(updateRoleSpy).toHaveBeenCalledWith(10, 'CHEF');
    });

    // Provision new Chef account
    fireEvent.click(screen.getByRole('button', { name: /\+ provision chef account/i }));
    fireEvent.change(screen.getByLabelText(/full name \*/i), { target: { value: 'Chef Anna' } });
    fireEvent.change(screen.getByLabelText(/username \*/i), { target: { value: 'chef.anna' } });
    fireEvent.change(screen.getByLabelText(/email \*/i), { target: { value: 'anna@jamesthew.com' } });
    fireEvent.change(screen.getByLabelText(/temporary password \*/i), { target: { value: 'ChefPass!123' } });

    fireEvent.click(screen.getByRole('button', { name: /create chef account/i }));
    await waitFor(() => {
      expect(createChefSpy).toHaveBeenCalledWith(expect.objectContaining({
        fullName: 'Chef Anna',
        username: 'chef.anna',
        email: 'anna@jamesthew.com',
      }));
    });
    expect(getPagedSpy).toHaveBeenCalled();
  });

  it('RegisterPage and AdminRevenueMetrics display settlement destination clarity', async () => {
    vi.spyOn(AuthContextModule, 'useAuth').mockReturnValue({
      register: vi.fn(),
      isAuthenticated: false,
      isAdmin: false,
    });

    const { unmount } = render(
      <MemoryRouter>
        <RegisterPage />
      </MemoryRouter>
    );

    expect(screen.getByText(/Settlement Destination: Chef James Thew Culinary Atelier/i)).toBeInTheDocument();
    unmount();

    vi.spyOn(apiModule.adminUsersApi, 'getRevenueStats').mockResolvedValue({
      data: {
        success: true,
        data: {
          totalRevenue: 110,
          monthlyRevenue: 10,
          yearlyRevenue: 100,
          totalTransactions: 2,
          monthlyTransactionsCount: 1,
          yearlyTransactionsCount: 1,
          activeSubscribersCount: 2,
          expiredSubscribersCount: 0,
          totalMembersCount: 2,
          settlementAccountName: 'Chef James Thew Culinary Atelier (Platform Merchant Treasury)',
          paymentGatewayMode: 'MICROSERVICES_SIMULATED_SANDBOX',
          settlementPolicy: '100% of verified membership payments settle to the Platform Merchant Account.',
          recentTransactions: [],
        },
      },
    });

    render(<AdminRevenueMetrics />);

    expect(await screen.findByText(/Settlement Destination · Chef James Thew Culinary Atelier/i)).toBeInTheDocument();
    expect(screen.getByText('MICROSERVICES_SIMULATED_SANDBOX')).toBeInTheDocument();
  });
});
