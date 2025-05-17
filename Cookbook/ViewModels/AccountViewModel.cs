using Cookbook.Views;

namespace Cookbook.ViewModels;

public class AccountViewModel : BindableBase
{
	private readonly IDialogService _dialogService;

	public AccountViewModel(IDialogService dialogService)
	{
		_dialogService = dialogService;
		SignUpCommand = new DelegateCommand(SignUp);
	}

	public DelegateCommand SignUpCommand { get; set; }
	private void SignUp()
	{
		_dialogService.ShowDialog("LoginView", null, r =>
		{
			if (r.Result == ButtonResult.OK)
			{
				// Handle successful registration
			}
			else
			{

			}
		});






		//RegistrationView registrationView = new RegistrationView();
		//RegistrationViewModel registrationViewModel = new RegistrationViewModel();
		//registrationView.DataContext = registrationViewModel;
		//var result = registrationView.ShowDialog();
	}
}