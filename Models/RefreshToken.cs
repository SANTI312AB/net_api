
namespace net_api.Models;

using System.ComponentModel.DataAnnotations;

public class RefreshToken
{
    [Key]
    public int id_token { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime FechaExpiracion { get; set; }
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public DateTime? FechaRevocado { get; set; }

    // Propiedad calculada para validar vigencia
    public bool EsActivo => FechaRevocado == null && DateTime.UtcNow < FechaExpiracion;

    // Llave foránea y navegación
    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;
}