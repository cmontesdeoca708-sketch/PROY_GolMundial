using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoUTNGOLApi.Models.Estadisticas
{
    public class Partido
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }

        public int NumeroPartidoFifa { get; set; }

        [Required]
        [StringLength(50)]
        public string Fase { get; set; } = null!;

        [StringLength(1)]
        public string? GrupoId { get; set; }

        [ForeignKey(nameof(GrupoId))]
        public virtual Grupo? Grupo { get; set; }

        public int SeleccionLocalId { get; set; }

        [ForeignKey(nameof(SeleccionLocalId))]
        public virtual Seleccion? SeleccionLocal { get; set; }

        public int SeleccionVisitanteId { get; set; }

        [ForeignKey(nameof(SeleccionVisitanteId))]
        public virtual Seleccion? SeleccionVisitante { get; set; }

        public DateTime FechaHoraUtc { get; set; }

        public DateTime? FechaHoraEt { get; set; }

        public int SedeId { get; set; }

        [ForeignKey(nameof(SedeId))]
        public virtual Sede? Sede { get; set; }

        [Required]
        [StringLength(20)]
        public string Estado { get; set; } = null!; // PROGRAMADO, FINALIZADO

        public int? GolesLocal { get; set; }

        public int? GolesVisitante { get; set; }

        public decimal CuotaLocal { get; set; }

        public decimal CuotaEmpate { get; set; }

        public decimal CuotaVisitante { get; set; }
    }
}
