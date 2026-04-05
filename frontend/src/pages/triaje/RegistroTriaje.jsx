import React, { useState, useEffect } from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import * as z from 'zod';
import { useNavigate, useSearchParams } from 'react-router-dom';
import { triajeService } from '@/services/triaje';
import { agendaService } from '@/services/agenda';
import { useToast } from '@/contexts/ToastContext';
import Button from '@/components/ui/Button';
import Input from '@/components/ui/Input';
import { 
  HeartIcon, 
  UserIcon, 
  ArrowsPointingInIcon, 
  BeakerIcon,
  ExclamationCircleIcon
} from '@heroicons/react/24/outline';

const schema = z.object({
  pacienteId: z.number().min(1, 'Paciente es obligatorio'),
  consultaId: z.number().optional(),
  peso: z.string().min(1, 'Peso es obligatorio'),
  talla: z.string().min(1, 'Talla es obligatoria'),
  presionArterial: z.string().regex(/^\d{2,3}\/\d{2,3}$/, 'Formato inválido (ej: 120/80)'),
  pulso: z.string().min(1, 'Pulso es obligatorio'),
  saturacion: z.string().min(1, 'Saturación es obligatoria'),
  temperatura: z.string().optional(),
  frecuenciaRespiratoria: z.string().optional(),
  observaciones: z.string().optional(),
});

