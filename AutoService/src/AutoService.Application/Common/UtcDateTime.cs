namespace AutoService.Application.Common;

/// <summary>
/// Приведение дат к UTC. Все даты автосервиса хранятся в UTC
/// </summary>
public static class UtcDateTime
{
    /// <summary>
    /// Возвращает дату в UTC. Дата без указания часового пояса считается указанной в UTC
    /// </summary>
    /// <param name="value">Исходная дата</param>
    public static DateTime From(DateTime value)
    {
        return value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
        };
    }
}
