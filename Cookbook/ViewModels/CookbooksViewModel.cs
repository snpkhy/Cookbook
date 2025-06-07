using Cookbook.Dao;
using Cookbook.Services;
using Cookbook.Views;
using MahApps.Metro.Controls.Dialogs;

namespace Cookbook.ViewModels
{
    public class CookbooksViewModel : BindableBase
    {
		private readonly IUserService _userService;
		private readonly IPdfService _pdfService;
		private readonly IRecipeService _recipeService;
		private readonly IUserDao _userDao;
		private readonly IDialogCoordinator _dialogCoordinator;

		public CookbooksViewModel(IPdfService pdfService, IUserService userService, IRecipeService recipeService, IUserDao userDao, IDialogCoordinator dialogCoordinator)
		{
			CreateCookbookCommand = new DelegateCommand(CreateCookbook);
			_pdfService = pdfService;
			_userService = userService;
			_recipeService = recipeService;
			_userDao = userDao;
			_dialogCoordinator = dialogCoordinator;
		}

		public DelegateCommand CreateCookbookCommand { get; }
		private void CreateCookbook()
		{
			NewCookbookView coolCookbooksView = new NewCookbookView();
			NewCookbookViewModel coolCookbooksViewModel = new NewCookbookViewModel(_userService, _pdfService, _recipeService, _userDao, _dialogCoordinator);
			coolCookbooksView.DataContext = coolCookbooksViewModel;
			var result = coolCookbooksView.ShowDialog();
		}

	}
}
