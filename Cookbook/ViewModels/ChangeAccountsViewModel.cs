using Cookbook.Models;
using Cookbook.Services;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows.Media.Imaging;

namespace Cookbook.ViewModels
{
    public class ChangeAccountsViewModel : BindableBase, IDialogAware
    {
		private readonly IUserService _userService;
		private readonly IDialogService _dialogService;

		private ObservableCollection<UserAccountItem> _accounts;
		public ObservableCollection<UserAccountItem> Accounts
		{
			get => _accounts;
			set => SetProperty(ref _accounts, value);
		}

		private UserAccountItem _selectedAccount;
		public UserAccountItem SelectedAccount
		{
			get => _selectedAccount;
			set => SetProperty(ref _selectedAccount, value);
			
		}

		public ChangeAccountsViewModel(IUserService userService, IDialogService dialogService)
		{
			_userService = userService;
			_dialogService = dialogService;

			Accounts = new ObservableCollection<UserAccountItem>();
			
			LoadedCommand = new DelegateCommand(OnLoaded);
			CreateNewAccountCommand = new DelegateCommand(CreateNewAccount);
			SelectAccountCommand = new DelegateCommand<UserAccountItem>(SelectAccount);
		}

		public DelegateCommand<UserAccountItem> SelectAccountCommand { get; }
		private void SelectAccount(UserAccountItem accountItem)
		{
			if (accountItem?.User != null)
			{
				
				_dialogService.ShowDialog("LoginView", result =>
				{
					if (result.Result == ButtonResult.OK)
					{
						SelectedAccount = accountItem;

						var parameters = new DialogParameters
						{
							{ "SelectedUser", accountItem.User }
						};

						RequestClose.Invoke(parameters, ButtonResult.OK);

						//todo
					}
					else
					{
						//todo: add dialogCoordinator
					}
				});
			}
		}

		public DelegateCommand CreateNewAccountCommand { get; }
		private void CreateNewAccount()
		{
			var parameters = new DialogParameters();

			_dialogService.ShowDialog("RegistrationView", parameters, (result) =>
			{
				if (result.Result == ButtonResult.OK)
				{
					_ = LoadAccounts();
				}
			});

		}

		public DelegateCommand LoadedCommand { get; }
		private async void OnLoaded()
		{
			await LoadAccounts();
		}
		private async Task LoadAccounts()
		{
			try
			{
				var users = await _userService.GetAllUsersAsync();
				Accounts.Clear();

				foreach (var user in users)
				{
					var accountItem = new UserAccountItem
					{
						User = user,
						DisplayName = GetDisplayName(user),
						AvatarSource = GetAvatarSource(user.Photo)
					};

					Accounts.Add(accountItem);
				}
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Error loading accounts: {ex.Message}");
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

		private BitmapImage GetAvatarSource(string photoPath)
		{
			try
			{
				if (!string.IsNullOrEmpty(photoPath) && File.Exists(photoPath))
				{
					var bitmap = new BitmapImage();
					bitmap.BeginInit();
					bitmap.UriSource = new Uri(photoPath, UriKind.Absolute);
					bitmap.CacheOption = BitmapCacheOption.OnLoad;
					bitmap.EndInit();
					bitmap.Freeze();
					return bitmap;
				}
				else
				{
					var defaultBitmap = new BitmapImage();
					defaultBitmap.BeginInit();
					defaultBitmap.UriSource = new Uri("pack://application:,,,/Resources/default-avatar.png");
					defaultBitmap.CacheOption = BitmapCacheOption.OnLoad;
					defaultBitmap.EndInit();
					defaultBitmap.Freeze();
					return defaultBitmap;
				}
			}
			catch
			{
				var defaultBitmap = new BitmapImage();
				defaultBitmap.BeginInit();
				defaultBitmap.UriSource = new Uri("pack://application:,,,/Resources/default-avatar.png");
				defaultBitmap.CacheOption = BitmapCacheOption.OnLoad;
				defaultBitmap.EndInit();
				defaultBitmap.Freeze();
				return defaultBitmap;
			}
		}


		public bool CanCloseDialog()
		{
			return true;
		}

		public void OnDialogClosed()
		{

		}

		public void OnDialogOpened(IDialogParameters parameters)
		{

		}

		public DialogCloseListener RequestClose { get; }
    }
}
