using Microsoft.AspNetCore.Mvc;
using TaskApi.Exceptions;

namespace TaskApi.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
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
            catch (NotFoundException ex)
            {
                await WriteProblemDetails(context, 404, "Resource not found", ex.Message);
            }
            catch (ConflictException ex)
            {
                await WriteProblemDetails(context, 409, "Conflict", ex.Message);
            }
            catch (DueDateInPastException ex)
            {
                await WriteProblemDetails(context, 422, "Unprocessable Entity", ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception");
                await WriteProblemDetails(context, 500, "An unexpected error occurred.",
                    "Please contact support with your traceId.");
            }
        }

        private static async Task WriteProblemDetails(HttpContext ctx, int status, string title, string detail)
        {
            ctx.Response.StatusCode = status;
            ctx.Response.ContentType = "application/problem+json";

            var problem = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = detail
                
            };

            await ctx.Response.WriteAsJsonAsync(problem);
        }
    }
}