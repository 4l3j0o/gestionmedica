namespace GestionMedica.Aplication.DTOs;

public class AlertasInventarioDto
{
    public List<AlertaStockDto> AlertasStockBajo { get; set; } = new();
    public List<AlertaVencimientoDto> AlertasVencimiento { get; set; } = new();
}

public class AlertaStockDto
{
    public int MedicamentoId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int StockActual { get; set; }
    public int StockMinimo { get; set; }
    public string UbicacionFisica { get; set; } = string.Empty;
}

public class AlertaVencimientoDto
{
    public int MedicamentoId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public DateTime FechaVencimiento { get; set; }
    public int DiasRestantes { get; set; }
    public string UbicacionFisica { get; set; } = string.Empty;
}
