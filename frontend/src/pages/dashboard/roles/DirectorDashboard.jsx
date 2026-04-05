import React, { useState, useEffect } from 'react';
import { 
  CurrencyDollarIcon, 
  UsersIcon, 
  CalendarIcon, 
  ExclamationTriangleIcon,
  ArrowUpIcon,
  ArrowDownIcon
} from '@heroicons/react/24/outline';
import { facturacionService } from '@/services/facturacion';
import { agendaService } from '@/services/agenda';
import { farmaciaService } from '@/services/farmacia';
import { useToast } from '@/contexts/ToastContext';
import { exportToExcel, exportToPDF } from '@/utils/exportUtils';
import Button from '@/components/ui/Button';

const DirectorDashboard = () => {
  const { showToast } = useToast();
  const [loading, setLoading] = useState(true);

  const handleExportFinance = (type) => {
    const headers = ['Concepto', 'Monto'];
    const tableData = [
      ['Ingresos Hoy', `$${data.ingresosHoy}`],
      ['Pacientes Atendidos', data.pacientesAtendidos],
      ['Citas Pendientes', data.citasPendientes]
    ];
    const fileName = `Reporte_Financiero_${new Date().toISOString().split('T')[0]}`;
    
    if (type === 'PDF') {
      exportToPDF('Reporte Operativo Diario', headers, tableData, fileName);
    } else {
      exportToExcel(tableData, fileName);
    }
    showToast('success', 'Reporte financiero descargado.');
  };
  const [data, setData] = useState({
    ingresosHoy: 0,
    pacientesHoy: 0,
    citasPendientes: 0,
    stockCritico: 0,
    recientes: []
  });

  useEffect(() => {
    const fetchDashboardData = async () => {
      try {
        const hoy = new Date().toISOString().split('T')[0];
        
        const [ingresos, consultasHoy, pendientes, inventario, facturas] = await Promise.all([
          facturacionService.getIngresosHoy(),
          agendaService.getAll({ fecha: hoy }),
          agendaService.getAll({ estado: 'Pendiente' }),
          farmaciaService.getInventario(),
          facturacionService.getAll({ limit: 5, sort: '-fecha' })
        ]);

        setData({
          ingresosHoy: ingresos,
          pacientesHoy: consultasHoy.length,
          citasPendientes: pendientes.length,
          stockCritico: inventario.filter(m => m.stock <= m.stockMinimo).length,
          recientes: facturas
        });
      } catch (err) {
        showToast('error', 'Error al cargar métricas del Director');
      } finally {
        setLoading(false);
      }
    };

    fetchDashboardData();
  }, [showToast]);

  const cards = [
    { label: 'Ingresos Hoy', value: `$${data.ingresosHoy.toLocaleString()}`, icon: CurrencyDollarIcon, color: 'bg-emerald-500', trend: 'up' },
    { label: 'Pacientes Hoy', value: data.pacientesHoy, icon: UsersIcon, color: 'bg-blue-500', trend: 'up' },
    { label: 'Citas Pendientes', value: data.citasPendientes, icon: CalendarIcon, color: 'bg-primary-600', trend: 'neutral' },
    { label: 'Stock Crítico', value: data.stockCritico, icon: ExclamationTriangleIcon, color: 'bg-rose-500', trend: data.stockCritico > 0 ? 'down' : 'neutral' },
  ];

  if (loading) return <div className="animate-pulse space-y-8">
    <div className="grid grid-cols-1 md:grid-cols-4 gap-6">
      {[1, 2, 3, 4].map(i => <div key={i} className="h-32 bg-neutral-200 rounded-xl"></div>)}
    </div>
  </div>;

  return (
    <div className="space-y-8 animate-fade-in">
      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-6">
        {cards.map((card, i) => (
          <div key={i} className="bg-white p-6 rounded-2xl shadow-card border border-neutral-100 flex items-center justify-between">
            <div>
              <p className="text-xs font-bold text-neutral-400 uppercase tracking-widest">{card.label}</p>
              <p className="text-2xl font-black text-neutral-800 mt-1">{card.value}</p>
              <div className="flex items-center mt-2">
                {card.trend === 'up' && <ArrowUpIcon className="w-3 h-3 text-success mr-1" />}
                {card.trend === 'down' && <ArrowDownIcon className="w-3 h-3 text-error mr-1" />}
                <span className={`text-[10px] font-bold ${card.trend === 'up' ? 'text-success' : card.trend === 'down' ? 'text-error' : 'text-neutral-400'}`}>
                  {card.trend === 'neutral' ? 'Estable' : 'vs ayer'}
                </span>
              </div>
            </div>
            <div className={`${card.color} p-4 rounded-xl text-white shadow-lg`}>
              <card.icon className="w-6 h-6" />
            </div>
          </div>
        ))}
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-8">
        <div className="lg:col-span-2 bg-white rounded-2xl shadow-card p-8 border border-neutral-100">
          <div className="flex items-center justify-between mb-6">
            <h3 className="text-xl font-bold text-neutral-800">Actividad Financiera Reciente</h3>
            <div className="flex gap-2">
              <Button variant="ghost" size="sm" onClick={() => handleExportFinance('Excel')}>Excel</Button>
              <Button variant="primary" size="sm" onClick={() => handleExportFinance('PDF')}>PDF</Button>
            </div>
          </div>
          <div className="overflow-x-auto">
            <table className="w-full text-left text-sm">
              <thead>
                <tr className="border-b border-neutral-100 text-neutral-400 font-bold uppercase text-[10px] tracking-widest">
                  <th className="pb-4">Paciente</th>
                  <th className="pb-4">Monto</th>
                  <th className="pb-4 text-center">Estado</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-neutral-50">
                {data.recientes.map((factura) => (
                  <tr key={factura.id}>
                    <td className="py-4 font-bold text-neutral-700">{factura.pacienteNombre || 'Paciente Generico'}</td>
                    <td className="py-4 font-black text-primary-800">${factura.total?.toLocaleString()}</td>
                    <td className="py-4 text-center">
                      <span className={`px-2.5 py-1 rounded-full text-[10px] font-bold uppercase ${
                        factura.estado === 'Pagada' ? 'bg-success/10 text-success' : 'bg-warning/10 text-warning'
                      }`}>
                        {factura.estado}
                      </span>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>

        <div className="bg-primary-900 rounded-3xl p-8 text-white">
          <h3 className="text-xl font-bold mb-6">Alertas del Director</h3>
          <div className="space-y-6">
            {data.stockCritico > 0 && (
              <div className="flex gap-4 p-4 rounded-2xl bg-white/5 border border-white/10">
                <ExclamationTriangleIcon className="w-8 h-8 text-rose-400 shrink-0" />
                <div>
                  <p className="text-sm font-bold">Medicamentos agotándose</p>
                  <p className="text-xs text-white/60 mt-1">Hay {data.stockCritico} ítems con stock por debajo del mínimo.</p>
                </div>
              </div>
            )}
            <div className="flex gap-4 p-4 rounded-2xl bg-white/5 border border-white/10">
              <CalendarIcon className="w-8 h-8 text-blue-400 shrink-0" />
              <div>
                <p className="text-sm font-bold">Respaldo Automático</p>
                <p className="text-xs text-white/60 mt-1">Siguiente respaldo programado para hoy a las 23:59.</p>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default DirectorDashboard;
