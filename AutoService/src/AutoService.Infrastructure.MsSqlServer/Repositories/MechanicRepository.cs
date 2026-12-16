using AutoService.Domain.Entities;
using AutoService.Domain.Enums;
using AutoService.Domain.Interfaces;
using AutoService.Infrastructure.MsSqlServer.Data;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Infrastructure.MsSqlServer.Repositories;

/// <summary>
/// Хранилище механиков в базе данных
/// </summary>
/// <param name="context">Контекст базы данных</param>
public class MechanicRepository(AutoServiceDbContext context) : EfRepository<Mechanic>(context), IMechanicRepository
{
    /// <inheritdoc />
    protected override string InUseMessage => "Нельзя удалить механика, у которого есть заказы";

    /// <inheritdoc />
    protected override Task<bool> IsInUseAsync(int id, CancellationToken cancellationToken)
    {
        return Context.Orders.AnyAsync(order => order.MechanicId == id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Mechanic>> GetBySpecializationAsync(Specialization specialization,
        CancellationToken cancellationToken = default)
    {
        return await Context.Mechanics
            .Where(mechanic => mechanic.Specialization == specialization)
            .OrderBy(mechanic => mechanic.Id)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public Task<bool> PassportNumberExistsAsync(string passportNumber, int exceptMechanicId,
        CancellationToken cancellationToken = default)
    {
        return Context.Mechanics.AnyAsync(
            mechanic => mechanic.Id != exceptMechanicId && mechanic.PassportNumber == passportNumber,
            cancellationToken);
    }
}
