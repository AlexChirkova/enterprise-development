using AutoService.Domain.Entities;
using AutoService.Domain.Interfaces;

namespace AutoService.Infrastructure.InMemory.Repositories;

/// <summary>
/// Хранилище автомобилей в памяти
/// </summary>
/// <param name="store">Данные в памяти</param>
public class CarRepository(InMemoryStore store) : InMemoryRepository<Car>(store), ICarRepository
{
    /// <inheritdoc />
    protected override List<Car> Items => Store.Cars;

    /// <inheritdoc />
    public Task<bool> LicensePlateExistsAsync(string licensePlate, int exceptCarId,
        CancellationToken cancellationToken = default)
    {
        lock (Store.SyncRoot)
        {
            var exists = Items.Any(car => car.Id != exceptCarId
                && string.Equals(car.LicensePlate, licensePlate, StringComparison.OrdinalIgnoreCase));

            return Task.FromResult(exists);
        }
    }

    /// <inheritdoc />
    protected override void LoadReferences(Car entity)
    {
        entity.Owner = Store.Clients.First(client => client.Id == entity.OwnerId);
    }

    /// <inheritdoc />
    protected override string? FindUsage(int id)
    {
        return Store.Orders.Any(order => order.CarId == id)
            ? "Нельзя удалить автомобиль, по которому есть заказы"
            : null;
    }
}
