using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitWalletApp.Converters
{
    public class TypeToColorConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }

        // ... (Tu lógica de Convert aquí) ...

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // ¡Este método debe existir, aunque no lo uses!
            throw new NotImplementedException("ConvertBack no implementado para este convertidor.");
        }
    }
}