const RegistroTriaje = () => {
  const [searchParams] = useSearchParams();
  const navigate = useNavigate();
  const { showToast } = useToast();
  const [pacienteInfo, setPacienteInfo] = useState(null);
  const [loading, setLoading] = useState(false);

  const { register, handleSubmit, formState: { errors, isSubmitting }, setValue } = useForm({
    resolver: zodResolver(schema),
    defaultValues: {
      pacienteId: Number(searchParams.get('pacienteId')) || 0,
      consultaId: Number(searchParams.get('consultaId')) || 0,
    }
  });

  useEffect(() => {
    const pacienteId = Number(searchParams.get('pacienteId'));
    if (pacienteId) {
      // In a real app we'd fetch the patient name/details
      setPacienteInfo({ 
        nombre: searchParams.get('nombre') || 'Paciente Seleccionado',
        cita: searchParams.get('hora') || '---'
      });
    }
  }, [searchParams]);

  const onSubmit = async (data) => {
    try {
      // Step 11: Solo POST, nunca PUT
      // Convert numeric strings to numbers if backend expects them
      const payload = {
        ...data,
        peso: parseFloat(data.peso),
        talla: parseFloat(data.talla),
        pulso: parseInt(data.pulso),
        saturacion: parseInt(data.saturacion),
        temperatura: data.temperatura ? parseFloat(data.temperatura) : undefined,
        frecuenciaRespiratoria: data.frecuenciaRespiratoria ? parseInt(data.frecuenciaRespiratoria) : undefined,
      };

      await triajeService.create(payload);
      showToast('success', 'Triaje registrado exitosamente. El médico ha sido notificado.');
      navigate('/agenda'); // Go back to agenda or triage list
    } catch (err) {
      showToast('error', 'Error al registrar triaje: ' + (err.response?.data?.message || err.message));
    }
  };

  return (
    <div className="max-w-4xl mx-auto space-y-8">
      <div className="flex items-center justify-between">
        <h1 className="text-2xl font-black text-neutral-800 flex items-center gap-3">
          <HeartIcon className="w-8 h-8 text-danger-600" />
          Registro de Signos Vitales (Triaje)
        </h1>
        <div className={`px-4 py-2 rounded-xl text-xs font-bold uppercase tracking-widest bg-danger-50 text-danger-700 border border-danger-100`}>
          Modo: Solo Lectura / Registro Nuevo
        </div>
      </div>

      {!searchParams.get('pacienteId') && (
        <div className="bg-amber-50 border border-amber-200 p-6 rounded-2xl flex items-start gap-4">
          <ExclamationCircleIcon className="w-6 h-6 text-amber-600 shrink-0" />
          <div>
            <p className="text-sm font-bold text-amber-800 uppercase tracking-wide">Atención</p>
            <p className="text-sm text-amber-700 mt-1">Por favor, seleccione un paciente de la <button onClick={() => navigate('/agenda')} className="font-bold underline">agenda de citas</button> para realizar el triaje correspondiente.</p>
          </div>
        </div>
      )}

      {pacienteInfo && (
        <div className="bg-white p-6 rounded-2xl shadow-card border border-neutral-100 flex flex-col md:flex-row md:items-center gap-6">
          <div className="flex items-center gap-4 flex-1">
            <div className="w-12 h-12 rounded-xl bg-primary-100 text-primary-800 flex items-center justify-center font-black text-lg">
              {pacienteInfo.nombre[0]}
            </div>
            <div>
              <p className="text-xs font-bold text-neutral-400 uppercase tracking-widest">Paciente Seleccionado</p>
              <h3 className="text-lg font-black text-neutral-800">{pacienteInfo.nombre}</h3>
            </div>
          </div>
          <div className="flex items-center gap-4 px-6 border-l border-neutral-100">
            <div className="text-right">
              <p className="text-xs font-bold text-neutral-400 uppercase tracking-widest">Cita Programada</p>
              <p className="text-sm font-bold text-primary-800">{pacienteInfo.cita}</p>
            </div>
          </div>
        </div>
      )}

      <form onSubmit={handleSubmit(onSubmit)} className="grid grid-cols-1 md:grid-cols-3 gap-6">
        <div className="md:col-span-2 space-y-6">
          <div className="bg-white p-8 rounded-2xl shadow-card border border-neutral-100">
            <h2 className="text-lg font-bold text-neutral-800 mb-6 flex items-center gap-2">
              <ArrowsPointingInIcon className="w-5 h-5 text-primary-600" />
              Signos Vitales
            </h2>
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-6">
              <Input label="Peso (kg)" {...register('peso')} error={errors.peso?.message} placeholder="Ej: 70.5" />
              <Input label="Talla (cm)" {...register('talla')} error={errors.talla?.message} placeholder="Ej: 175" />
              <Input label="Presión Arterial" {...register('presionArterial')} error={errors.presionArterial?.message} placeholder="120/80" />
              <Input label="Pulso (ppm)" {...register('pulso')} error={errors.pulso?.message} placeholder="80" />
              <Input label="Saturación O2 (%)" {...register('saturacion')} error={errors.saturacion?.message} placeholder="98" />
              <Input label="Temperatura (°C)" {...register('temperatura')} error={errors.temperatura?.message} placeholder="36.5" />
            </div>
          </div>

          <div className="bg-white p-8 rounded-2xl shadow-card border border-neutral-100">
             <h2 className="text-lg font-bold text-neutral-800 mb-6 flex items-center gap-2">
              <BeakerIcon className="w-5 h-5 text-primary-600" />
              Observaciones Adicionales
            </h2>
            <textarea 
              {...register('observaciones')} 
              placeholder="Notas del enfermero/a..."
              className="w-full min-h-[120px] p-4 rounded-xl border-2 border-neutral-100 focus:border-primary-800 outline-none transition-all text-sm"
            />
          </div>
        </div>

        <div className="space-y-6">
          <div className="bg-primary-900 p-8 rounded-2xl shadow-xl text-white">
            <h3 className="text-lg font-bold mb-4">Finalizar Registro</h3>
            <p className="text-primary-100 text-sm mb-8 leading-relaxed opacity-80">
              Asegúrese de que todos los valores sean correctos. Una vez guardado, este registro no podrá ser modificado por seguridad médica.
            </p>
            <Button 
              variant="primary" 
              className="w-full !bg-white !text-primary-900 border-none hover:!bg-primary-50" 
              type="submit" 
              loading={isSubmitting}
              disabled={!searchParams.get('pacienteId')}
            >
              Guardar Triaje
            </Button>
            <Button 
              variant="ghost" 
              className="w-full mt-2 text-white/60 hover:text-white" 
              type="button" 
              onClick={() => navigate('/agenda')}
            >
              Cancelar
            </Button>
          </div>
        </div>
      </form>
    </div>
  );
};

export default RegistroTriaje;
