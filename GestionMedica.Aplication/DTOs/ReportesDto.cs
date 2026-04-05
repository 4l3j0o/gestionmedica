namespace GestionMedica.Aplication.DTOs;

public class DashboardDto
{
    public int TotalConsultasHoy { get; set; }
    public int ConsultasPendientes { get; set; }
    public int PacientesNuevosMes { get; set; }
    public decimal IngresosMes { get; set; }
    public List<ConsultaPorEspecialidadDto> ConsultasPorEspecialidad { get; set; } = new();
    public List<IngresoDiarioDto> IngresosUltimos7Dias { get; set; } = new();
}

public class ConsultaPorEspecialidadDto
{
    public string Especialidad { get; set; } = string.Empty;
    public int Cantidad { get; set; }
}

public class IngresoDiarioDto
{
    public DateTime Fecha { get; set; }
    public decimal Monto { get; set; }
}

public class ReporteIngresosDto
{
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
    public decimal TotalIngresos { get; set; }
    public List<IngresoPorMetodoDto> IngresosPorMetodo { get; set; } = new();
    public List<IngresoDiarioDto> IngresosDiarios { get; set; } = new();
}

public class ReporteConsultasDto
{
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
    public int TotalConsultas { get; set; }
    public List<ConsultaReporteDto> Consultas { get; set; } = new();
}

public class ConsultaReporteDto
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; }
    public string Paciente { get; set; } = string.Empty;
    public string Medico { get; set; } = string.Empty;
    public string Especialidad { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public decimal Monto { get; set; }
}

public class IngresoPorMetodoDto
{
    public string MetodoPago { get; set; } = string.Empty;
    public decimal Monto { get; set; }
    public int Cantidad { get; set; }
}

// DTOs adicionales faltantes
public class PeriodoIngresoDto
{
    public string Periodo { get; set; } = string.Empty;
    public decimal TotalIngresado { get; set; }
    public int CantidadFacturas { get; set; }
}

public class ReporteEspecialidadesDto
{
    public List<EspecialidadDemandaDto> Especialidades { get; set; } = new();
}

public class EspecialidadDemandaDto
{
    public string NombreEspecialidad { get; set; } = string.Empty;
    public int CantidadConsultas { get; set; }
    public decimal Porcentaje { get; set; }
}

public class ReporteCitasDto
{
    public int TotalCitas { get; set; }
    public int Atendidas { get; set; }
    public int Ausentes { get; set; }
    public int Canceladas { get; set; }
    public decimal PorcentajeAsistencia { get; set; }
}

public class ReporteMedicoDto
{
    public string MedicoNombre { get; set; } = string.Empty;
    public int TotalConsultas { get; set; }
    public decimal TotalFacturado { get; set; }
    public decimal PromedioConsultaDiaria { get; set; }
}
