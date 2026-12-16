namespace AutoService.Domain.Interfaces;

/// <summary>
/// Общие операции хранилища над сущностями одного типа
/// </summary>
/// <typeparam name="TEntity">Тип сущности</typeparam>
public interface IRepository<TEntity> where TEntity : class, IEntity
{
    /// <summary>
    /// Возвращает все сущности
    /// </summary>
    /// <param name="cancellationToken">Токен отмены</param>
    public Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Возвращает сущность по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор сущности</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Сущность или null, если она не найдена</returns>
    public Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Добавляет сущность. Идентификатор назначает хранилище
    /// </summary>
    /// <param name="entity">Новая сущность</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Сохранённая сущность с назначенным идентификатором</returns>
    public Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Заменяет данные сущности с тем же идентификатором
    /// </summary>
    /// <param name="entity">Сущность с новыми данными</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Обновлённая сущность или null, если сущность с таким идентификатором не найдена</returns>
    public Task<TEntity?> UpdateAsync(TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Удаляет сущность по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор сущности</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>true, если сущность удалена; false, если она не найдена</returns>
    /// <exception cref="Exceptions.EntityInUseException">На сущность ссылаются другие записи</exception>
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
