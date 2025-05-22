using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Cookbook.Views;
using Microsoft.Win32;

namespace Cookbook.ViewModels;

public class AccountViewModel : BindableBase
{
	private readonly IDialogService _dialogService;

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

	public AccountViewModel(IDialogService dialogService)
	{
		_dialogService = dialogService;
		DeleteAccountCommand = new DelegateCommand(DeleteAccount);
		LogOutCommand = new DelegateCommand(LogOut);
		ChangeAccountCommand = new DelegateCommand(ChangeAccount);
		RemoveProfileImageCommand = new DelegateCommand(RemoveProfileImage);
		OpenMediaFileCommand = new DelegateCommand(OpenMediaFile);
	}

	public DelegateCommand DeleteAccountCommand { get; }
	private void DeleteAccount()
	{

	}

	public DelegateCommand LogOutCommand { get; }
	private void LogOut()
	{

	}

	public DelegateCommand ChangeAccountCommand { get; }
	private void ChangeAccount()
	{

	}

	public DelegateCommand RemoveProfileImageCommand { get; }
	private void RemoveProfileImage()
	{
		ProfileImageSource = null;
		HasProfileImage = false;
	}

	public DelegateCommand OpenMediaFileCommand { get; }
	private void OpenMediaFile()
	{
		var openFileDialog = new OpenFileDialog
		{
			Title = "Select profile image",
			Filter = "Image files|*.jpg;*.jpeg;*.png;*.gif;*.bmp|All files|*.*",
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
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Error loading image: {ex.Message}", "Error",
					MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
	}
}