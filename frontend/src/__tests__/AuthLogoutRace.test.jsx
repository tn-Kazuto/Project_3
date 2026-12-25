import React from 'react';
import { render, screen, fireEvent, waitFor, act } from '@testing-library/react';
import { describe, it, expect, vi, beforeEach } from 'vitest';
import { AuthProvider, useAuth } from '../context/AuthContext';
import { authApi } from '../services/api';

vi.mock('../services/api', () => ({
  authApi: {
    login: vi.fn(),
    register: vi.fn(),
    logout: vi.fn(),
    getCurrentUser: vi.fn(),
  },
}));

vi.mock('../services/firebaseMessaging', () => ({
  unregisterCurrentWebPushToken: vi.fn().mockResolvedValue(undefined),
}));

const Probe = () => {
  const { user, isAuthenticated, login, logout } = useAuth();
  return (
    <div>
      <span data-testid="auth-state">{isAuthenticated ? user?.username : 'guest'}</span>
      <button type="button" onClick={() => login('sophia.laurent', 'pass')}>
        DoLogin
      </button>
      <button type="button" onClick={logout}>
        DoLogout
      </button>
    </div>
  );
};

describe('AuthContext logout vs in-flight session race guard', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    localStorage.clear();
  });

  it('ignores a stale getCurrentUser response resolving after logout and calls authApi.logout', async () => {
    let resolveMe;
    authApi.login.mockResolvedValue({
      data: {
        success: true,
        data: { token: 'jwt-1', user: { userId: 2, username: 'sophia.laurent', role: 'MEMBER' } },
      },
    });
    authApi.getCurrentUser.mockImplementation(
      () =>
        new Promise((resolve) => {
          resolveMe = resolve;
        })
    );
    authApi.logout.mockResolvedValue({ data: { success: true, data: true } });

    render(
      <AuthProvider>
        <Probe />
      </AuthProvider>
    );

    fireEvent.click(screen.getByText('DoLogin'));
    await waitFor(() => expect(screen.getByTestId('auth-state')).toHaveTextContent('sophia.laurent'));
    await waitFor(() => expect(authApi.getCurrentUser).toHaveBeenCalledTimes(1));

    // User clicks Logout while GET /api/auth/me is still in flight
    fireEvent.click(screen.getByText('DoLogout'));
    expect(screen.getByTestId('auth-state')).toHaveTextContent('guest');
    expect(localStorage.getItem('jamesthew_token')).toBeNull();
    expect(authApi.logout).toHaveBeenCalledTimes(1);

    // Stale /api/auth/me response resolves after logout — must NOT resurrect the user
    await act(async () => {
      resolveMe({
        data: {
          success: true,
          data: { userId: 2, username: 'sophia.laurent', role: 'MEMBER' },
        },
      });
    });

    expect(screen.getByTestId('auth-state')).toHaveTextContent('guest');
    expect(localStorage.getItem('jamesthew_token')).toBeNull();
  });
});
