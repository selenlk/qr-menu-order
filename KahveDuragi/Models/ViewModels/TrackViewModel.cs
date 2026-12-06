namespace KahveDuragi.Models.ViewModels;

/// <summary>Order/Track sayfası: sipariş bulunduysa Order dolu gelir.</summary>
public class TrackViewModel
{
    public int? SearchedId { get; set; }
    public Order? Order { get; set; }
    public bool Found => Order != null;
}
