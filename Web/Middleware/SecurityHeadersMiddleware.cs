namespace MealPilot.Web.Middleware;

public sealed class SecurityHeadersMiddleware
{
    private readonly RequestDelegate _next;

    public SecurityHeadersMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        var headers = context.Response.Headers;

        headers["X-Content-Type-Options"] = "nosniff";
        headers["X-Frame-Options"]        = "DENY";
        headers["X-XSS-Protection"]       = "0";
        headers["Referrer-Policy"]        = "strict-origin-when-cross-origin";
        headers["Permissions-Policy"]     = "camera=(), microphone=(), geolocation=()";

        headers["Content-Security-Policy"] = string.Join("; ",
            "default-src 'self'",
            "script-src  'self' 'unsafe-inline' https://cdnjs.cloudflare.com",
            "style-src   'self' 'unsafe-inline' https://fonts.googleapis.com",
            "font-src    'self' https://fonts.gstatic.com",
            "img-src     'self' data:",
            "frame-ancestors 'none'",
            "base-uri    'self'",
            "form-action 'self'"
        );

        await _next(context);
    }
}
