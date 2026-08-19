using System.Net;
using System.Text.Json;

namespace Estoque.Api.Middleware;

/// <summary>
/// Captura qualquer exceção não tratada nos controllers/serviços e devolve
/// uma resposta JSON padronizada, evitando expor stack traces ao cliente.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro não tratado ao processar {Method} {Path}", context.Request.Method, context.Request.Path);

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            var resposta = JsonSerializer.Serialize(new
            {
                erro = "Ocorreu um erro inesperado. Tente novamente em instantes.",
                codigo = "ERRO_INTERNO"
            });

            await context.Response.WriteAsync(resposta);
        }
    }
}