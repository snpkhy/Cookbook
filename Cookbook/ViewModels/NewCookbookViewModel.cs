using Cookbook.Models.Enums;

namespace Cookbook.ViewModels
{
    public class NewCookbookViewModel : BindableBase, IDialogAware
    {
	    private string? _selectedButtonMode;
		public string? SelectedButtonMode
		{
			get => _selectedButtonMode;
			set => SetProperty(ref _selectedButtonMode, value);
		}

		private List<string> _buttonModes = new List<string>();
		public List<string> ButtonModes
		{
			get => _buttonModes;
			set => SetProperty(ref _buttonModes, value);
		}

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

		private PageMargins _selectedPageMargin;
		public PageMargins SelectedPageMargin
		{
			get => _selectedPageMargin;
			set => SetProperty(ref _selectedPageMargin, value);
		}

		public NewCookbookViewModel()
		{
			SelectedPageSize = PageSizes[1];

			ChangeCoverPageLayoutCommand  = new DelegateCommand(ChangeCoverPageLayout);
			ChangeRecipePageLayoutCommand = new DelegateCommand(ChangeRecipePageLayout);
			AddRecipesCommand             = new DelegateCommand(AddRecipes);
			AddChapterCommand             = new DelegateCommand(AddChapter);
			AddTextPageCommand            = new DelegateCommand(AddTextPage);
			PreviewCommand                = new DelegateCommand(Preview);
			PrintCommand                  = new DelegateCommand(Print);
			CreatePdfCommand              = new DelegateCommand(CreatePdf);
			ExportRecipesCommand          = new DelegateCommand(ExportRecipes);
			SaveCommand                   = new DelegateCommand(Save);
			CancelCommand                 = new DelegateCommand(Cancel);
		}

		public DelegateCommand CancelCommand { get; }
		private void Cancel()
		{
		}

		public DelegateCommand SaveCommand { get; }
		private void Save()
		{
		}

		public DelegateCommand ExportRecipesCommand { get; }
		private void ExportRecipes()
		{
		}

		public DelegateCommand CreatePdfCommand { get; }
		private void CreatePdf()
		{

		}

		public DelegateCommand PrintCommand { get; }
		private void Print()
		{
		}

		public DelegateCommand PreviewCommand { get; }
		private void Preview()
		{

		}

		public DelegateCommand AddTextPageCommand { get; }
		private void AddTextPage()
		{
		}

		public DelegateCommand AddChapterCommand { get; }
		private void AddChapter()
		{
		}

		public DelegateCommand AddRecipesCommand { get; }
		private void AddRecipes()
		{
		}

		public DelegateCommand ChangeCoverPageLayoutCommand { get; }
		private void ChangeCoverPageLayout()
		{

		}

		public DelegateCommand ChangeRecipePageLayoutCommand { get; }
		private void ChangeRecipePageLayout()
		{

		}

		public bool CanCloseDialog()
		{
			throw new NotImplementedException();
		}

		public void OnDialogClosed()
		{
			throw new NotImplementedException();
		}

		public void OnDialogOpened(IDialogParameters parameters)
		{
			throw new NotImplementedException();
		}

		public DialogCloseListener RequestClose { get; }
    }
}
