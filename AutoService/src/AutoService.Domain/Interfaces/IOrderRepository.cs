using AutoService.Domain.Entities;

namespace AutoService.Domain.Interfaces;

/// <summary>
/// Хранилище заказов. Заказы возвращаются вместе с автомобилем, клиентом, механиком и видами работ
/// </summary>
public interface IOrderRepository : IRepository<Order>
{
    /// <summary>
    /// Возвращает заказы, которые выполнял указанный механик
    /// </summary>
    /// <param name="mechanicId">Идентификатор механика</param>
    /// <param name="cancellationToken">Токен отмены</param>
    public Task<IReadOnlyList<Order>> GetByMechanicAsync(int mechanicId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Возвращает заказы, принятые раньше указанного момента
    /// </summary>
    /// <param name="before">Момент времени в UTC, который не входит в выборку</param>
    /// <param name="cancellationToken">Токен отмены</param>
    public Task<IReadOnlyList<Order>> GetReceivedBeforeAsync(DateTime before,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Проверяет, есть ли у механика заказы
    /// </summary>
    /// <param name="mechanicId">Идентификатор механика</param>
    /// <param name="cancellationToken">Токен отмены</param>
    public Task<bool> ExistsByMechanicAsync(int mechanicId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Проверяет, есть ли заказы с указанным видом работ
    /// </summary>
    /// <param name="workTypeId">Идентификатор вида работ</param>
    /// <param name="cancellationToken">Токен отмены</param>
    public Task<bool> ExistsByWorkTypeAsync(int workTypeId, CancellationToken cancellationToken = default);
}
