using GestionMedica.Aplication.DTOs;

namespace GestionMedica.Aplication.Interfaces;

public interface IFarmaciaService
{
    Task<IEnumerable<RecetaPendienteDto>> GetRecetasPendientesAsync();
    Task<ResultadoDispensacionDto> ValidarEntregaAsync(int recetaId, int farmaceuticoId);
    Task<AlertasInventarioDto> GetAlertasInventarioAsync();
}
