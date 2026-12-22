USE eticaretsql_vtys;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Urunler_UrunAdi' AND object_id = OBJECT_ID(N'dbo.Urunler'))
    CREATE NONCLUSTERED INDEX IX_Urunler_UrunAdi ON dbo.Urunler (UrunAdi) INCLUDE (ParcaKodu, Fiyat, StokMiktari, Durum);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Urunler_KategoriId_Durum' AND object_id = OBJECT_ID(N'dbo.Urunler'))
    CREATE NONCLUSTERED INDEX IX_Urunler_KategoriId_Durum ON dbo.Urunler (KategoriId, Durum) INCLUDE (UrunAdi, Fiyat, StokMiktari);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Musteriler_AdSoyad' AND object_id = OBJECT_ID(N'dbo.Musteriler'))
    CREATE NONCLUSTERED INDEX IX_Musteriler_AdSoyad ON dbo.Musteriler (AdSoyad) INCLUDE (FirmaAdi, Eposta, Telefon);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Musteriler_FirmaAdi' AND object_id = OBJECT_ID(N'dbo.Musteriler'))
    CREATE NONCLUSTERED INDEX IX_Musteriler_FirmaAdi ON dbo.Musteriler (FirmaAdi) INCLUDE (AdSoyad, VergiNo);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Tedarikciler_FirmaAdi_Sehir' AND object_id = OBJECT_ID(N'dbo.Tedarikciler'))
    CREATE NONCLUSTERED INDEX IX_Tedarikciler_FirmaAdi_Sehir ON dbo.Tedarikciler (FirmaAdi, Sehir) INCLUDE (YetkiliAdSoyad, Telefon);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Siparisler_MusteriId_Tarih' AND object_id = OBJECT_ID(N'dbo.Siparisler'))
    CREATE NONCLUSTERED INDEX IX_Siparisler_MusteriId_Tarih ON dbo.Siparisler (MusteriId, SiparisTarihi DESC) INCLUDE (SiparisNo, ToplamTutar, Durum);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Siparisler_Durum' AND object_id = OBJECT_ID(N'dbo.Siparisler'))
    CREATE NONCLUSTERED INDEX IX_Siparisler_Durum ON dbo.Siparisler (Durum) INCLUDE (SiparisNo, ToplamTutar, SiparisTarihi);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Kategoriler_Tur_KategoriAd' AND object_id = OBJECT_ID(N'dbo.Kategoriler'))
    CREATE NONCLUSTERED INDEX IX_Kategoriler_Tur_KategoriAd ON dbo.Kategoriler (Tur, KategoriAd);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_GirisLoglari_Tarih' AND object_id = OBJECT_ID(N'dbo.GirisLoglari'))
    CREATE NONCLUSTERED INDEX IX_GirisLoglari_Tarih ON dbo.GirisLoglari (Tarih DESC) INCLUDE (Eposta, Basarili);
GO

CREATE OR ALTER TRIGGER dbo.trg_Urunler_AfterInsert
ON dbo.Urunler
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.StokHareketLog (UrunId, TabloAdi, IslemTuru, EskiStok, YeniStok, EskiFiyat, YeniFiyat, Aciklama)
    SELECT
        i.Id,
        N'Urunler',
        N'Ekleme',
        0,
        i.StokMiktari,
        NULL,
        i.Fiyat,
        N'Yeni ürün eklendi: ' + i.UrunAdi + N' (' + i.ParcaKodu + N')'
    FROM inserted i;
END
GO

CREATE OR ALTER TRIGGER dbo.trg_Urunler_AfterUpdate
ON dbo.Urunler
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.StokHareketLog (UrunId, TabloAdi, IslemTuru, EskiStok, YeniStok, EskiFiyat, YeniFiyat, Aciklama)
    SELECT
        i.Id,
        N'Urunler',
        N'Güncelleme',
        d.StokMiktari,
        i.StokMiktari,
        d.Fiyat,
        i.Fiyat,
        N'Ürün güncellendi: ' + i.UrunAdi +
        CASE WHEN d.StokMiktari <> i.StokMiktari THEN N' | Stok: ' + CAST(d.StokMiktari AS NVARCHAR(20)) + N' -> ' + CAST(i.StokMiktari AS NVARCHAR(20)) ELSE N'' END +
        CASE WHEN d.Fiyat <> i.Fiyat THEN N' | Fiyat: ' + CAST(d.Fiyat AS NVARCHAR(30)) + N' -> ' + CAST(i.Fiyat AS NVARCHAR(30)) ELSE N'' END +
        CASE WHEN d.Durum <> i.Durum THEN N' | Durum: ' + CASE WHEN i.Durum = 1 THEN N'Aktif' ELSE N'Pasif' END ELSE N'' END
    FROM inserted i
    INNER JOIN deleted d ON d.Id = i.Id
    WHERE d.StokMiktari <> i.StokMiktari
       OR d.Fiyat <> i.Fiyat
       OR d.Durum <> i.Durum
       OR d.UrunAdi <> i.UrunAdi;
