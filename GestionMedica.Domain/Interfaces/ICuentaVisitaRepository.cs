using GestionMedica.Domain.Entities;

namespace GestionMedica.Domain.Interfaces;

public interface ICuentaVisitaRepository
{
    Task<List<CuentaVisita>> ObtenerTodosAsync();
    Task<CuentaVisita?> ObtenerPorIdAsync(int id);
    Task CrearAsync(CuentaVisita entity);
    Task ActualizarAsync(CuentaVisita entity);
    Task EliminarAsync(int id);
    Task<CuentaVisita?> GetByConsultaIdAsync(int consultaId);
    Task<CuentaVisita?> GetConItemsAsync(int cuentaId);
}
