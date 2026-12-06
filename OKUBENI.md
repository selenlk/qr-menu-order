# Kahve Durağı — QR Kodlu Sipariş Sistemi

İleri Web dersi dönem projesi · ASP.NET Core MVC (.NET 8) + Entity Framework Core + SQL Server LocalDB

---

## 1. Nasıl çalıştırılır

1. `KahveDuragi.sln` dosyasını **Visual Studio 2022** ile açın.
2. Çözüm üzerine sağ tık → **Restore NuGet Packages**.
3. **F5** (veya Ctrl+F5).

Hepsi bu. Veritabanı ilk çalıştırmada otomatik oluşturulur ve örnek menü, masalar ve
birkaç örnek sipariş yüklenir. Hiçbir sayfa boş gelmez.

### Hoca Code First migration isterse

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

---

## 2. Hocanın isterleri → projede nerede karşılanıyor

| İster | Nerede | Not |
|---|---|---|
| **En az 3 Controller** | `MenuController`, `CartController`, `OrderController`, `ProductController` | **4 controller** var |
| **Her controller'da en az 2 View** | Menu: Index, Detail, Hata (3) · Cart: Index, Checkout (2) · Order: Kitchen, Track (2) · Product: Index, Create, Edit, Delete (4) | Toplam **11 view** |
| **Responsive + CSS giydirilmiş tasarım** | `wwwroot/css/site.css` + `wwwroot/img/products/*.svg` | Elle yazılmış ~1350 satır CSS, Bootstrap kullanılmadı. 520px / 640px / 900px kırılma noktaları, yazdırma ve `prefers-reduced-motion` kuralları dahil. Ürün görselleri için 24 adet özel SVG çizim, menüde kapak (hero) alanı |
| **Razor ile dinamik değişen alan** | `Views/Menu/Index.cshtml` | Ürünler veritabanından çekilip `GroupBy` ile kategorilere ayrılıyor, `@foreach` ile çiziliyor. Arama/filtre sonucuna göre içerik değişiyor. Ayrıca `Views/Order/Kitchen.cshtml` canlı sipariş tablosu ve `Views/Product/Index.cshtml` ürün tablosu |
| **En az 1 mantıklı ViewComponent, farklı sayfalarda** | `CartSummaryViewComponent` → `_Layout.cshtml` içinde, yani **her sayfada**. `PopularProductsViewComponent` → `Menu/Index` ve `Cart/Index` sayfalarında | **2 ViewComponent**. İkisi de kendi verisini kendisi çekiyor (biri Session'dan, biri veritabanından) — ViewComponent kullanmanın asıl sebebi bu |
| **En az 1 PartialView, farklı sayfalarda** | `_ProductCard` → Menu/Index, Menu/Detail, PopularProducts bileşeni (3 yer). `_OrderStatusBadge` → Order/Kitchen, Order/Track (2 yer). `_ProductForm` → Product/Create, Product/Edit (2 yer) | **3 PartialView** |
| **Bir sayfada girilen veri başka sayfada görünsün** | Form: `Views/Cart/Checkout.cshtml` → Görünüm: `Views/Order/Kitchen.cshtml` ve `Views/Order/Track.cshtml` | Müşteri adı, telefon, masa, ödeme yöntemi ve sipariş notu formdan girilir; mutfak ekranında ve takip ekranında görünür |
| **Form elemanları HtmlHelpers ile** | `Checkout.cshtml`, `_ProductForm.cshtml`, `Menu/Detail.cshtml`, `Cart/Index.cshtml`, `Order/Kitchen.cshtml` | `Html.BeginForm`, `Html.LabelFor`, `Html.TextBoxFor`, `Html.TextAreaFor`, `Html.DropDownListFor`, `Html.RadioButtonFor`, `Html.CheckBoxFor`, `Html.Hidden`, `Html.ValidationMessageFor`, `Html.ValidationSummary`. **TagHelper (`asp-for`) hiçbir form alanında kullanılmadı** |
| **Ekleme** | `ProductController.Create` → `Views/Product/Create.cshtml` | `_db.Products.Add(...)` |
| **Güncelleme** | `ProductController.Edit` → `Views/Product/Edit.cshtml` | Ayrıca `ToggleAvailability` (tek tıkla satış durumu) ve `OrderController.UpdateStatus` (sipariş durumu) |
| **Silme** | `ProductController.Delete` → `Views/Product/Delete.cshtml` | Onay sayfası + JS onayı |
| **Canlı veritabanında değiştiğini gösterme** | Hepsi EF Core ile SQL Server'a yazıyor | Demo senaryosu aşağıda |

---

## 3. Sunum senaryosu (5–6 dakika)

Bu sırayla gösterin; her adım bir isteri karşılıyor.

1. **QR akışı** — Adres çubuğuna `/Menu/Index?masa=C2M5` yazın.
   Üst barda "📍 Masa 3" belirir. *(Session, ViewComponent)*

2. **Menü** — Kategori filtrelerine ve aramaya tıklayın; içeriğin Razor ile
   yeniden çizildiğini gösterin. Tarayıcıyı F12 ile telefon boyutuna küçültün —
   kartlar tek/iki kolona düşüyor. *(Razor dinamik alan, responsive)*

3. **Sepet** — İki üç ürün ekleyin. Üst bardaki sepet özetinin her sayfada
   güncellendiğini gösterin. *(ViewComponent, PartialView)*

4. **Sipariş formu** — `Siparişi Tamamla`. Adı boş bırakıp gönderin: doğrulama
   mesajları çıkar. Sonra doldurup onaylayın. *(HtmlHelpers, model validation)*

5. **Veri başka sayfada** — Sipariş takip ekranı açılır. Oradan `Mutfak Ekranı`na
   geçin: formda yazdığınız ad, masa ve **sipariş notu** orada görünüyor.
   *(Bir sayfadan girilen veri başka sayfada)*

6. **Durum güncelleme** — Mutfakta "Hazırlamaya başla" → "Hazır" deyin.
   Takip ekranını yenileyin, zaman çizgisi ilerledi. *(Güncelleme + canlı DB)*

7. **CRUD + canlı veritabanı** — `Ürün Yönetimi`:
   - Yeni ürün ekleyin → Menü sayfasını açın, ürün orada.
   - Fiyatını değiştirin → menüde değişti.
   - Silin → menüden kayboldu.
   - Yan ekranda **SQL Server Object Explorer** → `KahveDuragiDb` → `Products`
     tablosuna sağ tık → *View Data*. Satırın gerçekten eklendiğini/silindiğini gösterin.
     *(Ekleme, güncelleme, silme, canlı DB)*

---

## 4. Dosya haritası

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
   ├─ css/site.css                 Tüm tasarım (elle yazıldı)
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

---

## 5. Hocanın sorabileceği sorular ve cevapları

**"Neden ViewComponent kullandın, PartialView yetmez miydi?"**
PartialView kendi verisini çekemez; modeli çağıran sayfadan alır. Sepet özeti her
sayfada görünüyor ve verisini Session'dan kendisi alıyor — PartialView olsaydı her
controller'ın her action'ında sepet verisini ViewModel'e doldurmak gerekirdi.
"Çok Sipariş Edilenler" bileşeni de kendi veritabanı sorgusunu kendisi yapıyor.

**"Fiyatı istemciden mi alıyorsun?"**
Hayır. `CartController.Checkout` POST metodunda sepetteki ürün id'leri alınıp fiyatlar
veritabanından tekrar okunur ve toplam sunucuda hesaplanır. Aksi halde tarayıcıdan
fiyat değiştirip 1 TL'ye sipariş geçmek mümkün olurdu.

**"Ürünü silersen eski siparişler ne olur?"**
`OrderItem` içinde ürünün adı ve o günkü fiyatı kopyalanarak (snapshot) tutuluyor.
Ürün silinince `ProductId` null olur ama sipariş geçmişi okunabilir kalır ve toplam bozulmaz.

**"Sepeti neden veritabanına yazmıyorsun?"**
Müşteri giriş yapmıyor; kimliği QR'dan gelen masa kodu. Onaylanmamış sepeti kalıcı
tutmanın faydası yok, Session yeterli. Sipariş onaylanınca kalıcı hale geliyor.

**"Görseller hazır mı, internetten mi geliyor?"**
Hepsi projenin içinde, `wwwroot/img/products/` altındaki SVG dosyaları. Bu proje için
çizildiler, dışarıdan indirilmiyor ve internet bağlantısı gerektirmiyorlar. İsteyen
işletme panelinden gerçek fotoğraf bağlantısı girebilir; fotoğraf yüklenemezse otomatik
olarak çizime dönülüyor.

**"Masa kodları neden 1, 2, 3 değil?"**
Sıralı olsa herkes `?masa=5` yazıp başka masanın adına sipariş geçebilirdi.
Kodlar rastgele (`A4F2`, `C2M5`) ve veritabanında tekil (unique index).

---

## 6. Bilinen eksikler / sonraki haftalar

Hocanın bu hafta istediği her şey var. Ders ilerledikçe eklenecekler:

- **Admin girişi (Identity)** — şu an `Ürün Yönetimi` ve `Mutfak Ekranı` herkese açık.
  İsterlere giriş/yetkilendirme gelince `[Authorize]` eklenecek.
- **Online ödeme** — şu an "online kart" seçilince sipariş "Ödendi" varsayılıyor.
  Gerçek entegrasyon için iyzico sandbox veya Stripe test mode + webhook doğrulaması.
- **İstemci tarafı doğrulama** — şu an doğrulama sunucu tarafında çalışıyor (sayfa
  yenilenip hata mesajları görünüyor). jQuery unobtrusive validation eklenirse
  mesajlar sayfa yenilenmeden çıkar.
- **Ürün opsiyonları** — boy (küçük/orta/büyük), süt tipi, ekstra shot gibi fiyata
  etki eden seçenekler. Veri modeli bunu kaldıracak şekilde kurulmadı; eklenirse
  `OptionGroup` ve `Option` tabloları gerekir.
- **QR kod üretme sayfası** — masa başına indirilebilir QR görseli (`QRCoder` paketi).
- **SignalR** — mutfak ekranı şu an 10 saniyede bir yenileniyor; SignalR ile anında
  güncellenebilir.

---

## 7. İki kişilik iş bölümü önerisi

| Kişi A — müşteri tarafı | Kişi B — işletme tarafı |
|---|---|
| `MenuController` + Menu view'leri | `ProductController` + Product view'leri (CRUD) |
| `CartController` + Cart view'leri | `OrderController` + Kitchen/Track view'leri |
| `_ProductCard` partial | `_ProductForm` partial, `_OrderStatusBadge` partial |
| `CartSummaryViewComponent` | `PopularProductsViewComponent` |
| Müşteri tarafı CSS | Panel/tablo CSS'i |

Ortak: `Models/`, `Data/`, `_Layout.cshtml`, tema renkleri. Bunları birlikte oturup
bir seferde yazın; ayrı yazarsanız çakışır.

Sunumda hoca ikinize de soru sorar — birbirinizin kodunu okuyun.
