using Cookbook.Models;
using Cookbook.Models.Enums;
using Cookbook.Services;
using Prism.Commands;
using Prism.Mvvm;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using Cookbook.Dao;
using Cookbook.Views;
using MahApps.Metro.Controls.Dialogs;
using LanguageTranslation; // Add this using directive for Translations
using System; // Ensure System is included for Exception and Process

namespace Cookbook.ViewModels
{
	public class NewCookbookViewModel : BindableBase, IDialogAware
	{
		private readonly IDialogService _dialogService; // This field is declared but not used, consider removing if not needed.
		private readonly IUserService _userService;
		private readonly IPdfService _pdfService;
		private readonly IRecipeService _recipeService;
		private readonly IUserDao _userDao;
		private readonly IDialogCoordinator _dialogCoordinator;

		private User _currentUser;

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

		private List<ColorScheme> _colorSchemes = new List<ColorScheme>
		{
			new ColorScheme { Name = LanguageTranslation.Translations.Instance.Translate("lblClassic"), Primary = "#4A90E2", Secondary = "#F39C12" },
			new ColorScheme { Name = LanguageTranslation.Translations.Instance.Translate("lblNatural"), Primary = "#27AE60", Secondary = "#E67E22" },
			new ColorScheme { Name = LanguageTranslation.Translations.Instance.Translate("lblElegant"), Primary = "#8E44AD", Secondary = "#E74C3C" },
			new ColorScheme { Name = LanguageTranslation.Translations.Instance.Translate("lblMinimalistic"), Primary = "#34495E", Secondary = "#95A5A6" },
			new ColorScheme { Name = LanguageTranslation.Translations.Instance.Translate("lblWarm"), Primary = "#D35400", Secondary = "#F1C40F" }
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

		public int SelectedRecipesCount => FilteredRecipes?.Count(r => r.IsSelected) ?? 0;
		public int TotalRecipesCount => FilteredRecipes?.Count ?? 0;

		private ObservableCollection<CookbookItemViewModel> _cookbookItems = new();
		public ObservableCollection<CookbookItemViewModel> CookbookItems
		{
			get => _cookbookItems;
			set => SetProperty(ref _cookbookItems, value);
		}

		private ObservableCollection<Recipe> _userRecipes = new();
		public ObservableCollection<Recipe> UserRecipes
		{
			get => _userRecipes;
			set => SetProperty(ref _userRecipes, value);
		}

		private CookbookItemViewModel? _selectedCookbookItem;
		private DialogCloseListener _requestClose;

		public CookbookItemViewModel? SelectedCookbookItem
		{
			get => _selectedCookbookItem;
			set => SetProperty(ref _selectedCookbookItem, value);
		}

		public NewCookbookViewModel(IUserService userService, IPdfService pdfService, IRecipeService recipeService, IUserDao userDao, IDialogCoordinator dialogCoordinator)
		{
			_userService = userService;
			_pdfService = pdfService;
			_userDao = userDao;
			_dialogCoordinator = dialogCoordinator;

			var currentUserId = _userDao.GetCurrentUserId();
			if (currentUserId != Guid.Empty) _currentUser = _userService.GetUserByIdAsync(currentUserId).Result!;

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

			SelectAllCommand = new DelegateCommand(SelectAll);
			DeselectAllCommand = new DelegateCommand(DeselectAll);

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
			//todo
			CoverLayoutSelectionView dialog = new CoverLayoutSelectionView
			{
				DataContext = new CoverLayoutSelectionViewModel()
			};
			dialog.ShowDialog();
		}

		public DelegateCommand ChangeRecipePageLayoutCommand { get; private set; }
		private void ChangeRecipePageLayout()
		{
			//todo
			RecipeLayoutSelectionView dialog = new RecipeLayoutSelectionView
			{
				DataContext = new RecipeLayoutSelectionViewModel()
			};
			dialog.ShowDialog();
		}

		public DelegateCommand AddRecipesCommand { get; private set; }
		private async void AddRecipes()
		{
			try
			{
				var selectedRecipes = FilteredRecipes.Where(r => r.IsSelected).Select(r => r.Recipe).ToList();
				foreach (var recipe in selectedRecipes)
				{
					AddRecipeToBook(recipe);
				}

				foreach (var recipe in FilteredRecipes)
				{
					recipe.IsSelected = false;
				}

				RefreshRecipeCounters();
			}
			catch (Exception ex)
			{
				await _dialogCoordinator.ShowMessageAsync(this, Translations.Instance.Translate("lblError"),
					string.Format(Translations.Instance.Translate("msgAddRecipesError"), ex.Message));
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
				Title = Translations.Instance.Translate("lblNewChapter"),
				Description = Translations.Instance.Translate("lblChapterDescription"),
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
				Title = Translations.Instance.Translate("lblNewTextPage"),
				Content = Translations.Instance.Translate("lblPageContent"),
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

				System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
				{
					FileName = pdfPath,
					UseShellExecute = true
				});
			}
			catch (Exception ex)
			{
				await _dialogCoordinator.ShowMessageAsync(this, Translations.Instance.Translate("lblError"),
					string.Format(Translations.Instance.Translate("msgPreviewError"), ex.Message));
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
				await _dialogCoordinator.ShowMessageAsync(this, Translations.Instance.Translate("lblError"),
					string.Format(Translations.Instance.Translate("msgPrintingError"), ex.Message));
			}
		}

