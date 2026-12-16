using AutoService.Domain.Entities;

namespace AutoService.Domain.Interfaces;

/// <summary>
/// Хранилище автомобилей
/// </summary>
public interface ICarRepository : IRepository<Car>
{
    /// <summary>
    /// Проверяет, есть ли автомобиль с таким госномером, кроме указанного
    /// </summary>
    /// <param name="licensePlate">Государственный номер</param>
    /// <param name="exceptCarId">Идентификатор автомобиля, который не нужно учитывать</param>
    /// <param name="cancellationToken">Токен отмены</param>
    public Task<bool> LicensePlateExistsAsync(string licensePlate, int exceptCarId,
        CancellationToken cancellationToken = default);
}
