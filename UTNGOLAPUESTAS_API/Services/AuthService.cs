using ProyectoUTNGOLApi.DTOs;
using ProyectoUTNGOLApi.Models;
using ProyectoUTNGOLApi.Repositories;
using static ProyectoUTNGOLApi.Models.Enums.Enums;

namespace ProyectoUTNGOLApi.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUsuarioRepository _usuarioRepo;
        private readonly IBilleteraRepository _billeteraRepo;
        private readonly ITransaccionRepository _transaccionRepo;
        private readonly IConfiguration _config;

        public AuthService(
            IUsuarioRepository usuarioRepo,
            IBilleteraRepository billeteraRepo,
            ITransaccionRepository transaccionRepo,
            IConfiguration config)
        {
            _usuarioRepo = usuarioRepo;
            _billeteraRepo = billeteraRepo;
            _transaccionRepo = transaccionRepo;
            _config = config;
        }

        public async Task<UsuarioResponseDTO> RegistrarAsync(RegistroDTO dto)
        {
            var username = dto.Username?.Trim() ?? "";
            var email = dto.Email?.Trim() ?? "";
            var password = dto.Password ?? "";

            // Validar que no exista el username ni el email
            if (await _usuarioRepo.BuscarPorUsernameAsync(username) != null)
                throw new InvalidOperationException("El nombre de usuario ya está en uso.");

            if (await _usuarioRepo.BuscarPorEmailAsync(email) != null)
                throw new InvalidOperationException("El email ya está registrado.");

            // Crear usuario con password hasheado
            var usuario = new Usuario
            {
                Username = username,
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                Rol = "Cliente"
            };

            await _usuarioRepo.GuardarAsync(usuario);

            // Crear billetera con bono de bienvenida
            decimal bonoBienvenida = _config.GetValue<decimal>(
                "Configuracion:BonoBienvenida", 10m);

            var billetera = new Billetera
            {
                UsuarioId = usuario.Id,
                Saldo = bonoBienvenida
            };

            await _billeteraRepo.GuardarAsync(billetera);

            await _transaccionRepo.GuardarAsync(new Transaccion
            {
                BilleteraId = billetera.Id,
                Tipo = TipoTransaccion.BONO_BIENVENIDA,
                Monto = bonoBienvenida,
                Descripcion = "Bono de bienvenida"
            });

            return MapearRespuesta(usuario, billetera.Saldo);
        }

        public async Task<UsuarioResponseDTO> LoginAsync(LoginDTO dto)
        {
            var username = dto.Username?.Trim() ?? "";
            
            // Permite iniciar sesión tanto con Username como con Email
            var usuario = await _usuarioRepo.BuscarPorUsernameAsync(username)
                       ?? await _usuarioRepo.BuscarPorEmailAsync(username)
                       ?? throw new InvalidOperationException($"Usuario o correo '{username}' no encontrado.");

            bool passwordValido = BCrypt.Net.BCrypt.Verify(dto.Password ?? "", usuario.PasswordHash);

            if (!passwordValido)
                throw new InvalidOperationException($"La contraseña no es válida para '{username}'.");

            var billetera = await _billeteraRepo.BuscarPorUsuarioAsync(usuario.Id);

            return MapearRespuesta(usuario, billetera?.Saldo);
        }

        // ───────────────────────────────────────────────
        // Helpers
        // ───────────────────────────────────────────────

        private static UsuarioResponseDTO MapearRespuesta(Usuario usuario, decimal? saldo) =>
            new()
            {
                Id = usuario.Id,
                Username = usuario.Username,
                Email = usuario.Email,
                Rol = usuario.Rol,
                Saldo = saldo
            };
    }
}
