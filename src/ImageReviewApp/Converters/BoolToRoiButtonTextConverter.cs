using System.Globalization;
using System.Windows.Data;

namespace ImageReviewApp.Converters;

/// <summary>
/// Converts ROI selection mode boolean to button text.
/// </summary>
public class BoolToRoiButtonTextConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool isSelecting)
        {
            return isSelecting ? "Cancel Selection" : "Select ROI";
        }
        return "Select ROI";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
