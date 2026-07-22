using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoUTNGOLApi.Data;
using ProyectoUTNGOLApi.Models.Estadisticas;
using Microsoft.AspNetCore.Authorization;
using ProyectoUTNGOLApi.DTOs;

namespace ProyectoUTNGOLApi.Controllers
{
    [ApiController]
    [Route("api")]
    public class EstadisticasController : ControllerBase
    {
        private readonly ApuestasDbContext _context;

        public EstadisticasController(ApuestasDbContext context)
        {
            _context = context;
        }

        private static DateTime ToUtc(DateTime dt) =>
            dt.Kind == DateTimeKind.Utc ? dt : DateTime.SpecifyKind(dt, DateTimeKind.Utc);

        private static DateTime? ToUtc(DateTime? dt) =>
            dt.HasValue ? ToUtc(dt.Value) : null;

        [HttpGet("paises")]
        public async Task<IActionResult> GetPaises()
        {
            var selecciones = await _context.Selecciones.ToListAsync();
            return Ok(selecciones);
        }

        [HttpGet("equipos")]
        public async Task<IActionResult> GetEquipos([FromQuery] string? grupo)
        {
            var query = _context.Selecciones.AsQueryable();
            if (!string.IsNullOrEmpty(grupo))
            {
                query = query.Where(s => s.GrupoId == grupo);
            }
            return Ok(await query.ToListAsync());
        }

        [HttpGet("equipos/{id}")]
        public async Task<IActionResult> GetEquipo(int id)
        {
            var equipo = await _context.Selecciones.FindAsync(id);
            if (equipo == null) return NotFound(new { error = "Selección no encontrada." });
            return Ok(equipo);
        }

        [HttpGet("grupos")]
        public async Task<IActionResult> GetGrupos()
        {
            return Ok(await _context.Grupos.ToListAsync());
        }

        [HttpGet("sedes")]
        public async Task<IActionResult> GetSedes()
        {
            return Ok(await _context.Sedes.ToListAsync());
        }

        [HttpGet("partidos")]
        public async Task<IActionResult> GetPartidos([FromQuery] string? estado, [FromQuery] string? grupo)
        {
            var query = _context.Partidos
                .Include(p => p.SeleccionLocal)
                .Include(p => p.SeleccionVisitante)
                .Include(p => p.Sede)
                .AsQueryable();

            if (!string.IsNullOrEmpty(estado))
            {
                query = query.Where(p => p.Estado == estado);
            }
            if (!string.IsNullOrEmpty(grupo))
            {
                query = query.Where(p => p.GrupoId == grupo);
            }

            var partidos = await query.OrderBy(p => p.FechaHoraUtc).ToListAsync();
            
            var result = partidos.Select(p => new
            {
                id = p.Id,
                numeroPartidoFifa = p.NumeroPartidoFifa,
                fase = p.Fase,
                grupo = p.GrupoId,
                seleccionLocalId = p.SeleccionLocalId,
                seleccionVisitanteId = p.SeleccionVisitanteId,
                seleccionLocalNombre = p.SeleccionLocal?.Nombre,
                seleccionLocalBandera = p.SeleccionLocal?.CodigoFifa,
                seleccionVisitanteNombre = p.SeleccionVisitante?.Nombre,
                seleccionVisitanteBandera = p.SeleccionVisitante?.CodigoFifa,
                sedeNombre = p.Sede?.Nombre,
                fechaHoraUtc = p.FechaHoraUtc,
                fechaHoraEt = p.FechaHoraEt,
                sedeId = p.SedeId,
                estado = p.Estado,
                golesLocal = p.GolesLocal,
                golesVisitante = p.GolesVisitante,
                cuotas = new { local = p.CuotaLocal, empate = p.CuotaEmpate, visitante = p.CuotaVisitante },
                resultado1x2 = p.GolesLocal != null && p.GolesVisitante != null ? 
                    (p.GolesLocal > p.GolesVisitante ? "A" : (p.GolesLocal < p.GolesVisitante ? "B" : "N")) : null
            });

            return Ok(result);
        }

