using ProyectoUTNGOLApi.Models;

namespace ProyectoUTNGOLApi.Services
{
    public interface IRankingService
    {
        Task<List<RankingUsuario>> ObtenerRankingAsync();
        Task ActualizarRankingAsync(int usuarioId, bool esGanada, decimal saldoActual);
    }
}
