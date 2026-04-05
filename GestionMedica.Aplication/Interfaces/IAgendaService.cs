using GestionMedica.Aplication.DTOs;

namespace GestionMedica.Aplication.Interfaces;

public interface IAgendaService
{
    Task<AgendaDiariaDto> GetAgendaDiariaAsync(DateTime fecha, int? medicoId);
    Task<List<HorarioDisponibleDto>> GetHorariosDisponiblesAsync(int medicoId, DateTime fecha);
    Task CancelarCitaAsync(int consultaId, string motivo, bool viaWhatsApp);
    Task RegistrarInasistenciaAsync(int consultaId);
    Task<List<NotificacionDto>> GetAlertasRecepcionAsync();
}
