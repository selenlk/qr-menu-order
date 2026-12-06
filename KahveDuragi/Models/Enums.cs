using System.ComponentModel.DataAnnotations;

namespace KahveDuragi.Models;

/// <summary>Bir siparişin mutfaktaki yaşam döngüsü.</summary>
public enum OrderStatus
{
    [Display(Name = "Beklemede")] Beklemede = 0,
    [Display(Name = "Hazırlanıyor")] Hazirlaniyor = 1,
    [Display(Name = "Hazır")] Hazir = 2,
    [Display(Name = "Teslim Edildi")] TeslimEdildi = 3,
    [Display(Name = "İptal Edildi")] IptalEdildi = 4
}

/// <summary>Masada mı yoksa gel-al mı.</summary>
public enum OrderType
{
    [Display(Name = "Masada")] Masada = 0,
    [Display(Name = "Gel-Al")] GelAl = 1
}

/// <summary>Ödeme yöntemi. Online kart ödemesi ilerleyen haftalarda entegre edilecek.</summary>
public enum PaymentMethod
{
    [Display(Name = "Online Kart ile Öde")] OnlineKart = 0,
    [Display(Name = "Kasada Öde")] Kasada = 1
}

/// <summary>Ödemenin durumu.</summary>
public enum PaymentStatus
{
    [Display(Name = "Ödenmedi")] Odenmedi = 0,
    [Display(Name = "Ödendi")] Odendi = 1,
    [Display(Name = "İade Edildi")] IadeEdildi = 2
}
