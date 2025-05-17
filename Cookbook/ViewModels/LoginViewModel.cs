using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cookbook.ViewModels
{
    public class LoginViewModel : BindableBase, IDialogAware
	{
		private readonly IDialogService _dialogService;

		public LoginViewModel(IDialogService dialogService)
		{
			_dialogService = dialogService;
			OpenSignUpDialogCommand = new DelegateCommand(OpenSignUpDialog);
			LoginCommand = new DelegateCommand(Login);
		}

		public DelegateCommand OpenSignUpDialogCommand { get; }
		private void OpenSignUpDialog()
		{
			RequestClose.Invoke();
			_dialogService.ShowDialog("RegistrationView");
		}

		public DelegateCommand LoginCommand { get; }
		private void Login()
		{

		}

		public bool CanCloseDialog()
		{
			//todo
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
}
