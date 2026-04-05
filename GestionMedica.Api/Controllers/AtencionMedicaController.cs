using System;
using System.Threading.Tasks;
using GestionMedica.Aplication.DTOs;
using GestionMedica.Aplication.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GestionMedica.Domain.Interfaces;
using GestionMedica.Domain.Entities;

namespace GestionMedica.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AtencionMedicaController : ControllerBase
    {
        private readonly AtencionMedicaService _service;
        private readonly IAtencionMedicaRepository _atencionRepository;
        private readonly IConsultaRepository _consultaRepository;

        public AtencionMedicaController(
            AtencionMedicaService service,
            IAtencionMedicaRepository atencionRepository,
            IConsultaRepository consultaRepository)
        {
            _service = service;
            _atencionRepository = atencionRepository;
            _consultaRepository = consultaRepository;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            var result = await _service.ObtenerTodos();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var result = await _service.ObtenerPorId(id);
            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Crear(AtencionMedicaDTO dto)
        {
            try
            {
                await _service.Crear(dto);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT eliminado/bloqueado - no se permite edición directa
        // [HttpPut("{id}")]
        // public async Task<IActionResult> Actualizar(int id, AtencionMedicaDTO dto)

        [HttpPost("{id}/fe-de-errata")]
        [Authorize(Roles = "Medico,Director")]
        public async Task<IActionResult> CrearFeDeErrata(int id, [FromBody] FeDeErrataRequest request)
        {
            try
            {
                // Obtener atención original
                var atencionOriginal = await _atencionRepository.ObtenerPorIdAsync(id);
                if (atencionOriginal == null)
                {
                    return NotFound("Atención médica no encontrada");
                }

                // Crear nueva atención como fe de errata
                var nuevaAtencion = new AtencionMedica
                {
                    ConsultaId = atencionOriginal.ConsultaId,
                    PersonalMedicoId = atencionOriginal.PersonalMedicoId,
                    MotivoConsulta = request.MotivoConsulta,
                    Sintomas = request.Sintomas,
                    Tratamiento = request.Tratamiento,
                    FechaHora = DateTime.Now,
                    EsFeDeErrata = true,
                    AtencionOriginalId = atencionOriginal.Id
                };

                await _atencionRepository.CrearAsync(nuevaAtencion);

                // Actualizar consulta para que apunte a la nueva atención
                var consulta = await _consultaRepository.ObtenerPorIdAsync(atencionOriginal.ConsultaId);
                if (consulta != null)
                {
                    // TODO: Implementar lógica para actualizar la referencia
                    // Por ahora, solo creamos la fe de errata
                }

                return Ok("Fe de errata creada exitosamente");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            try
            {
                await _service.Eliminar(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }

    public class FeDeErrataRequest
    {
        public string MotivoConsulta { get; set; } = string.Empty;
        public string Sintomas { get; set; } = string.Empty;
        public string Tratamiento { get; set; } = string.Empty;
    }
}