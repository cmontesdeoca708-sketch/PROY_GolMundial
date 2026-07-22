using Microsoft.AspNetCore.Mvc;
using UTNGOL.Web.Auth;
using UTNGOL.Web.Models.DTOs;
using UTNGOL.Web.Services;

namespace UTNGOL.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [AdminRequerido]
    public class ResolucionController : Controller
    {
        private readonly EstadisticasApiService _estadisticasApi;
        private readonly ApuestasApiService _apuestasApi;

        public ResolucionController(EstadisticasApiService estadisticasApi, ApuestasApiService apuestasApi)
        {
            _estadisticasApi = estadisticasApi;
            _apuestasApi = apuestasApi;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var partidos = await _estadisticasApi.ObtenerPartidosAsync("FINALIZADO");
                return View(partidos);
            }
            catch (ApiException ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                return View(new List<PartidoDTO>());
            }
        }

        [HttpPost]
        public async Task<IActionResult> TerminarEvento(int partidoId, int golesLocal, int golesVisitante, string resultadoFinal)
        {
            try
            {
                var dto = new ResultadoOficialDTO
                {
                    PartidoId = partidoId,
                    GolesLocal = golesLocal,
                    GolesVisitante = golesVisitante,
                    ResultadoFinal = resultadoFinal
                };

                await _apuestasApi.LiquidarPartidoAsync(dto);
                return RedirectToAction(nameof(Index));
            }
            catch (ApiException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
