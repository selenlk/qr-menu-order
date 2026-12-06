using KahveDuragi.Data;
using KahveDuragi.Models;
using KahveDuragi.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KahveDuragi.Controllers;

/// <summary>
/// 4. CONTROLLER — Ürün yönetimi (işletme paneli).
/// View'ler: Index (liste), Create (EKLEME), Edit (GÜNCELLEME), Delete (SİLME)
///
/// Buradaki üç işlem de Entity Framework Core ile doğrudan SQL Server
/// veritabanında çalışır; değişiklik anında menü sayfasına yansır.
///
/// NOT: Giriş/yetkilendirme (Identity) ilerleyen haftalarda eklenecek.
/// </summary>
public class ProductController : Controller
{
    private readonly AppDbContext _db;

    public ProductController(AppDbContext db) => _db = db;

    // ---------------------------- LİSTELEME ----------------------------

    public async Task<IActionResult> Index(int? kategori)
    {
        var query = _db.Products.Include(p => p.Category).AsQueryable();

        if (kategori.HasValue)
            query = query.Where(p => p.CategoryId == kategori.Value);

        ViewBag.Categories = await _db.Categories.OrderBy(c => c.SortOrder).ToListAsync();
        ViewBag.SelectedCategoryId = kategori;

        ViewData["Title"] = "Ürün Yönetimi";

        return View(await query
            .OrderBy(p => p.Category!.SortOrder)
            .ThenBy(p => p.SortOrder)
            .ThenBy(p => p.Name)
            .ToListAsync());
    }

    // ----------------------------- EKLEME ------------------------------

    public async Task<IActionResult> Create()
    {
        var model = new ProductFormViewModel
        {
            IsAvailable = true,
            PrepMinutes = 5,
            Illustration = ProductIllustrations.Default
        };
        await FillOptionsAsync(model);

        ViewData["Title"] = "Yeni Ürün Ekle";
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductFormViewModel model)
    {
        if (!await _db.Categories.AnyAsync(c => c.Id == model.CategoryId))
            ModelState.AddModelError(nameof(model.CategoryId), "Geçerli bir kategori seçiniz.");

        if (!ModelState.IsValid)
        {
            await FillOptionsAsync(model);
            ViewData["Title"] = "Yeni Ürün Ekle";
            return View(model);
        }

        var product = new Product
        {
            Name = model.Name.Trim(),
            Description = Clean(model.Description),
            Price = model.Price,
            CategoryId = model.CategoryId,
            Emoji = Clean(model.Emoji),
            ImageUrl = Clean(model.ImageUrl),
            Illustration = ProductIllustrations.IsValid(model.Illustration)
                ? model.Illustration
                : ProductIllustrations.Default,
            IsAvailable = model.IsAvailable,
            PrepMinutes = model.PrepMinutes,
            SortOrder = model.SortOrder,
            CreatedAt = DateTime.Now
        };

        _db.Products.Add(product);          // EKLEME
        await _db.SaveChangesAsync();

        TempData["Success"] = $"\"{product.Name}\" menüye eklendi.";
        return RedirectToAction(nameof(Index));
    }

    // ---------------------------- GÜNCELLEME ---------------------------

    public async Task<IActionResult> Edit(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product == null)
        {
            TempData["Error"] = "Ürün bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        var model = new ProductFormViewModel
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            CategoryId = product.CategoryId,
            Emoji = product.Emoji,
            ImageUrl = product.ImageUrl,
            Illustration = product.Illustration,
            IsAvailable = product.IsAvailable,
            PrepMinutes = product.PrepMinutes,
            SortOrder = product.SortOrder
        };

        await FillOptionsAsync(model);

        ViewData["Title"] = $"Düzenle: {product.Name}";
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProductFormViewModel model)
    {
        if (!await _db.Categories.AnyAsync(c => c.Id == model.CategoryId))
            ModelState.AddModelError(nameof(model.CategoryId), "Geçerli bir kategori seçiniz.");

        if (!ModelState.IsValid)
        {
            await FillOptionsAsync(model);
            ViewData["Title"] = "Ürünü Düzenle";
            return View(model);
        }

        var product = await _db.Products.FindAsync(model.Id);
        if (product == null)
        {
            TempData["Error"] = "Ürün bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        product.Name = model.Name.Trim();
        product.Description = Clean(model.Description);
        product.Price = model.Price;
        product.CategoryId = model.CategoryId;
        product.Emoji = Clean(model.Emoji);
        product.ImageUrl = Clean(model.ImageUrl);
        product.Illustration = ProductIllustrations.IsValid(model.Illustration)
            ? model.Illustration
            : ProductIllustrations.Default;
        product.IsAvailable = model.IsAvailable;
        product.PrepMinutes = model.PrepMinutes;
        product.SortOrder = model.SortOrder;

        await _db.SaveChangesAsync();       // GÜNCELLEME

        TempData["Success"] = $"\"{product.Name}\" güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Menüde "satışta / tükendi" durumunu tek tıkla çevirir (hızlı güncelleme).</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleAvailability(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product == null)
        {
            TempData["Error"] = "Ürün bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        product.IsAvailable = !product.IsAvailable;
        await _db.SaveChangesAsync();

        TempData["Success"] = product.IsAvailable
            ? $"\"{product.Name}\" tekrar satışta."
            : $"\"{product.Name}\" satıştan kaldırıldı.";

        return RedirectToAction(nameof(Index));
    }

    // ------------------------------ SİLME ------------------------------

    public async Task<IActionResult> Delete(int id)
    {
        var product = await _db.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
        {
            TempData["Error"] = "Ürün bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        // Daha önce sipariş edilmiş mi? (bilgi amaçlı gösterilir)
        ViewBag.OrderCount = await _db.OrderItems.CountAsync(i => i.ProductId == product.Id);

        ViewData["Title"] = $"Sil: {product.Name}";
        return View(product);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product == null)
        {
            TempData["Error"] = "Ürün bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        var name = product.Name;

        _db.Products.Remove(product);       // SİLME
        await _db.SaveChangesAsync();
        // Not: Geçmiş siparişlerdeki satırlar silinmez; ürün adı ve fiyatı
        // OrderItem içine kopyalandığı için sipariş geçmişi okunabilir kalır.

        TempData["Success"] = $"\"{name}\" menüden silindi.";
        return RedirectToAction(nameof(Index));
    }

    // ---------------------------- Yardımcılar --------------------------

    private async Task FillOptionsAsync(ProductFormViewModel model)
    {
        var categories = await _db.Categories
            .OrderBy(c => c.SortOrder)
            .ToListAsync();

        model.CategoryOptions = categories.Select(c => new SelectListItem
        {
            Value = c.Id.ToString(),
            Text = string.IsNullOrWhiteSpace(c.Emoji) ? c.Name : $"{c.Emoji}  {c.Name}",
            Selected = c.Id == model.CategoryId
        }).ToList();

        model.IllustrationOptions = ProductIllustrations.All.Select(i => new SelectListItem
        {
            Value = i.Value,
            Text = i.Label,
            Selected = i.Value == model.Illustration
        }).ToList();
    }

    private static string? Clean(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
