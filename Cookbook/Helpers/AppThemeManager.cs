using ControlzEx.Theming;
using System.Windows;

namespace Cookbook.Helpers;

public static class AppThemeManager
{
	public static void EnableDarkMode()
	{
		ThemeManager.Current.ChangeTheme(Application.Current, "Dark.Olive");
	}
	public static void DisableDarkMode()
	{
		ThemeManager.Current.ChangeTheme(Application.Current, "Light.Olive");
	}
}