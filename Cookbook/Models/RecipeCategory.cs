using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cookbook.Models
{
    public class RecipeCategory
    {
        [Key, Column(Order = 0)]
        [ForeignKey("Recipe")]
		public Guid      RecipeId   { get; set; }
		public Recipe?   Recipe     { get; set; }

		[Key, Column(Order = 1)]
		[ForeignKey("Category")]
		public Guid      CategoryId { get; set; }
		public Category? Category   { get; set; }
	}
}
