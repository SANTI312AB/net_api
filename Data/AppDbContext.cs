using Microsoft.EntityFrameworkCore;
using net_api.Models;

namespace net_api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Productos> Productos => Set<Productos>();

    public DbSet<Categorias> Categorias { get; set; } = null!;

    public DbSet<Usuario> Usuarios { get; set; } = null!;

    public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;

    public DbSet<GeneralesApp> GeneralesApp { get; set; } = null!;

    public DbSet<Otp> Otps { get; set; } = null!;
}