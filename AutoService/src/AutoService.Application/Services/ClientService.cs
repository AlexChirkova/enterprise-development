using AutoService.Application.Mapping;
using AutoService.Contracts.Dto;
using AutoService.Contracts.Interfaces;
using AutoService.Domain.Entities;
using AutoService.Domain.Interfaces;

namespace AutoService.Application.Services;

/// <summary>
/// Сервис управления клиентами
/// </summary>
/// <param name="clients">Хранилище клиентов</param>
public class ClientService(IClientRepository clients)
    : CrudServiceBase<Client, ClientDto, ClientEditDto>, IClientService
{
    /// <inheritdoc />
    protected override IRepository<Client> Repository => clients;

    /// <inheritdoc />
    protected override ClientDto MapToDto(Client entity)
    {
        return entity.ToDto();
    }

    /// <inheritdoc />
    protected override Task<Client> BuildEntityAsync(Client? existing, ClientEditDto dto,
        CancellationToken cancellationToken)
    {
        var client = new Client
        {
            Id = existing?.Id ?? 0,
            FullName = dto.FullName,
            Phone = dto.Phone
        };

        return Task.FromResult(client);
    }
}
