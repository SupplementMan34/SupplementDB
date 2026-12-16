# Supplement Otomasyonu & İlişkisel Veritabanı Sistemi

C# Windows Forms (.NET Framework) ve Microsoft SQL Server kullanılarak geliştirilmiş; bir sporcu gıdaları (supplement) mağazasının stok, ürün, müşteri, personel, kampanya ve sipariş süreçlerini uçtan uca yöneten kurumsal otomasyon projesi ve veritabanı altyapısıdır.

---

## Proje Mimarisi ve Veritabanı Yapısı

Veritabanı (**`supplement`**), veri bütünlüğünü korumak ve tekrarları önlemek amacıyla **3. Normal Form (3NF)** standartlarına uygun olarak **12 ilişkisel tablo** üzerine inşa edilmiştir:

### 1. Ürün ve Kategori Yönetimi
* **`Table_Category`**: Ana ürün kategorilerini tutar *(Protein Tozu, Performans & Güç, Amino Asit, Vitamin & Sağlık)*.
* **`Table_SubCategory`**: Ana kategorilere bağlı alt kırılımları yönetir *(Whey Protein, İzole Protein, Kreatin, Pre-Workout vb.)*.
* **`Table_Brand`**: Marka adı ve menşei ülke bilgilerini barındırır *(Hardline, BigJoy, Optimum Nutrition, HIQ, Proteinocean)*.
* **`Table_Product`**: Barkod, ürün adı, aroma, gramaj, alış/satış fiyatı, mevcut stok ve kritik stok eşiği bilgilerini saklar.

### 2. Satış, Sipariş ve Kampanya İşlemleri
* **`Table_Customer`**: Bireysel veya kurumsal müşteri kayıtlarını, iletişim/adres bilgilerini ve sadakat puanlarını (`Points`) tutar.
* **`Table_Employee`**: Sisteme giriş yetkisi olan personel kayıtlarını ve rol (`Admin` vb.) bilgilerini barındırır.
* **`Table_Campaign`**: Aktif indirim kuponlarını, indirim oranlarını (`%`) ve son geçerlilik tarihlerini yönetir.
* **`Table_Orders`**: Sipariş üst bilgilerini (müşteri, işlemi yapan personel, uygulanan kampanya, satış/ödeme tipi, sipariş durumu, tarih ve indirimli toplam tutar) saklar.
* **`Table_OrderDetail`**: Her siparişin satır bazlı ürün kalemlerini, adetlerini, birim satış fiyatlarını ve ara toplamlarını tutar.

### 3. Tedarik, Parti (Lot) ve Stok Hareket Takibi
* **`Table_Supplier`**: Tedarikçi firma bilgilerini barındırır.
* **`Table_ProductBatch`**: Ürünlerin tedarikçi bazlı parti numaralarını (`BatchNo`) ve Son Kullanma Tarihi (`ExpirationDate`) takibini sağlar.
* **`Table_StockMovement`**: Depoya giren ve satışla çıkan her ürünün hareket tipini, miktarını, tarihini ve açıklama notunu loglar.

---

## Öne Çıkan Teknik Özellikler

* **Otomatik Stok ve İndirim Senkronizasyonu:** `sp_new_insert_Table_OrderDetail` prosedürü çalıştırıldığında;
  1. Ürünün güncel satış fiyatı üzerinden satır ara toplamı (`SubTotal`) hesaplanır.
  2. İlgili ürünün stoğu (`Table_Product.Stock`) satılan adet kadar otomatik düşürülür.
  3. `Table_StockMovement` tablosuna sipariş numarasıyla birlikte otomatik stok çıkış kaydı eklenir.
  4. Siparişe bağlı kampanyanın indirim oranı (`DiscountRate`) çekilerek siparişin genel toplam tutarı (`TotalPrice`) otomatik güncellenir.
* **Hazır Görünümler (Views):**
  * `vw_UrunListesiDetayli`: Ürünleri alt kategori ve marka isimleriyle birleştirerek (`LEFT JOIN`) okunabilir tek bir tabloda sunar.
  * `vw_SiparisOzetListesi`: Sipariş kayıtlarını müşteri adı, personel adı ve kampanya koduyla birleştirerek raporlamaya hazır hale getirir.
* **Yönetici Analiz Raporları (Stored Procedures):**
  * `sp_Ozel_EnCokSatanUrun`: Satış adedine göre en popüler ürünü getirir.
  * `sp_Ozel_EnCokSatinAlanMusteri`: En yüksek adet ve harcama yapan müşteriyi analiz eder.
  * `sp_Ozel_EnPahaliUrun`: Katalogdaki en yüksek fiyatlı ürünü ve mevcut stoğunu listeler.
* **Performans İndeksleri:** Sık sorgulanan müşteri telefon numarası (`IX_Table_Customer_Phone`) ve ürün adı (`IX_Table_Product_ProductName`) alanları üzerinde Non-Clustered Index tanımlanmıştır.

---

## Kurulum Adımları

Betik tüm MS SQL Server sürümleriyle (2014, 2016, 2017, 2019, 2022) tam uyumludur ve varsa eski kurulumu otomatik temizleyerek sıfırdan kurulum yapar.

1. Bu depodaki **`SupplementDB.sql`** dosyasına tıklayın ve sağ üstteki **Download raw file** simgesine basarak bilgisayarınıza indirin.
2. **SQL Server Management Studio (SSMS)** programını açın ve yerel sunucunuza bağlanın.
3. İndirdiğiniz `SupplementDB.sql` dosyasını SSMS içine sürükleyin (veya `File -> Open -> File` menüsünden açın).
4. Herhangi bir satırı seçmeden doğrudan **`F5`** tuşuna (veya üst menüdeki **Execute** butonuna) basın.
5. Alt kısımda **`Commands completed successfully`** mesajını gördüğünüzde **`supplement`** veritabanı tüm tabloları, başlangıç verileri, view'ları ve stored procedure'leriyle kullanıma hazırdır.

---

## C# Bağlantı Yapılandırması (App.config / ConnectionString)

C# Windows Forms projesini kendi bilgisayarınızda çalıştırırken bağlantı dizesindeki (`ConnectionString`) `Data Source` alanını kendi SQL Server sunucu adınıza göre güncellemeniz yeterlidir:

```xml
Data Source=.;Initial Catalog=supplement;Integrated Security=True
