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
  ArrowPathIcon,
  ShoppingBagIcon,
  ArchiveBoxIcon
} from '@heroicons/react/24/outline';

const FarmaciaInventario = () => {
  const { showToast } = useToast();
  const [medicamentos, setMedicamentos] = useState([]);
  const [loading, setLoading] = useState(false);
  const [searchTerm, setSearchTerm] = useState('');

  const fetchStock = async () => {
    setLoading(true);
    try {
      // Usamos el servicio de farmacia que ahora debería devolver StockActual y StockMinimo
      const data = await farmaciaService.getAll({ nombre: searchTerm });
      setMedicamentos(data);
    } catch (err) {
      showToast('error', 'Error al cargar el inventario: ' + err.message);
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

  const stockCriticoCount = medicamentos.filter(m => m.stockActual <= m.stockMinimo).length;

  return (
    <div className="max-w-7xl mx-auto space-y-10 pb-20">
      {/* Header Premium */}
      <div className="flex flex-col md:flex-row md:items-end justify-between gap-6 bg-white p-8 rounded-[2.5rem] shadow-premium border border-neutral-100">
        <div>
          <div className="flex items-center gap-4 mb-2">
            <div className="p-3 bg-primary-100 text-primary-800 rounded-2xl">
              <BuildingStorefrontIcon className="w-8 h-8" />
            </div>
            <h1 className="text-3xl font-black text-neutral-800 tracking-tight">Control de Farmacia</h1>
          </div>
          <p className="text-neutral-500 font-medium ml-1">Gestión integral de stock, lotes y dispensación de medicamentos.</p>
        </div>
        <div className="flex gap-4">
          <Button variant="outline" className="rounded-2xl px-6" icon={PlusIcon}>Nuevo Medicamento</Button>
          <Button variant="primary" className="rounded-2xl px-8 bg-emerald-600 hover:bg-emerald-500 border-none shadow-lg shadow-emerald-900/10" icon={ShoppingBagIcon}>Registrar Salida</Button>
        </div>
      </div>

      {/* Filtros y Alertas */}
      <div className="grid grid-cols-1 lg:grid-cols-4 gap-8">
        <div className="lg:col-span-3 bg-white p-8 rounded-[2.5rem] shadow-premium border border-neutral-100">
           <form onSubmit={handleSearch} className="flex gap-4 items-end">
              <div className="flex-1">
                <Input 
                  label="Búsqueda por nombre o principio activo" 
                  value={searchTerm} 
                  onChange={(e) => setSearchTerm(e.target.value)} 
                  placeholder="Ej: Ibuprofeno 400mg"
                  className="bg-neutral-50 border-none focus:ring-primary-100"
                />
              </div>
              <Button type="submit" variant="ghost" className="h-12 px-8 bg-neutral-100 hover:bg-neutral-200 text-neutral-700 font-black" icon={MagnifyingGlassIcon} loading={loading}>
                Filtrar
              </Button>
           </form>
        </div>

        <div className={`p-8 rounded-[2.5rem] border transition-all ${stockCriticoCount > 0 ? 'bg-rose-50 border-rose-100 shadow-rose-900/5' : 'bg-success-light border-success/10'}`}>
          <div className="flex items-center gap-4">
            <div className={`p-3 rounded-2xl ${stockCriticoCount > 0 ? 'bg-rose-500 text-white' : 'bg-success-dark text-white'}`}>
              <ExclamationTriangleIcon className="w-6 h-6" />
            </div>
            <div>
              <p className={`text-[10px] font-black uppercase tracking-[0.2em] ${stockCriticoCount > 0 ? 'text-rose-600' : 'text-success-dark'}`}>Monitoreo Stock</p>
              <p className={`text-xl font-black ${stockCriticoCount > 0 ? 'text-rose-900' : 'text-neutral-800'}`}>
                {stockCriticoCount} Críticos
              </p>
            </div>
          </div>
        </div>
      </div>

      {/* Tabla de Inventario */}
      <div className="bg-white rounded-[2.5rem] shadow-premium border border-neutral-100 overflow-hidden">
        <table className="w-full">
          <thead>
            <tr className="bg-neutral-50/50 border-b border-neutral-100">
              <th className="px-10 py-6 text-left text-[10px] font-black text-neutral-400 uppercase tracking-[0.15em]">Medicamento</th>
              <th className="px-10 py-6 text-left text-[10px] font-black text-neutral-400 uppercase tracking-[0.15em]">Presentación</th>
              <th className="px-10 py-6 text-right text-[10px] font-black text-neutral-400 uppercase tracking-[0.15em]">P. Unitario</th>
              <th className="px-10 py-6 text-center text-[10px] font-black text-neutral-400 uppercase tracking-[0.15em]">Stock Actual</th>
              <th className="px-10 py-6 text-center text-[10px] font-black text-neutral-400 uppercase tracking-[0.15em]">Config. Mínimo</th>
              <th className="px-10 py-6 text-center text-[10px] font-black text-neutral-400 uppercase tracking-[0.15em]">Estado</th>
            </tr>
          </thead>
          <tbody className="divide-y divide-neutral-50">
            {medicamentos.length > 0 ? medicamentos.map((m) => (
              <tr key={m.id} className="hover:bg-neutral-50/50 transition-all group">
                <td className="px-10 py-6">
                  <div className="flex items-center gap-4">
                    <div className="w-10 h-10 bg-neutral-100 rounded-xl flex items-center justify-center text-neutral-400 group-hover:bg-primary-50 group-hover:text-primary-600 transition-colors">
                        <ArchiveBoxIcon className="w-5 h-5" />
                    </div>
                    <div>
                      <p className="text-sm font-black text-neutral-800 leading-none">{m.nombre}</p>
                      <p className="text-[10px] text-neutral-400 font-bold mt-1 uppercase tracking-wider">REF: MEDIC-{m.id?.toString().padStart(4, '0')}</p>
                    </div>
                  </div>
                </td>
                <td className="px-10 py-6 text-sm font-bold text-neutral-600 italic">
                  {m.presentacion}
                </td>
                <td className="px-10 py-6 text-right">
                   <span className="text-sm font-black text-primary-900 bg-primary-50 px-3 py-1 rounded-lg">Bs. {m.precioUnitario?.toFixed(2)}</span>
                </td>
                <td className="px-10 py-6 text-center">
                  <span className={`text-lg font-black ${m.stockActual <= m.stockMinimo ? 'text-rose-600' : 'text-neutral-800'}`}>
                    {m.stockActual}
                  </span>
                  <span className="text-[10px] font-bold text-neutral-400 ml-2 uppercase">uds</span>
                </td>
                <td className="px-10 py-6 text-center font-bold text-neutral-400 text-xs">
                   {m.stockMinimo}uds
                </td>
                <td className="px-10 py-6 text-center">
                  {m.stockActual <= m.stockMinimo ? (
                    <span className="inline-flex items-center px-4 py-1 rounded-full text-[10px] font-black uppercase tracking-widest bg-rose-50 text-rose-600 border border-rose-100 animate-pulse">
                      Reabastecer
                    </span>
                  ) : (
                    <span className="inline-flex items-center px-4 py-1 rounded-full text-[10px] font-black uppercase tracking-widest bg-emerald-50 text-emerald-700 border border-emerald-100">
                      Óptimo
                    </span>
                  )}
                </td>
              </tr>
            )) : (
              <tr>
                <td colSpan="6" className="px-10 py-20 text-center">
                   <div className="max-w-xs mx-auto space-y-4">
                      <ArchiveBoxIcon className="w-12 h-12 text-neutral-200 mx-auto" />
                      <p className="text-neutral-400 font-black uppercase text-xs tracking-widest">No se encontraron medicamentos</p>
                   </div>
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
