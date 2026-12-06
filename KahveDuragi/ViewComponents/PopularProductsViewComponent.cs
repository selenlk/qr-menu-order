using KahveDuragi.Data;
using KahveDuragi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KahveDuragi.ViewComponents;

/// <summary>
/// VIEWCOMPONENT 2 — "Çok Sipariş Edilenler"
///
/// Veritabanındaki sipariş satırlarını gruplayıp en çok satan ürünleri bulur.
/// İKİ FARKLI SAYFADA kullanılır:
///   - Views/Menu/Index.cshtml   -> menünün altında öneri olarak
///   - Views/Cart/Index.cshtml   -> sepette "bunları da eklemek ister misiniz?"
///
/// Kendi veritabanı sorgusunu kendisi yaptığı için ViewComponent'e uygun bir senaryo;
/// bu veriyi her iki sayfanın ViewModel'ine ayrı ayrı doldurmak gerekmez.
///
/// View dosyası: Views/Shared/Components/PopularProducts/Default.cshtml
/// </summary>
public class PopularProductsViewComponent : ViewComponent
{
    private readonly AppDbContext _db;

    public PopularProductsViewComponent(AppDbContext db) => _db = db;

    /// <param name="count">Kaç ürün gösterilecek.</param>
    /// <param name="title">Başlık; çağıran sayfaya göre değişebilir.</param>
    public async Task<IViewComponentResult> InvokeAsync(int count = 3, string title = "Çok Sipariş Edilenler")
    {
        // En çok sipariş edilen ürün id'leri
        var topProductIds = await _db.OrderItems
            .Where(i => i.ProductId != null)
            .GroupBy(i => i.ProductId!.Value)
            .Select(g => new { ProductId = g.Key, Sold = g.Sum(x => x.Quantity) })
            .OrderByDescending(x => x.Sold)
            .Take(count)
            .Select(x => x.ProductId)
            .ToListAsync();

        List<Product> products;

        if (topProductIds.Count > 0)
        {
            products = await _db.Products
                .Where(p => topProductIds.Contains(p.Id) && p.IsAvailable)
                .ToListAsync();

            // Satış sırasını koru
            products = products
                .OrderBy(p => topProductIds.IndexOf(p.Id))
                .ToList();
        }
        else
        {
            // Hiç sipariş yoksa en yeni ürünleri göster, bölüm boş kalmasın
            products = await _db.Products
                .Where(p => p.IsAvailable)
                .OrderByDescending(p => p.CreatedAt)
                .Take(count)
                .ToListAsync();
        }

        ViewBag.SectionTitle = title;
        return View(products);
    }
}
