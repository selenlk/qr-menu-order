namespace KahveDuragi.Models;

/// <summary>Ekranda gösterim için küçük yardımcılar.</summary>
public static class DisplayExtensions
{
    /// <summary>1234.5m -> "1.234,50 ₺"</summary>
    public static string ToPrice(this decimal value) => value.ToString("N2") + " ₺";

    public static string ToLabel(this OrderStatus status) => status switch
    {
        OrderStatus.Beklemede => "Beklemede",
        OrderStatus.Hazirlaniyor => "Hazırlanıyor",
        OrderStatus.Hazir => "Hazır",
        OrderStatus.TeslimEdildi => "Teslim Edildi",
        OrderStatus.IptalEdildi => "İptal Edildi",
        _ => status.ToString()
    };

    /// <summary>site.css içindeki renkli etiket sınıfları.</summary>
    public static string ToCssClass(this OrderStatus status) => status switch
    {
        OrderStatus.Beklemede => "badge badge--wait",
        OrderStatus.Hazirlaniyor => "badge badge--prep",
        OrderStatus.Hazir => "badge badge--ready",
        OrderStatus.TeslimEdildi => "badge badge--done",
        OrderStatus.IptalEdildi => "badge badge--cancel",
        _ => "badge"
    };

    /// <summary>Mutfak ekranındaki sipariş kartının sol kenar rengi.</summary>
    public static string ToCardClass(this OrderStatus status) => status switch
    {
        OrderStatus.Beklemede => "order-card order-card--wait",
        OrderStatus.Hazirlaniyor => "order-card order-card--prep",
        OrderStatus.Hazir => "order-card order-card--ready",
        OrderStatus.TeslimEdildi => "order-card order-card--done",
        OrderStatus.IptalEdildi => "order-card order-card--cancel",
        _ => "order-card"
    };

    /// <summary>Sipariş takip ekranındaki zaman çizgisi açıklamaları.</summary>
    public static string ToStepDescription(this OrderStatus status) => status switch
    {
        OrderStatus.Beklemede => "Siparişiniz mutfağa iletildi.",
        OrderStatus.Hazirlaniyor => "Baristamız siparişinizi hazırlıyor.",
        OrderStatus.Hazir => "Siparişiniz hazır, birazdan masanızda.",
        OrderStatus.TeslimEdildi => "Afiyet olsun!",
        _ => string.Empty
    };

    public static string ToIcon(this OrderStatus status) => status switch
    {
        OrderStatus.Beklemede => "🕐",
        OrderStatus.Hazirlaniyor => "👨‍🍳",
        OrderStatus.Hazir => "🔔",
        OrderStatus.TeslimEdildi => "✅",
        OrderStatus.IptalEdildi => "✖",
        _ => "•"
    };

    public static string ToLabel(this PaymentMethod method) => method switch
    {
        PaymentMethod.OnlineKart => "Online Kart",
        PaymentMethod.Kasada => "Kasada Ödeme",
        _ => method.ToString()
    };

    public static string ToLabel(this PaymentStatus status) => status switch
    {
        PaymentStatus.Odenmedi => "Ödenmedi",
        PaymentStatus.Odendi => "Ödendi",
        PaymentStatus.IadeEdildi => "İade Edildi",
        _ => status.ToString()
    };
}
