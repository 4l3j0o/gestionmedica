namespace GestionMedica.Domain.Entities;

public class Especialidad
{
    public int Id { get; set; }
    public required string Nombre { get; set; }

    // Propiedades de navegación
    public ICollection<MedicoEspecialidad> MedicoEspecialidades { get; set; } = new List<MedicoEspecialidad>();
}
