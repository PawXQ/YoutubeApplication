using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;

namespace YoutubeApplication.ValueConverter
{
    internal class EditCommentVisibleConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool isEditing = (bool)value;
            string editedParameter = (string)parameter;

            if (isEditing && editedParameter == "modify") return Visibility.Visible;
            else if (!isEditing && editedParameter == "display") return Visibility.Visible;

            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
