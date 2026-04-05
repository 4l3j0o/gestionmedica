using GestionMedica.Domain.Interfaces;
using GestionMedica.Domain.Entities;
using GestionMedica.Aplication.DTOs;
using GestionMedica.Aplication.Interfaces;
using OfficeOpenXml;
using System.IO;
using System.Linq;

namespace GestionMedica.Aplication.Services;

public class ReporteService : IReporteService
{
    private readonly IConsultaRepository _consultaRepository;
    private readonly IPacienteRepository _pacienteRepository;
    private readonly IFacturaRepository _facturaRepository;
    private readonly IMetodoPagoRepository _metodoPagoRepository;

    public ReporteService(
        IConsultaRepository consultaRepository,
        IPacienteRepository pacienteRepository,
        IFacturaRepository facturaRepository,
        IMetodoPagoRepository metodoPagoRepository)
    {
        _consultaRepository = consultaRepository;
        _pacienteRepository = pacienteRepository;
        _facturaRepository = facturaRepository;
        _metodoPagoRepository = metodoPagoRepository;
    }

    public async Task<DashboardDto> GetDashboardAsync()
    {
        var hoy = DateTime.Today;
        var inicioMes = new DateTime(hoy.Year, hoy.Month, 1);

        var consultas = await _consultaRepository.ObtenerTodosAsync();
        var facturas = await _facturaRepository.ObtenerTodosAsync();

        return new DashboardDto
        {
            TotalConsultasHoy = consultas.Count(c => c.FechaHora.Date == hoy),
            ConsultasPendientes = consultas.Count(c => c.Estado == "Pendiente"),
            PacientesNuevosMes = await CountPacientesNuevosAsync(inicioMes),
            IngresosMes = facturas
                .Where(f => f.FechaEmision >= inicioMes && f.FechaEmision <= hoy)
                .Sum(f => f.MontoTotal),
            ConsultasPorEspecialidad = await GetConsultasPorEspecialidadAsync(),
            IngresosUltimos7Dias = GetIngresosUltimos7Dias(facturas)
        };
    }

    public async Task<decimal> GetIngresosMensualesAsync(int anio)
    {
        var facturas = await _facturaRepository.ObtenerTodosAsync();
        return facturas
            .Where(f => f.FechaEmision.Year == anio)
            .Sum(f => f.MontoTotal);
    }

    public async Task<List<IngresoDiarioDto>> GetIngresosDiariosAsync(int anio, int mes)
    {
        var facturas = await _facturaRepository.ObtenerTodosAsync();
        return facturas
            .Where(f => f.FechaEmision.Year == anio && f.FechaEmision.Month == mes)
            .GroupBy(f => f.FechaEmision.Date)
            .Select(g => new IngresoDiarioDto
            {
                Fecha = g.Key,
                Monto = g.Sum(f => f.MontoTotal)
            })
            .OrderBy(d => d.Fecha)
            .ToList();
    }

    public async Task<List<EspecialidadDemandaDto>> GetEspecialidadesDemandadasAsync(DateTime desde, DateTime hasta)
    {
        var consultas = await _consultaRepository.ObtenerTodosAsync();
        var consultasFiltradas = consultas
            .Where(c => c.FechaHora.Date >= desde.Date && c.FechaHora.Date <= hasta.Date)
            .ToList();

        var total = consultasFiltradas.Count;
        var especialidades = consultasFiltradas
            .GroupBy(c => "General") // TODO: Obtener especialidad real cuando exista la relación
            .Select(g => new EspecialidadDemandaDto
            {
                NombreEspecialidad = g.Key,
                CantidadConsultas = g.Count(),
                Porcentaje = total > 0 ? (decimal)g.Count() / total * 100 : 0
            })
            .OrderByDescending(e => e.CantidadConsultas)
            .ToList();

        return especialidades;
    }

    public async Task<ReporteCitasDto> GetReporteCitasAsync(DateTime desde, DateTime hasta)
    {
        var consultas = await _consultaRepository.ObtenerTodosAsync();
        var consultasFiltradas = consultas
            .Where(c => c.FechaHora.Date >= desde.Date && c.FechaHora.Date <= hasta.Date)
            .ToList();

        var totalCitas = consultasFiltradas.Count;
        var atendidas = consultasFiltradas.Count(c => c.Estado == "Atendido");
        var ausentes = consultasFiltradas.Count(c => c.Estado == "Ausente");
        var canceladas = consultasFiltradas.Count(c => c.Estado == "Cancelado");

        return new ReporteCitasDto
        {
            TotalCitas = totalCitas,
            Atendidas = atendidas,
            Ausentes = ausentes,
            Canceladas = canceladas,
            PorcentajeAsistencia = totalCitas > 0 ? (decimal)atendidas / totalCitas * 100 : 0
        };
    }

