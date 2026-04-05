using System;
using System.ComponentModel.DataAnnotations;

namespace GestionMedica.Aplication.DTOs;

public class AtencionMedicaDTO
{
    public int? Id { get; set; }

    [Required]
    public int ConsultaId { get; set; }

    [Required]
    public int PersonalMedicoId { get; set; }

    [Required]
    public string MotivoConsulta { get; set; } = string.Empty;

    [Required]
    public string Sintomas { get; set; } = string.Empty;

    [Required]
    public string Tratamiento { get; set; } = string.Empty;

    [Required]
    public DateTime FechaHora { get; set; }
}