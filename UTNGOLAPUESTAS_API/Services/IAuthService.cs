using ProyectoUTNGOLApi.DTOs;

namespace ProyectoUTNGOLApi.Services
{
    public interface IAuthService
    {
        /// <summary>
        /// Registra un nuevo usuario Cliente, crea su billetera y aplica el bono de bienvenida.
        /// </summary>
        Task<UsuarioResponseDTO> RegistrarAsync(RegistroDTO dto);

        /// <summary>
        /// Valida credenciales y retorna los datos del usuario con su saldo actual.
        /// </summary>
        Task<UsuarioResponseDTO> LoginAsync(LoginDTO dto);
    }
}
