namespace GestionMedica.Aplication.DTOs;

public class AgendaDiariaDto
{
    public DateTime Fecha { get; set; }
    public List<CitaAgendaDto> Citas { get; set; } = new();
}

public class CitaAgendaDto
{
    public int ConsultaId { get; set; }
    public string PacienteNombre { get; set; } = string.Empty;
    public string MedicoNombre { get; set; } = string.Empty;
    public string Especialidad { get; set; } = string.Empty;
    public DateTime HoraInicio { get; set; }
    public int DuracionMinutos { get; set; }
    public string Estado { get; set; } = string.Empty;
}

public class HorarioDisponibleDto
{
    public TimeSpan HoraInicio { get; set; }
    public TimeSpan HoraFin { get; set; }
    public bool Disponible { get; set; }
}

public class NotificacionDto
{
    public int NotificacionId { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public string Mensaje { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; }
    public string PacienteNombre { get; set; } = string.Empty;
    public int? ConsultaId { get; set; }
}
