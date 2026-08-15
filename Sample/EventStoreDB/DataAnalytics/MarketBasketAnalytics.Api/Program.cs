using Core;
using Core.ElasticSearch;
using Core.EventStoreDB;
using Core.WebApi.Middlewares.ExceptionHandling;
using MarketBasketAnalytics;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();

builder.Services.AddControllers();
builder.Services
    .AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new OpenApiInfo { Title = "ECommerce.Api", Version = "v1" });
    })
    .AddDefaultExceptionHandler()
    .AddEventStoreDB(builder.Configuration)
    .AddElasticsearch(builder.Configuration)
    .AddCoreServices()
    .AddMarketBasketAnalytics(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseExceptionHandler();
app.UseSwagger();
app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "ECommerce.Api v1"));
app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.MapControllers();

app.Run();
