using System.ComponentModel.DataAnnotations;
using FrituurApp.Shared.Domain;
using FrituurApp.Shared.Exceptions;
using FrituurApp.Shared.Logging;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Shared.Infrastructure.WebApi;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        (int statusCode, string title) = exception switch
        {
            BadHttpRequestException or DomainException
                => (StatusCodes.Status400BadRequest, "Bad Request"),
            ValidationException or ArgumentException
                => (StatusCodes.Status422UnprocessableEntity, "Validation Error"),
            NotFoundException
                => (StatusCodes.Status404NotFound, "Not Found"),
            UnauthorizedAccessException
                => (StatusCodes.Status401Unauthorized, "Unauthorized"),
            ConflictException or InvalidOperationException
                => (StatusCodes.Status409Conflict, "Conflict"),
            _ => (StatusCodes.Status500InternalServerError, "An error occurred")
        };

        if (statusCode == StatusCodes.Status500InternalServerError)
            logger.LogServerError(exception, exception.Message);
        else
            logger.LogClientError(title, exception.Message);

        ProblemDetails problemDetails = new()
        {
            Status = statusCode,
            Title = title,
            Detail = exception.Message
        };

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }
}
