using ProyectoUTNGOLApi.Models.Enums;
using static ProyectoUTNGOLApi.Models.Enums.Enums;
namespace ProyectoUTNGOLApi.Models
{
    public class Prediccion
    {
        public int Id { get; set; }

        public int UsuarioId { get; set; }

        public int PartidoId { get; set; }

        public string ResultadoPronosticado { get; set; } = string.Empty;

        public decimal Monto { get; set; }

        // Cuota estática aplicada al momento de la predicción (no se recalcula).
        public double CuotaAplicada { get; set; }

        public EstadoPrediccion Estado { get; set; } = EstadoPrediccion.PENDIENTE;

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    }
}
