namespace GestionMedica.Aplication.DTOs;

public class CuentaVisitaDto
{
    public int CuentaId { get; set; }
    public string PacienteNombre { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public List<ItemCuentaDto> Items { get; set; } = new();
    public decimal Total { get; set; }
}

public class ItemCuentaDto
{
    public string Concepto { get; set; } = string.Empty;
    public decimal Monto { get; set; }
    public string Tipo { get; set; } = string.Empty;
}

public class ReciboPagoDto
{
    public string NumeroRecibo { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public string PacienteNombre { get; set; } = string.Empty;
    public string MedicoNombre { get; set; } = string.Empty;
    public List<ItemCuentaDto> Items { get; set; } = new();
    public decimal Total { get; set; }
    public string MetodoPago { get; set; } = string.Empty;
}

public enum TipoItem
{
    ConsultaBase = 1,
    Derivacion = 2,
    Procedimiento = 3,
    Medicamento = 4
}
