using AutoService.Contracts.Dto;

namespace AutoService.Contracts.Interfaces;

/// <summary>
/// Сервис управления механиками
/// </summary>
public interface IMechanicService : ICrudService<MechanicDto, MechanicEditDto>;
