using Cookbook.Helpers;
using Cookbook.Utils;
using Newtonsoft.Json;
using System.IO;

namespace Cookbook.Dao
{
    public class UserDao : IUserDao
    {
	    private readonly string _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "currentUser.config");

		public Guid GetCurrentUserId()
		{
			if (!File.Exists(_filePath))
			{
				return Guid.Empty;
			}
			string json = File.ReadAllText(_filePath);
			try
			{
				string decrypted = Cryptography.Decrypt(JsonConvert.DeserializeObject<string>(json)!);
				return Guid.Parse(decrypted);
			}
			catch (Exception ex)
			{
				Logger.LogInfo(ex.ToString());
				return Guid.Empty;
			}
		}
		public void RememberUser(Guid userId)
	    {
		    string json = JsonConvert.SerializeObject(Cryptography.Encrypt(userId.ToString()), Formatting.Indented);
			File.WriteAllText(_filePath, json);
	    }
    }
}
