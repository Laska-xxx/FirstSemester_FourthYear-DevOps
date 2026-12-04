using System;

namespace Services
{
    public enum GameLanguage
    {
        Russian,
        English
    }

    /// <summary>
    /// Источник строк (таблица локализации) — реализуется в Data-слое
    /// поверх ScriptableObject LocalizationTable, Services знает только
    /// про этот интерфейс.
    /// </summary>
    public interface ILocalizationProvider
    {
        string GetString(string key, GameLanguage language);
    }

    public interface ILocalizationService
    {
        GameLanguage CurrentLanguage { get; }
        event Action LanguageChanged;

        void SetLanguage(GameLanguage language);
        string Get(string key);
    }

    /// <summary>
    /// Смена языка (см. ГДД, "Меню настройки" — русский/английский).
    /// UI-презентеры подписываются на LanguageChanged и перечитывают Get()
    /// для всех видимых текстов.
    /// </summary>
    public class LocalizationService : ILocalizationService
    {
        private readonly ILocalizationProvider _provider;

        public GameLanguage CurrentLanguage { get; private set; } = GameLanguage.Russian;
        public event Action LanguageChanged;

        public LocalizationService(ILocalizationProvider provider)
        {
            _provider = provider;
        }

        public void SetLanguage(GameLanguage language)
        {
            if (CurrentLanguage == language) return;
            CurrentLanguage = language;
            LanguageChanged?.Invoke();
        }

        public string Get(string key) => _provider.GetString(key, CurrentLanguage);
    }
}
