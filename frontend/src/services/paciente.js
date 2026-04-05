import api from './api';

export const pacienteService = {
  async getAll(params = {}) {
    // Standard GET /api/Paciente with search params
    const { data } = await api.get('/api/Paciente', { params });
    return data;
  },

  async getById(id) {
    const { data } = await api.get(`/api/Paciente/${id}`);
    return data;
  },

  async getByCi(ci) {
    const { data } = await api.get('/api/Paciente', { params: { ci } });
    // Expecting an array, return first or null
    return data.length > 0 ? data[0] : null;
  },

  async create(pacienteData) {
    // Step 8: POST to /api/Paciente
    const { data } = await api.post('/api/Paciente', pacienteData);
    return data;
  },

  async update(id, pacienteData) {
    const { data } = await api.put(`/api/Paciente/${id}`, pacienteData);
    return data;
  },

  async delete(id) {
    const { data } = await api.delete(`/api/Paciente/${id}`);
    return data;
  },

  async seed() {
    const { data } = await api.post('/api/Paciente/seed');
    return data;
  }
};
