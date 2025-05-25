using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cookbook.Models.Enums;

namespace Cookbook.Models
{
	public abstract class CookbookItem
	{
		public string Title { get; set; } = string.Empty;
		public int Order { get; set; }
		public abstract CookbookItemType ItemType { get; }
	}
}
