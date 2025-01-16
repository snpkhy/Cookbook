using ControlzEx.Theming;
using System.Windows;

namespace Cookbook.ViewModels;

public class MainWindowViewModel : BindableBase
{
	#region public bool IsDarkTheme

	private bool _isDarkTheme;
	public bool IsDarkTheme
	{
		get => _isDarkTheme;
		set => SetProperty(ref _isDarkTheme, value);
	}

	#endregion

	public MainWindowViewModel()
	{
		ThemeManager.Current.ChangeTheme(Application.Current, "Dark", "Olive");
		ItemInvokedCommand        = new DelegateCommand<object>(OnItemInvoked);
		IsDarkTheme               = true;
		ChangeThemeToDarkCommand  = new DelegateCommand(ChangeThemeToDark);
		ChangeThemeToLightCommand = new DelegateCommand(ChangeThemeToLight);
	}

	#region public DelegateCommand<object> ItemInvokedCommand

	public DelegateCommand<object> ItemInvokedCommand { get; }
	void OnItemInvoked(object parameter)
	{
	}

	#endregion

	#region public DelegateCommand ChangeThemeToDarkCommand

	public DelegateCommand ChangeThemeToDarkCommand { get; }
	void ChangeThemeToDark()
	{
		IsDarkTheme = true;
		ThemeManager.Current.ChangeTheme(Application.Current, "Dark.Olive");
	}

	#endregion

	#region public DelegateCommand ChangeThemeToLightCommand

	public DelegateCommand ChangeThemeToLightCommand { get; }
	void ChangeThemeToLight()
	{
		IsDarkTheme = false;
		ThemeManager.Current.ChangeTheme(Application.Current, "Light.Olive");
	}

	#endregion
}