namespace GestionMedica.Domain.Entities;

public class PersonalMedico
{
    public int Id { get; set; }
    public int PersonaId { get; set; }
    public int AniosExperiencia { get; set; }

    public Persona Persona { get; set; } = null!;
    public ICollection<MedicoEspecialidad> MedicoEspecialidades { get; set; } = new List<MedicoEspecialidad>();
    public ICollection<Consulta> Consultas { get; set; } = new List<Consulta>();
    public ICollection<Triaje> Triajes { get; set; } = new List<Triaje>();
    public ICollection<AtencionMedica> AtencionesMedicas { get; set; } = new List<AtencionMedica>();
}
