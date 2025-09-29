using System.Globalization;
using System.Collections.ObjectModel;
using SmartHouse.Models;

namespace SmartHouse.Converters
{
    // Convertidor para colores según la acción
    public class ActionToColorConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is string action && parameter is string colorType)
            {
                bool isOn = action == "ON";
                
                return colorType switch
                {
                    "Dark" => isOn ? Color.FromArgb("#065535") : Color.FromArgb("#3a1e1e"),
                    "Light" => isOn ? Color.FromArgb("#10B981") : Color.FromArgb("#7a3333"),
                    "Shadow" => isOn ? Color.FromArgb("#4CAF50") : Color.FromArgb("#EF4444"),
                    "Icon" => isOn ? Color.FromArgb("#34D399") : Color.FromArgb("#F87171"),
                    "Badge" => isOn ? Color.FromArgb("#10B981") : Color.FromArgb("#EF4444"),
                    "Text" => isOn ? Color.FromArgb("#86EFAC") : Color.FromArgb("#FCA5A5"),
                    _ => Color.FromArgb("#666666")
                };
            }
            return Color.FromArgb("#666666");
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    // Convertidor de acción a emoji
    public class ActionToEmojiConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is string action)
            {
                return action == "ON" ? "💡" : "🔌";
            }
            return "❓";
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    // Contador de eventos por tipo
    public class EventsCountConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is ObservableCollection<LightEvent> events && parameter is string action)
            {
                return events.Count(e => e.Action == action).ToString();
            }
            return "0";
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}