    public async Task<ReporteMedicoDto> GetEstadisticasMedicoAsync(int medicoId, DateTime desde, DateTime hasta)
    {
        var consultas = await _consultaRepository.ObtenerTodosAsync();
        var facturas = await _facturaRepository.ObtenerTodosAsync();

        var consultasMedico = consultas
            .Where(c => c.PersonalMedicoId == medicoId && 
                       c.FechaHora.Date >= desde.Date && 
                       c.FechaHora.Date <= hasta.Date)
            .ToList();

        var facturasMedico = facturas
            .Where(f => consultasMedico.Any(c => c.Id == f.ConsultaId))
            .ToList();

        var diasLaborados = consultasMedico
            .Select(c => c.FechaHora.Date)
            .Distinct()
            .Count();

        return new ReporteMedicoDto
        {
            MedicoNombre = "Médico", // TODO: Obtener nombre real
            TotalConsultas = consultasMedico.Count,
            TotalFacturado = facturasMedico.Sum(f => f.MontoTotal),
            PromedioConsultaDiaria = diasLaborados > 0 ? (decimal)consultasMedico.Count / diasLaborados : 0
        };
    }

    public async Task<byte[]> ExportarExcelAsync(string tipo, DateTime desde, DateTime hasta)
    {
        using var package = new ExcelPackage();
        var worksheet = package.Workbook.Worksheets.Add("Reporte");

        if (tipo == "ingresos")
        {
            worksheet.Cells["A1"].Value = "Fecha";
            worksheet.Cells["B1"].Value = "Monto";
            worksheet.Cells["C1"].Value = "Método Pago";

            var ingresos = await GetIngresosDiariosAsync(desde.Year, desde.Month);
            int row = 2;
            foreach (var ingreso in ingresos)
            {
                worksheet.Cells[$"A{row}"].Value = ingreso.Fecha.ToString("yyyy-MM-dd");
                worksheet.Cells[$"B{row}"].Value = ingreso.Monto;
                worksheet.Cells[$"C{row}"].Value = "General"; // TODO: Obtener método real
                row++;
            }
        }
        else if (tipo == "citas")
        {
            worksheet.Cells["A1"].Value = "Fecha";
            worksheet.Cells["B1"].Value = "Paciente";
            worksheet.Cells["C1"].Value = "Estado";

            var reporte = await GetReporteCitasAsync(desde, hasta);
            // TODO: Implementar datos detallados
        }

        worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
        return await package.GetAsByteArrayAsync();
    }

    public async Task<byte[]> ExportarPdfAsync(string tipo, DateTime desde, DateTime hasta)
    {
        // Implementación básica con HTML que puede convertirse a PDF
        string html = "<html><head><style>body{font-family:Arial;}table{border-collapse:width:100%;}th,td{border:1px solid #ddd;padding:8px;}</style></head><body>";
        
        if (tipo == "ingresos")
        {
            html += "<h1>Reporte de Ingresos</h1>";
            html += $"<p>Período: {desde:yyyy-MM-dd} a {hasta:yyyy-MM-dd}</p>";
            
            var ingresos = await GetIngresosDiariosAsync(desde.Year, desde.Month);
            html += "<table><tr><th>Fecha</th><th>Monto</th></tr>";
            
            foreach (var ingreso in ingresos)
            {
                html += $"<tr><td>{ingreso.Fecha:yyyy-MM-dd}</td><td>{ingreso.Monto:C}</td></tr>";
            }
            html += "</table>";
        }
        else if (tipo == "citas")
        {
            html += "<h1>Reporte de Citas</h1>";
            var reporte = await GetReporteCitasAsync(desde, hasta);
            html += $"<p>Total: {reporte.TotalCitas}, Atendidas: {reporte.Atendidas}, Ausentes: {reporte.Ausentes}</p>";
        }
        
        html += "</body></html>";

        return System.Text.Encoding.UTF8.GetBytes(html);
    }

    private async Task<int> CountPacientesNuevosAsync(DateTime desde)
    {
        var pacientes = await _pacienteRepository.ObtenerTodosAsync();
        // TODO: Implementar lógica real para contar pacientes nuevos
        return pacientes.Count();
    }

    private async Task<List<ConsultaPorEspecialidadDto>> GetConsultasPorEspecialidadAsync()
    {
        var consultas = await _consultaRepository.ObtenerTodosAsync();
        // TODO: Implementar lógica real con especialidades
        return new List<ConsultaPorEspecialidadDto>
        {
            new() { Especialidad = "Medicina General", Cantidad = 10 },
            new() { Especialidad = "Pediatría", Cantidad = 5 },
            new() { Especialidad = "Cardiología", Cantidad = 3 }
        };
    }

    private List<IngresoDiarioDto> GetIngresosUltimos7Dias(List<Factura> facturas)
    {
        var hace7Dias = DateTime.Today.AddDays(-7);
        
        return facturas
            .Where(f => f.FechaEmision >= hace7Dias)
            .GroupBy(f => f.FechaEmision.Date)
            .Select(g => new IngresoDiarioDto
            {
                Fecha = g.Key,
                Monto = g.Sum(f => f.MontoTotal)
            })
            .OrderBy(d => d.Fecha)
            .ToList();
    }
}
