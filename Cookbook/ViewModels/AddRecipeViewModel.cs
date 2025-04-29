namespace Cookbook.ViewModels;

public class AddRecipeViewModel : BindableBase
{
	private string? _selectedCourse;
	public string? SelectedCourse
	{
		get => _selectedCourse;
		set => SetProperty(ref _selectedCourse, value);
	}

	public AddRecipeViewModel()
	{
	}
}