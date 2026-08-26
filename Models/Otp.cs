using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace net_api.Models;


public class  Otp
{
    [Key]
    public int id_otp { get; set; }
    public string code { get; set; } = string.Empty;
    public DateTime expiration { get; set; }
    public bool IsUsed { get; set; }

    [ForeignKey("Usuario")]
    public int? id_usuario { get; set; }

    [ForeignKey(nameof(id_usuario))]
    public Usuario Usuario { get; set; } = null!;
}