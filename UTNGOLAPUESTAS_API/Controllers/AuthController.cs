using Microsoft.AspNetCore.Mvc;
using ProyectoUTNGOLApi.DTOs;
using ProyectoUTNGOLApi.Services;

namespace ProyectoUTNGOLApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _service;

        public AuthController(IAuthService service)
        {
            _service = service;
        }

        /// <summary>
        /// Registra un nuevo usuario Cliente.
        /// Crea su billetera y aplica el bono de bienvenida automáticamente.
        /// </summary>
        [HttpPost("registro")]
        public async Task<IActionResult> Registro(RegistroDTO dto)
        {
            try
            {
                var resultado = await _service.RegistrarAsync(dto);
                return CreatedAtAction(nameof(Registro), resultado);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { error = ex.Message });
            }
        }

        /// <summary>
        /// Autentica un usuario y retorna sus datos + saldo actual.
        /// </summary>
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDTO dto)
        {
            try
            {
                var resultado = await _service.LoginAsync(dto);
                return Ok(resultado);
            }
            catch (InvalidOperationException ex)
            {
                return Unauthorized(new { error = ex.Message });
            }
        }
    }
}
