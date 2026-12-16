namespace AutoService.Domain.Interfaces;

/// <summary>
/// Сущность с целочисленным идентификатором
/// </summary>
public interface IEntity
{
    /// <summary>
    /// Идентификатор сущности
    /// </summary>
    public int Id { get; set; }
}
