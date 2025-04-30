using Cookbook.Views;

namespace Cookbook.ViewModels
{
    public class CookbooksViewModel : BindableBase
    {
        public CookbooksViewModel()
		{
			CreateCookbookCommand = new DelegateCommand(CreateCookbook);
		}

		public DelegateCommand CreateCookbookCommand { get; }
		private void CreateCookbook()
		{
			NewCookbookView coolCookbooksView = new NewCookbookView();
			NewCookbookViewModel coolCookbooksViewModel = new NewCookbookViewModel();
			coolCookbooksView.DataContext = coolCookbooksViewModel;
			var result = coolCookbooksView.ShowDialog();
			//todo: add logic
		}

	}
}
