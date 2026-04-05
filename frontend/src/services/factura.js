import api from './api';
export const facturaService = {
  getAll: (params) => api.get('/Factura', { params }),
  getById: (id) => api.get(`/Factura/${id}`),
  create: (data) => api.post('/Factura', data),
  update: (id, data) => api.put(`/Factura/${id}`, data),
  resumenAnual: (year) => api.get(`/Factura/resumen/${year}`),
};