END
GO

CREATE OR ALTER TRIGGER dbo.trg_Urunler_InsteadOfDelete
ON dbo.Urunler
INSTEAD OF DELETE
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE u
    SET u.Durum = 0
    FROM dbo.Urunler u
    INNER JOIN deleted d ON d.Id = u.Id;

    INSERT INTO dbo.StokHareketLog (UrunId, TabloAdi, IslemTuru, EskiStok, YeniStok, EskiFiyat, YeniFiyat, Aciklama)
    SELECT
        d.Id,
        N'Urunler',
        N'Pasife Alma',
        d.StokMiktari,
        d.StokMiktari,
        d.Fiyat,
        d.Fiyat,
        N'Ürün arşivlenerek pasife alındı: ' + d.UrunAdi
    FROM deleted d;
END
GO

CREATE OR ALTER TRIGGER dbo.trg_SiparisDetay_AfterInsert
ON dbo.SiparisDetay
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM dbo.Urunler u
        INNER JOIN (SELECT UrunId, SUM(Adet) AS ToplamAdet FROM inserted GROUP BY UrunId) i ON i.UrunId = u.Id
        WHERE u.StokMiktari < i.ToplamAdet
    )
    BEGIN
        RAISERROR(N'Yetersiz stok! Sipariş kalemi eklenemedi.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END

    UPDATE u
    SET u.StokMiktari = u.StokMiktari - i.ToplamAdet
    FROM dbo.Urunler u
    INNER JOIN (SELECT UrunId, SUM(Adet) AS ToplamAdet FROM inserted GROUP BY UrunId) i ON i.UrunId = u.Id;

    UPDATE s
    SET s.ToplamTutar = ISNULL((SELECT SUM(sd.AraToplam) FROM dbo.SiparisDetay sd WHERE sd.SiparisId = s.Id), 0)
    FROM dbo.Siparisler s
    WHERE s.Id IN (SELECT DISTINCT SiparisId FROM inserted);

    INSERT INTO dbo.StokHareketLog (UrunId, TabloAdi, IslemTuru, Aciklama)
    SELECT
        i.UrunId,
        N'SiparisDetay',
        N'Sipariş Çıkışı',
        N'Sipariş #' + CAST(i.SiparisId AS NVARCHAR(20)) + N' için ' + CAST(i.Adet AS NVARCHAR(20)) + N' adet stoktan düşüldü.'
    FROM inserted i;
END
GO

CREATE OR ALTER TRIGGER dbo.trg_SiparisDetay_AfterUpdate
ON dbo.SiparisDetay
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE u
    SET u.StokMiktari = u.StokMiktari + d.EskiAdet
    FROM dbo.Urunler u
    INNER JOIN (SELECT UrunId, SUM(Adet) AS EskiAdet FROM deleted GROUP BY UrunId) d ON d.UrunId = u.Id;

    IF EXISTS (
        SELECT 1
        FROM dbo.Urunler u
        INNER JOIN (SELECT UrunId, SUM(Adet) AS YeniAdet FROM inserted GROUP BY UrunId) i ON i.UrunId = u.Id
        WHERE u.StokMiktari < i.YeniAdet
    )
    BEGIN
        RAISERROR(N'Güncelleme için yeterli stok bulunmuyor!', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END

    UPDATE u
    SET u.StokMiktari = u.StokMiktari - i.YeniAdet
    FROM dbo.Urunler u
    INNER JOIN (SELECT UrunId, SUM(Adet) AS YeniAdet FROM inserted GROUP BY UrunId) i ON i.UrunId = u.Id;

    UPDATE s
    SET s.ToplamTutar = ISNULL((SELECT SUM(sd.AraToplam) FROM dbo.SiparisDetay sd WHERE sd.SiparisId = s.Id), 0)
    FROM dbo.Siparisler s
    WHERE s.Id IN (SELECT SiparisId FROM inserted UNION SELECT SiparisId FROM deleted);

    INSERT INTO dbo.StokHareketLog (UrunId, TabloAdi, IslemTuru, Aciklama)
    SELECT
        i.UrunId,
        N'SiparisDetay',
        N'Sipariş Güncelleme',
        N'Sipariş #' + CAST(i.SiparisId AS NVARCHAR(20)) + N' kalem adedi güncellendi: ' + CAST(d.Adet AS NVARCHAR(20)) + N' -> ' + CAST(i.Adet AS NVARCHAR(20))
    FROM inserted i
    INNER JOIN deleted d ON d.Id = i.Id;
END
GO

CREATE OR ALTER TRIGGER dbo.trg_SiparisDetay_AfterDelete
ON dbo.SiparisDetay
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE u
    SET u.StokMiktari = u.StokMiktari + d.ToplamAdet
    FROM dbo.Urunler u
    INNER JOIN (SELECT UrunId, SUM(Adet) AS ToplamAdet FROM deleted GROUP BY UrunId) d ON d.UrunId = u.Id;

    UPDATE s
    SET s.ToplamTutar = ISNULL((SELECT SUM(sd.AraToplam) FROM dbo.SiparisDetay sd WHERE sd.SiparisId = s.Id), 0)
    FROM dbo.Siparisler s
    WHERE s.Id IN (SELECT DISTINCT SiparisId FROM deleted);

    INSERT INTO dbo.StokHareketLog (UrunId, TabloAdi, IslemTuru, Aciklama)
    SELECT
        d.UrunId,
        N'SiparisDetay',
        N'Stok İadesi',
        N'Sipariş #' + CAST(d.SiparisId AS NVARCHAR(20)) + N' kalemi silindi, ' + CAST(d.Adet AS NVARCHAR(20)) + N' adet stoğa iade edildi.'
    FROM deleted d;
END
GO

CREATE OR ALTER TRIGGER dbo.trg_Satislar_AfterInsert
ON dbo.Satislar
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE sp
    SET sp.Durum = N'Teslim Edildi'
    FROM dbo.Siparisler sp
    INNER JOIN inserted i ON i.SiparisId = sp.Id
    WHERE i.OdemeDurumu = N'Ödendi';

    INSERT INTO dbo.StokHareketLog (UrunId, TabloAdi, IslemTuru, YeniFiyat, Aciklama)
    SELECT
        NULL,
        N'Satislar',
        N'Satış Kaydı',
        i.NetTutar,
        N'Yeni satış faturası oluşturuldu: ' + i.FaturaNo + N' (Sipariş #' + CAST(i.SiparisId AS NVARCHAR(20)) + N')'
    FROM inserted i;
END
GO

CREATE OR ALTER TRIGGER dbo.trg_Satislar_AfterUpdate
ON dbo.Satislar
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE sp
    SET sp.Durum = CASE
        WHEN i.OdemeDurumu = N'İade' THEN N'İade Onaylandı'
        WHEN i.OdemeDurumu = N'İptal' THEN N'İptal Edildi'
        WHEN i.OdemeDurumu = N'Ödendi' THEN N'Teslim Edildi'
        ELSE sp.Durum
    END
    FROM dbo.Siparisler sp
    INNER JOIN inserted i ON i.SiparisId = sp.Id;

    INSERT INTO dbo.StokHareketLog (UrunId, TabloAdi, IslemTuru, EskiFiyat, YeniFiyat, Aciklama)
    SELECT
        NULL,
        N'Satislar',
        N'Satış Güncelleme',
        d.NetTutar,
        i.NetTutar,
        N'Satış güncellendi: ' + i.FaturaNo + N' (' + d.OdemeDurumu + N' -> ' + i.OdemeDurumu + N')'
    FROM inserted i
    INNER JOIN deleted d ON d.Id = i.Id;
END
GO

CREATE OR ALTER TRIGGER dbo.trg_Satislar_AfterDelete
ON dbo.Satislar
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE sp
    SET sp.Durum = N'Hazırlanıyor'
    FROM dbo.Siparisler sp
    INNER JOIN deleted d ON d.SiparisId = sp.Id;

    INSERT INTO dbo.StokHareketLog (UrunId, TabloAdi, IslemTuru, EskiFiyat, Aciklama)
    SELECT
        NULL,
        N'Satislar',
        N'Satış Silme',
        d.NetTutar,
        N'Satış faturası silindi: ' + d.FaturaNo + N' (Sipariş #' + CAST(d.SiparisId AS NVARCHAR(20)) + N')'
    FROM deleted d;
END
GO
