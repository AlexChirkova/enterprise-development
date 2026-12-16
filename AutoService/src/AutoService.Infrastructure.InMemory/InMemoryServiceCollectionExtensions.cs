using AutoService.Domain.Interfaces;
using AutoService.Domain.Seeds;
using AutoService.Infrastructure.InMemory.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace AutoService.Infrastructure.InMemory;

/// <summary>
/// Регистрация хранилищ в памяти
/// </summary>
public static class InMemoryServiceCollectionExtensions
{
    /// <summary>
    /// Добавляет хранилища, которые держат данные в памяти и заполняются начальными данными
    /// </summary>
    /// <param name="services">Коллекция сервисов</param>
    public static IServiceCollection AddInMemoryRepositories(this IServiceCollection services)
    {
        services.AddSingleton<AutoServiceData>();
        services.AddSingleton<InMemoryStore>();
        services.AddSingleton<IClientRepository, ClientRepository>();
        services.AddSingleton<ICarRepository, CarRepository>();
        services.AddSingleton<IMechanicRepository, MechanicRepository>();
        services.AddSingleton<IWorkTypeRepository, WorkTypeRepository>();
        services.AddSingleton<IOrderRepository, OrderRepository>();

        return services;
    }
}
