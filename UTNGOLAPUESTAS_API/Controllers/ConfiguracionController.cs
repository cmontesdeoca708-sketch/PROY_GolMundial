using Microsoft.AspNetCore.Mvc;
using ProyectoUTNGOLApi.Data;

namespace ProyectoUTNGOLApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConfiguracionController : ControllerBase
    {
        private readonly ApuestasDbContext _context;

        public ConfiguracionController(
            ApuestasDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult ObtenerConfiguracion()
        {
            return Ok(_context.ConfiguracionesSistema);
        }
    }
}
