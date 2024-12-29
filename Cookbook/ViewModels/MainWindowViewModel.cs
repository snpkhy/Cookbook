using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using ControlzEx.Theming;

namespace Cookbook.ViewModels;
	
public class MainWindowViewModel : BindableBase
{
	#region public string Text

	private string? _text;

	public string? Text
	{
		get => _text;
		set => SetProperty(ref _text, value);
	}

	#endregion

	public MainWindowViewModel()
	{
		ItemInvokedCommand = new DelegateCommand<object>(OnItemInvoked);
		//Text                      = "Dark";
		//ChangeThemeToDarkCommand  = new DelegateCommand(ChangeThemeToDark);
		//ChangeThemeToLightCommand = new DelegateCommand(ChangeThemeToLight);
	}

	public DelegateCommand<object> ItemInvokedCommand { get; }

	void OnItemInvoked(object parameter)
	{
	}


	#region public DelegateCommand ChangeThemeToDarkCommand

	public DelegateCommand ChangeThemeToDarkCommand { get; }

	void ChangeThemeToDark()
	{
		Text = "Light";
		ThemeManager.Current.ChangeTheme(Application.Current, "Dark.Orange");
	}

	#endregion

	#region public DelegateCommand ChangeThemeToLightCommand

	public DelegateCommand ChangeThemeToLightCommand { get; }

	void ChangeThemeToLight()
	{
		Text = "Dark";
		ThemeManager.Current.ChangeTheme(Application.Current, "Light.Orange");
	}

	#endregion
}