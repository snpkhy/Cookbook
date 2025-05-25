using Cookbook.Models;
using Cookbook.Models.Enums;
using Cookbook.Services;
using Prism.Commands;
using Prism.Mvvm;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;

namespace Cookbook.ViewModels
{
	public class NewCookbookViewModel : BindableBase, IDialogAware
	{
		private readonly IDialogService _dialogService;
		private readonly IUserService _userService;
		private readonly IPdfService _pdfService;
		private User _currentUser;
		private readonly IRecipeService _recipeService;

		private string? _cookbookName;
		public string? CookbookName
		{
			get => _cookbookName;
			set => SetProperty(ref _cookbookName, value);
		}

		private ContentsTable _selectedTableContent;
		public ContentsTable SelectedTableContent
		{
			get => _selectedTableContent;
			set => SetProperty(ref _selectedTableContent, value);
		}

		private PageNumbers _selectedPageNumber;
		public PageNumbers SelectedPageNumber
		{
			get => _selectedPageNumber;
			set => SetProperty(ref _selectedPageNumber, value);
		}

		private List<string> _pageSizes =
		[
			"Letter 8.5\" x 11\"",
			"A4 8.27\" x 11.69\"",
			"HalfLetter 5.5\" x 8.5\"",
			"A5 5.83\" x 8.27\"",
			"10\" x 10\"",
			"8\" x 8\"",
			"6\" x 9\"",
			"5\" x 7\"",
			"4\" x 6\"",
			"3\" x 5\""
		];
		public List<string> PageSizes
		{
			get => _pageSizes;
			set => SetProperty(ref _pageSizes, value);
		}

		private string? _selectedPageSize;
		public string? SelectedPageSize
		{
			get => _selectedPageSize;
			set => SetProperty(ref _selectedPageSize, value);
		}

		private PageOrientation _selectedPageOrientation;
		public PageOrientation SelectedPageOrientation
		{
			get => _selectedPageOrientation;
			set => SetProperty(ref _selectedPageOrientation, value);
		}

		private PageMargins _selectedPageMargins;
		public PageMargins SelectedPageMargins
		{
			get => _selectedPageMargins;
			set => SetProperty(ref _selectedPageMargins, value);
		}

		// Додаткові налаштування
		private bool _includeTitlePage = true;
		public bool IncludeTitlePage
		{
			get => _includeTitlePage;
			set => SetProperty(ref _includeTitlePage, value);
		}

		private bool _includeTableOfContents = true;
		public bool IncludeTableOfContents
		{
			get => _includeTableOfContents;
			set => SetProperty(ref _includeTableOfContents, value);
		}

		private bool _includeNotesPage = false;
		public bool IncludeNotesPage
		{
			get => _includeNotesPage;
			set => SetProperty(ref _includeNotesPage, value);
		}

		// Колірні схеми
		private List<ColorScheme> _colorSchemes = new List<ColorScheme>
		{
			new ColorScheme { Name = "Класична", Primary = "#4A90E2", Secondary = "#F39C12" },
			new ColorScheme { Name = "Природна", Primary = "#27AE60", Secondary = "#E67E22" },
			new ColorScheme { Name = "Елегантна", Primary = "#8E44AD", Secondary = "#E74C3C" },
			new ColorScheme { Name = "Мінімалістична", Primary = "#34495E", Secondary = "#95A5A6" },
			new ColorScheme { Name = "Тепла", Primary = "#D35400", Secondary = "#F1C40F" }
		};
		public List<ColorScheme> ColorSchemes
		{
			get => _colorSchemes;
			set => SetProperty(ref _colorSchemes, value);
		}

		private ColorScheme _selectedColorScheme;
		public ColorScheme SelectedColorScheme
		{
			get => _selectedColorScheme;
			set => SetProperty(ref _selectedColorScheme, value);
		}

		// Пошук та фільтрація рецептів
		private string _searchText = string.Empty;
		public string SearchText
		{
			get => _searchText;
			set
			{
				SetProperty(ref _searchText, value);
				FilterRecipes();
			}
		}

		private List<string> _categories = new();
		public List<string> Categories
		{
			get => _categories;
			set => SetProperty(ref _categories, value);
		}

		private string _selectedCategory = string.Empty;
		public string SelectedCategory
		{
			get => _selectedCategory;
			set
			{
				SetProperty(ref _selectedCategory, value);
				FilterRecipes();
			}
		}

		// Рецепти для відображення
		private ObservableCollection<SelectableRecipe> _filteredRecipes = new();
		public ObservableCollection<SelectableRecipe> FilteredRecipes
		{
			get => _filteredRecipes;
			set => SetProperty(ref _filteredRecipes, value);
		}

