namespace MismaCasaApp.Models;

public record LoginRequest(string Email, string Contrasena);

public record RegistroRequest(
    string Nombre,
    string Email,
    string Contrasena,
    string FechaNac, // Formato "YYYY-MM-DD"
    string Rol       // "ESTUDIANTE" o "CASERO"
);

public class UsuarioResponse
{
    public long Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
}

public class ErrorResponse
{
    public string Error { get; set; } = string.Empty;
}