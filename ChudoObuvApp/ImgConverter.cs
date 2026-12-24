using System;
using System.Globalization;
using System.IO;
using System.Windows.Data;
using System.Windows.Media.Imaging;
namespace ChudoObuvApp
{
    public class ImgConverter : IValueConverter
    {  
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => value == null ? "/Res/picture.png" : $"/Res/{value}";

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
