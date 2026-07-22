using Microsoft.EntityFrameworkCore;
using ProyectoUTNGOLApi.Data;
using ProyectoUTNGOLApi.DTOs;
using ProyectoUTNGOLApi.Models;
using ProyectoUTNGOLApi.Repositories;
using static ProyectoUTNGOLApi.Models.Enums.Enums;

namespace ProyectoUTNGOLApi.Services
{
    public class PrediccionService : IPrediccionService
    {
        private readonly ApuestasDbContext _context;
        private readonly IPrediccionRepository _predRepo;
        private readonly IBilleteraRepository _billeteraRepo;
        private readonly ITransaccionRepository _transRepo;

        public PrediccionService(
            ApuestasDbContext context,
            IPrediccionRepository predRepo,
            IBilleteraRepository billeteraRepo,
            ITransaccionRepository transRepo)
        {
            _context = context;
            _predRepo = predRepo;
            _billeteraRepo = billeteraRepo;
            _transRepo = transRepo;
        }

        public async Task<Prediccion> RegistrarPrediccionAsync(PrediccionDTO dto)
        {
            var billetera = await _billeteraRepo.BuscarPorUsuarioAsync(dto.UsuarioId)
                ?? throw new InvalidOperationException("El usuario no tiene billetera.");

            if (billetera.Saldo < dto.Monto)
                throw new InvalidOperationException("Saldo insuficiente.");

            bool yaExiste = await _context.Predicciones.AnyAsync(x =>
                x.UsuarioId == dto.UsuarioId &&
                x.PartidoId == dto.PartidoId);

            if (yaExiste)
                throw new InvalidOperationException("Ya apostaste en este partido.");

            var partido = await _context.Partidos.FindAsync(dto.PartidoId);

            // En producción: bloquear apuestas si el partido ya inició
            if (!Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
                    ?.Equals("Development", StringComparison.OrdinalIgnoreCase) ?? true)
            {
                if (partido != null &&
                    DateTime.UtcNow >= partido.FechaHoraUtc)
                {
                    throw new InvalidOperationException("El partido ya inició.");
                }
            }

            if (dto.CuotaAplicada < 1)
                throw new InvalidOperationException("Cuota inválida.");

            var prediccion = new Prediccion
            {
                UsuarioId = dto.UsuarioId,
                PartidoId = dto.PartidoId,
                ResultadoPronosticado = dto.ResultadoPronosticado,
                Monto = dto.Monto,
                CuotaAplicada = dto.CuotaAplicada,
                Estado = EstadoPrediccion.PENDIENTE
            };

            await _predRepo.GuardarAsync(prediccion);

            billetera.Saldo -= dto.Monto;
            await _billeteraRepo.GuardarAsync(billetera);

            await _transRepo.GuardarAsync(new Transaccion
            {
                BilleteraId = billetera.Id,
                Tipo = TipoTransaccion.PREDICCION,
                Monto = -dto.Monto,
                Descripcion = $"Predicción partido #{dto.PartidoId}"
            });

            return prediccion;
        }

        public async Task<List<Prediccion>> ConsultarPorUsuarioAsync(int usuarioId)
        {
            return await _predRepo.BuscarPorUsuarioAsync(usuarioId);
        }
    }
}
