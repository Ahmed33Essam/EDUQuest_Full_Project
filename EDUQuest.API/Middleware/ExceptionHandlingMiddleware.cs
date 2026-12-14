using System.Net;
using Microsoft.EntityFrameworkCore;

namespace EDUQuest.API.Middleware;

/// <summary>
/// Maps thrown exceptions to status codes so controllers stay small and callers get a
/// predictable answer. Internal details (stack traces, SQL messages) never leave the API.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            var (status, message) = Map(ex);

            if (status == HttpStatusCode.InternalServerError)
            {
                _logger.LogError(ex, "Unhandled exception for {Method} {Path}", context.Request.Method, context.Request.Path);
            }
            else
            {
                _logger.LogInformation("{Method} {Path} answered {Status}: {Reason}",
                    context.Request.Method, context.Request.Path, (int)status, ex.Message);
            }

            if (context.Response.HasStarted)
            {
                // The response is already on its way out; nothing sensible can be added.
                throw;
            }

            context.Response.Clear();
            context.Response.StatusCode = (int)status;
            context.Response.ContentType = "application/json";

            await context.Response.WriteAsJsonAsync(new
            {
                status = (int)status,
                message
            });
        }
    }

    private static (HttpStatusCode Status, string Message) Map(Exception ex) => ex switch
    {
        KeyNotFoundException => (HttpStatusCode.NotFound, ex.Message),
        FileNotFoundException => (HttpStatusCode.NotFound, "The requested file was not found."),
        UnauthorizedAccessException => (HttpStatusCode.Unauthorized, "You are not allowed to do that."),
        InvalidOperationException => (HttpStatusCode.BadRequest, ex.Message),
        ArgumentException => (HttpStatusCode.BadRequest, ex.Message),
        DbUpdateException => (HttpStatusCode.BadRequest,
            "The change could not be saved: it breaks a data rule (a duplicate or a missing reference)."),
        _ => (HttpStatusCode.InternalServerError, "Something went wrong on the server.")
    };
}
