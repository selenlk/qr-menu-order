namespace KahveDuragi.Models.ViewModels;

/// <summary>CartSummary ViewComponent'inin modeli (üst barda her sayfada görünür).</summary>
public class CartSummaryViewModel
{
    public int ItemCount { get; set; }
    public decimal Total { get; set; }
    public string? TableLabel { get; set; }
    public bool HasItems => ItemCount > 0;
}
