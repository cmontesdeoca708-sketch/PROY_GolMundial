namespace ProyectoUTNGOLApi.Models
{
    public class EstadisticaApostador
    {
        public int Id { get; set; }

        public int UsuarioId { get; set; }

        public decimal TotalApostado { get; set; }

        public decimal TotalGanado { get; set; }

        public int PrediccionesGanadas { get; set; }

        public int PrediccionesPerdidas { get; set; }

        public int RachaActual { get; set; }

        public int MejorRacha { get; set; }
    }
}
