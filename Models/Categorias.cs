using System.ComponentModel.DataAnnotations;

namespace net_api.Models;

public class Categorias
{
    [Key]
    public int id_categoria { get; set; }

    public required string nombre { get; set; }

    public ICollection<Productos>Productos{get; set;}= new List<Productos>();
}