import api from './api';

export const consultaService = {
  async getAll(params = {}) {
    // GET /api/AtencionMedica (or Consulta depending on mapping)
    const { data } = await api.get('/api/Consulta', { params });
    return data;
  },

  async getById(id) {
    const { data } = await api.get(`/api/Consulta/${id}`);
    return data;
  },

  async getByMedico(medicoId, params = {}) {
    // Step 3.1: Doctor exclusively sees their appointments
    const { data } = await api.get(`/api/Consulta/medico/${medicoId}`, { params });
    return data;
  },

  async create(consultaData) {
    // Step 12: POST /api/Consulta (SOAP)
    const { data } = await api.post('/api/Consulta', consultaData);
    return data;
  },

  async update(id, consultaData) {
    // Rule: Limited update (only "Fe de erratas" or derivation)
    // Step 12.9: PUT /api/Consulta/{id}
    const { data } = await api.put(`/api/Consulta/${id}`, consultaData);
    return data;
  },

  async uploadImages(consultaId, formData) {
    // Step 12.5: POST /api/Consulta/{id}/imagenes
    const { data } = await api.post(`/api/AtencionMedica/${consultaId}/imagenes`, formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
    return data;
  },

  // Diagnosis Flow (Step 12.6/12.7)
  async saveDiagnosis(diagnosticoData) {
    const { data } = await api.post('/api/Diagnostico', diagnosticoData);
    return data;
  },

  async linkDiagnosis(consultaId, diagnosticoId) {
    const { data } = await api.post('/api/DiagnosticoAtencion', { consultaId, diagnosticoId });
    return data;
  },

  // Recipe Flow (Step 12.8)
  async createRecipe(recipeData) {
    const { data } = await api.post('/api/Receta', recipeData);
    return data;
  },

  async addRecipeDetail(detailData) {
    const { data } = await api.post('/api/DetalleReceta', detailData);
    return data;
  }
};
