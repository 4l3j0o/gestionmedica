namespace GestionMedica.Domain.Entities;

public class Rol
{
    public int Id { get; set; }
    public required string Nombre { get; set; }

    public ICollection<UsuarioRol> UsuarioRoles { get; set; } = new List<UsuarioRol>();
}
