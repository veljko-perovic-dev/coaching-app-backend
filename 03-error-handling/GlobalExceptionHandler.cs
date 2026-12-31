using Project.API.Extensions;
using Project.Application.Interfaces;
using Project.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace Project.API.Exceptions;

/// <summary>
/// The only place where an exception becomes an HTTP response.
/// Endpoints and services just throw, they do not know about status codes.
/// </summary>
public class GlobalExceptionHandler(
    ILoggingService logger,
    IErrorResponseFactory errors) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var instance = httpContext.GetInstance();

        // Only our own exceptions show their message. InvalidOperationException, for example, is also thrown
        // by EF Core when a query is wrong. That is our bug, so the user must not get it as "bad request".
        var problem = exception switch
        {
            BusinessRuleException => errors.CreateBadRequestError(instance, exception.Message),
            LoginFailedException => errors.CreateAuthenticationError(instance, exception.Message),
            NotFoundException => errors.CreateNotFoundError(instance, exception.Message),
            ConflictException => errors.CreateConflictError(instance, exception.Message),
            _ => errors.CreateInternalServerError(instance)
        };

        // A wrong password is not an incident. If it were logged as an error, real errors would get lost among them.
        if (exception is ExpectedException)
        {
            logger.Warning("Request rejected", new { Instance = instance, problem.Status, exception.Message });
        }
        else
        {
            logger.Error("Unhandled exception", new { Instance = instance }, exception);
        }

        await httpContext.SendProblemAsync(problem, cancellationToken);

        return true;
    }
}
