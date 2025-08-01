using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace InterviewProject.API.ExceptionHandlers
{
    internal sealed class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            await LogException(httpContext, exception, cancellationToken);
            return true;
        }

        private async Task LogException(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            if (exception != null)
            {
                _logger.LogError(exception, $"Exception occured: {exception.Message}");

                var problemDetails = exception switch
                {
                    ApplicationException => new ProblemDetails
                    {
                        Status = StatusCodes.Status400BadRequest,
                        Title = "Application error",
                        Detail = exception.Message
                    },
                    _ => new ProblemDetails
                    {
                        Status = StatusCodes.Status500InternalServerError,
                        Title = "Server error",
                        Detail = exception.Message
                    }
                };

                httpContext.Response.StatusCode = problemDetails.Status.Value;

                await httpContext.Response
        .           WriteAsJsonAsync(problemDetails, cancellationToken);
            }
        }
    }
}
