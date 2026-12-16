using AutoService.Application.Mapping;
using AutoService.Contracts.Dto;
using AutoService.Contracts.Exceptions;
using AutoService.Contracts.Interfaces;
using AutoService.Domain.Entities;
using AutoService.Domain.Interfaces;

namespace AutoService.Application.Services;

/// <summary>
/// Сервис управления механиками
/// </summary>
/// <param name="mechanics">Хранилище механиков</param>
/// <param name="orders">Хранилище заказов</param>
public class MechanicService(IMechanicRepository mechanics, IOrderRepository orders)
    : CrudServiceBase<Mechanic, MechanicDto, MechanicEditDto>, IMechanicService
{
    /// <inheritdoc />
    protected override IRepository<Mechanic> Repository => mechanics;

    /// <inheritdoc />
    protected override MechanicDto MapToDto(Mechanic entity)
    {
        return entity.ToDto();
    }

    /// <inheritdoc />
    protected override async Task<Mechanic> BuildEntityAsync(Mechanic? existing, MechanicEditDto dto,
        CancellationToken cancellationToken)
    {
        var id = existing?.Id ?? 0;


        if (await mechanics.PassportNumberExistsAsync(dto.PassportNumber, id, cancellationToken))
        {
            throw new BusinessRuleException("Механик с таким номером паспорта уже есть");
        }

        var specialization = dto.Specialization.ToDomain();

        // Смена специализации нарушит соответствие работ в существующих заказах
        if (existing is not null
            && existing.Specialization != specialization
            && await orders.ExistsByMechanicAsync(id, cancellationToken))
        {
            throw new ConflictException("Нельзя сменить специализацию механика, у которого есть заказы");
        }

        return new Mechanic
        {
            Id = id,
            PassportNumber = dto.PassportNumber,
            FullName = dto.FullName,
            Specialization = specialization,
            ExperienceYears = dto.ExperienceYears
        };
    }
}
