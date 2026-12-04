namespace Core.Generation
{
    /// <summary>
    /// POCO-настройки сложности. Заполняются на уровне Data/Services из
    /// ScriptableObject DifficultyConfig и передаются в стратегии через
    /// конструктор — Core не зависит от UnityEngine.
    /// </summary>
    public struct DifficultySettings
    {
        public int MinEmptyCells;
        public int MaxEmptyCells;
        public bool RequireAdvancedTechniques;
        public int MaxGenerationAttempts;
    }
}
