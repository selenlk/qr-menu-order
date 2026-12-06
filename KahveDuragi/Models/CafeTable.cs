using System.ComponentModel.DataAnnotations;

namespace KahveDuragi.Models;

/// <summary>
/// Kafedeki bir masa. <see cref="Code"/> alanı QR kodunun içine gömülen rastgele koddur:
/// /Menu/Index?masa=A4F2 adresi müşteriyi doğrudan bu masanın menüsüne getirir.
/// Kod tahmin edilemesin diye 1-2-3 gibi sıralı sayı KULLANILMAZ.
/// </summary>
public class CafeTable
{
    public int Id { get; set; }

    [Required]
    [StringLength(12)]
    [Display(Name = "QR Kodu")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Masa adı zorunludur.")]
    [StringLength(30)]
    [Display(Name = "Masa")]
    public string Label { get; set; } = string.Empty;

    [Display(Name = "Kişi Kapasitesi")]
    public int Capacity { get; set; } = 4;

    [Display(Name = "Aktif")]
    public bool IsActive { get; set; } = true;

    public List<Order> Orders { get; set; } = new();
}
