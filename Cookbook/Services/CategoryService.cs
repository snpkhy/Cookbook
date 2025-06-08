using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cookbook.DataBase;
using Cookbook.Models;
using Microsoft.EntityFrameworkCore;

namespace Cookbook.Services
{
	public class CategoryService : ICategoryService
	{
		private readonly UserDataContext _context;
		public CategoryService(UserDataContext context)
		{
			_context = context;
		}

		public async Task<List<Category>> GetCategoriesAsync()
		{
			return await _context.Categories.ToListAsync();
		}
		public async void UpdateCategories(List<string> names)
		{
			foreach (var category in _context.Categories)
			{
				foreach (var name in names)
				{
					category.Name = name;
				}
			}

			await _context.SaveChangesAsync();
		}
	}
}
