using Cookbook.Models.Enums;
using System.Globalization;
using System.Windows.Data;

namespace Cookbook.Converters;

public class CoursesToItemsSourceConverter : IValueConverter
{
	public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		return Enum.GetValues(typeof(Courses));
	}

	public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}