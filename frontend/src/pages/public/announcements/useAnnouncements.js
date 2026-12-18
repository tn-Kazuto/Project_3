import { useState, useEffect, useCallback } from 'react';
import { announcementApi } from '../../../services/api';

const APPLAUSE_STORAGE_KEY = 'jt_announcement_applause_v1';

const readSavedApplause = () => {
  if (typeof window === 'undefined') return {};
  try {
    const raw = window.localStorage.getItem(APPLAUSE_STORAGE_KEY);
    const parsed = raw ? JSON.parse(raw) : {};
    return parsed && typeof parsed === 'object' ? parsed : {};
  } catch {
    return {};
  }
};

export const useAnnouncements = () => {
  const [announcements, setAnnouncements] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [applaudedMap, setApplaudedMap] = useState(readSavedApplause);

  const fetchAnnouncements = useCallback(async (checkMounted = () => true) => {
    try {
      setLoading(true);
      setError('');
      const res = await announcementApi.getAll();
      if (!checkMounted()) return;
      if (res?.data?.success) {
        setAnnouncements(res.data.data || []);
      } else {
        setError('Unable to load announcements at this moment. Please check back later.');
      }
    } catch {
      if (!checkMounted()) return;
      setError('Unable to load announcements at this moment. Please check back later.');
    } finally {
      if (checkMounted()) setLoading(false);
    }
  }, []);

  useEffect(() => {
    let isMounted = true;
    fetchAnnouncements(() => isMounted);
    return () => {
      isMounted = false;
    };
  }, [fetchAnnouncements]);

  const toggleApplause = useCallback((announcementId) => {
    setApplaudedMap((prev) => {
      const next = { ...prev, [announcementId]: !prev[announcementId] };
      try {
        window.localStorage.setItem(APPLAUSE_STORAGE_KEY, JSON.stringify(next));
      } catch {
        // Storage unavailable (e.g. private browsing quota); keep in-memory state.
      }
      return next;
    });
  }, []);

  return {
    announcements,
    loading,
    error,
    reload: () => fetchAnnouncements(() => true),
    applaudedMap,
    toggleApplause,
  };
};
