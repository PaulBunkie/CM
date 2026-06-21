using System;
using System.IO;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace CryptoMonitor.Exchange
{
    public static class SettingsManager
    {
        private static readonly string FilePath = "appsettings.json";
        private static JObject _json;

        static SettingsManager()
        {
            Load();
        }

        // ---------------------------------------------------------
        // Загрузка файла или создание по умолчанию
        // ---------------------------------------------------------
        public static void Load()
        {
            if (!File.Exists(FilePath))
            {
                CreateDefaultSettings();
            }

            _json = JObject.Parse(File.ReadAllText(FilePath));
        }

        // ---------------------------------------------------------
        // Создание файла appsettings.json по умолчанию
        // ---------------------------------------------------------
        private static void CreateDefaultSettings()
        {
            var json = new JObject(
                new JProperty("Settings",
                    new JObject(
                        new JProperty("UpdateInterval", 30)
                    )
                ),
                new JProperty("Exchanges",
                    new JObject(
                        new JProperty("1",
                            new JObject(
                                new JProperty("Name", "MEXC"),
                                new JProperty("Enabled", true),
                                new JProperty("ApiUrl", "https://api.mexc.com/api/v3/ticker/price"),
                                new JProperty("SingleSymbolApiUrl", "https://api.mexc.com/api/v3/ticker/price?symbol=")
                            )
                        ),
                        new JProperty("2",
                            new JObject(
                                new JProperty("Name", "BINGX"),
                                new JProperty("Enabled", true),
                                new JProperty("ApiUrl", "https://open-api.bingx.com/openApi/swap/v2/quote/ticker"),
                                new JProperty("SingleSymbolApiUrl", "https://open-api.bingx.com/openApi/swap/v2/quote/ticker?symbol=")
                            )
                        ),
                        new JProperty("3",
                            new JObject(
                                new JProperty("Name", "BYBIT"),
                                new JProperty("Enabled", true),
                                new JProperty("ApiUrl", "https://api.bybit.com/v5/market/tickers?category=linear"),
                                new JProperty("SingleSymbolApiUrl", "https://api.bybit.com/v5/market/tickers?category=linear&symbol=")
                            )
                        ),
                        new JProperty("4",
                            new JObject(
                                new JProperty("Name", "BINANCE"),
                                new JProperty("Enabled", true),
                                new JProperty("ApiUrl", "https://api.binance.com/api/v3/ticker/price"),
                                new JProperty("SingleSymbolApiUrl", "https://api.binance.com/api/v3/ticker/price?symbol=")
                            )
                        )
                    )
                )
            );

            File.WriteAllText(FilePath, json.ToString(Formatting.Indented));
        }

        // ---------------------------------------------------------
        // Сохранение файла
        // ---------------------------------------------------------
        private static void Save()
        {
            File.WriteAllText(FilePath, _json.ToString(Formatting.Indented));
        }

        // ---------------------------------------------------------
        // Общие настройки
        // ---------------------------------------------------------
        public static int GetUpdateInterval()
        {
            return _json["Settings"]?["UpdateInterval"]?.Value<int>() ?? 60000;
        }

        public static void SetUpdateInterval(int value)
        {
            _json["Settings"]["UpdateInterval"] = value;
            Save();
        }

    
    // ---------------------------------------------------------
    // Настройки бирж
    // ---------------------------------------------------------
    public static ExchangeSettings GetExchange(int id)
        {
            var ex = _json["Exchanges"]?[id.ToString()];
            if (ex == null)
                return null;

            return new ExchangeSettings
            {
                Name = ex["Name"]?.ToString(),
                Enabled = ex["Enabled"]?.Value<bool>() ?? false,
                ApiUrl = ex["ApiUrl"]?.ToString(),
                SingleSymbolApiUrl = ex["SingleSymbolApiUrl"]?.ToString()
            };
        }

        public static void SetExchangeEnabled(int id, bool enabled)
        {
            var ex = _json["Exchanges"]?[id.ToString()];
            if (ex == null)
                return;

            ex["Enabled"] = enabled;
            Save();
        }

        public static void SetExchangeName(int id, string name)
        {
            var ex = _json["Exchanges"]?[id.ToString()];
            if (ex == null)
                return;

            ex["Name"] = name;
            Save();
        }

        public static void SetExchangeApiUrl(int id, string url)
        {
            var ex = _json["Exchanges"]?[id.ToString()];
            if (ex == null)
                return;

            ex["ApiUrl"] = url;
            Save();
        }

        public static void SetExchangeSingleSymbolApiUrl(int id, string url)
        {
            var ex = _json["Exchanges"]?[id.ToString()];
            if (ex == null)
                return;

            ex["SingleSymbolApiUrl"] = url;
            Save();
        }
    }

}

public class ExchangeSettings
{
    public string Name { get; set; }

    public string ApiUrl { get; set; }

    public string SingleSymbolApiUrl { get; set; }

    public bool Enabled { get; set; }
}
