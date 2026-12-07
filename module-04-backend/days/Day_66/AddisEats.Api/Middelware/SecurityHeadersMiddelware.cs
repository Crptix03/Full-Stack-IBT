namespace AddisEats.Api.Middelware;

public class SecurityHeadersMiddelware
{
    private readonly RequestDelegate _next;
    public SecurityHeadersMiddelware(RequestDelegate next)
    {
        _next = next;
    }
    public async Task InvokeAsync(HttpContext context)
    {
        // Add security headers to the response
        context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
        context.Response.Headers.Add("X-Frame-Options", "DENY");
        context.Response.Headers.Add("Referrer-Policy", "no-referrer");
        context.Response.Headers.Add("Content-Security-Policy", "default-src 'none'");
        context.Response.Headers.Remove("Server");
        await _next(context);
    }
}