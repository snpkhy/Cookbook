using Cookbook.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aspose.Words;

namespace Cookbook.Services
{
	public interface IPdfService
	{
		Task<string> GenerateCookbookPdfAsync(CookbookModel cookbook);
		Task PrintCookbookAsync(CookbookModel cookbook);
	}
}
