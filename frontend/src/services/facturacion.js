import api from './api';

export const facturacionService = {
  async getAll(params = {}) {
    // GET /api/Factura
    const { data } = await api.get('/api/Factura', { params });
    return data;
  },

  async getById(id) {
    const { data } = await api.get(`/api/Factura/${id}`);
    return data;
  },

  async create(facturaData) {
    // Step 14: POST /api/Factura
    const { data } = await api.post('/api/Factura', facturaData);
    return data;
  },

  async getIngresosHoy() {
    // Step 1.1 Dashboard: GET /api/Factura (fecha=hoy)
    const hoy = new Date().toISOString().split('T')[0];
    const { data } = await api.get('/api/Factura', { params: { fecha: hoy } });
    // Suma en frontend
    return data.reduce((acc, f) => acc + (f.total || 0), 0);
  },

  async getResumenMensual(year) {
    // Dashboard: GET /api/Factura/resumen/{year}
    const { data } = await api.get(`/api/Factura/resumen/${year}`);
    return data;
  },

  async getByDateRange(fechaInicio, fechaFin) {
    // GET /api/Factura?fechaInicio=...&fechaFin=...
    const { data } = await api.get('/api/Factura', { params: { fechaInicio, fechaFin } });
    return data;
  },

  async applyDiscount(id, discountData) {
    // Rule: Director only (Step 14.3)
    // PUT /api/Factura/{id}/descuento
    const { data } = await api.put(`/api/Factura/${id}/descuento`, discountData);
    return data;
  }
};
