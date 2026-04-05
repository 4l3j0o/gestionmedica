import api from './api';
export const recetaService = {
  getAll: (params) => api.get('/Receta', { params }),
  getPendientes: () => api.get('/Receta', { params: { estado: 'Pendiente' } }),
  getById: (id) => api.get(`/Receta/${id}`),
  create: (data) => api.post('/Receta', data),
  update: (id, data) => api.put(`/Receta/${id}`, data),
};
