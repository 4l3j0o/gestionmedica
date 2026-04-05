using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GestionMedica.Aplication.Interfaces;
using GestionMedica.Aplication.DTOs;

namespace GestionMedica.Api.Controllers
{
    [ApiController]
    [Route("api/agenda")]
    [Authorize]
    public class AgendaController : ControllerBase
    {
        private readonly IAgendaService _agendaService;

        public AgendaController(IAgendaService agendaService)
        {
            _agendaService = agendaService;
        }

        [HttpGet("dia")]
        [Authorize(Roles = "Secretaria,Medico,Director")]
        public async Task<ActionResult<AgendaDiariaDto>> GetAgendaDiaria([FromQuery] DateTime fecha, [FromQuery] int? medicoId)
        {
            var agenda = await _agendaService.GetAgendaDiariaAsync(fecha, medicoId);
            return Ok(agenda);
        }

        [HttpGet("horarios-disponibles")]
        [Authorize(Roles = "Secretaria,Director")]
        public async Task<ActionResult<List<HorarioDisponibleDto>>> GetHorariosDisponibles([FromQuery] int medicoId, [FromQuery] DateTime fecha)
        {
            var horarios = await _agendaService.GetHorariosDisponiblesAsync(medicoId, fecha);
            return Ok(horarios);
        }

        [HttpPut("consultas/{id}/estado")]
        [Authorize(Roles = "Secretaria,Enfermera,Medico")]
        public async Task<ActionResult> ActualizarEstadoConsulta(int id, [FromBody] ActualizarEstadoRequest request)
        {
            try
            {
                // TODO: Implementar actualización de estado
                return Ok();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("consultas/{id}/cancelar")]
        [Authorize(Roles = "Secretaria,Director")]
        public async Task<ActionResult> CancelarCita(int id, [FromBody] CancelarCitaRequest request)
        {
            try
            {
                await _agendaService.CancelarCitaAsync(id, request.Motivo, request.ViaWhatsApp);
                return Ok();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("consultas/{id}/inasistencia")]
        [Authorize(Roles = "Secretaria,Director")]
        public async Task<ActionResult> RegistrarInasistencia(int id)
        {
            try
            {
                await _agendaService.RegistrarInasistenciaAsync(id);
                return Ok();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("alertas-recepcion")]
        [Authorize(Roles = "Secretaria,Director")]
        public async Task<ActionResult<List<NotificacionDto>>> GetAlertasRecepcion()
        {
            var alertas = await _agendaService.GetAlertasRecepcionAsync();
            return Ok(alertas);
        }
    }

    public class ActualizarEstadoRequest
    {
        public string NuevoEstado { get; set; } = string.Empty;
    }

    public class CancelarCitaRequest
    {
        public string Motivo { get; set; } = string.Empty;
        public bool ViaWhatsApp { get; set; }
    }
}
