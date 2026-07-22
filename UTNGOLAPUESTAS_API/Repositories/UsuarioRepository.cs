using Microsoft.EntityFrameworkCore;
using ProyectoUTNGOLApi.Data;
using ProyectoUTNGOLApi.Models;

namespace ProyectoUTNGOLApi.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly ApuestasDbContext _context;

        public UsuarioRepository(ApuestasDbContext context)
        {
            _context = context;
        }

        public async Task<Usuario?> BuscarPorIdAsync(int id)
        {
            return await _context.Usuarios.FindAsync(id);
        }

        public async Task<Usuario?> BuscarPorUsernameAsync(string username)
        {
            var usernameLower = username.ToLower();
            return await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Username.ToLower() == usernameLower);
        }

        public async Task<Usuario?> BuscarPorEmailAsync(string email)
        {
            return await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<List<Usuario>> ListarTodosAsync()
        {
            return await _context.Usuarios
                .OrderBy(u => u.Id)
                .ToListAsync();
        }

        public async Task GuardarAsync(Usuario usuario)
        {
            if (usuario.Id == 0)
                _context.Usuarios.Add(usuario);
            else
                _context.Usuarios.Update(usuario);

            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(Usuario usuario)
        {
            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();
        }
    }
}
