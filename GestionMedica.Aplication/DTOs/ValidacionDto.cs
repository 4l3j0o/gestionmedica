namespace GestionMedica.Aplication.DTOs;

public class ResultadoValidacionDto
{
    public bool Permitido { get; set; }
    public string Mensaje { get; set; } = string.Empty;
    public bool RequiereFeDeErrata { get; set; }
    public string? MotivoBloqueo { get; set; }
}

public class FeDeErrataDto
{
    public int ConsultaId { get; set; }
    public string UsuarioNombre { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
    public string Motivo { get; set; } = string.Empty;
    public DateTime FechaRegistro { get; set; }
}
