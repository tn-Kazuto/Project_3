import { describe, it, expect, vi, beforeEach, afterEach } from 'vitest';

const mockInitializeApp = vi.fn(() => ({ name: '[DEFAULT]' }));
const mockGetApps = vi.fn(() => []);
const mockGetApp = vi.fn(() => ({ name: '[DEFAULT]' }));
const mockGetMessaging = vi.fn(() => ({ app: 'mock-messaging' }));
const mockGetToken = vi.fn(async () => 'mock-fcm-token-123');
const mockIsSupported = vi.fn(async () => true);
const mockOnMessage = vi.fn(() => vi.fn());

vi.mock('firebase/app', () => ({
  initializeApp: mockInitializeApp,
  getApps: mockGetApps,
  getApp: mockGetApp,
}));

vi.mock('firebase/messaging', () => ({
  getMessaging: mockGetMessaging,
  getToken: mockGetToken,
  isSupported: mockIsSupported,
  onMessage: mockOnMessage,
}));

describe('Firebase Messaging Service', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    vi.stubEnv('VITE_FIREBASE_API_KEY', 'AIzaTestKey123');
    vi.stubEnv('VITE_FIREBASE_AUTH_DOMAIN', 'jamesthew-test.firebaseapp.com');
    vi.stubEnv('VITE_FIREBASE_PROJECT_ID', 'jamesthew-test');
    vi.stubEnv('VITE_FIREBASE_STORAGE_BUCKET', 'jamesthew-test.appspot.com');
    vi.stubEnv('VITE_FIREBASE_MESSAGING_SENDER_ID', '1234567890');
    vi.stubEnv('VITE_FIREBASE_APP_ID', '1:1234567890:web:abcdef');
    vi.stubEnv('VITE_FIREBASE_VAPID_KEY', 'BVapidTestPublicKey123');
    mockGetApps.mockReturnValue([]);
    mockIsSupported.mockResolvedValue(true);
    mockGetToken.mockResolvedValue('mock-fcm-token-123');

    Object.defineProperty(window, 'Notification', {
      configurable: true,
      writable: true,
      value: {
        permission: 'default',
        requestPermission: vi.fn(async () => 'granted'),
      },
    });

    Object.defineProperty(navigator, 'serviceWorker', {
      configurable: true,
      value: {
        register: vi.fn(async () => ({ scope: '/' })),
      },
    });
  });

  afterEach(() => {
    vi.unstubAllEnvs();
  });

  it('reports configured when Vite Firebase env vars are loaded', async () => {
    const { isFirebaseConfigured, getFirebaseApp } = await import('../services/firebase');
    expect(isFirebaseConfigured()).toBe(true);

    const app = getFirebaseApp();
    expect(app).toBeTruthy();
    expect(mockInitializeApp).toHaveBeenCalledTimes(1);
  });

  it('requests permission, registers service worker, and returns FCM token', async () => {
    const { requestFcmToken } = await import('../services/firebase');
    const result = await requestFcmToken();

    expect(window.Notification.requestPermission).toHaveBeenCalledTimes(1);
    expect(navigator.serviceWorker.register).toHaveBeenCalledWith('/firebase-messaging-sw.js');
    expect(mockGetToken).toHaveBeenCalledWith(
      expect.anything(),
      expect.objectContaining({
        vapidKey: expect.any(String),
      })
    );
    expect(result).toEqual({
      token: 'mock-fcm-token-123',
      permission: 'granted',
      error: null,
    });
  });

  it('returns error without calling getToken when permission is denied', async () => {
    window.Notification.requestPermission.mockResolvedValueOnce('denied');
    const { requestFcmToken } = await import('../services/firebase');

    const result = await requestFcmToken();
    expect(mockGetToken).not.toHaveBeenCalled();
    expect(result.token).toBeNull();
    expect(result.permission).toBe('denied');
  });

  it('waits for an installing service worker to activate before requesting token', async () => {
    let stateChangeHandler;
    const installingWorker = {
      state: 'installing',
      addEventListener: vi.fn((event, cb) => {
        if (event === 'statechange') stateChangeHandler = cb;
      }),
      removeEventListener: vi.fn(),
    };
    const pendingRegistration = {
      active: null,
      installing: installingWorker,
      waiting: null,
    };

    navigator.serviceWorker.register.mockResolvedValueOnce(pendingRegistration);
    Object.defineProperty(navigator.serviceWorker, 'ready', {
      configurable: true,
      value: Promise.resolve({ active: { state: 'activated' } }),
    });

    const { requestFcmToken } = await import('../services/firebase');
    const tokenPromise = requestFcmToken();

    await new Promise((resolve) => setTimeout(resolve, 0));
    expect(mockGetToken).not.toHaveBeenCalled();

    installingWorker.state = 'activated';
    pendingRegistration.active = installingWorker;
    stateChangeHandler();

    const result = await tokenPromise;
    expect(mockGetToken).toHaveBeenCalledTimes(1);
    expect(result.token).toBe('mock-fcm-token-123');
  });
});
