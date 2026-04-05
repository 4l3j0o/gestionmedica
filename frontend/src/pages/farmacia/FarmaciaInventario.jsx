import React, { useState, useEffect } from 'react';
import { farmaciaService } from '@/services/farmacia';
import { useToast } from '@/contexts/ToastContext';
import Button from '@/components/ui/Button';
import Input from '@/components/ui/Input';
import { 
  BuildingStorefrontIcon, 
  MagnifyingGlassIcon, 
  PlusIcon,
  ExclamationTriangleIcon,
  ArrowPathIcon
} from '@heroicons/react/24/outline';

const FarmaciaInventario = () => {
  const { showToast } = useToast();
  const [medicamentos, setMedicamentos] = useState([]);
  const [loading, setLoading] = useState(false);
  const [searchTerm, setSearchTerm] = useState('');

  const fetchStock = async () => {
    setLoading(true);
    try {
      const data = await farmaciaService.getAll({ nombre: searchTerm });
      setMedicamentos(data);
    } catch (err) {
      showToast('error', 'Error al cargar el inventario');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchStock();
  }, []);

  const handleSearch = (e) => {
    e.preventDefault();
    fetchStock();
  };

  return (
    <div className="space-y-8">
      <div className="flex flex-col md:flex-row md:items-center justify-between gap-4">
        <h1 className="text-2xl font-black text-neutral-800 flex items-center gap-3">
          <BuildingStorefrontIcon className="w-8 h-8 text-primary-800" />
          Inventario de Farmacia
        </h1>
        <div className="flex gap-3">
          <Button variant="outline" icon={PlusIcon}>Agregar Medicamento</Button>
          <Button variant="primary" icon={ArrowPathIcon}>Registrar Venta</Button>
        </div>
      </div>

      <div className="bg-white p-6 rounded-2xl shadow-card border border-neutral-100 flex flex-col md:flex-row md:items-center gap-4">
        <form onSubmit={handleSearch} className="flex-1 flex gap-4">
          <Input 
            label="Buscar por nombre o código" 
            value={searchTerm} 
            onChange={(e) => setSearchTerm(e.target.value)} 
            placeholder="Ej: Paracetamol"
            className="flex-1"
          />
          <div className="pt-8">
            <Button type="submit" variant="ghost" icon={MagnifyingGlassIcon} loading={loading}>
              Buscar
            </Button>
          </div>
        </form>
        
        <div className="bg-amber-50 px-6 py-4 rounded-xl border border-amber-100 flex items-center gap-4">
          <ExclamationTriangleIcon className="w-6 h-6 text-amber-600" />
          <div>
            <p className="text-xs font-bold text-amber-800 uppercase tracking-widest">Alerta de Stock</p>
            <p className="text-sm text-amber-700 font-medium">3 medicamentos bajo el mínimo</p>
          </div>
        </div>
      </div>

      <div className="bg-white rounded-2xl shadow-card border border-neutral-100 overflow-hidden">
        <table className="w-full text-left">
          <thead>
            <tr className="bg-neutral-50 border-b border-neutral-100">
              <th className="px-6 py-4 text-xs font-black text-neutral-400 uppercase tracking-widest">Medicamento</th>
              <th className="px-6 py-4 text-xs font-black text-neutral-400 uppercase tracking-widest">Categoría</th>
              <th className="px-6 py-4 text-xs font-black text-neutral-400 uppercase tracking-widest">Precio Unit.</th>
              <th className="px-6 py-4 text-xs font-black text-neutral-400 uppercase tracking-widest">Stock Actual</th>
              <th className="px-6 py-4 text-xs font-black text-neutral-400 uppercase tracking-widest">Estado</th>
            </tr>
          </thead>
          <tbody className="divide-y divide-neutral-50">
            {medicamentos.length > 0 ? medicamentos.map((m) => (
              <tr key={m.id} className="hover:bg-neutral-50/50 transition-colors">
                <td className="px-6 py-4">
                  <p className="text-sm font-bold text-neutral-800">{m.nombre}</p>
                  <p className="text-[10px] text-neutral-400 uppercase font-black tracking-widest">{m.codigo || 'S/C'}</p>
                </td>
                <td className="px-6 py-4 text-sm text-neutral-600">General</td>
                <td className="px-6 py-4 text-sm font-black text-primary-800">Bs. {m.precioUnitario || '0.00'}</td>
                <td className="px-6 py-4">
                  <span className={`text-sm font-bold ${m.stock <= (m.stockMinimo || 10) ? 'text-danger-600' : 'text-neutral-800'}`}>
                    {m.stock} {m.presentacion || 'unidades'}
                  </span>
                </td>
                <td className="px-6 py-4">
                  {m.stock <= (m.stockMinimo || 10) ? (
                    <span className="px-3 py-1 rounded-full text-[10px] font-black uppercase tracking-widest bg-danger-50 text-danger-700 border border-danger-100">Stock Crítico</span>
                  ) : (
                    <span className="px-3 py-1 rounded-full text-[10px] font-black uppercase tracking-widest bg-success-light text-success-dark border border-success/20">Disponible</span>
                  )}
                </td>
              </tr>
            )) : (
              <tr>
                <td colSpan="5" className="px-6 py-12 text-center text-neutral-400 italic">
                   No hay medicamentos registrados en el sistema.
                </td>
              </tr>
            )}
          </tbody>
        </table>
      </div>
    </div>
  );
};

export default FarmaciaInventario;
