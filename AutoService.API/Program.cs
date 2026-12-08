using AutoService.Data;
using AutoService.Data.Entities;
using AutoService.Data.Queries;
using AutoService.Data.Seed;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("autoservice");
builder.Services.AddDbContext<AutoServiceDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<IOrderQueries, OrderQueries>();

builder.Services.ConfigureHttpJsonOptions(o =>
{
    o.SerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AutoServiceDbContext>();

    db.Database.EnsureCreated();

    if (!db.Clients.Any())
    {
        var data = BogusDataFactory.Generate(count: 10);
        SeedDataWriter.SeedAsync(db, data).GetAwaiter().GetResult();
    }
}


app.MapGet("/api/mechanics/by-specialization/{spec}", async (string spec, IOrderQueries q) =>
{
    if (!Enum.TryParse<Specialization>(spec, true, out var s))
        return Results.BadRequest($"Неизвестная специализация '{spec}'");
    return Results.Ok(await q.GetMechanicsBySpecializationAsync(s));
});

app.MapGet("/api/clients/by-mechanic/{mechanicId:int}", async (int mechanicId, IOrderQueries q) =>
    Results.Ok(await q.GetClientsServedByMechanicAsync(mechanicId)));

app.MapGet("/api/clients/repeat-visits-last-month", async (IOrderQueries q) =>
    Results.Ok(new { Count = await q.GetRepeatVisitsLastMonthAsync() }));

app.MapGet("/api/orders/{orderId:int}/total-cost", async (int orderId, IOrderQueries q) =>
    Results.Ok(new { OrderId = orderId, TotalCost = await q.GetOrderTotalCostAsync(orderId) }));

app.MapGet("/api/work-types/top/{n:int=5}", async (int n, IOrderQueries q) =>
    Results.Ok(await q.GetTopWorkTypesAsync(n)));

app.MapPost("/api/seed/bulk", async (SeedData data, AutoServiceDbContext db) =>
{
    await SeedDataWriter.SeedAsync(db, data);
    return Results.Ok(new { Message = "Данные успешно добавлены!", Count = data.Clients.Count });
});

app.MapGet("/", () => "Сервер Автосервиса работает!");

app.Run();