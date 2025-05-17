using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Prism.Navigation.Regions.Behaviors;

namespace Cookbook.ViewModels
{
    public class RegistrationViewModel : BindableBase, IDialogAware
    {
		private readonly IDialogService _dialogService;

		public RegistrationViewModel(IDialogService dialogService)
	    {
			_dialogService = dialogService;
			SignUpCommand = new DelegateCommand(SignUp);
			OpenSignInDialogCommand = new DelegateCommand(OpenSignInDialog);
		}

		public DelegateCommand SignUpCommand { get; set; }
		private void SignUp()
		{
			//todo
		}

		public DelegateCommand OpenSignInDialogCommand { get; }
		private void OpenSignInDialog()
		{
			RequestClose.Invoke();
			_dialogService.ShowDialog("LoginView");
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
