using System.Text;
using System.Text.Json;
using UTNGOL.Web.Models.DTOs;

namespace UTNGOL.Web.Services
{
    public class ApuestasApiService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonOptions;

        public ApuestasApiService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("Apuestas");
            _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        }

        private async Task HandleErrorAsync(HttpResponseMessage response)
        {
            if (!response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var message = "Error en la API";
                try
                {
                    var errorObj = JsonSerializer.Deserialize<JsonElement>(content);
                    if (errorObj.TryGetProperty("error", out var err)) message = err.GetString();
                    else if (errorObj.TryGetProperty("mensaje", out var msj)) message = msj.GetString();
                    else if (errorObj.TryGetProperty("title", out var title)) message = title.GetString();
                }
                catch 
                { 
                    if (!string.IsNullOrWhiteSpace(content))
                    {
                        message = $"Error {(int)response.StatusCode}: {(content.Length > 200 ? content.Substring(0, 200) + "..." : content)}";
                    }
                }
                throw new ApiException(message ?? $"Error desconocido {(int)response.StatusCode}", (int)response.StatusCode);
            }
        }

        public async Task<UsuarioResponseDTO> RegistroAsync(RegistroDTO dto)
        {
            var content = new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("auth/registro", content);
            await HandleErrorAsync(response);
            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<UsuarioResponseDTO>(responseContent, _jsonOptions)!;
        }

        public async Task<UsuarioResponseDTO> LoginAsync(LoginDTO dto)
        {
            var content = new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("auth/login", content);
            await HandleErrorAsync(response);
            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<UsuarioResponseDTO>(responseContent, _jsonOptions)!;
        }

        public async Task<JsonElement> ObtenerBilleteraAsync(int usuarioId)
        {
            var response = await _httpClient.GetAsync($"billetera/{usuarioId}");
            await HandleErrorAsync(response);
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<JsonElement>(content, _jsonOptions);
        }

        public async Task<JsonElement> CrearPrediccionAsync(PrediccionDTO dto)
        {
            var content = new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("predicciones", content);
            await HandleErrorAsync(response);
            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<JsonElement>(responseContent, _jsonOptions);
        }

        public async Task<List<JsonElement>> ObtenerPrediccionesDeUsuarioAsync(int usuarioId)
        {
            var response = await _httpClient.GetAsync($"predicciones/{usuarioId}");
            await HandleErrorAsync(response);
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<JsonElement>>(content, _jsonOptions)!;
        }

        public async Task<List<JsonElement>> ObtenerRankingAsync()
        {
            var response = await _httpClient.GetAsync("ranking");
            await HandleErrorAsync(response);
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<JsonElement>>(content, _jsonOptions)!;
        }

        public async Task<AplicarBonoResultadoDTO> AplicarBonoMasivoAsync()
        {
            var content = new StringContent("{}", Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("bono/aplicar-masivo", content);
            await HandleErrorAsync(response);
            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<AplicarBonoResultadoDTO>(responseContent, _jsonOptions)!;
        }

        public async Task<JsonElement> LiquidarPartidoAsync(ResultadoOficialDTO dto)
        {
            var content = new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("liquidacion", content);
            await HandleErrorAsync(response);
            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<JsonElement>(responseContent, _jsonOptions);
        }

        public async Task<List<UsuarioResponseDTO>> ListarUsuariosAsync()
        {
            var response = await _httpClient.GetAsync("usuarios");
            await HandleErrorAsync(response);
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<UsuarioResponseDTO>>(content, _jsonOptions)!;
        }

        public async Task<UsuarioResponseDTO> ObtenerUsuarioAsync(int id)
        {
            var response = await _httpClient.GetAsync($"usuarios/{id}");
            await HandleErrorAsync(response);
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<UsuarioResponseDTO>(content, _jsonOptions)!;
        }

        public async Task<UsuarioResponseDTO> ActualizarUsuarioAsync(int id, ActualizarUsuarioDTO dto)
        {
            var content = new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"usuarios/{id}", content);
            await HandleErrorAsync(response);
            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<UsuarioResponseDTO>(responseContent, _jsonOptions)!;
        }

        public async Task EliminarUsuarioAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"usuarios/{id}");
            await HandleErrorAsync(response);
        }

        public async Task<JsonElement> ObtenerConfiguracionAsync()
        {
            var response = await _httpClient.GetAsync("configuracion");
            await HandleErrorAsync(response);
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<JsonElement>(content, _jsonOptions);
        }
    }
}
