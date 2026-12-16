namespace AutoService.Contracts.Dto.Analytics;

/// <summary>
/// Отчёт о повторных обращениях клиентов за месяц
/// </summary>
public class RepeatVisitsReportDto
{
    /// <summary>
    /// Начало периода в UTC, входит в период
    /// </summary>
    public required DateTime PeriodStart { get; init; }

    /// <summary>
    /// Конец периода в UTC, не входит в период
    /// </summary>
    public required DateTime PeriodEnd { get; init; }

    /// <summary>
    /// Общее количество повторных обращений
    /// </summary>
    public required int TotalCount { get; init; }

    /// <summary>
    /// Повторные обращения по клиентам, от самого частого
    /// </summary>
    public required IReadOnlyList<RepeatVisitDto> Clients { get; init; }
}
