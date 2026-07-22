using Microsoft.AspNetCore.Mvc;
using UTNGOL.Web.Models.DTOs;
using UTNGOL.Web.Services;
using UTNGOL.Web.Auth;

namespace UTNGOL.Web.Controllers
{
    public class PartidosController : BaseController
    {
        private readonly EstadisticasApiService _estadisticasApi;
        private readonly ApuestasApiService _apuestasApi;

        public PartidosController(EstadisticasApiService estadisticasApi, ApuestasApiService apuestasApi)
        {
            _estadisticasApi = estadisticasApi;
            _apuestasApi = apuestasApi;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var partidos = await _estadisticasApi.ObtenerPartidosAsync();
                ViewBag.UsuarioActual = UsuarioActual;
                return View(partidos);
            }
            catch (ApiException ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                return View(new List<PartidoDTO>());
            }
        }

        [HttpPost]
        [ClienteRequerido]
        public async Task<IActionResult> Apostar([FromBody] PrediccionDTO dto)
        {
            var usuarioActual = UsuarioActual;
            if (usuarioActual == null) return Unauthorized();

            if (dto.Monto <= 0)
                return BadRequest("El monto debe ser mayor a 0");
            
            if (dto.Monto > (usuarioActual.Saldo ?? 0))
                return BadRequest("Saldo insuficiente");

            try
            {
                dto.UsuarioId = usuarioActual.Id;
                await _apuestasApi.CrearPrediccionAsync(dto);

                // Refrescar saldo
                var billetera = await _apuestasApi.ObtenerBilleteraAsync(usuarioActual.Id);
                if (billetera.TryGetProperty("saldo", out var saldoProp))
                {
                    usuarioActual.Saldo = saldoProp.GetDecimal();
                    HttpContext.Session.SetUsuario(usuarioActual);
                }

                return Ok(new { saldoNuevo = usuarioActual.Saldo });
            }
            catch (ApiException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
