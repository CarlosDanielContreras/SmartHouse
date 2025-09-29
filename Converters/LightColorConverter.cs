using System.Globalization;

namespace SmartHouse.Converters
{
    public class LightColorConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is bool isOn && parameter is string position)
            {
                if (isOn)
                {
                    // Verde/amarillo cuando está encendida
                    return position == "Start" ? Color.FromArgb("#4CAF50") : Color.FromArgb("#8BC34A");
                }
                else
                {
                    // Gris cuando está apagada
                    return position == "Start" ? Color.FromArgb("#424242") : Color.FromArgb("#616161");
                }
            }
            return Color.FromArgb("#424242");
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}