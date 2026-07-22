using Microsoft.AspNetCore.Mvc;
using ProyectoUTNGOLApi.DTOs;
using ProyectoUTNGOLApi.Repositories;

namespace ProyectoUTNGOLApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioRepository _repo;

        public UsuariosController(IUsuarioRepository repo)
        {
            _repo = repo;
        }

        /// <summary>
        /// Lista todos los usuarios del sistema. Solo para Admin.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var usuarios = await _repo.ListarTodosAsync();

            var respuesta = usuarios.Select(u => new UsuarioResponseDTO
            {
                Id = u.Id,
                Username = u.Username,
                Email = u.Email,
                Rol = u.Rol
            });

            return Ok(respuesta);
        }

        /// <summary>
        /// Obtiene el detalle de un usuario por ID.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var usuario = await _repo.BuscarPorIdAsync(id);

            if (usuario == null)
                return NotFound(new { error = $"No existe un usuario con ID {id}." });

            return Ok(new UsuarioResponseDTO
            {
                Id = usuario.Id,
                Username = usuario.Username,
                Email = usuario.Email,
                Rol = usuario.Rol
            });
        }

        /// <summary>
        /// Actualiza username, email o rol de un usuario. Solo para Admin.
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, ActualizarUsuarioDTO dto)
        {
            var usuario = await _repo.BuscarPorIdAsync(id);

            if (usuario == null)
                return NotFound(new { error = $"No existe un usuario con ID {id}." });

            if (!string.IsNullOrWhiteSpace(dto.Username))
                usuario.Username = dto.Username;

            if (!string.IsNullOrWhiteSpace(dto.Email))
                usuario.Email = dto.Email;

            if (!string.IsNullOrWhiteSpace(dto.Rol))
                usuario.Rol = dto.Rol;

            await _repo.GuardarAsync(usuario);

            return Ok(new UsuarioResponseDTO
            {
                Id = usuario.Id,
                Username = usuario.Username,
                Email = usuario.Email,
                Rol = usuario.Rol
            });
        }

        /// <summary>
        /// Elimina un usuario. Solo para Admin.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var usuario = await _repo.BuscarPorIdAsync(id);

            if (usuario == null)
                return NotFound(new { error = $"No existe un usuario con ID {id}." });

            await _repo.EliminarAsync(usuario);

            return NoContent();
        }
    }
}
