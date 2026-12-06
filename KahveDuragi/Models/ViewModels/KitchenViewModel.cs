namespace KahveDuragi.Models.ViewModels;

/// <summary>Order/Kitchen (mutfak ekranı) modeli.</summary>
public class KitchenViewModel
{
    public List<Order> ActiveOrders { get; set; } = new();
    public List<Order> RecentlyClosedOrders { get; set; } = new();

    public int WaitingCount => ActiveOrders.Count(o => o.Status == OrderStatus.Beklemede);
    public int PreparingCount => ActiveOrders.Count(o => o.Status == OrderStatus.Hazirlaniyor);
    public int ReadyCount => ActiveOrders.Count(o => o.Status == OrderStatus.Hazir);
    public decimal ActiveTotal => ActiveOrders.Sum(o => o.Total);
}
