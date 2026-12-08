using AutoService.Data.Entities;

namespace AutoService.Data.Queries;

public interface IOrderQueries
{
    Task<List<Mechanic>> GetMechanicsBySpecializationAsync(Specialization specialization);
    Task<List<Mechanic>> GetMechanicsByWorkTypeAsync(int workTypeId);
    Task<List<Client>> GetClientsServedByMechanicAsync(int mechanicId);
    Task<int> GetRepeatVisitsLastMonthAsync();
    Task<decimal> GetOrderTotalCostAsync(int orderId);
    Task<List<WorkTypeStat>> GetTopWorkTypesAsync(int top = 5);
}

public class WorkTypeStat
{
    public int WorkTypeId { get; set; }
    public string Name { get; set; } = "";
    public int Count { get; set; }
}