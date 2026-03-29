using System.Net;
using MealPilot.Web.Middleware;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Moq;

namespace MealPilot.Tests.Web.Middleware;

public class GlobalExceptionHandlerMiddlewareTests
{
    private readonly Mock<ILogger<GlobalExceptionHandlerMiddleware>> _loggerMock = new();
    private readonly Mock<IHostEnvironment> _envMock = new();

    private GlobalExceptionHandlerMiddleware CreateMiddleware(RequestDelegate next)
    {
        _envMock.Setup(e => e.EnvironmentName).Returns("Production");
        return new GlobalExceptionHandlerMiddleware(next, _loggerMock.Object, _envMock.Object);
    }

    [Fact]
    public async Task InvokeAsync_NoException_PassesThrough()
    {
        var middleware = CreateMiddleware(_ => Task.CompletedTask);
        var context = new DefaultHttpContext();

        await middleware.InvokeAsync(context);

        Assert.Equal(200, context.Response.StatusCode);
    }

    [Fact]
    public async Task InvokeAsync_ArgumentException_Returns400()
    {
        var middleware = CreateMiddleware(_ => throw new ArgumentException("Bad input"));
        var context = new DefaultHttpContext();
        context.Request.Headers.Accept = "application/json";
        context.Response.Body = new MemoryStream();

        await middleware.InvokeAsync(context);

        Assert.Equal((int)HttpStatusCode.BadRequest, context.Response.StatusCode);
    }

    [Fact]
    public async Task InvokeAsync_InvalidOperationException_Returns400()
    {
        var middleware = CreateMiddleware(_ => throw new InvalidOperationException("Invalid op"));
        var context = new DefaultHttpContext();
        context.Request.Headers.Accept = "application/json";
        context.Response.Body = new MemoryStream();

        await middleware.InvokeAsync(context);

        Assert.Equal((int)HttpStatusCode.BadRequest, context.Response.StatusCode);
    }

    [Fact]
    public async Task InvokeAsync_UnauthorizedAccessException_Returns401()
    {
        var middleware = CreateMiddleware(_ => throw new UnauthorizedAccessException());
        var context = new DefaultHttpContext();
        context.Request.Headers.Accept = "application/json";
        context.Response.Body = new MemoryStream();

        await middleware.InvokeAsync(context);

        Assert.Equal((int)HttpStatusCode.Unauthorized, context.Response.StatusCode);
    }

    [Fact]
    public async Task InvokeAsync_KeyNotFoundException_Returns404()
    {
        var middleware = CreateMiddleware(_ => throw new KeyNotFoundException());
        var context = new DefaultHttpContext();
        context.Request.Headers.Accept = "application/json";
        context.Response.Body = new MemoryStream();

        await middleware.InvokeAsync(context);

        Assert.Equal((int)HttpStatusCode.NotFound, context.Response.StatusCode);
    }

    [Fact]
    public async Task InvokeAsync_GenericException_Returns500()
    {
        var middleware = CreateMiddleware(_ => throw new Exception("Boom"));
        var context = new DefaultHttpContext();
        context.Request.Headers.Accept = "application/json";
        context.Response.Body = new MemoryStream();

        await middleware.InvokeAsync(context);

        Assert.Equal((int)HttpStatusCode.InternalServerError, context.Response.StatusCode);
    }

    [Fact]
    public async Task InvokeAsync_NonApiRequest_Redirects()
    {
        var middleware = CreateMiddleware(_ => throw new Exception("Boom"));
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();

        await middleware.InvokeAsync(context);

        Assert.Equal(302, context.Response.StatusCode);
    }
}
