using AutoService.Contracts.Dto;
using AutoService.Contracts.Dto.Analytics;

namespace AutoService.Contracts.Interfaces;

/// <summary>
/// Аналитические запросы по данным автосервиса
/// </summary>
public interface IAnalyticsService
{
    /// <summary>
    /// Возвращает механиков, которые специализируются на выбранном виде работ
    /// </summary>
    /// <param name="workTypeId">Идентификатор вида работ</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Механики по возрастанию идентификатора или null, если вид работ не найден</returns>
    public Task<IReadOnlyList<MechanicDto>?> GetMechanicsByWorkTypeAsync(int workTypeId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Возвращает клиентов, чьи автомобили обслуживал механик, по алфавиту ФИО.
    /// Учитываются все заказы механика, включая незавершённые
    /// </summary>
    /// <param name="mechanicId">Идентификатор механика</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Клиенты или null, если механик не найден</returns>
    public Task<IReadOnlyList<ClientDto>?> GetClientsByMechanicAsync(int mechanicId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Считает повторные обращения клиентов за месяц до даты отчёта.
    /// Обращение повторное, если у клиента уже был более ранний заказ
    /// </summary>
    /// <param name="reportDate">Дата отчёта в UTC, не входит в период</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <exception cref="Exceptions.BusinessRuleException">Дата отчёта раньше 2000 года</exception>
    public Task<RepeatVisitsReportDto> GetRepeatVisitsAsync(DateTime reportDate,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Считает суммарную стоимость работ заказа
    /// </summary>
    /// <param name="orderId">Идентификатор заказа</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Стоимость или null, если заказ не найден</returns>
    public Task<OrderCostDto?> GetOrderCostAsync(int orderId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Возвращает пять видов работ, которые чаще всего встречаются в заказах.
    /// Учитываются все заказы, включая незавершённые
    /// </summary>
    /// <param name="cancellationToken">Токен отмены</param>
    public Task<IReadOnlyList<WorkTypeUsageDto>> GetTopWorkTypesAsync(CancellationToken cancellationToken = default);
}
