namespace AutoService.Data.Entities;

public class Mechanic
{
    public int Id { get; set; }
    public string PassportNumber { get; set; } = "";
    public string FullName { get; set; } = "";
    public Specialization Specialization { get; set; }
    public int ExperienceYears { get; set; }

    public List<Order> Orders { get; set; } = new();
}