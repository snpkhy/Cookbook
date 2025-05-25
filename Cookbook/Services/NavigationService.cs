namespace Cookbook.Services
{
	public class NavigationService : INavigationService
	{
		private readonly IRegionManager _regionManager;

		public NavigationService(IRegionManager regionManager)
		{
			_regionManager = regionManager;
		}

		public void NavigateToCoursesView()
		{
			_regionManager.RequestNavigate("ContentRegion", "HomeView");
		}
		public void NavigateToAddRecipeView()
		{
			_regionManager.RequestNavigate("ContentRegion", "AddRecipeView");
		}
		public void NavigateToRecipeDetailView(Guid recipeId)
		{
			var parameters = new NavigationParameters();
			parameters.Add("RecipeId", recipeId);
			_regionManager.RequestNavigate("ContentRegion", "RecipeView", parameters);
		}
		public void GoBack()
		{
			_regionManager.Regions["ContentRegion"].NavigationService.Journal.GoBack();
		}
	}
}
