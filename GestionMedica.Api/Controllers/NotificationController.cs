using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace GestionMedica.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationController : ControllerBase
    {
        [HttpPost("whatsapp")]
        public async Task<IActionResult> EnviarWhatsApp(string telefono, string mensaje)
        {
            // MOCK WhatsApp integration
            // En un futuro se puede integrar Twilio u otro proveedor
            await Task.Delay(500); // Simulando peticion
            return Ok(new { success = true, mensaje = $"Mensaje enviado correctamente a {telefono}" });
        }
    }
}
