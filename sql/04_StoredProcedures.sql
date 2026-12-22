USE eticaretsql_vtys;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Kullanici_GirisGetir
    @Eposta NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, AdSoyad, Eposta, Sifre, Rol, Telefon, Adres, FirmaAdi, VergiDairesi, VergiNo, FirmaTuru, YetkiliServisMarkalari, IskontoOrani, Onaylandi, Durum, KayitTarihi
    FROM dbo.Musteriler
    WHERE Eposta = LTRIM(RTRIM(@Eposta));
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Kullanici_SifreGuncelle
    @Id    INT,
    @Sifre NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Musteriler SET Sifre = @Sifre WHERE Id = @Id;
    SELECT @@ROWCOUNT AS EtkilenenSatir;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Kullanici_ProfilGuncelle
    @Id           INT,
    @AdSoyad      NVARCHAR(100),
    @FirmaAdi     NVARCHAR(200) = NULL,
    @VergiDairesi NVARCHAR(100) = NULL,
    @VergiNo      NVARCHAR(50)  = NULL,
    @Telefon      NVARCHAR(25)  = NULL,
    @Adres        NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Musteriler
    SET AdSoyad = LTRIM(RTRIM(@AdSoyad)),
        FirmaAdi = @FirmaAdi,
        VergiDairesi = @VergiDairesi,
        VergiNo = @VergiNo,
        Telefon = @Telefon,
        Adres = @Adres
    WHERE Id = @Id;
    SELECT @@ROWCOUNT AS EtkilenenSatir;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Musteri_KayitOl
    @AdSoyad                NVARCHAR(100),
    @Eposta                 NVARCHAR(100),
    @Sifre                  NVARCHAR(200),
    @Telefon                NVARCHAR(25),
    @Adres                  NVARCHAR(500),
    @FirmaAdi               NVARCHAR(200),
    @VergiDairesi           NVARCHAR(100),
    @VergiNo                NVARCHAR(50),
    @FirmaTuru              NVARCHAR(100),
    @YetkiliServisMarkalari NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Musteriler (AdSoyad, Eposta, Sifre, Rol, Telefon, Adres, FirmaAdi, VergiDairesi, VergiNo, FirmaTuru, YetkiliServisMarkalari, Onaylandi, Durum)
    VALUES (LTRIM(RTRIM(@AdSoyad)), LTRIM(RTRIM(@Eposta)), @Sifre, N'Musteri', @Telefon, @Adres, @FirmaAdi, @VergiDairesi, @VergiNo, @FirmaTuru, @YetkiliServisMarkalari, 0, 1);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniId;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_GirisLog_Ekle
    @MusteriId  INT           = NULL,
    @Eposta     NVARCHAR(150),
    @AdSoyad    NVARCHAR(150) = NULL,
    @Basarili   BIT,
    @HataMesaji NVARCHAR(250) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.GirisLoglari (MusteriId, Eposta, AdSoyad, Basarili, HataMesaji)
    VALUES (@MusteriId, @Eposta, @AdSoyad, @Basarili, @HataMesaji);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniId;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_GirisLog_Listele
    @Top INT = 100
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (@Top) Id, MusteriId, Eposta, AdSoyad, Basarili, HataMesaji, Tarih
    FROM dbo.GirisLoglari
    ORDER BY Id DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Kategori_Listele
    @Arama NVARCHAR(100) = NULL,
    @Tur   NVARCHAR(50)  = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        k.Id,
        k.KategoriAd,
        k.Tur,
        k.Aciklama,
        k.ResimYolu,
        k.IskontoOrani,
        COUNT(u.Id) AS UrunSayisi,
        k.OlusturmaTarihi
    FROM dbo.Kategoriler k
    LEFT JOIN dbo.Urunler u ON u.KategoriId = k.Id AND u.Durum = 1
    WHERE (@Arama IS NULL OR LTRIM(RTRIM(@Arama)) = N'' OR k.KategoriAd LIKE N'%' + @Arama + N'%')
      AND (@Tur   IS NULL OR LTRIM(RTRIM(@Tur))   = N'' OR @Tur = N'Tümü' OR k.Tur = @Tur)
    GROUP BY k.Id, k.KategoriAd, k.Tur, k.Aciklama, k.ResimYolu, k.IskontoOrani, k.OlusturmaTarihi
    ORDER BY k.Tur, k.KategoriAd;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Kategori_Ekle
    @KategoriAd   NVARCHAR(100),
    @Tur          NVARCHAR(50)  = N'Kombi',
    @Aciklama     NVARCHAR(250) = NULL,
    @ResimYolu    NVARCHAR(500) = NULL,
    @IskontoOrani INT           = 0
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Kategoriler (KategoriAd, Tur, Aciklama, ResimYolu, IskontoOrani)
    VALUES (LTRIM(RTRIM(@KategoriAd)), ISNULL(NULLIF(@Tur, N''), N'Kombi'), @Aciklama, @ResimYolu, ISNULL(@IskontoOrani, 0));
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniId;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Kategori_Guncelle
    @Id           INT,
    @KategoriAd   NVARCHAR(100),
    @Tur          NVARCHAR(50),
    @Aciklama     NVARCHAR(250) = NULL,
    @ResimYolu    NVARCHAR(500) = NULL,
    @IskontoOrani INT           = 0
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Kategoriler
    SET KategoriAd = LTRIM(RTRIM(@KategoriAd)),
        Tur = @Tur,
        Aciklama = @Aciklama,
        ResimYolu = CASE WHEN @ResimYolu IS NULL THEN ResimYolu ELSE NULLIF(LTRIM(RTRIM(@ResimYolu)), N'') END,
        IskontoOrani = ISNULL(@IskontoOrani, 0)
    WHERE Id = @Id;
    SELECT @@ROWCOUNT AS EtkilenenSatir;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Kategori_Sil
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Kategoriler WHERE Id = @Id;
    SELECT @@ROWCOUNT AS EtkilenenSatir;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Marka_Listele
    @Arama NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        m.Id,
        m.MarkaAdi,
        m.LogoResim,
        m.Sira,
        COUNT(u.Id) AS UrunSayisi,
        m.OlusturmaTarihi
    FROM dbo.Markalar m
    LEFT JOIN dbo.Urunler u ON u.MarkaId = m.Id AND u.Durum = 1
    WHERE (@Arama IS NULL OR LTRIM(RTRIM(@Arama)) = N'' OR m.MarkaAdi LIKE N'%' + @Arama + N'%')
    GROUP BY m.Id, m.MarkaAdi, m.LogoResim, m.Sira, m.OlusturmaTarihi
    ORDER BY m.Sira, m.MarkaAdi;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Marka_Ekle
    @MarkaAdi  NVARCHAR(100),
    @LogoResim NVARCHAR(500) = NULL,
    @Sira      INT           = 0
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Markalar (MarkaAdi, LogoResim, Sira) VALUES (LTRIM(RTRIM(@MarkaAdi)), @LogoResim, ISNULL(@Sira, 0));
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniId;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Marka_Guncelle
    @Id        INT,
    @MarkaAdi  NVARCHAR(100),
    @LogoResim NVARCHAR(500) = NULL,
    @Sira      INT           = 0
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Markalar
    SET MarkaAdi = LTRIM(RTRIM(@MarkaAdi)),
        LogoResim = CASE WHEN @LogoResim IS NULL THEN LogoResim ELSE NULLIF(LTRIM(RTRIM(@LogoResim)), N'') END,
        Sira = ISNULL(@Sira, 0)
    WHERE Id = @Id;
    SELECT @@ROWCOUNT AS EtkilenenSatir;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Marka_Sil
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Markalar WHERE Id = @Id;
    SELECT @@ROWCOUNT AS EtkilenenSatir;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Tedarikci_Listele
    @Arama NVARCHAR(150) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        t.Id,
        t.FirmaAdi,
        t.YetkiliAdSoyad,
        t.Telefon,
        t.Eposta,
        t.Sehir,
        t.Adres,
        t.Durum,
        COUNT(u.Id) AS UrunSayisi,
        t.KayitTarihi
    FROM dbo.Tedarikciler t
    LEFT JOIN dbo.Urunler u ON u.TedarikciId = t.Id AND u.Durum = 1
    WHERE (@Arama IS NULL OR LTRIM(RTRIM(@Arama)) = N''
           OR t.FirmaAdi LIKE N'%' + @Arama + N'%'
           OR t.Sehir LIKE N'%' + @Arama + N'%'
           OR t.YetkiliAdSoyad LIKE N'%' + @Arama + N'%')
    GROUP BY t.Id, t.FirmaAdi, t.YetkiliAdSoyad, t.Telefon, t.Eposta, t.Sehir, t.Adres, t.Durum, t.KayitTarihi
    ORDER BY t.FirmaAdi;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Tedarikci_Ekle
    @FirmaAdi       NVARCHAR(150),
    @YetkiliAdSoyad NVARCHAR(100),
    @Telefon        NVARCHAR(25),
    @Eposta         NVARCHAR(100),
    @Sehir          NVARCHAR(50),
    @Adres          NVARCHAR(300) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Tedarikciler (FirmaAdi, YetkiliAdSoyad, Telefon, Eposta, Sehir, Adres)
    VALUES (LTRIM(RTRIM(@FirmaAdi)), LTRIM(RTRIM(@YetkiliAdSoyad)), LTRIM(RTRIM(@Telefon)), LTRIM(RTRIM(@Eposta)), LTRIM(RTRIM(@Sehir)), @Adres);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniId;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Tedarikci_Guncelle
    @Id             INT,
    @FirmaAdi       NVARCHAR(150),
    @YetkiliAdSoyad NVARCHAR(100),
    @Telefon        NVARCHAR(25),
    @Eposta         NVARCHAR(100),
    @Sehir          NVARCHAR(50),
    @Adres          NVARCHAR(300) = NULL,
    @Durum          BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Tedarikciler
    SET FirmaAdi = LTRIM(RTRIM(@FirmaAdi)),
        YetkiliAdSoyad = LTRIM(RTRIM(@YetkiliAdSoyad)),
        Telefon = LTRIM(RTRIM(@Telefon)),
        Eposta = LTRIM(RTRIM(@Eposta)),
        Sehir = LTRIM(RTRIM(@Sehir)),
        Adres = @Adres,
        Durum = @Durum
    WHERE Id = @Id;
    SELECT @@ROWCOUNT AS EtkilenenSatir;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Tedarikci_Sil
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Tedarikciler WHERE Id = @Id;
    SELECT @@ROWCOUNT AS EtkilenenSatir;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Musteri_Listele
    @Arama NVARCHAR(150) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        m.Id,
        m.AdSoyad,
        m.FirmaAdi,
        m.Eposta,
        m.Telefon,
        m.Rol,
        m.FirmaTuru,
        m.VergiDairesi,
        m.VergiNo,
        m.IskontoOrani,
        m.Onaylandi,
        m.Adres,
        m.Durum,
        m.KayitTarihi
    FROM dbo.Musteriler m
    WHERE (@Arama IS NULL OR LTRIM(RTRIM(@Arama)) = N''
           OR m.AdSoyad LIKE N'%' + @Arama + N'%'
           OR m.FirmaAdi LIKE N'%' + @Arama + N'%'
           OR m.Eposta LIKE N'%' + @Arama + N'%')
    ORDER BY m.Id DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Musteri_Ekle
    @AdSoyad      NVARCHAR(100),
    @Eposta       NVARCHAR(100),
    @Sifre        NVARCHAR(200) = N'Musteri123!',
    @Rol          NVARCHAR(20)  = N'Musteri',
    @Telefon      NVARCHAR(25)  = NULL,
    @Adres        NVARCHAR(500) = NULL,
    @FirmaAdi     NVARCHAR(200) = NULL,
    @VergiDairesi NVARCHAR(100) = NULL,
    @VergiNo      NVARCHAR(50)  = NULL,
    @FirmaTuru    NVARCHAR(100) = NULL,
    @IskontoOrani INT           = 0,
    @Onaylandi    BIT           = 1
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Musteriler (AdSoyad, Eposta, Sifre, Rol, Telefon, Adres, FirmaAdi, VergiDairesi, VergiNo, FirmaTuru, IskontoOrani, Onaylandi)
    VALUES (LTRIM(RTRIM(@AdSoyad)), LTRIM(RTRIM(@Eposta)), ISNULL(NULLIF(@Sifre, N''), N'Musteri123!'), ISNULL(NULLIF(@Rol, N''), N'Musteri'), @Telefon, @Adres, @FirmaAdi, @VergiDairesi, @VergiNo, @FirmaTuru, ISNULL(@IskontoOrani, 0), @Onaylandi);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniId;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Musteri_Guncelle
    @Id           INT,
    @AdSoyad      NVARCHAR(100),
    @Eposta       NVARCHAR(100),
    @Rol          NVARCHAR(20),
    @Telefon      NVARCHAR(25)  = NULL,
    @Adres        NVARCHAR(500) = NULL,
    @FirmaAdi     NVARCHAR(200) = NULL,
    @VergiDairesi NVARCHAR(100) = NULL,
    @VergiNo      NVARCHAR(50)  = NULL,
    @FirmaTuru    NVARCHAR(100) = NULL,
    @IskontoOrani INT           = 0,
    @Onaylandi    BIT           = 1,
    @Durum        BIT           = 1
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.Musteriler WHERE Id = @Id AND (Id = 1 OR LOWER(Eposta) = N'dinamikteknik919@gmail.com'))
    BEGIN
        IF @Onaylandi = 0 OR @Durum = 0 OR LOWER(ISNULL(@Rol, N'')) <> N'admin'
        BEGIN
            RAISERROR(N'Ana yönetici hesabının onayı, aktifliği veya yönetici yetkisi kaldırılamaz!', 16, 1);
            RETURN;
        END
        SET @Rol = N'Admin';
        SET @Onaylandi = 1;
        SET @Durum = 1;
    END

    UPDATE dbo.Musteriler
    SET AdSoyad = LTRIM(RTRIM(@AdSoyad)),
        Eposta = LTRIM(RTRIM(@Eposta)),
        Rol = @Rol,
        Telefon = @Telefon,
        Adres = @Adres,
        FirmaAdi = @FirmaAdi,
        VergiDairesi = @VergiDairesi,
        VergiNo = @VergiNo,
        FirmaTuru = @FirmaTuru,
        IskontoOrani = ISNULL(@IskontoOrani, 0),
        Onaylandi = @Onaylandi,
        Durum = @Durum
    WHERE Id = @Id;
    SELECT @@ROWCOUNT AS EtkilenenSatir;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Musteri_OnayDegistir
    @Id        INT,
    @Onaylandi BIT
