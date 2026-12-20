USE master;
GO

IF NOT EXISTS (SELECT 1 FROM sys.databases WHERE name = N'eticaretsql_vtys')
BEGIN
    CREATE DATABASE eticaretsql_vtys;
END
GO

USE eticaretsql_vtys;
GO

IF OBJECT_ID(N'dbo.StokHareketLog', N'U') IS NOT NULL DROP TABLE dbo.StokHareketLog;
IF OBJECT_ID(N'dbo.GirisLoglari', N'U') IS NOT NULL DROP TABLE dbo.GirisLoglari;
IF OBJECT_ID(N'dbo.OneriSikayet', N'U') IS NOT NULL DROP TABLE dbo.OneriSikayet;
IF OBJECT_ID(N'dbo.KullaniciUrunIskonto', N'U') IS NOT NULL DROP TABLE dbo.KullaniciUrunIskonto;
IF OBJECT_ID(N'dbo.KullaniciKategoriIskonto', N'U') IS NOT NULL DROP TABLE dbo.KullaniciKategoriIskonto;
IF OBJECT_ID(N'dbo.SanalPosLog', N'U') IS NOT NULL DROP TABLE dbo.SanalPosLog;
IF OBJECT_ID(N'dbo.Satislar', N'U') IS NOT NULL DROP TABLE dbo.Satislar;
IF OBJECT_ID(N'dbo.SiparisDetay', N'U') IS NOT NULL DROP TABLE dbo.SiparisDetay;
IF OBJECT_ID(N'dbo.Siparisler', N'U') IS NOT NULL DROP TABLE dbo.Siparisler;
IF OBJECT_ID(N'dbo.Sepet', N'U') IS NOT NULL DROP TABLE dbo.Sepet;
IF OBJECT_ID(N'dbo.Urunler', N'U') IS NOT NULL DROP TABLE dbo.Urunler;
IF OBJECT_ID(N'dbo.Musteriler', N'U') IS NOT NULL DROP TABLE dbo.Musteriler;
IF OBJECT_ID(N'dbo.Tedarikciler', N'U') IS NOT NULL DROP TABLE dbo.Tedarikciler;
IF OBJECT_ID(N'dbo.Markalar', N'U') IS NOT NULL DROP TABLE dbo.Markalar;
IF OBJECT_ID(N'dbo.Kategoriler', N'U') IS NOT NULL DROP TABLE dbo.Kategoriler;
GO

CREATE TABLE dbo.Kategoriler (
    Id              INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Kategoriler PRIMARY KEY,
    KategoriAd      NVARCHAR(100) NOT NULL CONSTRAINT UQ_Kategoriler_KategoriAd UNIQUE,
    Tur             NVARCHAR(50)  NOT NULL CONSTRAINT DF_Kategoriler_Tur DEFAULT N'Kombi',
    Aciklama        NVARCHAR(250) NULL,
    ResimYolu       NVARCHAR(500) NULL,
    IskontoOrani    INT           NOT NULL CONSTRAINT DF_Kategoriler_Iskonto DEFAULT 0
                                  CONSTRAINT CK_Kategoriler_Iskonto CHECK (IskontoOrani BETWEEN 0 AND 100),
    OlusturmaTarihi DATETIME      NOT NULL CONSTRAINT DF_Kategoriler_Tarih DEFAULT GETDATE()
);
GO

CREATE TABLE dbo.Markalar (
    Id              INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Markalar PRIMARY KEY,
    MarkaAdi        NVARCHAR(100) NOT NULL CONSTRAINT UQ_Markalar_MarkaAdi UNIQUE,
    LogoResim       NVARCHAR(500) NULL,
    Sira            INT           NOT NULL CONSTRAINT DF_Markalar_Sira DEFAULT 0,
    OlusturmaTarihi DATETIME      NOT NULL CONSTRAINT DF_Markalar_Tarih DEFAULT GETDATE()
);
GO

