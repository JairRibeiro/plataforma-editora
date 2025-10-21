using Microsoft.AspNetCore.Http.Features;
using Plataforma.Repository.ITransactionManager;
using Plataforma.Shared.Attributes;
using Plataforma.Shared.DTOs;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Net;
using System.Text.Json;

namespace Plataforma.API.Middleware;

public class ApiMiddleware(
    ITransactionManager transactionManager,
    ILogger<ApiMiddleware> logger) : IMiddleware
{
    private static readonly JsonSerializerOptions _jsonSerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var stopwatch = Stopwatch.StartNew();
        var endpoint = context.Features.Get<IEndpointFeature>()?.Endpoint;
        var transactionAttribute = endpoint?.Metadata.GetMetadata<TransactionRequiredAttribute>();

        try
        {
            if (transactionAttribute != null)
            {
                await transactionManager.BeginTransactionAsync(transactionAttribute.IsolationLevel);
            }

            await next.Invoke(context);

            if (transactionAttribute != null)
            {
                await transactionManager.CommitTransactionsAsync();
            }

            stopwatch.Stop();
            logger.LogInformation(
                "Request processado com sucesso: {Method} {Path} [{ElapsedMs}ms]",
                context.Request.Method,
                context.Request.Path,
                stopwatch.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();

            logger.LogError(ex,
                "Erro ao processar request: {Method} {Path} - {Message} [{ElapsedMs}ms]",
                context.Request.Method,
                context.Request.Path,
                ex.Message,
                stopwatch.ElapsedMilliseconds);

            if (transactionAttribute != null)
            {
                await transactionManager.RollbackTransactionsAsync();
            }

            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, message, errors) = MapExceptionToResponse(exception);

        if (Activity.Current != null)
        {
            Activity.Current.SetStatus(ActivityStatusCode.Error, exception.Message);
            Activity.Current.SetTag("exception.type", exception.GetType().Name);
            Activity.Current.SetTag("exception.message", exception.Message);
            Activity.Current.SetTag("http.status_code", (int)statusCode);
        }

        context.Response.ContentType = "application/json;charset=utf-8";
        context.Response.StatusCode = (int)statusCode;

        var errorResponse = ApiResponse<object>.ErrorResponse(message, errors);

        await context.Response.WriteAsync(
            JsonSerializer.Serialize(errorResponse, _jsonSerializerOptions));
    }

    private static (HttpStatusCode statusCode, string message, List<string> errors) MapExceptionToResponse(Exception exception)
    {
        return exception switch
        {
            ArgumentException argEx => (
                HttpStatusCode.BadRequest,
                "Dados inválidos fornecidos",
                new List<string> { argEx.Message }
            ),
            ValidationException valEx => (
                HttpStatusCode.BadRequest,
                "Erro de validação",
                new List<string> { valEx.Message }
            ),
            InvalidOperationException invEx => (
                HttpStatusCode.NotFound,
                invEx.Message,
                new List<string> { invEx.Message }
            ),
            UnauthorizedAccessException => (
                HttpStatusCode.Unauthorized,
                "Acesso não autorizado",
                new List<string> { "Você não tem permissão para acessar este recurso" }
            ),
            _ => (
                HttpStatusCode.InternalServerError,
                "Erro interno do servidor",
                new List<string> { "Ocorreu um erro inesperado. Tente novamente mais tarde." }
            )
        };
    }
}