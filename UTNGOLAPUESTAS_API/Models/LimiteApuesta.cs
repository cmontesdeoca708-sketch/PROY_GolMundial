using ProyectoUTNGOLApi.Models.Enums;
using static ProyectoUTNGOLApi.Models.Enums.Enums;
namespace ProyectoUTNGOLApi.Models
{
    public class LimiteApuesta
    {
        public int Id { get; set; }

        public TipoLimite Tipo { get; set; }

        public decimal Valor { get; set; }
    }
}
