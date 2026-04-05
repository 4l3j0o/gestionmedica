using GestionMedica.Aplication.DTOs;

namespace GestionMedica.Aplication.Interfaces;

public interface IReporteService
{
    Task<DashboardDto> GetDashboardAsync();
    Task<decimal> GetIngresosMensualesAsync(int anio);
    Task<List<IngresoDiarioDto>> GetIngresosDiariosAsync(int anio, int mes);
    Task<List<EspecialidadDemandaDto>> GetEspecialidadesDemandadasAsync(DateTime desde, DateTime hasta);
    Task<ReporteCitasDto> GetReporteCitasAsync(DateTime desde, DateTime hasta);
    Task<ReporteMedicoDto> GetEstadisticasMedicoAsync(int medicoId, DateTime desde, DateTime hasta);
    Task<byte[]> ExportarExcelAsync(string tipo, DateTime desde, DateTime hasta);
    Task<byte[]> ExportarPdfAsync(string tipo, DateTime desde, DateTime hasta);
}
