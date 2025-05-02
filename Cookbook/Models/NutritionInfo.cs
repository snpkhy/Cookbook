using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cookbook.Models
{
    public class NutritionInfo
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [ForeignKey("Recipe")]
        [Required]
        public Guid     RecipeId          { get; set; }
        public Recipe   Recipe            { get; set; }

        public string?  ServingSize       { get; set; }
        public int?     Calories          { get; set; }
        public decimal? TotalFat          { get; set; }
        public decimal? SaturatedFat      { get; set; }
        public int?     Cholesterol       { get; set; }
        public decimal? Sodium            { get; set; }
        public decimal? TotalCarbohydrate { get; set; }
        public decimal? DietaryFiber      { get; set; }
        public decimal? Sugars            { get; set; }
        public decimal? Protein           { get; set; }
	}
}
