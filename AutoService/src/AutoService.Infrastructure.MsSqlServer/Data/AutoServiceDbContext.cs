using AutoService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Infrastructure.MsSqlServer.Data;

/// <summary>
/// Контекст базы данных автосервиса
/// </summary>
/// <param name="options">Параметры контекста</param>
public class AutoServiceDbContext(DbContextOptions<AutoServiceDbContext> options) : DbContext(options)
{
    /// <summary>
    /// Клиенты
    /// </summary>
    public DbSet<Client> Clients => Set<Client>();

    /// <summary>
    /// Автомобили
    /// </summary>
    public DbSet<Car> Cars => Set<Car>();

    /// <summary>
    /// Механики
    /// </summary>
    public DbSet<Mechanic> Mechanics => Set<Mechanic>();

    /// <summary>
    /// Виды работ
    /// </summary>
    public DbSet<WorkType> WorkTypes => Set<WorkType>();

    /// <summary>
    /// Заказы
    /// </summary>
    public DbSet<Order> Orders => Set<Order>();

    /// <summary>
    /// Применяет конфигурации сущностей из этой сборки
    /// </summary>
    /// <param name="modelBuilder">Построитель модели</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AutoServiceDbContext).Assembly);
    }
}
