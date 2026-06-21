using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoMonitor.Exchange
{
    public class BingxExchange : ExchangeBase
    {
        private static readonly HttpClient _http = new HttpClient();

        public override int Id => 2;

        public override string Name =>
            SettingsManager.GetExchange(Id)?.Name ?? "BINGX";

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
            var data = root["data"] as JArray;

            var list = new List<PriceResult>();

            if (data == null)
                return list;

            foreach (var item in data)
            {
                list.Add(new PriceResult
                {
                    Symbol = item["symbol"]?.ToString().Replace("-", ""),   // BTC-USDT
                    Price = decimal.Parse(item["lastPrice"]?.ToString() ?? "0", CultureInfo.InvariantCulture)
                });
            }

            return list;
        }

        // ---------------------------------------------------------
        // Загрузка цены одной монеты
        // ---------------------------------------------------------
        public override async Task<decimal?> LoadSinglePrice(string symbol)
        {
            var settings = SettingsManager.GetExchange(Id);
            if (settings == null || string.IsNullOrWhiteSpace(settings.SingleSymbolApiUrl))
                return null;


            string s = symbol;
            if (!symbol.EndsWith("-USDT") && symbol.EndsWith("USDT"))
                s = symbol.Replace("USDT", "-USDT");

            string url = settings.SingleSymbolApiUrl + s;

            try
            {
                string json = await _http.GetStringAsync(url);
                JObject root = JObject.Parse(json);

                string? price = root["data"]?["lastPrice"]?.ToString();

                return decimal.Parse(price?.ToString() ?? "0", CultureInfo.InvariantCulture);
            }
            catch (HttpRequestException)
            {
                return null;
            }
            catch (JsonReaderException)
            {
                return null;
            }
        }

    }
}
