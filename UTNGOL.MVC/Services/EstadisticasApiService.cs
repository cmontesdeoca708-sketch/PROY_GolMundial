using System.Text;
using System.Text.Json;
using UTNGOL.Web.Models.DTOs;

namespace UTNGOL.Web.Services
{
    public class EstadisticasApiService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonOptions;

        public EstadisticasApiService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("Estadisticas");
            _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        }

        private async Task HandleErrorAsync(HttpResponseMessage response)
        {
            if (!response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var message = "Error en la API de Estadisticas";
                try
                {
                    var errorObj = JsonSerializer.Deserialize<JsonElement>(content);
                    if (errorObj.TryGetProperty("error", out var err)) message = err.GetString();
                    else if (errorObj.TryGetProperty("mensaje", out var msj)) message = msj.GetString();
                    else if (errorObj.TryGetProperty("title", out var title)) message = title.GetString();
                }
                catch { }
                throw new ApiException(message ?? "Error desconocido", (int)response.StatusCode);
            }
        }

        public async Task<List<string>> ObtenerPaisesAsync()
        {
            var response = await _httpClient.GetAsync("paises");
            await HandleErrorAsync(response);
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<string>>(content, _jsonOptions)!;
        }

        public async Task<List<EquipoDTO>> ObtenerEquiposAsync(string? grupo = null)
        {
            var url = string.IsNullOrEmpty(grupo) ? "equipos" : $"equipos?grupo={Uri.EscapeDataString(grupo)}";
            var response = await _httpClient.GetAsync(url);
            await HandleErrorAsync(response);
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<EquipoDTO>>(content, _jsonOptions)!;
        }

        public async Task<EquipoDTO> ObtenerEquipoAsync(int id)
        {
            var response = await _httpClient.GetAsync($"equipos/{id}");
            await HandleErrorAsync(response);
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<EquipoDTO>(content, _jsonOptions)!;
        }

        public async Task<List<GrupoDTO>> ObtenerGruposAsync()
        {
            var response = await _httpClient.GetAsync("grupos");
            await HandleErrorAsync(response);
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<GrupoDTO>>(content, _jsonOptions)!;
        }

        public async Task<List<SedeDTO>> ObtenerSedesAsync()
        {
            var response = await _httpClient.GetAsync("sedes");
            await HandleErrorAsync(response);
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<SedeDTO>>(content, _jsonOptions)!;
        }

        public async Task<List<PartidoDTO>> ObtenerPartidosAsync(string? estado = null)
        {
            var url = string.IsNullOrEmpty(estado) ? "partidos" : $"partidos?estado={Uri.EscapeDataString(estado)}";
            var response = await _httpClient.GetAsync(url);
            await HandleErrorAsync(response);
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<PartidoDTO>>(content, _jsonOptions)!;
        }

        public async Task<PartidoDTO> ObtenerPartidoAsync(int id)
        {
            var response = await _httpClient.GetAsync($"partidos/{id}");
            await HandleErrorAsync(response);
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<PartidoDTO>(content, _jsonOptions)!;
        }

        public async Task<PartidoDTO> CrearPartidoAsync(JsonElement dto)
        {
            var content = new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("admin/partidos", content);
            await HandleErrorAsync(response);
            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<PartidoDTO>(responseContent, _jsonOptions)!;
        }

        public async Task<PartidoDTO> ActualizarPartidoAsync(int id, JsonElement dto)
        {
            var content = new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"admin/partidos/{id}", content);
            await HandleErrorAsync(response);
            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<PartidoDTO>(responseContent, _jsonOptions)!;
        }

        public async Task EliminarPartidoAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"admin/partidos/{id}");
            await HandleErrorAsync(response);
        }

        public async Task<PartidoDTO> FinalizarPartidoAsync(int id, int golesLocal, int golesVisitante)
        {
            var payload = new { golesLocal, golesVisitante };
            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"admin/partidos/{id}/finalizar", content);
            await HandleErrorAsync(response);
            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<PartidoDTO>(responseContent, _jsonOptions)!;
        }
    }
}
