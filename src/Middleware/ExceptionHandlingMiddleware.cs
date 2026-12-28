// Middleware/ExceptionHandlingMiddleware.cs
using ECommerce.Api.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace ECommerce.Api.Middleware;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            var (status, message) = ex switch
            {
                AppException app => (app.StatusCode, app.Message),
                DbUpdateConcurrencyException => (409, "The record was changed by someone else. Please retry."),
                DbUpdateException { InnerException: PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } }
                    => (409, "A record with the same value already exists."),
                _ => (500, "Something went wrong.")
            };

            if (status == 500) logger.LogError(ex, "Unhandled exception");

            var problem = new ProblemDetails { Status = status, Title = message };
            context.Response.StatusCode = status;
            await context.Response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json");
        }
    }
}