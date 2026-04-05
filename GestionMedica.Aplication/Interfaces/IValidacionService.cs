using GestionMedica.Aplication.DTOs;

namespace GestionMedica.Aplication.Interfaces;

public interface IValidacionService
{
    Task<bool> PuedeEditarConsultaAsync(int consultaId, int usuarioId, string rol);
    Task<bool> PuedeEditarAtencionMedicaAsync(int atencionId, int usuarioId, string rol);
    Task<ResultadoValidacionDto> ValidarModificacionAsync(int consultaId, int usuarioId, string rol);
    Task AgregarFeDeErrataAsync(int consultaId, int usuarioId, string motivo);
}
