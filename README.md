# DNMK Kombi & Klima — E-Ticaret Satış Otomasyonu

![Database](https://img.shields.io/badge/Database-Microsoft%20SQL%20Server%20(MSSQL)-dc2626?style=for-the-badge)
![Normalizasyon](https://img.shields.io/badge/Normalizasyon-3NF%20%2B%2018%20Foreign%20Key-7c3aed?style=for-the-badge)
![Durum](https://img.shields.io/badge/Aşama-1%2F3%20Veritabanı%20Tasarımı-0284c7?style=for-the-badge)

**DNMK Kombi & Klima** yedek parça satış, stok ve bayi yönetimi için geliştirilen MSSQL tabanlı e-ticaret satış otomasyonu projesidir.

---

## Proje Geliştirme Planı ve Anlık Takip

- [x] **Aşama 1 — Veritabanı Tasarımı (3NF):** `eticaretsql_vtys` veritabanı altında 15 adet birbirine %100 Foreign Key ile bağlı ilişkisel tablo oluşturuldu (`sql/01_VeritabaniVeTablolar.sql`).
- [x] **Aşama 2 — Başlangıç Verileri ve Aktarım:** 54 kategori, 46 marka, 22 yedek parça ürünü, tedarikçiler, kurumsal müşteriler, örnek sipariş/satış ve iskonto kayıtları eklendi (`sql/02_VeriAktarimiVeSeed.sql`).
- [ ] **Aşama 3 — Arama İndeksleri ve Trigger Mekanizmaları:** Non-Clustered indeksler, `AFTER INSERT/UPDATE/DELETE` ve `INSTEAD OF DELETE` trigger yapıları geliştirilecek.
- [ ] **Aşama 4 — Stored Procedure Katmanı:** Tüm tablolar için CRUD, giriş/kayıt, sepet, iskonto ve dashboard saklı yordamları yazılacak.
- [ ] **Aşama 5 — Özel Analitik Sorgular:** En pahalı/en ucuz ürün, en çok alışveriş yapan müşteri, kategori/marka/tedarikçi analizleri ve kritik stok raporları eklenecek.
- [ ] **Aşama 6 — Veritabanı Doğrulama Testleri:** İlişki, trigger ve prosedür doğrulama betikleri çalıştırılacak.
- [ ] **Aşama 7 — Masaüstü Uygulaması (.NET Framework 4.8 WinForms):** Müşteri mağaza portalı ve yönetici paneli geliştirilecek.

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

## Bu Aşamada Tamamlanan Tablolar (`eticaretsql_vtys`)

`Kategoriler`, `Markalar`, `Tedarikciler`, `Musteriler`, `Urunler`, `Sepet`, `Siparisler`, `SiparisDetay`, `Satislar`, `SanalPosLog`, `KullaniciKategoriIskonto`, `KullaniciUrunIskonto`, `OneriSikayet`, `GirisLoglari`, `StokHareketLog` — tüm 15 tablo 3NF kurallarına uygun olarak 18 Foreign Key ile birbirine bağlanmıştır.
