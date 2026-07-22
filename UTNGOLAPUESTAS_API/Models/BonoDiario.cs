namespace ProyectoUTNGOLApi.Models
{
    public class BonoDiario
    {
        public int Id { get; set; }

        public int UsuarioId { get; set; }

        public DateTime Fecha { get; set; }

        public decimal Monto { get; set; } = 1m;
    }
}
