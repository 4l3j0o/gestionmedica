namespace GestionMedica.Domain.Entities;

public class Consulta
{
    public int Id { get; set; }
    public int PacienteId { get; set; }
    public int PersonalMedicoId { get; set; }
    public int UsuarioId { get; set; }
    public DateTime FechaHora { get; set; }
    public required string Estado { get; set; }
    public decimal Precio { get; set; }

    // Propiedades de navegación
    public Paciente Paciente { get; set; } = null!;
    public PersonalMedico PersonalMedico { get; set; } = null!;
    public Usuario Usuario { get; set; } = null!;
    
    // One-to-One dependencies
    public Factura? Factura { get; set; }
    public Triaje? Triaje { get; set; }
    public AtencionMedica? AtencionMedica { get; set; }
}