		public DelegateCommand CreatePdfCommand { get; private set; }
		private async void CreatePdf()
		{
			try
			{
				var cookbook = CreateCookbookModel();
				var pdfPath = await _pdfService.GenerateCookbookPdfAsync(cookbook);

				await _dialogCoordinator.ShowMessageAsync(this, Translations.Instance.Translate("lblSuccess"),
					string.Format(Translations.Instance.Translate("msgPdfCreatedSuccess"), pdfPath));
			}
			catch (Exception ex)
			{
				await _dialogCoordinator.ShowMessageAsync(this, Translations.Instance.Translate("lblError"),
					string.Format(Translations.Instance.Translate("msgCreatePdfError"), ex.Message));
			}
		}

		public DelegateCommand ExportRecipesCommand { get; private set; }
		private void ExportRecipes()
		{
			//todo: Експорт рецептів в різні формати
		}

		public DelegateCommand SaveCommand { get; private set; }
		private void Save()
		{
			//todo: Зберегти книгу в базі даних або файл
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
			if (CookbookItems.Any(item => item.Item is RecipeCookbookItem recipeItem && recipeItem.Recipe?.Id == recipe.Id))
			{
				return;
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

			if (!string.IsNullOrWhiteSpace(SearchText))
			{
				query = query.Where(r => r.Name?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) == true ||
										 r.Description?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) == true ||
										 r.Summary?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) == true);
			}

			if (!string.IsNullOrWhiteSpace(SelectedCategory) && SelectedCategory != Translations.Instance.Translate("lblAllCategories"))
			{
				query = query.Where(r => r.RecipeCategories != null &&
					r.RecipeCategories.Any(rc => rc.Category?.Name?.Equals(SelectedCategory, StringComparison.OrdinalIgnoreCase) == true));
			}

			var filteredList = query.Select(recipe =>
			{
				var selectableRecipe = new SelectableRecipe(recipe);
				selectableRecipe.PropertyChanged += OnSelectableRecipePropertyChanged;
				return selectableRecipe;
			}).ToList();

			foreach (var oldRecipe in FilteredRecipes)
			{
				oldRecipe.PropertyChanged -= OnSelectableRecipePropertyChanged;
			}

			FilteredRecipes.Clear();
			foreach (var item in filteredList)
			{
				FilteredRecipes.Add(item);
			}

			RefreshRecipeCounters();
		}

		private void OnSelectableRecipePropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			if (e.PropertyName == nameof(SelectableRecipe.IsSelected))
			{
				RefreshRecipeCounters();

				if (sender is SelectableRecipe selectableRecipe && selectableRecipe.IsSelected)
				{
					AddRecipeToBook(selectableRecipe.Recipe);
				}
			}
		}

		private void LoadSelectableRecipes()
		{
			foreach (var oldRecipe in FilteredRecipes)
			{
				oldRecipe.PropertyChanged -= OnSelectableRecipePropertyChanged;
			}

			FilteredRecipes.Clear();
			if (AllRecipes != null)
			{
				foreach (var recipe in AllRecipes)
				{
					var selectableRecipe = new SelectableRecipe(recipe);
					selectableRecipe.PropertyChanged += OnSelectableRecipePropertyChanged;
					FilteredRecipes.Add(selectableRecipe);
				}
			}

			LoadCategories();
			RefreshRecipeCounters();
		}

		private void LoadCategories()
		{
			var categories = new List<string> { Translations.Instance.Translate("lblAllCategories") };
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
				SelectedCategory = Translations.Instance.Translate("lblAllCategories");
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
				Name = CookbookName ?? Translations.Instance.Translate("msgMyRecipeBook"),
				TableOfContent = SelectedTableContent,
				PageNumber = SelectedPageNumber,
				PageSize = SelectedPageSize ?? "A4 8.27\" x 11.69\"", // This can also be localized if needed
				PageOrientation = SelectedPageOrientation,
				PageMargin = SelectedPageMargins,
				Items = CookbookItems.Select(vm => vm.Item).ToList(),
				IncludeTitlePage = IncludeTitlePage,
				IncludeTableOfContents = IncludeTableOfContents,
				IncludeNotesPage = IncludeNotesPage,
				ColorScheme = SelectedColorScheme
			};
		}

		private async Task LoadUserRecipesAsync()
		{
			try
			{
				var userRecipes = await _userService.GetUserRecipesAsync(_currentUser.Id);

				if (!userRecipes.Any())
				{
					await _dialogCoordinator.ShowMessageAsync(this, Translations.Instance.Translate("lblInfo"), Translations.Instance.Translate("msgNoUserRecipes"));
				}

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
				await _dialogCoordinator.ShowMessageAsync(this, Translations.Instance.Translate("lblError"),
					string.Format(Translations.Instance.Translate("msgLoadingUserRecipesError"), ex.Message));
			}
		}

		#endregion

		#region IDialogAware Implementation

		public bool CanCloseDialog() => true;

		public void OnDialogClosed()
		{
			foreach (var recipe in FilteredRecipes)
			{
				recipe.PropertyChanged -= OnSelectableRecipePropertyChanged;
			}
		}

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

		public string Title => Translations.Instance.Translate("lblCreateNewRecipeBookTitle");

		#endregion
	}
}