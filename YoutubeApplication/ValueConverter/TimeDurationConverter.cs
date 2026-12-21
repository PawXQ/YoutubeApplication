using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Xml;
using static System.Net.Mime.MediaTypeNames;

namespace YoutubeApplication.ValueConverter
{
    internal class TimeDurationConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // PT1H56M4S: 1:56:04
            // PT24S: 0:24
            // PT20M0S: 20:00
            // PT1H3S: 1:00:03

            string valueStr = value?.ToString()?.Trim();

            if (string.IsNullOrEmpty(valueStr) || valueStr == "0")
            {
                return "0:00";
            }

            TimeSpan ts;
            if (valueStr.StartsWith("P", StringComparison.OrdinalIgnoreCase) ||
                valueStr.StartsWith("-P", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    ts = XmlConvert.ToTimeSpan(valueStr);
                }
                catch (Exception ex) when (ex is FormatException || ex is OverflowException)
                {
                    return "0:00";
                }
            }
            else if (!TimeSpan.TryParse(valueStr, out ts))
            {
                return "0:00";
            }

            if (ts < TimeSpan.Zero)
            {
                ts = TimeSpan.Zero;
            }

            if (ts.TotalHours >= 1)
            {
                return $"{(int)ts.TotalHours}:{ts:mm\\:ss}";
            }
            else
            {
                return $"{ts.Minutes}:{ts:ss}";
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
