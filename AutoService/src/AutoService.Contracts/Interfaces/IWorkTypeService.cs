using AutoService.Contracts.Dto;

namespace AutoService.Contracts.Interfaces;

/// <summary>
/// Сервис управления видами работ
/// </summary>
public interface IWorkTypeService : ICrudService<WorkTypeDto, WorkTypeEditDto>;
