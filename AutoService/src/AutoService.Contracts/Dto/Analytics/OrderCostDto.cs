namespace AutoService.Contracts.Dto.Analytics;

/// <summary>
/// Стоимость работ заказа
/// </summary>
public class OrderCostDto
{
    /// <summary>
    /// Идентификатор заказа
    /// </summary>
    public required int OrderId { get; init; }

    /// <summary>
    /// Количество видов работ в заказе
    /// </summary>
    public required int WorkTypeCount { get; init; }

    /// <summary>
    /// Суммарная стоимость работ в рублях
    /// </summary>
    public required decimal TotalCost { get; init; }
}
