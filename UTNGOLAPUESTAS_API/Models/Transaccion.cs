using ProyectoUTNGOLApi.Models.Enums;
using static ProyectoUTNGOLApi.Models.Enums.Enums;
namespace ProyectoUTNGOLApi.Models
{
    public class Transaccion
    {
        public int Id { get; set; }

        public int BilleteraId { get; set; }

        public Billetera? Billetera { get; set; }

        public TipoTransaccion Tipo { get; set; }

        public decimal Monto { get; set; }

        public string Descripcion { get; set; } = string.Empty;

        public DateTime Fecha { get; set; } = DateTime.UtcNow;
    }
}
