using Cookbook.Models;
using Cookbook.Services;
using MahApps.Metro.Controls.Dialogs;
using MahApps.Metro.IconPacks;
using LanguageTranslation; // Add this using directive for Translations

namespace Cookbook.ViewModels
{
	public class RecipeViewModel : BindableBase, IDialogAware
	{
		private Recipe _recipe;
		private Recipe _originalRecipe;
		private bool _isEditMode;
		private readonly IDialogCoordinator _dialogCoordinator;
		private readonly IRecipeService _recipeService;

		public RecipeViewModel(Recipe recipe, IDialogCoordinator dialogCoordinator, IRecipeService recipeService)
		{
			_recipeService = recipeService;
			_recipe = recipe;
			_dialogCoordinator = dialogCoordinator;

			_originalRecipe = CreateRecipeCopy(recipe);

			InitializeCommands();
		}

		#region Properties

		public Recipe Recipe
		{
			get => _recipe;
			set => SetProperty(ref _recipe, value);
		}

		public bool IsEditMode
		{
			get => _isEditMode;
			set
			{
				if (SetProperty(ref _isEditMode, value))
				{
					RaisePropertyChanged(nameof(EditButtonTooltip));
					RaisePropertyChanged(nameof(EditButtonIcon));
				}
			}
		}

		public string EditButtonTooltip => IsEditMode ? Translations.Instance.Translate("lblCancel") : Translations.Instance.Translate("lblEdit");

		public PackIconMaterialKind EditButtonIcon => IsEditMode ? PackIconMaterialKind.Close : PackIconMaterialKind.Pencil;

		#endregion

		#region Commands

		public DelegateCommand? ToggleEditModeCommand { get; private set; }
		public DelegateCommand? SaveRecipeCommand { get; private set; }
		public DelegateCommand? DeleteRecipeCommand { get; private set; }

		private void InitializeCommands()
		{
			ToggleEditModeCommand = new DelegateCommand(ExecuteToggleEditMode);
			SaveRecipeCommand = new DelegateCommand(async () => await ExecuteSaveRecipeAsync());
			DeleteRecipeCommand = new DelegateCommand(async () => await ExecuteDeleteRecipeAsync());
		}

		#endregion

		#region Command Implementations

		private void ExecuteToggleEditMode()
		{
			if (IsEditMode)
			{
				RestoreOriginalRecipe();
			}

			IsEditMode = !IsEditMode;
		}

		private async Task ExecuteSaveRecipeAsync()
		{
			try
			{
				if (string.IsNullOrWhiteSpace(Recipe.Name))
				{
					await _dialogCoordinator.ShowMessageAsync(this, Translations.Instance.Translate("lblError"),
						Translations.Instance.Translate("msgRecipeNameEmpty"));
					return;
				}

				// Using `decimal.Parse` is safer than `int.Parse` for `Servings` if it might contain non-integer values
				// Also, check for null before parsing
				if (Recipe.Servings <= 0)
				{
					await _dialogCoordinator.ShowMessageAsync(this, Translations.Instance.Translate("lblError"),
						Translations.Instance.Translate("msgServingsPositive"));
					return;
				}

				if (string.IsNullOrWhiteSpace(Recipe.TotalTime) || !int.TryParse(Recipe.TotalTime, out int totalTimeParsed) || totalTimeParsed <= 0)
				{
					await _dialogCoordinator.ShowMessageAsync(this, Translations.Instance.Translate("lblError"),
						Translations.Instance.Translate("msgCookingTimePositive"));
					return;
				}

				var result = await _dialogCoordinator.ShowMessageAsync(this,
					Translations.Instance.Translate("lblConfirmation"),
					Translations.Instance.Translate("msgSaveRecipeConfirmation"),
					MessageDialogStyle.AffirmativeAndNegative);

				if (result == MessageDialogResult.Affirmative)
				{
					await _recipeService.UpdateRecipeAsync(Recipe);

					_originalRecipe = CreateRecipeCopy(Recipe);

					IsEditMode = false;

					await _dialogCoordinator.ShowMessageAsync(this, Translations.Instance.Translate("lblSuccess"),
						Translations.Instance.Translate("msgRecipeSavedSuccess"));
				}
			}
			catch (Exception ex)
			{
				await _dialogCoordinator.ShowMessageAsync(this, Translations.Instance.Translate("lblError"),
					string.Format(Translations.Instance.Translate("msgSaveRecipeError"), ex.Message));
			}
		}

