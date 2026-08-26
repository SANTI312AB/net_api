using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using net_api.Data;
using net_api.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace net_api.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class ProductosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Productos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Productos>>> GetProductos()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            return await _context.Productos
                .Include(p => p.Categorias)
                .Where(p => p.id_usuario == userId)
                .ToListAsync();
        }

        // GET: api/Productos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Productos>> GetProductos(int id)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var productos = await _context.Productos
                .Include(p => p.Categorias)
                .FirstOrDefaultAsync(p => p.id_producto == id && p.id_usuario == userId);

            if (productos == null)
            {
                return NotFound();
            }

            return productos;
        }

        // PUT: api/Productos/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProductos(int id, CrearProductoDto dto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var producto = await _context.Productos
                .FirstOrDefaultAsync(p => p.id_producto == id && p.id_usuario == userId);

            if (producto == null)
            {
                return NotFound();
            }

            if (dto.id_categoria > 0)
            {
                var existeCategoria = await _context.Categorias.FindAsync(dto.id_categoria);

                if (existeCategoria == null)
                {
                    return BadRequest(new { mensaje = "La categoría no existe." });
                }
            }

            producto.Nombre = dto.Nombre;
            producto.Precio = dto.Precio;
            producto.FechaEdicion= DateTime.UtcNow;
            producto.id_categoria = dto.id_categoria;

            await _context.SaveChangesAsync();
            return new JsonResult(producto);
        }

        // POST: api/Productos
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Productos>> PostProductos(CrearProductoDto dto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            // Si id_categoria es un entero no nullable, comprobamos que sea mayor que 0
            if (dto.id_categoria > 0)
            {
                var existeCategoria = await _context.Categorias.FindAsync(dto.id_categoria);

                if (existeCategoria == null)
                {
                    return BadRequest(new { mensaje = "La categoría no existe." });
                }
            }
            var producto = new Productos
            {
                Nombre = dto.Nombre,
                Precio = dto.Precio,
                FechaCreacion = DateTime.UtcNow,
                id_categoria = dto.id_categoria,
                id_usuario = userId
            };

            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();

            var productoCreado = await _context.Productos
             .Include(p => p.Categorias)
             .FirstAsync(p => p.id_producto == producto.id_producto);

            return new JsonResult(productoCreado);
        }

        // DELETE: api/Productos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProductos(int id)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var productos = await _context.Productos
                .FirstOrDefaultAsync(p => p.id_producto == id && p.id_usuario == userId);
            if (productos == null)
            {
                return NotFound();
            }

            _context.Productos.Remove(productos);
            await _context.SaveChangesAsync();

            return new JsonResult("Eliminado");
        }
    }
}
