using Cookbook.Views;

namespace Cookbook.ViewModels;

public class AccountViewModel : BindableBase
{
	private readonly IDialogService _dialogService;

	public AccountViewModel(IDialogService dialogService)
	{
		_dialogService = dialogService;
		OpenMediaFileCommand = new DelegateCommand(OpenMediaFile);
		SignUpCommand = new DelegateCommand(SignUp);
	}

	public DelegateCommand OpenMediaFileCommand { get; }
	private void OpenMediaFile()
	{
		//todo
	}

	public DelegateCommand SignUpCommand { get; }
	private void SignUp()
	{
		_dialogService.ShowDialog("LoginView", null, r =>
		{
			if (r.Result == ButtonResult.OK)
			{
				//todo
			}
			else
			{
				//todo
			}
		});
	}
}