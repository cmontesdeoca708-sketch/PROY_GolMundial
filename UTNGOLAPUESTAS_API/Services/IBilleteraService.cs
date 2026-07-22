using ProyectoUTNGOLApi.Models;
namespace ProyectoUTNGOLApi.Services
{
    public interface IBilleteraService
    {
        Task<Billetera?> ObtenerBilleteraAsync(int usuarioId);

        Task AcreditarSaldoAsync(int usuarioId,
                                 decimal monto,
                                 string descripcion);

        Task DebitarSaldoAsync(int usuarioId,
                               decimal monto,
                               string descripcion);
    }
}

