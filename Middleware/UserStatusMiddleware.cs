using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using net_api.Data;

namespace net_api.Middleware;

public class UserStatusMiddleware
{
    private readonly RequestDelegate _next;

    public UserStatusMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, AppDbContext db)
    {
        var endpoint = context.GetEndpoint();
        var requiresAuth = endpoint?.Metadata.GetMetadata<IAuthorizeData>() != null
                           && endpoint.Metadata.GetMetadata<IAllowAnonymous>() == null;

        if (requiresAuth && context.User.Identity?.IsAuthenticated == true)
        {
            var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (int.TryParse(userIdClaim, out var userId))
            {
                var usuario = await db.Usuarios.AsNoTracking()
                    .FirstOrDefaultAsync(u => u.id_usuario == userId);

                if (usuario == null)
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsJsonAsync(new { Message = "Usuario no encontrado." });
                    return;
                }

                if (!usuario.IsActive || !usuario.IsVerified)
                {
                    var mensaje = !usuario.IsActive
                        ? "Su cuenta ha sido bloqueada. Contacte al administrador."
                        : "Su cuenta no está verificada.";

                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsJsonAsync(new { Message = mensaje });
                    return;
                }

                context.User = new ClaimsPrincipal(new ClaimsIdentity(
                    new[]
                    {
                        new Claim(ClaimTypes.NameIdentifier, usuario.id_usuario.ToString()),
                        new Claim(ClaimTypes.Email, usuario.Email),
                        new Claim(ClaimTypes.Name, usuario.Nombre),
                        new Claim(ClaimTypes.Role, usuario.Rol),
                        new Claim("IsActive", usuario.IsActive.ToString()),
                        new Claim("IsVerified", usuario.IsVerified.ToString())
                    },
                    context.User.Identity?.AuthenticationType));
            }
        }

        await _next(context);
    }
}
