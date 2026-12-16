using AutoService.Domain.Entities;
using AutoService.Domain.Enums;
using AutoService.Domain.Interfaces;

namespace AutoService.Infrastructure.InMemory.Repositories;

/// <summary>
/// Хранилище механиков в памяти
/// </summary>
/// <param name="store">Данные в памяти</param>
public class MechanicRepository(InMemoryStore store) : InMemoryRepository<Mechanic>(store), IMechanicRepository
{
    /// <inheritdoc />
    protected override List<Mechanic> Items => Store.Mechanics;

    /// <inheritdoc />
    public Task<IReadOnlyList<Mechanic>> GetBySpecializationAsync(Specialization specialization,
        CancellationToken cancellationToken = default)
    {
        var mechanics = Query(items => items.Where(mechanic => mechanic.Specialization == specialization));
        return Task.FromResult(mechanics);
    }

    /// <inheritdoc />
    public Task<bool> PassportNumberExistsAsync(string passportNumber, int exceptMechanicId,
        CancellationToken cancellationToken = default)
    {
        lock (Store.SyncRoot)
        {
            var exists = Items.Any(mechanic => mechanic.Id != exceptMechanicId
                && mechanic.PassportNumber == passportNumber);

            return Task.FromResult(exists);
        }
    }

    /// <inheritdoc />
    protected override string? FindUsage(int id)
    {
        return Store.Orders.Any(order => order.MechanicId == id)
            ? "Нельзя удалить механика, у которого есть заказы"
            : null;
    }
}
