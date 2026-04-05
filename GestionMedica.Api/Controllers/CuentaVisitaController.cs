using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GestionMedica.Aplication.Interfaces;
using GestionMedica.Aplication.DTOs;

namespace GestionMedica.Api.Controllers
{
    [ApiController]
    [Route("api/cuentas-visita")]
    [Authorize]
    public class CuentaVisitaController : ControllerBase
    {
        private readonly ICuentaVisitaService _cuentaVisitaService;

        public CuentaVisitaController(ICuentaVisitaService cuentaVisitaService)
        {
            _cuentaVisitaService = cuentaVisitaService;
        }

        [HttpGet("consulta/{consultaId}")]
        [Authorize(Roles = "Secretaria,Director")]
        public async Task<ActionResult<CuentaVisitaDto>> GetCuentaByConsulta(int consultaId)
        {
            try
            {
                var cuenta = await _cuentaVisitaService.GetCuentaByConsultaAsync(consultaId);
                return Ok(cuenta);
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost("{id}/agregar-item")]
        [Authorize(Roles = "Secretaria,Director")]
        public async Task<ActionResult> AgregarItem(int id, [FromBody] AgregarItemRequest request)
        {
            try
            {
                await _cuentaVisitaService.AgregarItemAsync(id, request.Concepto, request.Monto, request.Tipo);
                return Ok();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("{id}/registrar-cobro")]
        [Authorize(Roles = "Secretaria,Director")]
        public async Task<ActionResult<ReciboPagoDto>> RegistrarCobro(int id, [FromBody] RegistrarCobroRequest request)
        {
            try
            {
                var recibo = await _cuentaVisitaService.RegistrarCobroAsync(id, request.MetodoPago);
                return Ok(recibo);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}/recibo")]
        [Authorize(Roles = "Secretaria,Director")]
        public async Task<ActionResult> GetRecibo(int id)
        {
            // Implementación básica - se puede expandir
            return Ok("Endpoint para obtener recibo");
        }
    }

    public class AgregarItemRequest
    {
        public string Concepto { get; set; } = string.Empty;
        public decimal Monto { get; set; }
        public TipoItem Tipo { get; set; }
    }

    public class RegistrarCobroRequest
    {
        public string MetodoPago { get; set; } = string.Empty;
    }
}
