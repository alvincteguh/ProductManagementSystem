import axios from 'axios';

const API_BASE_URL = process.env.REACT_APP_API_BASE_URL || 'https://localhost:5001/api';

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: { 'Content-Type': 'application/json' }
});

// Attach the JWT to every outgoing request, if we have one.
api.interceptors.request.use((config) => {
  const token = localStorage.getItem('pms_token');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

const PUBLIC_AUTH_PATHS = ['/auth/login', '/auth/register', '/auth/change-password'];

api.interceptors.response.use(
  (response) => response,
  (error) => {
    const isPublicAuthCall = PUBLIC_AUTH_PATHS.some((path) => error.config?.url?.includes(path));

    if (error.response && error.response.status === 401 && !isPublicAuthCall) {
      localStorage.removeItem('pms_token');
      localStorage.removeItem('pms_userId');
      if (window.location.pathname !== '/login') {
        window.location.href = '/login';
      }
    }
    return Promise.reject(error);
  }
);

export default api;
