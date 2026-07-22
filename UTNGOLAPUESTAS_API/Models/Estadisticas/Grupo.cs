using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoUTNGOLApi.Models.Estadisticas
{
    public class Grupo
    {
        [Key]
        [StringLength(1)]
        public string Codigo { get; set; } = null!;

        [Required]
        [StringLength(50)]
        public string Nombre { get; set; } = null!;
    }
}
