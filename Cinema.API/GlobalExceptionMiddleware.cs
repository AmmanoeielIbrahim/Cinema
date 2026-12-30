using Cinema.ServicesAbstraction.Exceptions;
using Cinema.Shared.Dtos.Result;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Cinema.API
{
    public sealed class GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> _logger)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex) when (!context.RequestAborted.IsCancellationRequested)
            {
                if (context.Response.HasStarted) throw;
                var (status, message) = MapException(ex);

                if (status == StatusCodes.Status500InternalServerError)
                    _logger.LogError(ex, "Unhandled exception on {Method} {Path}",
                        context.Request.Method, context.Request.Path);
                else if (status == StatusCodes.Status409Conflict)
                    _logger.LogWarning(ex, "Conflict on {Method} {Path}: {Message}",
                        context.Request.Method, context.Request.Path, message);
                else if (status == StatusCodes.Status429TooManyRequests)
                    _logger.LogWarning(ex, "Rate limit exceeded on {Method} {Path}: {Message}",
                        context.Request.Method, context.Request.Path, message);

                context.Response.StatusCode = status;
                await context.Response.WriteAsJsonAsync(ApiResponse<object>.Failure(message));
            }
        }

        private static (int status, string message) MapException(Exception ex) => ex switch
        {
            NotFoundException e => (StatusCodes.Status404NotFound, e.Message),
            ConflictException e => (StatusCodes.Status409Conflict, e.Message),
            ForbiddenException e => (StatusCodes.Status403Forbidden, e.Message),
            UnauthenticationException e => (StatusCodes.Status401Unauthorized, e.Message),
            BadRequestException e => (StatusCodes.Status400BadRequest, e.Message),
            RateLimitException e => (StatusCodes.Status429TooManyRequests, e.Message),
            DbUpdateException { InnerException: SqlException { Number: 547 } }
                => (StatusCodes.Status409Conflict, "The item is linked to other data and cannot be deleted."),
            DbUpdateException { InnerException: SqlException { Number: 2601 or 2627 } }
                => (StatusCodes.Status409Conflict, "The item already exists."),
            DbUpdateConcurrencyException  // Race Condition
                => (StatusCodes.Status409Conflict, "The item was modified by another request, please try again."),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
        };
    }
}