CREATE TABLE dbo.Tedarikciler (
    Id              INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Tedarikciler PRIMARY KEY,
    FirmaAdi        NVARCHAR(150) NOT NULL CONSTRAINT UQ_Tedarikciler_FirmaAdi UNIQUE,
    YetkiliAdSoyad  NVARCHAR(100) NOT NULL,
    Telefon         NVARCHAR(25)  NOT NULL,
    Eposta          NVARCHAR(100) NOT NULL,
    Sehir           NVARCHAR(50)  NOT NULL,
    Adres           NVARCHAR(300) NULL,
    Durum           BIT           NOT NULL CONSTRAINT DF_Tedarikciler_Durum DEFAULT 1,
    KayitTarihi     DATETIME      NOT NULL CONSTRAINT DF_Tedarikciler_Tarih DEFAULT GETDATE()
);
GO

CREATE TABLE dbo.Musteriler (
    Id                     INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Musteriler PRIMARY KEY,
    AdSoyad                NVARCHAR(100) NOT NULL,
    Eposta                 NVARCHAR(100) NOT NULL CONSTRAINT UQ_Musteriler_Eposta UNIQUE,
    Sifre                  NVARCHAR(200) NOT NULL CONSTRAINT DF_Musteriler_Sifre DEFAULT N'Musteri123!',
    Rol                    NVARCHAR(20)  NOT NULL CONSTRAINT DF_Musteriler_Rol DEFAULT N'Musteri',
    Telefon                NVARCHAR(25)  NULL,
    Adres                  NVARCHAR(500) NULL,
    FirmaAdi               NVARCHAR(200) NULL,
    VergiDairesi           NVARCHAR(100) NULL,
    VergiNo                NVARCHAR(50)  NULL,
    FirmaTuru              NVARCHAR(100) NULL,
    YetkiliServisMarkalari NVARCHAR(500) NULL,
    IskontoOrani           INT           NOT NULL CONSTRAINT DF_Musteriler_Iskonto DEFAULT 0
                                         CONSTRAINT CK_Musteriler_Iskonto CHECK (IskontoOrani BETWEEN 0 AND 100),
    Onaylandi              BIT           NOT NULL CONSTRAINT DF_Musteriler_Onaylandi DEFAULT 1,
    Durum                  BIT           NOT NULL CONSTRAINT DF_Musteriler_Durum DEFAULT 1,
    KayitTarihi            DATETIME      NOT NULL CONSTRAINT DF_Musteriler_Tarih DEFAULT GETDATE()
);
GO

CREATE TABLE dbo.Urunler (
    Id              INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Urunler PRIMARY KEY,
    KategoriId      INT           NOT NULL CONSTRAINT FK_Urunler_Kategoriler FOREIGN KEY REFERENCES dbo.Kategoriler(Id),
    MarkaId         INT           NOT NULL CONSTRAINT FK_Urunler_Markalar FOREIGN KEY REFERENCES dbo.Markalar(Id),
    TedarikciId     INT           NOT NULL CONSTRAINT FK_Urunler_Tedarikciler FOREIGN KEY REFERENCES dbo.Tedarikciler(Id),
    UrunAdi         NVARCHAR(200) NOT NULL,
    ParcaKodu       NVARCHAR(50)  NOT NULL CONSTRAINT UQ_Urunler_ParcaKodu UNIQUE,
    ModelUyumluluk  NVARCHAR(200) NULL,
    Fiyat           DECIMAL(18,2) NOT NULL CONSTRAINT CK_Urunler_Fiyat CHECK (Fiyat >= 0),
    ParaBirimi      NVARCHAR(10)  NOT NULL CONSTRAINT DF_Urunler_ParaBirimi DEFAULT N'TRY',
    KdvOrani        INT           NOT NULL CONSTRAINT DF_Urunler_Kdv DEFAULT 20,
    StokMiktari     INT           NOT NULL CONSTRAINT DF_Urunler_Stok DEFAULT 0
                                  CONSTRAINT CK_Urunler_Stok CHECK (StokMiktari >= 0),
    IskontoOrani    INT           NOT NULL CONSTRAINT DF_Urunler_Iskonto DEFAULT 0
                                  CONSTRAINT CK_Urunler_Iskonto CHECK (IskontoOrani BETWEEN 0 AND 100),
    UrunTuru        NVARCHAR(50)  NOT NULL CONSTRAINT DF_Urunler_Tur DEFAULT N'Kombi',
    FotografYolu    NVARCHAR(500) NULL,
    Aciklama        NVARCHAR(MAX) NULL,
    CokGiden        BIT           NOT NULL CONSTRAINT DF_Urunler_CokGiden DEFAULT 0,
    AnaSayfadaGoster BIT          NOT NULL CONSTRAINT DF_Urunler_AnaSayfa DEFAULT 1,
    Durum           BIT           NOT NULL CONSTRAINT DF_Urunler_Durum DEFAULT 1,
    EklenmeTarihi   DATETIME      NOT NULL CONSTRAINT DF_Urunler_Tarih DEFAULT GETDATE()
);
GO

