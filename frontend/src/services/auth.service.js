import api from './api';

export const authService = {
  login: async (numeroDocumento, email) => {
    const response = await api.post('/Auth/login', {
      numeroDocumento,
      email
    });
    if (response.data.token) {
      localStorage.setItem('token', response.data.token);
      localStorage.setItem('user', JSON.stringify(response.data));
    }
    return response.data;
  },

  register: async (userData) => {
    const response = await api.post('/Auth/register', userData);
    return response.data;
  },

  logout: () => {
    localStorage.removeItem('token');
    localStorage.removeItem('user');
  },

  getCurrentUser: () => {
    const user = localStorage.getItem('user');
    return user ? JSON.parse(user) : null;
  },

  isAdmin: () => {
    const user = authService.getCurrentUser();
    return user?.rol === 'Admin' || user?.email?.includes('admin');
  }
};