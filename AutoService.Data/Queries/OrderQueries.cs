using AutoService.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Data.Queries;

public class OrderQueries : IOrderQueries
{
    private readonly AutoServiceDbContext _db;
    public OrderQueries(AutoServiceDbContext db) => _db = db;

    public Task<List<Mechanic>> GetMechanicsBySpecializationAsync(Specialization specialization)
        => _db.Mechanics
             .Where(m => m.Specialization == specialization)
             .OrderBy(m => m.FullName)
             .ToListAsync();

    public async Task<List<Mechanic>> GetMechanicsByWorkTypeAsync(int workTypeId)
    {
        var wt = await _db.WorkTypes.FindAsync(workTypeId);
        if (wt is null) return new List<Mechanic>();
        return await GetMechanicsBySpecializationAsync(wt.Category);
    }

    public Task<List<Client>> GetClientsServedByMechanicAsync(int mechanicId)
        => _db.Orders
             .Where(o => o.MechanicId == mechanicId)
             .Select(o => o.Client)
             .Distinct()
             .OrderBy(c => c.FullName)
             .ToListAsync();

    public Task<int> GetRepeatVisitsLastMonthAsync()
    {
        var from = DateTime.UtcNow.AddDays(-30);
        return _db.Orders
                  .Where(o => o.ReceivedAt >= from)
                  .GroupBy(o => o.ClientId)
                  .Where(g => g.Count() > 1)
                  .CountAsync();
    }

    public async Task<decimal> GetOrderTotalCostAsync(int orderId)
    {
        var cost = await _db.Orders
            .Where(o => o.Id == orderId)
            .SelectMany(o => o.WorkTypes)
            .SumAsync(w => (decimal?)w.Cost);
        return cost ?? 0m;
    }

    public async Task<List<WorkTypeStat>> GetTopWorkTypesAsync(int top = 5)
    {
        var grouped = await _db.Orders
             .SelectMany(o => o.WorkTypes)
             .GroupBy(w => new { w.Id, w.Name })
             .Select(g => new { Id = g.Key.Id, Name = g.Key.Name, Count = g.Count() })
             .OrderByDescending(x => x.Count)
             .ThenBy(x => x.Name)
             .Take(top)
             .ToListAsync();

        return grouped.Select(g => new WorkTypeStat
        {
            WorkTypeId = g.Id,
            Name = g.Name,
            Count = g.Count
        }).ToList();
    }
}