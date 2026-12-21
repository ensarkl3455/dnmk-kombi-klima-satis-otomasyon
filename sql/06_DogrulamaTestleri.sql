USE eticaretsql_vtys;
GO

SELECT
    (SELECT COUNT(*) FROM sys.tables) AS TabloSayisi,
    (SELECT COUNT(*) FROM sys.foreign_keys) AS ForeignKeySayisi,
    (SELECT COUNT(*) FROM sys.procedures WHERE is_ms_shipped = 0) AS StoredProcedureSayisi,
    (SELECT COUNT(*) FROM sys.triggers WHERE parent_id > 0) AS TriggerSayisi,
    (SELECT COUNT(*) FROM sys.indexes i INNER JOIN sys.tables t ON t.object_id = i.object_id WHERE i.is_primary_key = 0 AND i.is_unique_constraint = 0 AND i.name IS NOT NULL) AS AramaIndexSayisi;

SELECT t.name AS BaglantisizTablo
FROM sys.tables t
WHERE t.object_id NOT IN (SELECT parent_object_id FROM sys.foreign_keys)
  AND t.object_id NOT IN (SELECT referenced_object_id FROM sys.foreign_keys);

BEGIN TRANSACTION;
    DECLARE @KatId INT = (SELECT TOP 1 Id FROM dbo.Kategoriler);
    DECLARE @MarId INT = (SELECT TOP 1 Id FROM dbo.Markalar);
    DECLARE @TedId INT = (SELECT TOP 1 Id FROM dbo.Tedarikciler);
    DECLARE @YeniUrun TABLE (YeniId INT);

    INSERT INTO @YeniUrun EXEC dbo.sp_Urun_Ekle @KatId, @MarId, @TedId, N'Test Ürünü', N'TEST-TRG-999', N'Test', 500.00, N'TRY', 20, 15, 0, N'Kombi', NULL, N'Test';
    DECLARE @TestUrunId INT = (SELECT TOP 1 YeniId FROM @YeniUrun);

    EXEC dbo.sp_Urun_Sil @TestUrunId;

    SELECT Id, UrunAdi, Durum AS SoftDeleteDurumu
    FROM dbo.Urunler WHERE Id = @TestUrunId;
ROLLBACK TRANSACTION;

BEGIN TRANSACTION;
    DECLARE @TestSiparisId INT = (SELECT TOP 1 Id FROM dbo.Siparisler);
    DECLARE @TestStokUrunId INT = (SELECT TOP 1 Id FROM dbo.Urunler WHERE StokMiktari >= 5);
    DECLARE @OncekiStok INT = (SELECT StokMiktari FROM dbo.Urunler WHERE Id = @TestStokUrunId);

    DECLARE @YeniDetay TABLE (YeniId INT);
    INSERT INTO @YeniDetay EXEC dbo.sp_SiparisDetay_Ekle @TestSiparisId, @TestStokUrunId, 2, 100.00;
    DECLARE @DetayId INT = (SELECT TOP 1 YeniId FROM @YeniDetay);
    DECLARE @SonrakiStok INT = (SELECT StokMiktari FROM dbo.Urunler WHERE Id = @TestStokUrunId);

    EXEC dbo.sp_SiparisDetay_Sil @DetayId;
    DECLARE @IadeSonrasiStok INT = (SELECT StokMiktari FROM dbo.Urunler WHERE Id = @TestStokUrunId);

    SELECT @OncekiStok AS OncekiStok, @SonrakiStok AS EklemeSonrasiStok, @IadeSonrasiStok AS SilmeIadeSonrasiStok;
ROLLBACK TRANSACTION;
GO
