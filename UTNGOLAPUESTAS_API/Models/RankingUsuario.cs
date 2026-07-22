namespace ProyectoUTNGOLApi.Models
{
    public class RankingUsuario
    {
        public int Id { get; set; }

        public int UsuarioId { get; set; }

        public int PrediccionesGanadas { get; set; }

        public int PrediccionesTotales { get; set; }

        public decimal SaldoActual { get; set; }

        public int Posicion { get; set; }
    }
}
