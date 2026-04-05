using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionMedica.Domain.Entities;

public enum TipoNotificacion
{
    CancelacionWhatsApp = 1,
    AlertaInasistencia = 2
}

public class Notificacion
{
    [Key]
    public int Id { get; set; }

    [Required]
    public TipoNotificacion Tipo { get; set; }

    [Required]
    [MaxLength(1000)]
    public required string Mensaje { get; set; }

    [Required]
    public bool Leida { get; set; } = false;

    [Required]
    public DateTime FechaCreacion { get; set; }

    public int? ConsultaId { get; set; }

    public int? PacienteId { get; set; }

    [ForeignKey(nameof(ConsultaId))]
    public Consulta? Consulta { get; set; }

    [ForeignKey(nameof(PacienteId))]
    public Paciente? Paciente { get; set; }
}
