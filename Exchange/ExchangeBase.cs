using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoMonitor.Exchange
{
    using CryptoMonitor.db;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public abstract class ExchangeBase : IExchange
    {
        // Кэш цен: Symbol → Price
        protected readonly Dictionary<string, decimal> _priceCache =
            new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

        // Уникальный ID биржи (жёстко зашит в наследнике)
        public abstract int Id { get; }

        // Имя биржи (может меняться в appsettings.json)
        public abstract string Name { get; }


        // -----------------------------
        // Настройки биржи
        // -----------------------------
        public virtual bool ShouldMonitor()
        {
            var settings = SettingsManager.GetExchange(Id);
            return settings?.Enabled ?? false;
        }

        // -----------------------------
        // Монеты биржи
        // -----------------------------
        public virtual List<CoinModel> GetActiveCoins()
        {
            return null;////CoinRepository.GetByExchange(Id);
        }

        // -----------------------------
        // Загрузка ВСЕХ цен с биржи
        // (реализуется в наследнике)
        // -----------------------------
        public abstract Task<List<PriceResult>> LoadPrices();

        // ---------------------------------------------------------
        // Загрузка цены одной монеты
        // ---------------------------------------------------------
        public abstract Task<decimal?> LoadSinglePrice(string symbol);

        // -----------------------------
        // Обновление цен монет + кэш + алерты
        // -----------------------------
        public virtual void UpdateCoinPrices(List<PriceResult> prices)
        {
            var coins = GetActiveCoins();

            foreach (var coin in coins)
            {
                var p = prices.FirstOrDefault(x =>
                    x.Symbol.Equals(coin.Symbol, StringComparison.OrdinalIgnoreCase));

                if (p == null)
                    continue;

                // обновляем кэш
                _priceCache[coin.Symbol] = p.Price;

                // обновляем цену в репозитории
                ////CoinRepository.UpdatePrice(coin.Id, p.Price);

                // проверяем алерты
                CheckAlerts(coin, p.Price);
            }
        }

        // -----------------------------
        // Получение цены одной монеты из кэша
        // -----------------------------
        public virtual decimal? GetPrice(string symbol)
        {
            if (_priceCache.TryGetValue(symbol, out var price))
                return price;

            return null;
        }

        // -----------------------------
        // Проверка алертов
        // -----------------------------
        protected virtual void CheckAlerts(CoinModel coin, decimal price)
        {
            if (coin.AlertPrice == null)
                return;

            if (price >= coin.AlertPrice)
            {
                /*EventBus.RaisePriceAlert(new PriceAlertEvent
                {
                    ExchangeId = Id,
                    ExchangeName = Name,
                    Symbol = coin.ExchangeSymbol,
                    Price = price,
                    Message = $"{coin.ExchangeSymbol} достиг цены {price} на {Name}"
                });*/
            }
        }
    }
}
