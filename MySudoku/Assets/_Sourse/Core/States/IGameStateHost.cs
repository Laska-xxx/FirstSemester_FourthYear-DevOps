namespace Core.States
{
    /// <summary>
    /// Минимальный контракт, который состояниям нужен от владельца сессии
    /// (GameSessionController в слое Services). Держит Core независимым от
    /// конкретных сервисов, соблюдая инверсию зависимостей.
    /// </summary>
    public interface IGameStateHost
    {
        void TransitionTo(IGameState next);
        float ElapsedSeconds { get; set; }
        bool IsBoardSolved { get; }
    }
}
