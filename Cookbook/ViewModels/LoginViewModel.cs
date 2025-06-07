using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cookbook.Dao;
using Cookbook.Helpers;
using Cookbook.Models;
using Cookbook.Services;
using MahApps.Metro.Controls.Dialogs;

namespace Cookbook.ViewModels;

public class LoginViewModel : BindableBase, IDialogAware
{
	private readonly IDialogService _dialogService;
	private readonly IUserService _userService;
	private readonly IDialogCoordinator _dialogCoordinator;
	private readonly IUserDao _userDao;

	private string _email;
	public string Email
	{
		get => _email;
		set => SetProperty(ref _email, value);
	}

	private string _password;
	public string Password
	{
		get => _password;
		set => SetProperty(ref _password, value);
	}

	private bool _rememberMe;
	public bool RememberMe
	{
		get => _rememberMe;
		set => SetProperty(ref _rememberMe, value);
	}

	public LoginViewModel(IDialogService dialogService, IUserService userService, IDialogCoordinator dialogCoordinator, IUserDao userDao)
	{
		_dialogService = dialogService;
		_userService = userService;
		_dialogCoordinator = dialogCoordinator;
		_userDao = userDao;

		OpenSignUpDialogCommand = new DelegateCommand(OpenSignUpDialog);
		LoginCommand = new DelegateCommand(async () => await LoginAsync(), CanLogin);
	}

	public DelegateCommand OpenSignUpDialogCommand { get; }

	private void OpenSignUpDialog()
	{
		RequestClose.Invoke();
		_dialogService.ShowDialog("RegistrationView");
	}

	public DelegateCommand LoginCommand { get; }

	private bool CanLogin()
	{
		//todo
		return true;
		//return !string.IsNullOrWhiteSpace(Email) && !string.IsNullOrWhiteSpace(Password);
	}

	private async Task LoginAsync()
	{
		try
		{
			if (string.IsNullOrWhiteSpace(Email))
			{
				await _dialogCoordinator.ShowMessageAsync(this, LanguageTranslation.Translations.Instance.Translate("lblError"),
														   LanguageTranslation.Translations.Instance.Translate("msgEnterEmail"));
				return;
			}

			if (string.IsNullOrWhiteSpace(Password))
			{
				await _dialogCoordinator.ShowMessageAsync(this, LanguageTranslation.Translations.Instance.Translate("lblError"),
														   LanguageTranslation.Translations.Instance.Translate("msgEnterPassword"));
				return;
			}

			var user = await _userService.GetUserByEmailAsync(Email.Trim().ToLower());

			if (user == null)
			{
				await _dialogCoordinator.ShowMessageAsync(this, LanguageTranslation.Translations.Instance.Translate("lblLoginError"),
					LanguageTranslation.Translations.Instance.Translate("msgUserNotFound"));
				return;
			}

			if (!VerifyPassword(Password, user.Password))
			{
				await _dialogCoordinator.ShowMessageAsync(this, LanguageTranslation.Translations.Instance.Translate("lblLoginError"),
														   LanguageTranslation.Translations.Instance.Translate("msgWrongPassword"));
				return;
			}

			if (!user.IsActive)
			{
				await _dialogCoordinator.ShowMessageAsync(this, LanguageTranslation.Translations.Instance.Translate("lblLoginError"),
														   LanguageTranslation.Translations.Instance.Translate("msgAccountDeactivated"));
				return;
			}

			user.LastLoginAt = DateTime.Now;
			await _userService.UpdateUserAsync(user);

			await _dialogCoordinator.ShowMessageAsync(this, LanguageTranslation.Translations.Instance.Translate("lblSuccess"),
													   string.Format(LanguageTranslation.Translations.Instance.Translate("msgWelcomeUser"), GetDisplayName(user)));

			//var parameters = new DialogParameters
			//{
			//	{ "LoggedInUser", user },
			//	{ "RememberMe", RememberMe }
			//};

			if (RememberMe)
			{
				_userDao.RememberUser(user.Id);
			}

			RequestClose.Invoke(ButtonResult.OK);
		}
		catch (Exception ex)
		{
			await _dialogCoordinator.ShowMessageAsync(this, LanguageTranslation.Translations.Instance.Translate("lblError"),
													   string.Format(LanguageTranslation.Translations.Instance.Translate("msgLoginErrorGeneric"), ex.Message));
			System.Diagnostics.Debug.WriteLine($"Login error: {ex}");
		}
	}

	private bool VerifyPassword(string password, string existedPassword)
	{
		try
		{
			return password == Cryptography.Decrypt(existedPassword);
		}
		catch (Exception ex)
		{
			System.Diagnostics.Debug.WriteLine($"Password verification error: {ex}");
			return false;
		}
	}

	private string GetDisplayName(User user)
	{
		if (!string.IsNullOrEmpty(user.FirstName) && !string.IsNullOrEmpty(user.LastName))
		{
			return $"{user.FirstName} {user.LastName}";
		}
		else if (!string.IsNullOrEmpty(user.FirstName))
		{
			return user.FirstName;
		}
		else if (!string.IsNullOrEmpty(user.LastName))
		{
			return user.LastName;
		}
		else
		{
			return user.Email;
		}
	}

	public bool CanCloseDialog()
	{
		return true;
	}

	public void OnDialogClosed()
	{
		if (!RememberMe)
		{
			Email = string.Empty;
		}

		Password = string.Empty;
	}

	public void OnDialogOpened(IDialogParameters parameters)
	{
		if (parameters?.ContainsKey("SavedEmail") == true)
		{
			Email = parameters.GetValue<string>("SavedEmail");
			RememberMe = true;
		}
	}

	public DialogCloseListener RequestClose { get; }
}