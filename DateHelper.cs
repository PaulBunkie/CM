using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoMonitor
{
    public class DateHelper
    {
        private const string UtcFormat = "yyyy-MM-dd HH:mm:ss'Z'";
        private const string DisplayFormat = "yyyy-MM-dd HH:mm:ss";

        /// <summary>
        /// Конвертирует сохраненную UTC-строку в локальное время для отображения
        /// </summary>
        public static string ToLocalDisplay(string utcString)
        {
            if (string.IsNullOrEmpty(utcString)) return string.Empty;

            try
            {
                // Парсим строку как UTC
                DateTime utcDate = DateTime.ParseExact(
                    utcString,
                    UtcFormat,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.AdjustToUniversal
                );

                // Переводим в часовой пояс компьютера и форматируем
                return utcDate.ToLocalTime().ToString(DisplayFormat);
            }
            catch (FormatException)
            {
                // На случай, если формат строки в базе данных повредился
                return "Неверный формат даты";
            }
        }


        /// <summary>
        /// Вспомогательный метод: генерирует текущую UTC-строку для сохранения в базу
        /// </summary>
        public static string GetNowUtcString()
        {
            return DateTime.UtcNow.ToString(UtcFormat);
        }
    }
}
