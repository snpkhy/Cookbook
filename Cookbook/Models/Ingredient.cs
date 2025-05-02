using System.ComponentModel.DataAnnotations;

namespace Cookbook.Models;

public class Ingredient
{
	[Key] 
	public Guid    Id   { get; set; } = Guid.NewGuid();

	[Required] 
	public string Name { get; set; }
}