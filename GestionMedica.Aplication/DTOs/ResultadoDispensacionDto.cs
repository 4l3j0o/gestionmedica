namespace GestionMedica.Aplication.DTOs;

public class ResultadoDispensacionDto
{
    public bool Exitoso { get; set; }
    public string Mensaje { get; set; } = string.Empty;
    public List<string> MedicamentosFaltantes { get; set; } = new();
}
