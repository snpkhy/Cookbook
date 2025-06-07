using Cookbook.DataBase;
using Cookbook.Helpers;
using Cookbook.Models;
using Microsoft.EntityFrameworkCore;

namespace Cookbook.Services
{
	public class UserService : IUserService
	{
		private readonly UserDataContext _context;

		public UserService(UserDataContext context)
		{
			_context = context;
		}

		public async Task<IEnumerable<User>> GetAllUsersAsync()
		{
			try
			{
				return await _context.Users
					.Include(u => u.CreatedRecipes)
					.OrderBy(u => u.FirstName)
					.ThenBy(u => u.LastName)
					.ToListAsync();
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Помилка отримання користувачів: {ex.Message}");
				throw;
			}
		}

		public async Task<User?> GetUserByIdAsync(Guid id)
		{
			try
			{
				return await _context.Users
					.Include(u => u.CreatedRecipes)
					.FirstOrDefaultAsync(u => u.Id == id);
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Помилка отримання користувача за ID: {ex.Message}");
				throw;
			}
		}

		public async Task<User?> GetUserByEmailAsync(string email)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(email))
					return null;

				return await _context.Users
					.Include(u => u.CreatedRecipes)
					.FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Помилка отримання користувача за email: {ex.Message}");
				throw;
			}
		}

		public async Task<User> CreateUserAsync(User user)
		{
			try
			{
				if (user == null)
					throw new ArgumentNullException(nameof(user));

				if (string.IsNullOrWhiteSpace(user.Email))
					throw new ArgumentException("Email є обов'язковим полем");

				if (string.IsNullOrWhiteSpace(user.Password))
					throw new ArgumentException("Пароль є обов'язковим полем");

				var existingUser = await GetUserByEmailAsync(user.Email);
				if (existingUser != null)
					throw new InvalidOperationException("Користувач з таким email вже існує");

				//string userPass = user.Password;
				//string encryptedUserPass = Cryptography.Encrypt(userPass);
				//string decryptedUserPass = Cryptography.Decrypt(userPass);

				user.Password = Cryptography.Encrypt(user.Password);

				user.Id = Guid.NewGuid();

				_context.Users.Add(user);
				await _context.SaveChangesAsync();

				return user;
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Помилка створення користувача: {ex.Message}");
				throw;
			}
		}

		public async Task<User> UpdateUserAsync(User user)
		{
			try
			{
				if (user == null)
					throw new ArgumentNullException(nameof(user));

				var existingUser = await GetUserByIdAsync(user.Id);
				if (existingUser == null)
					throw new InvalidOperationException("Користувач не знайдений");

				if (existingUser.Email != user.Email)
				{
					var emailExists = await IsEmailExistsAsync(user.Email);
					if (emailExists)
						throw new InvalidOperationException("Користувач з таким email вже існує");
				}

				existingUser.FirstName = user.FirstName;
				existingUser.LastName = user.LastName;
				existingUser.Email = user.Email;
				existingUser.Gender = user.Gender;
				existingUser.DateOfBirth = user.DateOfBirth;
				existingUser.Role = user.Role;
				existingUser.Photo = user.Photo;

				if (!string.IsNullOrWhiteSpace(user.Password))
				{
					try
					{
						var decryptedExistingPassword = Cryptography.Decrypt(existingUser.Password);
						if (user.Password != decryptedExistingPassword)
						{
							existingUser.Password = Cryptography.Encrypt(user.Password);
						}
					}
					catch
					{
						existingUser.Password = Cryptography.Encrypt(user.Password);
					}
				}

				_context.Users.Update(existingUser);
				await _context.SaveChangesAsync();

				return existingUser;
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Помилка оновлення користувача: {ex.Message}");
				throw;
			}
		}

		public async Task<bool> DeleteUserAsync(Guid id)
		{
			try
			{
				var user = await GetUserByIdAsync(id);
				if (user == null)
					return false;

				_context.Users.Remove(user);
				await _context.SaveChangesAsync();
				return true;
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Помилка видалення користувача: {ex.Message}");
				throw;
			}
		}

		public async Task<bool> ValidateUserCredentialsAsync(string email, string password)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
					return false;

				var user = await GetUserByEmailAsync(email);
				if (user == null)
					return false;

				try
				{
					var decryptedPassword = Cryptography.Decrypt(user.Password);
					return password == decryptedPassword;
				}
				catch
				{
					return false;
				}
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Помилка валідації облікових даних: {ex.Message}");
				return false;
			}
		}

		public async Task<bool> IsEmailExistsAsync(string email)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(email))
					return false;

				return await _context.Users
					.AnyAsync(u => u.Email.ToLower() == email.ToLower());
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Помилка перевірки існування email: {ex.Message}");
				throw;
			}
		}

		public async Task<User?> AuthenticateAsync(string email, string password)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
					return null;

				var user = await GetUserByEmailAsync(email);
				if (user == null)
					return null;

				try
				{
					var decryptedPassword = Cryptography.Decrypt(user.Password);
					if (password != decryptedPassword)
						return null;
				}
				catch
				{
					return null;
				}

				return user;
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Помилка аутентифікації: {ex.Message}");
				return null;
			}
		}

		public async Task<IEnumerable<Recipe>> GetUserRecipesAsync(Guid userId)
		{
			try
			{
				return await _context.Recipes
					.Include(r => r.RecipeIngredients)
					.ThenInclude(ri => ri.Ingredient)
					.Include(r => r.InstructionSteps)
					.Include(r => r.RecipeCategories)
					.ThenInclude(rc => rc.Category)
					.Include(r => r.Photos)
					.Include(r => r.NutritionInfo)
					.Where(r => r.CreatedByUserId == userId)
					.OrderByDescending(r => r.Id)
					.ToListAsync();
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Помилка отримання рецептів користувача: {ex.Message}");
				throw;
			}
		}
	}
}
