using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionMedica.Domain.Entities;

public class Consulta
{
    [Key]
    public int Id { get; set; }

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
    public required string Estado { get; set; }

    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal Precio { get; set; }

    [ForeignKey(nameof(PacienteId))]
    public Paciente? Paciente { get; set; }

    [ForeignKey(nameof(PersonalMedicoId))]
    public PersonalMedico? PersonalMedico { get; set; }

    [ForeignKey(nameof(UsuarioId))]
    public Usuario? Usuario { get; set; }

    public Factura? Factura { get; set; }
    public Triaje? Triaje { get; set; }
    public AtencionMedica? AtencionMedica { get; set; }
}