CREATE TABLE dbo.Sepet (
    Id            INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Sepet PRIMARY KEY,
    MusteriId     INT      NOT NULL CONSTRAINT FK_Sepet_Musteriler FOREIGN KEY REFERENCES dbo.Musteriler(Id) ON DELETE CASCADE,
    UrunId        INT      NOT NULL CONSTRAINT FK_Sepet_Urunler FOREIGN KEY REFERENCES dbo.Urunler(Id),
    Adet          INT      NOT NULL CONSTRAINT CK_Sepet_Adet CHECK (Adet > 0),
    EklenmeTarihi DATETIME NOT NULL CONSTRAINT DF_Sepet_Tarih DEFAULT GETDATE(),
    CONSTRAINT UQ_Sepet_Musteri_Urun UNIQUE (MusteriId, UrunId)
);
GO

CREATE TABLE dbo.Siparisler (
    Id             INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Siparisler PRIMARY KEY,
    SiparisNo      NVARCHAR(50)  NOT NULL CONSTRAINT UQ_Siparisler_SiparisNo UNIQUE,
    MusteriId      INT           NOT NULL CONSTRAINT FK_Siparisler_Musteriler FOREIGN KEY REFERENCES dbo.Musteriler(Id),
    ToplamTutar    DECIMAL(18,2) NOT NULL CONSTRAINT DF_Siparisler_Toplam DEFAULT 0
                                 CONSTRAINT CK_Siparisler_Toplam CHECK (ToplamTutar >= 0),
    OdemeYontemi   NVARCHAR(50)  NOT NULL CONSTRAINT DF_Siparisler_Odeme DEFAULT N'PayTR Sanal POS',
    Durum          NVARCHAR(50)  NOT NULL CONSTRAINT DF_Siparisler_Durum DEFAULT N'Hazırlanıyor',
    AliciAdSoyad   NVARCHAR(100) NOT NULL,
    Telefon        NVARCHAR(25)  NOT NULL,
    TeslimatAdresi NVARCHAR(500) NOT NULL,
    Il             NVARCHAR(50)  NOT NULL,
    Ilce           NVARCHAR(50)  NOT NULL,
    FirmaAdi       NVARCHAR(200) NULL,
    VergiDairesi   NVARCHAR(100) NULL,
    VergiNo        NVARCHAR(50)  NULL,
    FaturaTuru     NVARCHAR(50)  NULL,
    SiparisTarihi  DATETIME      NOT NULL CONSTRAINT DF_Siparisler_Tarih DEFAULT GETDATE()
);
GO

