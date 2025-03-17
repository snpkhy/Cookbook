using Cookbook.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace Cookbook.Models;

public class Recipe
{ 
	[Key]
	public Guid              Id          { get; set; } = Guid.NewGuid(); // for identification purposes
	public string?           Name        { get; set; }
	public RecipeDifficulty? Difficulty  { get; set; }
	public int?              Servings    { get; set; } // number of servings
	public string?           PrepTime    { get; set; } 
	public string?           CookTime    { get; set; }
	public string?           TotalTime   { get; set; }
	public int?              Rating      { get; set; } // from 0 to 5
	public string?           Description { get; set; }
	public string?           Photos      { get; set; }
}