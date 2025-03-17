using ControlzEx.Theming;
using System.Windows;
using MahApps.Metro.Controls;

namespace Cookbook.ViewModels;

public class MainWindowViewModel : BindableBase
{
	#region Private Fields 
	
	private readonly IRegionManager _regionManager;

	#endregion

	#region public HamburgerMenuIconItem SelectedItem

	private HamburgerMenuIconItem _selectedItem = null!;
	public HamburgerMenuIconItem SelectedItem
	{
		get => _selectedItem;
		set
		{
			if (SetProperty(ref _selectedItem, value))
			{
				_regionManager.RequestNavigate("ContentRegion", _selectedItem.Tag + "View");
			}
		}
	}

	#endregion

	#region public bool IsDarkTheme

	private bool _isDarkTheme;
	public bool IsDarkTheme
	{
		get => _isDarkTheme;
		set => SetProperty(ref _isDarkTheme, value);
	}

	#endregion

	public MainWindowViewModel(IRegionManager regionManager)
	{
		_regionManager            = regionManager;
		ThemeManager.Current.ChangeTheme(Application.Current, "Dark", "Olive");
		IsDarkTheme               = true;
		ChangeThemeToDarkCommand  = new DelegateCommand(ChangeThemeToDark);
		ChangeThemeToLightCommand = new DelegateCommand(ChangeThemeToLight);
		MainWindowLoadedCommand   = new DelegateCommand(MainWindowLoaded);
	}

	#region public DelegateCommand MainWindowLoadedCommand
	
	public DelegateCommand MainWindowLoadedCommand { get; }
	private void MainWindowLoaded()
	{
		_regionManager.RequestNavigate("ContentRegion", "SettingsView");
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