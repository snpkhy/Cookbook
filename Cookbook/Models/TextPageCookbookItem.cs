using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cookbook.Models.Enums;

namespace Cookbook.Models
{
	public class TextPageCookbookItem : CookbookItem
	{
		public string Content { get; set; } = string.Empty;
		public override CookbookItemType ItemType => CookbookItemType.TextPage;
	}
}
