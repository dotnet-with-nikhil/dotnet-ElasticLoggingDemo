using Dotnet10_ElasticLogging_Demo.Middlewares;
using Elasticsearch.Net;
using Microsoft.OpenApi;
using Serilog;
using Serilog.Exceptions;
using Serilog.Formatting.Compact;
using Serilog.Formatting.Json;
using Serilog.Sinks.Elasticsearch;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;
try
{
        // ----------------------
        // 🔥 SERILOG CONFIG (FIXED)
        // ----------------------
        var loggerConfig = new LoggerConfiguration()
         .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Error)
         .MinimumLevel.Override("System", Serilog.Events.LogEventLevel.Error)
        .Enrich.FromLogContext()
        .Enrich.WithMachineName()
        .Enrich.WithThreadId()
        .Enrich.WithExceptionDetails()
        .Enrich.WithProperty("Application", "ElasticLoggingDemo")
        .WriteTo.Console();

    var useElastic = config.GetValue<bool>("LoggingConfig:UseElastic");
    var elasticUrl = config["LoggingConfig:ElasticUrl"];

        if (useElastic && !string.IsNullOrWhiteSpace(elasticUrl))
        {
            loggerConfig.WriteTo.Elasticsearch(new ElasticsearchSinkOptions(new Uri(elasticUrl))
            {
                AutoRegisterTemplate = true,
                IndexFormat = config["LoggingConfig:IndexFormat"] ?? "dotnet-logs-{0:yyyy.MM.dd}",
                ModifyConnectionSettings = x =>
                    x.ApiKeyAuthentication(new ApiKeyAuthenticationCredentials(
                        config["LoggingConfig:ApiKey"]))
            });
        }
        else
        {
            loggerConfig.WriteTo.File(
                new JsonFormatter(),
                "Logs/log.json",
                rollingInterval: RollingInterval.Day,
                buffered: false
                );
        }
            // 🔥 IMPORTANT: DO NOT overwrite later
            Log.Logger = loggerConfig.CreateLogger();
            builder.Host.UseSerilog();

    // ----------------------
    // SERVICES
    // ----------------------
    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();

    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "Elastic Logging Demo API",
            Version = "v1"
        });
    });

    // ----------------------
    // BUILD APP
    // ----------------------
    var app = builder.Build();

    // ----------------------
    // PIPELINE
    // ----------------------
    app.UseSwagger();
    app.UseSwaggerUI();

    app.UseHttpsRedirection();

    app.UseMiddleware<RequestResponseLoggingMiddleware>();

    app.UseAuthorization();

    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application failed");
}
finally
{
    Log.CloseAndFlush(); // 🔥 REQUIRED for Elastic
}