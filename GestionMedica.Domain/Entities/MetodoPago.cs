namespace GestionMedica.Domain.Entities;

public class MetodoPago
{
    public int Id { get; set; }
    public required string Nombre { get; set; }
    public required string Descripcion { get; set; }
    public bool Estado { get; set; }

    public ICollection<Factura> Facturas { get; set; } = new List<Factura>();
    public ICollection<VentaFarmacia> VentasFarmacia { get; set; } = new List<VentaFarmacia>();
}
