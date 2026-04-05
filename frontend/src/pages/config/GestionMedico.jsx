import React, { useState, useEffect } from 'react';
import { personalMedicoService } from '@/services/personalMedico';
import { usuarioService } from '@/services/usuario';
import { useToast } from '@/contexts/ToastContext';
import Button from '@/components/ui/Button';
import Input from '@/components/ui/Input';
import { 
  BuildingOfficeIcon, 
  UserPlusIcon, 
  AcademicCapIcon, 
  IdentificationIcon,
  TrashIcon
} from '@heroicons/react/24/outline';

const GestionMedico = () => {
  const { showToast } = useToast();
  const [medicos, setMedicos] = useState([]);
  const [usuarios, setUsuarios] = useState([]);
  const [loading, setLoading] = useState(true);
  const [showModal, setShowModal] = useState(false);

  const fetchData = async () => {
    setLoading(true);
    try {
      const [m, u] = await Promise.all([
        personalMedicoService.getAll(),
        usuarioService.getAll()
      ]);
      setMedicos(m);
      setUsuarios(u.filter(usr => !m.some(med => med.usuarioId === usr.id))); // Only users without medical profile
    } catch (err) {
      showToast('error', 'Error al cargar personal médico');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchData();
  }, []);

  return (
    <div className="space-y-8 animate-fade-in">
      <div className="flex items-center justify-between">
        <h1 className="text-2xl font-black text-neutral-800 flex items-center gap-3">
          <BuildingOfficeIcon className="w-8 h-8 text-primary-800" />
          Personal Médico y Staff
        </h1>
        <Button variant="primary" icon={UserPlusIcon} onClick={() => setShowModal(true)}>
          Vincular Médico
        </Button>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 gap-8">
        {loading ? (
          [1, 2].map(i => <div key={i} className="h-64 bg-neutral-100 rounded-3xl animate-pulse"></div>)
        ) : medicos.map((m) => (
          <div key={m.id} className="bg-white p-10 rounded-3xl shadow-card border border-neutral-100 flex items-start gap-8 group">
            <div className="w-20 h-20 rounded-2xl bg-primary-100 text-primary-800 flex items-center justify-center font-black text-2xl shrink-0 uppercase tracking-tighter">
              Dr
            </div>
            <div className="flex-1 space-y-4">
              <div>
                <h3 className="text-xl font-bold text-neutral-800">{m.persona?.nombre} {m.persona?.apellido}</h3>
                <p className="text-xs text-neutral-400 font-bold uppercase mt-1 tracking-widest">{m.numeroLicencia || 'LICENCIA PENDIENTE'}</p>
              </div>
              
              <div className="flex flex-wrap gap-2">
                {m.especialidades?.length > 0 ? m.especialidades.map(e => (
                  <span key={e.id} className="px-3 py-1 bg-primary-50 text-primary-700 text-[10px] font-bold rounded-lg uppercase tracking-tight">
                    {e.nombre}
                  </span>
                )) : (
                  <span className="text-[10px] text-neutral-400 font-bold uppercase">Sin especialidades asignadas</span>
                )}
              </div>

              <div className="flex items-center gap-4 pt-4 border-t border-neutral-50 mt-4">
                <button className="text-[10px] font-black text-primary-800 uppercase hover:underline">Gestionar Especialidades</button>
                <button className="text-[10px] font-black text-error uppercase hover:underline ml-auto">Dar de baja</button>
              </div>
            </div>
          </div>
        ))}
      </div>

      {showModal && (
        <div className="fixed inset-0 z-50 flex items-center justify-center p-4 bg-primary-900/40 backdrop-blur-sm">
           <div className="bg-white w-full max-w-lg rounded-3xl p-10 space-y-8 animate-in slide-in-from-bottom duration-300">
              <h3 className="text-2xl font-black text-neutral-800 flex items-center gap-3">
                <IdentificationIcon className="w-8 h-8 text-primary-800" />
                Vincular Personal Médico
              </h3>
              <p className="text-sm text-neutral-500">Seleccione un usuario activo para otorgarle el perfil clínico.</p>
              
              <div className="space-y-6">
                 <div className="space-y-2">
                    <label className="text-xs font-bold text-neutral-400 uppercase">Seleccionar Usuario</label>
                    <select className="w-full h-12 px-5 bg-neutral-50 rounded-xl border-none ring-1 ring-neutral-200 text-sm font-bold">
                       <option>Seleccione un usuario...</option>
                       {usuarios.map(u => <option key={u.id} value={u.id}>{u.nombre} (@{u.username})</option>)}
                    </select>
                 </div>
                 <Input label="Número de Matrícula / Licencia" placeholder="MPH-12345" />
                 <div className="space-y-2">
                    <label className="text-xs font-bold text-neutral-400 uppercase">Especialidad Inicial</label>
                    <select className="w-full h-12 px-5 bg-neutral-50 rounded-xl border-none ring-1 ring-neutral-200 text-sm font-bold">
                       <option>Seleccione especialidad...</option>
                    </select>
                 </div>
              </div>

              <div className="flex justify-end gap-3 pt-4">
                <Button variant="ghost" onClick={() => setShowModal(false)}>Cancelar</Button>
                <Button variant="primary" onClick={() => setShowModal(false)}>Confirmar Alta Médica</Button>
              </div>
           </div>
        </div>
      )}
    </div>
  );
};

export default GestionMedico;
