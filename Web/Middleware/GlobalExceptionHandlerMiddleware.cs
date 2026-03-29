using System.Net;

namespace MealPilot.Web.Middleware;

public sealed class GlobalExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public GlobalExceptionHandlerMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionHandlerMiddleware> logger,
        IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception on {Method} {Path}",
                context.Request.Method, context.Request.Path);

            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, message) = exception switch
        {
            ArgumentException        => (HttpStatusCode.BadRequest,            exception.Message),
            InvalidOperationException => (HttpStatusCode.BadRequest,           exception.Message),
            UnauthorizedAccessException => (HttpStatusCode.Unauthorized,       "Access denied."),
            KeyNotFoundException     => (HttpStatusCode.NotFound,              "Resource not found."),
            _                        => (HttpStatusCode.InternalServerError,   "An unexpected error occurred.")
        };

        context.Response.StatusCode = (int)statusCode;

        if (IsApiRequest(context))
        {
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new
            {
                error = message,
                detail = _env.IsDevelopment() ? exception.ToString() : null
            });
        }
        else
        {
            context.Response.Redirect($"/Home/Error?code={(int)statusCode}");
        }
    }

    private static bool IsApiRequest(HttpContext context) =>
        context.Request.Path.StartsWithSegments("/api") ||
        context.Request.Headers.Accept.ToString().Contains("application/json");
}
