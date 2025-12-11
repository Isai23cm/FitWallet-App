using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Maui.Graphics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitWalletApp.Converters
{
    public class BoolToProgressColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isCompleted)
            {
                // Si está completada, color gris oscuro; si no, color verde vibrante
                return isCompleted ? Color.FromRgb(150, 150, 150) : Color.FromRgb(3, 179, 3);
            }
            return Color.FromRgb(3, 179, 3);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
