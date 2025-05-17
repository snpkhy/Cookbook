using Cookbook.Views;
using System.Windows;
using Cookbook.Dao;
using MahApps.Metro.Controls.Dialogs;
using Cookbook.DataBase;
using Cookbook.ViewModels;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Cookbook;

public partial class App
{
	protected override Window CreateShell()
	{
		return Container.Resolve<MainWindow>();
	}

	protected override void OnStartup(StartupEventArgs e)
	{
		DatabaseFacade facade = new DatabaseFacade(new UserDataContext());
		facade.EnsureCreated();
		base.OnStartup(e);
	}

	protected override void RegisterTypes(IContainerRegistry containerRegistry)
	{
		containerRegistry.Register<ISettingsDao, SettingsDao>();
		containerRegistry.Register<ITranslationsDao, TranslationsDao>();
		containerRegistry.RegisterSingleton<IDialogCoordinator, DialogCoordinator>();
		containerRegistry.RegisterForNavigation<AddRecipeView>();
		containerRegistry.RegisterForNavigation<HomeView>();
		containerRegistry.RegisterForNavigation<AccountView>();
		containerRegistry.RegisterForNavigation<HelpView>();
		containerRegistry.RegisterForNavigation<SettingsView>();
		containerRegistry.RegisterForNavigation<CookbooksView>();
		containerRegistry.RegisterDialogWindow<CustomDialogWindow>();
		containerRegistry.RegisterDialog<LoginView, LoginViewModel>();
		containerRegistry.RegisterDialog<NewCookbookView, NewCookbookViewModel>();
		containerRegistry.RegisterDialog<RegistrationView, RegistrationViewModel>();
	}
}