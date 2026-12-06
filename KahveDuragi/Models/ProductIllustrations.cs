namespace KahveDuragi.Models;

/// <summary>
/// wwwroot/img/products/ altındaki hazır çizimler.
///
/// Ürünün fotoğrafı yoksa kartta bu çizim görünür. Liste burada sabit tutuluyor
/// çünkü çizim adı doğrudan URL'e giriyor; serbest metin kabul edersek
/// kullanıcı "../../appsettings.json" gibi bir değer yazıp sunucudaki başka
/// dosyalara erişmeye çalışabilir (path traversal). Bu yüzden gelen değer
/// her zaman bu beyaz listeye göre doğrulanır.
/// </summary>
public static class ProductIllustrations
{
    public const string Default = "genel";

    /// <summary>(dosya adı, panelde görünecek etiket)</summary>
    public static readonly IReadOnlyList<(string Value, string Label)> All = new List<(string, string)>
    {
        ("turk-kahvesi",         "Türk kahvesi (fincan + cezve)"),
        ("espresso",             "Espresso (küçük fincan)"),
        ("americano",            "Americano (kupa)"),
        ("filtre",               "Filtre kahve (V60)"),
        ("cappuccino",           "Cappuccino (köpüklü fincan)"),
        ("latte",                "Latte (katmanlı bardak)"),
        ("mocha",                "Mocha (kremalı fincan)"),
        ("cay-bardagi",          "Çay (ince belli bardak)"),
        ("bitki-cayi",           "Bitki çayı (yapraklı kupa)"),
        ("buzlu-kahve",          "Buzlu kahve (pipetli bardak)"),
        ("cold-brew",            "Cold brew (koyu buzlu bardak)"),
        ("limonata",             "Limonata (limon dilimli bardak)"),
        ("milkshake",            "Milkshake (kremalı bardak)"),
        ("cheesecake",           "Cheesecake dilimi"),
        ("cheesecake-frambuaz",  "Frambuazlı cheesecake dilimi"),
        ("brownie",              "Brownie (dondurmalı)"),
        ("tiramisu",             "Tiramisu dilimi"),
        ("turta",                "Turta dilimi"),
        ("profiterol",           "Profiterol"),
        ("croissant",            "Croissant"),
        ("simit",                "Simit ve peynir"),
        ("tost",                 "Tost"),
        ("kurabiye",             "Kurabiye"),
        ("genel",                "Genel (fincan)")
    };

    public static bool IsValid(string? name) =>
        !string.IsNullOrWhiteSpace(name) && All.Any(x => x.Value == name);

    /// <summary>Kartlarda kullanılacak güvenli dosya yolu.</summary>
    public static string PathFor(string? name) =>
        "/img/products/" + (IsValid(name) ? name : Default) + ".svg";
}
