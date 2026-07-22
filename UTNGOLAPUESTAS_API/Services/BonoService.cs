using ProyectoUTNGOLApi.DTOs;
using ProyectoUTNGOLApi.Models;
using ProyectoUTNGOLApi.Repositories;
using static ProyectoUTNGOLApi.Models.Enums.Enums;

namespace ProyectoUTNGOLApi.Services
{
    public class BonoService : IBonoService
    {
        private readonly IUsuarioRepository _usuarioRepo;
        private readonly IBilleteraRepository _billeteraRepo;
        private readonly ITransaccionRepository _transaccionRepo;
        private readonly IConfiguration _config;

        public BonoService(
            IUsuarioRepository usuarioRepo,
            IBilleteraRepository billeteraRepo,
            ITransaccionRepository transaccionRepo,
            IConfiguration config)
        {
            _usuarioRepo = usuarioRepo;
            _billeteraRepo = billeteraRepo;
            _transaccionRepo = transaccionRepo;
            _config = config;
        }

        public async Task<AplicarBonoResultadoDTO> AplicarBonoMasivoAsync()
        {
            decimal montoBono = _config.GetValue<decimal>(
                "Configuracion:BonoDiarioSaldoCero", 1m);

            var usuarios = await _usuarioRepo.ListarTodosAsync();

            // Solo Clientes con saldo = 0
            var clientesEnBancarrota = usuarios
                .Where(u => u.Rol == "Cliente")
                .ToList();

            int bonificados = 0;

            foreach (var usuario in clientesEnBancarrota)
            {
                var billetera = await _billeteraRepo.BuscarPorUsuarioAsync(usuario.Id);

                if (billetera == null || billetera.Saldo > 0)
                    continue;

                billetera.Saldo += montoBono;
                await _billeteraRepo.GuardarAsync(billetera);

                await _transaccionRepo.GuardarAsync(new Transaccion
                {
                    BilleteraId = billetera.Id,
                    Tipo = TipoTransaccion.BONO_DIARIO,
                    Monto = montoBono,
                    Descripcion = "Bono anti-bancarrota"
                });

                bonificados++;
            }

            return new AplicarBonoResultadoDTO
            {
                UsuariosBonificados = bonificados,
                MontoAplicado = montoBono,
                Mensaje = bonificados == 0
                    ? "No hay usuarios con saldo cero en este momento."
                    : $"Bono de {montoBono} UGC aplicado a {bonificados} usuario(s)."
            };
        }
    }
}
