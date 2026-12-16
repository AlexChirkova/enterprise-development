using System.Text.Json.Serialization;
using AutoService.Api.Json;
using AutoService.Application;
using AutoService.Contracts.Enums;
using AutoService.Infrastructure.InMemory;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new StrictEnumConverter<SpecializationDto>());

        // Не показываем пользователю внутренние подробности ошибок разбора JSON
        options.AllowInputFormatterExceptionMessages = false;
    });

// По этим настройкам строится схема OpenAPI: специализации в ней описаны названиями, как в ответах API
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

builder.Services.AddApplicationServices();
builder.Services.AddInMemoryRepositories();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options => options.WithTitle("Автосервис API"));
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
