# Kahve Durağı — QR Kodlu Sipariş Sistemi

· ASP.NET Core MVC (.NET 8) + Entity Framework Core + SQL Server LocalDB

---

## 1. Nasıl çalıştırılır

1. `KahveDuragi.sln` dosyasını **Visual Studio 2022** ile açın.
2. Çözüm üzerine sağ tık → **Restore NuGet Packages**.
3. **F5** (veya Ctrl+F5).

Hepsi bu. Veritabanı ilk çalıştırmada otomatik oluşturulur ve örnek menü, masalar ve
birkaç örnek sipariş yüklenir. Hiçbir sayfa boş gelmez.

### Code First migration istenirse

Package Manager Console'da (Tools → NuGet Package Manager → Package Manager Console):

```
Add-Migration Initial
Update-Database
```

> **Dikkat:** Uygulamayı daha önce çalıştırdıysanız veritabanı `EnsureCreated()` ile
> oluşmuş olur ve `Update-Database` hata verir. Migration eklemeden önce SQL Server Object
> Explorer'dan `KahveDuragiDb` veritabanını silin, sonra yukarıdaki iki komutu çalıştırın.
> `Program.cs` migration varsa otomatik olarak `Migrate()` kullanır.

### Veritabanını sıfırlamak

`KahveDuragiDb` veritabanını silip uygulamayı yeniden başlatın — örnek veriler tekrar yüklenir.
Sunumdan önce menüyü karıştırdıysanız hayat kurtarır.

### Bağlantı cümlesi

`appsettings.json` içinde:

```
Server=(localdb)\mssqllocaldb;Database=KahveDuragiDb;Trusted_Connection=True;...
```

LocalDB yerine SQL Server Express kullanıyorsanız `Server=.\SQLEXPRESS` yapın.

## 2. Dosya haritası

```
KahveDuragi/
├─ Program.cs                      Servis kayıtları, pipeline, DB oluşturma
├─ appsettings.json                Bağlantı cümlesi
│
├─ Models/                         Veritabanı varlıkları
│  ├─ Category.cs  Product.cs  CafeTable.cs  Order.cs  OrderItem.cs
│  ├─ Enums.cs                     OrderStatus, OrderType, PaymentMethod...
│  ├─ DisplayExtensions.cs         ToPrice(), ToLabel(), ToCssClass()
│  └─ ViewModels/                  Sayfalara özel modeller
│
├─ Data/
│  ├─ AppDbContext.cs              DbSet'ler ve ilişkiler
│  └─ DbSeeder.cs                  28 ürün, 8 masa, 5 örnek sipariş
│
├─ Services/
│  └─ CartService.cs               Session tabanlı sepet
│
├─ Controllers/
│  ├─ MenuController.cs            Index, Detail, Hata
│  ├─ CartController.cs            Index, Add, Remove, UpdateQuantity, Checkout
│  ├─ OrderController.cs           Kitchen, UpdateStatus, Track
│  └─ ProductController.cs         Index, Create, Edit, Delete, ToggleAvailability
│
├─ ViewComponents/
│  ├─ CartSummaryViewComponent.cs
│  └─ PopularProductsViewComponent.cs
│
├─ Views/
│  ├─ Shared/_Layout.cshtml
│  ├─ Shared/_ProductCard.cshtml           ← PartialView
│  ├─ Shared/_OrderStatusBadge.cshtml      ← PartialView
│  ├─ Shared/Components/CartSummary/Default.cshtml
│  ├─ Shared/Components/PopularProducts/Default.cshtml
│  ├─ Menu/     Index, Detail, Hata
│  ├─ Cart/     Index, Checkout
│  ├─ Order/    Kitchen, Track
│  └─ Product/  Index, Create, Edit, Delete, _ProductForm ← PartialView
│
└─ wwwroot/
   ├─ css/site.css                 Tüm tasarım
   └─ js/site.js                   Silme onayı, mutfak otomatik yenileme
```

---

## 4b. Ürün görselleri nasıl çalışıyor

Ürün kartlarında iki katman var:

1. **Alt katman — çizim.** `wwwroot/img/products/` altındaki 24 SVG'den biri. Hepsi bu
   proje için elle çizildi; tema renkleriyle uyumlu, internet gerektirmiyor, sunumda
   bağlantı kopsa bile görünür. Hangi ürüne hangi çizimin geleceği `Product.Illustration`
   alanında tutuluyor.
2. **Üst katman — fotoğraf (opsiyonel).** `Product.ImageUrl` doluysa çizimin üstüne gerçek
   fotoğraf biner. Bağlantı kırıksa `onerror` ile kendini kaldırır ve alttaki çizim görünür.
   Yani fotoğraf eklemek görseli bozma riski taşımıyor.

**Gerçek fotoğraf eklemek:** Ürün Yönetimi → Düzenle → *Fotoğraf Bağlantısı* alanına bir
resim adresi yapıştırın (tarayıcıda resme sağ tık → "Resim adresini kopyala"). Kaydedince
kartta fotoğraf görünür. Seed verisinde bu alan boş bırakıldı; kırık bağlantıların sunum
sırasında boş kutulara dönüşmesindense herkeste çalışan çizimler tercih edildi.

**Yeni ürün eklerken** çizim açılır listeden seçilir, yanındaki küçük önizleme anında
değişir (`site.js`). Liste `Models/ProductIllustrations.cs` içinde sabit tutuluyor —
çizim adı URL'e girdiği için serbest metin kabul edilmiyor (path traversal koruması).
