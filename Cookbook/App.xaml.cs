using Cookbook.Views;
using System.Windows;
using Cookbook.Dao;
using MahApps.Metro.Controls.Dialogs;
using Cookbook.DataBase;
using Cookbook.Models;
using Cookbook.Services;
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
		containerRegistry.RegisterSingleton<ICategoryService, CategoryService>();
		containerRegistry.RegisterSingleton<IUserDao, UserDao>();
		containerRegistry.RegisterSingleton<IPdfService, PdfService>();
		containerRegistry.RegisterSingleton<INavigationService, NavigationService>();
		containerRegistry.RegisterSingleton<IRecipeService, RecipeService>();
		containerRegistry.RegisterSingleton<IUserService, UserService>();
		containerRegistry.RegisterSingleton<ISettingsDao, SettingsDao>();
		containerRegistry.RegisterSingleton<ITranslationsDao, TranslationsDao>();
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
		containerRegistry.RegisterDialog<ChangeAccountsView, ChangeAccountsViewModel>();
		containerRegistry.RegisterDialog<RecipeView>();
	}
}