using Microsoft.AspNetCore.Mvc;
using ProyectoUTNGOLApi.DTOs;
using ProyectoUTNGOLApi.Services;

namespace ProyectoUTNGOLApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PrediccionesController : ControllerBase
    {
        private readonly IPrediccionService _service;

        public PrediccionesController(IPrediccionService service)
        {
            _service = service;
        }

        /// <summary>
        /// Registra una nueva apuesta para un usuario en un partido.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CrearPrediccion(PrediccionDTO dto)
        {
            try
            {
                var resultado = await _service.RegistrarPrediccionAsync(dto);
                return Ok(resultado);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        /// <summary>
        /// Obtiene todas las apuestas de un usuario específico.
        /// </summary>
        [HttpGet("{usuarioId}")]
        public async Task<IActionResult> ObtenerPredicciones(int usuarioId)
        {
            var lista = await _service.ConsultarPorUsuarioAsync(usuarioId);
            return Ok(lista);
        }
    }
}
