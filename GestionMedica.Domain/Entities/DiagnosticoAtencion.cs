namespace GestionMedica.Domain.Entities;

public class DiagnosticoAtencion
{
    public int Id { get; set; }
    public int AtencionMedicaId { get; set; }
    public int DiagnosticoId { get; set; }

    public AtencionMedica AtencionMedica { get; set; } = null!;
    public Diagnostico Diagnostico { get; set; } = null!;
}
