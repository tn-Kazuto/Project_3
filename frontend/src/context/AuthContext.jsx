import React, { createContext, useContext, useState, useEffect, useRef } from 'react';
import { authApi } from '../services/api';
import { unregisterCurrentWebPushToken } from '../services/firebaseMessaging';

const AuthContext = createContext(null);

export const AuthProvider = ({ children }) => {
  const [user, setUser] = useState(null);
  const [token, setToken] = useState(localStorage.getItem('jamesthew_token'));
  const [loading, setLoading] = useState(true);
  const sessionVersionRef = useRef(0);

  useEffect(() => {
    let active = true;
    const version = sessionVersionRef.current;

    const fetchUser = async () => {
      const storedToken = localStorage.getItem('jamesthew_token');
      if (storedToken) {
        try {
          const res = await authApi.getCurrentUser();
          if (!active || version !== sessionVersionRef.current || !localStorage.getItem('jamesthew_token')) {
            return;
          }
          if (res.data && res.data.success) {
            setUser(res.data.data);
          } else {
            logout();
          }
        } catch {
          if (!active || version !== sessionVersionRef.current) {
            return;
          }
          logout();
        }
      }
      if (active) {
        setLoading(false);
      }
    };

    fetchUser();
    return () => {
      active = false;
    };
  }, [token]);

  const login = async (emailOrUsername, password) => {
    const res = await authApi.login({ emailOrUsername, password });
    if (res.data && res.data.success) {
      const { token: jwtToken, user: userData } = res.data.data;
      sessionVersionRef.current += 1;
      localStorage.setItem('jamesthew_token', jwtToken);
      setToken(jwtToken);
      setUser(userData);
      return { success: true, user: userData };
    }
    return { success: false, message: res.data?.message || 'Login failed' };
  };

  const register = async (registerData) => {
    const res = await authApi.register(registerData);
    if (res.data && res.data.success) {
      const { token: jwtToken, user: userData } = res.data.data;
      sessionVersionRef.current += 1;
      localStorage.setItem('jamesthew_token', jwtToken);
      setToken(jwtToken);
      setUser(userData);
      return { success: true, user: userData };
    }
    return { success: false, message: res.data?.message || 'Registration failed' };
  };

  const logout = () => {
    const activeToken = localStorage.getItem('jamesthew_token');
    sessionVersionRef.current += 1;
    localStorage.removeItem('jamesthew_token');
    void unregisterCurrentWebPushToken(activeToken);
    void Promise.resolve(authApi.logout?.()).catch(() => {
      // Ignore network/revocation errors during client-side logout cleanup
    });
    setToken(null);
    setUser(null);
  };

  const refreshUser = async () => {
    const version = sessionVersionRef.current;
    try {
      const res = await authApi.getCurrentUser();
      if (version !== sessionVersionRef.current || !localStorage.getItem('jamesthew_token')) {
        return;
      }
      if (res.data && res.data.success) {
        setUser(res.data.data);
      }
    } catch {
      // Ignore
    }
  };

  const updateUser = (updatedData) => {
    setUser((prev) => (prev ? { ...prev, ...updatedData } : null));
  };

  const value = {
    user,
    token,
    isAuthenticated: !!user,
    isAdmin: user?.role === 'ADMIN',
    isMember: user?.role === 'MEMBER',
    isChef: user?.role === 'CHEF',
    loading,
    login,
    register,
    logout,
    refreshUser,
    updateUser,
  };

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
};

export const useOptionalAuth = () => {
  return useContext(AuthContext) || {
    user: null,
    token: null,
    isAuthenticated: false,
    isAdmin: false,
    isMember: false,
    isChef: false,
    loading: false,
  };
};

export const useAuth = () => {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error('useAuth must be used within an AuthProvider');
  }
  return context;
};

