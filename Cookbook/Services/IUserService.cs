using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cookbook.Models;

namespace Cookbook.Services
{
    public interface IUserService
    {
	    Task<IEnumerable<User>> GetAllUsersAsync();
	    Task<User?> GetUserByIdAsync(Guid id);
	    Task<User?> GetUserByEmailAsync(string email);
	    Task<User> CreateUserAsync(User user);
	    Task<User> UpdateUserAsync(User user);
	    Task<bool> DeleteUserAsync(Guid id);
	    Task<bool> ValidateUserCredentialsAsync(string email, string password);
	    Task<bool> IsEmailExistsAsync(string email);
	    Task<User?> AuthenticateAsync(string email, string password);
	    Task<IEnumerable<Recipe>> GetUserRecipesAsync(Guid userId);
    }
}
