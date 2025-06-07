using Cookbook.Models;
using Cookbook.Models.Enums;
using Cookbook.Services;
using MahApps.Metro.Controls.Dialogs;
using System.Text.RegularExpressions;
using Cookbook.Dao;

namespace Cookbook.ViewModels;

public class RegistrationViewModel : BindableBase, IDialogAware
{
	private readonly IDialogService _dialogService;
	private readonly IUserService _userService;
	private readonly IDialogCoordinator _dialogCoordinator;

	private string _firstName;
	public string FirstName
	{
		get => _firstName;
		set => SetProperty(ref _firstName, value);
	}

	private string _lastName;
	public string LastName
	{
		get => _lastName;
		set => SetProperty(ref _lastName, value);
	}

	private string _email;
	public string Email
	{
		get => _email;
		set => SetProperty(ref _email, value);
	}

	private DateTime _birthday;
	public DateTime Birthday
	{
		get => _birthday;
		set => SetProperty(ref _birthday, value);
	}

	private Gender _selectedGender;
	public Gender SelectedGender
	{
		get => _selectedGender;
		set => SetProperty(ref _selectedGender, value);
	}

	private string _password;
	public string Password
	{
		get => _password;
		set => SetProperty(ref _password, value);
	}

	public RegistrationViewModel(IDialogService dialogService, IUserService userService,
		IDialogCoordinator dialogCoordinator)
	{
		_userService = userService;
		_dialogCoordinator = dialogCoordinator;
		_dialogService = dialogService;

		SelectGenderCommand = new DelegateCommand<object>(SelectGender);
		SignUpCommand = new DelegateCommand(async () => await SignUpAsync(), CanSignUp);
		OpenSignInDialogCommand = new DelegateCommand(OpenSignInDialog);
	}

	public DelegateCommand<object> SelectGenderCommand { get; }
	private void SelectGender(object parameter)
	{
		if (parameter is Gender selectedGender) SelectedGender = selectedGender;
	}

	public DelegateCommand SignUpCommand { get; set; }
	private bool CanSignUp()
	{
		//todo
		return true;
		//return !string.IsNullOrWhiteSpace(FirstName) &&
		//       !string.IsNullOrWhiteSpace(LastName) &&
		//       !string.IsNullOrWhiteSpace(Email) &&
		//       !string.IsNullOrWhiteSpace(Password) &&
		//       IsValidEmail(Email) && 
		//       Password.Length > 6;
	}
	private bool IsValidEmail(string email)
	{
		if (string.IsNullOrWhiteSpace(email))
			return false;

		try
		{
			var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase);
			return emailRegex.IsMatch(email);
		}
		catch
		{
			return false;
		}
	}
	private bool ValidateInput()
	{
		var errors = new List<string>();

		if (string.IsNullOrWhiteSpace(FirstName))
			errors.Add(LanguageTranslation.Translations.Instance.Translate("msgFirstNameRequired"));
		else if (FirstName.Trim().Length < 2)
			errors.Add(LanguageTranslation.Translations.Instance.Translate("msgFirstNameMinLength"));

		if (string.IsNullOrWhiteSpace(LastName))
			errors.Add(LanguageTranslation.Translations.Instance.Translate("msgLastNameRequired"));
		else if (LastName.Trim().Length < 2)
			errors.Add(LanguageTranslation.Translations.Instance.Translate("msgLastNameMinLength"));

		if (string.IsNullOrWhiteSpace(Email))
			errors.Add(LanguageTranslation.Translations.Instance.Translate("msgEmailRequired"));
		else if (!IsValidEmail(Email))
			errors.Add(LanguageTranslation.Translations.Instance.Translate("msgEmailInvalid"));

		if (string.IsNullOrWhiteSpace(Password))
			errors.Add(LanguageTranslation.Translations.Instance.Translate("msgPasswordRequired"));
		else if (Password.Length < 6)
			errors.Add(LanguageTranslation.Translations.Instance.Translate("msgPasswordMinLength"));

		if (Birthday > DateTime.Now.AddYears(-13))
			errors.Add(LanguageTranslation.Translations.Instance.Translate("msgAgeRestriction"));

		if (Birthday < DateTime.Now.AddYears(-120))
			errors.Add(LanguageTranslation.Translations.Instance.Translate("msgValidBirthDate"));

		if (errors.Any())
		{
			// Join all errors into a single string for display
			_dialogCoordinator.ShowMessageAsync(this,
				LanguageTranslation.Translations.Instance.Translate("lblValidationError"),
				string.Join(Environment.NewLine, errors));
			return false;
		}

		return true;
	}
	private async Task SignUpAsync()
	{
		var loadingDialog = await _dialogCoordinator.ShowProgressAsync(this, LanguageTranslation.Translations.Instance.Translate("lblCreatingAccount"),
			LanguageTranslation.Translations.Instance.Translate("msgCreatingAccount"));
		loadingDialog.SetIndeterminate();

		try
		{
			if (!ValidateInput())
			{
				await loadingDialog.CloseAsync();
				// Error message already displayed by ValidateInput()
				return;
			}

			var existingUser = await _userService.GetUserByEmailAsync(Email.Trim().ToLower());
			if (existingUser != null)
			{
				await loadingDialog.CloseAsync();
				await _dialogCoordinator.ShowMessageAsync(this, LanguageTranslation.Translations.Instance.Translate("lblRegistrationError"),
					LanguageTranslation.Translations.Instance.Translate("msgEmailExists"));
				return;
			}

			var newUser = new User
			{
				FirstName = FirstName?.Trim(),
				LastName = LastName?.Trim(),
				Email = Email?.Trim().ToLower(),
				DateOfBirth = Birthday,
				Gender = SelectedGender,
				Password = Password,
				CreatedAt = DateTime.Now,
				IsActive = true,
				Role = UserRole.None
			};

			var createdUser = await _userService.CreateUserAsync(newUser);

			await loadingDialog.CloseAsync();

			if (createdUser != null!)
			{
				await _dialogCoordinator.ShowMessageAsync(this, LanguageTranslation.Translations.Instance.Translate("lblSuccess"),
					LanguageTranslation.Translations.Instance.Translate("msgAccountCreated"));

				var parameters = new DialogParameters
				{
					{ "CreatedUser", createdUser }
				};
				RequestClose.Invoke(parameters, ButtonResult.OK);
			}
			else
			{
				await _dialogCoordinator.ShowMessageAsync(this, LanguageTranslation.Translations.Instance.Translate("lblRegistrationError"),
					LanguageTranslation.Translations.Instance.Translate("msgAccountCreationFailed"));
			}
		}
		catch (Exception ex)
		{
			await loadingDialog.CloseAsync();
			await _dialogCoordinator.ShowMessageAsync(this, LanguageTranslation.Translations.Instance.Translate("lblError"),
													   LanguageTranslation.Translations.Instance.Translate("msgRegistrationGenericError"));
			System.Diagnostics.Debug.WriteLine($"Registration error: {ex}");
		}
	}

	public DelegateCommand OpenSignInDialogCommand { get; }
	private void OpenSignInDialog()
	{
		RequestClose.Invoke();
		_dialogService.ShowDialog("LoginView");
	}

	public bool CanCloseDialog()
	{
		return true;
	}

	public void OnDialogClosed()
	{
		//todo
	}

	public void OnDialogOpened(IDialogParameters parameters)
	{
		//todo
	}

	public DialogCloseListener RequestClose { get; }
}