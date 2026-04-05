using GestionMedica.Domain.Entities;

namespace GestionMedica.Domain.Interfaces;

public interface INotificacionRepository
{
    Task<List<Notificacion>> ObtenerTodosAsync();
    Task<Notificacion?> ObtenerPorIdAsync(int id);
    Task CrearAsync(Notificacion entity);
    Task ActualizarAsync(Notificacion entity);
    Task EliminarAsync(int id);
    Task<List<Notificacion>> ObtenerNoLeidasAsync();
}
