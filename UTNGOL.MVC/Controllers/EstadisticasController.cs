using Microsoft.AspNetCore.Mvc;
using UTNGOL.Web.Services;

namespace UTNGOL.Web.Controllers
{
    public class EstadisticasController : BaseController
    {
        private readonly EstadisticasApiService _estadisticasApi;

        public EstadisticasController(EstadisticasApiService estadisticasApi)
        {
            _estadisticasApi = estadisticasApi;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var partidos = await _estadisticasApi.ObtenerPartidosAsync();
                var sedes = await _estadisticasApi.ObtenerSedesAsync();
                var grupos = await _estadisticasApi.ObtenerGruposAsync();
                
                ViewBag.Sedes = sedes;
                ViewBag.Grupos = grupos;

                return View(partidos);
            }
            catch (ApiException ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                return View();
            }
        }
    }
}
