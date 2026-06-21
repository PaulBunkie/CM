using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoMonitor.Exchange
{
    public static class ExchangeFactory
    {
        private static readonly List<IExchange> _exchanges = new()
        {
            new MexcExchange(),    // ID = 1
            new BingxExchange(),   // ID = 2
            new BybitExchange(),   // ID = 3
            new BinanceExchange()  // ID = 4
        };

        // Получить все биржи
        public static IEnumerable<IExchange> GetAll() => _exchanges;

        // Получить биржу по ID
        public static IExchange GetById(int id) =>
            _exchanges.FirstOrDefault(x => x.Id == id);

        // Получить биржу по имени (если нужно)
        public static IExchange GetByName(string name) =>
            _exchanges.FirstOrDefault(x => x.Name.Equals(name, System.StringComparison.OrdinalIgnoreCase));

    }
}
