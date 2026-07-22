using Microsoft.AspNetCore.Mvc;
using ProyectoUTNGOLApi.Services;

namespace ProyectoUTNGOLApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BilleteraController : ControllerBase
    {
        private readonly IBilleteraService _service;

        public BilleteraController(
            IBilleteraService service)
        {
            _service = service;
        }

        [HttpGet("{usuarioId}")]
        public async Task<IActionResult> ObtenerBilletera(int usuarioId)
        {
            var billetera =
                await _service.ObtenerBilleteraAsync(usuarioId);

            if (billetera == null)
                return NotFound();

            return Ok(billetera);
        }
    }
}
