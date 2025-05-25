using Cookbook.Models;
using Cookbook.Models.Enums;
using Cookbook.Services;
using System.Globalization;
using System.Text.RegularExpressions;
using Cookbook.EventAggregator;

namespace Cookbook.ViewModels;

public class AddRecipeViewModel : BindableBase
{
	private readonly IEventAggregator _eventAggregator;
	private readonly IRecipeService _recipeService;
	private readonly INavigationService _navigationService;

	private string? _saturatedFat;
	public string? SaturatedFat
	{
		get => _saturatedFat;
		set => SetProperty(ref _saturatedFat, value);
	}

	private string? _totalFat;
	public string? TotalFat
	{
		get => _totalFat;
		set => SetProperty(ref _totalFat, value);
	}

	private string? _calories;
	public string? Calories
	{
		get => _calories;
		set => SetProperty(ref _calories, value);
	}

	private string? _amountPerServing;
	public string? AmountPerServing
	{
		get => _amountPerServing;
		set => SetProperty(ref _amountPerServing, value);
	}

	private string? _notes;
	public string? Notes
	{
		get => _notes;
		set => SetProperty(ref _notes, value);
	}

	private string? _directions;
	public string? Directions
	{
		get => _directions;
		set => SetProperty(ref _directions, value);
	}

	private string? _ingredients;
	public string? Ingredients
	{
		get => _ingredients;
		set => SetProperty(ref _ingredients, value);
	}

	private DateTime _cookingTime;
	public DateTime CookingTime
	{
		get => _cookingTime;
		set => SetProperty(ref _cookingTime, value);
	}

	private DateTime _preparationTime;
	public DateTime PreparationTime
	{
		get => _preparationTime;
		set => SetProperty(ref _preparationTime, value);
	}

	private string? _servingSize;
	public string? ServingSize
	{
		get => _servingSize;
		set => SetProperty(ref _servingSize, value);
	}

	private string? _source;
	public string? Source
	{
		get => _source;
		set => SetProperty(ref _source, value);
	}


	private string? _title;
	public string? Title
	{
		get => _title;
		set => SetProperty(ref _title, value);
	}

	private Courses _selectedCourse;
	public Courses SelectedCourse
	{
		get => _selectedCourse;
		set => SetProperty(ref _selectedCourse, value);
	}

	private string? _cholesterol;
	public string? Cholesterol
	{
		get => _cholesterol;
		set => SetProperty(ref _cholesterol, value);
	}

	private string? _sodium;
	public string? Sodium
	{
		get => _sodium;
		set => SetProperty(ref _sodium, value);
	}

	private string? _totalCarbs;
	public string? TotalCarbs
	{
		get => _totalCarbs;
		set => SetProperty(ref _totalCarbs, value);
	}

	private string? _dietaryFiber;
	public string? DietaryFiber
	{
		get => _dietaryFiber;
		set => SetProperty(ref _dietaryFiber, value);
	}

	private string? _sugars;
	public string? Sugars
	{
		get => _sugars;
		set => SetProperty(ref _sugars, value);
	}

	private string? _protein;
	public string? Protein
	{
		get => _protein;
		set => SetProperty(ref _protein, value);
	}

	public AddRecipeViewModel(IEventAggregator eventAggregator, IRecipeService recipeService, INavigationService navigationService)
	{
		_eventAggregator = eventAggregator;
		_recipeService = recipeService;
		_navigationService = navigationService;

		InitializeDefaults();

		CancelCommand = new DelegateCommand(Cancel);
		SaveCommand   = new DelegateCommand(Save);
	}


	public DelegateCommand CancelCommand { get; }
	private void Cancel()
	{
		ClearAllFields();
	}

	public DelegateCommand SaveCommand { get; }
	private async void Save()
	{
		try
		{
			var recipe = await CreateRecipeAsync();

			await _recipeService.AddRecipeAsync(recipe);

			_eventAggregator.GetEvent<RecipeAddedEvent>().Publish(recipe);

			_navigationService.NavigateToCoursesView();

			ClearAllFields();
		}
		catch (Exception ex)
		{
			System.Diagnostics.Debug.WriteLine($"Error saving recipe: {ex.Message}");
		}
	}
	private async Task<Recipe> CreateRecipeAsync()
	{
		var recipe = new Recipe
		{
			Name = Title?.Trim() ?? string.Empty,
			Course = SelectedCourse,
			Source = Source?.Trim(),
			Notes = Notes?.Trim(),
			Description = Directions?.Trim(),
			PrepTime = FormatTime(PreparationTime),
			CookTime = FormatTime(CookingTime),
			CreatedByUserId = GetCurrentUserId() //todo: Потрібно реалізувати отримання ID поточного користувача
		};

		recipe.TotalTime = CalculateTotalTime(PreparationTime, CookingTime);

		if (int.TryParse(ServingSize, out int servings))
		{
			recipe.Servings = servings;
		}

		if (!string.IsNullOrWhiteSpace(Ingredients))
		{
			recipe.RecipeIngredients = await ParseIngredientsAsync(recipe.Id, Ingredients);
		}

		if (!string.IsNullOrWhiteSpace(Directions))
		{
			recipe.InstructionSteps = ParseInstructions(recipe.Id, Directions);
		}

		recipe.NutritionInfo = CreateNutritionInfo(recipe.Id);

		return recipe;
	}

