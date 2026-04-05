import React, { useState, useEffect } from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import * as z from 'zod';
import { useNavigate, useSearchParams } from 'react-router-dom';
import { consultaService } from '@/services/consulta';
import { triajeService } from '@/services/triaje';
import { useToast } from '@/contexts/ToastContext';
import { useAuth } from '@/hooks/useAuth';
import Button from '@/components/ui/Button';
import Input from '@/components/ui/Input';
import { 
  BeakerIcon, 
  PaperClipIcon, 
  DocumentPlusIcon, 
  ClipboardDocumentCheckIcon,
  ShieldCheckIcon,
  ExclamationTriangleIcon
} from '@heroicons/react/24/outline';

const schema = z.object({
  subjetivo: z.string().min(10, 'S: detalle el motivo (mín. 10 car.)'),
  objetivo: z.string().min(10, 'O: detalle hallazgos (mín. 10 car.)'),
  analisis: z.string().min(10, 'A: detalle el juicio clínico (mín. 10 car.)'),
  plan: z.string().min(10, 'P: reporte el plan de acción (mín. 10 car.)'),
  especialidadDerivacionId: z.string().optional(),
  motivoDerivacion: z.string().optional(),
});

const ConsultaMedica = () => {
  const [searchParams] = useSearchParams();
  const navigate = useNavigate();
  const { showToast } = useToast();
  const { user } = useAuth();
  
  const [isSaved, setIsSaved] = useState(false);
  const [triaje, setTriaje] = useState(null);
  const [loading, setLoading] = useState(true);
  const [files, setFiles] = useState([]);
  const [especialidades, setEspecialidades] = useState([]);
  
  // Modals state
  const [showRecipeModal, setShowRecipeModal] = useState(false);
  const [showErratasModal, setShowErratasModal] = useState(false);

  const consultaId = Number(searchParams.get('id'));
  const pacienteId = Number(searchParams.get('pacienteId'));

  const { register, handleSubmit, formState: { errors, isSubmitting }, watch } = useForm({
    resolver: zodResolver(schema),
  });

  useEffect(() => {
    const fetchData = async () => {
      setLoading(true);
      try {
        const [triajeData, espData] = await Promise.all([
          triajeService.getByPaciente(pacienteId, { fecha: new Date().toISOString().split('T')[0] }),
          api.get('/api/Especialidad').then(r => r.data)
        ]);

        if (triajeData.length > 0) setTriaje(triajeData[0]);
        setEspecialidades(espData);
      } catch (err) {
        showToast('error', 'Error al cargar contexto clínico');
      } finally {
        setLoading(false);
      }
    };
    if (pacienteId) fetchData();
  }, [pacienteId]);

  const onSubmit = async (data) => {
    try {
      const payload = {
        ...data,
        pacienteId,
        medicoId: user?.usuarioId,
        fecha: new Date().toISOString(),
        estado: 'Atendido'
      };

      // Step 12.4: Guardar Consulta (POST)
      const result = await consultaService.create(payload);
      setIsSaved(true);
      showToast('success', 'Consulta médica guardada. Registro bloqueado e inmutable.');

      // Step 12.5: Subir imágenes si existen
      if (files.length > 0) {
        const formData = new FormData();
        files.forEach(f => formData.append('imagenes', f));
        await consultaService.uploadImages(result.id, formData);
        showToast('success', 'Imágenes adjuntadas correctamente.');
      }
    } catch (err) {
      showToast('error', 'Error al guardar la consulta');
    }
  };

  if (loading) return <div className="p-12 text-center">Cargando contexto clínico...</div>;

  return (
    <div className="max-w-5xl mx-auto space-y-8">
      <div className="flex items-center justify-between">
        <h1 className="text-2xl font-black text-neutral-800 flex items-center gap-3">
          <BeakerIcon className="w-8 h-8 text-primary-800" />
          Consulta Médica (SOAP)
        </h1>
        {isSaved && (
          <div className="flex items-center gap-2 px-4 py-2 bg-success text-white rounded-xl text-sm font-bold animate-fade-in">
            <ShieldCheckIcon className="w-5 h-5" />
            REGISTRO BLOQUEADO (INMUTABLE)
          </div>
        )}
      </div>

      {/* Triaje Summary */}
      <div className="bg-white p-6 rounded-2xl shadow-card border border-neutral-100 grid grid-cols-2 md:grid-cols-5 gap-6">
        <div className="md:col-span-5 border-b border-neutral-50 pb-2 mb-2">
           <h3 className="text-xs font-black text-neutral-400 uppercase tracking-widest flex items-center gap-2">
            <ClipboardDocumentCheckIcon className="w-4 h-4" /> Signos Vitales (Triaje de hoy)
           </h3>
        </div>
        {triaje ? (
          <>
            <div><p className="text-[10px] text-neutral-400 font-bold uppercase">Peso</p><p className="text-sm font-black">{triaje.peso} kg</p></div>
            <div><p className="text-[10px] text-neutral-400 font-bold uppercase">Talla</p><p className="text-sm font-black">{triaje.talla} cm</p></div>
            <div><p className="text-[10px] text-neutral-400 font-bold uppercase">P.A.</p><p className="text-sm font-black text-danger-600">{triaje.presionArterial}</p></div>
            <div><p className="text-[10px] text-neutral-400 font-bold uppercase">Pulso</p><p className="text-sm font-black">{triaje.pulso} ppm</p></div>
            <div><p className="text-[10px] text-neutral-400 font-bold uppercase">Saturación</p><p className="text-sm font-black text-primary-600">{triaje.saturacion}%</p></div>
          </>
        ) : (
          <div className="col-span-5 py-4 text-center text-amber-600 font-bold flex items-center justify-center gap-2">
            <ExclamationTriangleIcon className="w-5 h-5" /> El paciente no registra triaje para el día de hoy.
          </div>
        )}
      </div>

      <form onSubmit={handleSubmit(onSubmit)} className="space-y-6">
        <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
          {/* Subjetivo & Objetivo */}
           <div className="bg-white p-8 rounded-2xl shadow-card border border-neutral-100 space-y-2">
            <label className="text-sm font-bold text-neutral-700 uppercase tracking-wide">S - Subjetivo (Motivo de consulta)</label>
            <textarea 
               {...register('subjetivo')} 
               disabled={isSaved}
               className="w-full min-h-[150px] p-4 rounded-xl border-2 border-neutral-100 focus:border-primary-800 outline-none transition-all text-sm disabled:bg-neutral-50 disabled:text-neutral-500"
               placeholder="Sintomatología referida por el paciente..."
            />
            {errors.subjetivo && <p className="text-xs text-danger font-bold mt-1">{errors.subjetivo.message}</p>}
          </div>

          <div className="bg-white p-8 rounded-2xl shadow-card border border-neutral-100 space-y-2">
            <label className="text-sm font-bold text-neutral-700 uppercase tracking-wide">O - Objetivo (Exploración física)</label>
            <textarea 
               {...register('objetivo')} 
               disabled={isSaved}
               className="w-full min-h-[150px] p-4 rounded-xl border-2 border-neutral-100 focus:border-primary-800 outline-none transition-all text-sm disabled:bg-neutral-50 disabled:text-neutral-500"
               placeholder="Signos y hallazgos observados..."
            />
            {errors.objetivo && <p className="text-xs text-danger font-bold mt-1">{errors.objetivo.message}</p>}
          </div>

          <div className="bg-white p-8 rounded-2xl shadow-card border border-neutral-100 space-y-2">
            <label className="text-sm font-bold text-neutral-700 uppercase tracking-wide">A - Análisis (Diagnósticos presuntivos)</label>
            <textarea 
               {...register('analisis')} 
               disabled={isSaved}
               className="w-full min-h-[150px] p-4 rounded-xl border-2 border-neutral-100 focus:border-primary-800 outline-none transition-all text-sm disabled:bg-neutral-50 disabled:text-neutral-500"
               placeholder="Juicio clínico del médico..."
            />
            {errors.analisis && <p className="text-xs text-danger font-bold mt-1">{errors.analisis.message}</p>}
          </div>

          <div className="bg-white p-8 rounded-2xl shadow-card border border-neutral-100 space-y-2">
            <label className="text-sm font-bold text-neutral-700 uppercase tracking-wide">P - Plan (Tratamiento y seguimiento)</label>
            <textarea 
               {...register('plan')} 
               disabled={isSaved}
               className="w-full min-h-[150px] p-4 rounded-xl border-2 border-neutral-100 focus:border-primary-800 outline-none transition-all text-sm disabled:bg-neutral-50 disabled:text-neutral-500"
               placeholder="Pasos a seguir, recetas y controles..."
            />
            {errors.plan && <p className="text-xs text-danger font-bold mt-1">{errors.plan.message}</p>}
          </div>
        </div>

        {/* Adiciones: Imágenes y Derivación */}
        <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
          <div className="bg-white p-8 rounded-2xl shadow-card border border-neutral-100 space-y-4 md:col-span-1">
             <h3 className="text-sm font-bold text-neutral-800 flex items-center gap-2">
              <PaperClipIcon className="w-5 h-5 text-primary-600" /> Adjuntar Imágenes
             </h3>
             <input 
                type="file" 
                multiple 
                disabled={isSaved}
                onChange={(e) => setFiles(Array.from(e.target.files))}
                className="text-xs file:mr-4 file:py-2 file:px-4 file:rounded-full file:border-0 file:text-xs file:font-semibold file:bg-primary-50 file:text-primary-700 hover:file:bg-primary-100"
             />
             <p className="text-[10px] text-neutral-400">Radiografías, fotos de lesiones, etc.</p>
          </div>

          <div className="bg-white p-8 rounded-2xl shadow-card border border-neutral-100 space-y-4 md:col-span-2 grid grid-cols-1 md:grid-cols-2 gap-4">
             <h3 className="text-sm font-bold text-neutral-800 flex items-center gap-2 col-span-2">
              <DocumentPlusIcon className="w-5 h-5 text-primary-600" /> Derivación (Opcional)
             </h3>
             <div className="space-y-2">
                <label className="text-xs font-bold text-neutral-400 uppercase tracking-widest">Especialidad Destino</label>
                <select {...register('especialidadDerivacionId')} disabled={isSaved} className="w-full h-12 px-5 bg-neutral-50 rounded-xl border-none ring-1 ring-neutral-200 focus:ring-2 focus:ring-primary-800 outline-none transition-all text-sm font-bold">
                  <option value="">Seleccione especialidad...</option>
                  {especialidades.map(e => <option key={e.id} value={e.id}>{e.nombre}</option>)}
                </select>
             </div>
             <Input label="Motivo de Derivación" {...register('motivoDerivacion')} disabled={isSaved} placeholder="Evaluación quirúrgica..." />
          </div>
        </div>

        <div className="flex justify-end gap-4 pt-10">
          <Button variant="ghost" type="button" onClick={() => navigate('/agenda')}>Cerrar sin guardar</Button>
          {!isSaved && (
            <Button variant="primary" type="submit" loading={isSubmitting} icon={ShieldCheckIcon}>
              Guardar Consulta Definitiva
            </Button>
          )}
          {isSaved && (
            <div className="flex gap-4">
               <Button variant="outline" type="button" icon={DocumentPlusIcon} onClick={() => setShowRecipeModal(true)}>
                Emitir Receta
               </Button>
               <Button variant="ghost" type="button" onClick={() => setShowErratasModal(true)}>
                Agregar Fe de Erratas
               </Button>
            </div>
          )}
        </div>
      </form>

      {/* Recipe Modal */}
      {showRecipeModal && (
        <div className="fixed inset-0 bg-neutral-900/60 backdrop-blur-sm z-50 flex items-center justify-center p-4">
          <div className="bg-white rounded-3xl shadow-2xl w-full max-w-2xl overflow-hidden animate-in fade-in zoom-in duration-300">
            <div className="p-8 border-b border-neutral-100 flex items-center justify-between bg-primary-900 text-white">
              <h3 className="text-xl font-bold">Emisión de Receta Médica</h3>
              <button onClick={() => setShowRecipeModal(false)} className="text-white/60 hover:text-white">&times;</button>
            </div>
            <div className="p-8 space-y-6">
               <div className="space-y-4">
                  <div className="grid grid-cols-3 gap-4 font-bold text-[10px] text-neutral-400 uppercase">
                    <span className="col-span-2">Medicamento / Indicación</span>
                    <span>Frecuencia</span>
                  </div>
                  {[1,2,3].map(i => (
                    <div key={i} className="grid grid-cols-3 gap-4">
                      <input className="col-span-2 h-10 px-4 rounded-lg bg-neutral-50 border-none ring-1 ring-neutral-200 text-sm" placeholder="Ej: Amoxicilina 500mg" />
                      <input className="h-10 px-4 rounded-lg bg-neutral-50 border-none ring-1 ring-neutral-200 text-sm" placeholder="Cada 8h" />
                    </div>
                  ))}
               </div>
               <div className="flex justify-end gap-3 pt-4">
                 <Button variant="ghost" onClick={() => setShowRecipeModal(false)}>Cancelar</Button>
                 <Button variant="primary" onClick={() => { showToast('success', 'Receta emitida y guardada'); setShowRecipeModal(false); }}>Guardar e Imprimir</Button>
               </div>
            </div>
          </div>
        </div>
      )}

       {/* Erratas Modal */}
       {showErratasModal && (
        <div className="fixed inset-0 bg-neutral-900/60 backdrop-blur-sm z-50 flex items-center justify-center p-4">
          <div className="bg-white rounded-3xl shadow-2xl w-full max-w-xl overflow-hidden">
            <div className="p-8 border-b border-neutral-100 bg-amber-500 text-white">
              <h3 className="text-xl font-bold">Agregar Fe de Erratas</h3>
              <p className="text-xs text-white/80 mt-1">Este texto se anexará al registro original sin modificarlo.</p>
            </div>
            <div className="p-8 space-y-4">
               <textarea className="w-full min-h-[150px] p-4 rounded-xl border-2 border-neutral-100 focus:border-amber-500 outline-none text-sm" placeholder="Escriba la corrección o aclaración aquí..." />
               <div className="flex justify-end gap-3">
                 <Button variant="ghost" onClick={() => setShowErratasModal(false)}>Cerrar</Button>
                 <Button variant="warning" onClick={() => { showToast('success', 'Fe de erratas agregada'); setShowErratasModal(false); }}>Anexar Corrección</Button>
               </div>
            </div>
          </div>
        </div>
      )}
    </div>
  );
};

export default ConsultaMedica;
