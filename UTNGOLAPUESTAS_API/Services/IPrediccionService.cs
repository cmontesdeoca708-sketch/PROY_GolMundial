using ProyectoUTNGOLApi.DTOs;
using ProyectoUTNGOLApi.Models;

namespace ProyectoUTNGOLApi.Services
{
    public interface IPrediccionService
    {
        Task<Prediccion> RegistrarPrediccionAsync(PrediccionDTO dto);

        Task<List<Prediccion>> ConsultarPorUsuarioAsync(int usuarioId);
    }
}
