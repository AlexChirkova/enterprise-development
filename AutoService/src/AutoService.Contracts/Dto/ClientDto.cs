using AutoService.Contracts.Interfaces;

namespace AutoService.Contracts.Dto;

/// <summary>
/// Клиент автосервиса
/// </summary>
public class ClientDto : IEntityDto
{
    /// <summary>
    /// Идентификатор клиента
    /// </summary>
    public required int Id { get; init; }

    /// <summary>
    /// ФИО клиента
    /// </summary>
    public required string FullName { get; init; }

    /// <summary>
    /// Номер телефона
    /// </summary>
    public required string Phone { get; init; }
}
