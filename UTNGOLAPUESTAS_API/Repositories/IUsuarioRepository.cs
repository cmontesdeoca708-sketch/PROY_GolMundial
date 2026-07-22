using ProyectoUTNGOLApi.Models;

namespace ProyectoUTNGOLApi.Repositories
{
    public interface IUsuarioRepository
    {
        Task<Usuario?> BuscarPorIdAsync(int id);

        Task<Usuario?> BuscarPorUsernameAsync(string username);

        Task<Usuario?> BuscarPorEmailAsync(string email);

        Task<List<Usuario>> ListarTodosAsync();

        Task GuardarAsync(Usuario usuario);

        Task EliminarAsync(Usuario usuario);
    }
}
