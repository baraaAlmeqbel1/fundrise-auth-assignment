
using FundRise.Core.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using static FundRise.Core.Exceptions.NotFoundException;

namespace FundRise.Api.Services
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(
            ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            var (statusCode, message) = exception switch
            {
                NotFoundException =>
                    (StatusCodes.Status404NotFound, exception.Message),

                ConflictException =>
                    (StatusCodes.Status409Conflict, exception.Message),

                ForbiddenException =>
                    (StatusCodes.Status403Forbidden, exception.Message),

                BadRequestException =>
                    (StatusCodes.Status400BadRequest, exception.Message),

                ArgumentException =>
                    (StatusCodes.Status400BadRequest, exception.Message),

                _ =>
                    (StatusCodes.Status500InternalServerError,
                     "An unexpected error occurred.")
            };

            if (statusCode == StatusCodes.Status500InternalServerError)
            {
                _logger.LogError(
                    exception,
                    "An unexpected error occurred.");
            }

            httpContext.Response.StatusCode = statusCode;

            await httpContext.Response.WriteAsJsonAsync(
                new { message },
                cancellationToken);

            return true;
        }
    }
}
