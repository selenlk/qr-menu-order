using System.Text.Json.Serialization;

namespace KahveDuragi.Models.ViewModels;

/// <summary>
/// Sepetteki bir satır. Veritabanına değil, Session'a (JSON olarak) yazılır.
/// Sipariş onaylandığında fiyatlar tekrar veritabanından okunur.
/// </summary>
public class CartItem
{
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Emoji { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }

    [JsonIgnore]
    public decimal LineTotal => UnitPrice * Quantity;
}
