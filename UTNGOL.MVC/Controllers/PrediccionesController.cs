using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using UTNGOL.Web.Auth;
using UTNGOL.Web.Services;

namespace UTNGOL.Web.Controllers
{
    [ClienteRequerido]
    public class PrediccionesController : BaseController
    {
        private readonly ApuestasApiService _apuestasApi;

        public PrediccionesController(ApuestasApiService apuestasApi)
        {
            _apuestasApi = apuestasApi;
        }

        public async Task<IActionResult> Index()
        {
            var usuario = UsuarioActual;
            if (usuario == null) return RedirectToAction("Login", "Cuenta");

            try
            {
                var predicciones = await _apuestasApi.ObtenerPrediccionesDeUsuarioAsync(usuario.Id);
                
                // Refrescar saldo
                var billetera = await _apuestasApi.ObtenerBilleteraAsync(usuario.Id);
                if (billetera.TryGetProperty("saldo", out var saldoProp))
                {
                    usuario.Saldo = saldoProp.GetDecimal();
                    HttpContext.Session.SetUsuario(usuario);
                }
                
                ViewBag.UsuarioActual = usuario;

                return View(predicciones);
            }
            catch (ApiException ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                return View(new List<JsonElement>());
            }
        }
    }
}
