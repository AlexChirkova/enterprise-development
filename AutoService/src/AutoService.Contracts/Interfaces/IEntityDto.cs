namespace AutoService.Contracts.Interfaces;

/// <summary>
/// DTO записи с идентификатором
/// </summary>
public interface IEntityDto
{
    /// <summary>
    /// Идентификатор записи
    /// </summary>
    public int Id { get; }
}
