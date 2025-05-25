using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cookbook.Models.Enums;

namespace Cookbook.Models
{
	public class CookbookModel
	{
		public string Name { get; set; }
		public ContentsTable TableOfContent { get; set; }
		public PageNumbers PageNumber { get; set; }
		public string PageSize { get; set; }
		public PageOrientation PageOrientation { get; set; }
		public PageMargins PageMargin { get; set; }
		public List<CookbookItem> Items { get; set; } = new List<CookbookItem>();
	}
}
