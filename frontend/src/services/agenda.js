import api from './api';

export const agendaService = {
  async getAll(params = {}) {
    // GET /api/Consulta with filters (fecha, estado, pacienteId, limit, sort)
    const { data } = await api.get('/api/Consulta', { params });
    return data;
  },

  async getById(id) {
    const { data } = await api.get(`/api/Consulta/${id}`);
    return data;
  },

  async getByMedico(medicoId, params = {}) {
    // Step 3.1: GET /api/Consulta/medico/{medicoId}
    const { data } = await api.get(`/api/Consulta/medico/${medicoId}`, { params });
    return data;
  },

  async create(appointmentData) {
    // Step 10: POST /api/Consulta
    const { data } = await api.post('/api/Consulta', appointmentData);
    return data;
  },

  async update(id, appointmentData) {
    // Step 10: PUT /api/Consulta/{id} - Change time, doctor, or status
    const { data } = await api.put(`/api/Consulta/${id}`, appointmentData);
    return data;
  },

  async cancel(id) {
    // Specific cancel method for turn release
    return this.update(id, { estado: 'Cancelada' });
  },

  async getWhatsAppAlerts() {
    // Step 6.4: Retrieving pending mockup alerts
    const { data } = await api.get('/api/Notification/pendientes');
    return data;
  },

  async markAlertAsAtended(id) {
    // PUT /api/Notification/{id}/atendida
    const { data } = await api.put(`/api/Notification/${id}/atendida`);
    return data;
  },

  async simulateWhatsAppAlert(telefono, mensaje) {
    // Step 6.4: POST /api/Notification/whatsapp
    const { data } = await api.post('/api/Notification/whatsapp', { telefono, mensaje });
    return data;
  }
};
