using ProyectoUTNGOLApi.Models;

namespace ProyectoUTNGOLApi.Repositories
{
    public interface IBilleteraRepository
    {
        Task GuardarAsync(Billetera billetera);

        Task<Billetera?> BuscarPorUsuarioAsync(int usuarioId);
    }
}
