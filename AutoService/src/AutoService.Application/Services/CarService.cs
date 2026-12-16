using AutoService.Application.Mapping;
using AutoService.Contracts.Dto;
using AutoService.Contracts.Exceptions;
using AutoService.Contracts.Interfaces;
using AutoService.Domain.Entities;
using AutoService.Domain.Interfaces;

namespace AutoService.Application.Services;

/// <summary>
/// Сервис управления автомобилями
/// </summary>
/// <param name="cars">Хранилище автомобилей</param>
/// <param name="clients">Хранилище клиентов</param>
public class CarService(ICarRepository cars, IClientRepository clients)
    : CrudServiceBase<Car, CarDto, CarEditDto>, ICarService
{
    /// <inheritdoc />
    protected override IRepository<Car> Repository => cars;

    /// <inheritdoc />
    protected override CarDto MapToDto(Car entity)
    {
        return entity.ToDto();
    }

    /// <inheritdoc />
    protected override async Task<Car> BuildEntityAsync(Car? existing, CarEditDto dto,
        CancellationToken cancellationToken)
    {
        var id = existing?.Id ?? 0;


        if (await clients.GetByIdAsync(dto.OwnerId, cancellationToken) is null)
        {
            throw new BusinessRuleException($"Клиент с идентификатором {dto.OwnerId} не найден");
        }

        if (await cars.LicensePlateExistsAsync(dto.LicensePlate, id, cancellationToken))
        {
            throw new BusinessRuleException($"Автомобиль с номером {dto.LicensePlate} уже есть");
        }

        return new Car
        {
            Id = id,
            LicensePlate = dto.LicensePlate,
            Brand = dto.Brand,
            Model = dto.Model,
            Year = dto.Year,
            OwnerId = dto.OwnerId
        };
    }
}
