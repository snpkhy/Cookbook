using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cookbook.Models
{
    public class RecipeIngredient
    {
        [Key, Column(Order = 0)]
        [ForeignKey("Recipe")]
		public Guid        RecipeId     { get; set; }
		public Recipe?     Recipe       { get; set; }

		[Key, Column(Order = 1)]
		[ForeignKey("Ingredient")]
		public Guid        IngredientId { get; set; }
		public Ingredient? Ingredient   { get; set; }

		[Required]
		public decimal     Quantity     { get; set; }

		public string?     Unit         { get; set; }
		public string?     Notes        { get; set; }
		public int         Order        { get; set; }
	}
}
