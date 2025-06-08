using Cookbook.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cookbook.Services
{
	public interface ICategoryService
	{
		Task<List<Category>> GetCategoriesAsync();
		void UpdateCategories(List<string> names);
	}
}
