using System.ComponentModel.DataAnnotations;

namespace GestionMedica.Aplication.DTOs;

public class EspecialidadDTO
{
    public int? Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Nombre { get; set; } = string.Empty;
}