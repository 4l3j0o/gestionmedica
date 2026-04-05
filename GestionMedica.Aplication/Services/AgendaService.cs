using GestionMedica.Domain.Interfaces;
using GestionMedica.Domain.Entities;
using GestionMedica.Aplication.DTOs;
using GestionMedica.Aplication.Interfaces;

namespace GestionMedica.Aplication.Services;

public class AgendaService : IAgendaService
{
    private readonly IConsultaRepository _consultaRepository;
    private readonly IPacienteRepository _pacienteRepository;
    private readonly INotificacionRepository _notificacionRepository;
    private readonly IConfiguracionHorarioMedicoRepository _configuracionHorarioRepository;

    public AgendaService(
        IConsultaRepository consultaRepository,
        IPacienteRepository pacienteRepository,
        INotificacionRepository notificacionRepository,
        IConfiguracionHorarioMedicoRepository configuracionHorarioRepository)
    {
        _consultaRepository = consultaRepository;
        _pacienteRepository = pacienteRepository;
        _notificacionRepository = notificacionRepository;
        _configuracionHorarioRepository = configuracionHorarioRepository;
    }

    public async Task<AgendaDiariaDto> GetAgendaDiariaAsync(DateTime fecha, int? medicoId)
    {
        var consultas = await _consultaRepository.GetAgendaDelDiaAsync(fecha, medicoId);
        
        var agenda = new AgendaDiariaDto
        {
            Fecha = fecha,
            Citas = consultas.Select(c => new CitaAgendaDto
            {
                ConsultaId = c.Id,
                PacienteNombre = c.Paciente?.Persona?.Nombre + " " + c.Paciente?.Persona?.Apellido ?? "Desconocido",
                MedicoNombre = c.PersonalMedico?.Persona?.Nombre + " " + c.PersonalMedico?.Persona?.Apellido ?? "Desconocido",
                Especialidad = "Especialidad", // TODO: Obtener especialidad real
                HoraInicio = c.FechaHora,
                DuracionMinutos = 15, // TODO: Obtener duración real
                Estado = c.Estado ?? "Pendiente"
            }).ToList()
        };

        return agenda;
    }

    public async Task<List<HorarioDisponibleDto>> GetHorariosDisponiblesAsync(int medicoId, DateTime fecha)
    {
        // Obtener configuración de horario del médico para el día de la semana
        var diaSemana = (DiaSemana)fecha.DayOfWeek;
        var configuraciones = await _configuracionHorarioRepository.ObtenerPorMedicoYDiaAsync(medicoId, diaSemana);
        
        var horariosDisponibles = new List<HorarioDisponibleDto>();

        foreach (var config in configuraciones)
        {
            // Generar slots cada DuracionCitaMinutos dentro del rango HoraInicio–HoraFin
            var slotActual = config.HoraInicio;
            while (slotActual.Add(TimeSpan.FromMinutes(config.DuracionCitaMinutos)) <= config.HoraFin)
            {
                var tieneConflicto = await _consultaRepository.TieneConflictoHorarioAsync(
                    medicoId, 
                    fecha.Date.Add(slotActual), 
                    config.DuracionCitaMinutos);

                horariosDisponibles.Add(new HorarioDisponibleDto
                {
                    HoraInicio = slotActual,
                    HoraFin = slotActual.Add(TimeSpan.FromMinutes(config.DuracionCitaMinutos)),
                    Disponible = !tieneConflicto
                });

                slotActual = slotActual.Add(TimeSpan.FromMinutes(config.DuracionCitaMinutos));
            }
        }

        return horariosDisponibles;
    }

    public async Task CancelarCitaAsync(int consultaId, string motivo, bool viaWhatsApp)
    {
        var consulta = await _consultaRepository.ObtenerPorIdAsync(consultaId);
        if (consulta == null)
        {
            throw new ArgumentException("Consulta no encontrada");
        }

        if (viaWhatsApp)
        {
            // Crear notificación tipo CancelacionWhatsApp
            var notificacion = new Notificacion
            {
                Tipo = TipoNotificacion.CancelacionWhatsApp,
                Mensaje = $"Solicitud de cancelación por WhatsApp: {motivo}",
                Leida = false,
                FechaCreacion = DateTime.Now,
                ConsultaId = consultaId,
                PacienteId = consulta.PacienteId
            };

            await _notificacionRepository.CrearAsync(notificacion);
        }
        else
        {
            // Cancelar directamente
            consulta.Estado = "Cancelado";
            await _consultaRepository.ActualizarAsync(consulta);
        }
    }

    public async Task RegistrarInasistenciaAsync(int consultaId)
    {
        var consulta = await _consultaRepository.ObtenerPorIdAsync(consultaId);
        if (consulta == null)
        {
            throw new ArgumentException("Consulta no encontrada");
        }

        // Marcar consulta como ausente
        consulta.Estado = "Ausente";
        await _consultaRepository.ActualizarAsync(consulta);

        // Incrementar contador de inasistencias del paciente
        var inasistenciasConsecutivas = await _pacienteRepository.ContarInasistenciasConsecutivasAsync(consulta.PacienteId);

        // Si inasistencias consecutivas >= 2: crear alerta
        if (inasistenciasConsecutivas >= 2)
        {
            await _pacienteRepository.MarcarAlertaInasistenciaAsync(consulta.PacienteId);

            var notificacion = new Notificacion
            {
                Tipo = TipoNotificacion.AlertaInasistencia,
                Mensaje = $"Paciente con {inasistenciasConsecutivas} inasistencias consecutivas",
                Leida = false,
                FechaCreacion = DateTime.Now,
                ConsultaId = consultaId,
                PacienteId = consulta.PacienteId
            };

            await _notificacionRepository.CrearAsync(notificacion);
        }
    }

    public async Task<List<NotificacionDto>> GetAlertasRecepcionAsync()
    {
        var notificaciones = await _notificacionRepository.ObtenerNoLeidasAsync();
        
        return notificaciones.Select(n => new NotificacionDto
        {
            NotificacionId = n.Id,
            Tipo = n.Tipo.ToString(),
            Mensaje = n.Mensaje,
            FechaCreacion = n.FechaCreacion,
            PacienteNombre = "Paciente", // TODO: Obtener nombre real
            ConsultaId = n.ConsultaId
        }).ToList();
    }
}
