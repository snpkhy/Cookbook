using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cookbook.Services
{
	public interface INavigationService
	{
		void NavigateToCoursesView();
		void NavigateToAddRecipeView();
		void NavigateToRecipeDetailView(Guid recipeId);
		void GoBack();
	}
}
