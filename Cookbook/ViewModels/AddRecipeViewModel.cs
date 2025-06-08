using Cookbook.Dao;
using Cookbook.EventAggregator;
using Cookbook.Models;
using Cookbook.Services;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;

namespace Cookbook.ViewModels;

public class AddRecipeViewModel : BindableBase
{
	private readonly IEventAggregator _eventAggregator;
	private readonly IRecipeService _recipeService;
	private readonly INavigationService _navigationService;
	private readonly IUserDao _userDao;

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

	private List<string> _collection = 
	[
		LanguageTranslation.Translations.Instance.Translate("lblMeatDishes"),
		LanguageTranslation.Translations.Instance.Translate("lblFishAndSeafood"),
		LanguageTranslation.Translations.Instance.Translate("lblPastriesAndDesserts")
	];
	public List<string> Collection
	{
		get => _collection;
		set => SetProperty(ref _collection, value);
	}

	private List<string> _categoriesNames = 
	[
		LanguageTranslation.Translations.Instance.Translate("lblUkrainianCuisine"),
		LanguageTranslation.Translations.Instance.Translate("lblItalianCuisine"),
		LanguageTranslation.Translations.Instance.Translate("lblAsianCuisine	"),
		LanguageTranslation.Translations.Instance.Translate("lblFrenchCuisine"),
		LanguageTranslation.Translations.Instance.Translate("lblMexicanCuisine")
	];
	public List<string> CategoriesNames
	{
		get => _categoriesNames;
		set => SetProperty(ref _categoriesNames, value);
	}

	private string _selectedCategoryName;
	public string SelectedCategoryName
	{
		get => _selectedCategoryName;
		set => SetProperty(ref _selectedCategoryName, value);
	}

	private List<string> _courses =
	[
		LanguageTranslation.Translations.Instance.Translate("categoryAppetizer"),
		LanguageTranslation.Translations.Instance.Translate("categoryBeverage"),
		LanguageTranslation.Translations.Instance.Translate("categoryBreakfast"),
		LanguageTranslation.Translations.Instance.Translate("categoryBrunch"),
		LanguageTranslation.Translations.Instance.Translate("categoryDessert"),
		LanguageTranslation.Translations.Instance.Translate("categoryMainDish"),
		LanguageTranslation.Translations.Instance.Translate("categorySideDish"),
		LanguageTranslation.Translations.Instance.Translate("categorySnack")
	];
	public List<string> Courses
	{
		get => _courses;
		set => SetProperty(ref _courses, value);
	}

	private string _selectedCourse;
	public string SelectedCourse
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

	private ObservableCollection<RecipePhotoViewModel> _photos = new();
	public ObservableCollection<RecipePhotoViewModel> Photos
	{
		get => _photos;
		set => SetProperty(ref _photos, value);
	}

	private RecipePhotoViewModel _selectedPhoto;
	public RecipePhotoViewModel SelectedPhoto
	{
		get => _selectedPhoto;
		set => SetProperty(ref _selectedPhoto, value);
	}

	public AddRecipeViewModel(IEventAggregator eventAggregator, IRecipeService recipeService, INavigationService navigationService, IUserDao userDao)
	{
		_userDao = userDao;
		_eventAggregator = eventAggregator;
		_recipeService = recipeService;
		_navigationService = navigationService;

		CancelCommand = new DelegateCommand(Cancel);
		SaveCommand   = new DelegateCommand(Save);
		AddPhotoCommand = new DelegateCommand(AddPhoto);
		RemovePhotoCommand = new DelegateCommand<RecipePhotoViewModel>(RemovePhoto);
		MovePhotoUpCommand = new DelegateCommand<RecipePhotoViewModel>(MovePhotoUp);
		MovePhotoDownCommand = new DelegateCommand<RecipePhotoViewModel>(MovePhotoDown);

		_eventAggregator.GetEvent<LanguageChangedEvent>().Subscribe(OnLanguageChanged);
	}

