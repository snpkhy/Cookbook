using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cookbook.Models
{
	public class RecipePhotoViewModel : BindableBase
	{
		private string _filePath = string.Empty;
		public string FilePath
		{
			get => _filePath;
			set => SetProperty(ref _filePath, value);
		}

		private string? _caption;
		public string? Caption
		{
			get => _caption;
			set => SetProperty(ref _caption, value);
		}

		private int _order;
		public int Order
		{
			get => _order;
			set => SetProperty(ref _order, value);
		}
	}
}