AS
BEGIN
    SET NOCOUNT ON;
    IF @Onaylandi = 0 AND EXISTS (SELECT 1 FROM dbo.Musteriler WHERE Id = @Id AND (Id = 1 OR LOWER(Eposta) = N'dinamikteknik919@gmail.com'))
    BEGIN
        RAISERROR(N'Ana yönetici hesabının onayı hiçbir şekilde kaldırılamaz!', 16, 1);
        RETURN;
    END

    UPDATE dbo.Musteriler SET Onaylandi = @Onaylandi WHERE Id = @Id;
    SELECT @@ROWCOUNT AS EtkilenenSatir;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Musteri_Sil
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.Musteriler WHERE Id = @Id AND (Id = 1 OR LOWER(Eposta) = N'dinamikteknik919@gmail.com'))
    BEGIN
        RAISERROR(N'Ana yönetici hesabı silinemez!', 16, 1);
        RETURN;
    END

    DELETE FROM dbo.Musteriler WHERE Id = @Id;
    SELECT @@ROWCOUNT AS EtkilenenSatir;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Urun_Listele
    @Arama          NVARCHAR(150) = NULL,
    @KategoriId     INT           = NULL,
    @MarkaId        INT           = NULL,
    @UrunTuru       NVARCHAR(50)  = NULL,
    @SadeceAktifler BIT           = 0,
    @SadeceStokta   BIT           = 0
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        u.Id,
        u.ParcaKodu,
        u.UrunAdi,
        u.KategoriId,
        k.KategoriAd,
        k.IskontoOrani AS KategoriIskonto,
        u.MarkaId,
        m.MarkaAdi,
        u.TedarikciId,
        t.FirmaAdi AS TedarikciAdi,
        u.ModelUyumluluk,
        u.Fiyat,
        u.ParaBirimi,
        u.KdvOrani,
        u.StokMiktari,
        u.IskontoOrani,
        u.UrunTuru,
        u.FotografYolu,
        u.CokGiden,
        u.AnaSayfadaGoster,
        u.Durum,
        u.Aciklama,
        u.EklenmeTarihi
    FROM dbo.Urunler u
    INNER JOIN dbo.Kategoriler k  ON k.Id = u.KategoriId
    INNER JOIN dbo.Markalar m     ON m.Id = u.MarkaId
    INNER JOIN dbo.Tedarikciler t ON t.Id = u.TedarikciId
    WHERE (@Arama IS NULL OR LTRIM(RTRIM(@Arama)) = N''
           OR u.UrunAdi LIKE N'%' + @Arama + N'%'
           OR u.ParcaKodu LIKE N'%' + @Arama + N'%'
           OR m.MarkaAdi LIKE N'%' + @Arama + N'%'
           OR k.KategoriAd LIKE N'%' + @Arama + N'%')
      AND (@KategoriId IS NULL OR @KategoriId = 0 OR u.KategoriId = @KategoriId)
      AND (@MarkaId    IS NULL OR @MarkaId    = 0 OR u.MarkaId    = @MarkaId)
      AND (@UrunTuru   IS NULL OR LTRIM(RTRIM(@UrunTuru)) = N'' OR @UrunTuru = N'Tümü' OR u.UrunTuru = @UrunTuru)
      AND (@SadeceAktifler = 0 OR u.Durum = 1)
      AND (@SadeceStokta   = 0 OR u.StokMiktari > 0)
    ORDER BY u.Durum DESC, u.CokGiden DESC, u.Id DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Urun_Ekle
    @KategoriId     INT,
    @MarkaId        INT,
    @TedarikciId    INT,
    @UrunAdi        NVARCHAR(200),
    @ParcaKodu      NVARCHAR(50),
    @ModelUyumluluk NVARCHAR(200) = NULL,
    @Fiyat          DECIMAL(18,2),
    @ParaBirimi     NVARCHAR(10)  = N'TRY',
    @KdvOrani       INT           = 20,
    @StokMiktari    INT           = 0,
    @IskontoOrani   INT           = 0,
    @UrunTuru       NVARCHAR(50)  = N'Kombi',
    @FotografYolu   NVARCHAR(500) = NULL,
    @Aciklama       NVARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Urunler (KategoriId, MarkaId, TedarikciId, UrunAdi, ParcaKodu, ModelUyumluluk, Fiyat, ParaBirimi, KdvOrani, StokMiktari, IskontoOrani, UrunTuru, FotografYolu, Aciklama, Durum)
    VALUES (@KategoriId, @MarkaId, @TedarikciId, LTRIM(RTRIM(@UrunAdi)), LTRIM(RTRIM(@ParcaKodu)), @ModelUyumluluk, @Fiyat, @ParaBirimi, @KdvOrani, @StokMiktari, ISNULL(@IskontoOrani, 0), @UrunTuru, @FotografYolu, @Aciklama, 1);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniId;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Urun_Guncelle
    @Id             INT,
    @KategoriId     INT,
    @MarkaId        INT,
    @TedarikciId    INT,
    @UrunAdi        NVARCHAR(200),
    @ParcaKodu      NVARCHAR(50),
    @ModelUyumluluk NVARCHAR(200) = NULL,
    @Fiyat          DECIMAL(18,2),
    @ParaBirimi     NVARCHAR(10)  = N'TRY',
    @KdvOrani       INT           = 20,
    @StokMiktari    INT           = 0,
    @IskontoOrani   INT           = 0,
    @UrunTuru       NVARCHAR(50)  = N'Kombi',
    @FotografYolu   NVARCHAR(500) = NULL,
    @Aciklama       NVARCHAR(MAX) = NULL,
    @Durum          BIT           = 1
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Urunler
    SET KategoriId = @KategoriId,
        MarkaId = @MarkaId,
        TedarikciId = @TedarikciId,
        UrunAdi = LTRIM(RTRIM(@UrunAdi)),
        ParcaKodu = LTRIM(RTRIM(@ParcaKodu)),
        ModelUyumluluk = @ModelUyumluluk,
        Fiyat = @Fiyat,
        ParaBirimi = @ParaBirimi,
        KdvOrani = @KdvOrani,
        StokMiktari = @StokMiktari,
        IskontoOrani = ISNULL(@IskontoOrani, 0),
        UrunTuru = @UrunTuru,
        FotografYolu = COALESCE(@FotografYolu, FotografYolu),
        Aciklama = @Aciklama,
        Durum = @Durum
    WHERE Id = @Id;
    SELECT @@ROWCOUNT AS EtkilenenSatir;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Urun_Sil
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Urunler WHERE Id = @Id;
    SELECT @@ROWCOUNT AS EtkilenenSatir;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Urun_AktifEt
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Urunler SET Durum = 1 WHERE Id = @Id;
    SELECT @@ROWCOUNT AS EtkilenenSatir;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Sepet_Listele
    @MusteriId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        s.Id AS SepetId,
        s.MusteriId,
        s.UrunId,
        u.ParcaKodu,
        u.UrunAdi,
        u.KategoriId,
        m.MarkaAdi,
        u.Fiyat,
        u.ParaBirimi,
        u.StokMiktari,
        u.FotografYolu,
        u.IskontoOrani AS UrunIskonto,
        k.IskontoOrani AS KategoriIskonto,
        s.Adet,
        s.EklenmeTarihi
    FROM dbo.Sepet s
    INNER JOIN dbo.Urunler u     ON u.Id = s.UrunId
    INNER JOIN dbo.Kategoriler k ON k.Id = u.KategoriId
    INNER JOIN dbo.Markalar m    ON m.Id = u.MarkaId
    WHERE s.MusteriId = @MusteriId
    ORDER BY s.Id DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Sepet_Ekle
    @MusteriId INT,
    @UrunId    INT,
    @Adet      INT = 1
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Stok INT = ISNULL((SELECT StokMiktari FROM dbo.Urunler WHERE Id = @UrunId AND Durum = 1), 0);
    IF @Stok < @Adet
    BEGIN
        RAISERROR(N'Stokta yeterli ürün bulunmuyor.', 16, 1);
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.Sepet WHERE MusteriId = @MusteriId AND UrunId = @UrunId)
    BEGIN
        DECLARE @Mevcut INT = (SELECT Adet FROM dbo.Sepet WHERE MusteriId = @MusteriId AND UrunId = @UrunId);
        IF (@Mevcut + @Adet) > @Stok
        BEGIN
            RAISERROR(N'Sepet adedi mevcut stok miktarını aşamaz.', 16, 1);
            RETURN;
        END
        UPDATE dbo.Sepet SET Adet = Adet + @Adet WHERE MusteriId = @MusteriId AND UrunId = @UrunId;
    END
    ELSE
    BEGIN
        INSERT INTO dbo.Sepet (MusteriId, UrunId, Adet) VALUES (@MusteriId, @UrunId, @Adet);
    END
    SELECT ISNULL(SUM(Adet), 0) AS ToplamAdet FROM dbo.Sepet WHERE MusteriId = @MusteriId;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Sepet_AdetGuncelle
    @SepetId   INT,
    @MusteriId INT,
    @Adet      INT
