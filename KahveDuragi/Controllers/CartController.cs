using KahveDuragi.Data;
using KahveDuragi.Models;
using KahveDuragi.Models.ViewModels;
using KahveDuragi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KahveDuragi.Controllers;

/// <summary>
/// 2. CONTROLLER — Sepet ve sipariş onayı.
/// View'ler: Index (sepet), Checkout (sipariş formu)
/// </summary>
public class CartController : Controller
{
    private readonly AppDbContext _db;
    private readonly CartService _cart;

    public CartController(AppDbContext db, CartService cart)
    {
        _db = db;
        _cart = cart;
    }

    /// <summary>Sepet sayfası.</summary>
    public IActionResult Index()
    {
        ViewData["Title"] = "Sepetim";
        return View(_cart.GetItems());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productId, int quantity = 1, string? returnUrl = null)
    {
        var product = await _db.Products.FindAsync(productId);

        if (product == null)
        {
            TempData["Error"] = "Ürün bulunamadı.";
            return SafeRedirect(returnUrl);
        }

        if (!product.IsAvailable)
        {
            TempData["Error"] = $"{product.Name} şu anda satışta değil.";
            return SafeRedirect(returnUrl);
        }

        _cart.Add(product, quantity);
        TempData["Success"] = $"{product.Name} sepete eklendi.";

        return SafeRedirect(returnUrl);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UpdateQuantity(int productId, int quantity)
    {
        _cart.SetQuantity(productId, quantity);
        TempData["Success"] = "Sepet güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(int productId)
    {
        _cart.Remove(productId);
        TempData["Success"] = "Ürün sepetten çıkarıldı.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Clear()
    {
        _cart.Clear();
        TempData["Success"] = "Sepet boşaltıldı.";
        return RedirectToAction("Index", "Menu");
    }

    // ------------------------------------------------------------------
    //  SİPARİŞ FORMU
    //  Bu sayfadaki form HtmlHelpers ile oluşturulur (bkz. Views/Cart/Checkout.cshtml).
    //  Girilen veriler veritabanına yazılır ve Order/Kitchen ile Order/Track
    //  sayfalarında (yani BAŞKA sayfalarda) görüntülenir.
    // ------------------------------------------------------------------

    public async Task<IActionResult> Checkout()
    {
        var items = _cart.GetItems();
        if (items.Count == 0)
        {
            TempData["Error"] = "Sepetiniz boş. Önce menüden ürün seçin.";
            return RedirectToAction("Index", "Menu");
        }

        var tableId = _cart.GetTableId();

        var model = new CheckoutViewModel
        {
            Items = items,
            CafeTableId = tableId,
            Type = OrderType.Masada
        };

        await FillOptionsAsync(model);

        ViewData["Title"] = "Siparişi Tamamla";
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(CheckoutViewModel model)
    {
        var items = _cart.GetItems();
        if (items.Count == 0)
        {
            TempData["Error"] = "Sepetiniz boş.";
            return RedirectToAction("Index", "Menu");
        }

        // Masada sipariş veriliyorsa masa seçimi zorunlu
        if (model.Type == OrderType.Masada && !model.CafeTableId.HasValue)
            ModelState.AddModelError(nameof(model.CafeTableId), "Masada sipariş için masanızı seçmelisiniz.");

        if (!ModelState.IsValid)
        {
            model.Items = items;
            await FillOptionsAsync(model);
            return View(model);
        }

        // ----------------------------------------------------------------
        //  GÜVENLİK: Tutar istemciden gelen fiyatlarla DEĞİL, veritabanındaki
        //  güncel fiyatlarla hesaplanır. Aksi halde tarayıcıdan fiyat
        //  değiştirip 1 TL'ye sipariş geçmek mümkün olurdu.
        // ----------------------------------------------------------------
        var productIds = items.Select(i => i.ProductId).ToList();
        var products = await _db.Products
            .Where(p => productIds.Contains(p.Id))
            .ToListAsync();

        var order = new Order
        {
            CustomerName = model.CustomerName.Trim(),
            CustomerPhone = string.IsNullOrWhiteSpace(model.CustomerPhone) ? null : model.CustomerPhone.Trim(),
            Note = string.IsNullOrWhiteSpace(model.Note) ? null : model.Note.Trim(),
            Type = model.Type,
            PaymentMethod = model.PaymentMethod,
            CafeTableId = model.Type == OrderType.GelAl ? null : model.CafeTableId,
            Status = OrderStatus.Beklemede,
            // Online ödeme entegrasyonu ilerleyen haftalarda eklenecek;
            // şimdilik kasada ödeme "Ödenmedi", online ödeme "Ödendi" varsayılıyor.
            PaymentStatus = model.PaymentMethod == PaymentMethod.OnlineKart
                ? PaymentStatus.Odendi
                : PaymentStatus.Odenmedi,
            CreatedAt = DateTime.Now
        };

        foreach (var item in items)
        {
            var product = products.FirstOrDefault(p => p.Id == item.ProductId);
            if (product == null || !product.IsAvailable) continue;

            order.Items.Add(new OrderItem
            {
                ProductId = product.Id,
                ProductName = product.Name,   // snapshot
                Emoji = product.Emoji,
                UnitPrice = product.Price,    // snapshot — güncel fiyat
                Quantity = Math.Clamp(item.Quantity, 1, 50)
            });
        }

        if (order.Items.Count == 0)
        {
            TempData["Error"] = "Sepetinizdeki ürünler artık satışta değil. Lütfen menüyü tekrar kontrol edin.";
            _cart.Clear();
            return RedirectToAction("Index", "Menu");
        }

        order.Total = order.Items.Sum(i => i.UnitPrice * i.Quantity);

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        _cart.Clear();

        TempData["Success"] = $"Siparişiniz alındı. Sipariş numaranız: #{order.Id}";
        return RedirectToAction("Track", "Order", new { id = order.Id });
    }

    // ------------------------------------------------------------------

    /// <summary>Masa listesini açılır menü için hazırlar.</summary>
    private async Task FillOptionsAsync(CheckoutViewModel model)
    {
        var tables = await _db.CafeTables
            .Where(t => t.IsActive)
            .OrderBy(t => t.Id)
            .ToListAsync();

        model.TableOptions = tables.Select(t => new SelectListItem
        {
            Value = t.Id.ToString(),
            Text = t.Label,
            Selected = model.CafeTableId == t.Id
        }).ToList();
    }

    /// <summary>Açık yönlendirme (open redirect) açığına izin vermeyen güvenli dönüş.</summary>
    private IActionResult SafeRedirect(string? returnUrl)
    {
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction("Index", "Menu");
    }
}
