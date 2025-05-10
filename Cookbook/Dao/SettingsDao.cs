using Cookbook.Models;
using Newtonsoft.Json;
using System.IO;

namespace Cookbook.Dao;

public class SettingsDao : ISettingsDao
{
	private readonly string _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"settings.config");

	public Settings Read()
	{
		if (!File.Exists(_filePath))
		{
			return new Settings();
		}
		string json = File.ReadAllText(_filePath);
		return JsonConvert.DeserializeObject<Settings>(json) ?? new Settings();
	}
	public void Save(Settings settings)
	{
		string json = JsonConvert.SerializeObject(settings, Formatting.Indented);
		File.WriteAllText(_filePath, json);
	}
}