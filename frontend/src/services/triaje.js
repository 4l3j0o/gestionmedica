import api from './api';

export const triajeService = {
  async getAll(params = {}) {
    // GET /api/Triaje with optional filters
    const { data } = await api.get('/api/Triaje', { params });
    return data;
  },

  async getById(id) {
    const { data } = await api.get(`/api/Triaje/${id}`);
    return data;
  },

  async getByPaciente(pacienteId, params = {}) {
    // GET /api/Triaje?pacienteId={id} (Historial)
    const { data } = await api.get('/api/Triaje', { params: { ...params, pacienteId } });
    return data;
  },

  async create(triajeData) {
    // Step 11: POST /api/Triaje (Solo POST, nunca PUT)
    const { data } = await api.post('/api/Triaje', triajeData);
    return data;
  }
};
