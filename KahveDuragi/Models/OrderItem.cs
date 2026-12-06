using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KahveDuragi.Models;

/// <summary>
/// Siparişteki tek bir satır. Ürünün adı ve fiyatı buraya KOPYALANIR (snapshot).
/// Böylece menüdeki fiyat sonradan değişse bile eski siparişin tutarı bozulmaz,
/// ürün menüden silinse bile sipariş geçmişi okunabilir kalır.
/// </summary>
public class OrderItem
{
    public int Id { get; set; }

    public int OrderId { get; set; }
    public Order? Order { get; set; }

    public int? ProductId { get; set; }
    public Product? Product { get; set; }

    [Required]
    [StringLength(80)]
    [Display(Name = "Ürün")]
    public string ProductName { get; set; } = string.Empty;

    [StringLength(10)]
    public string? Emoji { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    [Display(Name = "Birim Fiyat")]
    public decimal UnitPrice { get; set; }

    [Range(1, 50)]
    [Display(Name = "Adet")]
    public int Quantity { get; set; } = 1;

    [NotMapped]
    [Display(Name = "Satır Toplamı")]
    public decimal LineTotal => UnitPrice * Quantity;
}
