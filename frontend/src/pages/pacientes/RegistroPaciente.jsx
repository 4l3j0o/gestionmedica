import React, { useState, useEffect } from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import * as z from 'zod';
import { useNavigate } from 'react-router-dom';
import { pacienteService } from '@/services/paciente';
import { useToast } from '@/contexts/ToastContext';
import Button from '@/components/ui/Button';
import Input from '@/components/ui/Input';
import { UserPlusIcon, ArrowPathIcon, ExclamationCircleIcon, ShieldCheckIcon } from '@heroicons/react/24/outline';

const schema = z.object({
  nombre: z.string().min(2, 'Obligatorio'),
  apellido: z.string().min(2, 'Obligatorio'),
  ci: z.string().min(7, 'Mínimo 7 dígitos'),
  fechaNac: z.string().refine(val => new Date(val) <= new Date(), 'Fecha inválida'),
  sexo: z.enum(['Masculino', 'Femenino', 'Otro']),
  estadoCivil: z.string().min(1, 'Obligatorio'),
  email: z.string().email('Email inválido'),
  ocupacion: z.string().min(1, 'Obligatorio'),
  procedencia: z.string().min(1, 'Obligatorio'),
  direccion: z.string().min(5, 'Dirección obligatoria'),
  telefono: z.string().min(7, 'Teléfono obligatorio'),
  tipoSangre: z.string().min(1, 'Obligatorio'),
  contactoEmergencia: z.string().min(3, 'Nombre obligatorio'),
  telefonoEmergencia: z.string().min(7, 'Teléfono obligatorio'),
});

const RegistroPaciente = () => {
  const navigate = useNavigate();
  const { showToast } = useToast();
  const [ciStatus, setCiStatus] = useState('idle'); // idle, checking, taken, available

  const { register, handleSubmit, formState: { errors, isSubmitting }, watch, setError, clearErrors } = useForm({
    resolver: zodResolver(schema),
    defaultValues: { sexo: 'Masculino', tipoSangre: 'O+' }
  });

  const ciValue = watch('ci');

  // Debounced CI check
  useEffect(() => {
    const timer = setTimeout(async () => {
      if (!ciValue || ciValue.length < 7) {
        setCiStatus('idle');
        return;
      }

      setCiStatus('checking');
      try {
        const existing = await pacienteService.getByCi(ciValue);
        if (existing) {
          setCiStatus('taken');
          setError('ci', { type: 'manual', message: 'CI ya registrado' });
        } else {
          setCiStatus('available');
          clearErrors('ci');
        }
      } catch (err) {
        setCiStatus('idle');
      }
    }, 500);

    return () => clearTimeout(timer);
  }, [ciValue, setError, clearErrors]);

  const onSubmit = async (data) => {
    if (ciStatus === 'taken') return;
    try {
      await pacienteService.create(data);
      showToast('success', 'Paciente registrado exitosamente.');
      navigate('/pacientes');
    } catch (err) {
      showToast('error', 'Fallo al registrar: ' + (err.response?.data?.message || err.message));
    }
  };

  return (
    <div className="max-w-5xl mx-auto space-y-10 animate-fade-in pb-20">
      <div className="flex items-center gap-4">
        <div className="p-3 bg-primary-900 rounded-2xl text-white shadow-xl">
          <UserPlusIcon className="w-8 h-8" />
        </div>
        <div>
          <h1 className="text-3xl font-black text-neutral-800">Censo de Paciente</h1>
          <p className="text-neutral-500 font-medium">Completa los 14 campos obligatorios para el registro legal.</p>
        </div>
      </div>

      <form onSubmit={handleSubmit(onSubmit)} className="space-y-8">
        <div className="bg-white p-10 rounded-3xl shadow-card border border-neutral-100 grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-8">
          <Input label="Nombre(s)" {...register('nombre')} error={errors.nombre?.message} />
          <Input label="Apellido(s)" {...register('apellido')} error={errors.apellido?.message} />
          
          <div className="relative">
            <Input label="Cédula de Identidad (CI)" {...register('ci')} error={errors.ci?.message} />
            <div className="absolute right-4 top-10 flex items-center gap-2">
              {ciStatus === 'checking' && <ArrowPathIcon className="w-5 h-5 text-neutral-400 animate-spin" />}
              {ciStatus === 'available' && <ShieldCheckIcon className="w-5 h-5 text-success" />}
              {ciStatus === 'taken' && <ExclamationCircleIcon className="w-5 h-5 text-error" />}
            </div>
          </div>

          <Input label="Fecha de Nacimiento" type="date" {...register('fechaNac')} error={errors.fechaNac?.message} />
          
          <div className="space-y-2">
            <label className="text-xs font-bold text-neutral-400 uppercase tracking-widest">Sexo</label>
            <select {...register('sexo')} className="w-full h-12 px-5 bg-neutral-50 rounded-xl border-none ring-1 ring-neutral-200 focus:ring-2 focus:ring-primary-800 outline-none transition-all text-sm font-bold">
              <option value="Masculino">Masculino</option>
              <option value="Femenino">Femenino</option>
              <option value="Otro">Otro</option>
            </select>
          </div>

          <Input label="Estado Civil" {...register('estadoCivil')} error={errors.estadoCivil?.message} />
          <Input label="Email" type="email" {...register('email')} error={errors.email?.message} />
          <Input label="Ocupación" {...register('ocupacion')} error={errors.ocupacion?.message} />
          <Input label="Procedencia" {...register('procedencia')} error={errors.procedencia?.message} />
          <Input label="Dirección de Domicilio" {...register('direccion')} error={errors.direccion?.message} />
          <Input label="Teléfono / Celular" {...register('telefono')} error={errors.telefono?.message} />
          <Input label="Tipo de Sangre" {...register('tipoSangre')} error={errors.tipoSangre?.message} />
          <Input label="Contacto de Emergencia" {...register('contactoEmergencia')} error={errors.contactoEmergencia?.message} />
          <Input label="Teléfono de Emergencia" {...register('telefonoEmergencia')} error={errors.telefonoEmergencia?.message} />
        </div>

        <div className="flex justify-end gap-4">
          <Button variant="ghost" type="button" onClick={() => navigate('/pacientes')}>Descartar</Button>
          <Button variant="primary" type="submit" loading={isSubmitting} disabled={ciStatus === 'taken'}>
            Finalizar Registro
          </Button>
        </div>
      </form>
    </div>
  );
};

export default RegistroPaciente;
