using ProyectoUTNGOLApi.DTOs;

namespace ProyectoUTNGOLApi.Services
{
    public interface IBonoService
    {
        /// <summary>
        /// Aplica el bono anti-bancarrota a todos los usuarios Cliente con saldo = 0.
        /// </summary>
        Task<AplicarBonoResultadoDTO> AplicarBonoMasivoAsync();
    }
}
