using KahveDuragi.Models;

namespace KahveDuragi.Data;

/// <summary>
/// Uygulama ilk açıldığında veritabanı boşsa örnek menüyü, masaları ve
/// birkaç örnek siparişi yükler. Böylece hiçbir sayfa boş görünmez.
/// Yeniden yüklemek için: veritabanını silip uygulamayı tekrar başlatın.
/// </summary>
public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (db.Categories.Any()) return; // Zaten yüklenmiş

        var kahveler = new Category { Name = "Kahveler", Emoji = "☕", SortOrder = 1 };
        var caylar = new Category { Name = "Çaylar", Emoji = "🫖", SortOrder = 2 };
        var soguk = new Category { Name = "Soğuk İçecekler", Emoji = "🧊", SortOrder = 3 };
        var tatlilar = new Category { Name = "Tatlılar", Emoji = "🍰", SortOrder = 4 };
        var atistirmalik = new Category { Name = "Atıştırmalıklar", Emoji = "🥐", SortOrder = 5 };

        db.Categories.AddRange(kahveler, caylar, soguk, tatlilar, atistirmalik);
        db.SaveChanges();

        var products = new List<Product>
        {
            // --- Kahveler ---
            new() { Name = "Türk Kahvesi", Description = "Taş değirmende çekilmiş, bakır cezvede pişirilmiş.", Price = 45m, Emoji = "☕", Illustration = "turk-kahvesi", CategoryId = kahveler.Id, PrepMinutes = 6, SortOrder = 1 },
            new() { Name = "Espresso", Description = "Tek shot, yoğun ve dengeli.", Price = 50m, Emoji = "⚫", Illustration = "espresso", CategoryId = kahveler.Id, PrepMinutes = 3, SortOrder = 2 },
            new() { Name = "Americano", Description = "Espresso ve sıcak su; sade ve uzun içim.", Price = 60m, Emoji = "☕", Illustration = "americano", CategoryId = kahveler.Id, PrepMinutes = 4, SortOrder = 3 },
            new() { Name = "Filtre Kahve", Description = "Günün çekirdeği ile demlenmiş V60.", Price = 65m, Emoji = "🫗", Illustration = "filtre", CategoryId = kahveler.Id, PrepMinutes = 7, SortOrder = 4 },
            new() { Name = "Cappuccino", Description = "Yoğun süt köpüğü ve tarçın dokunuşu.", Price = 75m, Emoji = "🥛", Illustration = "cappuccino", CategoryId = kahveler.Id, PrepMinutes = 5, SortOrder = 5 },
            new() { Name = "Latte", Description = "Bol sütlü, yumuşak içimli klasik.", Price = 78m, Emoji = "🥛", Illustration = "latte", CategoryId = kahveler.Id, PrepMinutes = 5, SortOrder = 6 },
            new() { Name = "Mocha", Description = "Espresso, süt ve bitter çikolata.", Price = 88m, Emoji = "🍫", Illustration = "mocha", CategoryId = kahveler.Id, PrepMinutes = 6, SortOrder = 7 },

            // --- Çaylar ---
            new() { Name = "Demleme Çay", Description = "Rize harmanı, ince belli bardakta.", Price = 25m, Emoji = "🫖", Illustration = "cay-bardagi", CategoryId = caylar.Id, PrepMinutes = 2, SortOrder = 1 },
            new() { Name = "Bergamot Çayı", Description = "Earl Grey, limon dilimi ile.", Price = 35m, Emoji = "🍋", Illustration = "cay-bardagi", CategoryId = caylar.Id, PrepMinutes = 4, SortOrder = 2 },
            new() { Name = "Ihlamur", Description = "Bal ve limon eşliğinde sunulur.", Price = 40m, Emoji = "🌼", Illustration = "bitki-cayi", CategoryId = caylar.Id, PrepMinutes = 5, SortOrder = 3 },
            new() { Name = "Nane Limon", Description = "Taze nane yaprağı ve limon kabuğu.", Price = 40m, Emoji = "🌿", Illustration = "bitki-cayi", CategoryId = caylar.Id, PrepMinutes = 5, SortOrder = 4 },
            new() { Name = "Yeşil Çay", Description = "Jasmine aromalı, düşük kafeinli.", Price = 38m, Emoji = "🍵", Illustration = "bitki-cayi", CategoryId = caylar.Id, PrepMinutes = 4, SortOrder = 5 },

            // --- Soğuk İçecekler ---
            new() { Name = "Iced Latte", Description = "Buz üzerine çift shot espresso.", Price = 82m, Emoji = "🧋", Illustration = "buzlu-kahve", CategoryId = soguk.Id, PrepMinutes = 4, SortOrder = 1 },
            new() { Name = "Cold Brew", Description = "16 saat soğuk demleme, şekersiz.", Price = 88m, Emoji = "🧊", Illustration = "cold-brew", CategoryId = soguk.Id, PrepMinutes = 2, SortOrder = 2 },
            new() { Name = "Ev Yapımı Limonata", Description = "Taze sıkma limon ve nane.", Price = 58m, Emoji = "🍋", Illustration = "limonata", CategoryId = soguk.Id, PrepMinutes = 3, SortOrder = 3 },
            new() { Name = "Frambuazlı Soda", Description = "Ev yapımı frambuaz şurubu ve maden suyu.", Price = 52m, Emoji = "🥤", Illustration = "limonata", CategoryId = soguk.Id, PrepMinutes = 3, SortOrder = 4 },
            new() { Name = "Çikolatalı Milkshake", Description = "Dondurma ve bitter çikolata ile.", Price = 95m, Emoji = "🥤", Illustration = "milkshake", CategoryId = soguk.Id, PrepMinutes = 6, SortOrder = 5 },

            // --- Tatlılar ---
            new() { Name = "San Sebastian Cheesecake", Description = "Üstü karamelize, içi akışkan.", Price = 110m, Emoji = "🍰", Illustration = "cheesecake", CategoryId = tatlilar.Id, PrepMinutes = 3, SortOrder = 1 },
            new() { Name = "Frambuazlı Cheesecake", Description = "Bisküvi tabanlı, ev yapımı frambuaz sosu.", Price = 98m, Emoji = "🍰", Illustration = "cheesecake-frambuaz", CategoryId = tatlilar.Id, PrepMinutes = 3, SortOrder = 2 },
            new() { Name = "Islak Brownie", Description = "Sıcak servis, yanında bir top vanilya.", Price = 88m, Emoji = "🍫", Illustration = "brownie", CategoryId = tatlilar.Id, PrepMinutes = 8, SortOrder = 3 },
            new() { Name = "Tiramisu", Description = "Mascarpone ve espresso ile hazırlanır.", Price = 105m, Emoji = "🍮", Illustration = "tiramisu", CategoryId = tatlilar.Id, PrepMinutes = 3, SortOrder = 4 },
            new() { Name = "Elmalı Turta", Description = "Tarçınlı elma dolgusu, sıcak servis.", Price = 82m, Emoji = "🥧", Illustration = "turta", CategoryId = tatlilar.Id, PrepMinutes = 9, SortOrder = 5 },
            new() { Name = "Profiterol", Description = "Çikolata soslu, krema dolgulu.", Price = 90m, Emoji = "🍩", Illustration = "profiterol", CategoryId = tatlilar.Id, PrepMinutes = 3, SortOrder = 6, IsAvailable = false },

            // --- Atıştırmalıklar ---
            new() { Name = "Tereyağlı Croissant", Description = "Günlük hamur, 72 saat dinlendirilmiş.", Price = 58m, Emoji = "🥐", Illustration = "croissant", CategoryId = atistirmalik.Id, PrepMinutes = 4, SortOrder = 1 },
            new() { Name = "Simit & Beyaz Peynir", Description = "Susamlı simit, peynir ve domates.", Price = 48m, Emoji = "🥨", Illustration = "simit", CategoryId = atistirmalik.Id, PrepMinutes = 5, SortOrder = 2 },
            new() { Name = "Kaşarlı Tost", Description = "Köy ekmeği arasında bol kaşar.", Price = 72m, Emoji = "🧀", Illustration = "tost", CategoryId = atistirmalik.Id, PrepMinutes = 8, SortOrder = 3 },
            new() { Name = "Avokadolu Ekmek", Description = "Ekşi mayalı ekmek, avokado, pul biber.", Price = 115m, Emoji = "🥑", Illustration = "tost", CategoryId = atistirmalik.Id, PrepMinutes = 9, SortOrder = 4 },
            new() { Name = "Yulaflı Kurabiye", Description = "Fındıklı, az şekerli, 2 adet.", Price = 38m, Emoji = "🍪", Illustration = "kurabiye", CategoryId = atistirmalik.Id, PrepMinutes = 2, SortOrder = 5 }
        };

        db.Products.AddRange(products);

        // QR kodları tahmin edilemesin diye rastgele görünümlü sabit kodlar
        var tables = new List<CafeTable>
        {
            new() { Label = "Masa 1", Code = "A4F2", Capacity = 2 },
            new() { Label = "Masa 2", Code = "B7K9", Capacity = 2 },
            new() { Label = "Masa 3", Code = "C2M5", Capacity = 4 },
            new() { Label = "Masa 4", Code = "D9X1", Capacity = 4 },
            new() { Label = "Masa 5", Code = "E5T8", Capacity = 4 },
            new() { Label = "Masa 6", Code = "F3Q7", Capacity = 6 },
            new() { Label = "Bahçe 1", Code = "G8V4", Capacity = 6 },
            new() { Label = "Bahçe 2", Code = "H1R6", Capacity = 8 }
        };
        db.CafeTables.AddRange(tables);
        db.SaveChanges();

        SeedSampleOrders(db, products, tables);
    }

    /// <summary>Mutfak ekranı ve "Çok Sipariş Edilenler" bölümü boş kalmasın diye örnek siparişler.</summary>
    private static void SeedSampleOrders(AppDbContext db, List<Product> products, List<CafeTable> tables)
    {
        Product P(string name) => products.First(p => p.Name == name);

        OrderItem Line(Product p, int qty) => new()
        {
            ProductId = p.Id,
            ProductName = p.Name,
            Emoji = p.Emoji,
            UnitPrice = p.Price,
            Quantity = qty
        };

        var orders = new List<Order>
        {
            new()
            {
                CafeTableId = tables[2].Id,
                CustomerName = "Elif Yılmaz",
                CustomerPhone = "0532 111 22 33",
                Type = OrderType.Masada,
                PaymentMethod = PaymentMethod.OnlineKart,
                PaymentStatus = PaymentStatus.Odendi,
                Status = OrderStatus.Beklemede,
                Note = "Latte'nin sütü az olsun.",
                CreatedAt = DateTime.Now.AddMinutes(-4),
                Items = { Line(P("Latte"), 2), Line(P("Islak Brownie"), 1) }
            },
            new()
            {
                CafeTableId = tables[0].Id,
                CustomerName = "Mert Kaya",
                Type = OrderType.Masada,
                PaymentMethod = PaymentMethod.Kasada,
                Status = OrderStatus.Hazirlaniyor,
                CreatedAt = DateTime.Now.AddMinutes(-11),
                Items = { Line(P("Türk Kahvesi"), 2), Line(P("Yulaflı Kurabiye"), 1) }
            },
            new()
            {
                CafeTableId = tables[5].Id,
                CustomerName = "Zeynep Demir",
                Type = OrderType.Masada,
                PaymentMethod = PaymentMethod.OnlineKart,
                PaymentStatus = PaymentStatus.Odendi,
                Status = OrderStatus.Hazir,
                CreatedAt = DateTime.Now.AddMinutes(-18),
                Items = { Line(P("Cold Brew"), 1), Line(P("San Sebastian Cheesecake"), 2) }
            },
            new()
            {
                CustomerName = "Ahmet Şahin",
                CustomerPhone = "0555 444 33 22",
                Type = OrderType.GelAl,
                PaymentMethod = PaymentMethod.OnlineKart,
                PaymentStatus = PaymentStatus.Odendi,
                Status = OrderStatus.TeslimEdildi,
                CreatedAt = DateTime.Now.AddHours(-2),
                Items = { Line(P("Americano"), 1), Line(P("Tereyağlı Croissant"), 2) }
            },
            new()
            {
                CafeTableId = tables[3].Id,
                CustomerName = "Buse Arslan",
                Type = OrderType.Masada,
                PaymentMethod = PaymentMethod.Kasada,
                Status = OrderStatus.TeslimEdildi,
                CreatedAt = DateTime.Now.AddHours(-3),
                Items = { Line(P("Latte"), 1), Line(P("Demleme Çay"), 3), Line(P("Tiramisu"), 1) }
            }
        };

        foreach (var order in orders)
            order.Total = order.Items.Sum(i => i.UnitPrice * i.Quantity);

        db.Orders.AddRange(orders);
        db.SaveChanges();
    }
}
