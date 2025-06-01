using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cookbook.Models.Enums;

namespace Cookbook.Models
{
    public class CookbookItemViewModel(CookbookItem item) : BindableBase
    {
        public CookbookItem Item { get; } = item;

        public string Title
        {
            get => Item.Title;
            set
            {
                Item.Title = value;
				RaisePropertyChanged();
            }
        }

        public string ItemTypeDisplay
        {
	        get
	        {
		        return Item.ItemType switch
		        {
			        CookbookItemType.Recipe => "Рецепт",
			        CookbookItemType.Chapter => "Розділ",
			        CookbookItemType.TextPage => "Текстова сторінка",
			        _ => "Невідомо"
		        };
	        }
		}

        public string Description
        {
	        get
	        {
		        return Item switch
		        {
			        RecipeCookbookItem recipe => GetRecipeDescription(recipe),
			        ChapterCookbookItem chapter => $"Розділ: {chapter.Description}",
			        TextPageCookbookItem textPage => GetTextPageDescription(textPage),
			        _ => "Елемент книги"
		        };
	        }
        }

        private string GetRecipeDescription(RecipeCookbookItem recipeItem)
		{
			if (recipeItem.Recipe == null)
				return "Рецепт: Без назви";

			var recipe = recipeItem.Recipe;
			var parts = new List<string> { $"Рецепт: {recipe.Name}" };

			if (recipe.Difficulty.HasValue)
				parts.Add($"Складність: {recipe.Difficulty}");

			if (recipe.Servings.HasValue)
				parts.Add($"Порцій: {recipe.Servings}");

			if (!string.IsNullOrEmpty(recipe.TotalTime))
				parts.Add($"Час: {recipe.TotalTime}");

			return string.Join(" | ", parts);
		}

		private string GetTextPageDescription(TextPageCookbookItem textPageItem)
		{
			if (string.IsNullOrEmpty(textPageItem.Content))
				return "Текстова сторінка: Порожня";

			var preview = textPageItem.Content.Length > 50
				? textPageItem.Content.Substring(0, 50) + "..."
				: textPageItem.Content;

			return $"Текст: {preview}";
		}

	}
}
