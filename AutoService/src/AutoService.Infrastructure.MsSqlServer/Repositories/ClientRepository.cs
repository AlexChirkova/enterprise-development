using AutoService.Domain.Entities;
using AutoService.Domain.Interfaces;
using AutoService.Infrastructure.MsSqlServer.Data;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Infrastructure.MsSqlServer.Repositories;

/// <summary>
/// Хранилище клиентов в базе данных
/// </summary>
/// <param name="context">Контекст базы данных</param>
public class ClientRepository(AutoServiceDbContext context) : EfRepository<Client>(context), IClientRepository
{
    /// <inheritdoc />
    protected override string InUseMessage => "Нельзя удалить клиента, у которого есть автомобили или заказы";

    /// <inheritdoc />
    protected override async Task<bool> IsInUseAsync(int id, CancellationToken cancellationToken)
    {
        return await Context.Cars.AnyAsync(car => car.OwnerId == id, cancellationToken)
            || await Context.Orders.AnyAsync(order => order.ClientId == id, cancellationToken);
    }
}
