namespace QTKD.Core.Entities;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = "Active";

    // Quan hệ 1 - N với Contract
    public ICollection<Contract> Contracts { get; set; } = new List<Contract>();
}
