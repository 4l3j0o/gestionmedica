namespace GestionMedica.Domain.Entities;

public class Receta
{
    public int Id { get; set; }
    public int AtencionMedicaId { get; set; }
    public DateTime FechaEmision { get; set; }
    public required string IndicacionesGenerales { get; set; }

    public AtencionMedica AtencionMedica { get; set; } = null!;
    public ICollection<DetalleReceta> DetallesReceta { get; set; } = new List<DetalleReceta>();
}
