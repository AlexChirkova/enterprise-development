namespace AutoService.Domain.Enums;

/// <summary>
/// Направление работ автосервиса.
/// Используется как специализация механика и как категория вида работ
/// </summary>
public enum Specialization
{
    /// <summary>
    /// Ремонт двигателя
    /// </summary>
    EngineRepair = 1,

    /// <summary>
    /// Ремонт трансмиссии
    /// </summary>
    Transmission = 2,

    /// <summary>
    /// Ремонт подвески
    /// </summary>
    Suspension = 3,

    /// <summary>
    /// Ремонт электрооборудования
    /// </summary>
    Electrical = 4,

    /// <summary>
    /// Кузовные работы
    /// </summary>
    BodyWork = 5,

    /// <summary>
    /// Диагностика
    /// </summary>
    Diagnostics = 6
}
