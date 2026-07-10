import api from './api';

export const authService = {
  async login(userId, password) {
    const response = await api.post('/auth/login', { userId, password });
    return response.data.data; // ApiResponse<AuthResponseDto> -> data
  },

  async register(userId, password) {
    const response = await api.post('/auth/register', { userId, password });
    return response.data.data;
  },

  async changePassword(userId, newPassword) {
    const response = await api.post('/auth/change-password', { userId, newPassword });
    return response.data;
  },

  saveSession(authResponse) {
    localStorage.setItem('pms_token', authResponse.token);
    localStorage.setItem('pms_userId', authResponse.userId);
  },

  logout() {
    localStorage.removeItem('pms_token');
    localStorage.removeItem('pms_userId');
  },

  isAuthenticated() {
    return !!localStorage.getItem('pms_token');
  },

  getCurrentUserId() {
    return localStorage.getItem('pms_userId');
  }
};
