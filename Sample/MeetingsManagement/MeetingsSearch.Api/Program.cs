using Core;
using Core.Kafka;
using Core.OpenTelemetry;
using Core.WebApi.Middlewares.ExceptionHandling;
using MeetingsSearch;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using OpenTelemetry.Trace;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddKafkaConsumer()
    .AddCoreServices()
    .AddDefaultExceptionHandler()
    .AddMeetingsSearch(builder.Configuration)
    .AddOpenTelemetry("MeetingsSearch", OpenTelemetryOptions.Build(options =>
        options.WithTracing(t =>
            t.AddOtlpExporter()
        ).DisableConsoleExporter(true)
    ))
    .AddControllers();

var app = builder.Build();

app.UseExceptionHandler()
    .UseRouting()
    .UseAuthorization()
    .UseEndpoints(endpoints =>
    {
        endpoints.MapControllers();
    });

app.MapOpenApi();

app.Run();

public partial class Program;
