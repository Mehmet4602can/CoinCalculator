using System.Text.Json.Serialization;

namespace CoinCalculator.Models
{
    public class Coin
    {
        public int CoinId { get; set; }
        [JsonPropertyName("CoinAdı")]
        public string CoinAdi { get; set; }

        [JsonPropertyName("ToplamFiyat")]
        public decimal ToplamFiyat { get; set; }
        [JsonPropertyName("Alış")]
        public decimal Alis { get; set; }
        [JsonPropertyName("Miktar")]
        public decimal Miktar { get; set; }
        [JsonPropertyName("GüncelFiyat")]
        public decimal GuncelFiyat { get; set; }
        [JsonPropertyName("KarZarar")]
        public decimal KarZarar { get; set; }
        [JsonPropertyName("KzOranı")]
        public decimal KzOrani { get; set; }
        [JsonPropertyName("SıfıraSıfırKurtarma")]
        public decimal SifiraSifirKurtarma { get; set; }
        [JsonPropertyName("OlasıDurum")]
        public decimal OlasiDurum { get; set; }
        [JsonPropertyName("Zirve")]
        public decimal Zirve { get; set; }
        [JsonPropertyName("UserId")]
        public int? UserId { get; set; }
        public virtual User Users { get; set; }
    }
}
