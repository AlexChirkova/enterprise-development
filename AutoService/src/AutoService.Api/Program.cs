using System.Text.Json.Serialization;
using AutoService.Api.Json;
using AutoService.Application;
using AutoService.Contracts.Enums;
using AutoService.Infrastructure.MsSqlServer;
using AutoService.ServiceDefaults;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Строку подключения "autoservice" передаёт AppHost
builder.AddMsSqlServerInfrastructure("autoservice");

builder.Services
    .AddControllers(options =>
    {
        // Обязательность полей задают атрибуты DTO, отдельная ошибка про пустой параметр метода не нужна
        options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
    })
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

var app = builder.Build();

app.UseExceptionHandler();
app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    await app.Services.ApplyMigrationsAsync();

    app.MapOpenApi();
    app.MapScalarApiReference(options => options.WithTitle("Автосервис API"));
}

app.UseHttpsRedirection();
app.MapControllers();

await app.RunAsync();
