namespace GestionMedica.Domain.Entities;

public class Medicamento
{
    public int Id { get; set; }
    public required string Nombre { get; set; }
    public required string Presentacion { get; set; }
    public decimal PrecioUnitario { get; set; }

    // Propiedades de navegación
    public ICollection<Lote> Lotes { get; set; } = new List<Lote>();
    public ICollection<DetalleReceta> DetallesReceta { get; set; } = new List<DetalleReceta>();
    public ICollection<DetalleVentaFarmacia> DetallesVentaFarmacia { get; set; } = new List<DetalleVentaFarmacia>();
}
