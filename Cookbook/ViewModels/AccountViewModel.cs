using Cookbook.Helpers;
using Cookbook.Models;
using Cookbook.Models.Enums;
using Cookbook.Services;
using MahApps.Metro.Controls.Dialogs;
using Microsoft.Win32;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Cookbook.Dao;

namespace Cookbook.ViewModels;

public class AccountViewModel : BindableBase
{
	private readonly IDialogService _dialogService;
	private readonly IUserService _userService;
	private readonly IDialogCoordinator _dialogCoordinator;
	private readonly IUserDao _userDao;

	private User _currentUser;
	private string _originalImagePath;

	private bool _hasProfileImage;
	public bool HasProfileImage
	{
		get => _hasProfileImage;
		set => SetProperty(ref _hasProfileImage, value);
	}

	private ImageSource? _profileImageSource;
	public ImageSource? ProfileImageSource
	{
		get => _profileImageSource;
		set => SetProperty(ref _profileImageSource, value);
	}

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

	private string _bio;
	public string Bio
	{
		get => _bio;
		set => SetProperty(ref _bio, value);
	}

	public AccountViewModel(IDialogService dialogService, IUserService userService, IDialogCoordinator dialogCoordinator, IUserDao userDao)
	{
		_dialogService = dialogService;
		_userService = userService;
		_dialogCoordinator = dialogCoordinator;
		_userDao = userDao;

		var currentUserId = _userDao.GetCurrentUserId();
		if (currentUserId != Guid.Empty) _currentUser = _userService.GetUserByIdAsync(currentUserId).Result!;
	    
		if (_currentUser != null) LoadUser(_currentUser);

		DeleteAccountCommand = new DelegateCommand(DeleteAccount, CanDeleteAccount);
		LogOutCommand = new DelegateCommand(LogOut);
		ChangeAccountCommand = new DelegateCommand(ChangeAccount);
		RemoveProfileImageCommand = new DelegateCommand(RemoveProfileImage);
		OpenMediaFileCommand = new DelegateCommand(OpenMediaFile);
		ChangeGenderCommand = new DelegateCommand<object>(ChangeGender);
	}

	public DelegateCommand<object> ChangeGenderCommand { get; }
	private void ChangeGender(object parameter)
	{
		if (parameter is Gender selectedGender) SelectedGender = selectedGender;
	}

	public DelegateCommand DeleteAccountCommand { get; }
	private bool CanDeleteAccount()
	{
		return true;
	}
	private async void DeleteAccount()
	{
		var result = await _dialogCoordinator.ShowMessageAsync(this,
			"Видалення облікового запису",
			"Ви впевнені, що хочете видалити свій обліковий запис? Цю дію не можна скасувати.",
			MessageDialogStyle.AffirmativeAndNegative,
			new MetroDialogSettings { AffirmativeButtonText = "Так", NegativeButtonText = "Ні" });

		if (result == MessageDialogResult.Affirmative)
		{
			try
			{
				if (_currentUser != null)
				{
					var deleted = await _userService.DeleteUserAsync(_currentUser.Id);
					if (deleted)
					{
						await _dialogCoordinator.ShowMessageAsync(this,
							"Успіх",
							"Обліковий запис успішно видалено.");

						LogOut();
					}
					else
					{
						await _dialogCoordinator.ShowMessageAsync(this,
							"Помилка",
							"Не вдалося видалити обліковий запис.");
					}
				}
			}
			catch (Exception ex)
			{
				await _dialogCoordinator.ShowMessageAsync(this,
					"Помилка",
					$"Помилка під час видалення облікового запису: {ex.Message}");
			}
		}
	}

	public DelegateCommand LogOutCommand { get; }
	private async void LogOut()
	{
		ClearUserData();

		await _dialogCoordinator.ShowMessageAsync(this,
			"Вихід",
			"Ви успішно вийшли з облікового запису.");
	}
	private void LoadProfileImage(string photoPath)
	{
		try
		{
			if (!string.IsNullOrEmpty(photoPath) && File.Exists(photoPath))
			{
				LoadImageFromPath(photoPath);
				HasProfileImage = true;
			}
			else
			{
				ProfileImageSource = null;
				HasProfileImage = false;
			}
		}
		catch
		{
			ProfileImageSource = null;
			HasProfileImage = false;
		}
	}

	private void LoadImageFromPath(string imagePath)
	{
		var bitmap = new BitmapImage();
		bitmap.BeginInit();
		bitmap.UriSource = new Uri(imagePath, UriKind.Absolute);
		bitmap.CacheOption = BitmapCacheOption.OnLoad;
		bitmap.EndInit();
		bitmap.Freeze();

		ProfileImageSource = bitmap;
		HasProfileImage = true;
	}

	private void ClearUserData()
	{
		_currentUser = null;
		FirstName = string.Empty;
		LastName = string.Empty;
		Email = string.Empty;
		Password = string.Empty;
		Bio = string.Empty;
		Birthday = DateTime.Now.AddYears(-18);
		SelectedGender = Gender.Male;
		ProfileImageSource = null;
		HasProfileImage = false;
		_originalImagePath = null;
	}

	public DelegateCommand ChangeAccountCommand { get; }
	private void ChangeAccount()
	{
		_dialogService.ShowDialog("ChangeAccountsView", null, (result) =>
		{
			if (result.Result == ButtonResult.OK)
			{
				var selectedUser = result.Parameters.GetValue<User>("SelectedUser");
				if (selectedUser != null)
				{
					LoadUser(selectedUser);
				}
			}
		});
	}

	private void LoadUser(User user)
	{
		if (user == null) return;

		_currentUser = user;

		FirstName = user.FirstName ?? string.Empty;
		LastName = user.LastName ?? string.Empty;
		Email = user.Email ?? string.Empty;
		Birthday = user.DateOfBirth;
		SelectedGender = user.Gender;

		try
		{

			var currPassword = user.Password;
			var decryptedPassword = Cryptography.Decrypt(currPassword);


			//Password = !string.IsNullOrEmpty(user.Password) ?
			//	Cryptography.Decrypt(user.Password) : string.Empty;
		}
		catch
		{
			Password = string.Empty;
		}

		LoadProfileImage(user.Photo);
	}

	public DelegateCommand RemoveProfileImageCommand { get; }
	private void RemoveProfileImage()
	{
		ProfileImageSource = null;
		HasProfileImage = false;
	}

	public DelegateCommand OpenMediaFileCommand { get; }
	private async void OpenMediaFile()
	{
		var openFileDialog = new OpenFileDialog
		{
			Title = "Виберіть зображення профілю",
			Filter = "Файли зображень|*.jpg;*.jpeg;*.png;*.gif;*.bmp|Усі файли|*.*",
			InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures)
		};

		if (openFileDialog.ShowDialog() == true)
		{
			try
			{
				var bitmap = new BitmapImage();
				bitmap.BeginInit();
				bitmap.UriSource = new Uri(openFileDialog.FileName);
				bitmap.CacheOption = BitmapCacheOption.OnLoad;
				bitmap.EndInit();

				ProfileImageSource = bitmap;
				HasProfileImage = true;

				//todo
			
				_currentUser.Photo = openFileDialog.FileName;
				await _userService.UpdateUserAsync(_currentUser);

			}
			catch (Exception ex)
			{
				await _dialogCoordinator.ShowMessageAsync(this,
					"Помилка",
					$"Помилка завантаження зображення: {ex.Message}");
			}
		}
	}
}