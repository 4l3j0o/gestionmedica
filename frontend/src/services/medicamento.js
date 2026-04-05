import api from './api';
export const medicamentoService = {
  getAll: (params) => api.get('/Medicamento', { params }),
  getById: (id) => api.get(`/Medicamento/${id}`),
  create: (data) => api.post('/Medicamento', data),
  update: (id, data) => api.put(`/Medicamento/${id}`, data),
  delete: (id) => api.delete(`/Medicamento/${id}`),
  descontarStock: (id, cantidad) => api.post(`/Medicamento/${id}/descontar`, { cantidad }),
  getMovimientos: (params) => api.get('/MovimientoInventario', { params }),
};
