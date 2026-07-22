using Microsoft.AspNetCore.Mvc;
using ProyectoUTNGOLApi.Services;

namespace ProyectoUTNGOLApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BonoController : ControllerBase
    {
        private readonly IBonoService _service;

        public BonoController(IBonoService service)
        {
            _service = service;
        }

        /// <summary>
        /// Aplica el bono anti-bancarrota a todos los usuarios Cliente con saldo = 0.
        /// Solo para Admin.
        /// </summary>
        [HttpPost("aplicar-masivo")]
        public async Task<IActionResult> AplicarBonoMasivo()
        {
            var resultado = await _service.AplicarBonoMasivoAsync();
            return Ok(resultado);
        }
    }
}
