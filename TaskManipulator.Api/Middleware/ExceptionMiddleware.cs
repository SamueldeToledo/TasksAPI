using System.Net;
using TaskManipulator.Domain.Entities;

namespace TaskManipulator.Api.Middleware;

public sealed class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            if (context.Response.HasStarted)
            {
                _logger.LogError(exception, "A resposta já havia começado quando ocorreu uma exceção.");
                throw;
            }

            var (statusCode, title) = exception switch
            {
                UsuarioJaExisteException => ((int)HttpStatusCode.Conflict, "Já existe um usuário com este nome."),
                _ => ((int)HttpStatusCode.InternalServerError, "Ocorreu um erro interno.")
            };

            if (statusCode == (int)HttpStatusCode.InternalServerError)
                _logger.LogError(exception, "Erro não tratado durante a requisição.");
            else
                _logger.LogWarning(exception, "A requisição foi rejeitada por uma regra de negócio.");

            context.Response.Clear();
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/problem+json";

            await context.Response.WriteAsJsonAsync(new
            {
                status = statusCode,
                title,
                traceId = context.TraceIdentifier
            });
        }
    }
}
