using System.Net.Http.Json;
using System.Text.Json;
using MismaCasaApp.Models;

namespace MismaCasaApp.Services;

public class ApiService
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    public ApiService()
    {
        string baseUrl = DeviceInfo.Platform == DevicePlatform.Android
            ? "http://10.0.2.2:8080"
            : "http://localhost:8080";

        _httpClient = new HttpClient { BaseAddress = new Uri(baseUrl) };
    }

    public async Task<UsuarioResponse> LoginAsync(string email, string contrasena)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "/api/auth/login",
            new LoginRequest(email, contrasena),
            _jsonOptions);

        if (response.IsSuccessStatusCode)
        {
            var usuario = await response.Content.ReadFromJsonAsync<UsuarioResponse>(_jsonOptions);
            return usuario ?? throw new Exception("Respuesta vacía del servidor");
        }

        var error = await response.Content.ReadFromJsonAsync<ErrorResponse>(_jsonOptions);
        throw new Exception(error?.Error ?? "Error al iniciar sesión");
    }

    public async Task RegistrarAsync(RegistroRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "/api/auth/registro",
            request,
            _jsonOptions);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadFromJsonAsync<ErrorResponse>(_jsonOptions);
            throw new Exception(error?.Error ?? "Error al registrar usuario");
        }
    }
}