USE eticaretsql_vtys;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Tedarikciler)
BEGIN
    INSERT INTO dbo.Tedarikciler (FirmaAdi, YetkiliAdSoyad, Telefon, Eposta, Sehir, Adres) VALUES
    (N'DNMK Ana Depo & Distribütörlük', N'Ensar Dinamik', '05346791334', 'depo@dnmkkombiklima.com', N'İstanbul', N'Akevler Mah. Pazaryolu Cad. No:4-6A Esenyurt / İstanbul'),
    (N'Grundfos Türkiye Pompa A.Ş.', N'Murat Kaya', '02124441020', 'satis@grundfos-tr.com', N'İstanbul', N'İkitelli OSB Başakşehir / İstanbul'),
    (N'SIT Group Gaz Armatürleri Ltd.', N'Selim Aydın', '02165552030', 'info@sit-armatur.com', N'İstanbul', N'Dudullu OSB 2. Cad. Ümraniye / İstanbul'),
    (N'Anadolu İklimlendirme & Klima Tedarik', N'Fatma Demir', '03123334050', 'siparis@anadoluiklim.com', N'Ankara', N'Ostim OSB 100. Yıl Bulvarı Yenimahalle / Ankara'),
    (N'Ege Isı Eşanjör & Elektronik San.', N'Hakan Çelik', '02324445060', 'satis@egeisi.com', N'İzmir', N'Atatürk OSB Çiğli / İzmir');
END
GO

IF EXISTS (SELECT 1 FROM sys.databases WHERE name = N'eticaretsql')
   AND OBJECT_ID(N'eticaretsql.dbo.Kategoriler', N'U') IS NOT NULL
BEGIN
    INSERT INTO dbo.Kategoriler (KategoriAd, Tur, Aciklama, ResimYolu, IskontoOrani)
    SELECT
        LTRIM(RTRIM(k.KategoriAd)),
        ISNULL(NULLIF(LTRIM(RTRIM(k.Tur)), N''), N'Kombi'),
        k.Aciklama,
        k.ResimYolu,
        ISNULL(k.IskontoOrani, 0)
    FROM eticaretsql.dbo.Kategoriler k
    WHERE k.KategoriAd IS NOT NULL
      AND LTRIM(RTRIM(k.KategoriAd)) <> N''
      AND NOT EXISTS (SELECT 1 FROM dbo.Kategoriler tk WHERE tk.KategoriAd = LTRIM(RTRIM(k.KategoriAd)));
END
GO

IF EXISTS (SELECT 1 FROM sys.databases WHERE name = N'eticaretsql')
   AND OBJECT_ID(N'eticaretsql.dbo.Markalar', N'U') IS NOT NULL
BEGIN
    INSERT INTO dbo.Markalar (MarkaAdi, LogoResim, Sira)
    SELECT
        LTRIM(RTRIM(m.MarkaAdi)),
        m.LogoResim,
        ISNULL(m.Sira, 0)
    FROM eticaretsql.dbo.Markalar m
    WHERE m.MarkaAdi IS NOT NULL
      AND LTRIM(RTRIM(m.MarkaAdi)) <> N''
      AND NOT EXISTS (SELECT 1 FROM dbo.Markalar tm WHERE tm.MarkaAdi = LTRIM(RTRIM(m.MarkaAdi)));
END

IF NOT EXISTS (SELECT 1 FROM dbo.Markalar WHERE MarkaAdi = N'DNMK')
    INSERT INTO dbo.Markalar (MarkaAdi, LogoResim, Sira) VALUES (N'DNMK', N'/images/dnmk-logo-transparent.png', 0);
GO

IF EXISTS (SELECT 1 FROM sys.databases WHERE name = N'eticaretsql')
   AND OBJECT_ID(N'eticaretsql.dbo.Kullanicilar', N'U') IS NOT NULL
BEGIN
    INSERT INTO dbo.Musteriler (AdSoyad, Eposta, Sifre, Rol, Telefon, Adres, FirmaAdi, VergiDairesi, VergiNo, FirmaTuru, YetkiliServisMarkalari, IskontoOrani, Onaylandi, KayitTarihi)
    SELECT
        ISNULL(u.AdSoyad, N'Müşteri'),
        LTRIM(RTRIM(u.Eposta)),
        ISNULL(u.Sifre, N'Musteri123!'),
        ISNULL(u.Rol, N'Musteri'),
        u.Telefon,
        u.Adres,
        u.FirmaAdi,
        u.VergiDairesi,
        u.VergiNo,
        u.FirmaTuru,
        u.YetkiliServisMarkalari,
        ISNULL(u.IskontoOrani, 0),
        ISNULL(u.Onaylandi, 1),
        ISNULL(u.Tarih, GETDATE())
    FROM eticaretsql.dbo.Kullanicilar u
    WHERE u.Eposta IS NOT NULL
      AND LOWER(LTRIM(RTRIM(u.Eposta))) IN (N'dinamikteknik919@gmail.com', N'musteri@yeticaret.com')
      AND NOT EXISTS (SELECT 1 FROM dbo.Musteriler tm WHERE tm.Eposta = LTRIM(RTRIM(u.Eposta)));
