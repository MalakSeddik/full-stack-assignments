namespace TaskApi.Middleware
{
    public class ApiVersionHeadersMiddleware
    {
        private readonly RequestDelegate _next;

        public ApiVersionHeadersMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            context.Response.OnStarting(() =>
            {
                context.Response.Headers["api-supported-versions"] = "1.0, 2.0";

                if (context.Request.Path.StartsWithSegments("/api/v1"))
                {
                    context.Response.Headers["api-deprecated-versions"] = "1.0";
                    context.Response.Headers["Sunset"] =
                        DateTime.UtcNow.AddYears(1).ToString("R");
                }

                return Task.CompletedTask;
            });

            await _next(context);
        }
    }
}