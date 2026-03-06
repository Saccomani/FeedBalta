using System.Globalization;

namespace Feed.Converters;

public class TagToColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not string tag)
            return Colors.Gray;

        return tag.ToLower() switch
        {
            "maui" => Colors.Purple,
            "ui" => Colors.Blue,
            "feed" => Colors.Green,
            "backend" => Colors.Orange,
            _ => Colors.Gray
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}