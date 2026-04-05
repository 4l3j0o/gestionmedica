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

    [MaxLength(500)]
    public string? Alergias { get; set; }

    [MaxLength(1000)]
    public string? Antecedentes { get; set; }
    
    // Virtual Persona properties for easier registration
    public PersonaDTO? Persona { get; set; }
}