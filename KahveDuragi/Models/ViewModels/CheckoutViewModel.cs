using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace KahveDuragi.Models.ViewModels;

/// <summary>
/// Cart/Checkout sayfasındaki formun modeli.
/// Form elemanları view içinde HtmlHelpers (Html.TextBoxFor, Html.DropDownListFor ...) ile üretilir.
/// Buradan girilen veriler siparişe dönüşüp Order/Kitchen ve Order/Track sayfalarında görünür.
/// </summary>
public class CheckoutViewModel
{
    [Required(ErrorMessage = "Adınızı giriniz.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "Ad en az 2 karakter olmalıdır.")]
    [Display(Name = "Adınız")]
    public string CustomerName { get; set; } = string.Empty;

    [StringLength(20)]
    [RegularExpression(@"^[0-9\s\(\)\+\-]{10,20}$", ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
    [Display(Name = "Telefon (opsiyonel)")]
    public string? CustomerPhone { get; set; }

    [Display(Name = "Sipariş Tipi")]
    public OrderType Type { get; set; } = OrderType.Masada;

    [Display(Name = "Masanız")]
    public int? CafeTableId { get; set; }

    [Display(Name = "Ödeme Yöntemi")]
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.OnlineKart;

    [StringLength(300, ErrorMessage = "Not en fazla 300 karakter olabilir.")]
    [Display(Name = "Sipariş Notu")]
    public string? Note { get; set; }

    // --- Aşağıdakiler formdan gelmez, sayfayı çizmek için controller doldurur ---

    public List<CartItem> Items { get; set; } = new();

    public IEnumerable<SelectListItem> TableOptions { get; set; } = new List<SelectListItem>();

    public decimal Total => Items.Sum(i => i.LineTotal);

    public int TotalQuantity => Items.Sum(i => i.Quantity);
}