		private ObservableCollection<Recipe> _allRecipes = new();
		public ObservableCollection<Recipe> AllRecipes
		{
			get => _allRecipes;
			set
			{
				SetProperty(ref _allRecipes, value);
				LoadSelectableRecipes();
			}
		}

		// Статистика вибору
		public int SelectedRecipesCount => FilteredRecipes?.Count(r => r.IsSelected) ?? 0;
		public int TotalRecipesCount => FilteredRecipes?.Count ?? 0;

		// Колекція для відображення елементів книги
		private ObservableCollection<CookbookItemViewModel> _cookbookItems = new();
		public ObservableCollection<CookbookItemViewModel> CookbookItems
		{
			get => _cookbookItems;
			set => SetProperty(ref _cookbookItems, value);
		}

		// Колекція рецептів користувача для вибору
		private ObservableCollection<Recipe> _userRecipes = new();
		public ObservableCollection<Recipe> UserRecipes
		{
			get => _userRecipes;
			set => SetProperty(ref _userRecipes, value);
		}

		// Вибраний елемент для редагування/видалення
		private CookbookItemViewModel? _selectedCookbookItem;
		private DialogCloseListener _requestClose;

		public CookbookItemViewModel? SelectedCookbookItem
		{
			get => _selectedCookbookItem;
			set => SetProperty(ref _selectedCookbookItem, value);
		}

		public NewCookbookViewModel(IUserService userService, IPdfService pdfService, IRecipeService recipeService)
		{
			_userService = userService;
			_pdfService = pdfService;

			SelectedPageSize = PageSizes[1];
			SelectedColorScheme = ColorSchemes[0];

			InitializeCommands();
			_recipeService = recipeService;
			Load();
		}

		private async void Load()
		{
			await LoadUserRecipesAsync();
		}

		private void InitializeCommands()
		{
			ChangeCoverPageLayoutCommand = new DelegateCommand(ChangeCoverPageLayout);
			ChangeRecipePageLayoutCommand = new DelegateCommand(ChangeRecipePageLayout);
			AddRecipesCommand = new DelegateCommand(AddRecipes);
			AddChapterCommand = new DelegateCommand(AddChapter);
			AddTextPageCommand = new DelegateCommand(AddTextPage);
			PreviewCommand = new DelegateCommand(Preview, CanExecuteDocumentCommands);
			PrintCommand = new DelegateCommand(Print, CanExecuteDocumentCommands);
			CreatePdfCommand = new DelegateCommand(CreatePdf);
			ExportRecipesCommand = new DelegateCommand(ExportRecipes, CanExecuteDocumentCommands);
			SaveCommand = new DelegateCommand(Save, CanSave);
			CancelCommand = new DelegateCommand(Cancel);
			RemoveSelectedItemCommand = new DelegateCommand(RemoveSelectedItem, CanRemoveSelectedItem);
			MoveItemUpCommand = new DelegateCommand(MoveItemUp, CanMoveItemUp);
			MoveItemDownCommand = new DelegateCommand(MoveItemDown, CanMoveItemDown);

			// Нові команди для роботи з рецептами
			SelectAllCommand = new DelegateCommand(SelectAll);
			DeselectAllCommand = new DelegateCommand(DeselectAll);

			// Підписка на зміни для оновлення команд
			PropertyChanged += (s, e) =>
			{
				if (e.PropertyName == nameof(CookbookName) || e.PropertyName == nameof(CookbookItems))
				{
					SaveCommand.RaiseCanExecuteChanged();
					PreviewCommand.RaiseCanExecuteChanged();
					PrintCommand.RaiseCanExecuteChanged();
					CreatePdfCommand.RaiseCanExecuteChanged();
					ExportRecipesCommand.RaiseCanExecuteChanged();
				}
				if (e.PropertyName == nameof(SelectedCookbookItem))
				{
					RemoveSelectedItemCommand.RaiseCanExecuteChanged();
					MoveItemUpCommand.RaiseCanExecuteChanged();
					MoveItemDownCommand.RaiseCanExecuteChanged();
				}
			};
		}

		#region Commands

		public DelegateCommand ChangeCoverPageLayoutCommand { get; private set; }
		private void ChangeCoverPageLayout()
		{
			// TODO: Відкрити діалог вибору макету обкладинки
		}

		public DelegateCommand ChangeRecipePageLayoutCommand { get; private set; }
		private void ChangeRecipePageLayout()
		{
			// TODO: Відкрити діалог вибору макету сторінки рецепту
		}

