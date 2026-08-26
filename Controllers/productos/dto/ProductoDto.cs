using System.ComponentModel.DataAnnotations;

public class CrearProductoDto
{
    [Required]
    public string Nombre { get; set; } = "";

    [Range(0.01, double.MaxValue)]
    public decimal Precio { get; set; }

    [Required]
    public int id_categoria { get; set; }
}