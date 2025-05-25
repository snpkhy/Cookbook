using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cookbook.Models.Enums;

namespace Cookbook.Models
{
	public class ChapterCookbookItem : CookbookItem
	{
		public string Description { get; set; } = string.Empty;
		public override CookbookItemType ItemType => CookbookItemType.Chapter;
	}
}
