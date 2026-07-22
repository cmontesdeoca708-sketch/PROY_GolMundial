using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using ProyectoUTNGOLApi.DTOs;
using ProyectoUTNGOLApi.Models;
using ProyectoUTNGOLApi.Models.Estadisticas;
namespace ProyectoUTNGOLApi.Data
{
    public class SeedLoader
    {
        private static DateTime ToUtc(DateTime dt) =>
            dt.Kind == DateTimeKind.Utc ? dt : DateTime.SpecifyKind(dt, DateTimeKind.Utc);

        private static DateTime? ToUtc(DateTime? dt) =>
            dt.HasValue ? ToUtc(dt.Value) : null;

        public static async Task CargarAsync(ApuestasDbContext context, string rutaJson)
        {
            if (!File.Exists(rutaJson))
            {
                Console.WriteLine("No existe el archivo Seed.");
                return;
            }

            var json = await File.ReadAllTextAsync(rutaJson);
            var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var seed = JsonSerializer.Deserialize<SeedRootDto>(json, opciones);

            if (seed == null)
                return;

            // Crear usuario admin si no existe
            var adminExistente = await context.Usuarios.FirstOrDefaultAsync(u => u.Username == "admin");
            if (adminExistente == null)
            {
                var admin = new Usuario
                {
                    Username = "admin",
                    Email = "admin@utngol.local",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                    Rol = "Admin"
                };
                context.Usuarios.Add(admin);
                await context.SaveChangesAsync();
            }

            var configExistente = await context.ConfiguracionesSistema.FirstOrDefaultAsync();
            if (configExistente == null && seed.ConfiguracionUtnGolCoin != null)
            {
                context.ConfiguracionesSistema.Add(new ConfiguracionSistema { Clave = "BonoBienvenida", Valor = seed.ConfiguracionUtnGolCoin.BonoBienvenida.ToString(), Descripcion = "Bono de bienvenida" });
                context.ConfiguracionesSistema.Add(new ConfiguracionSistema { Clave = "BonoDiarioSaldoCero", Valor = seed.ConfiguracionUtnGolCoin.BonoDiarioSaldoCero.ToString(), Descripcion = "Bono de rescate" });
                await context.SaveChangesAsync();
            }

            if (!await context.Grupos.AnyAsync() && seed.Grupos != null)
            {
                var grupos = seed.Grupos.Select(g => new Grupo
                {
                    Codigo = g.Codigo,
                    Nombre = g.Nombre
                });
                context.Grupos.AddRange(grupos);
                await context.SaveChangesAsync();
            }

            if (!await context.Sedes.AnyAsync() && seed.Sedes != null)
            {
                var sedes = seed.Sedes.Select(s => new Sede
                {
                    Id = s.Id,
                    Nombre = s.Nombre,
                    Ciudad = s.Ciudad,
                    Pais = s.Pais,
                    CapacidadAprox = s.CapacidadAprox
                });
                context.Sedes.AddRange(sedes);
                await context.SaveChangesAsync();
            }

            if (!await context.Selecciones.AnyAsync() && seed.Selecciones != null)
            {
                var selecciones = seed.Selecciones.Select(s => new Seleccion
                {
                    Id = s.Id,
                    CodigoFifa = s.CodigoFifa,
                    Nombre = s.Nombre,
                    GrupoId = s.Grupo,
                    Confederacion = s.Confederacion,
                    EsAnfitrion = s.EsAnfitrion,
                    Clasificacion = s.Clasificacion
                });
                context.Selecciones.AddRange(selecciones);
                await context.SaveChangesAsync();
            }

            if (!await context.Partidos.AnyAsync() && seed.Partidos != null)
            {
                var partidos = seed.Partidos.Select(p => new Partido
                {
                    Id = p.Id,
                    NumeroPartidoFifa = p.NumeroPartidoFifa,
                    Fase = p.Fase,
                    GrupoId = string.IsNullOrEmpty(p.Grupo) ? null : p.Grupo,
                    SeleccionLocalId = p.SeleccionLocalId,
                    SeleccionVisitanteId = p.SeleccionVisitanteId,
                    FechaHoraUtc = ToUtc(p.FechaHoraUtc),
                    FechaHoraEt = ToUtc(p.FechaHoraEt),
                    SedeId = p.SedeId,
                    Estado = p.Estado,
                    GolesLocal = p.GolesLocal,
                    GolesVisitante = p.GolesVisitante,
                    CuotaLocal = p.Cuotas != null ? (decimal)(p.Cuotas.Local ?? 1.8) : 1.8m,
                    CuotaEmpate = p.Cuotas != null ? (decimal)(p.Cuotas.Empate ?? 3.0) : 3.0m,
                    CuotaVisitante = p.Cuotas != null ? (decimal)(p.Cuotas.Visitante ?? 2.5) : 2.5m
                });
                context.Partidos.AddRange(partidos);
                await context.SaveChangesAsync();
            }

            Console.WriteLine("Seed cargado correctamente.");
        }
    }
}
