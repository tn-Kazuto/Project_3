import React from 'react';
import { describe, it, expect, vi, beforeEach, afterEach } from 'vitest';
import { render, screen, fireEvent, waitFor } from '@testing-library/react';
import { MemoryRouter } from 'react-router-dom';
import * as apiModule from '../services/api';
import {
  enableWebPushNotifications,
  unregisterCurrentWebPushToken,
  resetFirebasePushCacheForTests,
} from '../services/firebaseMessaging';
import { NotificationDropdown } from '../components/common/navbar/NotificationDropdown';

const initializeAppMock = vi.fn(() => ({ name: 'jamesthew-web-push' }));
const getAppsMock = vi.fn(() => []);
const getMessagingMock = vi.fn(() => ({ app: 'mock-messaging' }));
const getTokenMock = vi.fn(async () => 'fcm-web-token-123');
const onMessageMock = vi.fn(() => vi.fn());
const isSupportedMock = vi.fn(async () => true);

vi.mock('firebase/app', () => ({
  initializeApp: (...args) => initializeAppMock(...args),
  getApps: (...args) => getAppsMock(...args),
}));

vi.mock('firebase/messaging', () => ({
  getMessaging: (...args) => getMessagingMock(...args),
  getToken: (...args) => getTokenMock(...args),
  onMessage: (...args) => onMessageMock(...args),
  isSupported: (...args) => isSupportedMock(...args),
}));

