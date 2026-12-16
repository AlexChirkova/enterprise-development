namespace AutoService.Contracts.Dto.Analytics;

/// <summary>
/// Сколько раз вид работ встречается в заказах
/// </summary>
public class WorkTypeUsageDto
{
    /// <summary>
    /// Идентификатор вида работ
    /// </summary>
    public required int WorkTypeId { get; init; }

    /// <summary>
    /// Название работы
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Количество заказов с этим видом работ
    /// </summary>
    public required int OrderCount { get; init; }
}
