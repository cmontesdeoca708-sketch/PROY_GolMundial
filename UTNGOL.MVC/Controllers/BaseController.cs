using Microsoft.AspNetCore.Mvc;
using UTNGOL.Web.Auth;
using UTNGOL.Web.Models.DTOs;

namespace UTNGOL.Web.Controllers
{
    public abstract class BaseController : Controller
    {
        protected UsuarioResponseDTO? UsuarioActual => HttpContext.Session.GetUsuario();
    }
}
