using System.Globalization;
using System.Windows;
using ControlzEx.Theming;
using Cookbook.Dao;
using Cookbook.EventAggregator;
using Cookbook.Helpers;
using Cookbook.Models;
using LanguageTranslation;

namespace Cookbook.ViewModels;

public class SettingsViewModel : BindableBase
{
	private readonly ITranslationsDao _translationsDao;
	private readonly ISettingsDao _settingsDao;
	private readonly IEventAggregator _eventAggregator;
	private readonly Settings? _settings;

	#region public List<string> AvailableLanguages

	private List<string>? _availableLanguages = new List<string>();
	public List<string>? AvailableLanguages
	{
		get
		{
			List<string> result = new List<string>();
			foreach (var s in _availableLanguages)
			{
				var cultureInfo = new CultureInfo(s);
				result.Add(cultureInfo.NativeName);
			}
			return result;
		}
		set => SetProperty(ref _availableLanguages, value);
	}

	#endregion

	#region public string SelectedLanguage

	private string? _selectedLanguage;
	public string? SelectedLanguage
	{
		get => _selectedLanguage;
		set
		{
			SetProperty(ref _selectedLanguage, value);
			{
				var culture = (from s in _availableLanguages
					where new CultureInfo(s).NativeName == _selectedLanguage
					select s).FirstOrDefault();
				Translations.Instance.CurrentLanguage = culture!;
				_translationsDao.SaveLanguage(culture!);
				_eventAggregator.GetEvent<LanguageChangedEvent>().Publish();
			}
		}
	}

	#endregion

	#region public bool IsDarkModeOn

	private bool _isDarkModeOn = true;
	public bool IsDarkModeOn
	{
		get => _isDarkModeOn;
		set
		{
			if (SetProperty(ref _isDarkModeOn, value))
			{
				if (value)
				{
					AppThemeManager.EnableDarkMode();
				}
				else
				{
					AppThemeManager.DisableDarkMode();
				}
			}
		}
	}

	#endregion

	public SettingsViewModel(ITranslationsDao translationsDao, ISettingsDao settingsDao, IEventAggregator eventAggregator)
	{
		_translationsDao                                   = translationsDao;
		_settingsDao                                       = settingsDao;
		_eventAggregator = eventAggregator;
		_settings = _settingsDao.Read();
		IsDarkModeOn = _settings.IsDarkModeOn;
		var culture                                  = _translationsDao.LoadLanguage();
		AvailableLanguages                                 = Translations.Instance.AvailableLanguages.ToList();
		Translations.Instance.CurrentLanguage = culture;
		CultureInfo info                                   = new CultureInfo(culture);
		_selectedLanguage                                  = info.NativeName;
		SaveCommand = new DelegateCommand(Save);
	}

	public DelegateCommand SaveCommand { get; }
	private void Save()
	{
		_settings!.IsDarkModeOn = IsDarkModeOn;
		_settingsDao.Save(_settings!);
	}
}