	private void OnLanguageChanged()
	{
		Courses = 
		[
			LanguageTranslation.Translations.Instance.Translate("categoryAppetizer"),
			LanguageTranslation.Translations.Instance.Translate("categoryBeverage"),
			LanguageTranslation.Translations.Instance.Translate("categoryBreakfast"),
			LanguageTranslation.Translations.Instance.Translate("categoryBrunch"),
			LanguageTranslation.Translations.Instance.Translate("categoryDessert"),
			LanguageTranslation.Translations.Instance.Translate("categoryMainDish"),
			LanguageTranslation.Translations.Instance.Translate("categorySideDish"),
			LanguageTranslation.Translations.Instance.Translate("categorySnack")
		];
		CategoriesNames =
		[
			LanguageTranslation.Translations.Instance.Translate("lblUkrainianCuisine"),
			LanguageTranslation.Translations.Instance.Translate("lblItalianCuisine"),
			LanguageTranslation.Translations.Instance.Translate("lblAsianCuisine"),
			LanguageTranslation.Translations.Instance.Translate("lblFrenchCuisine"),
			LanguageTranslation.Translations.Instance.Translate("lblMexicanCuisine")
		];
		Collection =
		[
			LanguageTranslation.Translations.Instance.Translate("lblMeatDishes"),
			LanguageTranslation.Translations.Instance.Translate("lblFishAndSeafood"),
			LanguageTranslation.Translations.Instance.Translate("lblPastriesAndDesserts")
		];
	}

	public DelegateCommand<RecipePhotoViewModel> MovePhotoDownCommand { get; }
	private void MovePhotoDown(RecipePhotoViewModel photo)
	{
		if (photo != null)
		{
			var index = Photos.IndexOf(photo);
			if (index < Photos.Count - 1)
			{
				Photos.Move(index, index + 1);
				ReorderPhotos();
			}
		}
	}

	public DelegateCommand<RecipePhotoViewModel> MovePhotoUpCommand { get; }
	private void MovePhotoUp(RecipePhotoViewModel photo)
	{
		if (photo != null)
		{
			var index = Photos.IndexOf(photo);
			if (index > 0)
			{
				Photos.Move(index, index - 1);
				ReorderPhotos();
			}
		}
	}

	public DelegateCommand<RecipePhotoViewModel> RemovePhotoCommand { get; }
	private void RemovePhoto(RecipePhotoViewModel photo)
	{
		if (photo != null && Photos.Contains(photo))
		{
			Photos.Remove(photo);
			ReorderPhotos();
		}
	}
	private void ReorderPhotos()
	{
		for (int i = 0; i < Photos.Count; i++)
		{
			Photos[i].Order = i + 1;
		}
	}

	public DelegateCommand AddPhotoCommand { get; }
	private void AddPhoto()
	{
		var openFileDialog = new OpenFileDialog
		{
			Title = "Select Recipe Photo",
			Filter = "Image files (*.jpg;*.jpeg;*.png;*.bmp;*.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All files (*.*)|*.*",
			Multiselect = true
		};

		if (openFileDialog.ShowDialog() == true)
		{
			foreach (var fileName in openFileDialog.FileNames)
			{
				try
				{
					var photoViewModel = new RecipePhotoViewModel
					{
						FilePath = fileName,
						Caption = Path.GetFileNameWithoutExtension(fileName),
						Order = Photos.Count + 1
					};

					Photos.Add(photoViewModel);
				}
				catch (Exception ex)
				{
					System.Diagnostics.Debug.WriteLine($"Error adding photo {fileName}: {ex.Message}");
				}
			}
		}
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
			CreatedByUserId = GetCurrentUserId()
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

		if (Photos.Any())
		{
			recipe.Photos = await CreateRecipePhotosAsync(recipe.Id);

			if (recipe.Photos.Any())
			{
				recipe.Photo = recipe.Photos.First();
			}
		}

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
			if (ingredient != null!)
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
		return await _recipeService.GetOrCreateIngredientAsync(line);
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
		//SelectedCourse = LanguageTranslation.Translations.Instance.Translate("categoryMainDish");
	}
	private Guid GetCurrentUserId()
	{
		var currentUserId = _userDao.GetCurrentUserId();
		if (currentUserId == Guid.Empty)
		{
			return Guid.Empty;
		}
		return currentUserId;
	}

	private async Task<List<RecipePhoto>> CreateRecipePhotosAsync(Guid recipeId)
	{
		var recipePhotos = new List<RecipePhoto>();
		var photosDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Cookbook", "Photos");
		
		if (!Directory.Exists(photosDirectory))
		{
			Directory.CreateDirectory(photosDirectory);
		}

		foreach (var photoViewModel in Photos)
		{
			try
			{
				var fileExtension = Path.GetExtension(photoViewModel.FilePath);
				var newFileName = $"{recipeId}_{Guid.NewGuid()}{fileExtension}";
				var destinationPath = Path.Combine(photosDirectory, newFileName);

				File.Copy(photoViewModel.FilePath, destinationPath, true);

				var recipePhoto = new RecipePhoto
				{
					RecipeId = recipeId,
					FilePath = destinationPath,
					Caption = photoViewModel.Caption,
					Order = photoViewModel.Order
				};

				recipePhotos.Add(recipePhoto);
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Error copying photo {photoViewModel.FilePath}: {ex.Message}");
			}
		}

		return recipePhotos;
	}
}