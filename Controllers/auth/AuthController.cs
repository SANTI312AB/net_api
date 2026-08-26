using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using net_api.Controllers.auth.dto;
using net_api.Data;
using net_api.Models;
using net_api.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using MailKit.Net.Smtp;
using MimeKit;
using Microsoft.Extensions.Hosting;

namespace net_api.Controllers
{

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly TokenService _tokenService;
    private readonly CredentialsService _credentialsService;

    private readonly IWebHostEnvironment _environment;
    private readonly TemplateService _templateService;

    public AuthController(AppDbContext context, TokenService tokenService, CredentialsService credentialsService, IWebHostEnvironment environment)
        {
            _context = context;
            _tokenService = tokenService;
            _credentialsService = credentialsService;
            _environment = environment;
            _templateService = new TemplateService(environment);
        }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        if (await _context.Usuarios.AnyAsync(u => u.Email == dto.Email))
            return BadRequest(new { Message = "El correo electrónico ya está registrado." });

        var usuario = new Usuario
        {
            Nombre = dto.Nombre,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Rol = "Usuario",
            IsActive = true,
            IsVerified = false // Inicialmente no verificado
        };

        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();

        await GenerateOTP(usuario.id_usuario); // Generar y enviar OTP

        return Ok(new { Message = "Usuario registrado con éxito." });
    }

    private async Task<String> GenerateOTP (int userId)
    {
        // Generar un código OTP de 6 dígitos
        var random = new Random();
        var otpCode = random.Next(100000, 999999).ToString();

        // Guardar el OTP en la base de datos con una expiración de 5 minutos
        var otp = new Otp
        {
            code = otpCode,
            expiration = DateTime.UtcNow.AddMinutes(5),
            IsUsed = false,
            id_usuario = userId
        };

        _context.Otps.Add(otp);
        await _context.SaveChangesAsync();

        // Enviar correo electrónico con el código OTP
        await SendOtpEmailAsync(userId, otpCode);

        return otpCode;
    }

    private async Task SendOtpEmailAsync(int userId, string otpCode)
    {
        // Obtener datos del usuario
        var usuario = await _context.Usuarios.FindAsync(userId);
        if (usuario == null) return;

        // Obtener configuración SMTP
        var smtpConfig = await _credentialsService.GetSmtpConfigAsync();
        var smtpClient = await _credentialsService.GetSmtpClientAsync();

        await smtpClient.ConnectAsync(smtpConfig.Host, 587, false);
        await smtpClient.AuthenticateAsync(smtpConfig.User, smtpConfig.Pass);

        var message = new MimeMessage();
        var fromParts = smtpConfig.From.Split('<');
        var fromEmail = fromParts[1].Trim('>');
        var fromName = fromParts[0].Trim('"').Trim(' ');
        message.From.Add(new MailboxAddress(fromName, fromEmail));
        message.To.Add(MailboxAddress.Parse(usuario.Email));
        message.Subject = "Código de verificación OTP";

        var templateData = new { Code = otpCode, Expiration = "5 minutos" };
        var bodyText = _templateService.Render("otp_email.txt", templateData);
        message.Body = new TextPart("html") { Text = bodyText };

        await smtpClient.SendAsync(message);
        await smtpClient.DisconnectAsync(true);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var usuario = await _context.Usuarios
            .Include(u => u.RefreshTokens)
            .FirstOrDefaultAsync(u => u.Email == dto.Email);

        if (usuario == null || !BCrypt.Net.BCrypt.Verify(dto.Password, usuario.PasswordHash))
            return Unauthorized(new { Message = "Credenciales inválidas." });

        if (!usuario.IsActive)
            return Unauthorized(new { Message = "Su cuenta ha sido bloqueada. Contacte al administrador." });

        if (!usuario.IsVerified)
            return Unauthorized(new { Message = "Su cuenta no está verificada." });

        // Crear Tokens
        var accessToken = _tokenService.GenerateAccessToken(usuario);
        var refreshToken = _tokenService.GenerateRefreshToken();

        usuario.RefreshTokens.Add(refreshToken);
        await _context.SaveChangesAsync();

        return Ok(new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken.Token,
            Expiracion = refreshToken.FechaExpiracion
        });
    }

    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDto dto)
    {
        var usuario = await _context.Usuarios
            .Include(u => u.RefreshTokens)
            .FirstOrDefaultAsync(u => u.RefreshTokens.Any(t => t.Token == dto.RefreshToken));

        if (usuario == null)
            return BadRequest(new { Message = "Token de refresco inválido." });

        var refreshTokenExistente = usuario.RefreshTokens.Single(t => t.Token == dto.RefreshToken);

        if (!refreshTokenExistente.EsActivo)
            return BadRequest(new { Message = "El token de refresco ha expirado o ha sido revocado." });

        if (!usuario.IsActive || !usuario.IsVerified)
        {
            refreshTokenExistente.FechaRevocado = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return Unauthorized(new { Message = "Su cuenta está bloqueada o no verificada." });
        }

        // Revocar el refresh token actual
        refreshTokenExistente.FechaRevocado = DateTime.UtcNow;

        // Generar el nuevo par de tokens
        var newAccessToken = _tokenService.GenerateAccessToken(usuario);
        var newRefreshToken = _tokenService.GenerateRefreshToken();

        usuario.RefreshTokens.Add(newRefreshToken);
        await _context.SaveChangesAsync();

        return Ok(new AuthResponseDto
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken.Token,
            Expiracion = newRefreshToken.FechaExpiracion
        });
    }

    [HttpGet("show_user")]
    [Authorize]
    public async Task<IActionResult> ShowUser()
    {

        
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.id_usuario == userId);
        if (usuario == null)
            return NotFound(new { Message = "No se encontró ningún usuario." });

        return Ok(new
        {
            usuario.id_usuario,
            usuario.Nombre,
            usuario.Email,
            usuario.Rol
        });
    }


    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var usuario = await _context.Usuarios
            .Include(u => u.RefreshTokens)
            .FirstOrDefaultAsync(u => u.id_usuario == userId);

        if (usuario == null)
            return NotFound(new { Message = "No se encontró ningún usuario." });

        // Revocar todos los refresh tokens del usuario
        foreach (var token in usuario.RefreshTokens)
        {
            token.FechaRevocado = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();

        return Ok(new { Message = "Sesión cerrada con éxito." });
    }


    [HttpPost("change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.id_usuario == userId);
        if (usuario == null)
            return NotFound(new { Message = "No se encontró ningún usuario." });

        // Verificar la contraseña actual
        if (!BCrypt.Net.BCrypt.Verify(dto.ContrasenaActual, usuario.PasswordHash))
            return BadRequest(new { Message = "La contraseña actual es incorrecta." });

        // Actualizar la contraseña
        usuario.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.ContrasenaNueva);
        await _context.SaveChangesAsync();

        return Ok(new { Message = "Contraseña actualizada con éxito." });
    }

    [HttpPost("verify-otp")]
    public async Task<IActionResult> VerifyOTP([FromBody] VerifyOtpDto dto)
    {
        // 1. Validar que el OTP existe y no ha sido usado
        var otp = await _context.Otps
            .FirstOrDefaultAsync(o => o.code == dto.OtpCode && !o.IsUsed);

        if (otp == null)
            return BadRequest(new { Message = "Código OTP inválido o ya utilizado." });

        // 2. Verificar expiración (5 minutos)
        if (otp.expiration < DateTime.UtcNow)
            return BadRequest(new { Message = "El código OTP ha expirado." });

        // 3. Marcar como usado y guardar
        otp.IsUsed = true;
        await _context.SaveChangesAsync();

        // 4. Obtener usuario y marcar como verificado
        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.id_usuario == otp.id_usuario);

        if (usuario == null)
            return BadRequest(new { Message = "Usuario asociado no encontrado." });

        usuario.IsVerified = true;
        await _context.SaveChangesAsync();

        // 5. Generar tokens automáticamente después de verificación
        var accessToken = _tokenService.GenerateAccessToken(usuario);
        var refreshToken = _tokenService.GenerateRefreshToken();
        usuario.RefreshTokens.Add(refreshToken);
        await _context.SaveChangesAsync();

        return Ok(new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken.Token,
            Expiracion = refreshToken.FechaExpiracion,
            Message = "Cuenta verificada exitosamente."
        });
    }

}

}