namespace GestionMedica.Domain.Entities;

public class Persona
{
    public int Id { get; set; }
    public required string Nombre { get; set; }
    public required string Apellido { get; set; }
    public required string Ci { get; set; }
    public DateOnly FechaNac { get; set; }
    public required string Direccion { get; set; }
    public required string Telefono { get; set; }
    public required string LugarNacimiento { get; set; }

    public Usuario? Usuario { get; set; }
    public PersonalMedico? PersonalMedico { get; set; }
    public Paciente? Paciente { get; set; }
}
