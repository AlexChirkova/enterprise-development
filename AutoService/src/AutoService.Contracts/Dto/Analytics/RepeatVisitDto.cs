namespace AutoService.Contracts.Dto.Analytics;

/// <summary>
/// Повторные обращения одного клиента за период
/// </summary>
public class RepeatVisitDto
{
    /// <summary>
    /// Идентификатор клиента
    /// </summary>
    public required int ClientId { get; init; }

    /// <summary>
    /// ФИО клиента
    /// </summary>
    public required string ClientFullName { get; init; }

    /// <summary>
    /// Количество повторных обращений
    /// </summary>
    public required int VisitCount { get; init; }
}
