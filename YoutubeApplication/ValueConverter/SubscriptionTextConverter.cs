using System;
using System.Globalization;
using System.Windows.Data;

namespace YoutubeApplication.ValueConverter
{
    internal class SubscriptionTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isSubscribed && isSubscribed)
            {
                return "Subscribed";
            }

            return "Subscribe";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
