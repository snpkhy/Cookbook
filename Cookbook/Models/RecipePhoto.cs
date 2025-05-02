using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cookbook.Models
{
	public class RecipePhoto
    {
        [Key]
        public Guid    Id       { get; set; } = Guid.NewGuid();

        [ForeignKey("Recipe")]
        public Guid    RecipeId { get; set; }

        [Required]
        public Recipe  Recipe   { get; set; }

        [Required]
        public string  FilePath { get; set; }

        public string? Caption  { get; set; }
        public int     Order    { get; set; }
    }
}
