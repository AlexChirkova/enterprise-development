using AutoService.Domain.Exceptions;
using AutoService.Domain.Interfaces;
using AutoService.Infrastructure.MsSqlServer.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Infrastructure.MsSqlServer.Repositories;

/// <summary>
/// Общая реализация хранилища в базе данных через EF Core
/// </summary>
/// <typeparam name="TEntity">Тип сущности</typeparam>
/// <param name="context">Контекст базы данных</param>
public abstract class EfRepository<TEntity>(AutoServiceDbContext context) : IRepository<TEntity>
    where TEntity : class, IEntity
{
    /// <summary>
    /// Код ошибки SQL Server при нарушении внешнего ключа
    /// </summary>
    private const int ForeignKeyViolation = 547;

    /// <summary>
    /// Контекст базы данных
    /// </summary>
    protected AutoServiceDbContext Context => context;

    /// <summary>
    /// Запрос к сущностям вместе со связанными данными, которые нужны для DTO
    /// </summary>
    protected virtual IQueryable<TEntity> Query => context.Set<TEntity>();

    /// <summary>
    /// Сообщение для пользователя, когда сущность нельзя удалить из-за связанных записей
    /// </summary>
    protected virtual string InUseMessage => "Нельзя удалить запись, на которую ссылаются другие записи";

    /// <inheritdoc />
    public async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await Query.OrderBy(entity => entity.Id).ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return Query.FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        context.Set<TEntity>().Add(entity);
        await context.SaveChangesAsync(cancellationToken);

        return await LoadAsync(entity.Id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<TEntity?> UpdateAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        var existing = await Query.FirstOrDefaultAsync(item => item.Id == entity.Id, cancellationToken);
        if (existing is null)
        {
            return null;
        }

        // Меняются значения и внешние ключи уже загруженной сущности, навигации не трогаются
        context.Entry(existing).CurrentValues.SetValues(entity);
        UpdateRelations(existing, entity);
        await context.SaveChangesAsync(cancellationToken);

        return await LoadAsync(entity.Id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await context.Set<TEntity>().FindAsync([id], cancellationToken);
        if (entity is null)
        {
            return false;
        }

        if (await IsInUseAsync(id, cancellationToken))
        {
            throw new EntityInUseException(InUseMessage);
        }

        context.Set<TEntity>().Remove(entity);

        // Связи проверены выше, но запись могли добавить одновременно с удалением.
        // Тогда удаление отклонит сама база по внешнему ключу
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is SqlException { Number: ForeignKeyViolation })
        {
            throw new EntityInUseException(InUseMessage);
        }

        return true;
    }

    /// <summary>
    /// Проверяет, ссылаются ли на сущность другие записи
    /// </summary>
    /// <param name="id">Идентификатор сущности</param>
    /// <param name="cancellationToken">Токен отмены</param>
    protected virtual Task<bool> IsInUseAsync(int id, CancellationToken cancellationToken)
    {
        return Task.FromResult(false);
    }

    /// <summary>
    /// Переносит изменения связей многие ко многим. Внешние ключи переносит SetValues
    /// </summary>
    /// <param name="existing">Сущность из базы</param>
    /// <param name="source">Сущность с новыми данными</param>
    protected virtual void UpdateRelations(TEntity existing, TEntity source)
    {
    }

    /// <summary>
    /// Заново читает сохранённую сущность из базы вместе со связанными данными.
    /// Без отслеживания, чтобы получить значения из базы, а не из уже загруженных объектов
    /// </summary>
    /// <param name="id">Идентификатор сущности</param>
    /// <param name="cancellationToken">Токен отмены</param>
    private Task<TEntity> LoadAsync(int id, CancellationToken cancellationToken)
    {
        return Query.AsNoTracking().FirstAsync(entity => entity.Id == id, cancellationToken);
    }
}