CREATE TABLE dbo.SiparisDetay (
    Id         INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SiparisDetay PRIMARY KEY,
    SiparisId  INT           NOT NULL CONSTRAINT FK_SiparisDetay_Siparisler FOREIGN KEY REFERENCES dbo.Siparisler(Id) ON DELETE CASCADE,
    UrunId     INT           NOT NULL CONSTRAINT FK_SiparisDetay_Urunler FOREIGN KEY REFERENCES dbo.Urunler(Id),
    Adet       INT           NOT NULL CONSTRAINT CK_SiparisDetay_Adet CHECK (Adet > 0),
    BirimFiyat DECIMAL(18,2) NOT NULL CONSTRAINT CK_SiparisDetay_Fiyat CHECK (BirimFiyat >= 0),
    AraToplam  AS (CAST(Adet * BirimFiyat AS DECIMAL(18,2))) PERSISTED
);
GO

CREATE TABLE dbo.Satislar (
    Id            INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Satislar PRIMARY KEY,
    FaturaNo      NVARCHAR(50)  NOT NULL CONSTRAINT UQ_Satislar_FaturaNo UNIQUE,
    SiparisId     INT           NOT NULL CONSTRAINT FK_Satislar_Siparisler FOREIGN KEY REFERENCES dbo.Siparisler(Id),
    MusteriId     INT           NOT NULL CONSTRAINT FK_Satislar_Musteriler FOREIGN KEY REFERENCES dbo.Musteriler(Id),
    SatisTutari   DECIMAL(18,2) NOT NULL CONSTRAINT CK_Satislar_Tutar CHECK (SatisTutari >= 0),
    IndirimTutari DECIMAL(18,2) NOT NULL CONSTRAINT DF_Satislar_Indirim DEFAULT 0
                                CONSTRAINT CK_Satislar_Indirim CHECK (IndirimTutari >= 0),
    NetTutar      AS (CAST(SatisTutari - IndirimTutari AS DECIMAL(18,2))) PERSISTED,
    OdemeTuru     NVARCHAR(50)  NOT NULL CONSTRAINT DF_Satislar_OdemeTuru DEFAULT N'Sanal POS',
    OdemeDurumu   NVARCHAR(30)  NOT NULL CONSTRAINT DF_Satislar_OdemeDurumu DEFAULT N'Ödendi',
    SatisTarihi   DATETIME      NOT NULL CONSTRAINT DF_Satislar_Tarih DEFAULT GETDATE()
);
GO

CREATE TABLE dbo.SanalPosLog (
    Id            INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SanalPosLog PRIMARY KEY,
    SiparisId     INT           NULL CONSTRAINT FK_SanalPosLog_Siparisler FOREIGN KEY REFERENCES dbo.Siparisler(Id) ON DELETE SET NULL,
    SiparisNo     NVARCHAR(50)  NOT NULL,
    KartSahibi    NVARCHAR(100) NOT NULL,
    MaskeliKartNo NVARCHAR(25)  NOT NULL,
    Tutar         DECIMAL(18,2) NOT NULL,
    IslemSonucu   NVARCHAR(50)  NOT NULL,
    HataMesaji    NVARCHAR(500) NULL,
    Provider      NVARCHAR(60)  NOT NULL CONSTRAINT DF_SanalPosLog_Provider DEFAULT N'PayTR_3DSecure',
    IslemTarihi   DATETIME      NOT NULL CONSTRAINT DF_SanalPosLog_Tarih DEFAULT GETDATE()
);
GO

CREATE TABLE dbo.KullaniciKategoriIskonto (
    Id           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_KullaniciKategoriIskonto PRIMARY KEY,
    MusteriId    INT      NOT NULL CONSTRAINT FK_KKI_Musteriler FOREIGN KEY REFERENCES dbo.Musteriler(Id) ON DELETE CASCADE,
    KategoriId   INT      NOT NULL CONSTRAINT FK_KKI_Kategoriler FOREIGN KEY REFERENCES dbo.Kategoriler(Id) ON DELETE CASCADE,
    IskontoOrani INT      NOT NULL CONSTRAINT CK_KKI_Iskonto CHECK (IskontoOrani BETWEEN 0 AND 100),
    Tarih        DATETIME NOT NULL CONSTRAINT DF_KKI_Tarih DEFAULT GETDATE(),
    CONSTRAINT UQ_KKI_Musteri_Kategori UNIQUE (MusteriId, KategoriId)
);
GO

