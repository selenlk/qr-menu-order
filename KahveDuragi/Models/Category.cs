using System.ComponentModel.DataAnnotations;

namespace KahveDuragi.Models;

/// <summary>Menü kategorisi: Kahveler, Çaylar, Tatlılar...</summary>
public class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Kategori adı zorunludur.")]
    [StringLength(60)]
    [Display(Name = "Kategori Adı")]
    public string Name { get; set; } = string.Empty;

    [StringLength(10)]
    [Display(Name = "Simge")]
    public string? Emoji { get; set; }

    [Display(Name = "Sıra")]
    public int SortOrder { get; set; }

    [Display(Name = "Aktif")]
    public bool IsActive { get; set; } = true;

    // Navigation property
    public List<Product> Products { get; set; } = new();
}
