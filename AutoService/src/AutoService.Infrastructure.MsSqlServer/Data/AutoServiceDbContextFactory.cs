using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AutoService.Infrastructure.MsSqlServer.Data;

/// <summary>
/// Создаёт контекст для команд dotnet ef, например при добавлении миграций.
/// Строка подключения берётся из переменной окружения, как её передаёт Aspire
/// </summary>
public class AutoServiceDbContextFactory : IDesignTimeDbContextFactory<AutoServiceDbContext>
{
    /// <summary>
    /// Имя переменной окружения со строкой подключения
    /// </summary>
    private const string ConnectionStringVariable = "ConnectionStrings__autoservice";

    /// <summary>
    /// Создаёт контекст базы данных
    /// </summary>
    /// <param name="args">Аргументы командной строки</param>
    public AutoServiceDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable(ConnectionStringVariable)
            ?? throw new InvalidOperationException(
                $"Строка подключения не задана. Укажите её в переменной окружения {ConnectionStringVariable}");

        var options = new DbContextOptionsBuilder<AutoServiceDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new AutoServiceDbContext(options);
    }
}
