namespace GestionMedica.Domain.Entities;

public class MovimientoInventario
{
    public int Id { get; set; }
    public int LoteId { get; set; }
    public int UsuarioId { get; set; }
    public required string TipoMovimiento { get; set; }
    public int Cantidad { get; set; }
    public DateTime FechaHora { get; set; }
    public required string Motivo { get; set; }

    public Lote Lote { get; set; } = null!;
    public Usuario Usuario { get; set; } = null!;
}
