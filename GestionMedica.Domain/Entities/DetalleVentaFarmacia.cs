namespace GestionMedica.Domain.Entities;

public class DetalleVentaFarmacia
{
    public int Id { get; set; }
    public int VentaId { get; set; }
    public int MedicamentoId { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }

    // Propiedades de navegación
    public VentaFarmacia Venta { get; set; } = null!;
    public Medicamento Medicamento { get; set; } = null!;
}
