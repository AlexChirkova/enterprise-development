using AutoService.Domain.Entities;
using AutoService.Domain.Interfaces;

namespace AutoService.Infrastructure.InMemory.Repositories;

/// <summary>
/// Хранилище клиентов в памяти
/// </summary>
/// <param name="store">Данные в памяти</param>
public class ClientRepository(InMemoryStore store) : InMemoryRepository<Client>(store), IClientRepository
{
    /// <inheritdoc />
    protected override List<Client> Items => Store.Clients;

    /// <inheritdoc />
    protected override string? FindUsage(int id)
    {
        if (Store.Cars.Any(car => car.OwnerId == id))
        {
            return "Нельзя удалить клиента, пока за ним записаны автомобили";
        }

        return Store.Orders.Any(order => order.ClientId == id)
            ? "Нельзя удалить клиента, у которого есть заказы"
            : null;
    }
}