        [HttpGet("partidos/{id}")]
        public async Task<IActionResult> GetPartido(int id)
        {
            var p = await _context.Partidos
                .Include(p => p.SeleccionLocal)
                .Include(p => p.SeleccionVisitante)
                .Include(p => p.Sede)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (p == null) return NotFound(new { error = "Partido no encontrado." });

            var result = new
            {
                partidoId = p.Id,
                fechaHoraInicio = p.FechaHoraUtc,
                estado = p.Estado,
                id = p.Id,
                numeroPartidoFifa = p.NumeroPartidoFifa,
                fase = p.Fase,
                grupo = p.GrupoId,
                seleccionLocalId = p.SeleccionLocalId,
                seleccionVisitanteId = p.SeleccionVisitanteId,
                seleccionLocalNombre = p.SeleccionLocal?.Nombre,
                seleccionLocalBandera = p.SeleccionLocal?.CodigoFifa,
                seleccionVisitanteNombre = p.SeleccionVisitante?.Nombre,
                seleccionVisitanteBandera = p.SeleccionVisitante?.CodigoFifa,
                sedeNombre = p.Sede?.Nombre,
                fechaHoraUtc = p.FechaHoraUtc,
                fechaHoraEt = p.FechaHoraEt,
                sedeId = p.SedeId,
                golesLocal = p.GolesLocal,
                golesVisitante = p.GolesVisitante,
                cuotas = new { local = p.CuotaLocal, empate = p.CuotaEmpate, visitante = p.CuotaVisitante },
                resultado1x2 = p.GolesLocal != null && p.GolesVisitante != null ? 
                    (p.GolesLocal > p.GolesVisitante ? "A" : (p.GolesLocal < p.GolesVisitante ? "B" : "N")) : null
            };
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("admin/partidos/{id}")]
        public async Task<IActionResult> UpdatePartido(int id, [FromBody] Partido updateDto)
        {
            var p = await _context.Partidos.FindAsync(id);
            if (p == null) return NotFound(new { error = "Partido no encontrado." });

            p.FechaHoraUtc = ToUtc(updateDto.FechaHoraUtc);
            p.FechaHoraEt = ToUtc(updateDto.FechaHoraEt);
            p.SedeId = updateDto.SedeId;
            p.GrupoId = updateDto.GrupoId;
            p.Fase = updateDto.Fase;

            await _context.SaveChangesAsync();
            return Ok(p);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("admin/partidos/{id}/finalizar")]
        public async Task<IActionResult> FinalizarPartido(int id, [FromBody] ResultadoOficialDTO resultado)
        {
            var p = await _context.Partidos.FindAsync(id);
            if (p == null) return NotFound(new { error = "Partido no encontrado." });

            p.GolesLocal = resultado.GolesLocal;
            p.GolesVisitante = resultado.GolesVisitante;
            p.Estado = "FINALIZADO";

            await _context.SaveChangesAsync();
            return Ok(p);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("admin/partidos")]
        public async Task<IActionResult> CrearPartido([FromBody] Partido nuevo)
        {
            nuevo.Id = await _context.Partidos.MaxAsync(p => (int?)p.Id) ?? 0;
            nuevo.Id++;
            nuevo.NumeroPartidoFifa = nuevo.Id;
            nuevo.Estado = "PROGRAMADO";
            if (nuevo.CuotaLocal == 0) nuevo.CuotaLocal = 1.8m;
            if (nuevo.CuotaEmpate == 0) nuevo.CuotaEmpate = 3.0m;
            if (nuevo.CuotaVisitante == 0) nuevo.CuotaVisitante = 2.5m;

            nuevo.FechaHoraUtc = ToUtc(nuevo.FechaHoraUtc);
            nuevo.FechaHoraEt = ToUtc(nuevo.FechaHoraEt);

            _context.Partidos.Add(nuevo);
            await _context.SaveChangesAsync();
            return Ok(nuevo);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("admin/partidos/{id}")]
        public async Task<IActionResult> BorrarPartido(int id)
        {
            var p = await _context.Partidos.FindAsync(id);
            if (p == null) return NotFound(new { error = "Partido no encontrado." });

            _context.Partidos.Remove(p);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
