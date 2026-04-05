import api from './api';

export const farmaciaService = {
  async getAll(params = {}) {
    // GET /api/Medicamento
    const { data } = await api.get('/api/Medicamento', { params });
    return data;
  },

  async getById(id) {
    const { data } = await api.get(`/api/Medicamento/${id}`);
    return data;
  },

  async create(medicamentoData) {
    const { data } = await api.post('/api/Medicamento', medicamentoData);
    return data;
  },

  async updateStock(id, cantidad) {
    // Step 13: PUT /api/Medicamento/{id}/stock
    const { data } = await api.put(`/api/Medicamento/${id}/stock`, { cantidad });
    return data;
  },

  async getVentas(params = {}) {
    // GET /api/Venta (Pharmacy sales)
    const { data } = await api.get('/api/Venta', { params });
    return data;
  },

  async registrarVenta(ventaData) {
    // Step 13: POST /api/Venta (This should trigger stock decrement in backend)
    const { data } = await api.post('/api/Venta', ventaData);
    return data;
  }
};
