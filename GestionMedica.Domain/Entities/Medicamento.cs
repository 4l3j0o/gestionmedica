using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace GestionMedica.Domain.Entities;

public class Medicamento
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public required string Nombre { get; set; }

    [Required]
    [MaxLength(50)]
    public required string Presentacion { get; set; }

    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal PrecioUnitario { get; set; }

<<<<<<< HEAD
    [MaxLength(200)]
    public string? UbicacionFisica { get; set; }

    public int StockMinimo { get; set; } = 10;
=======
    [Required]
    public int StockMinimo { get; set; }
>>>>>>> 163c69db2cf57558863a67aa3bd3105f3b09562d

    public ICollection<Lote> Lotes { get; set; } = new List<Lote>();
    public ICollection<DetalleReceta> DetallesRecetas { get; set; } = new List<DetalleReceta>();
    public ICollection<DetalleVentaFarmacia> DetallesVentasFarmacia { get; set; } = new List<DetalleVentaFarmacia>();
}