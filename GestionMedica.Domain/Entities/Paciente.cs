namespace GestionMedica.Domain.Entities;

public class Paciente
{
    public int Id { get; set; }
    public int PersonaId { get; set; }
    public required string TipoSangre { get; set; }

    public Persona Persona { get; set; } = null!;
    public ICollection<Consulta> Consultas { get; set; } = new List<Consulta>();
}
