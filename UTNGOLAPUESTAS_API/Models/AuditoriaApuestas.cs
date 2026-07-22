using ProyectoUTNGOLApi.Models.Enums;
using static ProyectoUTNGOLApi.Models.Enums.Enums;
namespace ProyectoUTNGOLApi.Models
{
    public class AuditoriaApuestas
    {
        public int Id { get; set; }

        public int UsuarioId { get; set; }

        public TipoAccionAuditoria Accion { get; set; }

        public string Detalle { get; set; } = string.Empty;

        public DateTime Fecha { get; set; } = DateTime.UtcNow;
    }
}
