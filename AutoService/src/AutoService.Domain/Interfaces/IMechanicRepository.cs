using AutoService.Domain.Entities;
using AutoService.Domain.Enums;

namespace AutoService.Domain.Interfaces;

/// <summary>
/// Хранилище механиков
/// </summary>
public interface IMechanicRepository : IRepository<Mechanic>
{
    /// <summary>
    /// Возвращает механиков с указанной специализацией
    /// </summary>
    /// <param name="specialization">Специализация</param>
    /// <param name="cancellationToken">Токен отмены</param>
    public Task<IReadOnlyList<Mechanic>> GetBySpecializationAsync(Specialization specialization,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Проверяет, есть ли механик с таким номером паспорта, кроме указанного
    /// </summary>
    /// <param name="passportNumber">Номер паспорта</param>
    /// <param name="exceptMechanicId">Идентификатор механика, которого не нужно учитывать</param>
    /// <param name="cancellationToken">Токен отмены</param>
    public Task<bool> PassportNumberExistsAsync(string passportNumber, int exceptMechanicId,
        CancellationToken cancellationToken = default);
}
