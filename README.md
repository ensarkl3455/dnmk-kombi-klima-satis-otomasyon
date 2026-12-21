# DNMK Kombi & Klima — E-Ticaret Satış Otomasyonu

![Platform](https://img.shields.io/badge/Platform-.NET%20Framework%204.8%20WinForms-0284c7?style=for-the-badge)
![Database](https://img.shields.io/badge/Database-Microsoft%20SQL%20Server%20(MSSQL)-dc2626?style=for-the-badge)
![CRUD](https://img.shields.io/badge/CRUD-100%25%20Stored%20Procedure-16a34a?style=for-the-badge)
![Durum](https://img.shields.io/badge/Aşama-3%2F5%20Çekirdek%20Altyapı%20%26%20Güvenlik-7c3aed?style=for-the-badge)

**DNMK Kombi & Klima** yedek parça satış, stok ve bayi yönetimi için geliştirilen MSSQL + C# `.NET Framework 4.8` Windows Forms masaüstü satış otomasyonu projesidir.

---

## Proje Geliştirme Planı ve Anlık Takip

- [x] **Aşama 1 — Veritabanı Tasarımı (3NF) ve Başlangıç Verileri:** 15 ilişkisel tablo, 18 Foreign Key ve gerçek kombi/klima ürün/kategori/marka verileri oluşturuldu (`sql/01`–`02`).
- [x] **Aşama 2 — Stored Procedure, Trigger, İndeks ve Özel Sorgular:** 71 Stored Procedure, 9 Trigger (`AFTER` + `INSTEAD OF DELETE`), 9 arama indeksi ve 10 analitik rapor eklendi (`sql/03`–`06`).
- [x] **Aşama 3 — Çekirdek C# Altyapısı, Güvenlik ve Görsel Varlıklar:**
  - `DbHelper.cs` (%100 `CommandType.StoredProcedure` veri erişim katmanı)
  - `PasswordHasher.cs` (PBKDF2-HMAC-SHA256 güvenli şifre doğrulama) + SQL seviyesinde **Ana Yönetici Koruma Kuralı**
  - `ImageHelper.cs`, `LiveCurrencyService.cs` (TCMB canlı döviz), `KombiDiagnosticService.cs` (arıza kodu teşhis)
  - `ModernControls.cs` (High-DPI uyumlu modern kart/buton/tablo tema kiti) ve tüm ürün/kategori/marka görselleri + PDF katalog (`Assets/`)
- [ ] **Aşama 4 — Giriş / Bayi Kayıt ve Müşteri Mağaza Portalı:** Müşteri & Yönetici giriş ekranı, resimli ürün/kategori/marka kataloğu, sepet ve ödeme ekranları eklenecek.
- [ ] **Aşama 5 — Yönetici (Admin) Merkezi, Raporlama ve Final Sürüm:** Tüm tablo yönetim formları, bayi onay/iskonto yönetimi, 10 canlı analitik rapor ve tek tık başlatıcı tamamlanacak.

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

---

## Veritabanı Nesne Özeti (`eticaretsql_vtys`)

| Nesne Türü | Adet | Detay |
|---|---:|---|
| **Tablo (3NF)** | 15 | Tüm 15 tablo 3NF kurallarına uygundur |
| **Foreign Key** | 18 | 0 bağlantısız (yetim) tablo |
| **Stored Procedure** | 71 | 61 CRUD/Güvenlik/İşlem + 10 Özel Analitik Rapor |
| **Trigger** | 9 | `Urunler` (`AFTER` + `INSTEAD OF DELETE`), `SiparisDetay` (`AFTER`), `Satislar` (`AFTER`) |
| **Non-PK Arama İndeksi** | 9 | `Urunler`, `Musteriler`, `Tedarikciler`, `Siparisler`, `Kategoriler`, `GirisLoglari` |
