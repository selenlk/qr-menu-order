using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KahveDuragi.Models;

/// <summary>Müşterinin verdiği sipariş.</summary>
public class Order
{
    public int Id { get; set; }

    [Display(Name = "Masa")]
    public int? CafeTableId { get; set; }

    public CafeTable? CafeTable { get; set; }

    [Required]
    [StringLength(60)]
    [Display(Name = "Ad Soyad")]
    public string CustomerName { get; set; } = string.Empty;

    [StringLength(20)]
    [Display(Name = "Telefon")]
    public string? CustomerPhone { get; set; }

    [StringLength(300)]
    [Display(Name = "Sipariş Notu")]
    public string? Note { get; set; }

    [Display(Name = "Sipariş Tipi")]
    public OrderType Type { get; set; } = OrderType.Masada;

    [Display(Name = "Ödeme Yöntemi")]
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.OnlineKart;

    [Display(Name = "Ödeme Durumu")]
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Odenmedi;

    [Display(Name = "Durum")]
    public OrderStatus Status { get; set; } = OrderStatus.Beklemede;

    /// <summary>Tutar sunucuda hesaplanır, istemciden gelen değere ASLA güvenilmez.</summary>
    [Column(TypeName = "decimal(10,2)")]
    [Display(Name = "Toplam")]
    public decimal Total { get; set; }

    [Display(Name = "Sipariş Saati")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public List<OrderItem> Items { get; set; } = new();

    /// <summary>Ekranda "Masa 4" ya da "Gel-Al" yazmak için.</summary>
    [NotMapped]
    public string LocationText =>
        Type == OrderType.GelAl ? "Gel-Al" : (CafeTable?.Label ?? "Masa belirtilmemiş");
}
