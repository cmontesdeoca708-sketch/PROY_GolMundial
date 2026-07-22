using Microsoft.AspNetCore.Mvc;
using UTNGOL.Web.Models.DTOs;
using UTNGOL.Web.Services;

namespace UTNGOL.Web.Controllers
{
    public class EquiposController : BaseController
    {
        private readonly EstadisticasApiService _estadisticasApi;

        public EquiposController(EstadisticasApiService estadisticasApi)
        {
            _estadisticasApi = estadisticasApi;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var equipos = await _estadisticasApi.ObtenerEquiposAsync();
                return View(equipos);
            }
            catch (ApiException ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                return View(new List<EquipoDTO>());
            }
        }
    }
}
