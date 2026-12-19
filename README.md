<div align="center">

# 🏋️ Supplement Otomasyonu

### C# Windows Forms & Microsoft SQL Server ile Mağaza Yönetim Sistemi

**Ürün, stok, müşteri, personel, tedarik, kampanya ve sipariş süreçleri için ilişkisel veritabanı destekli masaüstü otomasyon projesi.**

![Platform](https://img.shields.io/badge/Platform-Windows-0078D6?style=for-the-badge&logo=windows&logoColor=white)
![C%23](https://img.shields.io/badge/Language-C%23-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Windows Forms](https://img.shields.io/badge/UI-Windows%20Forms-5C2D91?style=for-the-badge)
![SQL Server](https://img.shields.io/badge/Database-MS%20SQL%20Server-CC2927?style=for-the-badge)
![Architecture](https://img.shields.io/badge/Database-3NF%20Design-16803C?style=for-the-badge)

[Özellikler](#-öne-çıkan-özellikler) • [Veritabanı](#-veritabanı-mimarisi) • [ER Diyagramı](#-veritabanı-ilişki-diyagramı) • [Kurulum](#-kurulum-ve-çalıştırma) • [Güvenlik](#-güvenlik-ve-üretim-ortamı-notları)

</div>

---

## 📌 Proje Hakkında

**Supplement Otomasyonu**, sporcu gıdaları satışı yapan bir mağazanın günlük operasyonlarını tek bir uygulamada yönetmek amacıyla C# Windows Forms (.NET Framework) ve Microsoft SQL Server teknolojileri kullanılarak geliştirilmiştir.

Sistem; ürün kataloğu, kategori ve marka tanımları, stok hareketleri, son kullanma tarihi bazlı parti bilgileri, müşteri kayıtları, personel, indirim kampanyaları ve sipariş akışlarını ortak bir ilişkisel veri modeli üzerinden bir araya getirir.

> **Projenin odağı:** Tekrarlı verileri azaltmayı hedefleyen 3NF temelli bir tasarım, yabancı anahtarlarla ilişki bütünlüğü ve SQL Server tarafında iş kurallarını destekleyen veritabanı nesneleri.

## ✨ Öne Çıkan Özellikler

| Modül | Kapsam |
|:--|:--|
| 🧃 **Ürün yönetimi** | Barkod, ürün adı, aroma, gramaj, alış/satış fiyatı, stok ve kritik stok eşiği |
| 🗂️ **Katalog yönetimi** | Ana kategori, alt kategori ve marka ilişkileri |
| 👥 **Müşteri yönetimi** | Bireysel/kurumsal kayıtlar, iletişim ve adres bilgileri, sadakat puanı (`Points`) |
| 🧑‍💼 **Personel yönetimi** | Personel kayıtları, kullanıcı adı ve rol bilgileri |
| 🛒 **Sipariş yönetimi** | Sipariş üst bilgileri, ürün kalemleri, miktar ve tutar kayıtları |
| 🎟️ **Kampanya yönetimi** | Kupon kodu, indirim oranı ve bitiş tarihi |
| 🚚 **Tedarik ve lot takibi** | Tedarikçi, parti (`BatchNo`), son kullanma tarihi ve parti miktarı |
| 📦 **Stok hareketleri** | Giriş/çıkış türü, miktar, tarih ve açıklama kayıtları |
| 📊 **Raporlama altyapısı** | Detaylı ürün/sipariş view'ları ve özel rapor stored procedure'leri |
| 🛡️ **Veri kontrolleri** | Foreign key ilişkileri, silme iş kuralı ve WinForms giriş/hata kontrolleri |

## 🧰 Teknoloji Yığını

| Katman | Teknoloji |
|:--|:--|
| Masaüstü arayüz | C# Windows Forms |
| Uygulama çatısı | .NET Framework |
| Veritabanı | Microsoft SQL Server |
| Veritabanı yönetimi | SQL Server Management Studio (SSMS) |
| Geliştirme ortamı | Visual Studio |
| SQL bileşenleri | Table, View, Index, Trigger, Stored Procedure |

## 🏗️ Genel Sistem Akışı

```mermaid
flowchart LR
    UI["🖥️ Windows Forms Arayüzü"] --> APP["⚙️ C# Uygulama İşlemleri"]
    APP --> DB[("🗄️ SQL Server\nsupplement")]
    DB --> MASTER["Ürün • Kategori • Marka\nMüşteri • Personel"]
    DB --> SALES["Sipariş • Sipariş Detayı\nKampanya"]
    DB --> STOCK["Tedarikçi • Ürün Partisi\nStok Hareketleri"]
    DB --> SQL["View • Index\nTrigger • Stored Procedure"]

    classDef client fill:#e9f3ff,stroke:#2675be,color:#123456;
    classDef data fill:#e8f7ed,stroke:#3d9460,color:#173a25;
    class UI,APP client;
    class DB,MASTER,SALES,STOCK,SQL data;
```

## 🗄️ Veritabanı Mimarisi

Veritabanı adı: **`supplement`**. Tasarım **12 ilişkisel tablodan** oluşur. Veri tekrarını azaltmak ve kayıtlar arası tutarlılığı desteklemek amacıyla **3. Normal Form (3NF)** yaklaşımı esas alınmıştır.

### 1. Ürün, kategori ve marka

| Tablo | Açıklama |
|:--|:--|
| `Table_Category` | Ana kategoriler: Protein Tozu, Performans & Güç, Amino Asit, Vitamin & Sağlık |
| `Table_SubCategory` | Ana kategoriye bağlı alt kategoriler: Whey Protein, İzole Protein, Kreatin, Pre-Workout vb. |
| `Table_Brand` | Marka adı ve menşei ülke: Hardline, BigJoy, Optimum Nutrition, HIQ, Proteinocean vb. |
| `Table_Product` | Barkod, ad, aroma, gramaj, alış/satış fiyatı, stok ve kritik stok eşiği |

### 2. Müşteri, personel ve satış

| Tablo | Açıklama |
|:--|:--|
| `Table_Customer` | Müşteri tipi, kimlik/iletişim ve adres alanları, sadakat puanı |
| `Table_Employee` | Kullanıcı adı, şifre alanı, tam ad ve rol |
| `Table_Campaign` | Kupon kodu, yüzde indirim oranı, son geçerlilik tarihi |
| `Table_Orders` | Müşteri, personel, kampanya, satış/ödeme tipi, durum, tarih ve toplam tutar |
| `Table_OrderDetail` | Siparişin her ürün satırı, adet, birim satış fiyatı ve ara toplam |

### 3. Tedarik ve stok

| Tablo | Açıklama |
|:--|:--|
| `Table_Supplier` | Tedarikçi adı, telefon ve şehir |
| `Table_ProductBatch` | Ürün, tedarikçi, parti numarası, son kullanma tarihi ve miktar |
| `Table_StockMovement` | Ürün bazında hareket tipi, miktar, tarih ve not |

### 🔗 Veritabanı İlişki Diyagramı

Aşağıdaki Mermaid ER diyagramında `PK` birincil anahtarı, `FK` yabancı anahtarı temsil eder. Bire-çok ilişkiler `||--o{` ile gösterilir.

```mermaid
erDiagram
    Table_Category ||--o{ Table_SubCategory : CategoryID
    Table_SubCategory ||--o{ Table_Product : SubCategoryID
    Table_Brand ||--o{ Table_Product : BrandID
    Table_Customer ||--o{ Table_Orders : CustomerID
    Table_Employee ||--o{ Table_Orders : EmployeeID
    Table_Campaign ||--o{ Table_Orders : CampaignID
    Table_Orders ||--o{ Table_OrderDetail : OrderID
    Table_Product ||--o{ Table_OrderDetail : ProductID
    Table_Product ||--o{ Table_ProductBatch : ProductID
    Table_Supplier ||--o{ Table_ProductBatch : SupplierID
    Table_Product ||--o{ Table_StockMovement : ProductID

    Table_Category {
        int CategoryID PK
        varchar CategoryName
    }
    Table_SubCategory {
        int SubCategoryID PK
        int CategoryID FK
        varchar SubCategoryName
    }
    Table_Brand {
        int BrandID PK
        varchar BrandName
        varchar Country
    }
    Table_Product {
        int ProductID PK
        int SubCategoryID FK
        int BrandID FK
        varchar Barcode
        varchar ProductName
        varchar Flavor
        int WeightGram
        decimal BuyPrice
        decimal SellPrice
        int Stock
        int CriticalStock
    }
    Table_Customer {
        int CustomerID PK
        varchar CustomerType
        varchar FirstName
        varchar LastName
        varchar Phone
        varchar City
        varchar Address
        int Points
        varchar Gender
    }
    Table_Employee {
        int EmployeeID PK
        varchar FullName
        varchar Role
        varchar Username
        varchar Password
    }
    Table_Campaign {
        int CampaignID PK
        varchar CouponCode
        int DiscountRate
        date EndDate
    }
    Table_Orders {
        int OrderID PK
        int CustomerID FK
        int EmployeeID FK
        int CampaignID FK
        varchar SalesType
        varchar PaymentType
        varchar OrderStatus
        datetime OrderDate
        decimal TotalPrice
    }
    Table_OrderDetail {
        int DetailID PK
        int OrderID FK
        int ProductID FK
        int Quantity
        decimal UnitPrice
        decimal SubTotal
    }
    Table_Supplier {
        int SupplierID PK
        varchar SupplierName
        varchar Phone
        varchar City
    }
    Table_ProductBatch {
        int BatchID PK
        int ProductID FK
        int SupplierID FK
        varchar BatchNo
        date ExpirationDate
        int Quantity
    }
    Table_StockMovement {
        int MovementID PK
        int ProductID FK
        varchar MovementType
        int Quantity
        datetime MovementDate
        varchar Note
    }
```

### 🧩 Veritabanı Nesneleri

#### View'lar (2)

| View | Kullanım amacı |
|:--|:--|
| `vw_UrunListesiDetayli` | Ürün bilgilerini ilişkili ayrıntılarla listeleme |
| `vw_SiparisOzetListesi` | Sipariş kayıtlarını özet olarak listeleme |

#### Index'ler (3)

| Index | Hedef tablo / sütun |
|:--|:--|
| `IX_Table_Customer_Phone` | `Table_Customer.Phone` |
| `IX_Table_Product_ProductName` | `Table_Product.ProductName` |
| `IX_Table_Supplier_SupplierName` | `Table_Supplier.SupplierName` |

#### Trigger'lar (2)

**`trg_Product_Log`** (`AFTER INSERT, UPDATE`)
- Yeni ürün ekleme ve stok güncelleme olaylarında `Table_StockMovement` tablosuna otomatik hareket kaydı oluşturmak için tanımlanmıştır.

**`trg_Customer_InsteadOfDelete`** (`INSTEAD OF DELETE`)
- Sipariş kaydı bulunan bir müşterinin silinmesini engeller.
- Kural ihlalinde `RAISERROR` aracılığıyla uyarı üretir.

#### Stored Procedure'ler

| Grup | Nesneler / işlevler |
|:--|:--|
| CRUD | `sp_new_*` isim grubundaki kayıt işlemleri |
| Giriş doğrulama | `sp_new_Employee_Login` |
| Açılır liste verileri | `sp_new_Combo_*` isim grubundaki prosedürler |
| En çok satan ürün | `sp_Ozel_EnCokSatanUrun` |
| En çok satın alan müşteri | `sp_Ozel_EnCokSatinAlanMusteri` |
| En pahalı ürün | `sp_Ozel_EnPahaliUrun` |

> SQL nesnelerinin kesin parametreleri, iş mantığı ve veri türleri için **`SupplementDB.sql`** dosyasını esas alın.

## 🔄 Örnek İş Süreçleri

### 🛒 Sipariş kayıt modeli

1. Siparişin müşteri, personel, tarih, satış/ödeme türü ve durum bilgileri `Table_Orders` içinde tutulur.
2. Siparişe dahil ürünler, miktarlar, birim fiyatlar ve ara toplamlar `Table_OrderDetail` satırlarında tutulur.
3. Uygulanmışsa kampanya bilgisi `CampaignID` aracılığıyla siparişle ilişkilendirilir.
4. Ürün stok hareketleri `Table_StockMovement` ile izlenebilir.

### 📦 Lot ve son kullanma tarihi takibi

1. Ürünün tedarikçiye bağlı partisi `Table_ProductBatch` içinde tanımlanır.
2. `BatchNo` ile parti numarası, `ExpirationDate` ile son kullanma tarihi saklanır.
3. Parti miktarı (`Quantity`) ürünün genel stok (`Stock`) bilgisinden ayrı bir alanda yönetilir.

> **Not:** Bu akışlar veri modelini açıklar. Otomatik stok düşme, parti bazlı satış tahsisi veya son kullanma tarihi uyarısı gibi davranışlar, yalnızca uygulama/SQL kodu incelenerek doğrulanabilir.

## 🖥️ Windows Forms Uygulaması

Uygulamada **müşteri, ürün ve sipariş yönetimi formları** bulunmaktadır. Form işlemlerinde geçersiz değerler ve eksik seçimlere karşı kontroller öngörülmüştür:

- `DataGridView` içindeki boş yeni satırlar için `IsNewRow` kontrolü
- Veritabanından dönen boş alanlar için `DBNull` kontrolü
- Eksik seçimler ve hatalı girişlere yönelik doğrulama
- Beklenmeyen hata durumları için `try-catch` blokları

## 📁 Klasör Yapısı

```text
SupplementOtomasyonu/
├── supplement/          # C# kaynak kodları, formlar, App.config ve .csproj
├── supplement.slnx      # Visual Studio çözüm dosyası
├── SupplementDB.sql     # Şema, SQL nesneleri ve örnek test verileri
└── README.md            # Proje dokümantasyonu
```

## 🚀 Kurulum ve Çalıştırma

### Gereksinimler

- Windows işletim sistemi
- Projede hedeflenen .NET Framework sürümünü destekleyen Visual Studio
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)
- SQL Server veritabanı oluşturma yetkisi

> **Sürüm notu:** Kesin .NET Framework hedefi ve proje bağımlılıkları için `supplement/supplement.csproj` dosyasını kontrol edin.

### 1. Veritabanını oluşturun

1. SSMS ile SQL Server örneğinize bağlanın.
2. `SupplementDB.sql` dosyasını açın.
3. Sorgu bağlamında **`master`** veritabanını seçin.
4. Betiği **F5 / Execute** ile çalıştırın.
5. Oluşan **`supplement`** veritabanını ve tabloları Object Explorer'dan kontrol edin.

> ⚠️ Betiği mevcut veriler içeren bir sunucuda çalıştırmadan önce içeriğini okuyun ve yedek alın. Özellikle veritabanı oluşturma/silme komutlarını kontrol edin.

### 2. SQL Server bağlantısını ayarlayın

1. Visual Studio'da `supplement.slnx` çözümünü açın.
2. `supplement/App.config` dosyasını bulun.
3. Bağlantı tanımındaki `Data Source` alanını kendi SQL Server örneğinize göre güncelleyin.

Örnek sunucu adresleri:

```text
Data Source=.
Data Source=localhost
Data Source=.\SQLEXPRESS
```

**Önemli:** Yukarıdaki değerler yalnızca `Data Source` örnekleridir; mevcut bağlantı dizesindeki veritabanı adı ve kimlik doğrulama ayarlarını ortamınıza göre koruyun/düzenleyin.

### 3. Uygulamayı başlatın

1. Visual Studio içinde çözümün ve proje referanslarının doğru yüklendiğini kontrol edin.
2. Başlangıç projesi olarak Windows Forms projesini seçin.
3. **F5** ile derleyip çalıştırın.
4. Giriş ekranından test hesabıyla oturum açın.

`bin` ve `obj` klasörleri derleme sırasında yeniden oluşturulabilir.

### 🔑 Varsayılan Test Hesabı

| Alan | Değer |
|:--|:--|
| Kullanıcı adı | `admin` |
| Şifre | `admin` |

> 🚨 **Yalnızca yerel geliştirme/test amaçlıdır.** Bu bilgilerle erişilebilen bir uygulamayı gerçek müşteri veya ticari verilerle kullanmayın. Dağıtımdan önce varsayılan hesabı devre dışı bırakın ya da kimlik bilgilerini değiştirin.

## 🧪 İlk Çalıştırma Kontrol Listesi

- [ ] SQL betiği hatasız çalıştırıldı.
- [ ] `supplement` veritabanı oluşturuldu.
- [ ] 12 ilişkisel tablo kontrol edildi.
- [ ] View, index, trigger ve stored procedure nesneleri kontrol edildi.
- [ ] `App.config` bağlantısı yerel SQL Server örneğine göre düzenlendi.
- [ ] Windows Forms projesi derlendi ve başlatıldı.
- [ ] Test hesabıyla oturum açıldı.
- [ ] Ürün, müşteri ve sipariş formları örnek verilerle kontrol edildi.

## 🔒 Güvenlik ve Üretim Ortamı Notları

Mevcut tasarımda `Table_Employee.Password` adlı bir alan ve örnek `admin/admin` hesabı bulunmaktadır. **Bu durum şifrelerin güvenli biçimde saklandığını veya üretim ortamı için uygun bir kimlik doğrulama yapısının mevcut olduğunu göstermez.**

Üretim kullanımı öncesinde önerilen iyileştirmeler:

- **Şifre güvenliği:** Düz metin şifre saklamak yerine salt içeren, güvenli bir parola hash algoritması kullanın.
- **Yetkilendirme:** Rol bazlı erişim kontrollerini yalnızca arayüzde değil, veri erişim katmanında da uygulayın.
- **SQL güvenliği:** Parametreli sorgular ve asgari yetkili veritabanı hesapları kullanın.
- **Veri bütünlüğü:** Sipariş ve stok güncellemelerini uygun transaction yapısıyla yönetin; trigger kaynaklı mükerrer stok hareketlerini test edin.
- **İş kuralları:** Negatif stok, son kullanma tarihi geçmiş parti ve geçersiz indirim koşullarını doğrulayın.
- **Kişisel veriler:** Müşteri iletişim ve adres bilgileri için uygun erişim, saklama ve silme süreçleri tasarlayın.
- **Operasyon:** Yedekleme, geri yükleme ve hata günlüğü süreçleri oluşturun.

> Bu maddeler, proje kapsamında tamamlandığı iddia edilen özellikler değil, **canlı kullanıma geçiş öncesi önerilerdir**.

## 🧭 Geliştirme Fikirleri

- Kritik stok seviyesine göre uyarı paneli
- Son kullanma tarihi yaklaşan partiler için filtre ve bildirimler
- Fiş/fatura çıktısı ve dışa aktarma
- Tarih aralığına göre satış istatistikleri
- Kullanıcı rolüne göre ekran ve işlem yetkileri
- Otomatik veritabanı yedekleme

## 📝 Kapsam ve Dokümantasyon Notu

Bu README, proje için sağlanan teknik tanım temel alınarak hazırlanmıştır. Gerçek kaynak kodu ve `SupplementDB.sql` dosyası ayrıca incelenmediğinden ekran görüntüsü, kesin sürüm numarası, SQL prosedür imzaları veya doğrulanmamış otomasyon davranışları eklenmemiştir.

---

<div align="center">

**Supplement Otomasyonu** · C# Windows Forms · SQL Server

*İlişkisel veri modeliyle desteklenen mağaza yönetimi projesi*

</div>
