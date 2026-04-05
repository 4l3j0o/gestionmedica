using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace GestionMedica.Domain.Entities;

public class VentaFarmacia
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int UsuarioId { get; set; }

    [Required]
    public int MetodoPagoId { get; set; }

    [Required]
    public DateTime FechaVenta { get; set; }

    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal TotalPagado { get; set; }

    [ForeignKey(nameof(UsuarioId))]
    public Usuario? Usuario { get; set; }

    [ForeignKey(nameof(MetodoPagoId))]
    public MetodoPago? MetodoPago { get; set; }

    public ICollection<DetalleVentaFarmacia> DetallesVentaFarmacia { get; set; } = new List<DetalleVentaFarmacia>();
}