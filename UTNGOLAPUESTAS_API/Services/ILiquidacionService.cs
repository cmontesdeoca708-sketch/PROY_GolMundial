namespace ProyectoUTNGOLApi.Services
{
    public interface ILiquidacionService
    {
        Task LiquidarPartidoAsync(int partidoId,
                                  string resultadoFinal);
    }
}