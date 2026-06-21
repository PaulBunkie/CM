using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.VisualStyles;

namespace CryptoMonitor.db
{
    public static class AlertLogic
    {
        public static bool IsAlertTriggered(CoinModel coin)
        {
            // LONG
            if (coin.Direction == AlertDirection.Long)
            {
                return coin.Type switch
                {
                    AlertType.Trigger => coin.Price >= coin.AlertPrice,
                    AlertType.Limit => coin.Price <= coin.AlertPrice,
                    _ => false
                };
            }
            // SHORT
            else if (coin.Direction == AlertDirection.Short)
            {
                return coin.Type switch
                {
                    AlertType.Trigger => coin.Price <= coin.AlertPrice,
                    AlertType.Limit => coin.Price >= coin.AlertPrice,
                    _ => false
                };
            }

            return false;
        }
    }
}
