using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoMonitor.Exchange
{
    public class BybitExchange : ExchangeBase
    {
        private static readonly HttpClient _http = new HttpClient();

        public override int Id => 3;

        public override string Name =>
            SettingsManager.GetExchange(Id)?.Name ?? "BYBIT";

        // ---------------------------------------------------------
        // Загрузка ВСЕХ цен с биржи
        // ---------------------------------------------------------
        public override async Task<List<PriceResult>> LoadPrices()
        {
            var settings = SettingsManager.GetExchange(Id);
            if (settings == null || string.IsNullOrWhiteSpace(settings.ApiUrl))
            return new List<PriceResult>();

            string json = await _http.GetStringAsync(settings.ApiUrl);

            var root = JObject.Parse(json);
            var result = root["result"] as JObject;
            var list = result?["list"] as JArray;

            var prices = new List<PriceResult>();

            if (list == null)
                return prices;

            foreach (var item in list)
            {
                prices.Add(new PriceResult
                {
                    Symbol = item["symbol"]?.ToString(),
                    Price = decimal.Parse(item["lastPrice"]?.ToString() ?? "0", CultureInfo.InvariantCulture)
                });
            }

            return prices;
        }

        // ---------------------------------------------------------
        // Загрузка цены одной монеты
        // ---------------------------------------------------------
        public override async Task<decimal?> LoadSinglePrice(string symbol)
        {
            var settings = SettingsManager.GetExchange(Id);
            if (settings == null || string.IsNullOrWhiteSpace(settings.SingleSymbolApiUrl))
            return null;

            string url = settings.SingleSymbolApiUrl + symbol;
            string json = await _http.GetStringAsync(url);

            var root = JObject.Parse(json);
            var result = root["result"] as JObject;
            var list = result?["list"] as JArray;

            if (list == null || list.Count == 0)
                return null;

            return decimal.Parse(list[0]["lastPrice"]?.ToString() ?? "0", CultureInfo.InvariantCulture);
        }
    }

}
