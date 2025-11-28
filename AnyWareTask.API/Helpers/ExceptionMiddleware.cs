    using StackExchange.Redis;
    using System.Net;
    using System.Text.Json;

namespace AnyWareTask.API.Helpers
{

    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(httpContext, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            var response = new ApiCustomResponse<string>(
                statusCode: (int)HttpStatusCode.InternalServerError,
                message: "An unhandled error occurred.",
                success: false,
                data: null
            );

            // Check specifically for Redis connection errors during runtime
            if (exception is RedisConnectionException or RedisTimeoutException)
            {
                _logger.LogError(exception, "CRITICAL: Redis server connection failed during runtime.");
                response = new ApiCustomResponse<string>(
                    statusCode: (int)HttpStatusCode.ServiceUnavailable,
                    message: "The caching service is currently unavailable.",
                    success: false,
                    data: null
                );
                context.Response.StatusCode = (int)HttpStatusCode.ServiceUnavailable;
            }
            else
            {
                _logger.LogError(exception, "An unhandled exception occurred.");
                var env = context.RequestServices.GetService<IHostEnvironment>();
                if (env?.IsDevelopment() == true)
                {
                    response.Errors = new string[] { exception.Message };
                }
            }

            var json = JsonSerializer.Serialize(response);
            await context.Response.WriteAsync(json);
        }
    }
}
