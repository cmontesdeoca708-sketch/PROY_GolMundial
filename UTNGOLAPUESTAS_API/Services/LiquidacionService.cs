using ProyectoUTNGOLApi.Models.Enums;
using ProyectoUTNGOLApi.Repositories;
using static ProyectoUTNGOLApi.Models.Enums.Enums;

namespace ProyectoUTNGOLApi.Services
{
    public class LiquidacionService : ILiquidacionService
    {
        private readonly IPrediccionRepository _predRepository;
        private readonly IBilleteraService _billeteraService;
        private readonly IRankingService _rankingService;

        public LiquidacionService(
            IPrediccionRepository predRepository,
            IBilleteraService billeteraService,
            IRankingService rankingService)
        {
            _predRepository = predRepository;
            _billeteraService = billeteraService;
            _rankingService = rankingService;
        }

        public async Task LiquidarPartidoAsync(
            int partidoId,
            string resultadoFinal)
        {
            var apuestas =
                await _predRepository.BuscarPendientesPorPartidoAsync(partidoId);

            foreach (var apuesta in apuestas)
            {
                if (apuesta.ResultadoPronosticado == resultadoFinal)
                {
                    apuesta.Estado = EstadoPrediccion.GANADA;

                    decimal premio =
                        apuesta.Monto *
                        (decimal)apuesta.CuotaAplicada;

                    await _billeteraService.AcreditarSaldoAsync(
                        apuesta.UsuarioId,
                        premio,
                        "Premio por apuesta ganada");
                }
                else
                {
                    apuesta.Estado = EstadoPrediccion.PERDIDA;
                }

                await _predRepository.GuardarAsync(apuesta);

                var billetera = await _billeteraService.ObtenerBilleteraAsync(apuesta.UsuarioId);
                decimal saldoFinal = billetera != null ? billetera.Saldo : 0;
                
                await _rankingService.ActualizarRankingAsync(apuesta.UsuarioId, apuesta.Estado == EstadoPrediccion.GANADA, saldoFinal);
            }
        }
    }
}
