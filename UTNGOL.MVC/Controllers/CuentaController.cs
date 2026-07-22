using Microsoft.AspNetCore.Mvc;
using UTNGOL.Web.Auth;
using UTNGOL.Web.Models.DTOs;
using UTNGOL.Web.Services;

namespace UTNGOL.Web.Controllers
{
    public class CuentaController : BaseController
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
                HttpContext.Session.SetUsuario(usuario);
                return RedirectToAction("Index", "Home");
            }
            catch (ApiException ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                return View(dto);
            }
            catch (HttpRequestException)
            {
                ViewBag.ErrorMessage = "No se pudo conectar con el servidor. Verifica que la API de Apuestas esté en ejecución.";
                return View(dto);
            }
        }

        [HttpGet]
        public IActionResult Registro()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Registro(RegistroDTO dto)
        {
            try
            {
                var usuario = await _apuestasApi.RegistroAsync(dto);
                HttpContext.Session.SetUsuario(usuario);
                return RedirectToAction("Index", "Home");
            }
            catch (ApiException ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                return View(dto);
            }
            catch (HttpRequestException)
            {
                ViewBag.ErrorMessage = "No se pudo conectar con el servidor. Verifica que la API de Apuestas esté en ejecución.";
                return View(dto);
            }
        }

        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.ClearUsuario();
            return RedirectToAction("Index", "Home");
        }
    }
}
