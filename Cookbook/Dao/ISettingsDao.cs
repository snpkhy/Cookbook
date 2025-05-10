using Cookbook.Models;

namespace Cookbook.Dao;

public interface ISettingsDao
{
	Settings Read();
	void Save(Settings settings);
}