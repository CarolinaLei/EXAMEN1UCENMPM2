using System;
using System.Globalization;
using System.IO;
using Microsoft.Maui.Controls;


namespace EXAMEN1UCENMPM2.Converters
{
    public class Base64ToImageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                var str = value as string;
                if (string.IsNullOrEmpty(str)) return null;
                var bytes = System.Convert.FromBase64String(str);
                return ImageSource.FromStream(() => new MemoryStream(bytes));
            }
            catch
            {
                return null;
            }
        }


        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
