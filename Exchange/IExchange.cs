using CryptoMonitor.db;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoMonitor.Exchange
{
    public interface IExchange
    {
        // Уникальный системный идентификатор биржи (жёстко зашит в код)
        int Id { get; }

        // Имя биржи (может меняться в appsettings.json)
        string Name { get; }

        // Нужно ли мониторить биржу (Enabled в настройках)
        bool ShouldMonitor();

        // Получить список монет, которые относятся к этой бирже
        List<CoinModel> GetActiveCoins();

        // Загрузить ВСЕ цены с биржи (REST API)
        Task<List<PriceResult>> LoadPrices();

        // Обновить цены монет в репозитории + обновить внутренний кэш
        void UpdateCoinPrices(List<PriceResult> prices);

        // Получить цену конкретной монеты из кэша
        decimal? GetPrice(string symbol);

        // Загрузка цены одной монеты
        Task<decimal?> LoadSinglePrice(string symbol);

    }
}
