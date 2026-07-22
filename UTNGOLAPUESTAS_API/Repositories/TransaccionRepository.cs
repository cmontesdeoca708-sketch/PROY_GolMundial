using Microsoft.EntityFrameworkCore;
using ProyectoUTNGOLApi.Data;
using ProyectoUTNGOLApi.Models;
namespace ProyectoUTNGOLApi.Repositories
{
    public class TransaccionRepository : ITransaccionRepository
    {
        private readonly ApuestasDbContext _context;

        public TransaccionRepository(ApuestasDbContext context)
        {
            _context = context;
        }

        public async Task GuardarAsync(Transaccion transaccion)
        {
            _context.Transacciones.Add(transaccion);

            await _context.SaveChangesAsync();
        }

        public async Task<List<Transaccion>> ListarPorBilleteraAsync(int billeteraId)
        {
            return await _context.Transacciones
                .Where(t => t.BilleteraId == billeteraId)
                .OrderByDescending(t => t.Fecha)
                .ToListAsync();
        }
    }
}
