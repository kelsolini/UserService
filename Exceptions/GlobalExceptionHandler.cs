using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using UserService.Dtos;

namespace UserService.Exceptions;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception ex, CancellationToken ct)
    {
        var (status, message) = ex switch
        {
            ApiException e => (e.Status, e.Message),
            DbUpdateException { InnerException: PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } }
                => (409, "Value already exists"),
            _ => (500, "Internal server error")
        };

        if (status == 500) logger.LogError(ex, "Unexpected error");

        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(ErrorResponse.Of(status, message), ct);
        return true;
    }
}