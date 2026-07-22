using Microsoft.AspNetCore.Mvc;
using UTNGOL.Web.Auth;
using UTNGOL.Web.Services;

namespace UTNGOL.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [AdminRequerido]
    public class BonoController : Controller
    {
        private readonly ApuestasApiService _apuestasApi;

        public BonoController(ApuestasApiService apuestasApi)
        {
            _apuestasApi = apuestasApi;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Aplicar()
        {
            try
            {
                var resultado = await _apuestasApi.AplicarBonoMasivoAsync();
                TempData["SuccessMessage"] = $"Bono aplicado. Usuarios bonificados: {resultado.UsuariosBonificados}. Monto total: {resultado.MontoAplicado}";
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
