using System.Text.Json.Serialization;

namespace UTNGOL.Web.Models.DTOs
{
    public class SedeDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Ciudad { get; set; } = string.Empty;
        public string Pais { get; set; } = string.Empty;
        public int CapacidadAprox { get; set; }
    }

    public class GrupoDTO
    {
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
    }

    public class EquipoDTO
    {
        public int Id { get; set; }
        [JsonPropertyName("codigoFifa")]
        public string Codigo { get; set; } = string.Empty;
        [JsonPropertyName("nombre")]
        public string Pais { get; set; } = string.Empty;
        public string Grupo { get; set; } = string.Empty;
        public string Confederacion { get; set; } = string.Empty;
        public bool EsAnfitrion { get; set; }
    }

    public class CuotasDTO
    {
        public double Local { get; set; }
        public double Empate { get; set; }
        public double Visitante { get; set; }
    }

    public class PartidoDTO
    {
        public int Id { get; set; }
        public int NumeroPartidoFifa { get; set; }
        public string Fase { get; set; } = string.Empty;
        public string Grupo { get; set; } = string.Empty;
        public int SeleccionLocalId { get; set; }
        public string SeleccionLocal { get; set; } = string.Empty;
        public int SeleccionVisitanteId { get; set; }
        public string SeleccionVisitante { get; set; } = string.Empty;
        public DateTime FechaHoraUtc { get; set; }
        public DateTime FechaHoraEt { get; set; }
        public int SedeId { get; set; }
        public string Estado { get; set; } = string.Empty;
        public int? GolesLocal { get; set; }
        public int? GolesVisitante { get; set; }
        public CuotasDTO Cuotas { get; set; } = new CuotasDTO();
        [JsonPropertyName("resultado1x2")]
        public string? Resultado1X2 { get; set; }
    }
}
