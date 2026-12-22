# DNMK Kombi & Klima — E-Ticaret Satış Otomasyonu

![Platform](https://img.shields.io/badge/Platform-.NET%20Framework%204.8%20WinForms-0284c7?style=for-the-badge)
![Database](https://img.shields.io/badge/Database-Microsoft%20SQL%20Server%20(MSSQL)-dc2626?style=for-the-badge)
![CRUD](https://img.shields.io/badge/CRUD-100%25%20Stored%20Procedure-16a34a?style=for-the-badge)
![Durum](https://img.shields.io/badge/Aşama-4%2F5%20Müşteri%20Portal%20%26%20Giriş%20Sistemi-0ea5e9?style=for-the-badge)

**DNMK Kombi & Klima** yedek parça satış, stok ve bayi yönetimi için geliştirilen MSSQL + C# `.NET Framework 4.8` Windows Forms masaüstü satış otomasyonu projesidir.

---

## Proje Geliştirme Planı ve Anlık Takip

- [x] **Aşama 1 — Veritabanı Tasarımı (3NF) ve Başlangıç Verileri:** 15 ilişkisel tablo, 18 Foreign Key ve gerçek kombi/klima verileri oluşturuldu (`sql/01`–`02`).
- [x] **Aşama 2 — Stored Procedure, Trigger, İndeks ve Özel Sorgular:** 71 Stored Procedure, 9 Trigger, 9 arama indeksi ve 10 analitik rapor eklendi (`sql/03`–`06`).
- [x] **Aşama 3 — Çekirdek C# Altyapısı, Güvenlik ve Görsel Varlıklar:** `DbHelper`, `PasswordHasher`, `ImageHelper`, `LiveCurrencyService`, `KombiDiagnosticService`, `ModernControls` ve tüm ürün/kategori/marka görselleri eklendi.
- [x] **Aşama 4 — Giriş / Bayi Kayıt ve Müşteri Mağaza Portalı:**
  - `GirisForm` (Müşteri & Yönetici seçimli giriş paneli, hızlı test doldurma ve giriş loglama)
  - `KayitForm` (Yönetici onaylı kurumsal bayi başvuru formu)
  - `MusteriAnaForm`, `UrunDetayForm`, `OdemeForm` (Resimli ürün/kategori/marka kartları, canlı döviz, 5 katmanlı iskonto, sepet, Sanal POS/Havale ödeme, sipariş takibi & tekrarı, arıza kodu teşhis, PDF katalog, öneri/şikayet ve profil)
- [ ] **Aşama 5 — Yönetici (Admin) Merkezi, 10 Analitik Rapor ve Final Sürüm:** Yönetici paneli, tüm tablo yönetim formları, tek tık başlatıcı ve final dokümantasyon tamamlanacak.

---

## Veritabanı İlişki Diyagramı (15 Tablo, 18 Foreign Key)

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

