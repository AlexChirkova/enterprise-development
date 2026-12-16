using AutoService.Contracts.Dto;
using AutoService.Domain.Entities;

namespace AutoService.Application.Mapping;

/// <summary>
/// Преобразование клиента в DTO
/// </summary>
public static class ClientMapping
{
    /// <summary>
    /// Создаёт DTO клиента
    /// </summary>
    /// <param name="client">Клиент</param>
    public static ClientDto ToDto(this Client client)
    {
        return new ClientDto
        {
            Id = client.Id,
            FullName = client.FullName,
            Phone = client.Phone
        };
    }
}
