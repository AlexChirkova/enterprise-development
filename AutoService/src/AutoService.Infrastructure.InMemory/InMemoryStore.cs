using AutoService.Domain.Entities;
using AutoService.Domain.Seeds;

namespace AutoService.Infrastructure.InMemory;

/// <summary>
/// Данные автосервиса в памяти. Один экземпляр на всё приложение,
/// поэтому доступ к коллекциям идёт под общей блокировкой
/// </summary>
/// <param name="seed">Начальные данные</param>
public class InMemoryStore(AutoServiceData seed)
{
    /// <summary>
    /// Блокировка для всех коллекций хранилища
    /// </summary>
    public Lock SyncRoot { get; } = new();

    /// <summary>
    /// Клиенты
    /// </summary>
    public List<Client> Clients { get; } = [.. seed.Clients];

    /// <summary>
    /// Автомобили
    /// </summary>
    public List<Car> Cars { get; } = [.. seed.Cars];

    /// <summary>
    /// Механики
    /// </summary>
    public List<Mechanic> Mechanics { get; } = [.. seed.Mechanics];

    /// <summary>
    /// Виды работ
    /// </summary>
    public List<WorkType> WorkTypes { get; } = [.. seed.WorkTypes];

    /// <summary>
    /// Заказы
    /// </summary>
    public List<Order> Orders { get; } = [.. seed.Orders];
}
