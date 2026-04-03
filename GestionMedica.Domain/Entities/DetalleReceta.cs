namespace GestionMedica.Domain.Entities;

public class DetalleReceta
{
    public int Id { get; set; }
    public int RecetaId { get; set; }
    public int MedicamentoId { get; set; }
    public required string Dosis { get; set; }
    public required string Duracion { get; set; }
    public int CantidadRecetada { get; set; }

    public Receta Receta { get; set; } = null!;
    public Medicamento Medicamento { get; set; } = null!;
}