		private async Task ExecuteDeleteRecipeAsync()
		{
			try
			{
				var result = await _dialogCoordinator.ShowMessageAsync(this,
					Translations.Instance.Translate("lblDeleteConfirmation"),
					string.Format(Translations.Instance.Translate("msgDeleteRecipeConfirmation"), Recipe.Name),
					MessageDialogStyle.AffirmativeAndNegative);

				if (result == MessageDialogResult.Affirmative)
				{
					await _recipeService.DeleteRecipeAsync(Recipe.Id);

					await _dialogCoordinator.ShowMessageAsync(this, Translations.Instance.Translate("lblSuccess"),
						Translations.Instance.Translate("msgRecipeDeletedSuccess"));
				}

				//RequestClose.Invoke(); //todo: closing
			}
			catch (Exception ex)
			{
				await _dialogCoordinator.ShowMessageAsync(this, Translations.Instance.Translate("lblError"),
					string.Format(Translations.Instance.Translate("msgDeleteRecipeError"), ex.Message));
			}
		}

		#endregion

		#region Helper Methods

		private void RestoreOriginalRecipe()
		{
			Recipe.Name = _originalRecipe.Name;
			Recipe.Summary = _originalRecipe.Summary;
			Recipe.Description = _originalRecipe.Description;
			Recipe.Notes = _originalRecipe.Notes;
			Recipe.Source = _originalRecipe.Source;
			Recipe.TotalTime = _originalRecipe.TotalTime;
			Recipe.Servings = _originalRecipe.Servings;
			Recipe.Difficulty = _originalRecipe.Difficulty;
			Recipe.Rating = _originalRecipe.Rating;

			var recipeIngredientsList = Recipe.RecipeIngredients?.ToList();
			var originalIngredientsList = _originalRecipe.RecipeIngredients?.ToList();

			if (recipeIngredientsList != null && originalIngredientsList != null)
			{
				for (int i = 0; i < recipeIngredientsList.Count && i < originalIngredientsList.Count; i++)
				{
					recipeIngredientsList[i].Quantity = originalIngredientsList[i].Quantity;
				}
			}

			var instructionStepsList = Recipe.InstructionSteps?.ToList();
			var originalStepsList = _originalRecipe.InstructionSteps?.ToList();

			if (instructionStepsList != null && originalStepsList != null)
			{
				for (int i = 0; i < instructionStepsList.Count && i < originalStepsList.Count; i++)
				{
					instructionStepsList[i].Description = originalStepsList[i].Description;
				}
			}
		}

		private Recipe CreateRecipeCopy(Recipe original)
		{
			return new Recipe
			{
				Id = original.Id,
				Name = original.Name,
				Summary = original.Summary,
				Description = original.Description,
				Notes = original.Notes,
				Source = original.Source,
				TotalTime = original.TotalTime,
				Servings = original.Servings,
				Difficulty = original.Difficulty,
				Rating = original.Rating,
				RecipeIngredients = original.RecipeIngredients?.Select(ri => new RecipeIngredient
				{
					RecipeId = ri.RecipeId,
					IngredientId = ri.IngredientId,
					Quantity = ri.Quantity,
					Unit = ri.Unit,
					Ingredient = ri.Ingredient
				}).ToList()!,
				InstructionSteps = original.InstructionSteps?.Select(step => new InstructionStep
				{
					Id = step.Id,
					RecipeId = step.RecipeId,
					StepNumber = step.StepNumber,
					Description = step.Description
				}).ToList()!,
				RecipeCategories = original.RecipeCategories,
				Photos = original.Photos,
				Photo = original.Photo,
				NutritionInfo = original.NutritionInfo
			};
		}

		#endregion

		public bool CanCloseDialog()
		{
			return true;
		}

		public void OnDialogClosed()
		{

		}

		public void OnDialogOpened(IDialogParameters parameters)
		{

		}

		public DialogCloseListener RequestClose { get; }
	}
}