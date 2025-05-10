using Cookbook.Models.Enums;
using System.Globalization;
using System.Windows.Data;

namespace Cookbook.Converters;

public class PageOrientationToItemsSourceConverter : IValueConverter
{
	public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		return Enum.GetValues(typeof(PageOrientation));
	}

	public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}