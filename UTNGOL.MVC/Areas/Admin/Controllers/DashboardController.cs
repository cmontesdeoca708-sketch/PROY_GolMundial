using Microsoft.AspNetCore.Mvc;
using UTNGOL.Web.Auth;

namespace UTNGOL.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [AdminRequerido]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.UsuarioActual = HttpContext.Session.GetUsuario();
            return View();
        }
    }
}
