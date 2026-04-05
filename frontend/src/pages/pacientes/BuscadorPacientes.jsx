import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { pacienteService } from '@/services/paciente';
import { useToast } from '@/contexts/ToastContext';
import Button from '@/components/ui/Button';
import Input from '@/components/ui/Input';
import { 
  UsersIcon, 
  MagnifyingGlassIcon, 
  CalendarIcon, 
  DocumentTextIcon, 
  CreditCardIcon,
  ChevronRightIcon
} from '@heroicons/react/24/outline';

const BuscadorPacientes = () => {
  const navigate = useNavigate();
  const { showToast } = useToast();
  const [searchTerm, setSearchTerm] = useState('');
  const [ciSearch, setCiSearch] = useState('');
  const [birthSearch, setBirthSearch] = useState('');
  const [pacientes, setPacientes] = useState([]);
  const [loading, setLoading] = useState(false);

  const fetchPacientes = async (params = {}) => {
    setLoading(true);
    try {
      const data = await pacienteService.getAll(params);
      setPacientes(data);
    } catch (err) {
      showToast('error', 'Error al buscar pacientes');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchPacientes();
  }, []);

  const handleSearch = (e) => {
    e.preventDefault();
    fetchPacientes({ 
      nombre: searchTerm, 
      ci: ciSearch,
      fechaNacimiento: birthSearch
    });
  };

  return (
    <div className="space-y-8">
      <div className="flex items-center justify-between">
        <h1 className="text-2xl font-black text-neutral-800 flex items-center gap-3">
          <UsersIcon className="w-8 h-8 text-primary-800" />
          Buscador de Pacientes
        </h1>
        <Button variant="primary" icon={UsersIcon} onClick={() => navigate('/pacientes/nuevo')}>
          Nuevo Paciente
        </Button>
      </div>

      <form onSubmit={handleSearch} className="bg-white p-8 rounded-2xl shadow-card border border-neutral-100">
        <div className="grid grid-cols-1 md:grid-cols-3 gap-6 items-end">
          <Input 
            label="Buscar por Nombre" 
            value={searchTerm} 
            onChange={(e) => setSearchTerm(e.target.value)} 
            placeholder="Ej: Juan Pérez"
          />
          <Input 
            label="Búsqueda por CI" 
            value={ciSearch} 
            onChange={(e) => setCiSearch(e.target.value)} 
            placeholder="1234567"
          />
          <Input 
            label="Fecha de Nacimiento" 
            type="date"
            value={birthSearch} 
            onChange={(e) => setBirthSearch(e.target.value)} 
          />
        </div>
        <div className="flex justify-end mt-6">
          <Button type="submit" variant="primary" icon={MagnifyingGlassIcon} loading={loading}>
            Buscar Pacientes
          </Button>
        </div>
      </form>

      <div className="bg-white rounded-2xl shadow-card border border-neutral-100 overflow-hidden">
        <div className="overflow-x-auto">
          <table className="w-full text-left border-collapse">
            <thead>
              <tr className="bg-neutral-50 border-b border-neutral-100">
                <th className="px-6 py-4 text-xs font-bold text-neutral-400 uppercase tracking-widest">Paciente</th>
                <th className="px-6 py-4 text-xs font-bold text-neutral-400 uppercase tracking-widest">CI</th>
                <th className="px-6 py-4 text-xs font-bold text-neutral-400 uppercase tracking-widest">Fecha Nac.</th>
                <th className="px-6 py-4 text-xs font-bold text-neutral-400 uppercase tracking-widest text-right">Acciones</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-neutral-50">
              {pacientes.length > 0 ? pacientes.map((p) => (
                <tr key={p.id} className="hover:bg-neutral-50/50 transition-colors group">
                  <td className="px-6 py-4">
                    <div className="flex items-center gap-3">
                      <div className="w-10 h-10 rounded-full bg-primary-50 flex items-center justify-center text-primary-800 text-sm font-bold">
                        {p.persona?.nombre?.[0]}{p.persona?.apellido?.[0]}
                      </div>
                      <div>
                        <p className="text-sm font-bold text-neutral-800">{p.persona?.nombre} {p.persona?.apellido}</p>
                        <p className="text-xs text-neutral-500">{p.persona?.telefono || 'Sin teléfono'}</p>
                      </div>
                    </div>
                  </td>
                  <td className="px-6 py-4">
                    <span className="text-sm font-medium text-neutral-600">{p.persona?.ci}</span>
                  </td>
                  <td className="px-6 py-4">
                    <span className="text-sm text-neutral-600 font-medium">
                      {p.persona?.fechaNac ? new Date(p.persona.fechaNac).toLocaleDateString() : '-'}
                    </span>
                  </td>
                  <td className="px-6 py-4">
                    <div className="flex items-center justify-end gap-2">
                       <Button 
                        variant="ghost" 
                        size="sm" 
                        className="!p-1.5"
                        icon={DocumentTextIcon} 
                        title="Ver Historial"
                        onClick={() => navigate(`/pacientes/${p.id}/historial`)}
                      />
                       <Button 
                        variant="ghost" 
                        size="sm" 
                        className="!p-1.5"
                        icon={CalendarIcon} 
                        title="Agendar Cita"
                        onClick={() => navigate(`/agenda/nueva?pacienteId=${p.id}`)}
                      />
                       <Button 
                        variant="ghost" 
                        size="sm" 
                        className="!p-1.5"
                        icon={CreditCardIcon} 
                        title="Facturar"
                        onClick={() => navigate(`/facturacion/nueva?pacienteId=${p.id}`)}
                      />
                       <button className="p-1.5 text-neutral-300 group-hover:text-primary-800 transition-colors">
                        <ChevronRightIcon className="w-5 h-5" />
                      </button>
                    </div>
                  </td>
                </tr>
              )) : (
                <tr>
                  <td colSpan="4" className="px-6 py-12 text-center text-neutral-400 italic">
                    {loading ? 'Buscando...' : 'No se encontraron pacientes'}
                  </td>
                </tr>
              )}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
};

export default BuscadorPacientes;
