using Microsoft.EntityFrameworkCore;
using ProyectoUTNGOLApi.Data;
using ProyectoUTNGOLApi.Models;
namespace ProyectoUTNGOLApi.Services
{
    public class RankingService : IRankingService
    {
        private readonly ApuestasDbContext _context;

        public RankingService(ApuestasDbContext context)
        {
            _context = context;
        }

        public async Task<List<RankingUsuario>> ObtenerRankingAsync()
        {
            return await _context.RankingUsuarios
                .OrderByDescending(x => x.PrediccionesGanadas)
                .ThenByDescending(x => x.SaldoActual)
                .ToListAsync();
        }

        public async Task ActualizarRankingAsync(int usuarioId, bool esGanada, decimal saldoActual)
        {
            var ranking = await _context.RankingUsuarios.FirstOrDefaultAsync(r => r.UsuarioId == usuarioId);
            
            if (ranking == null)
            {
                ranking = new RankingUsuario
                {
                    UsuarioId = usuarioId,
                    PrediccionesTotales = 1,
                    PrediccionesGanadas = esGanada ? 1 : 0,
                    SaldoActual = saldoActual,
                    Posicion = 0
                };
                _context.RankingUsuarios.Add(ranking);
            }
            else
            {
                ranking.PrediccionesTotales++;
                if (esGanada) ranking.PrediccionesGanadas++;
                ranking.SaldoActual = saldoActual;
            }
            
            await _context.SaveChangesAsync();
        }
    }
}