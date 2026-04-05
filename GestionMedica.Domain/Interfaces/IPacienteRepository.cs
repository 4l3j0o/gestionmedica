using GestionMedica.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GestionMedica.Domain.Interfaces
{
    public interface IPacienteRepository
    {
        Task<List<Paciente>> ObtenerTodosAsync();
        Task<Paciente?> ObtenerPorIdAsync(int id);
        Task CrearAsync(Paciente entity);
        Task ActualizarAsync(Paciente entity);
        Task EliminarAsync(int id);
    }
}