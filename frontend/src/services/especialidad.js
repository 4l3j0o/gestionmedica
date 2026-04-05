import api from './api';

export const especialidadService = {
  async getAll() {
    const { data } = await api.get('/api/Especialidad');
    return data;
  },

  async getById(id) {
    const { data } = await api.get(`/api/Especialidad/${id}`);
    return data;
  },

  async create(especialidadData) {
    const { data } = await api.post('/api/Especialidad', especialidadData);
    return data;
  },

  async update(id, especialidadData) {
    const { data } = await api.put(`/api/Especialidad/${id}`, especialidadData);
    return data;
  },

  async delete(id) {
    const { data } = await api.delete(`/api/Especialidad/${id}`);
    return data;
  }
};