CREATE TABLE dbo.KullaniciUrunIskonto (
    Id           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_KullaniciUrunIskonto PRIMARY KEY,
    MusteriId    INT      NOT NULL CONSTRAINT FK_KUI_Musteriler FOREIGN KEY REFERENCES dbo.Musteriler(Id) ON DELETE CASCADE,
    UrunId       INT      NOT NULL CONSTRAINT FK_KUI_Urunler FOREIGN KEY REFERENCES dbo.Urunler(Id),
    IskontoOrani INT      NOT NULL CONSTRAINT CK_KUI_Iskonto CHECK (IskontoOrani BETWEEN 0 AND 100),
    Tarih        DATETIME NOT NULL CONSTRAINT DF_KUI_Tarih DEFAULT GETDATE(),
    CONSTRAINT UQ_KUI_Musteri_Urun UNIQUE (MusteriId, UrunId)
);
GO

CREATE TABLE dbo.OneriSikayet (
    Id           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_OneriSikayet PRIMARY KEY,
    MusteriId    INT           NOT NULL CONSTRAINT FK_OneriSikayet_Musteriler FOREIGN KEY REFERENCES dbo.Musteriler(Id) ON DELETE CASCADE,
    AdSoyad      NVARCHAR(150) NOT NULL,
    FirmaAdi     NVARCHAR(200) NULL,
    Eposta       NVARCHAR(150) NOT NULL,
    Telefon      NVARCHAR(50)  NULL,
    Tur          NVARCHAR(50)  NOT NULL,
    Baslik       NVARCHAR(200) NOT NULL,
    Mesaj        NVARCHAR(MAX) NOT NULL,
    Durum        NVARCHAR(50)  NOT NULL CONSTRAINT DF_OneriSikayet_Durum DEFAULT N'Yeni',
    YoneticiNotu NVARCHAR(MAX) NULL,
    Tarih        DATETIME      NOT NULL CONSTRAINT DF_OneriSikayet_Tarih DEFAULT GETDATE()
);
GO

CREATE TABLE dbo.GirisLoglari (
    Id         INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_GirisLoglari PRIMARY KEY,
    MusteriId  INT           NULL CONSTRAINT FK_GirisLoglari_Musteriler FOREIGN KEY REFERENCES dbo.Musteriler(Id) ON DELETE SET NULL,
    Eposta     NVARCHAR(150) NOT NULL,
    AdSoyad    NVARCHAR(150) NULL,
    Basarili   BIT           NOT NULL CONSTRAINT DF_GirisLoglari_Basarili DEFAULT 1,
    HataMesaji NVARCHAR(250) NULL,
    Tarih      DATETIME      NOT NULL CONSTRAINT DF_GirisLoglari_Tarih DEFAULT GETDATE()
);
GO

CREATE TABLE dbo.StokHareketLog (
    Id          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_StokHareketLog PRIMARY KEY,
    UrunId      INT           NULL CONSTRAINT FK_StokHareketLog_Urunler FOREIGN KEY REFERENCES dbo.Urunler(Id),
    TabloAdi    NVARCHAR(50)  NOT NULL,
    IslemTuru   NVARCHAR(30)  NOT NULL,
    EskiStok    INT           NULL,
    YeniStok    INT           NULL,
    EskiFiyat   DECIMAL(18,2) NULL,
    YeniFiyat   DECIMAL(18,2) NULL,
    Aciklama    NVARCHAR(500) NOT NULL,
    IslemTarihi DATETIME      NOT NULL CONSTRAINT DF_StokHareketLog_Tarih DEFAULT GETDATE()
);
GO
