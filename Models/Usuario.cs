
namespace net_api.Models;

using System.ComponentModel.DataAnnotations;

public class Usuario
{
    [Key]
    public int id_usuario { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Rol { get; set; } = "Usuario"; // P. ej: "Admin", "Usuario"
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    public bool IsVerified { get; set; } = false;

    public bool IsActive { get; set; } = true;

    // Relación con Tokens de refresco
    public List<RefreshToken> RefreshTokens { get; set; } = new();

    public List<Productos> Productos { get; set; } = new();
}