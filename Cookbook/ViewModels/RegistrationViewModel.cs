using Cookbook.Models;
using Cookbook.Models.Enums;
using Cookbook.Services;
using MahApps.Metro.Controls.Dialogs;
using System.Text.RegularExpressions;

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
		//       !string.IsNullOrWhiteSpace(LastName) &&
		//       !string.IsNullOrWhiteSpace(Email) &&
		//       !string.IsNullOrWhiteSpace(Password) &&
		//       IsValidEmail(Email) && 
		//       Password.Length > 6;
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
			errors.Add("First name is required");
		else if (FirstName.Trim().Length < 2)
			errors.Add("First name must be at least 2 characters");

		if (string.IsNullOrWhiteSpace(LastName))
			errors.Add("Last name is required");
		else if (LastName.Trim().Length < 2)
			errors.Add("Last name must be at least 2 characters");

		if (string.IsNullOrWhiteSpace(Email))
			errors.Add("Email is required");
		else if (!IsValidEmail(Email))
			errors.Add("Please enter a valid email address");

		if (string.IsNullOrWhiteSpace(Password))
			errors.Add("Password is required");
		else if (Password.Length < 6)
			errors.Add("Password must be at least 6 characters");

		if (Birthday > DateTime.Now.AddYears(-13))
			errors.Add("You must be at least 13 years old");

		if (Birthday < DateTime.Now.AddYears(-120))
			errors.Add("Please enter a valid birth date");

		if (errors.Any())
		{
			return false;
		}

		return true;
	}
	private async Task SignUpAsync()
	{
		var loadingDialog = await _dialogCoordinator.ShowProgressAsync(this, "Creating Account",
			"Please wait while we create your account...");
		loadingDialog.SetIndeterminate();

		try
		{
			if (!ValidateInput())
			{
				await loadingDialog.CloseAsync();
				await _dialogCoordinator.ShowMessageAsync(this, "Validation Error",
					"Please check your input and try again.");
				return;
			}

			var existingUser = await _userService.GetUserByEmailAsync(Email.Trim().ToLower());
			if (existingUser != null)
			{
				await loadingDialog.CloseAsync();
				await _dialogCoordinator.ShowMessageAsync(this, "Registration Error",
					"A user with this email already exists.");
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
				await _dialogCoordinator.ShowMessageAsync(this, "Success",
					"Account created successfully! Welcome to Cookbook!");

				var parameters = new DialogParameters
				{
					{ "CreatedUser", createdUser }
				};
				RequestClose.Invoke(parameters, ButtonResult.OK);
			}
			else
			{
				await _dialogCoordinator.ShowMessageAsync(this, "Registration Error",
					"Failed to create user account. Please try again.");
			}
		}
		catch (Exception ex)
		{
			await loadingDialog.CloseAsync();
			await _dialogCoordinator.ShowMessageAsync(this, "Error", $"Registration error: {ex.Message}");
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