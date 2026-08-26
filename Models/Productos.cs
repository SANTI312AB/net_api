using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace net_api.Models;

public class Productos
{
    [Key]
    public int id_producto { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public decimal Precio { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime FechaEdicion {get; set;}

    [ForeignKey("Categorias")]
    public int? id_categoria { get; set; }


    [ForeignKey("Usuario")]
    public int? id_usuario { get; set; }

    // Nullable
    [ForeignKey(nameof(id_categoria))]
    public Categorias? Categorias { get; set; }


    [ForeignKey(nameof(id_usuario))]
    public Usuario Usuario { get; set; } = null!;
}