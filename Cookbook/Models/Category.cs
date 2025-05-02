using System.ComponentModel.DataAnnotations;

namespace Cookbook.Models
{
    public class Category
    {
        [Key]
        public Guid                        Id               { get; set; } = Guid.NewGuid();

		[Required]
		public string                      Name             { get; set; }

        public ICollection<RecipeCategory> RecipeCategories { get; set; } = new List<RecipeCategory>();
	}
}