END

IF NOT EXISTS (SELECT 1 FROM dbo.Musteriler WHERE LOWER(Eposta) = N'dinamikteknik919@gmail.com')
    INSERT INTO dbo.Musteriler (AdSoyad, Eposta, Sifre, Rol, Telefon, Adres, FirmaAdi, IskontoOrani, Onaylandi)
    VALUES (N'Sistem Yöneticisi', 'dinamikteknik919@gmail.com', N'Admin123!', N'Admin', '05346791334', N'Akevler Mah. Esenyurt / İstanbul', N'DNMK Kombi & Klima Teknik Ltd.', 0, 1);

IF NOT EXISTS (SELECT 1 FROM dbo.Musteriler WHERE LOWER(Eposta) = N'musteri@yeticaret.com')
    INSERT INTO dbo.Musteriler (AdSoyad, Eposta, Sifre, Rol, Telefon, Adres, FirmaAdi, VergiDairesi, VergiNo, FirmaTuru, IskontoOrani, Onaylandi)
    VALUES (N'Ahmet Yılmaz', 'musteri@yeticaret.com', N'Musteri123!', N'Musteri', '05329998877', N'Atatürk Cad. No:45 Kadıköy / İstanbul', N'Örnek İklimlendirme Servisi', N'Kadıköy V.D.', '8920154821', N'Yetkili Servis', 0, 1);
GO

DECLARE @VarsayilanKategoriId INT = (SELECT TOP 1 Id FROM dbo.Kategoriler ORDER BY Id);
DECLARE @VarsayilanMarkaId    INT = (SELECT TOP 1 Id FROM dbo.Markalar WHERE MarkaAdi = N'DNMK');
DECLARE @Ted1 INT = (SELECT TOP 1 Id FROM dbo.Tedarikciler ORDER BY Id ASC);
DECLARE @Ted2 INT = ISNULL((SELECT Id FROM dbo.Tedarikciler WHERE FirmaAdi LIKE N'%Grundfos%'), @Ted1);
DECLARE @Ted3 INT = ISNULL((SELECT Id FROM dbo.Tedarikciler WHERE FirmaAdi LIKE N'%SIT%'), @Ted1);
DECLARE @Ted4 INT = ISNULL((SELECT Id FROM dbo.Tedarikciler WHERE FirmaAdi LIKE N'%Anadolu%'), @Ted1);
DECLARE @Ted5 INT = ISNULL((SELECT Id FROM dbo.Tedarikciler WHERE FirmaAdi LIKE N'%Ege%'), @Ted1);

IF EXISTS (SELECT 1 FROM sys.databases WHERE name = N'eticaretsql')
   AND OBJECT_ID(N'eticaretsql.dbo.Urunler', N'U') IS NOT NULL
