using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace KahveDuragi.Models.ViewModels;

/// <summary>
/// Ürün ekleme/güncelleme formunun modeli.
/// Entity'yi doğrudan forma bağlamak yerine ViewModel kullanıyoruz; böylece
/// kullanıcı Id, CreatedAt gibi alanları dışarıdan değiştiremez (over-posting koruması).
/// </summary>
public class ProductFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ürün adı zorunludur.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Ürün adı 2 ile 80 karakter arasında olmalıdır.")]
    [Display(Name = "Ürün Adı")]
    public string Name { get; set; } = string.Empty;

    [StringLength(300, ErrorMessage = "Açıklama en fazla 300 karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Fiyat zorunludur.")]
    [Range(0.01, 10000, ErrorMessage = "Fiyat 0,01 ile 10.000 arasında olmalıdır.")]
    [Display(Name = "Fiyat (₺)")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Kategori seçiniz.")]
    [Display(Name = "Kategori")]
    public int CategoryId { get; set; }

    [StringLength(10)]
    [Display(Name = "Simge (emoji)")]
    public string? Emoji { get; set; }

    [StringLength(400)]
    [Url(ErrorMessage = "Geçerli bir bağlantı giriniz (https:// ile başlamalı).")]
    [Display(Name = "Fotoğraf Bağlantısı (opsiyonel)")]
    public string? ImageUrl { get; set; }

    [StringLength(60)]
    [Display(Name = "Çizim")]
    public string? Illustration { get; set; }

    [Display(Name = "Satışta")]
    public bool IsAvailable { get; set; } = true;

    [Range(0, 120, ErrorMessage = "Hazırlanma süresi 0 ile 120 dakika arasında olmalıdır.")]
    [Display(Name = "Hazırlanma Süresi (dk)")]
    public int PrepMinutes { get; set; } = 5;

    [Display(Name = "Sıra")]
    public int SortOrder { get; set; }

    public IEnumerable<SelectListItem> CategoryOptions { get; set; } = new List<SelectListItem>();

    public IEnumerable<SelectListItem> IllustrationOptions { get; set; } = new List<SelectListItem>();

    /// <summary>View'de başlık ve buton metni için.</summary>
    public bool IsEdit => Id > 0;
}
