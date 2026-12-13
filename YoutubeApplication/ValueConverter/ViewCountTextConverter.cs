using System;
using System.Globalization;
using System.Windows.Data;

namespace YoutubeApplication.ValueConverter
{
    internal class ViewCountTextConverter : IValueConverter
    {
        private static readonly string[] Units = { "", "K", "M", "B" };

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
            {
                return string.Empty;
            }

            string valueStr = value.ToString();
            if (string.IsNullOrWhiteSpace(valueStr))
            {
                return string.Empty;
            }

            if (!decimal.TryParse(valueStr, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal count))
            {
                return valueStr;
            }

            if (count < 1000m)
            {
                return Math.Floor(count).ToString("0", CultureInfo.InvariantCulture);
            }

            int unitIndex = 0;
            while (count >= 1000m && unitIndex < Units.Length - 1)
            {
                count /= 1000m;
                unitIndex++;
            }

            // 小於 10 保留 1 位小數，其餘取整數（無條件捨去）
            decimal factor = count < 10m ? 10m : 1m;
            decimal truncated = Math.Floor(count * factor) / factor;

            return truncated.ToString("0.#", CultureInfo.InvariantCulture) + Units[unitIndex];
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
