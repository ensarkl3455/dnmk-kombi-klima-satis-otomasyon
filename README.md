# DNMK Kombi & Klima — E-Ticaret Satış Otomasyonu (Masaüstü Uygulaması)

![Platform](https://img.shields.io/badge/Platform-Windows%20Forms%20(.NET%20Framework%204.8)-0284c7?style=for-the-badge)
![Database](https://img.shields.io/badge/Database-Microsoft%20SQL%20Server%20(MSSQL)-dc2626?style=for-the-badge)
![CRUD](https://img.shields.io/badge/CRUD-100%25%20Stored%20Procedure%20(76)-16a34a?style=for-the-badge)
![Normalizasyon](https://img.shields.io/badge/Normalizasyon-3NF%20%2B%2018%20Foreign%20Key-7c3aed?style=for-the-badge)
![Durum](https://img.shields.io/badge/Aşama-5%2F5%20Tamamlandı-16a34a?style=for-the-badge)

**DNMK Kombi & Klima** yedek parça satış, stok, iade ve bayi yönetimi için geliştirilmiş **MSSQL + C# .NET Framework 4.8 Windows Forms** masaüstü satış otomasyonudur.

---

## Uygulama Ekran Görüntüleri

| Kurumsal Giriş Paneli | Müşteri / Bayi Mağaza Portalı |
|---|---|
| ![Giriş Ekranı](docs/01_giris_ekrani.png) | ![Müşteri Mağazası](docs/02_musteri_magaza.png) |

| Yönetici Gösterge Paneli | Analitik Raporlar & Excel Dışa Aktarma |
|---|---|
| ![Yönetici Paneli](docs/03_yonetici_paneli.png) | ![Raporlar ve Analizler](docs/04_raporlar.png) |

---

## Proje Aşamaları

- [x] **Veritabanı Tasarımı (3NF):** `eticaretsql_vtys` veritabanı altında 15 adet birbirine %100 Foreign Key ile bağlı ilişkisel tablo oluşturuldu (`sql/01_VeritabaniVeTablolar.sql`).
- [x] **Gerçek Veri ve Görsel Aktarımı:** 54 kategori (görselleriyle), 46 marka (logolarıyla), 22 yedek parça ürünü (fotoğraflarıyla), kurumsal müşteriler, tedarikçiler, siparişler, satışlar, iskontolar ve PDF katalog aktarıldı (`sql/02_VeriAktarimiVeSeed.sql`).
- [x] **İndeksler ve Trigger'lar:** 6 tabloda 9 adet Primary Key harici Non-Clustered arama indeksi; 3 tabloda toplam 9 adet `AFTER INSERT / UPDATE / DELETE` ve `INSTEAD OF DELETE` (Soft Delete) trigger'ı kuruldu (`sql/03_IndexlerVeTriggerlar.sql`).
- [x] **Stored Procedure Katmanı:** Tüm 15 tablonun CRUD, kimlik doğrulama, Ana Yönetici güvenliği, sepet, iskonto, ödeme, iade, hesap dondurma/geri getirme, log ve dashboard işlemleri dahil 66 Stored Procedure yazıldı (`sql/04_StoredProcedures.sql`).
- [x] **Özel Analitik Sorgular:** En pahalı/en ucuz ürün, en çok ürün satın alan müşteri, kategori/marka/tedarikçi analizleri, kritik stok ve hiç sipariş vermemiş bayiler dahil 10 özel rapor prosedürü oluşturuldu (`sql/05_OzelSorgular.sql`).
- [x] **Doğrulama Testleri:** Yetim tablo kontrolü, `INSTEAD OF DELETE` ve stok düşme/iade trigger testleri doğrulandı (`sql/06_DogrulamaTestleri.sql`).
- [x] **Modern Masaüstü Uygulaması (`DnmkSatisOtomasyon`):** High-DPI modern arayüz, Müşteri/Yönetici giriş ve bayi kayıt paneli, resimli ürün/kategori/marka kartları, sepet & ödeme, iade sistemi, hesap ayarları, kombi arıza kodu teşhis, PDF katalog, Excel (`.csv`) rapor dışa aktarma ve tam kapsamlı yönetici paneli geliştirildi.

---

## Veritabanı İlişki Diyagramı (15 Tablo, 18 Foreign Key, 0 Bağlantısız Tablo)

```mermaid
erDiagram
    Kategoriler ||--o{ Urunler : "KategoriId"
    Kategoriler ||--o{ KullaniciKategoriIskonto : "KategoriId"
    Markalar ||--o{ Urunler : "MarkaId"
    Tedarikciler ||--o{ Urunler : "TedarikciId"
    Urunler ||--o{ Sepet : "UrunId"
    Urunler ||--o{ SiparisDetay : "UrunId"
    Urunler ||--o{ KullaniciUrunIskonto : "UrunId"
    Urunler ||--o{ StokHareketLog : "UrunId"
    Musteriler ||--o{ Sepet : "MusteriId"
    Musteriler ||--o{ Siparisler : "MusteriId"
    Musteriler ||--o{ Satislar : "MusteriId"
    Musteriler ||--o{ KullaniciKategoriIskonto : "MusteriId"
    Musteriler ||--o{ KullaniciUrunIskonto : "MusteriId"
    Musteriler ||--o{ OneriSikayet : "MusteriId"
    Musteriler ||--o{ GirisLoglari : "MusteriId"
    Siparisler ||--o{ SiparisDetay : "SiparisId"
    Siparisler ||--o{ Satislar : "SiparisId"
    Siparisler ||--o{ SanalPosLog : "SiparisId"
```

---

## Veritabanı Nesne Özeti (`eticaretsql_vtys`)

| Nesne Türü | Adet | Detay |
|---|---:|---|
| **Tablo (3NF)** | 15 | `Kategoriler`, `Markalar`, `Tedarikciler`, `Musteriler`, `Urunler`, `Sepet`, `Siparisler`, `SiparisDetay`, `Satislar`, `SanalPosLog`, `KullaniciKategoriIskonto`, `KullaniciUrunIskonto`, `OneriSikayet`, `GirisLoglari`, `StokHareketLog` |
| **Foreign Key** | 18 | Tüm 15 tablo tek bir ilişkisel diyagramda birbirine bağlıdır (yetim tablo yoktur). |
| **Stored Procedure** | 76 | 66 CRUD/işlem/iade/hesap prosedürü + 10 özel analitik rapor prosedürü |
| **Trigger** | 9 | `Urunler` (`AFTER INSERT/UPDATE` + `INSTEAD OF DELETE`), `SiparisDetay` (`AFTER INSERT/UPDATE/DELETE`), `Satislar` (`AFTER INSERT/UPDATE/DELETE`) |
| **Non-PK Arama İndeksi** | 9 | `Urunler`, `Musteriler`, `Tedarikciler`, `Siparisler`, `Kategoriler`, `GirisLoglari` |

---

## Uygulama Özellikleri

### Giriş & Kayıt Ekranı
* **Müşteri / Bayi** ve **Yönetici (Admin)** seçimli kurumsal giriş paneli + tek tıkla hızlı test bilgisi doldurma
* PBKDF2-HMAC-SHA256 güvenli şifre doğrulama ve giriş loglama
* Yönetici onaylı yeni kurumsal bayi başvuru ekranı
* Dondurulmuş/silinmiş hesapların giriş ekranından tek onayla **geri getirilmesi**

### Müşteri / Bayi Mağaza Portalı
* **Resimli Ürün Kataloğu:** Gerçek ürün fotoğrafları, canlı TCMB döviz kurları (USD/EUR/TRY), bayiye özel 5 katmanlı iskonto fiyatı, kategori/marka/tür/stok filtreleri ve ürün detay ekranı
* **Resimli Kategoriler & Aranabilir Markalar:** 54 kategori ve 46 marka kart görünümü + anlık arama
* **Sepet & Güvenli Ödeme:** Bayi iskontolu sepet hesaplama, 4 hanede bir otomatik boşluk koyan 16 haneli kart girişi, Sanal POS veya Havale/EFT ile sipariş tamamlama
* **Siparişlerim, Tekrarlama & İade Talebi:** Geçmiş sipariş takibi, tek tıkla sepete aktarım ve neden belirterek iade talebi oluşturma
* **Kombi Arıza Kodu Teşhis:** 12 yaygın arıza kodu (F4, E01, F28, EA, F10 vb.) ile teşhis ve doğrudan parça arama
* **PDF Katalog, Öneri & Şikayet, Hesap Ayarları:** Profil & şifre güncelleme, şifre onaylı hesap dondurma/silme

### Yönetici (Admin) Merkezi
* **Gösterge Paneli:** KPI kartları, bekleyen bayi/bildirim sayaçları, son siparişler ve kritik stok tablosu
* **Ürün, Kategori & Marka Yönetimi:** Görsel yükleme / kaldırma, arşivleme (`INSTEAD OF DELETE`) ve tekrar aktif etme
* **Tedarikçi, Müşteri/Bayi & İskonto Yönetimi:** Ana Yönetici (`Id = 1`) çift katmanlı koruma, giriş kayıtları, bayiye özel kategori/ürün iskontoları
* **Sipariş & İade Yönetimi:** Salt okunur sipariş detayları, durum güncelleme, tek tıkla iade onayı (otomatik stok iadesi + fatura güncelleme)
* **Satış Faturaları, Sanal POS, Öneri/Şikayet, Stok Hareket Geçmişi ve PDF Katalog Yönetimi**
* **10 Analitik Rapor + Excel (`.csv`) Dışa Aktarma:** En pahalı/en ucuz ürünler, en çok alışveriş yapan müşteriler, kategori/marka/tedarikçi analizleri, en çok satanlar, kritik stoklar, sipariş vermemiş bayiler, aylık ciro ve ödeme yöntemi dağılımı

---

## Kurulum ve Çalıştırma

### 1. Veritabanını Kurma
```powershell
.\VeritabaniniKur.ps1 -Server "ENSAR\SQLENSAR"
```

### 2. Uygulamayı Başlatma
* `Masaüstü Uygulamasını Başlat.bat` dosyasına çift tıklayın veya Visual Studio ile `DnmkVtysProje.sln` dosyasını açıp `F5` ile çalıştırın.

### Hazır Test Hesapları
| Rol | E-Posta | Şifre |
|---|---|---|
| **Yönetici (Admin)** | `dinamikteknik919@gmail.com` | `Admin123!` |
| **Müşteri / Bayi** | `musteri@yeticaret.com` | `Musteri123!` |
| **Test Bayi** | `demo@yeticaret.com` | `Demo123!` |
