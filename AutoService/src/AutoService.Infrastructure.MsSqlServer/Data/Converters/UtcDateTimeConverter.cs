using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace AutoService.Infrastructure.MsSqlServer.Data.Converters;

/// <summary>
/// Отмечает прочитанные из базы даты как UTC. В столбце datetime2 часовой пояс не хранится
/// </summary>
public class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
    value => value,
    value => DateTime.SpecifyKind(value, DateTimeKind.Utc));
