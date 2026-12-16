using AutoService.Domain.Seeds;

namespace AutoService.Infrastructure.MsSqlServer.Data;

/// <summary>
/// Начальные данные для миграции. Один экземпляр на все конфигурации сущностей
/// </summary>
public static class SeedData
{
    /// <summary>
    /// Экземпляр начальных данных
    /// </summary>
    public static AutoServiceData Instance { get; } = new();
}
