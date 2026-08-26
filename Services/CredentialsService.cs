using System.Threading;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MailKit.Net.Smtp;
using net_api.Data;
using net_api.Models;

public class CredentialsService
{
    private readonly AppDbContext _context;
    private readonly ILogger<CredentialsService> _logger;
    private readonly SemaphoreSlim _cacheLock = new SemaphoreSlim(1, 1);

    // Control de caché en memoria
    private SmtpConfig? _smtpCache;
    private DateTime _cacheExpiresAt = DateTime.MinValue;
    private readonly TimeSpan _cacheTtl = TimeSpan.FromMinutes(30);

    public CredentialsService(AppDbContext context, ILogger<CredentialsService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<SmtpConfig> GetSmtpConfigAsync()
    {
        // 1. Verificación de caché (bloqueo rápido si está válida)
        if (_smtpCache != null && _cacheExpiresAt > DateTime.UtcNow)
        {
            return _smtpCache;
        }

        await _cacheLock.WaitAsync();
        try
        {
            // Verificación doble después de adquirir el lock
            if (_smtpCache != null && _cacheExpiresAt > DateTime.UtcNow)
            {
                return _smtpCache;
            }

            _logger.LogInformation("Cargando configuración SMTP desde la base de datos (Caché vacía o expirada)...");

            // 2. Consulta a la base de datos con EF Core
            // Filtrar por servicio "email"; opcionalmente por nombre (quitar restricción rigid "gmail")
            var settings = await _context.GeneralesApp
                .Where(e => e.servicio == "email" && e.nombre == "gmail") // Ajusta según tus necesidades
                .ToListAsync();

            // 3. Transformación a diccionario
            var config = settings
                .Where(s => !string.IsNullOrEmpty(s.atributo))
                .ToDictionary(s => s.atributo!, s => s.valor!);

            // 4. Validación de credenciales requeridas
            if (!config.TryGetValue("Login", out var login) || string.IsNullOrEmpty(login) ||
                !config.TryGetValue("SecretKey", out var secretKey) || string.IsNullOrEmpty(secretKey) ||
                !config.TryGetValue("Username", out var username) || string.IsNullOrEmpty(username))
            {
                throw new InvalidOperationException("No se encontraron las credenciales SMTP en la base de datos.");
            }

            // 5. Determinar Host (preferir de BD, fallback a Gmail)
            string host = config.TryGetValue("Host", out var hostValue) && !string.IsNullOrEmpty(hostValue)
                ? hostValue
                : "smtp.gmail.com";

            // 6. Creación del objeto SmtpConfig compatible con MailKit
            var smtpConfig = new SmtpConfig(host, login, secretKey, $"\"{username}\" <{login}>");

            // 7. Actualización de la caché
            _smtpCache = smtpConfig;
            _cacheExpiresAt = DateTime.UtcNow.Add(_cacheTtl);

            return smtpConfig;
        }
        finally
        {
            _cacheLock.Release();
        }
    }

    // Método auxiliar para obtener un SmtpClient listo para conectar desde MailKit
    // Nota: Los clientes de MailKit típicamente usan ConnectAsync/AuthenticateAsync,
    // pero este método configura las propiedades básicas para su uso posterior.
    public async Task<SmtpClient> GetSmtpClientAsync()
    {
        var config = await GetSmtpConfigAsync();
        var client = new SmtpClient();
        // MailKit SmtpClient típicamente se configura mediante ConnectAsync/AuthenticateAsync
        // Las propiedades están disponibles para su uso, pero requieren el patrón de conexión adecuado
        return client;
    }
}

public class SmtpConfig
{
    public string Host { get; set; } = string.Empty;
    public string User { get; set; } = string.Empty;
    public string Pass { get; set; } = string.Empty;
    public string From { get; set; } = string.Empty;

    public SmtpConfig(string host, string user, string pass, string from)
    {
        Host = host;
        User = user;
        Pass = pass;
        From = from;
    }
}