		public DelegateCommand AddRecipesCommand { get; private set; }
		private async void AddRecipes()
		{
			try
			{
				// Додаємо обрані рецепти до книги
				var selectedRecipes = FilteredRecipes.Where(r => r.IsSelected).Select(r => r.Recipe).ToList();
				foreach (var recipe in selectedRecipes)
				{
					AddRecipeToBook(recipe);
				}

				// Скидаємо вибір
				foreach (var recipe in FilteredRecipes)
				{
					recipe.IsSelected = false;
				}

				RefreshRecipeCounters();
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Помилка додавання рецептів: {ex.Message}");
			}
		}

		public DelegateCommand SelectAllCommand { get; private set; }
		private void SelectAll()
		{
			foreach (var recipe in FilteredRecipes)
			{
				recipe.IsSelected = true;
			}
			RefreshRecipeCounters();
		}

		public DelegateCommand DeselectAllCommand { get; private set; }
		private void DeselectAll()
		{
			foreach (var recipe in FilteredRecipes)
			{
				recipe.IsSelected = false;
			}
			RefreshRecipeCounters();
		}

		public DelegateCommand AddChapterCommand { get; private set; }
		private void AddChapter()
		{
			var chapterItem = new ChapterCookbookItem
			{
				Title = "Новий розділ",
				Description = "Опис розділу",
				Order = CookbookItems.Count
			};

			var viewModel = new CookbookItemViewModel(chapterItem);
			CookbookItems.Add(viewModel);
		}

		public DelegateCommand AddTextPageCommand { get; private set; }
		private void AddTextPage()
		{
			var textPageItem = new TextPageCookbookItem
			{
				Title = "Нова текстова сторінка",
				Content = "Вміст сторінки",
				Order = CookbookItems.Count
			};

			var viewModel = new CookbookItemViewModel(textPageItem);
			CookbookItems.Add(viewModel);
		}

		public DelegateCommand PreviewCommand { get; private set; }
		private async void Preview()
		{
			try
			{
				var cookbook = CreateCookbookModel();
				var pdfPath = await _pdfService.GenerateCookbookPdfAsync(cookbook);

				// Відкрити PDF для попереднього перегляду
				System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
				{
					FileName = pdfPath,
					UseShellExecute = true
				});
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Помилка попереднього перегляду: {ex.Message}");
			}
		}

		public DelegateCommand PrintCommand { get; private set; }
		private async void Print()
		{
			try
			{
				var cookbook = CreateCookbookModel();
				await _pdfService.PrintCookbookAsync(cookbook);
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Помилка друку: {ex.Message}");
			}
		}

		public DelegateCommand CreatePdfCommand { get; private set; }
		private async void CreatePdf()
		{
			try
			{
				var cookbook = CreateCookbookModel();
				var pdfPath = await _pdfService.GenerateCookbookPdfAsync(cookbook);

				// Показати повідомлення про успішне створення
				System.Windows.MessageBox.Show($"PDF створено: {pdfPath}", "Успішно",
					System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Помилка створення PDF: {ex.Message}");
				System.Windows.MessageBox.Show($"Помилка створення PDF: {ex.Message}", "Помилка",
					System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
			}
		}

		public DelegateCommand ExportRecipesCommand { get; private set; }
		private void ExportRecipes()
		{
			// TODO: Експорт рецептів в різні формати
		}

		public DelegateCommand SaveCommand { get; private set; }
		private void Save()
		{
			// TODO: Зберегти книгу в базі даних або файл
			RequestClose?.Invoke(new DialogResult(ButtonResult.OK));
		}

		public DelegateCommand CancelCommand { get; private set; }
		private void Cancel()
		{
			RequestClose?.Invoke(new DialogResult(ButtonResult.Cancel));
		}

		public DelegateCommand RemoveSelectedItemCommand { get; private set; }
		private void RemoveSelectedItem()
		{
			if (SelectedCookbookItem != null)
			{
				CookbookItems.Remove(SelectedCookbookItem);
				UpdateItemOrders();
			}
		}

		public DelegateCommand MoveItemUpCommand { get; private set; }
		private void MoveItemUp()
		{
			if (SelectedCookbookItem != null)
			{
				var index = CookbookItems.IndexOf(SelectedCookbookItem);
				if (index > 0)
				{
					CookbookItems.Move(index, index - 1);
					UpdateItemOrders();
				}
			}
		}

		public DelegateCommand MoveItemDownCommand { get; private set; }
		private void MoveItemDown()
		{
			if (SelectedCookbookItem != null)
			{
				var index = CookbookItems.IndexOf(SelectedCookbookItem);
				if (index < CookbookItems.Count - 1)
				{
					CookbookItems.Move(index, index + 1);
					UpdateItemOrders();
				}
			}
		}

		#endregion

		#region Command Can Execute Methods

		private bool CanExecuteDocumentCommands()
		{
			return !string.IsNullOrWhiteSpace(CookbookName) && CookbookItems.Any();
		}

		private bool CanSave()
		{
			return !string.IsNullOrWhiteSpace(CookbookName);
		}

		private bool CanRemoveSelectedItem()
		{
			return SelectedCookbookItem != null;
		}

		private bool CanMoveItemUp()
		{
			return SelectedCookbookItem != null && CookbookItems.IndexOf(SelectedCookbookItem) > 0;
		}

		private bool CanMoveItemDown()
		{
			return SelectedCookbookItem != null && CookbookItems.IndexOf(SelectedCookbookItem) < CookbookItems.Count - 1;
		}

		#endregion

		#region Helper Methods

		private void AddRecipeToBook(Recipe recipe)
		{
			// Перевіряємо, чи рецепт вже не додано
			if (CookbookItems.Any(item => item.Item is RecipeCookbookItem recipeItem && recipeItem.Recipe?.Id == recipe.Id))
			{
				return; // Рецепт вже в книзі
			}

			var recipeItem = new RecipeCookbookItem
			{
				Title = recipe.Name,
				Recipe = recipe,
				Order = CookbookItems.Count
			};

			var viewModel = new CookbookItemViewModel(recipeItem);
			CookbookItems.Add(viewModel);
		}

		private void UpdateItemOrders()
		{
			for (int i = 0; i < CookbookItems.Count; i++)
			{
				CookbookItems[i].Item.Order = i;
			}
		}

		private void FilterRecipes()
		{
			if (AllRecipes == null || !AllRecipes.Any())
				return;

			var query = AllRecipes.AsEnumerable();

			// Фільтрація за текстом пошуку
			if (!string.IsNullOrWhiteSpace(SearchText))
			{
				query = query.Where(r => r.Name?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) == true ||
										 r.Description?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) == true ||
										 r.Summary?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) == true);
			}

