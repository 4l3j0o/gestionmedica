using GestionMedica.Aplication.DTOs;
using GestionMedica.Aplication.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GestionMedica.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonaController : ControllerBase
    {
        private readonly PersonaService _service;

        public PersonaController(PersonaService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Crear(PersonaDTO dto)
        {
            await _service.Crear(dto);
            return Ok();
        }
    }
}
