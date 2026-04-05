namespace GestionMedica.Aplication.DTOs;

public class RecetaPendienteDto
{
    public int RecetaId { get; set; }
    public string PacienteNombre { get; set; } = string.Empty;
    public string MedicoNombre { get; set; } = string.Empty;
    public DateTime FechaEmision { get; set; }
    public List<ItemRecetaDto> Items { get; set; } = new();
}

public class ItemRecetaDto
{
    public string MedicamentoNombre { get; set; } = string.Empty;
    public string UbicacionFisica { get; set; } = string.Empty;
    public int CantidadPrescrita { get; set; }
    public int StockActual { get; set; }
}
