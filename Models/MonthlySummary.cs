namespace RestaurantERP.Models;

/// <summary>
/// Aggregated sales data for one calendar month.
/// </summary>
public class MonthlySummary
{
    public int Year { get; set; }
    public int Month { get; set; }
    public string Label { get; set; } = string.Empty;
    public int OrderCount { get; set; }
    public decimal Revenue { get; set; }

    public decimal AverageOrderValue =>
        OrderCount == 0 ? 0 : Math.Round(Revenue / OrderCount, 2);
}
