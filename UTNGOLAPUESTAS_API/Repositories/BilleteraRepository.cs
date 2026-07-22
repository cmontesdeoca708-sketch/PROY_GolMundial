using Microsoft.EntityFrameworkCore;
using ProyectoUTNGOLApi.Data;
using ProyectoUTNGOLApi.Models;
namespace ProyectoUTNGOLApi.Repositories
{
    public class BilleteraRepository : IBilleteraRepository
    {
        private readonly ApuestasDbContext _context;

        public BilleteraRepository(ApuestasDbContext context)
        {
            _context = context;
        }

        public async Task GuardarAsync(Billetera billetera)
        {
            if (billetera.Id == 0)
                _context.Billeteras.Add(billetera);
            else
                _context.Billeteras.Update(billetera);

            await _context.SaveChangesAsync();
        }

        public async Task<Billetera?> BuscarPorUsuarioAsync(int usuarioId)
        {
            return await _context.Billeteras
                .Include(b => b.Transacciones)
                .FirstOrDefaultAsync(b => b.UsuarioId == usuarioId);
        }
    }
}