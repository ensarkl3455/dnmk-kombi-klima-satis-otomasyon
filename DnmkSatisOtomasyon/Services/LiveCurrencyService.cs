using System;
using System.Globalization;
using System.Net.Http;
using System.Threading.Tasks;
using System.Xml;

namespace DnmkSatisOtomasyon.Services
{
    public static class LiveCurrencyService
    {
        private static readonly HttpClient _http = new HttpClient { Timeout = TimeSpan.FromSeconds(4) };
        public static decimal UsdRate { get; private set; } = 35.80m;
        public static decimal EurRate { get; private set; } = 38.90m;
        public static decimal GbpRate { get; private set; } = 45.40m;
        private static DateTime _lastUpdate = DateTime.MinValue;

        public static async Task RefreshAsync()
        {
            if (DateTime.UtcNow - _lastUpdate < TimeSpan.FromMinutes(10)) return;
            try
            {
                string xml = await _http.GetStringAsync("https://www.tcmb.gov.tr/kurlar/today.xml");
                var doc = new XmlDocument();
                doc.LoadXml(xml);
                decimal usd = ParseRate(doc, "USD");
                decimal eur = ParseRate(doc, "EUR");
                decimal gbp = ParseRate(doc, "GBP");
                if (usd > 10) UsdRate = usd;
                if (eur > 10) EurRate = eur;
                if (gbp > 10) GbpRate = gbp;
                _lastUpdate = DateTime.UtcNow;
            }
            catch
            {
            }
        }

        private static decimal ParseRate(XmlDocument doc, string code)
        {
            var node = doc.SelectSingleNode($"//Currency[@Kod='{code}']/ForexSelling");
            if (node != null && decimal.TryParse(node.InnerText.Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal val))
            {
                return Math.Round(val, 2);
            }
            return 0;
        }

        public static decimal ConvertToTry(decimal amount, string currency)
        {
            if (string.IsNullOrWhiteSpace(currency)) return amount;
            switch (currency.Trim().ToUpperInvariant())
            {
                case "USD": return Math.Round(amount * UsdRate, 2);
                case "EUR": return Math.Round(amount * EurRate, 2);
                case "GBP": return Math.Round(amount * GbpRate, 2);
                default: return amount;
            }
        }
    }
}

