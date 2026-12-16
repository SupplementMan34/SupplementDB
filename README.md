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

## Veritabanı İlişki Diyagramı (ER Diagram)

```mermaid
erDiagram
    Table_Category ||--o{ Table_SubCategory : "CategoryID"
    Table_SubCategory ||--o{ Table_Product : "SubCategoryID"
    Table_Brand ||--o{ Table_Product : "BrandID"
    Table_Customer ||--o{ Table_Orders : "CustomerID"
    Table_Employee ||--o{ Table_Orders : "EmployeeID"
    Table_Campaign ||--o{ Table_Orders : "CampaignID"
    Table_Orders ||--o{ Table_OrderDetail : "OrderID"
    Table_Product ||--o{ Table_OrderDetail : "ProductID"
    Table_Product ||--o{ Table_ProductBatch : "ProductID"
    Table_Supplier ||--o{ Table_ProductBatch : "SupplierID"
    Table_Product ||--o{ Table_StockMovement : "ProductID"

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
