using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Maui.Graphics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitWalletApp.Converters
{
    public class BoolToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isCompleted)
            {
                // Si está completada, color verde claro; si no, color blanco/por defecto
                return isCompleted ? Color.FromArgb("#E6F5E6") : Color.FromRgb(255, 255, 255);
            }
            return Color.FromRgb(255, 255, 255);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
