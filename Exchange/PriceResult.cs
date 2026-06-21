using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoMonitor.Exchange
{
    public class PriceResult
    {
        // Символ монеты, как возвращает биржа (BTCUSDT, BTC_USDT и т.д.)
        public string Symbol { get; set; }

        // Цена монеты
        public decimal Price { get; set; }
    }
}