BEGIN
    INSERT INTO dbo.Markalar (MarkaAdi, Sira)
    SELECT DISTINCT LTRIM(RTRIM(u.Marka)), 99
    FROM eticaretsql.dbo.Urunler u
    WHERE u.Marka IS NOT NULL AND LTRIM(RTRIM(u.Marka)) <> N''
      AND NOT EXISTS (SELECT 1 FROM dbo.Markalar m WHERE m.MarkaAdi = LTRIM(RTRIM(u.Marka)));

    INSERT INTO dbo.Urunler (KategoriId, MarkaId, TedarikciId, UrunAdi, ParcaKodu, ModelUyumluluk, Fiyat, ParaBirimi, KdvOrani, StokMiktari, IskontoOrani, UrunTuru, FotografYolu, Aciklama, CokGiden, AnaSayfadaGoster, Durum, EklenmeTarihi)
    SELECT
        ISNULL(tk.Id, @VarsayilanKategoriId),
        ISNULL(tm.Id, @VarsayilanMarkaId),
        CASE
            WHEN u.Urun_Adi LIKE N'%Pompa%' OR u.Marka LIKE N'%Grundfos%' THEN @Ted2
            WHEN u.Urun_Adi LIKE N'%Gaz%' OR u.Urun_Adi LIKE N'%Valf%' THEN @Ted3
            WHEN ISNULL(u.UrunTuru, N'Kombi') = N'Klima' THEN @Ted4
            WHEN u.Urun_Adi LIKE N'%Eşanjör%' OR u.Urun_Adi LIKE N'%Kart%' THEN @Ted5
            ELSE @Ted1
        END,
        u.Urun_Adi,
        CASE
            WHEN u.ParcaKodu IS NULL OR LTRIM(RTRIM(u.ParcaKodu)) = N'' THEN N'DNMK-' + CAST(u.Id AS NVARCHAR(20))
            ELSE LTRIM(RTRIM(u.ParcaKodu))
        END,
        ISNULL(NULLIF(u.ModelUyumluluk, N''), N'Tüm Uyumlu Kombi Modelleri'),
        CASE WHEN ISNULL(u.Fiyat, 0) < 0 THEN 0 ELSE ISNULL(u.Fiyat, 0) END,
        ISNULL(NULLIF(u.ParaBirimi, N''), N'TRY'),
        ISNULL(u.KdvOrani, 20),
        CASE WHEN ISNULL(u.Stok_Miktari, 0) < 0 THEN 0 ELSE ISNULL(u.Stok_Miktari, 0) END,
        ISNULL(u.IskontoOrani, 0),
        ISNULL(NULLIF(u.UrunTuru, N''), N'Kombi'),
        u.Fotograf_Yolu,
        u.Aciklama,
        ISNULL(u.CokGiden, 0),
        1,
        ISNULL(u.Durum, 1),
        ISNULL(u.Tarih, GETDATE())
    FROM eticaretsql.dbo.Urunler u
    LEFT JOIN eticaretsql.dbo.Kategoriler ok ON ok.Id = u.KategoriId
    LEFT JOIN dbo.Kategoriler tk ON tk.KategoriAd = LTRIM(RTRIM(ok.KategoriAd))
    LEFT JOIN dbo.Markalar tm ON tm.MarkaAdi = LTRIM(RTRIM(u.Marka));

    UPDATE dbo.Urunler
    SET Fiyat = CASE
            WHEN UrunAdi LIKE N'%PRİNÇ%' OR UrunAdi LIKE N'%PAKKENS%' THEN 420.00 + ((Id * 45) % 480)
            WHEN UrunAdi LIKE N'%VAİLLANT%' OR UrunAdi LIKE N'%BOSCH%' THEN 360.00 + ((Id * 55) % 520)
            ELSE 185.00 + ((Id * 35) % 340)
        END
    WHERE Fiyat = 0;

    UPDATE dbo.Urunler
    SET StokMiktari = CASE
            WHEN Id % 5 = 0 THEN 6
            WHEN Id % 7 = 0 THEN 8
            ELSE 15 + ((Id * 7) % 35)
        END
    WHERE StokMiktari = 0;

    UPDATE dbo.Urunler SET CokGiden = 1 WHERE Id IN (SELECT TOP 6 Id FROM dbo.Urunler WHERE Durum = 1 ORDER BY Fiyat DESC);
    UPDATE dbo.Urunler SET IskontoOrani = 10 WHERE Id % 4 = 0 AND IskontoOrani = 0;
END
GO

DECLARE @M1 INT = (SELECT TOP 1 Id FROM dbo.Musteriler WHERE Rol = N'Musteri' ORDER BY Id ASC);
DECLARE @M2 INT = (SELECT TOP 1 Id FROM dbo.Musteriler WHERE Rol = N'Musteri' AND Id > @M1 ORDER BY Id ASC);
DECLARE @M3 INT = (SELECT TOP 1 Id FROM dbo.Musteriler WHERE Rol = N'Musteri' AND Id > ISNULL(@M2, @M1) ORDER BY Id ASC);
IF @M2 IS NULL SET @M2 = @M1;
IF @M3 IS NULL SET @M3 = @M1;

DECLARE @U1 INT, @U2 INT, @U3 INT, @U4 INT;
DECLARE @F1 DECIMAL(18,2), @F2 DECIMAL(18,2), @F3 DECIMAL(18,2), @F4 DECIMAL(18,2);

