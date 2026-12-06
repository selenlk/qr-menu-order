using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KahveDuragi.Models;

/// <summary>Menüdeki tek bir ürün (latte, cheesecake, demleme çay...).</summary>
public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ürün adı zorunludur.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Ürün adı 2 ile 80 karakter arasında olmalıdır.")]
    [Display(Name = "Ürün Adı")]
    public string Name { get; set; } = string.Empty;

    [StringLength(300, ErrorMessage = "Açıklama en fazla 300 karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string? Description { get; set; }

    [Range(0.01, 10000, ErrorMessage = "Fiyat 0,01 ile 10.000 arasında olmalıdır.")]
    [Display(Name = "Fiyat")]
    [Column(TypeName = "decimal(10,2)")]
    public decimal Price { get; set; }

    [Display(Name = "Kategori")]
    public int CategoryId { get; set; }

    public Category? Category { get; set; }

    [StringLength(10)]
    [Display(Name = "Simge")]
    public string? Emoji { get; set; }

    [StringLength(400)]
    [Display(Name = "Görsel Bağlantısı")]
    public string? ImageUrl { get; set; }

    /// <summary>
    /// Fotoğraf yoksa kartta gösterilecek hazır çizim (bkz. ProductIllustrations).
    /// Sadece dosya adı tutulur, yol değil.
    /// </summary>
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

    [Display(Name = "Eklenme Tarihi")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
