using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text.Json;
using UTNGOL.Web.Models.DTOs;

namespace UTNGOL.Web.Auth
{
    public static class SessionExtensions
    {
        public static void SetUsuario(this ISession session, UsuarioResponseDTO usuario)
        {
            session.SetString("usuario", JsonSerializer.Serialize(usuario));
        }

        public static UsuarioResponseDTO? GetUsuario(this ISession session)
        {
            var value = session.GetString("usuario");
            return value == null ? null : JsonSerializer.Deserialize<UsuarioResponseDTO>(value);
        }

        public static void ClearUsuario(this ISession session)
        {
            session.Remove("usuario");
        }
    }

    public class ClienteRequeridoAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var usuario = context.HttpContext.Session.GetUsuario();
            if (usuario == null)
            {
                context.Result = new RedirectToActionResult("Login", "Cuenta", new { area = "" });
            }
            base.OnActionExecuting(context);
        }
    }

    public class AdminRequeridoAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var usuario = context.HttpContext.Session.GetUsuario();
            if (usuario == null || usuario.Rol != "Admin")
            {
                context.Result = new RedirectToActionResult("Login", "Cuenta", new { area = "Admin" });
            }
            base.OnActionExecuting(context);
        }
    }
}
