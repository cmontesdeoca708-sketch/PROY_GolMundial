using Microsoft.AspNetCore.Mvc;
using ProyectoUTNGOLApi.Services;


namespace ProyectoUTNGOLApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RankingController : ControllerBase
    {
        private readonly IRankingService _service;

        public RankingController(IRankingService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerRanking()
        {
            var ranking =
                await _service.ObtenerRankingAsync();

            return Ok(ranking);
        }
    }
}