SELECT TOP 1 @U1 = Id, @F1 = Fiyat FROM dbo.Urunler WHERE Durum = 1 AND StokMiktari >= 5 ORDER BY Fiyat DESC;
SELECT TOP 1 @U2 = Id, @F2 = Fiyat FROM dbo.Urunler WHERE Durum = 1 AND Id <> @U1 AND StokMiktari >= 5 ORDER BY Fiyat DESC;
SELECT TOP 1 @U3 = Id, @F3 = Fiyat FROM dbo.Urunler WHERE Durum = 1 AND Id NOT IN (@U1, ISNULL(@U2, 0)) AND StokMiktari >= 5 ORDER BY Id ASC;
SELECT TOP 1 @U4 = Id, @F4 = Fiyat FROM dbo.Urunler WHERE Durum = 1 AND Id NOT IN (@U1, ISNULL(@U2, 0), ISNULL(@U3, 0)) ORDER BY Id DESC;

IF @U1 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.Siparisler)
BEGIN
    DECLARE @S1 INT, @S2 INT, @S3 INT, @S4 INT;

    INSERT INTO dbo.Siparisler (SiparisNo, MusteriId, ToplamTutar, OdemeYontemi, Durum, AliciAdSoyad, Telefon, TeslimatAdresi, Il, Ilce, FirmaAdi, VergiDairesi, VergiNo, FaturaTuru, SiparisTarihi)
    VALUES (N'DNMK-20261115-101', @M1, (@F1 * 2) + ISNULL(@F2, 0), N'PayTR Sanal POS', N'Teslim Edildi', N'Ahmet Yılmaz', '05329998877', N'Koşuyolu Mah. Teknik Sk. No:12', N'İstanbul', N'Kadıköy', N'Örnek İklimlendirme Servisi', N'Kadıköy V.D.', '8920154821', N'Kurumsal E-Fatura', DATEADD(DAY, -35, GETDATE()));
    SET @S1 = SCOPE_IDENTITY();
    INSERT INTO dbo.SiparisDetay (SiparisId, UrunId, Adet, BirimFiyat) VALUES (@S1, @U1, 2, @F1);
    IF @U2 IS NOT NULL INSERT INTO dbo.SiparisDetay (SiparisId, UrunId, Adet, BirimFiyat) VALUES (@S1, @U2, 1, @F2);
    INSERT INTO dbo.Satislar (FaturaNo, SiparisId, MusteriId, SatisTutari, IndirimTutari, OdemeTuru, OdemeDurumu, SatisTarihi)
    VALUES (N'FTR-2026-0001', @S1, @M1, (@F1 * 2) + ISNULL(@F2, 0), ROUND(((@F1 * 2) + ISNULL(@F2, 0)) * 0.05, 2), N'Sanal POS', N'Ödendi', DATEADD(DAY, -34, GETDATE()));
    INSERT INTO dbo.SanalPosLog (SiparisId, SiparisNo, KartSahibi, MaskeliKartNo, Tutar, IslemSonucu, Provider, IslemTarihi)
    VALUES (@S1, N'DNMK-20261115-101', N'AHMET YILMAZ', N'4543 **** **** 1234', (@F1 * 2) + ISNULL(@F2, 0), N'BAŞARILI', N'PayTR_3DSecure', DATEADD(DAY, -35, GETDATE()));

    INSERT INTO dbo.Siparisler (SiparisNo, MusteriId, ToplamTutar, OdemeYontemi, Durum, AliciAdSoyad, Telefon, TeslimatAdresi, Il, Ilce, FirmaAdi, VergiDairesi, VergiNo, FaturaTuru, SiparisTarihi)
    VALUES (N'DNMK-20261205-102', @M1, ISNULL(@F3, @F1) * 3, N'Kurumsal Havale / EFT', N'Teslim Edildi', N'Ahmet Yılmaz', '05329998877', N'Koşuyolu Mah. Teknik Sk. No:12', N'İstanbul', N'Kadıköy', N'Örnek İklimlendirme Servisi', N'Kadıköy V.D.', '8920154821', N'Kurumsal E-Fatura', DATEADD(DAY, -15, GETDATE()));
    SET @S2 = SCOPE_IDENTITY();
    INSERT INTO dbo.SiparisDetay (SiparisId, UrunId, Adet, BirimFiyat) VALUES (@S2, ISNULL(@U3, @U1), 3, ISNULL(@F3, @F1));
    INSERT INTO dbo.Satislar (FaturaNo, SiparisId, MusteriId, SatisTutari, IndirimTutari, OdemeTuru, OdemeDurumu, SatisTarihi)
    VALUES (N'FTR-2026-0002', @S2, @M1, ISNULL(@F3, @F1) * 3, 0, N'Havale / EFT', N'Ödendi', DATEADD(DAY, -14, GETDATE()));

    INSERT INTO dbo.Siparisler (SiparisNo, MusteriId, ToplamTutar, OdemeYontemi, Durum, AliciAdSoyad, Telefon, TeslimatAdresi, Il, Ilce, FirmaAdi, VergiDairesi, VergiNo, FaturaTuru, SiparisTarihi)
    VALUES (N'DNMK-20261212-103', @M2, @F1 + ISNULL(@F4, @F1) * 2, N'PayTR Sanal POS', N'Teslim Edildi', N'Mehmet Demir', '05350001122', N'Akevler Mah. Test Sk. No:5', N'İstanbul', N'Esenyurt', N'Demir Kombi Teknik Servis Ltd.', N'Esenyurt V.D.', '4560007890', N'Kurumsal E-Fatura', DATEADD(DAY, -8, GETDATE()));
    SET @S3 = SCOPE_IDENTITY();
    INSERT INTO dbo.SiparisDetay (SiparisId, UrunId, Adet, BirimFiyat) VALUES (@S3, @U1, 1, @F1);
    IF @U4 IS NOT NULL INSERT INTO dbo.SiparisDetay (SiparisId, UrunId, Adet, BirimFiyat) VALUES (@S3, @U4, 2, @F4);
    INSERT INTO dbo.Satislar (FaturaNo, SiparisId, MusteriId, SatisTutari, IndirimTutari, OdemeTuru, OdemeDurumu, SatisTarihi)
    VALUES (N'FTR-2026-0003', @S3, @M2, @F1 + ISNULL(@F4, @F1) * 2, 50.00, N'Sanal POS', N'Ödendi', DATEADD(DAY, -7, GETDATE()));
    INSERT INTO dbo.SanalPosLog (SiparisId, SiparisNo, KartSahibi, MaskeliKartNo, Tutar, IslemSonucu, Provider, IslemTarihi)
    VALUES (@S3, N'DNMK-20261212-103', N'MEHMET DEMIR', N'5406 **** **** 7890', @F1 + ISNULL(@F4, @F1) * 2, N'BAŞARILI', N'PayTR_3DSecure', DATEADD(DAY, -8, GETDATE()));

    INSERT INTO dbo.Siparisler (SiparisNo, MusteriId, ToplamTutar, OdemeYontemi, Durum, AliciAdSoyad, Telefon, TeslimatAdresi, Il, Ilce, FirmaAdi, VergiDairesi, VergiNo, FaturaTuru, SiparisTarihi)
    VALUES (N'DNMK-20261219-104', @M3, ISNULL(@F2, @F1) * 2, N'Kurumsal Havale / EFT', N'Hazırlanıyor', N'Kemal Özkan', '05334445566', N'Nilüfer OSB', N'Bursa', N'Nilüfer', N'Bursa İklim Kombi Servisi', N'Nilüfer V.D.', '7412589630', N'Kurumsal E-Fatura', DATEADD(DAY, -1, GETDATE()));
    SET @S4 = SCOPE_IDENTITY();
    INSERT INTO dbo.SiparisDetay (SiparisId, UrunId, Adet, BirimFiyat) VALUES (@S4, ISNULL(@U2, @U1), 2, ISNULL(@F2, @F1));

    IF NOT EXISTS (SELECT 1 FROM dbo.KullaniciUrunIskonto)
        INSERT INTO dbo.KullaniciUrunIskonto (MusteriId, UrunId, IskontoOrani) VALUES (@M2, @U1, 15);

    DECLARE @EmniyetKatId INT = (SELECT TOP 1 Id FROM dbo.Kategoriler WHERE KategoriAd LIKE N'%Emniyet%');
    IF @EmniyetKatId IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.KullaniciKategoriIskonto)
        INSERT INTO dbo.KullaniciKategoriIskonto (MusteriId, KategoriId, IskontoOrani) VALUES (@M1, @EmniyetKatId, 12);

    IF NOT EXISTS (SELECT 1 FROM dbo.OneriSikayet)
        INSERT INTO dbo.OneriSikayet (MusteriId, AdSoyad, FirmaAdi, Eposta, Telefon, Tur, Baslik, Mesaj, Durum)
        VALUES (@M1, N'Ahmet Yılmaz', N'Örnek İklimlendirme Servisi', 'musteri@yeticaret.com', '05329998877', N'Yedek Parça Talebi', N'Vaillant TurboTEC Plaka Eşanjör Stok Talebi', N'Önümüzdeki hafta toplu alım için 10 adet 14 plakalı eşanjör temini hakkında bilgi rica ederiz.', N'Yeni');
END
GO
