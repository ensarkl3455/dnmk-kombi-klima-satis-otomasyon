USE eticaretsql_vtys;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Rapor_EnPahaliVeEnUcuzUrunler
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM (
        SELECT TOP 5 N'En Pahalı' AS Sinif, u.Id, u.ParcaKodu, u.UrunAdi, k.KategoriAd, m.MarkaAdi, u.Fiyat, u.ParaBirimi, u.StokMiktari
        FROM dbo.Urunler u
        INNER JOIN dbo.Kategoriler k ON k.Id = u.KategoriId
        INNER JOIN dbo.Markalar m ON m.Id = u.MarkaId
        WHERE u.Durum = 1
        ORDER BY u.Fiyat DESC
    ) AS Pahali
    UNION ALL
    SELECT * FROM (
        SELECT TOP 5 N'En Ucuz' AS Sinif, u.Id, u.ParcaKodu, u.UrunAdi, k.KategoriAd, m.MarkaAdi, u.Fiyat, u.ParaBirimi, u.StokMiktari
        FROM dbo.Urunler u
        INNER JOIN dbo.Kategoriler k ON k.Id = u.KategoriId
        INNER JOIN dbo.Markalar m ON m.Id = u.MarkaId
        WHERE u.Durum = 1
        ORDER BY u.Fiyat ASC
    ) AS Ucuz;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Rapor_EnCokUrunSatinAlanMusteriler
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        m.Id AS MusteriId,
        m.AdSoyad,
        ISNULL(m.FirmaAdi, N'-') AS FirmaAdi,
        COUNT(DISTINCT s.Id) AS SiparisSayisi,
        SUM(sd.Adet) AS ToplamAlinanUrunAdedi,
        SUM(sd.AraToplam) AS ToplamHarcama
    FROM dbo.Musteriler m
    INNER JOIN dbo.Siparisler s ON s.MusteriId = m.Id
    INNER JOIN dbo.SiparisDetay sd ON sd.SiparisId = s.Id
    GROUP BY m.Id, m.AdSoyad, m.FirmaAdi
    ORDER BY ToplamAlinanUrunAdedi DESC, ToplamHarcama DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Rapor_KategoriBazliAnaliz
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        k.Id,
        k.KategoriAd,
        k.Tur,
        COUNT(u.Id) AS UrunSayisi,
        ISNULL(SUM(u.StokMiktari), 0) AS ToplamStok,
        ISNULL(CAST(AVG(u.Fiyat) AS DECIMAL(18,2)), 0) AS OrtalamaFiyat,
        ISNULL(MAX(u.Fiyat), 0) AS EnYuksekFiyat,
        ISNULL(SUM(u.Fiyat * u.StokMiktari), 0) AS ToplamStokDegeri
    FROM dbo.Kategoriler k
    INNER JOIN dbo.Urunler u ON u.KategoriId = k.Id AND u.Durum = 1
    GROUP BY k.Id, k.KategoriAd, k.Tur
    HAVING COUNT(u.Id) > 0
    ORDER BY ToplamStokDegeri DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Rapor_MarkaBazliAnaliz
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        m.MarkaAdi,
        COUNT(u.Id) AS UrunSayisi,
        SUM(u.StokMiktari) AS ToplamStok,
        CAST(AVG(u.Fiyat) AS DECIMAL(18,2)) AS OrtalamaFiyat,
        MAX(u.Fiyat) AS EnPahaliUrunFiyati
    FROM dbo.Markalar m
    INNER JOIN dbo.Urunler u ON u.MarkaId = m.Id AND u.Durum = 1
    GROUP BY m.MarkaAdi
    ORDER BY UrunSayisi DESC, OrtalamaFiyat DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Rapor_EnCokSatanUrunler
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        u.Id,
        u.ParcaKodu,
        u.UrunAdi,
        k.KategoriAd,
        m.MarkaAdi,
        SUM(sd.Adet) AS ToplamSatilanAdet,
        SUM(sd.AraToplam) AS ToplamSatisTutari,
        u.StokMiktari AS KalanStok
    FROM dbo.SiparisDetay sd
    INNER JOIN dbo.Urunler u ON u.Id = sd.UrunId
    INNER JOIN dbo.Kategoriler k ON k.Id = u.KategoriId
    INNER JOIN dbo.Markalar m ON m.Id = u.MarkaId
    GROUP BY u.Id, u.ParcaKodu, u.UrunAdi, k.KategoriAd, m.MarkaAdi, u.StokMiktari
    ORDER BY ToplamSatilanAdet DESC, ToplamSatisTutari DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Rapor_KritikStokUrunler
    @Esik INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        u.Id,
        u.ParcaKodu,
        u.UrunAdi,
        k.KategoriAd,
        t.FirmaAdi AS Tedarikci,
        t.Telefon AS TedarikciTelefon,
        u.StokMiktari,
        u.Fiyat
    FROM dbo.Urunler u
    INNER JOIN dbo.Kategoriler k ON k.Id = u.KategoriId
    INNER JOIN dbo.Tedarikciler t ON t.Id = u.TedarikciId
    WHERE u.Durum = 1 AND u.StokMiktari <= @Esik
    ORDER BY u.StokMiktari ASC, u.UrunAdi;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Rapor_TedarikciBazliAnaliz
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        t.Id,
        t.FirmaAdi AS Tedarikci,
        t.Sehir,
        t.YetkiliAdSoyad,
        COUNT(u.Id) AS SaglananUrunSayisi,
        ISNULL(SUM(u.StokMiktari), 0) AS ToplamStok,
        ISNULL(SUM(u.Fiyat * u.StokMiktari), 0) AS ToplamStokDegeri
    FROM dbo.Tedarikciler t
    LEFT JOIN dbo.Urunler u ON u.TedarikciId = t.Id AND u.Durum = 1
    GROUP BY t.Id, t.FirmaAdi, t.Sehir, t.YetkiliAdSoyad
    ORDER BY ToplamStokDegeri DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Rapor_HicSiparisVermemisMusteriler
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        m.Id,
        m.AdSoyad,
        ISNULL(m.FirmaAdi, N'-') AS FirmaAdi,
        m.Eposta,
        m.Telefon,
        m.FirmaTuru,
        m.KayitTarihi
    FROM dbo.Musteriler m
    LEFT JOIN dbo.Siparisler s ON s.MusteriId = m.Id
    WHERE s.Id IS NULL
    ORDER BY m.KayitTarihi DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Rapor_AylikSatisOzeti
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        YEAR(SatisTarihi) AS Yil,
        MONTH(SatisTarihi) AS Ay,
        COUNT(*) AS FaturaSayisi,
        SUM(SatisTutari) AS BrutCiro,
        SUM(IndirimTutari) AS ToplamIndirim,
        SUM(NetTutar) AS NetCiro
    FROM dbo.Satislar
    GROUP BY YEAR(SatisTarihi), MONTH(SatisTarihi)
    ORDER BY Yil DESC, Ay DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Rapor_OdemeYontemiDagilimi
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        OdemeTuru,
        OdemeDurumu,
        COUNT(*) AS IslemSayisi,
        SUM(NetTutar) AS ToplamNetTutar,
        CAST(AVG(NetTutar) AS DECIMAL(18,2)) AS OrtalamaSepet
    FROM dbo.Satislar
    GROUP BY OdemeTuru, OdemeDurumu
    ORDER BY ToplamNetTutar DESC;
END
GO
