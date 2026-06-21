using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoMonitor.Exchange
{
    public class BinanceExchange : ExchangeBase
    {
        private static readonly HttpClient _http = new HttpClient();

        public override int Id => 4;

        public override string Name =>
            SettingsManager.GetExchange(Id)?.Name ?? "BINANCE";

        // ---------------------------------------------------------
        // Загрузка ВСЕХ цен (SPOT)
        // ---------------------------------------------------------
        public override async Task<List<PriceResult>> LoadPrices()
        {
            var settings = SettingsManager.GetExchange(Id);
            if (settings == null || string.IsNullOrWhiteSpace(settings.ApiUrl))
            return new List<PriceResult>();

            string json = await _http.GetStringAsync(settings.ApiUrl);

            var arr = JArray.Parse(json);
            var list = new List<PriceResult>();

            foreach (var item in arr)
            {
                list.Add(new PriceResult
                {
                    Symbol = item["symbol"]?.ToString(),   // BTCUSDT
                    Price = decimal.Parse(item["price"]?.ToString() ?? "0", CultureInfo.InvariantCulture)
                });
            }

            return list;
        }

        // ---------------------------------------------------------
        // Загрузка цены одной монеты (SPOT)
        // ---------------------------------------------------------
        public override async Task<decimal?> LoadSinglePrice(string symbol)
        {
            var settings = SettingsManager.GetExchange(Id);
            if (settings == null || string.IsNullOrWhiteSpace(settings.SingleSymbolApiUrl))
            return null;

            string url = settings.SingleSymbolApiUrl + symbol;
            string json = await _http.GetStringAsync(url);

            var obj = JObject.Parse(json);

            return decimal.Parse(obj["price"]?.ToString() ?? "0", CultureInfo.InvariantCulture);
        }

    }
}
