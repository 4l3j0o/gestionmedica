namespace GestionMedica.Domain.Entities;

public class Lote
{
    public int Id { get; set; }
    public int MedicamentoId { get; set; }
    public required string CodigoLote { get; set; }
    public DateOnly FechaVencimiento { get; set; }
    public int CantidadInicial { get; set; }
    public int StockActual { get; set; }
    public decimal PrecioCompra { get; set; }

    // Propiedades de navegación
    public Medicamento Medicamento { get; set; } = null!;
    public ICollection<MovimientoInventario> MovimientosInventario { get; set; } = new List<MovimientoInventario>();
}
