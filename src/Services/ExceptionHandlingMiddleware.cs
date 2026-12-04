using Sprint3.DTOs;
using Sprint3.Services;
using Microsoft.EntityFrameworkCore;

namespace Sprint3.Services;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext contexto)
    {
        try
        {
            await _next(contexto);
        }
        catch (AppException ex)
        {
            await Responder(contexto, ex.StatusCode, ex.Message, ex.Erros);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogWarning(ex, "Conflito ao gravar no banco de dados.");
            await Responder(contexto, StatusCodes.Status409Conflict,
                "A operação conflita com dados já existentes ou relacionados.", null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro não tratado em {Metodo} {Caminho}", contexto.Request.Method, contexto.Request.Path);
            await Responder(contexto, StatusCodes.Status500InternalServerError,
                "Ocorreu um erro interno. Tente novamente mais tarde.", null);
        }
    }

    private static async Task Responder(HttpContext contexto, int status, string mensagem, IEnumerable<string>? erros)
    {
        if (contexto.Response.HasStarted) return;

        contexto.Response.Clear();
        contexto.Response.StatusCode = status;
        await contexto.Response.WriteAsJsonAsync(ApiResponse.Erro(mensagem, erros));
    }
}
