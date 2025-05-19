using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cookbook.EventAggregator;
using Cookbook.Models;
using Cookbook.Models.Enums;

namespace Cookbook.ViewModels
{
    public class CoursesViewModel : BindableBase
    {
	    private readonly List<Recipe> _tempList = new List<Recipe>();

		private List<Recipe> _recipes = new List<Recipe>();
		public List<Recipe> Recipes
		{
			get => _recipes;
			set => SetProperty(ref _recipes, value);
		}

		public CoursesViewModel(IEventAggregator eventAggregator)
		{
			//eventAggregator.GetEvent<RecipeSendEvent>().Subscribe(OnRecipeSend);

			//Recipe recipe = new Recipe
			//{
			//	Course = Courses.MainDish,
			//	Photo = new RecipePhoto
			//	{
			//		FilePath = "C:\\Users\\Acer\\Downloads\\photo_2025-02-13_15-57-51.jpg"
			//	},
			//};

			//Recipes.Add(recipe);

			//Recipes.AddRange(_tempList);
		}

		private void OnRecipeSend(Recipe recipe)
		{
			Recipes.Add(recipe);
		}

	}
}
