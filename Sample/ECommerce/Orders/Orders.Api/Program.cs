using Confluent.Kafka;
using Core;
using Core.Configuration;
using Core.Exceptions;
using Core.Kafka;
using Core.OpenTelemetry;
using Core.Scheduling;
using Core.WebApi.Middlewares.ExceptionHandling;
using Core.WebApi.OptimisticConcurrency;
using JasperFx;
using Orders;

var builder = WebApplication.CreateBuilder(args);

builder.AddKafkaConsumer<string, string>("kafka", settings =>
{
    settings.Config.GroupId = "Orders";
    settings.Config.AutoOffsetReset = AutoOffsetReset.Earliest;
    settings.Config.EnableAutoCommit = false;
    settings.Config.AllowAutoCreateTopics = true;
});

builder.AddKafkaProducer<string, string>("kafka", settings =>
{
    settings.Config.AllowAutoCreateTopics = true;
});

builder
    .AddServiceDefaults()
    .Services
    .AddNpgsqlDataSource(builder.Configuration.GetRequiredConnectionString("orders"))
    .AddOpenApi()
    .AddKafkaProducerAndConsumer()
    .AddCoreServices()
    .AddDefaultExceptionHandler(
        (exception, _) => exception switch
        {
            AggregateNotFoundException => exception.MapToProblemDetails(StatusCodes.Status404NotFound),
            ConcurrencyException => exception.MapToProblemDetails(StatusCodes.Status412PreconditionFailed),
            _ => null
        })
    .AddOrdersModule(builder.Configuration)
    .AddOptimisticConcurrencyMiddleware()
    .AddOpenTelemetry("Orders", OpenTelemetryOptions.Build(options =>
        options
            .WithTracing(t => t.AddSource("Marten"))
            .WithMetrics(m => m.AddMeter("Marten"))
            .DisableConsoleExporter(true)
    ))
    .AddQuartzDefaults()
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
