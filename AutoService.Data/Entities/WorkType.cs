namespace AutoService.Data.Entities;

public class WorkType
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public Specialization Category { get; set; }
    public decimal Cost { get; set; }
    public TimeSpan Duration { get; set; }

    public List<Order> Orders { get; set; } = new();
}
