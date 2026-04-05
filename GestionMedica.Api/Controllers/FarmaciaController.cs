using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GestionMedica.Aplication.Interfaces;
using GestionMedica.Aplication.DTOs;

namespace GestionMedica.Api.Controllers
{
    [ApiController]
    [Route("api/farmacia")]
    [Authorize]
    public class FarmaciaController : ControllerBase
    {
        private readonly IFarmaciaService _farmaciaService;

        public FarmaciaController(IFarmaciaService farmaciaService)
        {
            _farmaciaService = farmaciaService;
        }

        [HttpGet("recetas-pendientes")]
        [Authorize(Roles = "Farmaceutico,Director")]
        public async Task<ActionResult<IEnumerable<RecetaPendienteDto>>> GetRecetasPendientes()
        {
            var recetas = await _farmaciaService.GetRecetasPendientesAsync();
            return Ok(recetas);
        }

        [HttpPost("recetas/{id}/dispensar")]
        [Authorize(Roles = "Farmaceutico")]
        public async Task<ActionResult<ResultadoDispensacionDto>> DispensarReceta(int id, [FromBody] DispensarRequest request)
        {
            var resultado = await _farmaciaService.ValidarEntregaAsync(id, request.FarmaceuticoId);
            return Ok(resultado);
        }

        [HttpGet("alertas-inventario")]
        [Authorize(Roles = "Farmaceutico,Director")]
        public async Task<ActionResult<AlertasInventarioDto>> GetAlertasInventario()
        {
            var alertas = await _farmaciaService.GetAlertasInventarioAsync();
            return Ok(alertas);
        }

        [HttpGet("medicamentos/stock")]
        [Authorize(Roles = "Farmaceutico,Director")]
        public async Task<ActionResult> GetStockMedicamentos()
        {
            // Implementación básica - se puede expandir
            return Ok("Endpoint para consultar stock de medicamentos");
        }
    }

    public class DispensarRequest
    {
        public int FarmaceuticoId { get; set; }
    }
}
