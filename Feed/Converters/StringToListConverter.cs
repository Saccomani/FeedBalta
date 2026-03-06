using System.Globalization;

namespace Feed.Converters;

public class StringToListConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is string tags && !string.IsNullOrWhiteSpace(tags))
            return tags.Split(',').Select(t => t.Trim()).ToList();

        return new List<string>();
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}