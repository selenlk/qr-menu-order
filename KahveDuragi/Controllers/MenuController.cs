using KahveDuragi.Data;
using KahveDuragi.Models.ViewModels;
using KahveDuragi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KahveDuragi.Controllers;

/// <summary>
/// 1. CONTROLLER — Müşterinin gördüğü menü.
/// View'ler: Index (menü listesi), Detail (ürün detayı)
/// </summary>
public class MenuController : Controller
{
    private readonly AppDbContext _db;
    private readonly CartService _cart;

    public MenuController(AppDbContext db, CartService cart)
    {
        _db = db;
        _cart = cart;
    }

    /// <summary>
    /// Menü sayfası. Kategoriye göre filtreleme ve arama yapılabilir.
    /// QR koddan gelinirse adres: /Menu/Index?masa=A4F2
    /// </summary>
    public async Task<IActionResult> Index(int? kategori, string? ara, string? masa)
    {
        // --- QR kod ile gelen masa bilgisini Session'a yaz ---
        if (!string.IsNullOrWhiteSpace(masa))
        {
            var table = await _db.CafeTables
                .FirstOrDefaultAsync(t => t.Code == masa && t.IsActive);

            if (table != null)
            {
                _cart.SetTable(table.Id, table.Label);
                TempData["Success"] = $"Hoş geldiniz! {table.Label} için sipariş veriyorsunuz.";
            }
            else
            {
                TempData["Error"] = "QR kod geçersiz. Lütfen masanızdaki kodu tekrar okutun.";
            }

            // Adres çubuğunda masa kodu kalmasın diye temiz adrese yönlendir
            return RedirectToAction(nameof(Index));
        }

        var query = _db.Products
            .Include(p => p.Category)
            .AsQueryable();

        if (kategori.HasValue)
            query = query.Where(p => p.CategoryId == kategori.Value);

        if (!string.IsNullOrWhiteSpace(ara))
        {
            var term = ara.Trim();
            query = query.Where(p =>
                p.Name.Contains(term) ||
                (p.Description != null && p.Description.Contains(term)));
        }

        var model = new MenuViewModel
        {
            Categories = await _db.Categories
                .Where(c => c.IsActive)
                .OrderBy(c => c.SortOrder)
                .ToListAsync(),

            Products = await query
                .OrderBy(p => p.Category!.SortOrder)
                .ThenBy(p => p.SortOrder)
                .ThenBy(p => p.Name)
                .ToListAsync(),

            SelectedCategoryId = kategori,
            SearchTerm = ara,
            ActiveTableLabel = _cart.GetTableLabel()
        };

        ViewData["Title"] = "Menü";
        return View(model);
    }

    /// <summary>Tek ürünün detay sayfası + aynı kategoriden öneriler.</summary>
    public async Task<IActionResult> Detail(int id)
    {
        var product = await _db.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
        {
            TempData["Error"] = "Aradığınız ürün bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        var model = new ProductDetailViewModel
        {
            Product = product,
            SimilarProducts = await _db.Products
                .Where(p => p.CategoryId == product.CategoryId && p.Id != product.Id && p.IsAvailable)
                .OrderBy(p => p.SortOrder)
                .Take(3)
                .ToListAsync()
        };

        ViewData["Title"] = product.Name;
        return View(model);
    }

    /// <summary>Üretimde beklenmeyen hatalar için basit hata sayfası.</summary>
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Hata()
    {
        ViewData["Title"] = "Bir şeyler ters gitti";
        return View();
    }
}
