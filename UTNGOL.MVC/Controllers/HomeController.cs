using Microsoft.AspNetCore.Mvc;
using UTNGOL.Web.Services;

namespace UTNGOL.Web.Controllers
{
    public class HomeController : BaseController
    {
        private readonly EstadisticasApiService _estadisticasApi;

        public HomeController(EstadisticasApiService estadisticasApi)
        {
            _estadisticasApi = estadisticasApi;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var partidos = await _estadisticasApi.ObtenerPartidosAsync();
                var proximos = partidos
                    .Where(p => p.Estado == "PROGRAMADO")
                    .OrderBy(p => p.FechaHoraUtc)
                    .Take(5)
                    .ToList();

                ViewBag.UsuarioActual = UsuarioActual;
                return View(proximos);
            }
            catch (ApiException ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                return View(new List<Models.DTOs.PartidoDTO>());
            }
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}
