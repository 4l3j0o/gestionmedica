namespace GestionMedica.Domain.Entities;

public class Triaje
{
    public int Id { get; set; }
    public int ConsultaId { get; set; }
    public int PersonalMedicoId { get; set; }
    public required string Presion { get; set; }
    public decimal Peso { get; set; }
    public decimal Talla { get; set; }
    public decimal IMC { get; set; }
    public required string Saturacion { get; set; }
    public int FrecuenciaCardiaca { get; set; }
    public decimal Temperatura { get; set; }
    public required string Observaciones { get; set; }
    public DateTime FechaHora { get; set; }
    public Consulta Consulta { get; set; } = null!;
    public PersonalMedico PersonalMedico { get; set; } = null!;
}
