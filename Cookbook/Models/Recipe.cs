using Cookbook.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cookbook.Models;

public class Recipe
{ 
	[Key]
	public Guid                          Id                { get; set; } = Guid.NewGuid();

	[Required]
	public string                        Name              { get; set; }

	public RecipeDifficulty?             Difficulty        { get; set; }
	public int?                          Servings          { get; set; }
	public string?                       PrepTime          { get; set; } 
	public string?                       CookTime          { get; set; }
	public string?                       TotalTime         { get; set; }
	public int?                          Rating            { get; set; }
	public string?                       Summary           { get; set; }
	public string?                       Notes             { get; set; }
	public string?                       Description       { get; set; }
	public string?                       Source            { get; set; }
	public Courses                       Course            { get; set; }
	public RecipePhoto?                  Photo { get; set; }

	[ForeignKey("CreatedByUser")]
	public Guid?                         CreatedByUserId   { get; set; }
	public User?                         CreatedByUser     { get; set; }

	public ICollection<RecipeIngredient> RecipeIngredients { get; set; } = new List<RecipeIngredient>();
	public ICollection<InstructionStep>  InstructionSteps  { get; set; } = new List<InstructionStep>();
	public ICollection<RecipeCategory>   RecipeCategories  { get; set; } = new List<RecipeCategory>();
	public ICollection<RecipePhoto>      Photos            { get; set; } = new List<RecipePhoto>();
	public NutritionInfo?                NutritionInfo     { get; set; }
}