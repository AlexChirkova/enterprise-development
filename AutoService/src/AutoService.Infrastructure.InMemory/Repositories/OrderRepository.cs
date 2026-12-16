using AutoService.Domain.Entities;
using AutoService.Domain.Interfaces;

namespace AutoService.Infrastructure.InMemory.Repositories;

/// <summary>
/// Хранилище заказов в памяти
/// </summary>
/// <param name="store">Данные в памяти</param>
public class OrderRepository(InMemoryStore store) : InMemoryRepository<Order>(store), IOrderRepository
{
    /// <inheritdoc />
    protected override List<Order> Items => Store.Orders;

    /// <inheritdoc />
    public Task<IReadOnlyList<Order>> GetByMechanicAsync(int mechanicId, CancellationToken cancellationToken = default)
    {
        var orders = Query(items => items.Where(order => order.MechanicId == mechanicId));
        return Task.FromResult(orders);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<Order>> GetReceivedBeforeAsync(DateTime before,
        CancellationToken cancellationToken = default)
    {
        var orders = Query(items => items.Where(order => order.ReceivedAt < before));
        return Task.FromResult(orders);
    }

    /// <inheritdoc />
    public Task<bool> ExistsByMechanicAsync(int mechanicId, CancellationToken cancellationToken = default)
    {
        lock (Store.SyncRoot)
        {
            return Task.FromResult(Items.Any(order => order.MechanicId == mechanicId));
        }
    }

    /// <inheritdoc />
    public Task<bool> ExistsByWorkTypeAsync(int workTypeId, CancellationToken cancellationToken = default)
    {
        lock (Store.SyncRoot)
        {
            var exists = Items.Any(order => order.WorkTypes.Any(workType => workType.Id == workTypeId));
            return Task.FromResult(exists);
        }
    }

    /// <inheritdoc />
    protected override void LoadReferences(Order entity)
    {
        entity.Car = Store.Cars.First(car => car.Id == entity.CarId);
        entity.Client = Store.Clients.First(client => client.Id == entity.ClientId);
        entity.Mechanic = Store.Mechanics.First(mechanic => mechanic.Id == entity.MechanicId);

        // Вид работ мог быть изменён после создания заказа, поэтому берём актуальные объекты
        entity.WorkTypes =
        [
            .. entity.WorkTypes.Select(orderWorkType =>
                Store.WorkTypes.First(workType => workType.Id == orderWorkType.Id))
        ];
    }
}
