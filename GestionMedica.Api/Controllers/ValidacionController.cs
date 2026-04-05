using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GestionMedica.Aplication.Interfaces;
using GestionMedica.Aplication.DTOs;

namespace GestionMedica.Api.Controllers
{
    [ApiController]
    [Route("api/validacion")]
    [Authorize]
    public class ValidacionController : ControllerBase
    {
        private readonly IValidacionService _validacionService;

        public ValidacionController(IValidacionService validacionService)
        {
            _validacionService = validacionService;
        }

        [HttpPost("consultas/{id}/validar-modificacion")]
        [Authorize(Roles = "Medico,Enfermera,Director")]
        public async Task<ActionResult<ResultadoValidacionDto>> ValidarModificacionConsulta(int id)
        {
            // TODO: Obtener usuarioId y rol del token JWT
            var usuarioId = 1; // Placeholder
            var rol = "Medico"; // Placeholder

            var resultado = await _validacionService.ValidarModificacionAsync(id, usuarioId, rol);
            return Ok(resultado);
        }

        [HttpPost("consultas/{id}/fedeerrata")]
        [Authorize(Roles = "Medico,Enfermera,Director")]
        public async Task<ActionResult> AgregarFeDeErrata(int id, [FromBody] FeDeErrataValidationRequest request)
        {
            try
            {
                // TODO: Obtener usuarioId del token JWT
                var usuarioId = 1; // Placeholder

                await _validacionService.AgregarFeDeErrataAsync(id, usuarioId, request.Motivo);
                return Ok();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("consultas/{id}/puede-editar")]
        [Authorize(Roles = "Medico,Enfermera,Director")]
        public async Task<ActionResult<bool>> PuedeEditarConsulta(int id)
        {
            // TODO: Obtener usuarioId y rol del token JWT
            var usuarioId = 1; // Placeholder
            var rol = "Medico"; // Placeholder

            var puedeEditar = await _validacionService.PuedeEditarConsultaAsync(id, usuarioId, rol);
            return Ok(puedeEditar);
        }

        [HttpGet("atenciones/{id}/puede-editar")]
        [Authorize(Roles = "Medico,Director")]
        public async Task<ActionResult<bool>> PuedeEditarAtencionMedica(int id)
        {
            // TODO: Obtener usuarioId y rol del token JWT
            var usuarioId = 1; // Placeholder
            var rol = "Medico"; // Placeholder

            var puedeEditar = await _validacionService.PuedeEditarAtencionMedicaAsync(id, usuarioId, rol);
            return Ok(puedeEditar);
        }
    }

    public class FeDeErrataValidationRequest
    {
        public string Motivo { get; set; } = string.Empty;
    }
}
