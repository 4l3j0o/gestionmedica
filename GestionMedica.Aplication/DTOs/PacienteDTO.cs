using System.ComponentModel.DataAnnotations;

namespace GestionMedica.Aplication.DTOs;

public class PacienteDTO
{
    public int? Id { get; set; }

    [Required]
    public int PersonaId { get; set; }

    [Required]
    [MaxLength(5)]
    public string TipoSangre { get; set; } = string.Empty;
}