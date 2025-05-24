using System.ComponentModel.DataAnnotations;
using Cookbook.Models.Enums;

namespace Cookbook.Models;

public class User
{
	[Key]
	public Guid                 Id             { get; set; } = Guid.NewGuid();
	public string?              FirstName      { get; set; }
	public string?              LastName       { get; set; }
	public Gender               Gender         { get; set; }
	public DateTime             DateOfBirth    { get; set; }
	public string               Email          { get; set; }
	public string               Password       { get; set; }
	public UserRole?            Role           { get; set; }
	public string?              Photo          { get; set; }
	public DateTime             CreatedAt      { get; set; } = DateTime.Now;
	public DateTime?            LastLoginAt    { get; set; }
	public bool                 IsActive       { get; set; } = true;
	public ICollection<Recipe>? CreatedRecipes { get; set; }
}