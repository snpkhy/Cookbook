using Cookbook.Dao;
using Cookbook.Helpers;
using Cookbook.Models;

namespace Cookbook.ViewModels;

public class MainWindowViewModel : BindableBase
{
	#region Private Fields 
	
	private readonly IRegionManager _regionManager;

	#endregion

	#region public bool IsDarkTheme

	private bool _isDarkTheme;
	public bool IsDarkTheme
	{
		get => _isDarkTheme;
		set => SetProperty(ref _isDarkTheme, value);
	}

	#endregion

	public MainWindowViewModel(IRegionManager regionManager, ISettingsDao settingsDao)
	{
		_regionManager            = regionManager;
		Settings settings = settingsDao.Read();
		if (settings.IsDarkModeOn)
		{
			AppThemeManager.EnableDarkMode();
		}
		else
		{
			AppThemeManager.DisableDarkMode();
		}
		MainWindowLoadedCommand   = new DelegateCommand(MainWindowLoaded);
		NavigateCommand           = new DelegateCommand<string>(Navigate);
	}

	#region public DelegateCommand<string> NavigateCommand

	public DelegateCommand<string> NavigateCommand { get; }
	private void Navigate(string viewName)
	{
		_regionManager.RequestNavigate("ContentRegion", viewName);
	}

	#endregion

	#region public DelegateCommand MainWindowLoadedCommand

	public DelegateCommand MainWindowLoadedCommand { get; }
	private void MainWindowLoaded()
	{
		_regionManager.RequestNavigate("ContentRegion", "HomeView");
	}

	#endregion
}