using ProyectoUTNGOLApi.Models;

namespace ProyectoUTNGOLApi.Repositories
{
    public interface IPrediccionRepository
    {
        Task GuardarAsync(Prediccion prediccion);

        Task<List<Prediccion>> BuscarPorUsuarioAsync(int usuarioId);

        Task<List<Prediccion>> BuscarPendientesPorPartidoAsync(int partidoId);

        Task<Prediccion?> ObtenerPorIdAsync(int id);
    }
}