			// Фільтрація за категорією
			if (!string.IsNullOrWhiteSpace(SelectedCategory) && SelectedCategory != "Всі категорії")
			{
				query = query.Where(r => r.RecipeCategories != null &&
					r.RecipeCategories.Any(rc => rc.Category?.Name?.Equals(SelectedCategory, StringComparison.OrdinalIgnoreCase) == true));
			}

			// Створюємо нову колекцію SelectableRecipe
			var filteredList = query.Select(recipe => new SelectableRecipe(recipe)).ToList();

			FilteredRecipes.Clear();
			foreach (var item in filteredList)
			{
				FilteredRecipes.Add(item);
			}

			RefreshRecipeCounters();
		}

		private void LoadSelectableRecipes()
		{
			FilteredRecipes.Clear();
			if (AllRecipes != null)
			{
				foreach (var recipe in AllRecipes)
				{
					var selectableRecipe = new SelectableRecipe(recipe);
					selectableRecipe.PropertyChanged += (s, e) =>
					{
						if (e.PropertyName == nameof(SelectableRecipe.IsSelected))
						{
							RefreshRecipeCounters();
						}
					};
					FilteredRecipes.Add(selectableRecipe);
				}
			}

			// Завантажуємо категорії
			LoadCategories();
			RefreshRecipeCounters();
		}

		private void LoadCategories()
		{
			var categories = new List<string> { "Всі категорії" };
			if (AllRecipes != null)
			{
				var recipeCategories = AllRecipes
					.Where(r => r.RecipeCategories != null)
					.SelectMany(r => r.RecipeCategories)
					.Where(rc => rc.Category != null && !string.IsNullOrWhiteSpace(rc.Category.Name))
					.Select(rc => rc.Category!.Name)
					.Distinct()
					.OrderBy(c => c);

				categories.AddRange(recipeCategories);
			}

			Categories = categories;
			if (string.IsNullOrEmpty(SelectedCategory))
			{
				SelectedCategory = "Всі категорії";
			}
		}

		private void RefreshRecipeCounters()
		{
			RaisePropertyChanged(nameof(SelectedRecipesCount));
			RaisePropertyChanged(nameof(TotalRecipesCount));
		}

		private CookbookModel CreateCookbookModel()
		{
			return new CookbookModel
			{
				Name = CookbookName ?? "Моя книга рецептів",
				TableOfContent = SelectedTableContent,
				PageNumber = SelectedPageNumber,
				PageSize = SelectedPageSize ?? "A4 8.27\" x 11.69\"",
				PageOrientation = SelectedPageOrientation,
				PageMargin = SelectedPageMargins,
				Items = CookbookItems.Select(vm => vm.Item).ToList(),
				//IncludeTitlePage = IncludeTitlePage,
				//IncludeTableOfContents = IncludeTableOfContents,
				//IncludeNotesPage = IncludeNotesPage,
				//ColorScheme = SelectedColorScheme
			};
		}

		private async Task LoadUserRecipesAsync()
		{
			try
			{
				// Якщо користувач має рецепти, завантажуємо їх
				//var userRecipes = await _userService.GetUserRecipesAsync(_currentUser.Id);

				var userRecipes = await _recipeService.GetAllRecipesAsync();

				UserRecipes.Clear();
				AllRecipes.Clear();

				foreach (var recipe in userRecipes)
				{
					UserRecipes.Add(recipe);
					AllRecipes.Add(recipe);
				}

				LoadSelectableRecipes();
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Помилка завантаження рецептів: {ex.Message}");
			}
		}

		#endregion

		#region IDialogAware Implementation

		public bool CanCloseDialog() => true;

		public void OnDialogClosed() { }

		public async void OnDialogOpened(IDialogParameters parameters)
		{
			if (parameters.ContainsKey("user"))
			{
				_currentUser = parameters.GetValue<User>("user");
				await LoadUserRecipesAsync();
			}
		}

		DialogCloseListener IDialogAware.RequestClose => _requestClose;

		public event Action<IDialogResult> RequestClose;

		public string Title => "Створення нової книги рецептів";

		#endregion
	}

	// Допоміжні класи
	public class SelectableRecipe : BindableBase
	{
		public Recipe Recipe { get; }

		private bool _isSelected;
		public bool IsSelected
		{
			get => _isSelected;
			set => SetProperty(ref _isSelected, value);
		}

		public SelectableRecipe(Recipe recipe)
		{
			Recipe = recipe;
		}

		// Властивості для відображення в DataGrid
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

		// Додаткові властивості для відображення
		public bool HasPhoto => Recipe?.Photo != null || (Recipe?.Photos != null && Recipe.Photos.Any());
		public bool HasNutritionInfo => Recipe?.NutritionInfo != null;
		public int IngredientsCount => Recipe?.RecipeIngredients?.Count ?? 0;
		public int InstructionsCount => Recipe?.InstructionSteps?.Count ?? 0;
	}

	public class ColorScheme
	{
		public string Name { get; set; } = string.Empty;
		public string Primary { get; set; } = string.Empty;
		public string Secondary { get; set; } = string.Empty;

		public override string ToString() => Name;
	}

	// Допоміжний клас для відображення елементів книги
	public class CookbookItemViewModel : BindableBase
	{
		public CookbookItem Item { get; }

		public CookbookItemViewModel(CookbookItem item)
		{
			Item = item;
		}

		public string Title
		{
			get => Item.Title;
			set
			{
				Item.Title = value;
				RaisePropertyChanged();
			}
		}

		public string ItemTypeDisplay
		{
			get
			{
				return Item.ItemType switch
				{
					CookbookItemType.Recipe => "Рецепт",
					CookbookItemType.Chapter => "Розділ",
					CookbookItemType.TextPage => "Текстова сторінка",
					_ => "Невідомо"
				};
			}
		}

		public string Description
		{
			get
			{
				return Item switch
				{
					RecipeCookbookItem recipe => GetRecipeDescription(recipe),
					ChapterCookbookItem chapter => $"Розділ: {chapter.Description}",
					TextPageCookbookItem textPage => GetTextPageDescription(textPage),
					_ => "Елемент книги"
				};
			}
		}

		private string GetRecipeDescription(RecipeCookbookItem recipeItem)
		{
			if (recipeItem.Recipe == null)
				return "Рецепт: Без назви";

			var recipe = recipeItem.Recipe;
			var parts = new List<string> { $"Рецепт: {recipe.Name}" };

			if (recipe.Difficulty.HasValue)
				parts.Add($"Складність: {recipe.Difficulty}");

			if (recipe.Servings.HasValue)
				parts.Add($"Порцій: {recipe.Servings}");

			if (!string.IsNullOrEmpty(recipe.TotalTime))
				parts.Add($"Час: {recipe.TotalTime}");

			return string.Join(" | ", parts);
		}

		private string GetTextPageDescription(TextPageCookbookItem textPageItem)
		{
			if (string.IsNullOrEmpty(textPageItem.Content))
				return "Текстова сторінка: Порожня";

			var preview = textPageItem.Content.Length > 50
				? textPageItem.Content.Substring(0, 50) + "..."
				: textPageItem.Content;

			return $"Текст: {preview}";
		}
	}
}