using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cookbook.Models.Enums;

namespace Cookbook.Models;

public class Recipe
{ 
	[Key]
	public Guid              Id { get; set; } = Guid.NewGuid(); // for identification purposes

	public string?           Name { get; set; }

	public RecipeDifficulty? Difficulty { get; set; } 

	public int?              Servings { get; set; } // number of servings

	public string?           PrepTime { get; set; } 

	public string?           CookTime { get; set; }

	public string?           TotalTime { get; set; }

	public int?              Rating { get; set; } // from 0 to 5

	public string?           Description { get; set; }
}