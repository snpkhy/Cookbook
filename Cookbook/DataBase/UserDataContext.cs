using Microsoft.EntityFrameworkCore;
using Cookbook.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cookbook.DataBase
{
    class UserDataContext : DbContext
	{
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			optionsBuilder.UseSqlite("Data Source = DataBase.db");
		}
		
		public DbSet<Recipe> Recipes { get; set; }
	}
}
