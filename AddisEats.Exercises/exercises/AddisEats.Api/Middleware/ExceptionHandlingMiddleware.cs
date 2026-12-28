using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _log;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> log)
    {
        _next = next;
        _log = log;
    }

    public async Task InvokeAsync(HttpContext ctx)
    {
        try
        {
            await _next(ctx);
        }
        catch (Exception ex)
        {
            _log.LogError(
                ex,
                "Unhandled exception on {Method} {Path}. TraceId: {TraceId}",
                ctx.Request.Method,
                ctx.Request.Path,
                ctx.TraceIdentifier);

            if (ctx.Response.HasStarted) throw;

            ctx.Response.Clear();
            ctx.Response.StatusCode = StatusCodes.Status500InternalServerError;
            ctx.Response.ContentType = "application/problem+json";

            var pd = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "INTERNAL_ERROR",
                Detail = "An unexpected error occurred."
            };

            pd.Extensions["code"] = "INTERNAL_ERROR";
            pd.Extensions["traceId"] = ctx.TraceIdentifier;

            await ctx.Response.WriteAsJsonAsync(pd);
        }
    }
}