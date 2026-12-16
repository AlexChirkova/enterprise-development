using AutoService.Domain.Entities;

namespace AutoService.Domain.Interfaces;

/// <summary>
/// Хранилище видов работ
/// </summary>
public interface IWorkTypeRepository : IRepository<WorkType>
{
    /// <summary>
    /// Возвращает виды работ с указанными идентификаторами. Отсутствующие идентификаторы пропускаются
    /// </summary>
    /// <param name="ids">Идентификаторы видов работ</param>
    /// <param name="cancellationToken">Токен отмены</param>
    public Task<IReadOnlyList<WorkType>> GetByIdsAsync(IReadOnlyCollection<int> ids,
        CancellationToken cancellationToken = default);
}
