namespace UTNGOL.Web.Models.DTOs
{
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
    
    public class ActualizarUsuarioDTO
    {
        public string? Username { get; set; }
        public string? Email { get; set; }
        public string? Rol { get; set; }
    }

    public class PrediccionDTO
    {
        public int UsuarioId { get; set; }
        public int PartidoId { get; set; }
        public string ResultadoPronosticado { get; set; } = string.Empty;
        public decimal Monto { get; set; }
        public double CuotaAplicada { get; set; }
    }

    public class ResultadoOficialDTO
    {
        public int PartidoId { get; set; }
        public int GolesLocal { get; set; }
        public int GolesVisitante { get; set; }
        public string ResultadoFinal { get; set; } = string.Empty;
    }

    public class AplicarBonoResultadoDTO
    {
        public int UsuariosBonificados { get; set; }
        public decimal MontoAplicado { get; set; }
        public string Mensaje { get; set; } = string.Empty;
    }
}
