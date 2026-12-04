using Services;

namespace Installers
{
    /// <summary>
    /// Временная заглушка для ILocalizationProvider — возвращает сам ключ
    /// вместо перевода, чтобы UI не падал до подключения реальных таблиц
    /// локализации (LocalizationTable ScriptableObject, см. ТЗ).
    /// </summary>
    public class SimpleLocalizationProvider : ILocalizationProvider
    {
        public string GetString(string key, GameLanguage language) => key;
    }
}
