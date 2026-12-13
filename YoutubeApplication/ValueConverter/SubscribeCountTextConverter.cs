using System;
using System.Globalization;
using System.Windows.Data;

namespace YoutubeApplication.ValueConverter
{
    internal class SubscribeCountTextConverter : IValueConverter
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

            // 最多保留 3 位有效數字（無條件捨去）
            decimal factor;
            if (count < 10m)
            {
                factor = 100m; // X.XX
            }
            else if (count < 100m)
            {
                factor = 10m;  // XX.X
            }
            else
            {
                factor = 1m;   // XXX
            }

            decimal truncated = Math.Floor(count * factor) / factor;
            return truncated.ToString("0.##", CultureInfo.InvariantCulture) + Units[unitIndex];
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
