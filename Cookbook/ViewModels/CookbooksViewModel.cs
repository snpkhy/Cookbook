using Cookbook.Dao;
using Cookbook.Services;
using Cookbook.Views;

namespace Cookbook.ViewModels
{
    public class CookbooksViewModel : BindableBase
    {
		private readonly IUserService _userService;
		private readonly IPdfService _pdfService;
		private readonly IRecipeService _recipeService;
		private readonly IUserDao _userDao;

		public CookbooksViewModel(IPdfService pdfService, IUserService userService, IRecipeService recipeService, IUserDao userDao)
		{
			CreateCookbookCommand = new DelegateCommand(CreateCookbook);
			_pdfService = pdfService;
			_userService = userService;
			_recipeService = recipeService;
			_userDao = userDao;
		}

		public DelegateCommand CreateCookbookCommand { get; }
		private void CreateCookbook()
		{
			NewCookbookView coolCookbooksView = new NewCookbookView();
			NewCookbookViewModel coolCookbooksViewModel = new NewCookbookViewModel(_userService, _pdfService, _recipeService, _userDao);
			coolCookbooksView.DataContext = coolCookbooksViewModel;
			var result = coolCookbooksView.ShowDialog();
		}

	}
}
