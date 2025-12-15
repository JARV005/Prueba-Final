import api from './api';

export const employeesService = {
  // Departamentos
  getDepartments: async () => {
    const response = await api.get('/Departamentos');
    return response.data;
  },

  // Dashboard
  getDashboardStats: async () => {
    const response = await api.get('/Dashboard/stats');
    return response.data;
  },

  // IA
  askAI: async (query) => {
    const response = await api.post('/Dashboard/ai/query', { query });
    return response.data;
  },

  // Empleados
  getMyInfo: async () => {
    const response = await api.get('/Empleados/me');
    return response.data;
  },

  // PDF
  downloadPDF: async (id) => {
    const response = await api.get(`/Pdf/empleado/${id}`, {
      responseType: 'blob'
    });
    return response.data;
  },

  // Excel
  downloadExcelTemplate: async () => {
    const response = await api.get('/Excel/template', {
      responseType: 'blob'
    });
    return response.data;
  },

  uploadExcel: async (file) => {
    const formData = new FormData();
    formData.append('file', file);
    
    const response = await api.post('/Excel/import', formData, {
      headers: {
        'Content-Type': 'multipart/form-data'
      }
    });
    return response.data;
  }
};