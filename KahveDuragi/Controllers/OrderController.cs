using KahveDuragi.Data;
using KahveDuragi.Models;
using KahveDuragi.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KahveDuragi.Controllers;

/// <summary>
/// 3. CONTROLLER — Mutfak ekranı ve müşterinin sipariş takibi.
/// View'ler: Kitchen (mutfak), Track (sipariş takip)
///
/// Cart/Checkout sayfasındaki formdan girilen veriler BU sayfalarda görünür.
/// </summary>
public class OrderController : Controller
{
    private readonly AppDbContext _db;

    public OrderController(AppDbContext db) => _db = db;

    /// <summary>Mutfak ekranı: aktif siparişler ve durum değiştirme butonları.</summary>
    public async Task<IActionResult> Kitchen()
    {
        var closed = new[] { OrderStatus.TeslimEdildi, OrderStatus.IptalEdildi };

        var model = new KitchenViewModel
        {
            ActiveOrders = await _db.Orders
                .Include(o => o.Items)
                .Include(o => o.CafeTable)
                .Where(o => !closed.Contains(o.Status))
                .OrderBy(o => o.Status)
                .ThenBy(o => o.CreatedAt)
                .ToListAsync(),

            RecentlyClosedOrders = await _db.Orders
                .Include(o => o.Items)
                .Include(o => o.CafeTable)
                .Where(o => closed.Contains(o.Status))
                .OrderByDescending(o => o.CreatedAt)
                .Take(6)
                .ToListAsync()
        };

        ViewData["Title"] = "Mutfak Ekranı";
        return View(model);
    }

    /// <summary>Siparişin durumunu günceller (GÜNCELLEME işlemi — canlı veritabanında değişir).</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, OrderStatus status)
    {
        var order = await _db.Orders.FindAsync(id);

        if (order == null)
        {
            TempData["Error"] = "Sipariş bulunamadı.";
            return RedirectToAction(nameof(Kitchen));
        }

        order.Status = status;

        // Teslim edilen kasada ödemeli siparişi ödenmiş kabul et
        if (status == OrderStatus.TeslimEdildi && order.PaymentStatus == PaymentStatus.Odenmedi)
            order.PaymentStatus = PaymentStatus.Odendi;

        await _db.SaveChangesAsync();

        TempData["Success"] = $"#{order.Id} numaralı sipariş \"{status.ToLabel()}\" olarak güncellendi.";
        return RedirectToAction(nameof(Kitchen));
    }

    /// <summary>
    /// Müşterinin sipariş takip ekranı.
    /// /Order/Track            -> sipariş numarası sorma formu
    /// /Order/Track/12         -> 12 numaralı siparişin durumu
    /// </summary>
    public async Task<IActionResult> Track(int? id)
    {
        var model = new TrackViewModel { SearchedId = id };

        if (id.HasValue)
        {
            model.Order = await _db.Orders
                .Include(o => o.Items)
                .Include(o => o.CafeTable)
                .FirstOrDefaultAsync(o => o.Id == id.Value);

            if (model.Order == null)
                TempData["Error"] = $"#{id} numaralı sipariş bulunamadı.";
        }

        ViewData["Title"] = model.Order != null ? $"Sipariş #{model.Order.Id}" : "Siparişim";
        return View(model);
    }
}
