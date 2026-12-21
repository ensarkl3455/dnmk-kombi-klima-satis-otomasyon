using System;

namespace DnmkSatisOtomasyon.Models
{
    public class SessionUser
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string Eposta { get; set; } = string.Empty;
        public string Rol { get; set; } = "Musteri";
        public string Telefon { get; set; } = string.Empty;
        public string Adres { get; set; } = string.Empty;
        public string FirmaAdi { get; set; } = string.Empty;
        public string VergiDairesi { get; set; } = string.Empty;
        public string VergiNo { get; set; } = string.Empty;
        public string FirmaTuru { get; set; } = string.Empty;
        public int IskontoOrani { get; set; }
        public bool Onaylandi { get; set; } = true;

        public bool IsAdmin => !string.IsNullOrEmpty(Rol) && Rol.Equals("Admin", StringComparison.OrdinalIgnoreCase);
    }
}

