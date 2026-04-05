import React, { useState, useEffect } from 'react';
import { especialidadService } from '@/services/especialidad';
import { useToast } from '@/contexts/ToastContext';
import Button from '@/components/ui/Button';
import Input from '@/components/ui/Input';
import { 
  AcademicCapIcon, 
  PlusIcon, 
  PencilSquareIcon, 
  TrashIcon, 
  CurrencyDollarIcon 
} from '@heroicons/react/24/outline';

const GestionEspecialidades = () => {
  const { showToast } = useToast();
  const [especialidades, setEspecialidades] = useState([]);
  const [loading, setLoading] = useState(true);
  const [showModal, setShowModal] = useState(false);
  const [editing, setEditing] = useState(null);

  const fetchEspecialidades = async () => {
    setLoading(true);
    try {
      const data = await especialidadService.getAll();
      setEspecialidades(data);
    } catch (err) {
      showToast('error', 'Error al cargar especialidades');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchEspecialidades();
  }, []);

  const handleDelete = async (id) => {
    if (!window.confirm('¿Eliminar esta especialidad? Asegúrese de que no tenga médicos asignados.')) return;
    try {
      await especialidadService.delete(id);
      showToast('success', 'Especialidad eliminada');
      fetchEspecialidades();
    } catch (err) {
      showToast('error', 'Error al eliminar: ' + (err.response?.data?.message || err.message));
    }
  };

  return (
    <div className="space-y-8 animate-fade-in">
      <div className="flex items-center justify-between">
        <h1 className="text-2xl font-black text-neutral-800 flex items-center gap-3">
          <AcademicCapIcon className="w-8 h-8 text-primary-800" />
          Especialidades Médicas
        </h1>
        <Button variant="primary" icon={PlusIcon} onClick={() => { setEditing(null); setShowModal(true); }}>
          Nueva Especialidad
        </Button>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
        {loading ? (
          [1, 2, 3].map(i => <div key={i} className="h-48 bg-neutral-100 rounded-3xl animate-pulse"></div>)
        ) : especialidades.map((esp) => (
          <div key={esp.id} className="bg-white p-8 rounded-3xl shadow-card border border-neutral-100 hover:border-primary-200 transition-all group">
            <div className="flex items-start justify-between">
              <div className="w-12 h-12 rounded-2xl bg-primary-100 text-primary-800 flex items-center justify-center">
                <AcademicCapIcon className="w-6 h-6" />
              </div>
              <div className="flex gap-2">
                <button className="p-2 text-neutral-300 hover:text-primary-800 transition-colors" title="Editar">
                  <PencilSquareIcon className="w-5 h-5" />
                </button>
                <button onClick={() => handleDelete(esp.id)} className="p-2 text-neutral-300 hover:text-error transition-colors" title="Eliminar">
                  <TrashIcon className="w-5 h-5" />
                </button>
              </div>
            </div>
            
            <div className="mt-6">
              <h3 className="text-lg font-bold text-neutral-800">{esp.nombre}</h3>
              <p className="text-xs text-neutral-500 mt-2 line-clamp-2">{esp.descripcion || 'Sin descripción detallada.'}</p>
            </div>

            <div className="mt-8 pt-6 border-t border-neutral-50 flex items-center justify-between">
              <div className="flex items-center gap-2">
                <CurrencyDollarIcon className="w-4 h-4 text-emerald-500" />
                <span className="text-sm font-black text-neutral-800">${esp.costoBase || 0} USD</span>
              </div>
              <span className="text-[10px] font-bold text-neutral-400 uppercase tracking-widest">Base Rate</span>
            </div>
          </div>
        ))}
      </div>

      {showModal && (
        <div className="fixed inset-0 z-50 flex items-center justify-center p-4 bg-primary-900/40 backdrop-blur-sm">
          <div className="bg-white w-full max-w-lg rounded-3xl p-10 space-y-8 animate-in zoom-in duration-200">
            <h3 className="text-2xl font-black text-neutral-800">{editing ? 'Actualizar' : 'Crear'} Especialidad</h3>
            <div className="space-y-6">
               <Input label="Nombre de la Especialidad" placeholder="Ej: Cardiología" />
               <Input label="Costo Base de Consulta" type="number" placeholder="0.00" icon={CurrencyDollarIcon} />
               <div className="space-y-2">
                 <label className="text-xs font-bold text-neutral-400 uppercase">Descripción</label>
                 <textarea className="w-full h-32 p-4 rounded-2xl bg-neutral-50 ring-1 ring-neutral-200 focus:ring-2 focus:ring-primary-800 outline-none transition-all text-sm font-medium" placeholder="Detalles de la especialidad..." />
               </div>
            </div>
            <div className="flex justify-end gap-3 pt-4">
              <Button variant="ghost" onClick={() => setShowModal(false)}>Descartar</Button>
              <Button variant="primary" onClick={() => setShowModal(false)}>Guardar Especialidad</Button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
};

export default GestionEspecialidades;
