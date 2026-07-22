using Microsoft.AspNetCore.Mvc;
using UTNGOL.Web.Auth;
using UTNGOL.Web.Models.DTOs;
using UTNGOL.Web.Services;

namespace UTNGOL.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CuentaController : Controller
    {
        private readonly ApuestasApiService _apuestasApi;

        public CuentaController(ApuestasApiService apuestasApi)
        {
            _apuestasApi = apuestasApi;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDTO dto)
        {
            try
            {
                var usuario = await _apuestasApi.LoginAsync(dto);
                
                if (usuario.Rol != "Admin")
                {
                    ViewBag.ErrorMessage = "Acceso denegado. Se requiere rol de Administrador.";
                    return View(dto);
                }

                HttpContext.Session.SetUsuario(usuario);
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
            }
            catch (ApiException ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                return View(dto);
            }
        }

        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.ClearUsuario();
            return RedirectToAction("Index", "Home", new { area = "" });
        }
    }
}
