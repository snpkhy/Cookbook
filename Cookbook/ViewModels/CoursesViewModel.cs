using Cookbook.EventAggregator;
using Cookbook.Models;
using Cookbook.Services;
using MahApps.Metro.Controls.Dialogs;
using System.Windows;
using Cookbook.Views;

namespace Cookbook.ViewModels
{
	public class CoursesViewModel : BindableBase
	{
		private readonly IEventAggregator _eventAggregator;
		private readonly IRecipeService _recipeService;
		private readonly INavigationService _navigationService;
		private readonly IDialogCoordinator _dialogCoordinator;
		private readonly IDialogService _dialogService;

		private List<Recipe> _recipes = new List<Recipe>();
		public List<Recipe> Recipes
		{
			get => _recipes;
			set => SetProperty(ref _recipes, value);
		}

		private Recipe _selectedRecipe;
		public Recipe SelectedRecipe
		{
			get => _selectedRecipe;
			set => SetProperty(ref _selectedRecipe, value);
		}

		private bool _isLoading;
		public bool IsLoading
		{
			get => _isLoading;
			set => SetProperty(ref _isLoading, value);
		}

		private bool _isDeletingRecipe;
		public bool IsDeletingRecipe
		{
			get => _isDeletingRecipe;
			set => SetProperty(ref _isDeletingRecipe, value);
		}

		public CoursesViewModel(
			IEventAggregator eventAggregator,
			IRecipeService recipeService,
			INavigationService navigationService,
			IDialogCoordinator dialogCoordinator)
		{
			_eventAggregator = eventAggregator;
			_recipeService = recipeService;
			_navigationService = navigationService;
			_dialogCoordinator = dialogCoordinator;

			DeleteRecipeCommand = new DelegateCommand<Recipe>(async (recipe) => await OnDeleteRecipe(recipe));
			RecipeSelectedCommand = new DelegateCommand<Recipe>(OnRecipeSelected);
			RefreshCommand = new DelegateCommand(async () => await LoadRecipesAsync());
			AddRecipeCommand = new DelegateCommand(OnAddRecipe);

			_eventAggregator.GetEvent<RecipeAddedEvent>().Subscribe(OnRecipeAdded);

			_ = LoadRecipesAsync();
		}

		public DelegateCommand<Recipe> DeleteRecipeCommand { get; }
		private async Task OnDeleteRecipe(Recipe recipe)
		{
			if (recipe == null) return;

			try
			{
				var result = await _dialogCoordinator.ShowMessageAsync(
					this,
					"Підтвердження видалення",
					$"Ви впевнені, що хочете видалити рецепт \"{recipe.Name}\"?\nЦю дію неможливо скасувати.",
					MessageDialogStyle.AffirmativeAndNegative);

				if (result != MessageDialogResult.Affirmative)
					return;

				IsDeletingRecipe = true;

				var success = await _recipeService.DeleteRecipeAsync(recipe.Id);

				if (success)
				{
					var updatedRecipes = Recipes.Where(r => r.Id != recipe.Id).ToList();
					Recipes = new List<Recipe>(updatedRecipes);

					await _dialogCoordinator.ShowMessageAsync(
						this,
						"Успіх",
						$"Рецепт \"{recipe.Name}\" успішно видалено.");
				}
				else
				{
					await _dialogCoordinator.ShowMessageAsync(
						this,
						"Помилка",
						"Не вдалося видалити рецепт. Спробуйте ще раз.");
				}
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Error deleting recipe: {ex.Message}");

				await _dialogCoordinator.ShowMessageAsync(
					this,
					"Помилка",
					$"Помилка при видаленні рецепта: {ex.Message}");
			}
			finally
			{
				IsDeletingRecipe = false;
			}
		}

		public DelegateCommand<Recipe> RecipeSelectedCommand { get; }
		private void OnRecipeSelected(Recipe recipe)
		{
			if (recipe != null)
			{
				SelectedRecipe = recipe;
				RecipeView recipeView = new RecipeView
				{
					DataContext = new RecipeViewModel(recipe, _dialogCoordinator, _recipeService)
				};
				var result = recipeView.ShowDialog();
				//_navigationService.NavigateToRecipeDetailView(recipe.Id);
			}
		}

		public DelegateCommand RefreshCommand { get; }
		private async Task LoadRecipesAsync()
		{
			try
			{
				IsLoading = true;
				var recipes = await _recipeService.GetAllRecipesAsync();

				Recipes.Clear();
				Recipes = new List<Recipe>(recipes);
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Error loading recipes: {ex.Message}");
			}
			finally
			{
				IsLoading = false;
			}
		}

		public DelegateCommand AddRecipeCommand { get; }
		private void OnAddRecipe()
		{
			_navigationService.NavigateToAddRecipeView();
		}

		private void OnRecipeAdded(Recipe recipe)
		{
			Application.Current.Dispatcher.Invoke(() =>
			{
				List<Recipe> temp = new List<Recipe>(Recipes);
				temp.Add(recipe);
				Recipes.Clear();
				Recipes = new List<Recipe>(temp);
			});
		}
	}
}