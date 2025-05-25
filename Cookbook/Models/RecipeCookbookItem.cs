using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cookbook.Models.Enums;

namespace Cookbook.Models
{
	public class RecipeCookbookItem : CookbookItem
	{
		public Recipe Recipe { get; set; } = new Recipe();
		public override CookbookItemType ItemType => CookbookItemType.Recipe;
	}
}
