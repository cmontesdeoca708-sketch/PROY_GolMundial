using Microsoft.EntityFrameworkCore;
using ProyectoUTNGOLApi.Data;
using ProyectoUTNGOLApi.Models;
using ProyectoUTNGOLApi.Models.Enums;
using static ProyectoUTNGOLApi.Models.Enums.Enums;

namespace ProyectoUTNGOLApi.Repositories
{
    public class PrediccionRepository : IPrediccionRepository
    {
        private readonly ApuestasDbContext _context;

        public PrediccionRepository(ApuestasDbContext context)
        {
            _context = context;
        }

        public async Task GuardarAsync(Prediccion prediccion)
        {
            if (prediccion.Id == 0)
                _context.Predicciones.Add(prediccion);
            else
                _context.Predicciones.Update(prediccion);

            await _context.SaveChangesAsync();
        }

        public async Task<List<Prediccion>> BuscarPorUsuarioAsync(int usuarioId)
        {
            return await _context.Predicciones
                .Where(p => p.UsuarioId == usuarioId)
                .ToListAsync();
        }

        public async Task<List<Prediccion>> BuscarPendientesPorPartidoAsync(int partidoId)
        {
            return await _context.Predicciones
                .Where(p => p.PartidoId == partidoId &&
                            p.Estado == EstadoPrediccion.PENDIENTE)
                .ToListAsync();
        }

        public async Task<Prediccion?> ObtenerPorIdAsync(int id)
        {
            return await _context.Predicciones
                .FirstOrDefaultAsync(p => p.Id == id);
        }
    }
}
