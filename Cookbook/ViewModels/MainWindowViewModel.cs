using System.Collections;
using ControlzEx.Theming;
using System.Windows;
using MahApps.Metro.Controls;

namespace Cookbook.ViewModels;

public class MainWindowViewModel : BindableBase
{
	#region Private Fields 
	
	private readonly IRegionManager _regionManager;

	#endregion

	private HamburgerMenuIconItem _selectedItem;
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
		ItemInvokedCommand        = new DelegateCommand<object>(OnItemInvoked);
		IsDarkTheme               = true;
		ChangeThemeToDarkCommand  = new DelegateCommand(ChangeThemeToDark);
		ChangeThemeToLightCommand = new DelegateCommand(ChangeThemeToLight);
		MainWindowLoadedCommand   = new DelegateCommand(MainWindowLoaded);
		ItemClickCommand          = new DelegateCommand<object>(ItemClick);
	}

	#region public DelegateCommand MainWindowLoadedCommand
	
	public DelegateCommand MainWindowLoadedCommand { get; }
	private void MainWindowLoaded()
	{
		_regionManager.RequestNavigate("ContentRegion", "SettingsView");
	}

	#endregion

	#region public DelegateCommand<object> ItemClickCommand

	public DelegateCommand<object> ItemClickCommand { get; }
	private void ItemClick(object parameter)
	{
		//var e = parameter as ItemClickEventArgs;
		//var hamburgerMenu = e.OriginalSource as HamburgerMenu;
		//var itemsSource = (IEnumerable)hamburgerMenu?.ItemsSource;
		
	}

	#endregion

	#region public DelegateCommand<object> ItemInvokedCommand

	public DelegateCommand<object> ItemInvokedCommand { get; }
	private void OnItemInvoked(object parameter)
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