	private string FormatTime(DateTime time)
	{
		if (time.Hour == 0 && time.Minute == 0)
			return null;

		return $"{time.Hour:D2}:{time.Minute:D2}";
	}

	private string CalculateTotalTime(DateTime prepTime, DateTime cookTime)
	{
		var totalMinutes = (prepTime.Hour * 60 + prepTime.Minute) + (cookTime.Hour * 60 + cookTime.Minute);
		var hours = totalMinutes / 60;
		var minutes = totalMinutes % 60;

		if (hours == 0 && minutes == 0)
			return null;

		return $"{hours:D2}:{minutes:D2}";
	}

	private async Task<List<RecipeIngredient>> ParseIngredientsAsync(Guid recipeId, string ingredientsText)
	{
		var recipeIngredients = new List<RecipeIngredient>();
		var lines = ingredientsText.Split('\n', StringSplitOptions.RemoveEmptyEntries);

		for (int i = 0; i < lines.Length; i++)
		{
			var line = lines[i].Trim();
			if (string.IsNullOrWhiteSpace(line))
				continue;

			var ingredient = await ParseIngredientLineAsync(line);
			if (ingredient != null)
			{
				var recipeIngredient = new RecipeIngredient
				{
					RecipeId = recipeId,
					IngredientId = ingredient.Id,
					Ingredient = ingredient,
					Quantity = 1,
					Order = i + 1,
					Notes = line
				};

				recipeIngredients.Add(recipeIngredient);
			}
		}

		return recipeIngredients;
	}

	private async Task<Ingredient> ParseIngredientLineAsync(string line)
	{
		var ingredientName = Regex.Replace(line, @"^\d+[\.\d]*\s*\w*\s*", "").Trim();

		if (string.IsNullOrWhiteSpace(ingredientName))
			ingredientName = line.Trim();

		return await _recipeService.GetOrCreateIngredientAsync(ingredientName);
	}

	private List<InstructionStep> ParseInstructions(Guid recipeId, string instructionsText)
	{
		var steps = new List<InstructionStep>();
		var lines = instructionsText.Split('\n', StringSplitOptions.RemoveEmptyEntries);

		for (int i = 0; i < lines.Length; i++)
		{
			var line = lines[i].Trim();
			if (string.IsNullOrWhiteSpace(line))
				continue;

			var step = new InstructionStep
			{
				RecipeId = recipeId,
				StepNumber = i + 1,
				Description = line
			};

			steps.Add(step);
		}

		return steps;
	}

	private NutritionInfo CreateNutritionInfo(Guid recipeId)
	{
		var nutritionInfo = new NutritionInfo
		{
			RecipeId = recipeId,
			ServingSize = ServingSize
		};

		if (int.TryParse(Calories, out int calories))
			nutritionInfo.Calories = calories;

		if (decimal.TryParse(TotalFat, NumberStyles.Float, CultureInfo.InvariantCulture, out decimal totalFat))
			nutritionInfo.TotalFat = totalFat;

		if (decimal.TryParse(SaturatedFat, NumberStyles.Float, CultureInfo.InvariantCulture, out decimal saturatedFat))
			nutritionInfo.SaturatedFat = saturatedFat;

		if (int.TryParse(Cholesterol, out int cholesterol))
			nutritionInfo.Cholesterol = cholesterol;

		if (decimal.TryParse(Sodium, NumberStyles.Float, CultureInfo.InvariantCulture, out decimal sodium))
			nutritionInfo.Sodium = sodium;

		if (decimal.TryParse(TotalCarbs, NumberStyles.Float, CultureInfo.InvariantCulture, out decimal totalCarbs))
			nutritionInfo.TotalCarbohydrate = totalCarbs;

		if (decimal.TryParse(DietaryFiber, NumberStyles.Float, CultureInfo.InvariantCulture, out decimal fiber))
			nutritionInfo.DietaryFiber = fiber;

		if (decimal.TryParse(Sugars, NumberStyles.Float, CultureInfo.InvariantCulture, out decimal sugars))
			nutritionInfo.Sugars = sugars;

		if (decimal.TryParse(Protein, NumberStyles.Float, CultureInfo.InvariantCulture, out decimal protein))
			nutritionInfo.Protein = protein;

		return nutritionInfo;
	}

	private void InitializeDefaults()
	{
		PreparationTime = DateTime.Today.AddHours(0);
		CookingTime = DateTime.Today.AddHours(0);
		SelectedCourse = Courses.MainDish;
	}

	private void ClearAllFields()
	{
		Title = string.Empty;
		Source = string.Empty;
		ServingSize = string.Empty;
		Ingredients = string.Empty;
		Directions = string.Empty;
		Notes = string.Empty;
		Calories = string.Empty;
		TotalFat = string.Empty;
		SaturatedFat = string.Empty;
		Cholesterol = string.Empty;
		Sodium = string.Empty;
		TotalCarbs = string.Empty;
		DietaryFiber = string.Empty;
		Sugars = string.Empty;
		Protein = string.Empty;

		PreparationTime = DateTime.Today.AddHours(0);
		CookingTime = DateTime.Today.AddHours(0);
		SelectedCourse = Courses.MainDish;
	}
	private Guid? GetCurrentUserId()
	{
		//todo: Реалізувати отримання ID поточного користувача
		return null;
	}
}