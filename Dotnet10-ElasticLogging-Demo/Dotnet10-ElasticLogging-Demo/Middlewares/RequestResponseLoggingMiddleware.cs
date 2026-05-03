using Dotnet10_ElasticLogging_Demo.Exceptions;
using Serilog;
using System.Text;

namespace Dotnet10_ElasticLogging_Demo.Middlewares
{
    public class RequestResponseLoggingMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestResponseLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            var requestBody = await ReadRequestBody(context.Request);

            try
            {
                await _next(context);
                Log.Information("Request completed Log",context.Response.StatusCode);
            }
            catch (Exception ex)
            {
                Log.Information("🔥 Middleware hit for exception");
                await HandleException(context, ex, requestBody);
                return;
            }
        }

        private async Task<string> ReadRequestBody(HttpRequest request)
        {
            request.EnableBuffering();

            using var reader = new StreamReader(request.Body, Encoding.UTF8, leaveOpen: true);
            var body = await reader.ReadToEndAsync();

            request.Body.Position = 0;
            return body;
        }

        private async Task HandleException(HttpContext context, Exception ex, string requestBody)
        {
            var path = context.Request.Path;
            var method = context.Request.Method;

            context.Response.ContentType = "application/json";

            switch (ex)
            {
                case NotFoundException:
                    Log.Warning(ex,"NotFoundException occurred in the request ");

                    context.Response.StatusCode = 404;
                    break;

                case ValidationException:
                    Log.Warning(ex, "ValidationException occurred in the request ");

                    context.Response.StatusCode = 400;
                    break;

                case BusinessException:
                    Log.Error(ex,"BusinessException occurred occurred in the request ");

                    context.Response.StatusCode = 500;
                    break;

                default:
                    Log.Fatal(ex,"Unhandled exception occurred occurred in the request ");

                    context.Response.StatusCode = 500;
                    break;
            }

            await context.Response.WriteAsync("""
            { "error": "Something went wrong" }
            """);
        }
    }
}