namespace AutoService.Contracts.Interfaces;

/// <summary>
/// Операции создания, чтения, изменения и удаления записей
/// </summary>
/// <typeparam name="TDto">DTO для чтения</typeparam>
/// <typeparam name="TEditDto">DTO для создания и изменения</typeparam>
public interface ICrudService<TDto, TEditDto>
    where TDto : class, IEntityDto
    where TEditDto : class
{
    /// <summary>
    /// Возвращает все записи
    /// </summary>
    /// <param name="cancellationToken">Токен отмены</param>
    public Task<IReadOnlyList<TDto>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Возвращает запись по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор записи</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Запись или null, если она не найдена</returns>
    public Task<TDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Создаёт запись
    /// </summary>
    /// <param name="dto">Данные новой записи</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Созданная запись</returns>
    /// <exception cref="Exceptions.BusinessRuleException">Данные нарушают правила автосервиса</exception>
    public Task<TDto> CreateAsync(TEditDto dto, CancellationToken cancellationToken = default);

    /// <summary>
    /// Изменяет запись
    /// </summary>
    /// <param name="id">Идентификатор записи</param>
    /// <param name="dto">Новые данные записи</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Изменённая запись или null, если она не найдена</returns>
    /// <exception cref="Exceptions.BusinessRuleException">Данные нарушают правила автосервиса</exception>
    /// <exception cref="Exceptions.ConflictException">Изменение противоречит сохранённым данным</exception>
    public Task<TDto?> UpdateAsync(int id, TEditDto dto, CancellationToken cancellationToken = default);

    /// <summary>
    /// Удаляет запись
    /// </summary>
    /// <param name="id">Идентификатор записи</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>true, если запись удалена; false, если она не найдена</returns>
    /// <exception cref="Exceptions.ConflictException">На запись ссылаются другие записи</exception>
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
