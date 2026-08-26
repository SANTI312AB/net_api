using System.IO;

namespace net_api.Services;

public class TemplateService
{
    private readonly IWebHostEnvironment _environment;

    public TemplateService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public string Render(string templateName, dynamic data)
    {
        var templatePath = Path.Combine(_environment.WebRootPath, "Templates", templateName);
        if (!File.Exists(templatePath))
            throw new FileNotFoundException($"Template no encontrado: {templatePath}");

        var template = File.ReadAllText(templatePath);

        foreach (var prop in data.GetType().GetProperties())
        {
            var placeholder = $"{{{prop.Name}}}";
            template = template.Replace(placeholder, prop.GetValue(data)?.ToString() ?? string.Empty);
        }

        return template;
    }
}