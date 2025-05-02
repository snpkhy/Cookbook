using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cookbook.Models
{
    public class Collection
    {
        [Key]
        public Guid                          Id                { get; set; } = Guid.NewGuid();

        [ForeignKey("User")]
	    public Guid                          UserId            { get; set; }
        
	    [Required]
        public User                          User              { get; set; }

        [Required]
        public string                        Name              { get; set; }

        public ICollection<CollectionRecipe> CollectionRecipes { get; set; } = new List<CollectionRecipe>();
	}
}
