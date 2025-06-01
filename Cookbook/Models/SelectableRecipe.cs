namespace Cookbook.Models
{
    public class SelectableRecipe(Recipe recipe) : BindableBase
    {
		public Recipe Recipe { get; } = recipe;

		private bool _isSelected;
		public bool IsSelected
		{
			get => _isSelected;
			set => SetProperty(ref _isSelected, value);
		}

		public string Name => Recipe?.Name ?? "Без назви";

		public string Categories => Recipe?.RecipeCategories != null && Recipe.RecipeCategories.Any()
			? string.Join(", ", Recipe.RecipeCategories.Where(rc => rc.Category != null).Select(rc => rc.Category!.Name))
			: "Без категорії";

		public string PrepTime => Recipe?.PrepTime ?? "Не вказано";
		public string CookTime => Recipe?.CookTime ?? "Не вказано";
		public string TotalTime => Recipe?.TotalTime ?? "Не вказано";
		public string Difficulty => Recipe?.Difficulty?.ToString() ?? "Не вказано";
		public string Course => Recipe?.Course.ToString() ?? "Не вказано";
		public int? Servings => Recipe?.Servings;
		public int? Rating => Recipe?.Rating;
		public bool HasPhoto => Recipe?.Photo != null || (Recipe?.Photos != null && Recipe.Photos.Any());
		public bool HasNutritionInfo => Recipe?.NutritionInfo != null;
		public int IngredientsCount => Recipe?.RecipeIngredients?.Count ?? 0;
		public int InstructionsCount => Recipe?.InstructionSteps?.Count ?? 0;
	}
}
