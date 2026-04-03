namespace GestionMedica.Domain.Entities;

public class AtencionMedica
{
    public int Id { get; set; }
    public int ConsultaId { get; set; }
    public int PersonalMedicoId { get; set; }
    public required string MotivoConsulta { get; set; }
    public required string Sintomas { get; set; }
    public required string Tratamiento { get; set; }
    public DateTime FechaHora { get; set; }

    // Propiedades de navegación
    public Consulta Consulta { get; set; } = null!;
    public PersonalMedico PersonalMedico { get; set; } = null!;
    public ICollection<DiagnosticoAtencion> DiagnosticosAtencion { get; set; } = new List<DiagnosticoAtencion>();
    public ICollection<Receta> Recetas { get; set; } = new List<Receta>();
}
