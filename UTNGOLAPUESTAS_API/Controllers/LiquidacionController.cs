using Microsoft.AspNetCore.Mvc;
using ProyectoUTNGOLApi.DTOs;
using ProyectoUTNGOLApi.Services;

namespace ProyectoUTNGOLApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LiquidacionController : ControllerBase
    {
        private readonly ILiquidacionService _service;

        public LiquidacionController(ILiquidacionService service)
        {
            _service = service;
        }

        /// <summary>
        /// Termina un evento: liquida todas las apuestas pendientes del partido
        /// y acredita los premios a los ganadores.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Liquidar(ResultadoOficialDTO dto)
        {
            await _service.LiquidarPartidoAsync(dto.PartidoId, dto.ResultadoFinal);
            return Ok(new { mensaje = "Partido liquidado correctamente." });
        }
    }
}
