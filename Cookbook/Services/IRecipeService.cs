using Cookbook.Models.Enums;
using Cookbook.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cookbook.Services
{
	public interface IRecipeService
	{
		Task<Recipe> AddRecipeAsync(Recipe recipe);
		Task<List<Recipe>> GetAllRecipesAsync();
		Task<Recipe> GetRecipeByIdAsync(Guid id);
		Task<Recipe> UpdateRecipeAsync(Recipe recipe);
		Task<bool> DeleteRecipeAsync(Guid id);
		Task<Ingredient> GetOrCreateIngredientAsync(string name);
		Task<List<Recipe>> GetRecipesByCourseAsync(Courses course);
	}
}
