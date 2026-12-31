using System.Diagnostics;
using Project.Domain.Responses;

namespace Project.API.Extensions;

public static class ProblemDetailsExtensions
{
    public static string GetInstance(this HttpContext context) =>
        $"{context.Request.Method} {context.Request.Path}";

    /// <summary>
    /// The user sends us this id, and we find the exact request in the log.
    /// </summary>
    public static ProblemDetails WithTraceId(this ProblemDetails problem, HttpContext context)
    {
        problem.Extensions["traceId"] = Activity.Current?.TraceId.ToString() ?? context.TraceIdentifier;
        return problem;
    }

    public static Task SendProblemAsync(
        this HttpContext context,
        ProblemDetails problem,
        CancellationToken ct = default)
    {
        context.Response.StatusCode = problem.Status;

        return context.Response.WriteAsJsonAsync(
            problem.WithTraceId(context),
            options: null,
            contentType: "application/problem+json",
            ct);
    }
}
