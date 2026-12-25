using System;
using System.Globalization;
using System.Windows.Data;

namespace ChudoObuvApp
{

    public class ImgConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string fileName = value as string;
            if (string.IsNullOrWhiteSpace(fileName))
                return "/Res/picture.png";
            return $"/Res/{fileName}";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
