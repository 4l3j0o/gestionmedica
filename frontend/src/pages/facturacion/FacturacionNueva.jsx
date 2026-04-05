import React, { useState, useEffect } from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import * as z from 'zod';
import { useNavigate, useSearchParams } from 'react-router-dom';
import { facturacionService } from '@/services/facturacion';
import { useToast } from '@/contexts/ToastContext';
import { useAuth } from '@/hooks/useAuth';
import Button from '@/components/ui/Button';
import Input from '@/components/ui/Input';
import { 
  CreditCardIcon, 
  TrashIcon, 
  PlusCircleIcon,
  CheckCircleIcon,
  InformationCircleIcon
} from '@heroicons/react/24/outline';

const schema = z.object({
  pacienteId: z.number().min(1, 'Debe seleccionar un paciente'),
  metodoPago: z.enum(['Efectivo', 'Tarjeta', 'Transferencia', 'QR']),
  notas: z.string().optional(),
});

const FacturacionNueva = () => {
  const [searchParams] = useSearchParams();
  const navigate = useNavigate();
  const { showToast } = useToast();
  const { rol, ROLES } = useAuth();
  
  const [items, setItems] = useState([
    { id: 1, descripcion: 'Consulta Médica General', precio: 100, cantidad: 1 },
  ]);
  const [descuento, setDescuento] = useState(0);

  const { register, handleSubmit, formState: { errors, isSubmitting } } = useForm({
    resolver: zodResolver(schema),
    defaultValues: {
      pacienteId: Number(searchParams.get('pacienteId')) || 0,
      metodoPago: 'Efectivo',
    }
  });

  const subtotal = items.reduce((acc, item) => acc + (item.precio * item.cantidad), 0);
  const total = subtotal - descuento;

  const addItem = () => {
    setItems([...items, { id: Date.now(), descripcion: '', precio: 0, cantidad: 1 }]);
  };

  const removeItem = (id) => {
    setItems(items.filter(item => item.id !== id));
  };

  const updateItem = (id, field, value) => {
    setItems(items.map(item => item.id === id ? { ...item, [field]: value } : item));
  };

  const onSubmit = async (data) => {
    try {
      const payload = {
        ...data,
        subtotal,
        descuento,
        total,
        items,
        fecha: new Date().toISOString(),
      };

      await facturacionService.create(payload);
      showToast('success', 'Factura generada y cobro registrado correctamente.');
      navigate('/dashboard');
    } catch (err) {
      showToast('error', 'Error al generar factura');
    }
  };

  return (
    <div className="max-w-5xl mx-auto space-y-8 pb-20">
      <div className="flex items-center justify-between">
        <h1 className="text-2xl font-black text-neutral-800 flex items-center gap-3">
          <CreditCardIcon className="w-8 h-8 text-primary-800" />
          Nueva Facturación
        </h1>
        <div className="px-4 py-2 bg-neutral-100 rounded-xl text-xs font-bold text-neutral-500 uppercase tracking-widest border border-neutral-200">
           Borrador #8392
        </div>
      </div>

      <form onSubmit={handleSubmit(onSubmit)} className="grid grid-cols-1 md:grid-cols-3 gap-8">
        <div className="md:col-span-2 space-y-6">
          {/* Items Table */}
          <div className="bg-white p-8 rounded-2xl shadow-card border border-neutral-100">
            <div className="flex items-center justify-between mb-6">
              <h2 className="text-lg font-bold text-neutral-800">Conceptos de Cobro</h2>
              <Button type="button" variant="ghost" size="sm" icon={PlusCircleIcon} onClick={addItem}>
                Agregar Concepto
              </Button>
            </div>
            
            <div className="space-y-4">
              {items.map((item) => (
                <div key={item.id} className="grid grid-cols-12 gap-4 items-center animate-fade-in group">
                  <div className="col-span-6">
                    <Input 
                      placeholder="Descripción" 
                      value={item.descripcion} 
                      onChange={(e) => updateItem(item.id, 'descripcion', e.target.value)} 
                    />
                  </div>
                  <div className="col-span-2">
                    <Input 
                      type="number" 
                      placeholder="Precio" 
                      value={item.precio} 
                      onChange={(e) => updateItem(item.id, 'precio', parseFloat(e.target.value) || 0)} 
                    />
                  </div>
                  <div className="col-span-2">
                    <Input 
                      type="number" 
                      placeholder="Cant." 
                      value={item.cantidad} 
                      onChange={(e) => updateItem(item.id, 'cantidad', parseInt(e.target.value) || 0)} 
                    />
                  </div>
                  <div className="col-span-1 text-center font-bold text-neutral-700">
                    {item.precio * item.cantidad}
                  </div>
                  <div className="col-span-1 flex justify-center">
                    <button 
                      type="button" 
                      onClick={() => removeItem(item.id)} 
                      className="text-neutral-300 hover:text-danger-600 transition-colors"
                    >
                      <TrashIcon className="w-5 h-5" />
                    </button>
                  </div>
                </div>
              ))}
            </div>
          </div>

          <div className="bg-white p-8 rounded-2xl shadow-card border border-neutral-100 flex flex-col md:flex-row md:items-center gap-6">
             <div className="flex-1">
               <label className="text-xs font-bold text-neutral-400 uppercase tracking-widest mb-2 block">Método de Pago</label>
               <div className="grid grid-cols-2 lg:grid-cols-4 gap-3">
                 {['Efectivo', 'Tarjeta', 'Transferencia', 'QR'].map(metodo => (
                   <label key={metodo} className="cursor-pointer">
                      <input 
                         type="radio" 
                         className="peer hidden" 
                         value={metodo} 
                         {...register('metodoPago')} 
                      />
                      <div className="w-full h-12 flex items-center justify-center border-2 border-neutral-100 rounded-xl text-sm font-bold text-neutral-500 peer-checked:border-primary-800 peer-checked:bg-primary-50 peer-checked:text-primary-900 transition-all">
                        {metodo}
                      </div>
                   </label>
                 ))}
               </div>
             </div>
          </div>
        </div>

        {/* Totals Summary */}
        <div className="space-y-6">
          <div className="bg-white p-8 rounded-2xl shadow-card border border-neutral-100 space-y-6">
            <h3 className="text-lg font-bold text-neutral-800 border-b border-neutral-50 pb-4">Resumen de Cuenta</h3>
            <div className="space-y-4">
              <div className="flex justify-between text-sm font-medium text-neutral-600">
                <span>Subtotal</span>
                <span>Bs. {subtotal.toFixed(2)}</span>
              </div>
              <div className="flex justify-between text-sm font-bold text-danger-600">
                <span>Descuento</span>
                <div className="flex items-center gap-2">
                  {rol === ROLES.DIRECTOR ? (
                     <input 
                        type="number" 
                        value={descuento} 
                        onChange={(e) => setDescuento(parseFloat(e.target.value) || 0)} 
                        className="w-20 text-right bg-neutral-50 border border-neutral-200 rounded px-2 py-1 text-xs"
                     />
                  ) : (
                    <span>Bs. 0.00</span>
                  )}
                </div>
              </div>
              {rol !== ROLES.DIRECTOR && (
                <p className="text-[10px] text-neutral-400 italic">Los descuentos requieren autorización del Director.</p>
              )}
              <div className="flex justify-between pt-4 border-t-2 border-primary-50">
                <span className="text-sm font-bold text-neutral-800 uppercase tracking-widest">Total a Pagar</span>
                <span className="text-2xl font-black text-primary-900">Bs. {total.toFixed(2)}</span>
              </div>
            </div>

            <Button variant="primary" className="w-full py-6 text-lg" icon={CheckCircleIcon} type="submit" loading={isSubmitting}>
              Pagar y Finalizar
            </Button>
          </div>

          <div className="bg-amber-50 p-6 rounded-2xl border border-amber-200 flex gap-4">
            <InformationCircleIcon className="w-6 h-6 text-amber-600 shrink-0" />
            <p className="text-xs text-amber-700 leading-relaxed italic">
              Este comprobante no tiene validez fiscal. Se debe emitir factura legal mediante el portal de impuestos nacionales correspondiente.
            </p>
          </div>
        </div>
      </form>
    </div>
  );
};

export default FacturacionNueva;
