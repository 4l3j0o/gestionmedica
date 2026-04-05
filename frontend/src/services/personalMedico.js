import api from './api';

export const personalMedicoService = {
  async getAll() {
    const { data } = await api.get('/api/PersonalMedico');
    return data;
  },

  async getById(id) {
    const { data } = await api.get(`/api/PersonalMedico/${id}`);
    return data;
  },

  async create(medicoData) {
    const { data } = await api.post('/api/PersonalMedico', medicoData);
    return data;
  },

  async update(id, medicoData) {
    const { data } = await api.put(`/api/PersonalMedico/${id}`, medicoData);
    return data;
  },

  async delete(id) {
    const { data } = await api.delete(`/api/PersonalMedico/${id}`);
    return data;
  },

  // Specialties
  async getMedicoEspecialidades(medicoId) {
    const { data } = await api.get('/api/MedicoEspecialidad', { params: { medicoId } });
    return data;
  },

  async assignEspecialidad(medicoId, especialidadId) {
    const { data } = await api.post('/api/MedicoEspecialidad', { medicoId, especialidadId });
    return data;
  }
};
