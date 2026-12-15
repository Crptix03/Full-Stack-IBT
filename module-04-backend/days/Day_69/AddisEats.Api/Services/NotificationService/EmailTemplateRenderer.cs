using System.Net;

namespace AddisEats.Api.Services.NotificationService;

public class EmailTemplateRenderer
{
    private readonly IWebHostEnvironment _environment;
    public EmailTemplateRenderer(IWebHostEnvironment environment)
    {
        _environment = environment;
    }
    public async Task<string> RenderHtmlAsync(string templateName, Dictionary<string, string> values, CancellationToken cancellationToken)
    {
        var path = Path.Combine(_environment.ContentRootPath, "EmailTemplates", $"{templateName}.html");
        var template = await File.ReadAllTextAsync(path, cancellationToken);
        foreach (var item in values)
        {
            var safeValue = WebUtility.HtmlEncode(item.Value);

            template = template.Replace($"{{{{{item.Key}}}}}", safeValue);
        }

        return template;
    }

    public async Task<string> RenderTextAsync(string templateName, Dictionary<string, string> values, CancellationToken cancellationToken)
    {
        var path = Path.Combine(_environment.ContentRootPath, "EmailTemplates", $"{templateName}.txt");
        var template = await File.ReadAllTextAsync(path, cancellationToken);
        foreach (var item in values)
        {
            template = template.Replace($"{{{{{item.Key}}}}}", item.Value);
        }

        return template;
    }
}
