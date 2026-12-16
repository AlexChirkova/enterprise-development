using AutoService.Domain.Interfaces;
using AutoService.Infrastructure.MsSqlServer.Data;
using AutoService.Infrastructure.MsSqlServer.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace AutoService.Infrastructure.MsSqlServer;

/// <summary>
/// Подключение хранилищ на MS SQL Server
/// </summary>
public static class MsSqlServerInfrastructureExtensions
{
    /// <summary>
    /// Регистрирует контекст базы данных и хранилища.
    /// Строку подключения с указанным именем передаёт Aspire
    /// </summary>
    /// <param name="builder">Построитель приложения</param>
    /// <param name="connectionName">Имя строки подключения</param>
    public static IHostApplicationBuilder AddMsSqlServerInfrastructure(this IHostApplicationBuilder builder,
        string connectionName)
    {
        builder.AddSqlServerDbContext<AutoServiceDbContext>(connectionName);

        builder.Services.AddScoped<IClientRepository, ClientRepository>();
        builder.Services.AddScoped<ICarRepository, CarRepository>();
        builder.Services.AddScoped<IMechanicRepository, MechanicRepository>();
        builder.Services.AddScoped<IWorkTypeRepository, WorkTypeRepository>();
        builder.Services.AddScoped<IOrderRepository, OrderRepository>();

        return builder;
    }

    /// <summary>
    /// Применяет к базе данных миграции, которых в ней ещё нет
    /// </summary>
    /// <param name="services">Провайдер сервисов приложения</param>
    public static async Task ApplyMigrationsAsync(this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<AutoServiceDbContext>();

        await context.Database.MigrateAsync();
    }
}
