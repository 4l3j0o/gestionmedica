using GestionMedica.Domain.Entities;

namespace GestionMedica.Domain.Interfaces;

public interface ITarifaEspecialidadRepository
{
    Task<List<TarifaEspecialidad>> ObtenerTodosAsync();
    Task<TarifaEspecialidad?> ObtenerPorIdAsync(int id);
    Task CrearAsync(TarifaEspecialidad entity);
    Task ActualizarAsync(TarifaEspecialidad entity);
    Task EliminarAsync(int id);
}
