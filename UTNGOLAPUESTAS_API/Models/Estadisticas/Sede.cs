using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoUTNGOLApi.Models.Estadisticas
{
    public class Sede
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Nombre { get; set; } = null!;

        [Required]
        [StringLength(100)]
        public string Ciudad { get; set; } = null!;

        [Required]
        [StringLength(100)]
        public string Pais { get; set; } = null!;

        public int CapacidadAprox { get; set; }
    }
}
