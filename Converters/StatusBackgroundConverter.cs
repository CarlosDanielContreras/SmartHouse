using System.Globalization;

namespace SmartHouse.Converters
{
    public class StatusBackgroundConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is bool isOn)
            {
                return isOn ? Color.FromArgb("#4CAF50") : Color.FromArgb("#666666");
            }
            return Color.FromArgb("#666666");
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}