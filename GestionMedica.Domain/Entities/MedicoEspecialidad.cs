namespace GestionMedica.Domain.Entities;

public class MedicoEspecialidad
{
    public int Id { get; set; }
    public int EspecialidadId { get; set; }
    public int PersonalMedicoId { get; set; }

    // Propiedades de navegación
    public Especialidad Especialidad { get; set; } = null!;
    public PersonalMedico PersonalMedico { get; set; } = null!;
}
