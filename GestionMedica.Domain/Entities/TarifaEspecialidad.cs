using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionMedica.Domain.Entities;

public class TarifaEspecialidad
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int EspecialidadId { get; set; }

    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal MontoBase { get; set; }

    [Required]
    [MaxLength(200)]
    public required string Descripcion { get; set; }

    [ForeignKey(nameof(EspecialidadId))]
    public Especialidad? Especialidad { get; set; }
}
