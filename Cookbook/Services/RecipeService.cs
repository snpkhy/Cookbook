using Cookbook.DataBase;
using Cookbook.Models;
using Cookbook.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace Cookbook.Services
{
	public class RecipeService : IRecipeService
	{
		private readonly UserDataContext _context;

		public RecipeService(UserDataContext context)
		{
			_context = context;
		}

		public async Task<Recipe> AddRecipeAsync(Recipe recipe)
		{
			try
			{
				_context.Recipes.Add(recipe);
				await _context.SaveChangesAsync();
				return recipe;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
		public async Task<List<Recipe>> GetAllRecipesAsync()
		{
			return await _context.Recipes
				.Include(r => r.Photo)
				.Include(r => r.NutritionInfo)
				.Include(r => r.RecipeIngredients)
					.ThenInclude(ri => ri.Ingredient)
				.Include(r => r.InstructionSteps)
				.ToListAsync();
		}
		public async Task<Recipe> GetRecipeByIdAsync(Guid id)
		{
			return (await _context.Recipes
				.Include(r => r.Photo)
				.Include(r => r.NutritionInfo)
				.Include(r => r.RecipeIngredients)
				.ThenInclude(ri => ri.Ingredient)
				.Include(r => r.InstructionSteps)
				.FirstOrDefaultAsync(r => r.Id == id))!;
		}
		public async Task<Recipe> UpdateRecipeAsync(Recipe recipe)
		{
			_context.Recipes.Update(recipe);
			await _context.SaveChangesAsync();
			return recipe;
		}
		public async Task<bool> DeleteRecipeAsync(Guid id)
		{
			var recipe = await _context.Recipes.FindAsync(id);
			if (recipe != null)
			{
				_context.Recipes.Remove(recipe);
				await _context.SaveChangesAsync();
				return true;
			}
			return false;
		}
		public async Task<Ingredient> GetOrCreateIngredientAsync(string name)
		{
			var ingredient = await _context.Ingredients
				.FirstOrDefaultAsync(i => i.Name.ToLower() == name.ToLower());

			if (ingredient == null)
			{
				ingredient = new Ingredient { Name = name };
				_context.Ingredients.Add(ingredient);
				await _context.SaveChangesAsync();
			}

			return ingredient;
		}
		public async Task<List<Recipe>> GetRecipesByCourseAsync(string course)
		{
			return await _context.Recipes
				.Include(r => r.Photo)
				.Where(r => r.Course == course)
				.ToListAsync();
		}
	}
}
