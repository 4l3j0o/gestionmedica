import api from './api';

export const usuarioService = {
  async getAll() {
    const { data } = await api.get('/api/Usuario');
    return data;
  },

  async getById(id) {
    const { data } = await api.get(`/api/Usuario/${id}`);
    return data;
  },

  async create(usuarioData) {
    const { data } = await api.post('/api/Usuario', usuarioData);
    return data;
  },

  async update(id, usuarioData) {
    const { data } = await api.put(`/api/Usuario/${id}`, usuarioData);
    return data;
  },

  async delete(id) {
    const { data } = await api.delete(`/api/Usuario/${id}`);
    return data;
  },

  // Role management
  async getRoles() {
    const { data } = await api.get('/api/Rol');
    return data;
  },

  async getUsuarioRoles(usuarioId) {
    const { data } = await api.get('/api/UsuarioRol', { params: { usuarioId } });
    return data;
  },

  async assignRole(usuarioId, rolId) {
    const { data } = await api.post('/api/UsuarioRol', { usuarioId, rolId });
    return data;
  },

  async removeRole(id) {
    const { data } = await api.delete(`/api/UsuarioRol/${id}`);
    return data;
  }
};
