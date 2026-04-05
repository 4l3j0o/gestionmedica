using System;
using System.ComponentModel.DataAnnotations;

namespace GestionMedica.Aplication.DTOs;

public class ConsultaDTO
{
    public int? Id { get; set; }

    [Required]
    public int PacienteId { get; set; }

    [Required]
    public int PersonalMedicoId { get; set; }

    [Required]
    public int UsuarioId { get; set; }

    [Required]
    public DateTime FechaHora { get; set; }

    [Required]
    [MaxLength(50)]
    public string Estado { get; set; } = string.Empty;

    [Required]
    public decimal Precio { get; set; }
}