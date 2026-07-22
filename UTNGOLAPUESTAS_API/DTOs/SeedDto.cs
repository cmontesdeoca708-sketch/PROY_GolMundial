using System.Text.Json.Serialization;
namespace ProyectoUTNGOLApi.DTOs
{
    public class SeedRootDto
    {
        [JsonPropertyName("configuracionUtnGolCoin")]
        public ConfiguracionUtnGolCoinDto ConfiguracionUtnGolCoin { get; set; } = new();

        [JsonPropertyName("grupos")]
        public List<SeedGrupoDto> Grupos { get; set; } = new();

        [JsonPropertyName("sedes")]
        public List<SeedSedeDto> Sedes { get; set; } = new();

        [JsonPropertyName("selecciones")]
        public List<SeedSeleccionDto> Selecciones { get; set; } = new();

        [JsonPropertyName("partidos")]
        public List<SeedPartidoDto> Partidos { get; set; } = new();

    public class ConfiguracionUtnGolCoinDto
    {
        [JsonPropertyName("bonoBienvenida")]
        public decimal BonoBienvenida { get; set; }

        [JsonPropertyName("bonoDiarioSaldoCero")]
        public decimal BonoDiarioSaldoCero { get; set; }

        [JsonPropertyName("tipoPrediccion")]
        public string TipoPrediccion { get; set; } = "1X2";

        [JsonPropertyName("cuotasPorDefectoSugeridas")]
        public CuotasDefectoDto CuotasPorDefectoSugeridas { get; set; } = new();
    }

    public class CuotasDefectoDto
    {
        [JsonPropertyName("local")]
        public double Local { get; set; }

        [JsonPropertyName("empate")]
        public double Empate { get; set; }

        [JsonPropertyName("visitante")]
        public double Visitante { get; set; }
    }

    public class SeedPartidoDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("numeroPartidoFifa")]
        public int NumeroPartidoFifa { get; set; }

        [JsonPropertyName("fase")]
        public string Fase { get; set; } = string.Empty;

        [JsonPropertyName("grupo")]
        public string? Grupo { get; set; }

        [JsonPropertyName("seleccionLocalId")]
        public int SeleccionLocalId { get; set; }

        [JsonPropertyName("seleccionVisitanteId")]
        public int SeleccionVisitanteId { get; set; }

        [JsonPropertyName("fechaHoraUtc")]
        public DateTime FechaHoraUtc { get; set; }

        [JsonPropertyName("fechaHoraEt")]
        public DateTime? FechaHoraEt { get; set; }

        [JsonPropertyName("sedeId")]
        public int SedeId { get; set; }

        [JsonPropertyName("estado")]
        public string Estado { get; set; } = string.Empty;

        [JsonPropertyName("golesLocal")]
        public int? GolesLocal { get; set; }

        [JsonPropertyName("golesVisitante")]
        public int? GolesVisitante { get; set; }

        [JsonPropertyName("cuotas")]
        public SeedCuotasDto Cuotas { get; set; } = new();
    }

    public class SeedCuotasDto
    {
        [JsonPropertyName("local")]
        public double? Local { get; set; }

        [JsonPropertyName("empate")]
        public double? Empate { get; set; }

        [JsonPropertyName("visitante")]
        public double? Visitante { get; set; }
    }

    public class SeedGrupoDto
    {
        [JsonPropertyName("codigo")]
        public string Codigo { get; set; } = string.Empty;

        [JsonPropertyName("nombre")]
        public string Nombre { get; set; } = string.Empty;
    }

    public class SeedSedeDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("nombre")]
        public string Nombre { get; set; } = string.Empty;

        [JsonPropertyName("ciudad")]
        public string Ciudad { get; set; } = string.Empty;

        [JsonPropertyName("pais")]
        public string Pais { get; set; } = string.Empty;

        [JsonPropertyName("capacidadAprox")]
        public int CapacidadAprox { get; set; }
    }

    public class SeedSeleccionDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("codigoFifa")]
        public string CodigoFifa { get; set; } = string.Empty;

        [JsonPropertyName("nombre")]
        public string Nombre { get; set; } = string.Empty;

        [JsonPropertyName("grupo")]
        public string Grupo { get; set; } = string.Empty;

        [JsonPropertyName("confederacion")]
        public string Confederacion { get; set; } = string.Empty;

        [JsonPropertyName("esAnfitrion")]
        public bool EsAnfitrion { get; set; }

        [JsonPropertyName("clasificacion")]
        public string? Clasificacion { get; set; }
    }
}
}

