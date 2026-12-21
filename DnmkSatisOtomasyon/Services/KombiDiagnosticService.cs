using System.Collections.Generic;
using System.Linq;

namespace DnmkSatisOtomasyon.Services
{
    public class FaultCodeItem
    {
        public string Code { get; set; }
        public string Brands { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string SuggestedPart { get; set; }
        public string SearchTerm { get; set; }
    }

    public static class KombiDiagnosticService
    {
        public static readonly List<FaultCodeItem> FaultCodes = new List<FaultCodeItem>
        {
            new FaultCodeItem { Code = "F4", Brands = "Demirdöküm, Baymak, Airfel", Title = "Ateşleme / Alev Yokluğu Arızası", Description = "Kombiye gaz girişi sağlanamıyor veya alev algılanamadı. Gaz valfi, ateşleme trafosu veya iyonizasyon elektrodu kontrol edilmelidir.", SuggestedPart = "Gaz Valfi & Ateşleme Kartı", SearchTerm = "Gaz" },
            new FaultCodeItem { Code = "E01", Brands = "Baymak, Ferroli, E.C.A.", Title = "Gaz Besleme / Başarısız Ateşleme", Description = "Ateşleme denemesi sonrasında alev algılanamadı. Gaz armatürü bobini veya anakart kontrol edilmelidir.", SuggestedPart = "Gaz Valfi / Elektronik Kart", SearchTerm = "Gaz" },
            new FaultCodeItem { Code = "F28", Brands = "Vaillant", Title = "Başarısız Ateşleme (Gaz Hatası)", Description = "Vaillant kombilerde 3 deneme sonrasında ateşleme gerçekleşmediğinde ekrana gelir.", SuggestedPart = "Vaillant Gaz Valfi & Elektrot", SearchTerm = "VAİLLANT" },
            new FaultCodeItem { Code = "EA", Brands = "Bosch, Buderus", Title = "Alev Algılanmadı / İyon Hatası", Description = "Bosch & Buderus cihazlarda alev oluşmadı veya kart alevi algılayamadı.", SuggestedPart = "Bosch Gaz Valfi / İyon Elektrodu", SearchTerm = "BOSCH" },
            new FaultCodeItem { Code = "F10", Brands = "Demirdöküm", Title = "Düşük Tesisat Su Basıncı (Bar < 0.8)", Description = "Tesisat suyu basıncı kritik seviyenin altına düştü. Emniyet ventili, su doldurma musluğu veya basınç sondası kontrol edilmelidir.", SuggestedPart = "Emniyet Ventili & Doldurma Musluğu", SearchTerm = "EMNİYET VENTİLİ" },
            new FaultCodeItem { Code = "F22", Brands = "Vaillant", Title = "Yetersiz Su Basıncı / Kuru Çalışma", Description = "Kombi içerisinde yeterli su bulunmadığından güvenlik kilidine geçti. Basınç sensörü veya emniyet ventili kontrol edilmelidir.", SuggestedPart = "Vaillant Emniyet Ventili / Basınç Sensörü", SearchTerm = "VAİLLANT" },
            new FaultCodeItem { Code = "E03", Brands = "Baymak, E.C.A.", Title = "Atık Gaz Tahliye / Prosestat Hatası", Description = "Fan motoru çalışmıyor, baca tıkalı veya hava prosestatı basınç farkını algılayamıyor.", SuggestedPart = "Fan Motoru & Prosestat", SearchTerm = "ECA" },
            new FaultCodeItem { Code = "C6", Brands = "Bosch, Buderus", Title = "Fan Motoru / Baca Basınç Arızası", Description = "Fan motoru devreye girmiyor veya devir hızı yetersiz.", SuggestedPart = "Bosch Fan Motoru & Prosestat", SearchTerm = "BOSCH" },
            new FaultCodeItem { Code = "E25", Brands = "Baymak, Baxi", Title = "Pompa Blokajı / Aşırı Isınma Arızası", Description = "Devirdaim pompası sıkışmış veya kireçlenmiş. Pompa rotoru veya komple pompa değişimi önerilir.", SuggestedPart = "Devirdaim Pompası", SearchTerm = "BAXİ" },
            new FaultCodeItem { Code = "F1", Brands = "Demirdöküm", Title = "Aşırı Isınma (Limit Termostat)", Description = "Sirkülasyon durduğunda ana eşanjör aşırı ısınarak limit termostatı attırır.", SuggestedPart = "Sirkülasyon Pompası & Eşanjör", SearchTerm = "DEMİRDÖKÜM" },
            new FaultCodeItem { Code = "F3", Brands = "Demirdöküm, Protherm", Title = "Kullanım Suyu NTC Sıcaklık Sensörü", Description = "Sıcak su derecesi algılanamıyor veya su ısınıp hemen soğuyor.", SuggestedPart = "Kombi NTC Sıcaklık Sensörü", SearchTerm = "EMNİYET" },
            new FaultCodeItem { Code = "E05", Brands = "Baymak", Title = "Kalorifer Gidiş NTC Sensör Hatası", Description = "Petek tesisat hattı sıcaklık sensörü arızalı.", SuggestedPart = "Geçme Tip NTC Sensör", SearchTerm = "BAYMAK" }
        };

        public static List<FaultCodeItem> Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return FaultCodes;
            string q = query.Trim().ToUpperInvariant();
            return FaultCodes.Where(f =>
                f.Code.ToUpperInvariant().Contains(q) ||
                f.Brands.ToUpperInvariant().Contains(q) ||
                f.Title.ToUpperInvariant().Contains(q) ||
                f.SuggestedPart.ToUpperInvariant().Contains(q)).ToList();
        }
    }
}

