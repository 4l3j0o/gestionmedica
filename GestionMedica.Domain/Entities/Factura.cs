namespace GestionMedica.Domain.Entities;

public class Factura
{
    public int Id { get; set; }
    public int ConsultaId { get; set; }
    public int UsuarioId { get; set; }
    public int MetodoPagoId { get; set; }
    public required string RazonSocial { get; set; }
    public required string NitCi { get; set; }
    public decimal MontoTotal { get; set; }
    public DateTime FechaEmision { get; set; }
    public required string NroFactura { get; set; }
    public required string Estado { get; set; }

    // Propiedades de navegación
    public Consulta Consulta { get; set; } = null!;
    public Usuario Usuario { get; set; } = null!;
    public MetodoPago MetodoPago { get; set; } = null!;
}
