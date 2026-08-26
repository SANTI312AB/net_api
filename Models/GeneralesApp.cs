
namespace net_api.Models;

using System.ComponentModel.DataAnnotations;

public class GeneralesApp
{
    [Key]
    public int Id_general_app { get; set; }
    public string atributo { get; set; } = string.Empty;
    public string ambiente { get; set; } = string.Empty;

    public string servicio { get; set; } = string.Empty;

    public string valor { get; set; } = string.Empty;

    public string nombre { get; set; } = string.Empty;
}