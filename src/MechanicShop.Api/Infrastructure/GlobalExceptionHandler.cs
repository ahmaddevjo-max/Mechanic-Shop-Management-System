using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace MechanicShop.Api.Infrastructure;

public class GlobalExceptionHandler(
    IProblemDetailsService problemDetailsService,
    IHostEnvironment environment) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken ct)
    {

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

        var problemDetails = environment.IsDevelopment()
            ? new ProblemDetails
            {
                Type = exception.GetType().Name,
                Title = "Application Error",
                Detail = exception.Message
            }
            : new ProblemDetails
            {
                Title = "An unexpected error occurred.",
                Detail = "Something went wrong on our side. Please try again later."
            };

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = problemDetails
        });
    }
}