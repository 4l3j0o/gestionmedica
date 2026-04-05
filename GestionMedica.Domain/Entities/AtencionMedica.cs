using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace GestionMedica.Domain.Entities;

[Index(nameof(ConsultaId), IsUnique = true)]
public class AtencionMedica
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int ConsultaId { get; set; }

    [Required]
    public int PersonalMedicoId { get; set; }

    [Required]
    [Column(TypeName = "text")]
    public required string MotivoConsulta { get; set; }

    [Required]
    [Column(TypeName = "text")]
    public required string Sintomas { get; set; }

    [Required]
    [Column(TypeName = "text")]
    public required string Tratamiento { get; set; }

    [Required]
    public DateTime FechaHora { get; set; }

    public bool EsFeDeErrata { get; set; } = false;

    public int? AtencionOriginalId { get; set; }

    [ForeignKey(nameof(ConsultaId))]
    public Consulta? Consulta { get; set; }

    [ForeignKey(nameof(PersonalMedicoId))]
    public PersonalMedico? PersonalMedico { get; set; }

    public ICollection<DiagnosticoAtencion> DiagnosticosAtencion { get; set; } = new List<DiagnosticoAtencion>();
    public ICollection<Receta> Recetas { get; set; } = new List<Receta>();
}