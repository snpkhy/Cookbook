using Microsoft.Xaml.Behaviors.Media;

namespace Cookbook.ViewModels;

public class AddRecipeViewModel : BindableBase
{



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

	private string? _selectedCourse;
	public string? SelectedCourse
	{
		get => _selectedCourse;
		set => SetProperty(ref _selectedCourse, value);
	}

	public AddRecipeViewModel()
	{
		PreparationTime = DateTime.Now;
		CookingTime     = DateTime.Now;

		CancelCommand = new DelegateCommand(Cancel);
		SaveCommand   = new DelegateCommand(Save);
	}

	public DelegateCommand CancelCommand { get; }
	private void Cancel()
	{
	}

	public DelegateCommand SaveCommand { get; }
	private void Save()
	{

	}
}