describe('Firebase Web Push Integration', () => {
  const originalNotification = window.Notification;
  const originalPushManager = window.PushManager;
  const originalServiceWorker = navigator.serviceWorker;

  const setupBrowserPushMocks = (permission = 'default', requestResult = 'granted') => {
    const requestPermission = vi.fn(async () => {
      mockNotification.permission = requestResult;
      return requestResult;
    });
    const mockNotification = { permission, requestPermission };

    Object.defineProperty(window, 'Notification', {
      configurable: true,
      writable: true,
      value: mockNotification,
    });
    Object.defineProperty(window, 'PushManager', {
      configurable: true,
      writable: true,
      value: function MockPushManager() {},
    });
    Object.defineProperty(navigator, 'serviceWorker', {
      configurable: true,
      writable: true,
      value: {
        register: vi.fn(async () => ({ scope: '/' })),
      },
    });
  };

  beforeEach(() => {
    vi.clearAllMocks();
    localStorage.clear();
    resetFirebasePushCacheForTests();
  });

  afterEach(() => {
    Object.defineProperty(window, 'Notification', {
      configurable: true,
      writable: true,
      value: originalNotification,
    });
    Object.defineProperty(window, 'PushManager', {
      configurable: true,
      writable: true,
      value: originalPushManager,
    });
    Object.defineProperty(navigator, 'serviceWorker', {
      configurable: true,
      writable: true,
      value: originalServiceWorker,
    });
  });

  it('registers SW, obtains FCM token, persists it, and unregisters on logout', async () => {
    setupBrowserPushMocks('default', 'granted');
    vi.spyOn(apiModule.notificationApi, 'getPushConfig').mockResolvedValue({
      data: {
        success: true,
        data: {
          enabled: true,
          apiKey: 'AIzaTest',
          projectId: 'jamesthew-test',
          messagingSenderId: '999',
          appId: '1:999:web:1',
          vapidKey: 'BVapidTestKey',
        },
      },
    });
    const registerSpy = vi.spyOn(apiModule.notificationApi, 'registerDeviceToken').mockResolvedValue({
      data: { success: true, data: true },
    });
    const unregisterSpy = vi.spyOn(apiModule.notificationApi, 'unregisterDeviceToken').mockResolvedValue({
      data: { success: true, data: true },
    });

    const result = await enableWebPushNotifications({ askPermission: true });

    expect(result).toEqual({ ok: true, token: 'fcm-web-token-123' });
    expect(navigator.serviceWorker.register).toHaveBeenCalledWith('/firebase-messaging-sw.js');
    expect(getTokenMock).toHaveBeenCalledWith(
      { app: 'mock-messaging' },
      expect.objectContaining({ vapidKey: 'BVapidTestKey' })
    );
    expect(registerSpy).toHaveBeenCalledWith('fcm-web-token-123', 'WEB');
    expect(localStorage.getItem('jamesthew_fcm_token')).toBe('fcm-web-token-123');

    await unregisterCurrentWebPushToken('jwt-before-logout');
    expect(unregisterSpy).toHaveBeenCalledWith('fcm-web-token-123', 'jwt-before-logout');
    expect(localStorage.getItem('jamesthew_fcm_token')).toBeNull();
  });

  it('skips cleanly when backend push config is disabled', async () => {
    setupBrowserPushMocks('default', 'granted');
    vi.spyOn(apiModule.notificationApi, 'getPushConfig').mockResolvedValue({
      data: { success: true, data: { enabled: false } },
    });
    const registerSpy = vi.spyOn(apiModule.notificationApi, 'registerDeviceToken');

    const result = await enableWebPushNotifications({ askPermission: true });

    expect(result).toEqual({ ok: false, reason: 'unconfigured' });
    expect(registerSpy).not.toHaveBeenCalled();
  });

  it('shows Enable Push button in NotificationDropdown drawer and refreshes when foreground push arrives', async () => {
    setupBrowserPushMocks('default', 'granted');
    vi.spyOn(apiModule.notificationApi, 'getPushConfig').mockResolvedValue({
      data: {
        success: true,
        data: {
          enabled: true,
          apiKey: 'AIzaTest',
          projectId: 'jamesthew-test',
          messagingSenderId: '999',
          appId: '1:999:web:1',
          vapidKey: 'BVapidTestKey',
        },
      },
    });
    vi.spyOn(apiModule.notificationApi, 'registerDeviceToken').mockResolvedValue({
      data: { success: true, data: true },
    });
    const summarySpy = vi.spyOn(apiModule.notificationApi, 'getSummary').mockResolvedValue({
      data: {
        success: true,
        data: { unreadCount: 0, recentNotifications: [] },
      },
    });

    let foregroundHandler = null;
    onMessageMock.mockImplementation((_messaging, cb) => {
      foregroundHandler = cb;
      return vi.fn();
    });

    render(
      <MemoryRouter>
        <NotificationDropdown isAuthenticated userId={42} />
      </MemoryRouter>
    );

    const bellBtn = screen.getByRole('button', { name: /Notifications/i });
    fireEvent.click(bellBtn);

    const enableBtn = await screen.findByRole('button', { name: /Enable Push/i });
    fireEvent.click(enableBtn);

    await waitFor(() => {
      expect(screen.getByText(/BROWSER PUSH ACTIVE/i)).toBeInTheDocument();
    });

    const callsBeforePush = summarySpy.mock.calls.length;
    expect(foregroundHandler).toBeTypeOf('function');
    foregroundHandler({ notification: { title: 'Live Update', body: 'New dessert' } });

    await waitFor(() => {
      expect(summarySpy.mock.calls.length).toBeGreaterThan(callsBeforePush);
    });
  });

  it('displays live toast fallback when foreground push arrives while drawer is closed', async () => {
    setupBrowserPushMocks('granted', 'granted');
    vi.spyOn(apiModule.notificationApi, 'getPushConfig').mockResolvedValue({
      data: {
        success: true,
        data: {
          enabled: true,
          apiKey: 'AIzaTest',
          projectId: 'jamesthew-test',
          messagingSenderId: '999',
          appId: '1:999:web:1',
          vapidKey: 'BVapidTestKey',
        },
      },
    });
    vi.spyOn(apiModule.notificationApi, 'registerDeviceToken').mockResolvedValue({
      data: { success: true, data: true },
    });
    vi.spyOn(apiModule.notificationApi, 'getSummary').mockResolvedValue({
      data: {
        success: true,
        data: { unreadCount: 0, recentNotifications: [] },
      },
    });

    let foregroundHandler = null;
    onMessageMock.mockImplementation((_messaging, cb) => {
      foregroundHandler = cb;
      return vi.fn();
    });

    render(
      <MemoryRouter>
        <NotificationDropdown isAuthenticated userId={42} />
      </MemoryRouter>
    );

    await waitFor(() => {
      expect(foregroundHandler).toBeTypeOf('function');
    });

    foregroundHandler({
      notification: { title: 'Console Test Alert', body: 'Fresh pastry class live' },
      data: { targetUrl: '/recipes/12' },
    });

    const toast = await screen.findByTestId('live-notif-toast');
    expect(toast).toHaveTextContent('Console Test Alert');
    expect(toast).toHaveTextContent('Fresh pastry class live');
  });
});

