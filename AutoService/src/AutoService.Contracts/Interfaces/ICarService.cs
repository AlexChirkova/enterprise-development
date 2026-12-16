using AutoService.Contracts.Dto;

namespace AutoService.Contracts.Interfaces;

/// <summary>
/// Сервис управления автомобилями
/// </summary>
public interface ICarService : ICrudService<CarDto, CarEditDto>;
