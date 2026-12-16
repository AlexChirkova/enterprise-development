using AutoService.Domain.Entities;
using AutoService.Domain.Interfaces;
using AutoService.Infrastructure.MsSqlServer.Data;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Infrastructure.MsSqlServer.Repositories;

/// <summary>
/// Хранилище автомобилей в базе данных
/// </summary>
/// <param name="context">Контекст базы данных</param>
public class CarRepository(AutoServiceDbContext context) : EfRepository<Car>(context), ICarRepository
{
    /// <inheritdoc />
    protected override IQueryable<Car> Query => Context.Cars.Include(car => car.Owner);

    /// <inheritdoc />
    protected override string InUseMessage => "Нельзя удалить автомобиль, по которому есть заказы";

    /// <inheritdoc />
    protected override Task<bool> IsInUseAsync(int id, CancellationToken cancellationToken)
    {
        return Context.Orders.AnyAsync(order => order.CarId == id, cancellationToken);
    }

    /// <inheritdoc />
    public Task<bool> LicensePlateExistsAsync(string licensePlate, int exceptCarId,
        CancellationToken cancellationToken = default)
    {
        return Context.Cars.AnyAsync(car => car.Id != exceptCarId && car.LicensePlate == licensePlate,
            cancellationToken);
    }
}
