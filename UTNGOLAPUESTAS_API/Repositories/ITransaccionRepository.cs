using ProyectoUTNGOLApi.Models;
namespace ProyectoUTNGOLApi.Repositories
{
    public interface ITransaccionRepository
    {
        Task GuardarAsync(Transaccion transaccion);

        Task<List<Transaccion>> ListarPorBilleteraAsync(int billeteraId);
    }
}
