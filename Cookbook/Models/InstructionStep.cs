using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cookbook.Models
{
    public class InstructionStep
    {
        [Key]
        public Guid    Id          { get; set; } = Guid.NewGuid();

        [ForeignKey("Recipe")]
        public Guid    RecipeId    { get; set; }
		public Recipe? Recipe      { get; set; }

        [Required]
        public int     StepNumber  { get; set; }

        [Required]
        public string  Description { get; set; }
	}
}
