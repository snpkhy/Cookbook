using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cookbook.Models
{
    public class CollectionRecipe
    {
        [Key, Column(Order = 0)]
        [ForeignKey("Collection")]
        public Guid       CollectionId { get; set; }
		public Collection Collection   { get; set; }

        [Key, Column(Order = 1)]
		[ForeignKey("Recipe")]
		public Guid       RecipeId     { get; set; }
        public Recipe     Recipe       { get; set; }
	}
}
