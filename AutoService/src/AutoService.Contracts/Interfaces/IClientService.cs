using AutoService.Contracts.Dto;

namespace AutoService.Contracts.Interfaces;

/// <summary>
/// Сервис управления клиентами
/// </summary>
public interface IClientService : ICrudService<ClientDto, ClientEditDto>;
