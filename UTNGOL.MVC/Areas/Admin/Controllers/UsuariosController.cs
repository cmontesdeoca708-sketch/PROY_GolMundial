using Microsoft.AspNetCore.Mvc;
using UTNGOL.Web.Auth;
using UTNGOL.Web.Models.DTOs;
using UTNGOL.Web.Services;

namespace UTNGOL.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [AdminRequerido]
    public class UsuariosController : Controller
    {
        private readonly ApuestasApiService _apuestasApi;

        public UsuariosController(ApuestasApiService apuestasApi)
        {
            _apuestasApi = apuestasApi;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var usuarios = await _apuestasApi.ListarUsuariosAsync();
                return View(usuarios);
            }
            catch (ApiException ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                return View(new List<UsuarioResponseDTO>());
            }
        }

        [HttpPost]
        public async Task<IActionResult> Editar(int id, string username, string email, string rol)
        {
            try
            {
                var dto = new ActualizarUsuarioDTO
                {
                    Username = username,
                    Email = email,
                    Rol = rol
                };
                await _apuestasApi.ActualizarUsuarioAsync(id, dto);
                return RedirectToAction(nameof(Index));
            }
            catch (ApiException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            try
            {
                await _apuestasApi.EliminarUsuarioAsync(id);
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
