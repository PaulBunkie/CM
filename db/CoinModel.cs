using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoMonitor.db
{
    public class CoinModel
    {
        public long Id { get; set; }

        public string Symbol { get; set; }
        public string Description { get; set; }
        public string Comment { get; set; }

        public decimal Price { get; set; }
        public decimal AlertPrice { get; set; }

        public int ExchangeId { get; set; }
        public string ImagePath { get; set; }

        // 0 = trigger, 1 = limit
        public AlertType Type { get; set; }

        // 0 = long, 1 = short
        public AlertDirection Direction { get; set; }

        // 1 = active, 0 = noActive, 3 = deleted
        public AlertStatus Status { get; set; }

        public string CreatedDate { get; set; }
        public string LastDate { get; set; }
        public string AlertDate { get; set; }

        public static CoinModel Clone(CoinModel coin)
        {
            return new CoinModel()
            {
                Symbol = coin.Symbol,
                Description = coin.Description,
                Comment = coin.Comment,
                Price = coin.Price,
                AlertPrice = coin.AlertPrice,
                ExchangeId = coin.ExchangeId,
                ImagePath = coin.ImagePath,
                Type = coin.Type,
                Direction = coin.Direction,
                Status = coin.Status,
            };
        }
    }
}
