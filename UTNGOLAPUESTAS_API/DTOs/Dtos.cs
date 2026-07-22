namespace ProyectoUTNGOLApi.DTOs
{
    // ───────────────────────────────────────────────
    // Auth
    // ───────────────────────────────────────────────

    public class RegistroDTO
    {
        public string Username { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;
    }

    public class LoginDTO
    {
        public string Username { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;
    }

    public class UsuarioResponseDTO
    {
        public int Id { get; set; }

        public string Username { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Rol { get; set; } = string.Empty;

        public decimal? Saldo { get; set; }
    }

    // ───────────────────────────────────────────────
    // Usuario (Admin CRUD)
    // ───────────────────────────────────────────────

    public class ActualizarUsuarioDTO
    {
        public string? Username { get; set; }

        public string? Email { get; set; }

        public string? Rol { get; set; }
    }

    // ───────────────────────────────────────────────
    // Predicciones / Apuestas
    // ───────────────────────────────────────────────

    public class PrediccionDTO
    {
        public int UsuarioId { get; set; }

        public int PartidoId { get; set; }

        public string ResultadoPronosticado { get; set; } = string.Empty;

        public decimal Monto { get; set; }

        /// <summary>
        /// Cuota estática (fija) con la que se registra la predicción.
        /// </summary>
        public double CuotaAplicada { get; set; }
    }

    // ───────────────────────────────────────────────
    // Liquidación
    // ───────────────────────────────────────────────

    public class ResultadoOficialDTO
    {
        public int PartidoId { get; set; }

        public int GolesLocal { get; set; }

        public int GolesVisitante { get; set; }

        public string ResultadoFinal { get; set; } = string.Empty;
    }

    // ───────────────────────────────────────────────
    // Estadísticas
    // ───────────────────────────────────────────────

    public class EstadisticaApostadorDTO
    {
        public int UsuarioId { get; set; }

        public decimal TotalApostado { get; set; }

        public decimal TotalGanado { get; set; }

        public int PrediccionesGanadas { get; set; }

        public int PrediccionesPerdidas { get; set; }

        public int RachaActual { get; set; }

        public int MejorRacha { get; set; }
    }

    // ───────────────────────────────────────────────
    // Cliente externo de Estadísticas
    // ───────────────────────────────────────────────

    public class PartidoInfoDTO
    {
        public int PartidoId { get; set; }

        public DateTime FechaHoraInicio { get; set; }

        public string Estado { get; set; } = string.Empty;
    }

    // ───────────────────────────────────────────────
    // Bono
    // ───────────────────────────────────────────────

    public class AplicarBonoResultadoDTO
    {
        public int UsuariosBonificados { get; set; }

        public decimal MontoAplicado { get; set; }

        public string Mensaje { get; set; } = string.Empty;
    }
}