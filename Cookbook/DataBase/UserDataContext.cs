using Cookbook.Models;
using Microsoft.EntityFrameworkCore;

namespace Cookbook.DataBase
{
	class UserDataContext : DbContext
	{
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			optionsBuilder.UseSqlite("Data Source = DataBase.db");
		}
		
		public DbSet<Recipe> Recipes { get; set; }
		public DbSet<User>   Users { get; set; }
	}
}
