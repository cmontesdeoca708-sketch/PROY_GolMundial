using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoUTNGOLApi.Models.Estadisticas
{
    public class Seleccion
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }

        [Required]
        [StringLength(10)]
        public string CodigoFifa { get; set; } = null!;

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = null!;

        [Required]
        [StringLength(1)]
        public string GrupoId { get; set; } = null!;

        [ForeignKey(nameof(GrupoId))]
        public virtual Grupo? Grupo { get; set; }

        [Required]
        [StringLength(50)]
        public string Confederacion { get; set; } = null!;

        public bool EsAnfitrion { get; set; }

        [StringLength(100)]
        public string? Clasificacion { get; set; }
    }
}
