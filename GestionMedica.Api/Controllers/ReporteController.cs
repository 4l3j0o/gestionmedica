using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GestionMedica.Aplication.Interfaces;
using GestionMedica.Aplication.DTOs;

namespace GestionMedica.Api.Controllers
{
    [ApiController]
    [Route("api/reportes")]
    [Authorize]
    public class ReporteController : ControllerBase
    {
        private readonly IReporteService _reporteService;

        public ReporteController(IReporteService reporteService)
        {
            _reporteService = reporteService;
        }

        [HttpGet("dashboard")]
        [Authorize(Roles = "Director,Administrador")]
        public async Task<ActionResult<DashboardDto>> GetDashboard()
        {
            var dashboard = await _reporteService.GetDashboardAsync();
            return Ok(dashboard);
        }

        [HttpGet("ingresos/mensual")]
        [Authorize(Roles = "Director,Encargado")]
        public async Task<ActionResult<decimal>> GetIngresosMensuales([FromQuery] int anio)
        {
            var ingresos = await _reporteService.GetIngresosMensualesAsync(anio);
            return Ok(ingresos);
        }

        [HttpGet("ingresos/diario")]
        [Authorize(Roles = "Director,Encargado")]
        public async Task<ActionResult<List<IngresoDiarioDto>>> GetIngresosDiarios(
            [FromQuery] int anio, 
            [FromQuery] int mes)
        {
            var ingresos = await _reporteService.GetIngresosDiariosAsync(anio, mes);
            return Ok(ingresos);
        }

        [HttpGet("especialidades")]
        [Authorize(Roles = "Director,Encargado")]
        public async Task<ActionResult<List<EspecialidadDemandaDto>>> GetEspecialidadesDemandadas(
            [FromQuery] DateTime desde, 
            [FromQuery] DateTime hasta)
        {
            var especialidades = await _reporteService.GetEspecialidadesDemandadasAsync(desde, hasta);
            return Ok(especialidades);
        }

        [HttpGet("citas")]
        [Authorize(Roles = "Secretaria,Director,Encargado")]
        public async Task<ActionResult<ReporteCitasDto>> GetReporteCitas(
            [FromQuery] DateTime desde, 
            [FromQuery] DateTime hasta)
        {
            var reporte = await _reporteService.GetReporteCitasAsync(desde, hasta);
            return Ok(reporte);
        }

        [HttpGet("medico/{id}")]
        [Authorize(Roles = "Medico,Director")]
        public async Task<ActionResult<ReporteMedicoDto>> GetEstadisticasMedico(
            int id,
            [FromQuery] DateTime desde, 
            [FromQuery] DateTime hasta)
        {
            var estadisticas = await _reporteService.GetEstadisticasMedicoAsync(id, desde, hasta);
            return Ok(estadisticas);
        }

        [HttpGet("exportar/excel")]
        [Authorize(Roles = "Director,Encargado")]
        public async Task<IActionResult> ExportarExcel(
            [FromQuery] string tipo,
            [FromQuery] DateTime desde, 
            [FromQuery] DateTime hasta)
        {
            var excelBytes = await _reporteService.ExportarExcelAsync(tipo, desde, hasta);

            return File(
                excelBytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"reporte_{tipo}_{DateTime.Now:yyyyMMdd}.xlsx"
            );
        }

        [HttpGet("exportar/pdf")]
        [Authorize(Roles = "Director,Encargado")]
        public async Task<IActionResult> ExportarPdf(
            [FromQuery] string tipo,
            [FromQuery] DateTime desde, 
            [FromQuery] DateTime hasta)
        {
            var pdfBytes = await _reporteService.ExportarPdfAsync(tipo, desde, hasta);

            return File(
                pdfBytes,
                "application/pdf",
                $"reporte_{tipo}_{DateTime.Now:yyyyMMdd}.pdf"
            );
        }
    }
}
