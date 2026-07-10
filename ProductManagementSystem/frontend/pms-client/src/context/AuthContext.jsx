import React, { createContext, useContext, useState, useCallback } from 'react';
import { authService } from '../services/authService';

const AuthContext = createContext(null);

export function AuthProvider({ children }) {
  const [userId, setUserId] = useState(authService.getCurrentUserId());
  const [isAuthenticated, setIsAuthenticated] = useState(authService.isAuthenticated());

  const login = useCallback(async (id, password) => {
    const result = await authService.login(id, password);
    authService.saveSession(result);
    setUserId(result.userId);
    setIsAuthenticated(true);
    return result;
  }, []);

  const register = useCallback(async (id, password) => {
    const result = await authService.register(id, password);
    authService.saveSession(result);
    setUserId(result.userId);
    setIsAuthenticated(true);
    return result;
  }, []);

  const logout = useCallback(() => {
    authService.logout();
    setUserId(null);
    setIsAuthenticated(false);
  }, []);

  return (
    <AuthContext.Provider value={{ userId, isAuthenticated, login, register, logout }}>
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  const ctx = useContext(AuthContext);
  if (!ctx) throw new Error('useAuth must be used within an AuthProvider');
  return ctx;
}
