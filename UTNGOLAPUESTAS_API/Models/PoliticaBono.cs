namespace ProyectoUTNGOLApi.Models
{
    public class PoliticaBono
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public decimal ValorBono { get; set; }

        public string Condiciones { get; set; } = string.Empty;
    }
}
