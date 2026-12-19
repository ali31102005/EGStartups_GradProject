using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace EGStartups_Api.Exceptions
{
    public sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger,
    IProblemDetailsService problemDetailsService)
    : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {


            var statusCode = exception switch
            {
                UnauthorizedAccessException =>
                    StatusCodes.Status401Unauthorized,

                InvalidOperationException =>
                    StatusCodes.Status400BadRequest,

                FluentValidation.ValidationException =>
                    StatusCodes.Status400BadRequest,

                KeyNotFoundException =>
                    StatusCodes.Status404NotFound,

            _ => StatusCodes.Status500InternalServerError
            };

            if (statusCode == StatusCodes.Status500InternalServerError)
            {
                logger.LogError(
                    exception,
                    "An unexpected error occurred. TraceId: {TraceId}",
                    httpContext.TraceIdentifier);
            }
            else
            {
                logger.LogWarning(
                    "Request failed with status {StatusCode}: {Message}",
                    statusCode,
                    exception.Message);
            }

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = statusCode switch
                {
                    StatusCodes.Status400BadRequest => "Bad Request",
                    StatusCodes.Status401Unauthorized => "Unauthorized",
                    _ => "An unexpected error occurred."
                },
                Detail = statusCode == StatusCodes.Status500InternalServerError
                    ? "An error occurred while processing your request."
                    : exception.Message,
                Instance = httpContext.Request.Path
            };

            if (exception is ValidationException validationException)
            {
                var errors = validationException.Errors
                    .GroupBy(error => error.PropertyName)
                    .ToDictionary(
                        group => group.Key,
                        group => group.Select(error => error.ErrorMessage).ToArray());

                problemDetails = new ValidationProblemDetails(errors)
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "One or more validation errors occurred.",
                    Instance = httpContext.Request.Path
                };
            }



            problemDetails.Extensions["traceId"] =
            httpContext.TraceIdentifier;

            httpContext.Response.StatusCode = statusCode;

            await problemDetailsService.TryWriteAsync(
                new ProblemDetailsContext
                {
                    HttpContext = httpContext,
                    ProblemDetails = problemDetails
                });

            return true;

        }
    }
}

