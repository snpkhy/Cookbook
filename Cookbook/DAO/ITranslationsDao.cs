namespace Cookbook.DAO;

public interface ITranslationsDao
{
	string LoadLanguage();
	void SaveLanguage(string culture);
}