AS
BEGIN
    SET NOCOUNT ON;
    IF @Adet <= 0
    BEGIN
        DELETE FROM dbo.Sepet WHERE Id = @SepetId AND MusteriId = @MusteriId;
    END
    ELSE
    BEGIN
        DECLARE @UrunId INT = (SELECT UrunId FROM dbo.Sepet WHERE Id = @SepetId AND MusteriId = @MusteriId);
        DECLARE @Stok INT = ISNULL((SELECT StokMiktari FROM dbo.Urunler WHERE Id = @UrunId), 0);
        IF @Adet > @Stok SET @Adet = @Stok;
        IF @Adet <= 0
            DELETE FROM dbo.Sepet WHERE Id = @SepetId AND MusteriId = @MusteriId;
        ELSE
            UPDATE dbo.Sepet SET Adet = @Adet WHERE Id = @SepetId AND MusteriId = @MusteriId;
    END
    SELECT @@ROWCOUNT AS EtkilenenSatir;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Sepet_Sil
    @SepetId   INT,
    @MusteriId INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Sepet WHERE Id = @SepetId AND MusteriId = @MusteriId;
    SELECT @@ROWCOUNT AS EtkilenenSatir;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Sepet_Temizle
    @MusteriId INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Sepet WHERE MusteriId = @MusteriId;
    SELECT @@ROWCOUNT AS EtkilenenSatir;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Iskonto_Hesapla
    @MusteriId  INT,
    @UrunId     INT,
    @KategoriId INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @UrunGenel INT = ISNULL((SELECT IskontoOrani FROM dbo.Urunler WHERE Id = @UrunId), 0);
    DECLARE @KatGenel  INT = ISNULL((SELECT IskontoOrani FROM dbo.Kategoriler WHERE Id = @KategoriId), 0);
    DECLARE @MusGenel  INT = ISNULL((SELECT IskontoOrani FROM dbo.Musteriler WHERE Id = @MusteriId), 0);
    DECLARE @MusKat    INT = ISNULL((SELECT TOP 1 IskontoOrani FROM dbo.KullaniciKategoriIskonto WHERE MusteriId = @MusteriId AND KategoriId = @KategoriId ORDER BY Id DESC), 0);
    DECLARE @MusUrun   INT = ISNULL((SELECT TOP 1 IskontoOrani FROM dbo.KullaniciUrunIskonto WHERE MusteriId = @MusteriId AND UrunId = @UrunId ORDER BY Id DESC), 0);

    DECLARE @Oran INT = 0;
    DECLARE @Tur NVARCHAR(60) = N'Standart';

    IF @UrunGenel > @Oran BEGIN SET @Oran = @UrunGenel; SET @Tur = N'Ürün Kampanya'; END
    IF @KatGenel  > @Oran BEGIN SET @Oran = @KatGenel;  SET @Tur = N'Kategori İskontosu'; END
    IF @MusGenel  > @Oran BEGIN SET @Oran = @MusGenel;  SET @Tur = N'Firma Cari İskontosu'; END
    IF @MusKat    > @Oran BEGIN SET @Oran = @MusKat;    SET @Tur = N'Bayiye Özel Kategori'; END
    IF @MusUrun   > 0     BEGIN SET @Oran = @MusUrun;   SET @Tur = N'Bayiye Özel Ürün'; END

    SELECT @Oran AS IskontoOrani, @Tur AS IskontoTuru;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_KullaniciKategoriIskonto_Listele
    @MusteriId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT kki.Id, kki.MusteriId, m.AdSoyad, m.FirmaAdi, kki.KategoriId, k.KategoriAd, kki.IskontoOrani, kki.Tarih
    FROM dbo.KullaniciKategoriIskonto kki
    INNER JOIN dbo.Musteriler m  ON m.Id = kki.MusteriId
    INNER JOIN dbo.Kategoriler k ON k.Id = kki.KategoriId
    WHERE (@MusteriId IS NULL OR @MusteriId = 0 OR kki.MusteriId = @MusteriId)
    ORDER BY kki.Id DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_KullaniciKategoriIskonto_Kaydet
    @MusteriId    INT,
    @KategoriId   INT,
    @IskontoOrani INT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.KullaniciKategoriIskonto WHERE MusteriId = @MusteriId AND KategoriId = @KategoriId)
        UPDATE dbo.KullaniciKategoriIskonto SET IskontoOrani = @IskontoOrani, Tarih = GETDATE() WHERE MusteriId = @MusteriId AND KategoriId = @KategoriId;
    ELSE
        INSERT INTO dbo.KullaniciKategoriIskonto (MusteriId, KategoriId, IskontoOrani) VALUES (@MusteriId, @KategoriId, @IskontoOrani);
    SELECT @@ROWCOUNT AS EtkilenenSatir;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_KullaniciKategoriIskonto_Sil
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.KullaniciKategoriIskonto WHERE Id = @Id;
    SELECT @@ROWCOUNT AS EtkilenenSatir;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_KullaniciUrunIskonto_Listele
    @MusteriId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT kui.Id, kui.MusteriId, m.AdSoyad, m.FirmaAdi, kui.UrunId, u.ParcaKodu, u.UrunAdi, u.Fiyat, kui.IskontoOrani, kui.Tarih
    FROM dbo.KullaniciUrunIskonto kui
    INNER JOIN dbo.Musteriler m ON m.Id = kui.MusteriId
    INNER JOIN dbo.Urunler u    ON u.Id = kui.UrunId
    WHERE (@MusteriId IS NULL OR @MusteriId = 0 OR kui.MusteriId = @MusteriId)
    ORDER BY kui.Id DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_KullaniciUrunIskonto_Kaydet
    @MusteriId    INT,
    @UrunId       INT,
    @IskontoOrani INT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.KullaniciUrunIskonto WHERE MusteriId = @MusteriId AND UrunId = @UrunId)
        UPDATE dbo.KullaniciUrunIskonto SET IskontoOrani = @IskontoOrani, Tarih = GETDATE() WHERE MusteriId = @MusteriId AND UrunId = @UrunId;
    ELSE
        INSERT INTO dbo.KullaniciUrunIskonto (MusteriId, UrunId, IskontoOrani) VALUES (@MusteriId, @UrunId, @IskontoOrani);
    SELECT @@ROWCOUNT AS EtkilenenSatir;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_KullaniciUrunIskonto_Sil
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.KullaniciUrunIskonto WHERE Id = @Id;
    SELECT @@ROWCOUNT AS EtkilenenSatir;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Siparis_Listele
    @Arama     NVARCHAR(100) = NULL,
    @Durum     NVARCHAR(50)  = NULL,
    @MusteriId INT           = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        s.Id,
        s.SiparisNo,
        s.MusteriId,
        m.AdSoyad AS MusteriAdi,
        ISNULL(s.FirmaAdi, m.FirmaAdi) AS FirmaAdi,
        s.ToplamTutar,
        s.OdemeYontemi,
        s.Durum,
        s.AliciAdSoyad,
        s.Telefon,
        s.Il,
        s.Ilce,
        s.TeslimatAdresi,
        s.FaturaTuru,
        s.SiparisTarihi
    FROM dbo.Siparisler s
    INNER JOIN dbo.Musteriler m ON m.Id = s.MusteriId
    WHERE (@Arama IS NULL OR LTRIM(RTRIM(@Arama)) = N''
           OR s.SiparisNo LIKE N'%' + @Arama + N'%'
           OR m.AdSoyad LIKE N'%' + @Arama + N'%'
           OR m.FirmaAdi LIKE N'%' + @Arama + N'%')
      AND (@Durum IS NULL OR LTRIM(RTRIM(@Durum)) = N'' OR @Durum = N'Tümü' OR s.Durum = @Durum)
      AND (@MusteriId IS NULL OR @MusteriId = 0 OR s.MusteriId = @MusteriId)
    ORDER BY s.SiparisTarihi DESC, s.Id DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Siparis_Ekle
    @SiparisNo      NVARCHAR(50),
    @MusteriId      INT,
    @OdemeYontemi   NVARCHAR(50),
    @Durum          NVARCHAR(50)  = N'Hazırlanıyor',
    @AliciAdSoyad   NVARCHAR(100),
    @Telefon        NVARCHAR(25),
    @TeslimatAdresi NVARCHAR(500),
    @Il             NVARCHAR(50),
    @Ilce           NVARCHAR(50),
    @FirmaAdi       NVARCHAR(200) = NULL,
    @VergiDairesi   NVARCHAR(100) = NULL,
    @VergiNo        NVARCHAR(50)  = NULL,
    @FaturaTuru     NVARCHAR(50)  = N'Kurumsal E-Fatura'
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Siparisler (SiparisNo, MusteriId, ToplamTutar, OdemeYontemi, Durum, AliciAdSoyad, Telefon, TeslimatAdresi, Il, Ilce, FirmaAdi, VergiDairesi, VergiNo, FaturaTuru)
    VALUES (LTRIM(RTRIM(@SiparisNo)), @MusteriId, 0, @OdemeYontemi, @Durum, @AliciAdSoyad, @Telefon, @TeslimatAdresi, @Il, @Ilce, @FirmaAdi, @VergiDairesi, @VergiNo, @FaturaTuru);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniId;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Siparis_Guncelle
    @Id             INT,
    @OdemeYontemi   NVARCHAR(50),
    @Durum          NVARCHAR(50),
    @AliciAdSoyad   NVARCHAR(100),
    @Telefon        NVARCHAR(25),
    @TeslimatAdresi NVARCHAR(500),
    @Il             NVARCHAR(50),
    @Ilce           NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Siparisler
    SET OdemeYontemi = @OdemeYontemi,
        Durum = @Durum,
        AliciAdSoyad = @AliciAdSoyad,
        Telefon = @Telefon,
        TeslimatAdresi = @TeslimatAdresi,
        Il = @Il,
        Ilce = @Ilce
    WHERE Id = @Id;
    SELECT @@ROWCOUNT AS EtkilenenSatir;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Siparis_Sil
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Siparisler WHERE Id = @Id;
    SELECT @@ROWCOUNT AS EtkilenenSatir;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SiparisDetay_Listele
    @SiparisId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        sd.Id,
        sd.SiparisId,
        sd.UrunId,
        u.ParcaKodu,
        u.UrunAdi,
        u.StokMiktari AS GuncelStok,
        sd.Adet,
        sd.BirimFiyat,
        sd.AraToplam
    FROM dbo.SiparisDetay sd
    INNER JOIN dbo.Urunler u ON u.Id = sd.UrunId
    WHERE sd.SiparisId = @SiparisId
    ORDER BY sd.Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SiparisDetay_Ekle
    @SiparisId  INT,
    @UrunId     INT,
    @Adet       INT,
    @BirimFiyat DECIMAL(18,2) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Fiyat DECIMAL(18,2) = ISNULL(@BirimFiyat, (SELECT Fiyat FROM dbo.Urunler WHERE Id = @UrunId));
    INSERT INTO dbo.SiparisDetay (SiparisId, UrunId, Adet, BirimFiyat)
    VALUES (@SiparisId, @UrunId, @Adet, ISNULL(@Fiyat, 0));
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniId;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SiparisDetay_Guncelle
    @Id         INT,
    @Adet       INT,
    @BirimFiyat DECIMAL(18,2)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.SiparisDetay SET Adet = @Adet, BirimFiyat = @BirimFiyat WHERE Id = @Id;
    SELECT @@ROWCOUNT AS EtkilenenSatir;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SiparisDetay_Sil
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.SiparisDetay WHERE Id = @Id;
    SELECT @@ROWCOUNT AS EtkilenenSatir;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Satis_Listele
    @Arama NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        st.Id,
        st.FaturaNo,
        st.SiparisId,
        sp.SiparisNo,
        sp.Durum AS SiparisDurumu,
        st.MusteriId,
        m.AdSoyad AS MusteriAdi,
        m.FirmaAdi,
        st.SatisTutari,
        st.IndirimTutari,
        st.NetTutar,
        st.OdemeTuru,
        st.OdemeDurumu,
        st.SatisTarihi
    FROM dbo.Satislar st
    INNER JOIN dbo.Siparisler sp ON sp.Id = st.SiparisId
    INNER JOIN dbo.Musteriler m  ON m.Id  = st.MusteriId
    WHERE (@Arama IS NULL OR LTRIM(RTRIM(@Arama)) = N''
           OR st.FaturaNo LIKE N'%' + @Arama + N'%'
           OR sp.SiparisNo LIKE N'%' + @Arama + N'%'
           OR m.AdSoyad LIKE N'%' + @Arama + N'%')
    ORDER BY st.SatisTarihi DESC, st.Id DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Satis_Ekle
    @FaturaNo      NVARCHAR(50),
    @SiparisId     INT,
    @MusteriId     INT,
    @SatisTutari   DECIMAL(18,2),
    @IndirimTutari DECIMAL(18,2) = 0,
    @OdemeTuru     NVARCHAR(50),
    @OdemeDurumu   NVARCHAR(30)  = N'Ödendi'
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Satislar (FaturaNo, SiparisId, MusteriId, SatisTutari, IndirimTutari, OdemeTuru, OdemeDurumu)
    VALUES (LTRIM(RTRIM(@FaturaNo)), @SiparisId, @MusteriId, @SatisTutari, ISNULL(@IndirimTutari, 0), @OdemeTuru, @OdemeDurumu);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniId;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Satis_Guncelle
    @Id            INT,
    @SatisTutari   DECIMAL(18,2),
    @IndirimTutari DECIMAL(18,2),
    @OdemeTuru     NVARCHAR(50),
    @OdemeDurumu   NVARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Satislar
    SET SatisTutari = @SatisTutari,
        IndirimTutari = @IndirimTutari,
        OdemeTuru = @OdemeTuru,
        OdemeDurumu = @OdemeDurumu
    WHERE Id = @Id;
    SELECT @@ROWCOUNT AS EtkilenenSatir;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Satis_Sil
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Satislar WHERE Id = @Id;
    SELECT @@ROWCOUNT AS EtkilenenSatir;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SanalPosLog_Ekle
    @SiparisId     INT           = NULL,
    @SiparisNo     NVARCHAR(50),
    @KartSahibi    NVARCHAR(100),
    @MaskeliKartNo NVARCHAR(25),
    @Tutar         DECIMAL(18,2),
    @IslemSonucu   NVARCHAR(50),
    @HataMesaji    NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.SanalPosLog (SiparisId, SiparisNo, KartSahibi, MaskeliKartNo, Tutar, IslemSonucu, HataMesaji)
    VALUES (@SiparisId, @SiparisNo, @KartSahibi, @MaskeliKartNo, @Tutar, @IslemSonucu, @HataMesaji);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniId;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SanalPosLog_Listele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP 200 Id, SiparisNo, KartSahibi, MaskeliKartNo, Tutar, IslemSonucu, HataMesaji, Provider, IslemTarihi
    FROM dbo.SanalPosLog
    ORDER BY Id DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_OneriSikayet_Ekle
    @MusteriId INT,
    @AdSoyad   NVARCHAR(150),
    @FirmaAdi  NVARCHAR(200) = NULL,
    @Eposta    NVARCHAR(150),
    @Telefon   NVARCHAR(50)  = NULL,
    @Tur       NVARCHAR(50),
    @Baslik    NVARCHAR(200),
    @Mesaj     NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.OneriSikayet (MusteriId, AdSoyad, FirmaAdi, Eposta, Telefon, Tur, Baslik, Mesaj, Durum)
    VALUES (@MusteriId, @AdSoyad, @FirmaAdi, @Eposta, @Telefon, @Tur, @Baslik, @Mesaj, N'Yeni');
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniId;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_OneriSikayet_Listele
    @MusteriId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, MusteriId, AdSoyad, FirmaAdi, Eposta, Telefon, Tur, Baslik, Mesaj, Durum, YoneticiNotu, Tarih
    FROM dbo.OneriSikayet
    WHERE (@MusteriId IS NULL OR @MusteriId = 0 OR MusteriId = @MusteriId)
    ORDER BY Id DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_OneriSikayet_Guncelle
    @Id           INT,
    @Durum        NVARCHAR(50),
    @YoneticiNotu NVARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.OneriSikayet SET Durum = @Durum, YoneticiNotu = @YoneticiNotu WHERE Id = @Id;
    SELECT @@ROWCOUNT AS EtkilenenSatir;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_OneriSikayet_Sil
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.OneriSikayet WHERE Id = @Id;
    SELECT @@ROWCOUNT AS EtkilenenSatir;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_StokHareketLog_Listele
    @TabloAdi NVARCHAR(50) = NULL,
    @Top      INT          = 150
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (@Top)
        l.Id,
        l.TabloAdi AS Kaynak,
        l.IslemTuru AS Islem,
        u.UrunAdi AS Urun,
        l.EskiStok,
        l.YeniStok,
        l.EskiFiyat,
        l.YeniFiyat,
        l.Aciklama,
        l.IslemTarihi AS Tarih
    FROM dbo.StokHareketLog l
    LEFT JOIN dbo.Urunler u ON u.Id = l.UrunId
    WHERE (@TabloAdi IS NULL OR LTRIM(RTRIM(@TabloAdi)) = N'' OR @TabloAdi = N'Tümü' OR l.TabloAdi = @TabloAdi)
    ORDER BY l.Id DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Dashboard_Ozet
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        (SELECT COUNT(*) FROM dbo.Urunler WHERE Durum = 1)                                AS AktifUrunSayisi,
        (SELECT COUNT(*) FROM dbo.Kategoriler)                                            AS KategoriSayisi,
        (SELECT COUNT(*) FROM dbo.Markalar)                                               AS MarkaSayisi,
        (SELECT COUNT(*) FROM dbo.Tedarikciler)                                           AS TedarikciSayisi,
        (SELECT COUNT(*) FROM dbo.Musteriler)                                             AS MusteriSayisi,
        (SELECT COUNT(*) FROM dbo.Musteriler WHERE Onaylandi = 0)                         AS OnayBekleyenBayi,
        (SELECT COUNT(*) FROM dbo.Siparisler)                                             AS SiparisSayisi,
        (SELECT COUNT(*) FROM dbo.Satislar)                                               AS SatisSayisi,
        (SELECT ISNULL(SUM(NetTutar), 0) FROM dbo.Satislar WHERE OdemeDurumu = N'Ödendi') AS ToplamCiro,
        (SELECT COUNT(*) FROM dbo.Urunler WHERE Durum = 1 AND StokMiktari <= 10)          AS KritikStokSayisi,
        (SELECT COUNT(*) FROM dbo.OneriSikayet WHERE Durum = N'Yeni')                     AS YeniBildirimSayisi;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Siparis_DurumGuncelle
    @Id    INT,
    @Durum NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Siparisler
    SET Durum = @Durum
    WHERE Id = @Id;
    SELECT @@ROWCOUNT AS EtkilenenSatir;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Siparis_IadeTalepEt
    @SiparisId  INT,
    @MusteriId  INT,
    @IadeNedeni NVARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @MevcutDurum NVARCHAR(50);
    DECLARE @SiparisNo NVARCHAR(50);

    SELECT @MevcutDurum = Durum, @SiparisNo = SiparisNo
    FROM dbo.Siparisler
    WHERE Id = @SiparisId AND MusteriId = @MusteriId;

    IF @SiparisNo IS NULL
    BEGIN
        RAISERROR(N'Sipariş bulunamadı.', 16, 1);
        RETURN;
    END

    IF @MevcutDurum IN (N'İade Talebi', N'İade Onaylandı', N'İptal Edildi')
    BEGIN
        RAISERROR(N'Bu sipariş için daha önce iade veya iptal işlemi yapılmış.', 16, 1);
        RETURN;
    END

    UPDATE dbo.Siparisler
    SET Durum = N'İade Talebi'
    WHERE Id = @SiparisId;

    INSERT INTO dbo.OneriSikayet (MusteriId, AdSoyad, FirmaAdi, Eposta, Telefon, Tur, Baslik, Mesaj, Durum)
    SELECT m.Id, m.AdSoyad, m.FirmaAdi, m.Eposta, m.Telefon,
           N'İade Talebi',
           N'Sipariş İade Talebi: ' + @SiparisNo,
           ISNULL(NULLIF(LTRIM(RTRIM(@IadeNedeni)), N''), N'Müşteri iade talebi oluşturdu.'),
           N'Yeni'
    FROM dbo.Musteriler m
    WHERE m.Id = @MusteriId;

    SELECT 1 AS Basarili;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Siparis_IadeOnayla
    @SiparisId INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @MevcutDurum NVARCHAR(50);
    SELECT @MevcutDurum = Durum FROM dbo.Siparisler WHERE Id = @SiparisId;

    IF @MevcutDurum IS NULL
    BEGIN
        RAISERROR(N'Sipariş bulunamadı.', 16, 1);
        RETURN;
    END

    IF @MevcutDurum IN (N'İade Onaylandı', N'İptal Edildi')
    BEGIN
        RAISERROR(N'Bu siparişin iadesi veya iptali zaten tamamlanmış.', 16, 1);
        RETURN;
    END

    UPDATE u
    SET u.StokMiktari = u.StokMiktari + d.ToplamAdet
    FROM dbo.Urunler u
    INNER JOIN (
        SELECT UrunId, SUM(Adet) AS ToplamAdet
        FROM dbo.SiparisDetay
        WHERE SiparisId = @SiparisId
        GROUP BY UrunId
    ) d ON d.UrunId = u.Id;

    UPDATE dbo.Satislar
    SET OdemeDurumu = N'İade'
    WHERE SiparisId = @SiparisId;

    UPDATE dbo.Siparisler
    SET Durum = N'İade Onaylandı'
    WHERE Id = @SiparisId;

    SELECT 1 AS Basarili;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Kullanici_HesapDondur
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.Musteriler WHERE Id = @Id AND (Id = 1 OR LOWER(Eposta) = N'dinamikteknik919@gmail.com'))
    BEGIN
        RAISERROR(N'Ana yönetici hesabı dondurulamaz veya silinemez!', 16, 1);
        RETURN;
    END

    UPDATE dbo.Musteriler
    SET Durum = 0
    WHERE Id = @Id;

    SELECT @@ROWCOUNT AS EtkilenenSatir;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Kullanici_HesapGeriGetir
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Musteriler
    SET Durum = 1
    WHERE Id = @Id;

    SELECT @@ROWCOUNT AS EtkilenenSatir;
END
GO
