using BancoApi.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace BancoApi.Middleware;

/// <summary>Converte excecoes em respostas JSON padronizadas (ProblemDetails) com o status HTTP correto.</summary>
public class TratamentoErrosMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<TratamentoErrosMiddleware> _logger;

    public TratamentoErrosMiddleware(RequestDelegate next, ILogger<TratamentoErrosMiddleware> logger)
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
            var (status, titulo) = ex switch
            {
                NaoEncontradoException => (StatusCodes.Status404NotFound, "Recurso não encontrado"),
                RegraNegocioException => (StatusCodes.Status400BadRequest, "Regra de negócio violada"),
                AcessoNegadoException => (StatusCodes.Status403Forbidden, "Acesso negado"),
                ConflitoException => (StatusCodes.Status409Conflict, "Conflito de dados"),
                NaoAutenticadoException => (StatusCodes.Status401Unauthorized, "Não autenticado"),
                _ => (StatusCodes.Status500InternalServerError, "Erro interno no servidor")
            };

            if (status == StatusCodes.Status500InternalServerError)
                _logger.LogError(ex, "Erro não tratado em {Metodo} {Caminho}", context.Request.Method, context.Request.Path);

            if (context.Response.HasStarted)
                throw;

            context.Response.Clear();
            context.Response.StatusCode = status;

            var problema = new ProblemDetails
            {
                Status = status,
                Title = titulo,
                Detail = status == StatusCodes.Status500InternalServerError
                    ? "Ocorreu um erro inesperado. Tente novamente mais tarde."
                    : ex.Message
            };

            await context.Response.WriteAsJsonAsync(problema);
        }
    }
}
