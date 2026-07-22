using ProyectoUTNGOLApi.Models;
using ProyectoUTNGOLApi.Models.Enums;
using ProyectoUTNGOLApi.Repositories;
using static ProyectoUTNGOLApi.Models.Enums.Enums;

namespace ProyectoUTNGOLApi.Services
{
    public class BilleteraService : IBilleteraService
    {
        private readonly IBilleteraRepository _billeteraRepository;
        private readonly ITransaccionRepository _transaccionRepository;

        public BilleteraService(
            IBilleteraRepository billeteraRepository,
            ITransaccionRepository transaccionRepository)
        {
            _billeteraRepository = billeteraRepository;
            _transaccionRepository = transaccionRepository;
        }

        public async Task<Billetera?> ObtenerBilleteraAsync(int usuarioId)
        {
            return await _billeteraRepository.BuscarPorUsuarioAsync(usuarioId);
        }

        public async Task AcreditarSaldoAsync(
            int usuarioId,
            decimal monto,
            string descripcion)
        {
            var billetera = await _billeteraRepository.BuscarPorUsuarioAsync(usuarioId);

            if (billetera == null)
                throw new Exception("La billetera no existe.");

            billetera.Saldo += monto;

            await _billeteraRepository.GuardarAsync(billetera);

            await _transaccionRepository.GuardarAsync(new Transaccion
            {
                BilleteraId = billetera.Id,
                Tipo = TipoTransaccion.PREMIO,
                Monto = monto,
                Descripcion = descripcion
            });
        }

        public async Task DebitarSaldoAsync(
            int usuarioId,
            decimal monto,
            string descripcion)
        {
            var billetera = await _billeteraRepository.BuscarPorUsuarioAsync(usuarioId);

            if (billetera == null)
                throw new Exception("La billetera no existe.");

            if (billetera.Saldo < monto)
                throw new Exception("Saldo insuficiente.");

            billetera.Saldo -= monto;

            await _billeteraRepository.GuardarAsync(billetera);

            await _transaccionRepository.GuardarAsync(new Transaccion
            {
                BilleteraId = billetera.Id,
                Tipo = TipoTransaccion.PREDICCION,
                Monto = -monto,
                Descripcion = descripcion
            });
        }
    }
}
