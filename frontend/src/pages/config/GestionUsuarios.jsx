import React, { useState, useEffect } from 'react';
import { usuarioService } from '@/services/usuario';
import { useToast } from '@/contexts/ToastContext';
import Button from '@/components/ui/Button';
import Input from '@/components/ui/Input';
import { 
  UsersIcon, 
  UserPlusIcon, 
  PencilSquareIcon, 
  TrashIcon,
  ShieldCheckIcon
} from '@heroicons/react/24/outline';

const GestionUsuarios = () => {
  const { showToast } = useToast();
  const [usuarios, setUsuarios] = useState([]);
  const [roles, setRoles] = useState([]);
  const [loading, setLoading] = useState(true);
  const [showModal, setShowModal] = useState(false);
  const [editingUser, setEditingUser] = useState(null);

  const fetchUsuarios = async () => {
    setLoading(true);
    try {
      const [u, r] = await Promise.all([
        usuarioService.getAll(),
        usuarioService.getRoles()
      ]);
      setUsuarios(u);
      setRoles(r);
    } catch (err) {
      showToast('error', 'Error al cargar usuarios');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchUsuarios();
  }, []);

  const handleDelete = async (id) => {
    if (!window.confirm('¿Eliminar este usuario definitivamente?')) return;
    try {
      await usuarioService.delete(id);
      showToast('success', 'Usuario eliminado');
      fetchUsuarios();
    } catch (err) {
      showToast('error', 'Fallo al eliminar');
    }
  };

  return (
    <div className="space-y-8 animate-fade-in">
      <div className="flex items-center justify-between">
        <h1 className="text-2xl font-black text-neutral-800 flex items-center gap-3">
          <UsersIcon className="w-8 h-8 text-primary-800" />
          Gestión de Usuarios y Accesos
        </h1>
        <Button variant="primary" icon={UserPlusIcon} onClick={() => { setEditingUser(null); setShowModal(true); }}>
          Nuevo Usuario
        </Button>
      </div>

      <div className="bg-white rounded-2xl shadow-card border border-neutral-100 overflow-hidden">
        <table className="w-full text-left text-sm">
          <thead>
            <tr className="bg-neutral-50 text-neutral-400 font-bold uppercase text-[10px] tracking-widest border-b border-neutral-100">
              <th className="px-8 py-4">Usuario / Nombre</th>
              <th className="px-8 py-4">Rol Principal</th>
              <th className="px-8 py-4">Estado</th>
              <th className="px-8 py-4 text-right">Acciones</th>
            </tr>
          </thead>
          <tbody className="divide-y divide-neutral-50">
            {usuarios.map((u) => (
              <tr key={u.id} className="hover:bg-neutral-50/50 transition-colors">
                <td className="px-8 py-6">
                  <div className="flex items-center gap-3">
                    <div className="w-10 h-10 rounded-full bg-primary-100 text-primary-800 flex items-center justify-center font-bold">
                      {u.nombre?.[0]}
                    </div>
                    <div>
                      <p className="font-bold text-neutral-800">{u.username}</p>
                      <p className="text-xs text-neutral-400">{u.nombre}</p>
                    </div>
                  </div>
                </td>
                <td className="px-8 py-6">
                  <span className="px-3 py-1 rounded-full bg-primary-50 text-primary-700 text-[10px] font-bold uppercase">
                    {u.rol || 'Sin Rol'}
                  </span>
                </td>
                <td className="px-8 py-6">
                  <div className="flex items-center gap-2 text-success">
                    <div className="w-2 h-2 rounded-full bg-current"></div>
                    <span className="text-xs font-bold uppercase">Activo</span>
                  </div>
                </td>
                <td className="px-8 py-6 text-right space-x-2">
                  <button className="p-2 text-neutral-400 hover:text-primary-800 transition-colors" title="Editar">
                    <PencilSquareIcon className="w-5 h-5" />
                  </button>
                  <button onClick={() => handleDelete(u.id)} className="p-2 text-neutral-400 hover:text-error transition-colors" title="Eliminar">
                    <TrashIcon className="w-5 h-5" />
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      {/* Modal Mockup - Simplified for context */}
      {showModal && (
        <div className="fixed inset-0 z-50 flex items-center justify-center p-4 bg-primary-900/40 backdrop-blur-sm">
           <div className="bg-white w-full max-w-lg rounded-3xl shadow-2xl p-8 space-y-6">
              <h3 className="text-xl font-bold text-neutral-800">{editingUser ? 'Editar' : 'Nuevo'} Usuario</h3>
              <div className="space-y-4">
                 <Input label="Username" placeholder="jdoe" />
                 <Input label="Nombre Completo" placeholder="John Doe" />
                 <div className="grid grid-cols-2 gap-4">
                    <Input label="Password" type="password" />
                    <div className="space-y-2">
                      <label className="text-xs font-bold text-neutral-400 uppercase">Rol</label>
                      <select className="w-full h-12 px-4 rounded-xl border-none ring-1 ring-neutral-200 text-sm font-bold">
                        {roles.map(r => <option key={r.id} value={r.id}>{r.nombre}</option>)}
                      </select>
                    </div>
                 </div>
              </div>
              <div className="flex justify-end gap-3 pt-4">
                <Button variant="ghost" onClick={() => setShowModal(false)}>Cancelar</Button>
                <Button variant="primary" icon={ShieldCheckIcon} onClick={() => setShowModal(false)}>Guardar Cambios</Button>
              </div>
           </div>
        </div>
      )}
    </div>
  );
};

export default GestionUsuarios;
