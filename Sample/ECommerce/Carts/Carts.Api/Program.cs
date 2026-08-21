using Carts;
using Core;
using Core.Configuration;
using Core.Exceptions;
using Core.Kafka;
using Core.OpenTelemetry;
using Core.WebApi.Middlewares.ExceptionHandling;
using Core.WebApi.OptimisticConcurrency;
using JasperFx;
using Marten.Exceptions;

var builder = WebApplication.CreateBuilder(args);

builder.AddKafkaProducer<string, string>("kafka", settings =>
{
    settings.Config.AllowAutoCreateTopics = true;
});

builder
    .AddServiceDefaults(
        OpenTelemetryOptions.Build(options =>
            options
                .WithTracing(t =>
                        t.AddSource("Marten")
                            .AddSource(ActivitySourceProvider.DefaultSourceName)
                    //.AddNpgsql()
                )
                .WithMetrics(t => t.AddMeter("Marten", ActivitySourceProvider.DefaultSourceName))
                .DisableConsoleExporter(true)
        ))
    .Services
    .AddNpgsqlDataSource(builder.Configuration.GetRequiredConnectionString("carts"))
    .AddOpenApi()
    .AddKafkaProducer()
    .AddCoreServices()
    .AddDefaultExceptionHandler(
        (exception, _) => exception switch
        {
            AggregateNotFoundException => exception.MapToProblemDetails(StatusCodes.Status404NotFound),
            ConcurrencyException => exception.MapToProblemDetails(StatusCodes.Status412PreconditionFailed),
            _ => null
        })
    .AddCartsModule(builder.Configuration)
    .AddOptimisticConcurrencyMiddleware()
    .AddControllers();

var app = builder.Build();

app.UseExceptionHandler()
    .UseOptimisticConcurrencyMiddleware()
    .UseRouting()
    .UseAuthorization()
    .UseEndpoints(endpoints =>
    {
        endpoints.MapControllers();
    });

app.MapOpenApi();

app.Run();

public partial class Program;
