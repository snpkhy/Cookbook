using Cookbook.Models;
using Microsoft.EntityFrameworkCore;

namespace Cookbook.DataBase
{
	public class UserDataContext : DbContext
	{
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			optionsBuilder.UseSqlite("Data Source = DataBase.db");
			optionsBuilder.EnableSensitiveDataLogging();
			optionsBuilder.LogTo(Console.WriteLine);
		}
		
		public DbSet<Recipe>           Recipes           { get; set; }
		public DbSet<User>             Users             { get; set; }
		public DbSet<Ingredient>       Ingredients       { get; set; }
		public DbSet<RecipeIngredient> RecipeIngredients { get; set; }
		public DbSet<InstructionStep>  InstructionSteps  { get; set; }
		public DbSet<Category>         Categories        { get; set; }
		public DbSet<RecipeCategory>   RecipeCategories  { get; set; }
		public DbSet<Collection>       Collections       { get; set; }
		public DbSet<CollectionRecipe> CollectionRecipes { get; set; }
		public DbSet<RecipePhoto>      RecipePhotos      { get; set; }
		public DbSet<NutritionInfo>    NutritionInfo     { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<RecipeIngredient>()
				.HasKey(ri => new { ri.RecipeId, ri.IngredientId });

			modelBuilder.Entity<RecipeCategory>()
				.HasKey(rc => new { rc.RecipeId, rc.CategoryId });

			modelBuilder.Entity<CollectionRecipe>()
				.HasKey(cr => new { cr.CollectionId, cr.RecipeId });

			modelBuilder.Entity<Recipe>()
				.HasOne(r => r.Photo)
				.WithOne()
				.HasForeignKey<RecipePhoto>(rp => rp.RecipeId);

			modelBuilder.Entity<RecipeCategory>()
				.HasOne(rc => rc.Recipe)
				.WithMany(r => r.RecipeCategories)
				.HasForeignKey(rc => rc.RecipeId);

			modelBuilder.Entity<RecipeCategory>()
				.HasOne(rc => rc.Category)
				.WithMany(c => c.RecipeCategories)
				.HasForeignKey(rc => rc.CategoryId);

			modelBuilder.Entity<Category>().HasData(
				new Category { Id = Guid.NewGuid(), Name = "Українська кухня" },
				new Category { Id = Guid.NewGuid(), Name = "Італійська кухня" },
				new Category { Id = Guid.NewGuid(), Name = "Азіатська кухня" },
				new Category { Id = Guid.NewGuid(), Name = "Французька кухня" },
				new Category { Id = Guid.NewGuid(), Name = "Мексиканська кухня" }
			);

			base.OnModelCreating(modelBuilder);
		}
	}
}
