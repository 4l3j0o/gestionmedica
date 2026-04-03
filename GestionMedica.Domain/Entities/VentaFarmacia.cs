namespace GestionMedica.Domain.Entities;

public class VentaFarmacia
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public int MetodoPagoId { get; set; }
    public DateTime FechaVenta { get; set; }
    public decimal TotalPagado { get; set; }
    public Usuario Usuario { get; set; } = null!;
    public MetodoPago MetodoPago { get; set; } = null!;
    public ICollection<DetalleVentaFarmacia> DetallesVentaFarmacia { get; set; } = new List<DetalleVentaFarmacia>();
}
