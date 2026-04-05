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
  CurrencyDollarIcon,
  ClockIcon
} from '@heroicons/react/24/outline';

const GestionEspecialidades = () => {
  const { showToast } = useToast();
  const [especialidades, setEspecialidades] = useState([]);
  const [loading, setLoading] = useState(true);
  const [showModal, setShowModal] = useState(false);
  const [editing, setEditing] = useState(null);
  
  // Form State
  const [formData, setFormData] = useState({
    nombre: '',
    tarifaBase: 150,
    duracionCita: 15,
    descripcion: ''
  });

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

  const handleEdit = (esp) => {
    setEditing(esp);
    setFormData({
      nombre: esp.nombre,
      tarifaBase: esp.tarifaBase || 0,
      duracionCita: esp.duracionCita || 15,
      descripcion: esp.descripcion || ''
    });
    setShowModal(true);
  };

  const handleSave = async () => {
    if (!formData.nombre.trim()) return showToast('error', 'El nombre es obligatorio');
    
    try {
      const payload = {
        ...formData,
        tarifaBase: Number(formData.tarifaBase),
        duracionCita: Number(formData.duracionCita)
      };

      if (editing) {
        await especialidadService.update(editing.id, payload);
        showToast('success', 'Especialidad actualizada');
      } else {
        await especialidadService.create(payload);
        showToast('success', 'Especialidad creada');
      }
      setShowModal(false);
      fetchEspecialidades();
    } catch (err) {
      showToast('error', 'Error al guardar: ' + (err.response?.data || err.message));
    }
  };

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
        <div>
            <h1 className="text-2xl font-black text-neutral-800 flex items-center gap-3 tracking-tight">
                <AcademicCapIcon className="w-8 h-8 text-primary-800" />
                Catálogo de Especialidades
            </h1>
            <p className="text-neutral-500 text-sm font-medium mt-1">Configuración de servicios y tarifas base del sistema</p>
        </div>
        <Button variant="primary" icon={PlusIcon} onClick={() => { 
            setEditing(null); 
            setFormData({ nombre: '', tarifaBase: 150, duracionCita: 15, descripcion: '' });
            setShowModal(true); 
        }}>
          Nueva Especialidad
        </Button>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
        {loading ? (
          [1, 2, 3].map(i => <div key={i} className="h-48 bg-neutral-100 rounded-3xl animate-pulse"></div>)
        ) : especialidades.map((esp) => (
          <div key={esp.id} className="bg-white p-8 rounded-3xl shadow-premium border border-neutral-100 hover:border-primary-200 transition-all group relative overflow-hidden">
            <div className="absolute top-0 right-0 w-24 h-24 bg-primary-50 rounded-bl-full -mr-8 -mt-8 opacity-50 group-hover:bg-primary-100 transition-colors"></div>
            
            <div className="flex items-start justify-between relative">
              <div className="w-12 h-12 rounded-2xl bg-primary-100 text-primary-800 flex items-center justify-center">
                <AcademicCapIcon className="w-6 h-6" />
              </div>
              <div className="flex gap-1">
                <button onClick={() => handleEdit(esp)} className="p-2 text-neutral-300 hover:text-primary-800 transition-colors" title="Editar">
                  <PencilSquareIcon className="w-5 h-5" />
                </button>
                <button onClick={() => handleDelete(esp.id)} className="p-2 text-neutral-300 hover:text-error transition-colors" title="Eliminar">
                  <TrashIcon className="w-5 h-5" />
                </button>
              </div>
            </div>
            
            <div className="mt-6">
              <h3 className="text-lg font-black text-neutral-800 tracking-tight">{esp.nombre}</h3>
              <p className="text-xs text-neutral-500 mt-2 line-clamp-2 h-8">{esp.descripcion || 'Sin descripción detallada.'}</p>
            </div>

            <div className="mt-8 grid grid-cols-2 gap-4 pt-6 border-t border-neutral-50">
              <div className="space-y-1">
                <p className="text-[10px] font-black text-neutral-400 uppercase tracking-widest leading-none">Tarifa Base</p>
                <div className="flex items-center gap-1.5 mt-1">
                    <CurrencyDollarIcon className="w-4 h-4 text-emerald-500" />
                    <span className="text-sm font-black text-neutral-800">${esp.tarifaBase?.toLocaleString()}</span>
                </div>
              </div>
              <div className="space-y-1">
                <p className="text-[10px] font-black text-neutral-400 uppercase tracking-widest leading-none">Duración</p>
                <div className="flex items-center gap-1.5 mt-1">
                    <ClockIcon className="w-4 h-4 text-primary-500" />
                    <span className="text-sm font-black text-neutral-800">{esp.duracionCita || 15} min</span>
                </div>
              </div>
            </div>
          </div>
        ))}
      </div>

      {showModal && (
        <div className="fixed inset-0 z-50 flex items-center justify-center p-4 bg-primary-900/60 backdrop-blur-md animate-fade-in">
          <div className="bg-white w-full max-w-xl rounded-[2.5rem] p-10 shadow-2xl relative animate-in zoom-in duration-200">
            <h3 className="text-2xl font-black text-neutral-800 tracking-tight mb-8">
                {editing ? 'Actualizar' : 'Crear'} Especialidad
            </h3>
            
            <div className="space-y-6">
               <Input 
                 label="Nombre de la Especialidad" 
                 placeholder="Ej: Cardiología" 
                 value={formData.nombre}
                 onChange={(e) => setFormData({...formData, nombre: e.target.value})}
               />
               
               <div className="grid grid-cols-2 gap-6">
                 <Input 
                   label="Monto Tarifa ($)" 
                   type="number" 
                   placeholder="0.00" 
                   icon={CurrencyDollarIcon} 
                   value={formData.tarifaBase}
                   onChange={(e) => setFormData({...formData, tarifaBase: e.target.value})}
                 />
                 <Input 
                   label="Minutos p/ Cita" 
                   type="number" 
                   placeholder="15" 
                   icon={ClockIcon} 
                   value={formData.duracionCita}
                   onChange={(e) => setFormData({...formData, duracionCita: e.target.value})}
                 />
               </div>

               <div className="space-y-2">
                 <label className="text-[10px] font-black text-neutral-400 uppercase tracking-widest">Resumen / Descripción</label>
                 <textarea 
                   className="w-full h-32 p-5 rounded-3xl bg-neutral-50 ring-1 ring-neutral-200 focus:ring-[3px] focus:ring-primary-800/10 focus:bg-white outline-none transition-all text-sm font-medium" 
                   placeholder="Escriba los detalles o requisitos de esta especialidad..." 
                   value={formData.descripcion}
                   onChange={(e) => setFormData({...formData, descripcion: e.target.value})}
                 />
               </div>
            </div>

            <div className="flex justify-end gap-3 mt-10">
              <Button variant="ghost" onClick={() => setShowModal(false)}>Cancelar</Button>
              <Button variant="primary" onClick={handleSave}>Guardar Cambios</Button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
};

export default GestionEspecialidades;
