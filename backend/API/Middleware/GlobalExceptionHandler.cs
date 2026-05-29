using System.Text.Json;
using API.Business.Exceptions;
using API.Models;
using Microsoft.AspNetCore.Diagnostics;

namespace API.Middleware;

/// <summary>
/// Converts unhandled and business exceptions into consistent HTTP responses.
/// </summary>
public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;
    private readonly IHostEnvironment _environment;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IHostEnvironment environment)
    {
        _logger = logger;
        _environment = environment;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, response) = MapException(exception);

        if (statusCode >= StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(exception, "Unhandled exception while processing {Method} {Path}",
                httpContext.Request.Method,
                httpContext.Request.Path);
        }

        httpContext.Response.StatusCode = statusCode;
        httpContext.Response.ContentType = "application/json";

        if (response is not null)
        {
            await httpContext.Response.WriteAsync(
                JsonSerializer.Serialize(response, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                }),
                cancellationToken);
        }

        return true;
    }

    private (int StatusCode, ErrorResponse? Response) MapException(Exception exception)
    {
        return exception switch
        {
            ValidationException validation => (
                StatusCodes.Status400BadRequest,
                new ErrorResponse { Errors = validation.Errors }),
            ConflictException conflict => (
                StatusCodes.Status409Conflict,
                new ErrorResponse { Message = conflict.Message }),
            NotFoundException notFound => (
                StatusCodes.Status404NotFound,
                new ErrorResponse { Message = notFound.Message }),
            _ => (
                StatusCodes.Status500InternalServerError,
                new ErrorResponse
                {
                    Message = _environment.IsDevelopment()
                        ? exception.Message
                        : "An unexpected error occurred."
                })
        };
    }
}
