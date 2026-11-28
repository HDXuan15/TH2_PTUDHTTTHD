namespace QTKD.Core.Entities;

public class PriceList
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime EffectiveDate { get; set; }

    // Quan hệ 1 - N với PriceItem
    public ICollection<PriceItem> PriceItems { get; set; } = new List<PriceItem>();
}
