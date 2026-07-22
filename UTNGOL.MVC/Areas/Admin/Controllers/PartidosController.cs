using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using UTNGOL.Web.Auth;
using UTNGOL.Web.Models.DTOs;
using UTNGOL.Web.Services;

namespace UTNGOL.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [AdminRequerido]
    public class PartidosController : Controller
    {
        private readonly EstadisticasApiService _estadisticasApi;

        public PartidosController(EstadisticasApiService estadisticasApi)
        {
            _estadisticasApi = estadisticasApi;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var partidos = await _estadisticasApi.ObtenerPartidosAsync();
                return View(partidos);
            }
            catch (ApiException ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                return View(new List<PartidoDTO>());
            }
        }

        [HttpPost]
        public async Task<IActionResult> Finalizar(int id, int golesLocal, int golesVisitante)
        {
            try
            {
                await _estadisticasApi.FinalizarPartidoAsync(id, golesLocal, golesVisitante);
                return RedirectToAction(nameof(Index));
            }
            catch (ApiException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] JsonElement dto)
        {
            try
            {
                var p = await _estadisticasApi.CrearPartidoAsync(dto);
                return Ok(p);
            }
            catch (ApiException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> Editar(int id, [FromBody] JsonElement dto)
        {
            try
            {
                var p = await _estadisticasApi.ActualizarPartidoAsync(id, dto);
                return Ok(p);
            }
            catch (ApiException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete]
        public async Task<IActionResult> Eliminar(int id)
        {
            try
            {
                await _estadisticasApi.EliminarPartidoAsync(id);
                return Ok();
            }
            catch (ApiException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
