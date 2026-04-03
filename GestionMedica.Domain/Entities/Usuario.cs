namespace GestionMedica.Domain.Entities;

public class Usuario
{
    public int Id { get; set; }
    public int PersonaId { get; set; }
    public required string Email { get; set; }

    public Persona Persona { get; set; } = null!;
    public ICollection<UsuarioRol> UsuarioRoles { get; set; } = new List<UsuarioRol>();
    public ICollection<Consulta> Consultas { get; set; } = new List<Consulta>();
    public ICollection<Factura> Facturas { get; set; } = new List<Factura>();
    public ICollection<MovimientoInventario> MovimientosInventario { get; set; } = new List<MovimientoInventario>();
    public ICollection<VentaFarmacia> VentasFarmacia { get; set; } = new List<VentaFarmacia>();
}
