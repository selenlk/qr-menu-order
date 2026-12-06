using KahveDuragi.Models.ViewModels;
using KahveDuragi.Services;
using Microsoft.AspNetCore.Mvc;

namespace KahveDuragi.ViewComponents;

/// <summary>
/// VIEWCOMPONENT 1 — "Sepet / Masa özeti"
///
/// Üst barda yer alır ve _Layout.cshtml içinde çağrıldığı için SİTENİN HER SAYFASINDA
/// görünür (menü, ürün detay, sepet, sipariş formu, mutfak ekranı, ürün yönetimi).
///
/// ViewComponent kullanmak için doğru senaryo: parçanın kendi verisini kendisi
/// (burada Session'dan) alması ve birden fazla sayfada tekrar etmesi.
/// PartialView bunu yapamazdı, çünkü veriyi her sayfanın modelinden taşımak gerekirdi.
///
/// View dosyası: Views/Shared/Components/CartSummary/Default.cshtml
/// </summary>
public class CartSummaryViewComponent : ViewComponent
{
    private readonly CartService _cart;

    public CartSummaryViewComponent(CartService cart) => _cart = cart;

    public IViewComponentResult Invoke()
    {
        var model = new CartSummaryViewModel
        {
            ItemCount = _cart.ItemCount(),
            Total = _cart.Total(),
            TableLabel = _cart.GetTableLabel()
        };

        return View(model);
    }
}
