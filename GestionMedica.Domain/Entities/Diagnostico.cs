namespace GestionMedica.Domain.Entities;

public class Diagnostico
{
    public int Id { get; set; }
    public required string Descripcion { get; set; }

    // Propiedades de navegación
    public ICollection<DiagnosticoAtencion> DiagnosticosAtencion { get; set; } = new List<DiagnosticoAtencion>();
}
