using AutoService.Application.Services;
using AutoService.Contracts.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace AutoService.Application;

/// <summary>
/// Регистрация сервисов прикладного слоя
/// </summary>
public static class ApplicationServiceCollectionExtensions
{
    /// <summary>
    /// Добавляет сервисы автосервиса в контейнер зависимостей
    /// </summary>
    /// <param name="services">Коллекция сервисов</param>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IClientService, ClientService>();
        services.AddScoped<ICarService, CarService>();
        services.AddScoped<IMechanicService, MechanicService>();
        services.AddScoped<IWorkTypeService, WorkTypeService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IAnalyticsService, AnalyticsService>();

        return services;
    }
}
