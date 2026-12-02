import { useCallback, useEffect, useState } from 'react';
import {
  isFirebaseConfigured,
  requestFcmToken,
  subscribeForegroundMessages,
} from '../services/firebase';

const getInitialPermission = () => {
  if (typeof window === 'undefined' || !('Notification' in window)) {
    return 'unsupported';
  }
  return Notification.permission;
};

/**
 * Manages browser push notification permission, FCM device token retrieval,
 * and foreground message subscriptions.
 */
export const useFirebaseMessaging = () => {
  const [fcmToken, setFcmToken] = useState(null);
  const [permission, setPermission] = useState(getInitialPermission);
  const [lastMessage, setLastMessage] = useState(null);
  const [error, setError] = useState(null);
  const [loading, setLoading] = useState(false);

  const enablePushNotifications = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const result = await requestFcmToken();
      setPermission(result.permission);
      setFcmToken(result.token);
      if (result.error) {
        setError(result.error);
      }
      return result;
    } catch (err) {
      const message = err instanceof Error ? err.message : 'Failed to enable push notifications.';
      setError(message);
      return { token: null, permission: getInitialPermission(), error: message };
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    if (!isFirebaseConfigured() || permission !== 'granted') {
      return undefined;
    }

    let active = true;
    let unsubscribe = () => {};

    subscribeForegroundMessages((payload) => {
      if (active) {
        setLastMessage(payload);
      }
    }).then((unsub) => {
      if (active) {
        unsubscribe = unsub;
      } else {
        unsub();
      }
    });

    return () => {
      active = false;
      unsubscribe();
    };
  }, [permission]);

  return {
    isConfigured: isFirebaseConfigured(),
    fcmToken,
    permission,
    lastMessage,
    error,
    loading,
    enablePushNotifications,
  };
};
