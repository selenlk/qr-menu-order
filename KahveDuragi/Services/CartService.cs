using System.Text.Json;
using KahveDuragi.Models;
using KahveDuragi.Models.ViewModels;

namespace KahveDuragi.Services;

/// <summary>
/// Sepeti Session içinde JSON olarak tutar.
/// Müşteri giriş yapmadan sipariş verdiği için sepeti veritabanında tutmaya gerek yok;
/// sipariş onaylandığında kalıcı hale gelir (Orders tablosu).
/// Program.cs içinde AddScoped ile kaydedilir.
/// </summary>
public class CartService
{
    private const string CartKey = "KD_CART_V1";
    private const string TableIdKey = "KD_TABLE_ID";
    private const string TableLabelKey = "KD_TABLE_LABEL";

    private readonly IHttpContextAccessor _accessor;

    public CartService(IHttpContextAccessor accessor) => _accessor = accessor;

    private ISession Session =>
        _accessor.HttpContext?.Session
        ?? throw new InvalidOperationException("Session kullanılabilir değil. Program.cs içinde app.UseSession() çağrıldı mı?");

    // ---------- Sepet ----------

    public List<CartItem> GetItems()
    {
        var json = Session.GetString(CartKey);
        if (string.IsNullOrWhiteSpace(json)) return new List<CartItem>();

        try
        {
            return JsonSerializer.Deserialize<List<CartItem>>(json) ?? new List<CartItem>();
        }
        catch (JsonException)
        {
            // Bozuk veri gelirse sepeti sıfırla, uygulama patlamasın
            Session.Remove(CartKey);
            return new List<CartItem>();
        }
    }

    private void Save(List<CartItem> items) =>
        Session.SetString(CartKey, JsonSerializer.Serialize(items));

    public void Add(Product product, int quantity = 1)
    {
        if (quantity < 1) quantity = 1;
        if (quantity > 50) quantity = 50;

        var items = GetItems();
        var existing = items.FirstOrDefault(i => i.ProductId == product.Id);

        if (existing != null)
        {
            existing.Quantity = Math.Min(50, existing.Quantity + quantity);
            existing.UnitPrice = product.Price; // fiyat değiştiyse güncelle
        }
        else
        {
            items.Add(new CartItem
            {
                ProductId = product.Id,
                Name = product.Name,
                Emoji = product.Emoji,
                UnitPrice = product.Price,
                Quantity = quantity
            });
        }

        Save(items);
    }

    public void SetQuantity(int productId, int quantity)
    {
        var items = GetItems();
        var item = items.FirstOrDefault(i => i.ProductId == productId);
        if (item == null) return;

        if (quantity <= 0)
            items.Remove(item);
        else
            item.Quantity = Math.Min(50, quantity);

        Save(items);
    }

    public void Remove(int productId)
    {
        var items = GetItems();
        items.RemoveAll(i => i.ProductId == productId);
        Save(items);
    }

    public void Clear() => Session.Remove(CartKey);

    public int ItemCount() => GetItems().Sum(i => i.Quantity);

    public decimal Total() => GetItems().Sum(i => i.LineTotal);

    // ---------- QR ile gelen masa bilgisi ----------

    public void SetTable(int tableId, string label)
    {
        Session.SetInt32(TableIdKey, tableId);
        Session.SetString(TableLabelKey, label);
    }

    public int? GetTableId() => Session.GetInt32(TableIdKey);

    public string? GetTableLabel() => Session.GetString(TableLabelKey);

    public void ClearTable()
    {
        Session.Remove(TableIdKey);
        Session.Remove(TableLabelKey);
    }
}
