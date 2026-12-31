using Project.Application.Interfaces;
using Project.Domain.Responses;
using Microsoft.AspNetCore.Http;

namespace Project.Application.Services;

/// <summary>
/// Decides how each kind of error looks. Errors come from several places: exceptions, validation
/// and the token check. They all use this class, so they cannot start to look different.
/// </summary>
public partial class ErrorResponseFactory : IErrorResponseFactory
{
    public ProblemDetails CreateValidationError(string instance, IDictionary<string, string[]> errors)
    {
        return new ProblemDetails
        {
            Type = "/errors/validation",
            Title = "Unprocessable Entity",
            Status = StatusCodes.Status422UnprocessableEntity,
            Detail = "One or more validation errors occurred.",
            Instance = instance,

            // Listed by field, so the app can show each message next to the right input.
            Extensions = { ["errors"] = errors }
        };
    }

    public ProblemDetails CreateConflictError(string instance, string? detail = null)
    {
        return new ProblemDetails
        {
            Type = "/errors/conflict",
            Title = "Conflict",
            Status = StatusCodes.Status409Conflict,
            Detail = detail ?? "The request conflicts with the current state of the resource.",
            Instance = instance
        };
    }

    // The other errors follow the same shape: 400, 401, 403, 404 and 500.
}
