# DNMK Kombi & Klima — E-Ticaret Satış Otomasyonu

![Database](https://img.shields.io/badge/Database-Microsoft%20SQL%20Server%20(MSSQL)-dc2626?style=for-the-badge)
![CRUD](https://img.shields.io/badge/CRUD-100%25%20Stored%20Procedure-16a34a?style=for-the-badge)
![Normalizasyon](https://img.shields.io/badge/Normalizasyon-3NF%20%2B%2018%20Foreign%20Key-7c3aed?style=for-the-badge)
![Durum](https://img.shields.io/badge/Aşama-2%2F3%20SP%2C%20Trigger%2C%20Index%20%26%20Raporlar-f59e0b?style=for-the-badge)

**DNMK Kombi & Klima** yedek parça satış, stok ve bayi yönetimi için geliştirilen MSSQL tabanlı e-ticaret satış otomasyonu projesidir.

---

## Proje Geliştirme Planı ve Anlık Takip

- [x] **Aşama 1 — Veritabanı Tasarımı (3NF):** `eticaretsql_vtys` veritabanı altında 15 adet birbirine %100 Foreign Key ile bağlı ilişkisel tablo oluşturuldu (`sql/01_VeritabaniVeTablolar.sql`).
- [x] **Aşama 2 — Başlangıç Verileri ve Aktarım:** 54 kategori, 46 marka, 22 yedek parça ürünü, tedarikçiler, kurumsal müşteriler, sipariş/satış ve iskonto kayıtları aktarıldı (`sql/02_VeriAktarimiVeSeed.sql`).
- [x] **Aşama 3 — Arama İndeksleri ve Trigger Mekanizmaları:** 6 tabloda 9 adet Non-Clustered arama indeksi; 3 tabloda toplam 9 adet `AFTER INSERT/UPDATE/DELETE` ve `INSTEAD OF DELETE` (Soft Delete) trigger'ı kuruldu (`sql/03_IndexlerVeTriggerlar.sql`).
- [x] **Aşama 4 — Stored Procedure Katmanı:** Tüm 15 tablo için CRUD, kimlik doğrulama, sepet, 5 katmanlı iskonto, ödeme ve dashboard dahil 61 Stored Procedure yazıldı (`sql/04_StoredProcedures.sql`).
- [x] **Aşama 5 — Özel Analitik Sorgular:** En pahalı/en ucuz ürün, en çok alışveriş yapan müşteri, kategori/marka/tedarikçi analizleri, kritik stok ve aylık ciro dahil 10 özel analitik sorgu eklendi (`sql/05_OzelSorgular.sql`).
- [x] **Aşama 6 — Veritabanı Doğrulama Testleri:** Yetim tablo kontrolü, `INSTEAD OF DELETE` ve stok düşme/iade trigger testleri doğrulandı (`sql/06_DogrulamaTestleri.sql`, `VeritabaniniKur.ps1`).
- [ ] **Aşama 7 — Masaüstü Uygulaması (.NET Framework 4.8 WinForms):** Müşteri mağaza portalı ve yönetici paneli eklenecek.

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
| **Stored Procedure** | 71 | 61 CRUD/İşlem + 10 Özel Analitik Rapor |
| **Trigger** | 9 | `Urunler` (`AFTER` + `INSTEAD OF DELETE`), `SiparisDetay` (`AFTER`), `Satislar` (`AFTER`) |
| **Non-PK Arama İndeksi** | 9 | `Urunler`, `Musteriler`, `Tedarikciler`, `Siparisler`, `Kategoriler`, `GirisLoglari` |

---

## Veritabanı Kurulumu
```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\VeritabaniniKur.ps1 -Server "ENSAR\SQLENSAR"
```

