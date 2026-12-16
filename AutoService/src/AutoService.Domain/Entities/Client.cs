using AutoService.Domain.Interfaces;

namespace AutoService.Domain.Entities;

/// <summary>
/// Клиент автосервиса
/// </summary>
public class Client : IEntity
{
    /// <summary>
    /// Идентификатор клиента
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// ФИО клиента
    /// </summary>
    public required string FullName { get; set; }

    /// <summary>
    /// Номер телефона клиента
    /// </summary>
    public required string Phone { get; set; }
}
